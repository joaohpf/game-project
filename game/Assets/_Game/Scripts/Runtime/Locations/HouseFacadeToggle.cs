using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Locations
{
    /// <summary>Em que parte da casa o Daniel está: fora, no térreo ou no 2º andar.</summary>
    public enum HouseLevel
    {
        Outside,
        Ground,
        Upper
    }

    /// <summary>
    /// Mostra e esconde partes da casa conforme o andar do Daniel (corte estilo casa de bonecas).
    /// Fora: tudo inteiro. Térreo: some o telhado e o 2º andar inteiro, e as paredes da frente viram versão cortada.
    /// 2º andar: some só o telhado e as paredes da frente do 2º andar viram versão cortada (as do térreo ficam inteiras).
    /// "Esconder" mantém as sombras (ShadowsOnly), então o telhado e a laje continuam bloqueando a luz; renderers
    /// sem sombra são desligados. As colisões nunca mudam.
    /// Desempenho: no 2º andar o miolo do térreo não é desenhado (a laje o esconde) e, em cada andar, as luzes com sombra do outro
    /// são desligadas (a laje barra a luz delas, mas o mapa de sombra custava do mesmo jeito).
    /// Só reaplica quando o nível muda (renderers por grupo ficam em cache) e o limiar de subida/descida tem histerese.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class HouseFacadeToggle : MonoBehaviour
    {
        public const string RoofGroup = "roof", GroundFrontGroup = "groundFront", GroundFrontCutGroup = "groundFrontCut";
        public const string UpperFloorGroup = "upperFloor", UpperFrontGroup = "upperFront", UpperFrontCutGroup = "upperFrontCut";
        static readonly string[] GroupNames = { RoofGroup, GroundFrontGroup, GroundFrontCutGroup, UpperFloorGroup, UpperFrontGroup, UpperFrontCutGroup };

        [SerializeField] GameObject[] roof;
        [SerializeField] GameObject[] groundFront;      // paredes da frente do térreo, inteiras
        [SerializeField] GameObject[] groundFrontCut;   // as mesmas, cortadas
        [SerializeField] GameObject[] upperFloor;       // 2º andar sem as paredes da frente (inclui o guarda-corpo do vão da escada)
        [SerializeField] GameObject[] upperFront;       // paredes da frente do 2º andar, inteiras
        [SerializeField] GameObject[] upperFrontCut;    // as mesmas, cortadas
        [SerializeField] GameObject[] groundInterior;   // móveis do térreo: só aparecem pelo corte do próprio térreo ou de fora
        [SerializeField] Light[] groundLights, upperLights; // luzes com sombra de cada andar
        [SerializeField] Transform player;              // quem define o andar (o Daniel); no Start calcula o estado inicial
        [SerializeField] float upThresholdY = 2.7f;     // pé acima disso = sobe para o 2º andar
        [SerializeField] float downThresholdY = 2.5f;   // pé abaixo disso = desce para o térreo (histerese)

        struct Entry
        {
            public Renderer Renderer;
            public ShadowCastingMode Original;
        }

        Transform _player;
        Entry[][] _cache;
        bool _applied;

        public HouseLevel Level { get; private set; }
        public bool IsInside => Level != HouseLevel.Outside;
        /// <summary>Quantas vezes os renderers foram realmente reaplicados (os testes conferem que não é por frame).</summary>
        public int ApplyCount { get; private set; }

        void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        void Start()
        {
            // Estado inicial já pela posição do Daniel (sem piscar a casa inteira no 1º frame)
            bool inside = player != null && GetComponent<BoxCollider>().bounds.Contains(player.position);
            _player = inside ? player : null;
            SetLevel(inside ? LevelFor(true, player.position.y, HouseLevel.Ground, upThresholdY, downThresholdY) : HouseLevel.Outside);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<CharacterController>() == null) return;
            _player = other.transform;
            UpdateLevel(_player.position.y);
        }

        void OnTriggerExit(Collider other)
        {
            if (other.transform != _player) return;
            _player = null;
            SetLevel(HouseLevel.Outside);
        }

        void Update()
        {
            if (_player != null) UpdateLevel(_player.position.y);
        }

        /// <summary>Recalcula o nível pela altura do pé (com histerese) e só reaplica se mudou.</summary>
        public void UpdateLevel(float feetY)
        {
            var wanted = LevelFor(true, feetY, Level, upThresholdY, downThresholdY);
            if (wanted != Level || !_applied) SetLevel(wanted);
        }

        /// <summary>
        /// Nível para a altura do pé. 'current' dá a histerese: no 2º andar só desce abaixo de 'down'; fora dele só sobe acima de 'up'.
        /// </summary>
        public static HouseLevel LevelFor(bool inside, float feetY, HouseLevel current, float up = 2.7f, float down = 2.5f)
        {
            if (!inside) return HouseLevel.Outside;
            if (current == HouseLevel.Upper) return feetY < down ? HouseLevel.Ground : HouseLevel.Upper;
            return feetY > up ? HouseLevel.Upper : HouseLevel.Ground;
        }

        /// <summary>Quais grupos ficam visíveis em cada nível (tabela única, usada também pelos testes).</summary>
        public static bool IsGroupVisible(string group, HouseLevel level)
        {
            switch (group)
            {
                case RoofGroup: return level == HouseLevel.Outside;
                case GroundFrontGroup: return level != HouseLevel.Ground;
                case GroundFrontCutGroup: return level == HouseLevel.Ground;
                case UpperFloorGroup: return level != HouseLevel.Ground;
                case UpperFrontGroup: return level == HouseLevel.Outside;
                case UpperFrontCutGroup: return level == HouseLevel.Upper;
                default: return true;
            }
        }

        /// <summary>Aplica o nível. Se for o mesmo já aplicado, não faz nada.</summary>
        public void SetLevel(HouseLevel level)
        {
            if (_applied && level == Level) return;
            EnsureCache();
            Level = level;
            _applied = true;
            ApplyCount++;
            for (int i = 0; i < GroupNames.Length; i++)
            {
                bool visible = IsGroupVisible(GroupNames[i], level);
                foreach (var e in _cache[i]) Apply(e, visible);
            }
            // forceRenderingOff não mexe em enabled nem no modo de sombra: brilhos e transparência continuam donos deles
            foreach (var go in groundInterior ?? new GameObject[0])
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff = level == HouseLevel.Upper;
            foreach (var l in groundLights ?? new Light[0]) l.enabled = level != HouseLevel.Upper;
            foreach (var l in upperLights ?? new Light[0]) l.enabled = level != HouseLevel.Ground;
        }

        GameObject[] GroupObjects(int index)
        {
            switch (index)
            {
                case 0: return roof;
                case 1: return groundFront;
                case 2: return groundFrontCut;
                case 3: return upperFloor;
                case 4: return upperFront;
                default: return upperFrontCut;
            }
        }

        // Renderers de cada grupo e o modo de sombra original de cada um, lidos uma vez
        void EnsureCache()
        {
            if (_cache != null) return;
            _cache = new Entry[GroupNames.Length][];
            for (int i = 0; i < GroupNames.Length; i++)
            {
                var list = new System.Collections.Generic.List<Entry>();
                foreach (var go in GroupObjects(i) ?? new GameObject[0])
                {
                    if (go == null) continue;
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                        list.Add(new Entry { Renderer = r, Original = r.shadowCastingMode });
                }
                _cache[i] = list.ToArray();
            }
        }

        /// <summary>Visível = renderer ligado e com o modo de sombra original; escondido = só sombra (ou desligado, se não projetava).</summary>
        static void Apply(Entry e, bool visible)
        {
            var r = e.Renderer;
            if (r == null) return;
            if (visible)
            {
                r.enabled = true;
                r.shadowCastingMode = e.Original;
            }
            else if (e.Original == ShadowCastingMode.Off) r.enabled = false;
            else
            {
                r.enabled = true;
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
        }

        /// <summary>O renderer aparece na tela? (ShadowsOnly e desligado contam como escondido.)</summary>
        public static bool IsVisible(Renderer r)
        {
            return r.enabled && !r.forceRenderingOff && r.shadowCastingMode != ShadowCastingMode.ShadowsOnly;
        }
    }
}
