using UnityEngine;

namespace Game.Props
{
    /// <summary>Gaveta que desliza para fora (o que estiver dentro é filho dela e vai junto).</summary>
    public class SlidingDrawer : MonoBehaviour
    {
        public const float Seconds = 0.5f;

        [SerializeField] Vector3 openOffset;

        Vector3 _closed;
        float _progress, _goal;
        bool _started;

        public bool IsOpen => _goal > 0f;
        public bool IsMoving => !Mathf.Approximately(_progress, _goal);
        public Vector3 OpenOffset => openOffset;

        public void Open()
        {
            Remember();
            _goal = 1f;
        }

        void Remember()
        {
            if (_started) return;
            _closed = transform.position;
            _started = true;
        }

        public void Step(float dt)
        {
            if (!IsMoving) return;
            Remember();
            _progress = Mathf.MoveTowards(_progress, _goal, dt / Seconds);
            transform.position = _closed + openOffset * Mathf.SmoothStep(0f, 1f, _progress);
        }

        void Update() => Step(Time.deltaTime);
    }
}
