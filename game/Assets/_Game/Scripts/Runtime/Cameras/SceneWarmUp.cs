using Game.Locations;
using UnityEngine;

namespace Game.Cameras
{
    /// <summary>
    /// No começo da cena desenha a casa inteira uma vez, fora da tela: os três cortes (fora, térreo e 2º andar) e os materiais
    /// fantasma do OcclusionFader. Sem isso, o que aparecia pela primeira vez (subir a escada, algo tapando o Daniel) era
    /// carregado na hora e o jogo engasgava na primeira passada.
    /// </summary>
    [DefaultExecutionOrder(300)] // depois do HouseFacadeToggle e do OcclusionFader se prepararem
    [RequireComponent(typeof(Camera))]
    public class SceneWarmUp : MonoBehaviour
    {
        // de bem alto e com lente aberta: a casa, o quintal e a rua cabem na mesma imagem
        static readonly Vector3 Eye = new Vector3(2f, 26f, -22f), LookAt = new Vector3(2f, 0f, 0f);
        const float WideFieldOfView = 90f;

        [SerializeField] HouseFacadeToggle house;

        public bool Done { get; private set; }

        void Start()
        {
            var cam = GetComponent<Camera>();
            var position = transform.position;
            var rotation = transform.rotation;
            float fieldOfView = cam.fieldOfView;
            var target = cam.targetTexture;
            var level = house.Level;
            var small = RenderTexture.GetTemporary(64, 64, 24);

            transform.position = Eye;
            transform.LookAt(LookAt);
            cam.fieldOfView = WideFieldOfView;
            cam.targetTexture = small;
            foreach (var each in new[] { HouseLevel.Upper, HouseLevel.Ground, HouseLevel.Outside })
            {
                house.SetLevel(each);
                cam.Render();
            }
            var fader = GetComponent<OcclusionFader>();
            if (fader != null) fader.DrawGhosts(cam.Render);

            house.SetLevel(level);
            cam.targetTexture = target;
            cam.fieldOfView = fieldOfView;
            transform.SetPositionAndRotation(position, rotation);
            RenderTexture.ReleaseTemporary(small);
            Done = true;
        }
    }
}
