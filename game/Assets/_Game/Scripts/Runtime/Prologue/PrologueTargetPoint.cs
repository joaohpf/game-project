using UnityEngine;

namespace Game.Prologue
{
    /// <summary>Ponto de interação do prólogo: tipo do alvo e raio (o prompt só aparece e E/F só valem perto).</summary>
    public class PrologueTargetPoint : MonoBehaviour
    {
        [SerializeField] PrologueTarget kind;
        [SerializeField] float radius = 1.3f;

        public PrologueTarget Kind => kind;
        public float Radius => radius;

        /// <summary>
        /// Peso da distância em profundidade (z) na escolha do alvo. Distintivo, Celular e Foto ficam em fila na mesa e o celular está um
        /// pouco atrás da linha dos outros dois: com distância pura ele nunca era o mais próximo de quem chega pela frente
        /// (bug celular-nao-examina). Quem anda de lado escolhe o objeto pelo x; o raio continua sendo a distância real.
        /// </summary>
        public const float DepthWeight = 0.35f;

        /// <summary>Alvo mais próximo (distância no plano do chão, z com peso reduzido) dentro do próprio raio; None se não houver.</summary>
        public static PrologueTarget Nearest(PrologueTargetPoint[] points, Vector3 from)
        {
            var best = PrologueTarget.None;
            float bestDist = float.MaxValue;
            foreach (var p in points)
            {
                if (p == null) continue;
                var d = p.transform.position - from;
                d.y = 0f;
                float dist = d.magnitude;
                float rank = Mathf.Sqrt(d.x * d.x + d.z * d.z * DepthWeight * DepthWeight);
                if (dist <= p.radius && rank < bestDist) { bestDist = rank; best = p.kind; }
            }
            return best;
        }
    }
}
