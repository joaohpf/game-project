using UnityEngine;

namespace Game.Cameras
{
    /// <summary>
    /// Câmera isométrica que segue um alvo suavemente, mantendo rotação e distância fixas.
    /// Acompanha a altura do alvo (2º andar) e limita o foco a uma caixa para nunca mostrar o vazio além do terreno.
    /// </summary>
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 focusOffset = new Vector3(0f, 0.8f, 0f);
        [SerializeField] float distance = 24f;
        [SerializeField] float smoothTime = 0.3f; // leve atraso ao seguir o Daniel
        [SerializeField] Vector3 focusMin = new Vector3(-13f, -50f, -6f);
        [SerializeField] Vector3 focusMax = new Vector3(15f, 50f, 6f);

        Vector3 _focus;
        Vector3 _velocity;
        float _kickTime, _kickDuration, _kickAmplitude;

        public float Distance => distance;

        /// <summary>Foco desejado: posição do alvo mais o deslocamento, dentro dos limites.</summary>
        public static Vector3 ClampFocus(Vector3 wanted, Vector3 min, Vector3 max)
        {
            return new Vector3(Mathf.Clamp(wanted.x, min.x, max.x), Mathf.Clamp(wanted.y, min.y, max.y), Mathf.Clamp(wanted.z, min.z, max.z));
        }

        Vector3 Wanted() => ClampFocus(target.position + focusOffset, focusMin, focusMax);

        void OnEnable()
        {
            if (target != null) _focus = Wanted();
        }

        /// <summary>Tranco curto da câmera (ex.: o pulso do Daniel trava): chacoalha e se acalma em 'duration' segundos.</summary>
        public void Kick(float amplitude, float duration)
        {
            _kickAmplitude = amplitude;
            _kickDuration = Mathf.Max(0.01f, duration);
            _kickTime = _kickDuration;
        }

        public bool IsKicking => _kickTime > 0f;

        /// <summary>Deslocamento do tranco no instante t (0 = começo, 1 = fim): vai caindo até zero.</summary>
        public static Vector3 KickOffset(float amplitude, float t, Vector3 right, Vector3 up)
        {
            float fall = (1f - Mathf.Clamp01(t)) * (1f - Mathf.Clamp01(t));
            float wave = Mathf.Sin(t * 60f);
            return (right * wave * 0.6f + up * Mathf.Cos(t * 47f) * 0.4f) * amplitude * fall;
        }

        void LateUpdate()
        {
            if (target == null) return;
            _focus = Vector3.SmoothDamp(_focus, Wanted(), ref _velocity, smoothTime);
            var pos = _focus - transform.forward * distance;
            if (_kickTime > 0f)
            {
                _kickTime -= Time.unscaledDeltaTime;
                pos += KickOffset(_kickAmplitude, 1f - _kickTime / _kickDuration, transform.right, transform.up);
            }
            transform.position = pos;
        }
    }
}
