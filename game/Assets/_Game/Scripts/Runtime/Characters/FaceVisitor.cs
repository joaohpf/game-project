using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Figurante que se vira para o lado em que o Daniel chega (perfil direito ou esquerdo na tela) e volta à pose dele quando
    /// o Daniel se afasta. Não anda.
    /// </summary>
    [RequireComponent(typeof(SpriteWalker))]
    public class FaceVisitor : MonoBehaviour
    {
        public const int RightPose = 2, LeftPose = 6;
        const float FloorTolerance = 1.5f;
        const float DeadZone = 0.15f; // Daniel bem na frente ou atrás: fica como está, sem piscar de um lado para o outro

        [SerializeField] float range = 1.3f;
        [SerializeField] int restPose = RightPose;

        SpriteWalker _walker;

        public Transform Visitor { get; set; }

        void Update() => Tick();

        /// <summary>Um quadro (público para testar sem Play).</summary>
        public void Tick()
        {
            if (_walker == null) _walker = GetComponent<SpriteWalker>();
            if (Visitor == null)
            {
                var daniel = FindFirstObjectByType<DanielController>();
                if (daniel == null) return;
                Visitor = daniel.transform;
            }
            var d = Visitor.position - transform.position;
            bool near = Mathf.Abs(d.y) < FloorTolerance && d.x * d.x + d.z * d.z <= range * range;
            int pose = restPose;
            if (near)
            {
                CameraGroundAxes.Get(out _, out var right);
                float side = Vector3.Dot(d, right);
                pose = Mathf.Abs(side) < DeadZone ? _walker.Pose : side > 0f ? RightPose : LeftPose;
            }
            if (pose != _walker.Pose) _walker.SetPose(pose);
        }
    }
}
