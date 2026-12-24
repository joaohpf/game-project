#nullable enable
using System.Linq;
using Game.Prologue;
using Game.UI;
using UnityEngine;
using Yarn.Unity;

namespace Game.Dialogue
{
    /// <summary>
    /// Apresentador PRÓPRIO do Yarn Spinner (não usa as views de exemplo do pacote): mostra cada linha na DialogueBoxView
    /// e as opções na ChoiceView. E, Enter ou clique completam a digitação e depois avançam; 1/2/3 escolhem.
    /// Convenção de linha Yarn: "NOME: fala  #rubrica:de_fora  #retrato:Daniel_neutro" (sublinhado na rubrica vira espaço);
    /// linha sem "NOME:" é narração.
    /// </summary>
    public class PrologueDialoguePresenter : DialoguePresenterBase
    {
        public const float IgnoreAdvanceSeconds = 0.15f; // evita que o mesmo toque do E que abriu a cena já avance a 1ª fala
        public const string RubricTag = "rubrica:";
        public const string ChainTag = "emenda";   // fala que passa sozinha para a próxima
        public const float ChainSeconds = 0.6f;    // quanto ela fica à vista depois de digitada

        [SerializeField] DialogueRunner? runner;
        [SerializeField] DialogueBoxView? box;
        [SerializeField] ChoiceView? choices;

        public IPrologueInput? Input { get; set; }
        public bool KeysOnly { get; set; } // o mouse está ocupado com outra coisa (pintar)
        bool _lineActive, _optionsActive, _chain;
        float _typedAt;
        float _lineShownAt;

        public static LineInfo BuildInfo(string? speaker, string text, string[]? tags)
        {
            string? rubric = null;
            if (tags != null)
                foreach (var t in tags)
                    if (t.StartsWith(RubricTag)) rubric = t.Substring(RubricTag.Length).Replace('_', ' ');
            return new LineInfo
            {
                Speaker = speaker ?? "",
                Rubric = rubric ?? "",
                Text = text.Trim(),
                PortraitKey = PortraitResolver.KeyFromTags(tags) ?? ""
            };
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
        {
            if (box == null) return;
            choices?.Hide();
            box.ShowLine(BuildInfo(line.CharacterName, line.TextWithoutCharacterName.Text, line.Metadata));
            _lineShownAt = Time.unscaledTime;
            _lineActive = true;
            _chain = line.Metadata != null && System.Array.IndexOf(line.Metadata, ChainTag) >= 0;
            _typedAt = -1f;
            await YarnTask.WaitUntilCanceled(token.NextContentToken);
            _lineActive = false;
        }

        public override async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken)
        {
            if (choices == null) return null;
            box?.Hide();
            choices.Show(dialogueOptions.Select(o => o.Line.TextWithoutCharacterName.Text.Trim()).ToArray());
            _optionsActive = true;
            await YarnTask.WaitUntil(() => choices.Picked >= 0, cancellationToken.NextContentToken);
            _optionsActive = false;
            int picked = choices.Picked;
            choices.Hide();
            return picked >= 0 && picked < dialogueOptions.Length ? dialogueOptions[picked] : null;
        }

        // Comando do Yarn (ex.: <<abrir_geladeira>>): a caixa some enquanto a ação acontece na cena
        public override YarnTask RunCommand(Yarn.Command command, LineCancellationToken cancellationToken)
        {
            box?.Hide();
            return YarnTask.CompletedTask;
        }

        public override YarnTask OnDialogueCompleteAsync(System.Threading.CancellationToken token)
        {
            box?.Hide();
            choices?.Hide();
            _lineActive = _optionsActive = false;
            return YarnTask.CompletedTask;
        }

        void Update()
        {
            if (Input == null) return;
            if (_optionsActive)
            {
                int c = Input.ChoicePressed;
                if (c > 0) choices?.Pick(c - 1);
                return;
            }
            if (_lineActive && _chain && box != null && !box.IsTyping)
            {
                if (_typedAt < 0f) _typedAt = Time.unscaledTime;
                else if (Time.unscaledTime - _typedAt >= ChainSeconds) { _chain = false; runner?.RequestNextContent(); return; }
            }
            if (!_lineActive || box == null || !(KeysOnly ? Input.AdvanceKeyPressed : Input.AdvancePressed)) return;
            if (Time.unscaledTime - _lineShownAt < IgnoreAdvanceSeconds) return;
            if (box.IsTyping) box.CompleteTyping();
            else runner?.RequestNextContent();
        }
    }
}
