using Game.Cameras;
using Game.Editor;
using Game.Locations;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Renderiza a câmera do jogo como o FollowCamera a poria para um Daniel num ponto (1920x1080), com o corte da casa daquele andar.</summary>
    public static class Loc01ViewRenderer
    {
        public const int Width = 1920, Height = 1080;

        public static Vector3 Kitchen => GameObject.Find("AlvoGeladeira").transform.position + new Vector3(1.2f, 0.03f, -0.6f);
        public static Vector3 Living => GameObject.Find("Distintivo").transform.position is var t ? new Vector3(t.x - 0.4f, 0.03f, t.z - 1.1f) : default;
        public static Vector3 Yard => new Vector3(12.0f, 0.03f, 2.2f);

        public static (string name, Vector3 pos, HouseLevel level, bool talk)[] Views => new[]
        {
            ("geladeira", Kitchen, HouseLevel.Ground, false),
            ("mesa_escada", new Vector3(-5.6f, 0.03f, 0.3f), HouseLevel.Ground, false),
            ("pia", new Vector3(-4.4f, 0.03f, 2.1f), HouseLevel.Ground, false),
            ("conversa", new Vector3(-1.2f, 0.03f, 0.2f), HouseLevel.Ground, true),
            ("sala", Living, HouseLevel.Ground, false),
            ("quintal", Yard, HouseLevel.Outside, false),
        };

        /// <summary>Bruna ao lado do Daniel, como na conversa.</summary>
        public static Transform BrunaBeside(Vector3 danielPos)
        {
            var bruna = GameObject.Find(Loc01BrunaBuilder.BrunaName).transform;
            bruna.position = danielPos + new Vector3(0.9f, 0f, 0.3f);
            return bruna;
        }

        /// <summary>Põe Daniel, câmera, corte da casa e OcclusionFader como estariam no jogo; devolve a imagem.</summary>
        public static Texture2D Shoot(Vector3 danielPos, HouseLevel level, Transform partner = null)
        {
            var daniel = GameObject.Find(Loc01DanielBuilder.DanielName).transform;
            var cam = GameObject.Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            daniel.position = danielPos;
            GameObject.Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<HouseFacadeToggle>().SetLevel(level);
            var focus = danielPos + new Vector3(0f, 0.8f, 0f);
            float talk = 0f;
            if (partner != null) { talk = 1f; focus += (partner.position - danielPos) * 0.5f; }
            cam.GetComponent<FollowCamera>().PoseFor(focus, level == HouseLevel.Outside ? 0f : 1f, talk, out var position, out var rotation);
            cam.transform.SetPositionAndRotation(position, rotation);
            Physics.SyncTransforms();
            var fader = cam.GetComponent<OcclusionFader>();
            for (int i = 0; i < 3; i++) fader.Tick(1f);
            return Render(cam);
        }

        public static Texture2D Render(Camera cam)
        {
            var rt = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32);
            var old = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Fração dos pixels com brilho (luma) abaixo de 0,2.</summary>
        public static float DarkFraction(Texture2D tex)
        {
            var px = tex.GetPixels32();
            int dark = 0;
            foreach (var p in px)
                if (0.2126f * p.r + 0.7152f * p.g + 0.0722f * p.b < 51f) dark++;
            return dark / (float)px.Length;
        }
    }
}
