using System.Collections.Generic;
using Game.Dialogue;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Lado da tela de quem fala. Daniel sempre à esquerda; o interlocutor à direita.</summary>
    public enum DialogueSide { None, Left, Right }

    /// <summary>Dados de uma fala para a caixa: nome (vazio = narração), rubrica, texto e tag de retrato.</summary>
    public struct LineInfo
    {
        public string Speaker, Rubric, Text, PortraitKey;
    }

    /// <summary>
    /// Caixa de fala em uGUI (referência: caixa escura larga e chanfrada no centro-baixo, texto centralizado em serifada clara,
    /// placa de nome separada na borda superior do lado de quem fala, seta de continuar e dois retratos atrás da caixa).
    /// Quem fala fica aceso e o outro escurecido; retrato sem imagem some. Texto com efeito de digitação.
    /// </summary>
    public class DialogueBoxView : MonoBehaviour
    {
        public const string LeftSpeaker = "DANIEL";
        public const float PlateMargin = 70f;
        public static readonly Color Lit = Color.white;
        public static readonly Color Dim = new Color(0.32f, 0.32f, 0.34f, 1f);

        [SerializeField] GameObject root;
        [SerializeField] RectTransform plate;
        [SerializeField] Text nameText;
        [SerializeField] Text rubricText;
        [SerializeField] Text lineText;
        [SerializeField] Image arrow;
        [SerializeField] Image portraitLeft;
        [SerializeField] Image portraitRight;
        [SerializeField] List<PortraitEntry> portraits = new List<PortraitEntry>();
        [SerializeField] float charsPerSecond = 80f;

        string _text = "";
        bool _narration;
        float _shown;
        string _rightCharacter;

        public bool Visible => root != null && root.activeSelf;
        public bool IsTyping => _shown < _text.Length;
        public DialogueSide PlateSide { get; private set; }
        public RectTransform Plate => plate;
        public string CurrentText => _text;
        public string NameShown => nameText != null ? nameText.text : "";
        public bool ArrowVisible => arrow != null && arrow.enabled;
        public bool PortraitVisible(DialogueSide side) => PortraitImage(side) != null && PortraitImage(side).gameObject.activeSelf;
        public bool PortraitLit(DialogueSide side) => PortraitImage(side) != null && PortraitImage(side).color == Lit;
        public IList<PortraitEntry> Portraits => portraits;

        Image PortraitImage(DialogueSide side) => side == DialogueSide.Left ? portraitLeft : side == DialogueSide.Right ? portraitRight : null;

        /// <summary>Daniel à esquerda; qualquer outro nome à direita; vazio = narração (sem lado).</summary>
        public static DialogueSide SideFor(string speaker)
        {
            if (string.IsNullOrEmpty(speaker)) return DialogueSide.None;
            return string.Equals(speaker, LeftSpeaker, System.StringComparison.OrdinalIgnoreCase) ? DialogueSide.Left : DialogueSide.Right;
        }

        /// <summary>Versalete: primeira letra maior e o resto em caixa alta menor (ex.: "Samuel" vira S grande + AMUEL menor).</summary>
        public static string SmallCaps(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            string up = name.ToUpperInvariant();
            return "<size=44>" + up[0] + "</size><size=34>" + up.Substring(1) + "</size>";
        }

        public void ShowLine(LineInfo info)
        {
            root.SetActive(true);
            _narration = string.IsNullOrEmpty(info.Speaker);
            _text = info.Text ?? "";
            _shown = 0f;
            var side = SideFor(info.Speaker);
            PlateSide = side;
            plate.gameObject.SetActive(!_narration);
            if (!_narration)
            {
                nameText.text = SmallCaps(info.Speaker);
                bool left = side == DialogueSide.Left;
                plate.anchorMin = plate.anchorMax = new Vector2(left ? 0f : 1f, 1f);
                plate.pivot = new Vector2(left ? 0f : 1f, 0f);
                plate.anchoredPosition = new Vector2(left ? PlateMargin : -PlateMargin, -10f);
            }
            rubricText.text = string.IsNullOrEmpty(info.Rubric) ? "" : "(" + info.Rubric + ")";
            lineText.fontStyle = _narration ? FontStyle.Italic : FontStyle.Normal;
            UpdatePortraits(info, side);
            arrow.enabled = false;
            Render();
        }

        void UpdatePortraits(LineInfo info, DialogueSide side)
        {
            // Esquerda é sempre o Daniel; a direita guarda o último interlocutor
            if (side == DialogueSide.Right) _rightCharacter = info.Speaker;
            SetPortrait(portraitLeft, PortraitResolver.Resolve(portraits, "Daniel", side == DialogueSide.Left ? info.PortraitKey : null));
            SetPortrait(portraitRight, PortraitResolver.Resolve(portraits, _rightCharacter, side == DialogueSide.Right ? info.PortraitKey : null));
            if (portraitLeft != null) portraitLeft.color = side == DialogueSide.Left ? Lit : Dim;
            if (portraitRight != null) portraitRight.color = side == DialogueSide.Right ? Lit : Dim;
        }

        static void SetPortrait(Image slot, Sprite sprite)
        {
            if (slot == null) return;
            slot.sprite = sprite;
            slot.preserveAspect = true;
            slot.gameObject.SetActive(sprite != null); // sem imagem, o slot some
        }

        public void CompleteTyping()
        {
            _shown = _text.Length;
            Render();
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
            if (portraitLeft != null) portraitLeft.gameObject.SetActive(false);
            if (portraitRight != null) portraitRight.gameObject.SetActive(false);
            _rightCharacter = null;
        }

        void Update()
        {
            if (!Visible || !IsTyping) return;
            _shown = Mathf.Min(_text.Length, _shown + charsPerSecond * Time.unscaledDeltaTime);
            Render();
        }

        /// <summary>Mostra o trecho já digitado e deixa o resto transparente, para o texto centralizado não se mexer.</summary>
        void Render()
        {
            int n = Mathf.Clamp((int)_shown, 0, _text.Length);
            lineText.text = n >= _text.Length ? _text : _text.Substring(0, n) + "<color=#00000000>" + _text.Substring(n) + "</color>";
            arrow.enabled = n >= _text.Length;
        }
    }
}
