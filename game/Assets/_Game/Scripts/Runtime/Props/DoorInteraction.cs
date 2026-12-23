using System.Collections.Generic;
using Game.Characters;
using Game.Prologue;
using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Interação com uma porta (HingedDoor): perto dela (~1,2 m) aparece "[E] Abrir" ou "[E] Fechar" e E alterna.
    /// Fechada bloqueia (colisor ligado); aberta não bloqueia (colisor desligado). Não fecha com o Daniel parado no vão.
    /// O prompt NÃO é escrito aqui: o PrologueDirector escreve o HUD todo quadro, então ele consulta
    /// <see cref="CurrentPrompt"/> quando o prólogo não tem prompt próprio, e avisa <see cref="Suppressed"/> (fala, exame ou
    /// prompt do prólogo ativo) para a porta não abrir nem roubar o E.
    /// </summary>
    [ExecuteAlways] // registra a porta também fora do Play (os testes EditMode consultam o prompt)
    [RequireComponent(typeof(HingedDoor))]
    public class DoorInteraction : MonoBehaviour
    {
        public const string OpenPrompt = "[E] Abrir";
        public const string ClosePrompt = "[E] Fechar";
        public const float InteractRange = 1.2f;
        public const float DoorwayClearRadius = 0.5f; // Daniel mais perto que isso do centro do vão: não fecha

        static readonly List<DoorInteraction> All = new List<DoorInteraction>();

        // Uma entrada real só para todas as portas: criada pela primeira que precisa e liberada quando a última sai
        static PrologueInput _sharedInput;
        static int _sharedUsers;

        /// <summary>Sem domain reload os estáticos sobrevivem entre um Play e outro: começa sempre do zero.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSharedInput()
        {
            _sharedInput?.Dispose();
            _sharedInput = null;
            _sharedUsers = 0;
        }

        [SerializeField] Collider blocker;       // colisor da folha (ligado só com a porta fechada)
        [SerializeField] Transform interactPoint; // centro do vão, onde se mede a distância

        HingedDoor _door;
        Transform _player;
        bool _usesSharedInput;

        /// <summary>Entrada do E (nos testes, uma falsa). Se nula em Play, cria a real.</summary>
        public IPrologueInput Input { get; set; }
        /// <summary>Ligado pelo PrologueDirector durante fala, exame ou prompt do prólogo: portas ficam quietas.</summary>
        public static bool Suppressed { get; set; }
        public bool IsOpen => _door != null && _door.IsOpen;
        public Collider Blocker => blocker;
        public Transform Player { get => _player; set => _player = value; }

        /// <summary>Prompt da porta mais próxima ao alcance do Daniel (vazio se suprimido ou nenhuma perto).</summary>
        public static string CurrentPrompt
        {
            get
            {
                if (Suppressed) return "";
                var d = NearestInRange();
                return d != null ? d.PromptText : "";
            }
        }

        public string PromptText
        {
            get
            {
                if (IsOpen) return CanClose() ? ClosePrompt : "";
                return OpenPrompt;
            }
        }

        void Awake() => _door = GetComponent<HingedDoor>();

        void OnEnable()
        {
            if (!All.Contains(this)) All.Add(this);
            ApplyBlocker();
        }

        void OnDisable() => All.Remove(this);

        void Start()
        {
            if (Application.isPlaying && Input == null) Input = AcquireSharedInput();
        }

        void OnDestroy() => ReleaseSharedInput();

        IPrologueInput AcquireSharedInput()
        {
            if (_sharedInput == null)
            {
                _sharedInput = new PrologueInput();
                _sharedInput.Enable();
            }
            _usesSharedInput = true;
            _sharedUsers++;
            return _sharedInput;
        }

        void ReleaseSharedInput()
        {
            if (!_usesSharedInput) return;
            _usesSharedInput = false;
            if (--_sharedUsers > 0) return;
            _sharedInput?.Dispose();
            _sharedInput = null;
        }

        void Update() => Tick();

        /// <summary>Um quadro de interação: E perto da porta mais próxima alterna (público para testar sem Play).</summary>
        public void Tick()
        {
            if (Suppressed || Input == null || !Input.InteractPressed) return;
            if (NearestInRange() == this) Toggle();
        }

        /// <summary>Abre ou fecha (se puder) e ajusta o colisor na hora.</summary>
        public void Toggle()
        {
            if (_door == null) _door = GetComponent<HingedDoor>();
            if (_door.IsOpen && !CanClose()) return;
            _door.SetOpen(!_door.IsOpen);
            ApplyBlocker();
        }

        void ApplyBlocker()
        {
            if (blocker == null) return;
            if (_door == null) _door = GetComponent<HingedDoor>();
            blocker.enabled = !_door.IsOpen;
        }

        bool CanClose()
        {
            var p = FindPlayer();
            return p == null || Flat(p.position - Center()).sqrMagnitude > DoorwayClearRadius * DoorwayClearRadius;
        }

        Vector3 Center() => interactPoint != null ? interactPoint.position : transform.position;

        Transform FindPlayer()
        {
            if (_player == null)
            {
                var d = FindFirstObjectByType<DanielController>();
                if (d != null) _player = d.transform;
            }
            return _player;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        bool InRange()
        {
            var p = FindPlayer();
            if (p == null) return false;
            var d = p.position - Center();
            return Mathf.Abs(d.y) < 1.5f && Flat(d).sqrMagnitude <= InteractRange * InteractRange;
        }

        static DoorInteraction NearestInRange()
        {
            DoorInteraction best = null;
            float bestSqr = float.MaxValue;
            foreach (var d in All)
            {
                if (d == null || !d.InRange()) continue;
                float s = Flat(d._player.position - d.Center()).sqrMagnitude;
                if (s < bestSqr) { bestSqr = s; best = d; }
            }
            return best;
        }
    }
}
