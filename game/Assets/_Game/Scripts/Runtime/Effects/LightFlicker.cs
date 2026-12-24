using UnityEngine;

namespace Game.Effects
{
    /// <summary>Luz que pisca devagar (brasa da churrasqueira): intensidade = base x (1 +- amplitude), por ruído suave.</summary>
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] float baseIntensity = 6f;
        [SerializeField, Range(0f, 1f)] float amplitude = 0.2f;
        [SerializeField] float speed = 2.2f;

        Light _light;
        float _seed;

        public float Amplitude => amplitude;
        public float BaseIntensity { get => baseIntensity; set => baseIntensity = value; }

        /// <summary>Intensidade para um instante (ruído de Perlin 0..1 centrado em 0,5).</summary>
        public static float IntensityAt(float baseIntensity, float amplitude, float noise01)
        {
            return baseIntensity * (1f + amplitude * (noise01 * 2f - 1f));
        }

        void Awake()
        {
            _light = GetComponent<Light>();
            _seed = Random.value * 100f;
        }

        void Update()
        {
            float n = Mathf.PerlinNoise(_seed, Time.time * speed) * 0.6f + Mathf.PerlinNoise(_seed + 17f, Time.time * speed * 3.1f) * 0.4f;
            _light.intensity = IntensityAt(baseIntensity, amplitude, n);
        }
    }
}
