using UnityEngine;

namespace Game.Props
{
    /// <summary>Porta que gira em torno de um pivô (ex.: porta da geladeira). Abre e fecha animando o ângulo em Y.</summary>
    public class HingedDoor : MonoBehaviour
    {
        [SerializeField] Transform pivot;
        [SerializeField] float openAngle = 100f;
        [SerializeField] float duration = 0.6f;

        float _progress; // 0 fechada, 1 aberta
        bool _wantOpen;

        public bool IsOpen => _wantOpen;
        public bool IsMoving => !Mathf.Approximately(_progress, _wantOpen ? 1f : 0f);
        public float Progress => _progress;
        public float OpenAngle => openAngle;

        public void SetOpen(bool open) => _wantOpen = open;

        /// <summary>Avança a animação (chamado no Update; público para testar sem Play).</summary>
        public void Step(float deltaTime)
        {
            float target = _wantOpen ? 1f : 0f;
            _progress = Mathf.MoveTowards(_progress, target, deltaTime / Mathf.Max(0.01f, duration));
            if (pivot != null) pivot.localRotation = Quaternion.Euler(0f, openAngle * Mathf.SmoothStep(0f, 1f, _progress), 0f);
        }

        void Update() => Step(Time.deltaTime);
    }
}
