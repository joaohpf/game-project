using UnityEngine;

namespace Game.Characters
{
    /// <summary>Direções "para cima" e "para a direita" da tela, projetadas no plano do chão pela câmera principal.</summary>
    public static class CameraGroundAxes
    {
        /// <summary>Sem câmera principal: eixos do mundo.</summary>
        public static void Get(out Vector3 forward, out Vector3 right)
        {
            var cam = Camera.main;
            forward = Vector3.forward;
            right = Vector3.right;
            if (cam == null) return;
            forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;
        }
    }
}
