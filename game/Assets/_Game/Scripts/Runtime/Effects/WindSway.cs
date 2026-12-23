using UnityEngine;

namespace Game.Effects
{
    /// <summary>Balanço leve de vento (copa da árvore, trepadeira): gira o objeto poucos graus em torno do pivô dele, barato (sem shader).</summary>
    public class WindSway : MonoBehaviour
    {
        [SerializeField] float amplitude = 1.2f;
        [SerializeField] float speed = 0.7f;
        [SerializeField] float phase;

        Quaternion _baseRotation;

        public float Amplitude => amplitude;

        /// <summary>Ângulo (graus) do balanço num instante: seno suave com a amplitude dada.</summary>
        public static float AngleAt(float amplitude, float speed, float phase, float time)
        {
            return Mathf.Sin(time * speed + phase) * amplitude;
        }

        void Awake()
        {
            _baseRotation = transform.localRotation;
        }

        void Update()
        {
            float a = AngleAt(amplitude, speed, phase, Time.time);
            float b = AngleAt(amplitude * 0.7f, speed * 1.3f, phase + 1.7f, Time.time);
            transform.localRotation = _baseRotation * Quaternion.Euler(a, 0f, b);
        }
    }
}
