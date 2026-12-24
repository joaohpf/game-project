using UnityEngine;

namespace Game.Props
{
    /// <summary>Giro lento em torno do eixo vertical (o móbile). Parado com Speed = 0.</summary>
    public class Spin : MonoBehaviour
    {
        [SerializeField] Transform turning;

        public float Speed { get; set; }
        public Transform Turning => turning;

        void Update()
        {
            if (Speed != 0f) turning.Rotate(0f, Speed * Time.deltaTime, 0f, Space.Self);
        }
    }
}
