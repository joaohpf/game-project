using System.Collections.Generic;
using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Figurante (Bruna, Gustavo): parado balança na pose dele; WalkTo leva por pontos com a folha de andar, virando a pose
    /// (0 a 7) para a direção do movimento, como na tela. Sem colisão: o caminho é escolhido na cena.
    /// </summary>
    public class SpriteWalker : MonoBehaviour
    {
        [SerializeField] SheetAnimator animator;
        [SerializeField] float speed = 2.6f;
        [SerializeField] int startPose;

        readonly Queue<Vector3> _path = new Queue<Vector3>();
        int? _pose;

        public bool IsWalking => _path.Count > 0;
        public bool Paused { get; set; }      // esperando alguém sair do caminho: não anda e fica parado
        public Vector3 Next => _path.Count > 0 ? _path.Peek() : transform.position;
        public int Pose => _pose ?? startPose;

        public void SetPose(int pose)
        {
            _pose = pose;
            Show(0f);
        }

        void Show(float dt)
        {
            if (animator != null) animator.Show(Pose, IsWalking && !Paused, speed, dt);
        }

        /// <summary>Pose para olhar de 'from' para 'to', na tela da câmera (yaw da Loc01).</summary>
        public static int PoseToward(Vector3 from, Vector3 to)
        {
            var flat = to - from;
            flat.y = 0f;
            if (flat.sqrMagnitude < 1e-4f) return 0;
            CameraGroundAxes.Get(out var fwd, out var right);
            return DanielController.PoseForDirection(new Vector2(Vector3.Dot(flat, right), Vector3.Dot(flat, fwd)));
        }

        public void Teleport(Vector3 position) { _path.Clear(); transform.position = position; }

        public void WalkTo(params Vector3[] points)
        {
            foreach (var p in points) _path.Enqueue(p);
        }

        /// <summary>Anda um passo e anima (Update chama; público para testar sem Play).</summary>
        public void Step(float dt)
        {
            if (_path.Count > 0 && !Paused)
            {
                var goal = _path.Peek();
                var pos = transform.position;
                var next = Vector3.MoveTowards(pos, goal, speed * dt);
                if (next != pos) _pose = PoseToward(pos, goal);
                transform.position = next;
                if ((next - goal).sqrMagnitude < 1e-4f) _path.Dequeue();
            }
            Show(dt);
        }

        void Update() => Step(Time.deltaTime);
    }
}
