using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Prologue;
using UnityEngine;
using Yarn.Unity;

namespace Game.Dialogue
{
    /// <summary>
    /// Conversa opcional com quem está parado na cena (ex.: a Bela): perto (~1,3 m) e no mesmo andar aparece o aviso, e o E toca
    /// um nó do Yarn na caixa de diálogo do jogo. Vários nós tocam um por conversa, em ordem, e recomeçam.
    /// Como na DoorInteraction, o aviso é escrito pelo PrologueDirector (<see cref="CurrentPrompt"/>), que também cala com
    /// <see cref="Suppressed"/> quando há fala, close ou outro aviso. Não trava o Daniel nem avisa o fluxo do prólogo.
    /// </summary>
    [ExecuteAlways] // registra também fora do Play (os testes EditMode consultam o aviso)
    public class TalkInteraction : MonoBehaviour
    {
        public const float Range = 1.3f;
        const float FloorTolerance = 1.5f;
        const float RepeatGrace = 0.3f; // o E que fecha a última fala não abre a próxima

        static readonly List<TalkInteraction> All = new List<TalkInteraction>();
        static TalkInteraction _current;

        [SerializeField] string[] nodes;
        [SerializeField] string prompt = "[E] Falar";
        [SerializeField] DialogueRunner runner;

        int _next;
        float _blockedUntil;
        PrologueInput _ownInput;
        Transform _player;

        /// <summary>Entrada do E (nos testes, uma falsa). Se nula em Play, cria a real.</summary>
        public IPrologueInput Input { get; set; }
        public Transform Player { get => _player; set => _player = value; }
        /// <summary>Há alguma fala rolando? Padrão: o DialogueRunner (os testes trocam).</summary>
        public Func<bool> IsTalking { get; set; }
        /// <summary>Toca um nó. Padrão: o DialogueRunner (os testes trocam).</summary>
        public Action<string> Say { get; set; }

        public static bool Suppressed { get; set; }
        public string Prompt => prompt;
        public IReadOnlyList<string> Nodes => nodes;
        bool Talking => IsTalking != null ? IsTalking() : runner != null && runner.IsDialogueRunning;

        /// <summary>Com quem o Daniel está conversando agora (para a câmera); nulo fora de conversa.</summary>
        public static Transform Partner => _current != null && _current.Talking ? _current.transform : null;

        /// <summary>Aviso de quem está ao alcance (vazio se suprimido, falando ou ninguém perto).</summary>
        public static string CurrentPrompt
        {
            get
            {
                if (Suppressed) return "";
                var t = NearestInRange();
                return t != null && !t.Talking ? t.prompt : "";
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _current = null;
            Suppressed = false;
        }

        void OnEnable()
        {
            if (!All.Contains(this)) All.Add(this);
            _next = 0; // quem volta à cena recomeça a conversa
            _blockedUntil = 0f;
        }

        void OnDisable() => All.Remove(this);

        void Start()
        {
            if (!Application.isPlaying || Input != null) return;
            _ownInput = new PrologueInput();
            _ownInput.Enable();
            Input = _ownInput;
        }

        void OnDestroy() => _ownInput?.Dispose();

        void Update() => Tick();

        /// <summary>Um quadro de interação (público para testar sem Play).</summary>
        public void Tick()
        {
            if (Talking)
            {
                _blockedUntil = Time.unscaledTime + RepeatGrace;
                return;
            }
            if (_current == this) _current = null; // a conversa dela acabou: a próxima fala é de outra pessoa
            if (Suppressed || Input == null || !Input.InteractPressed || Time.unscaledTime < _blockedUntil) return;
            if (nodes == null || nodes.Length == 0 || NearestInRange() != this) return;
            var node = nodes[_next];
            _next = (_next + 1) % nodes.Length;
            _current = this;
            if (Say != null) Say(node);
            else Run(node);
        }

        async void Run(string node)
        {
            try
            {
                await runner.RunDialogue(node);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        float SqrDistance()
        {
            if (_player == null)
            {
                var daniel = FindFirstObjectByType<DanielController>();
                if (daniel != null) _player = daniel.transform;
            }
            if (_player == null) return float.MaxValue;
            var d = _player.position - transform.position;
            if (Mathf.Abs(d.y) >= FloorTolerance) return float.MaxValue;
            d.y = 0f;
            return d.sqrMagnitude;
        }

        static TalkInteraction NearestInRange()
        {
            TalkInteraction best = null;
            float bestSqr = Range * Range;
            foreach (var t in All)
            {
                if (t == null) continue;
                float s = t.SqrDistance();
                if (s <= bestSqr) { bestSqr = s; best = t; }
            }
            return best;
        }
    }
}
