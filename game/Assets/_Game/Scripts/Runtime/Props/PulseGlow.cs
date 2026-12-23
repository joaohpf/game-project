using UnityEngine;

namespace Game.Props
{
    /// <summary>
    /// Brilho leve e pulsante em objetos de tutorial (os 3 da mesa de centro): emissão suave por MaterialPropertyBlock, sem luz extra.
    /// Só para objetos que o jogo quer destacar. Pistas ocultas NUNCA usam isto.
    /// </summary>
    public class PulseGlow : MonoBehaviour
    {
        [SerializeField] Color color = new Color(1f, 0.9f, 0.6f);
        [SerializeField] float minIntensity = 1.2f;
        [SerializeField] float maxIntensity = 4f;
        [SerializeField] float speed = 2.2f;
        [SerializeField, Tooltip("Halo (quad) atrás do objeto: gira para a câmera e pulsa junto.")] Transform aura;
        [SerializeField] float auraAlpha = 0.9f;
        [SerializeField, Tooltip("Tamanho do halo em metros do mundo (independe da escala do objeto).")] float auraSize = 1.0f;
        [SerializeField, Tooltip("Altura do centro do halo acima da origem do objeto, em metros do mundo.")] float auraHeight = 0.1f;

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        Renderer[] _renderers;       // sem os marcados com GlowIgnore
        Renderer _auraRenderer;
        MaterialPropertyBlock _block;
        MaterialPropertyBlock _auraBlock;
        bool _on = true;

        public float MaxIntensity => maxIntensity;
        public bool On => _on;

        public const float DimmedFactor = 0.10f; // brilho dos outros objetos quando um está selecionado
        public const float TransitionTime = 0.15f;
        Vector2 _highlight = Vector2.one, _highlightTarget = Vector2.one; // x = emissão, y = halo
        public Transform Aura => aura;

        public static float IntensityAt(float time, float min, float max, float speed) => Mathf.Lerp(min, max, 0.5f + 0.5f * Mathf.Sin(time * speed));

        /// <summary>Fatores sobre a emissão e o halo (1 = brilho normal); a mudança é suave.</summary>
        public void SetHighlight(float emission, float halo) => _highlightTarget = new Vector2(emission, halo);

        public void AdvanceHighlight(float dt)
        {
            float step = dt * (1f - DimmedFactor) / TransitionTime;
            _highlight.x = Mathf.MoveTowards(_highlight.x, _highlightTarget.x, step);
            _highlight.y = Mathf.MoveTowards(_highlight.y, _highlightTarget.y, step);
        }

        public void SetOn(bool on)
        {
            if (on && !_on) _highlight = _highlightTarget; // reacende já no nível certo, sem piscar
            _on = on;
            if (!on) Apply(0f);
            if (aura != null) aura.gameObject.SetActive(on);
        }

        void Apply(float intensity)
        {
            if (_renderers == null)
            {
                _renderers = System.Array.FindAll(GetComponentsInChildren<Renderer>(), x => x.GetComponent<GlowIgnore>() == null);
                _block = new MaterialPropertyBlock();
            }
            foreach (var r in _renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_block);
                _block.SetColor(EmissionColor, color * intensity);
                r.SetPropertyBlock(_block);
            }
        }

        void Update()
        {
            AdvanceHighlight(Time.deltaTime);
            Tick(Time.time);
        }

        /// <summary>Aplica o brilho do instante 'time' (o Update usa Time.time; os testes de render usam o pico).</summary>
        public void Tick(float time)
        {
            if (!_on) return;
            float k = IntensityAt(time, minIntensity, maxIntensity, speed);
            Apply(k * _highlight.x);
            if (aura != null) UpdateAura(k / Mathf.Max(0.01f, maxIntensity));
        }

        /// <summary>Gira o halo para a câmera e pulsa a transparência.</summary>
        void UpdateAura(float k)
        {
            var cam = Camera.main;
            if (cam != null) aura.rotation = cam.transform.rotation;
            // posição e tamanho em metros do mundo, mesmo que o objeto (ex.: a moldura da foto) tenha escala própria
            aura.position = transform.position + Vector3.up * auraHeight;
            var parentScale = aura.parent != null ? aura.parent.lossyScale : Vector3.one;
            aura.localScale = new Vector3(auraSize / Mathf.Max(0.0001f, parentScale.x), auraSize / Mathf.Max(0.0001f, parentScale.y), 1f);
            if (_auraRenderer == null) _auraRenderer = aura.GetComponent<Renderer>();
            var r = _auraRenderer;
            if (r == null) return;
            if (_auraBlock == null) _auraBlock = new MaterialPropertyBlock();
            r.GetPropertyBlock(_auraBlock);
            _auraBlock.SetColor("_Color", new Color(color.r, color.g, color.b, auraAlpha * Mathf.Lerp(0.5f, 1f, k) * _highlight.y));
            r.SetPropertyBlock(_auraBlock);
        }

        void OnDisable() => Apply(0f);
    }

}
