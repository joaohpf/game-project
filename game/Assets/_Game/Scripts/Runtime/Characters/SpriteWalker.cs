using System.Collections.Generic;
using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Move um personagem de sprite parado (Bruna) por pontos, sem folha de andar: desliza com uma balançada vertical
    /// (passinhos) e vira a pose (0 a 7) para a direção do movimento, como na tela. Sem colisão: o caminho é escolhido na cena.
    /// SUPOSIÇÃO: a Bruna ainda não tem folha de andar; quando tiver, trocar a balançada pelo ciclo de quadros.
    /// </summary>
    public class SpriteWalker : MonoBehaviour
    {
        [SerializeField] Renderer spriteRenderer;
        [SerializeField] float speed = 2.6f;
        [SerializeField] float bobHeight = 0.045f;
        [SerializeField] float bobRate = 9f;

        readonly Queue<Vector3> _path = new Queue<Vector3>();
        MaterialPropertyBlock _block;
        Vector3 _spriteBase;
        float _clock;

        public bool IsWalking => _path.Count > 0;
        public int Pose { get; private set; }

        void Awake()
        {
            if (spriteRenderer != null) _spriteBase = spriteRenderer.transform.localPosition;
        }

        public void SetPose(int pose)
        {
            if (spriteRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            Pose = pose;
            DanielController.SetPose(spriteRenderer, pose, _block);
        }

        /// <summary>Pose para olhar de 'from' para 'to', na tela da câmera (yaw da Loc01).</summary>
        public static int PoseToward(Vector3 from, Vector3 to)
        {
            var cam = Camera.main;
            var flat = to - from;
            flat.y = 0f;
            if (flat.sqrMagnitude < 1e-4f) return 0;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cam != null)
            {
                fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;
            }
            return DanielController.PoseForDirection(new Vector2(Vector3.Dot(flat, right), Vector3.Dot(flat, fwd)));
        }

        public void Teleport(Vector3 position) { _path.Clear(); transform.position = position; }

        public void WalkTo(params Vector3[] points)
        {
            foreach (var p in points) _path.Enqueue(p);
        }

        /// <summary>Anda um passo (Update chama; público para testar sem Play).</summary>
        public void Step(float dt)
        {
            if (_path.Count == 0)
            {
                if (spriteRenderer != null) spriteRenderer.transform.localPosition = _spriteBase;
                return;
            }
            var goal = _path.Peek();
            var pos = transform.position;
            var next = Vector3.MoveTowards(pos, goal, speed * dt);
            if (next != pos) SetPose(PoseToward(pos, goal));
            transform.position = next;
            _clock += dt * bobRate;
            if (spriteRenderer != null) spriteRenderer.transform.localPosition = _spriteBase + Vector3.up * Mathf.Abs(Mathf.Sin(_clock)) * bobHeight;
            if ((next - goal).sqrMagnitude < 1e-4f) _path.Dequeue();
        }

        void Update() => Step(Time.deltaTime);
    }
}
