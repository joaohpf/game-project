using Game.Locations;
using UnityEngine;

namespace Game.Cameras
{
    /// <summary>
    /// Câmera isométrica que segue um alvo suavemente, mantendo rotação e distância fixas.
    /// Dentro de casa chega mais perto; numa conversa aproxima devagar e enquadra os dois.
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

        [SerializeField] HouseFacadeToggle house; // diz se o alvo está dentro de casa
        [SerializeField] float indoorDistance = 5f;
        [SerializeField] float indoorPitch = 23f;

        public const float TalkZoom = 0.86f;     // fração da distância na conversa
        public const float TalkRange = 4f;       // só enquadra quem está perto
        const float IndoorTime = 0.6f, TalkTime = 0.9f, ShotTime = 0.25f;

        Transform _partner, _lastPartner;
        float _indoor, _indoorVelocity, _talk, _talkVelocity, _outdoorPitch;
        bool _snapped;

        /// <summary>Começa (ou termina, com null) o enquadramento de uma conversa.</summary>
        public void SetConversation(Transform partner) => _partner = partner;

        bool _hasShot;
        Vector3 _shotPosition;
        Quaternion _shotRotation;
        float _shot, _shotVelocity;

        /// <summary>Plano fixo da cena (parede a pintar, beijo): a câmera desliza até ele e volta com ClearShot.</summary>
        public void SetShot(Vector3 position, Quaternion rotation)
        {
            _shotPosition = position;
            _shotRotation = rotation;
            _hasShot = true;
        }

        public void ClearShot() => _hasShot = false;
        public bool HasShot => _hasShot;

        /// <summary>Posição e rotação para um foco: 'indoor' e 'talk' de 0 a 1.</summary>
        public void PoseFor(Vector3 focus, float indoor, float talk, out Vector3 position, out Quaternion rotation)
        {
            if (!_snapped) _outdoorPitch = transform.eulerAngles.x;
            _snapped = true;
            rotation = Quaternion.Euler(Mathf.Lerp(_outdoorPitch, indoorPitch, indoor), transform.eulerAngles.y, 0f);
            float d = Mathf.Lerp(distance, indoorDistance, indoor) * Mathf.Lerp(1f, TalkZoom, talk);
            position = focus - rotation * Vector3.forward * d;
        }

        float Indoor() => house != null && house.IsInside ? 1f : 0f;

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
            _indoor = -1f; // acerta no primeiro quadro, sem deslizar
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
            if (_indoor < 0f) _indoor = Indoor();
            _indoor = Mathf.SmoothDamp(_indoor, Indoor(), ref _indoorVelocity, IndoorTime);
            bool talking = _partner != null && (_partner.position - target.position).sqrMagnitude < TalkRange * TalkRange;
            if (talking) _lastPartner = _partner;
            _talk = Mathf.SmoothDamp(_talk, talking ? 1f : 0f, ref _talkVelocity, TalkTime);
            var focus = _focus;
            if (_lastPartner != null) focus += (_lastPartner.position - target.position) * (0.5f * _talk);
            PoseFor(focus, _indoor, _talk, out var pos, out var rotation);
            _shot = Mathf.SmoothDamp(_shot, _hasShot ? 1f : 0f, ref _shotVelocity, ShotTime);
            if (_shot > 0.001f)
            {
                pos = Vector3.Lerp(pos, _shotPosition, _shot);
                rotation = Quaternion.Slerp(rotation, _shotRotation, _shot);
            }
            transform.rotation = rotation;
            if (_kickTime > 0f)
            {
                _kickTime -= Time.unscaledDeltaTime;
                pos += KickOffset(_kickAmplitude, 1f - _kickTime / _kickDuration, transform.right, transform.up);
            }
            transform.position = pos;
        }
    }
}
