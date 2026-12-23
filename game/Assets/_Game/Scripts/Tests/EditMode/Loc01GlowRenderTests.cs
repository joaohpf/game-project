using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using Game.Locations;
using Game.Props;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Renderiza a câmera do jogo (Camera.Render para RenderTexture) com o Daniel perto da mesa da sala e compara o brilho médio dos
    /// pixels sobre Distintivo, Celular e Foto com o brilho ligado vs desligado. Regressão brilho-nao-aparece-na-tela.
    /// Precisa de GPU (não roda com -nographics).
    /// </summary>
    public class Loc01GlowRenderTests : Loc01SceneFixture
    {
        const int W = 1280, H = 720;
        static readonly string[] Names = { "Distintivo", "Celular", "FotoMexico2023" };

        static Camera Cam => Camera.main;

        /// <summary>Renderiza a câmera apontada para a mesa e devolve a textura lida da GPU.</summary>
        internal static Texture2D Shoot()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName);
            var table = Find("Distintivo").position;
            daniel.position = table + new Vector3(-1.4f, 0f, 0.4f);
            // como no jogo: dentro de casa as paredes da frente ficam cortadas e o ambiente é o de dentro
            Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<HouseFacadeToggle>().SetLevel(HouseLevel.Ground);
            Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<InteriorAmbient>().Snap();
            Physics.SyncTransforms();
            var rot = Quaternion.Euler(Game.Editor.Loc01HouseBuilder.CameraPitch, Game.Editor.Loc01HouseBuilder.CameraYaw, 0f);
            var focus = table + new Vector3(0.3f, 0.2f, 0f);
            // 5,5 m com a lente antiga (FOV 32); com outra lente a distância acompanha, para os objetos terem os mesmos pixels
            float distance = 5.5f * Mathf.Tan(Loc01ExamineBuilder.ReferenceFieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(Cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            Cam.transform.SetPositionAndRotation(focus - rot * Vector3.forward * distance, rot);
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
            var old = RenderTexture.active;
            Cam.targetTexture = rt;
            Cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            Cam.targetTexture = null;
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>Retângulo (em pixels) que cobre os renderers do objeto, sem o halo.</summary>
        static RectInt PixelRect(Transform t)
        {
            var b = t.GetComponentsInChildren<Renderer>().Where(r => r.GetComponent<GlowIgnore>() == null || r.name != Loc01DetailProps.AuraName)
                .Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
            float x0 = 1f, x1 = 0f, y0 = 1f, y1 = 0f;
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var v = Cam.WorldToViewportPoint(corner);
                x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y);
            }
            int px = Mathf.Clamp(Mathf.FloorToInt(x0 * W), 0, W - 1), py = Mathf.Clamp(Mathf.FloorToInt(y0 * H), 0, H - 1);
            return new RectInt(px, py, Mathf.Max(1, Mathf.Min(W - px, Mathf.CeilToInt((x1 - x0) * W))), Mathf.Max(1, Mathf.Min(H - py, Mathf.CeilToInt((y1 - y0) * H))));
        }

        static float MeanLuma(Texture2D tex, RectInt r)
        {
            var px = tex.GetPixels(r.x, r.y, r.width, r.height);
            return px.Average(c => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b);
        }

        static void SetGlows(bool on)
        {
            foreach (var n in Names)
            {
                var g = Find(n).GetComponent<PulseGlow>();
                g.SetOn(on);
                if (on) g.Tick(Mathf.PI / 2f / 2.2f); // pico do pulso (sin = 1)
            }
        }

        [Test]
        public void brilho_aparece_na_tela_distintivo_celular_e_foto()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                Assert.Ignore("Sem GPU (-nographics)");
            SetGlows(false);
            var off = Shoot();
            SetGlows(true);
            var on = Shoot();
            string dir = Path.Combine(Application.dataPath, "../Logs");
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, "brilho_off.png"), off.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(dir, "brilho_on.png"), on.EncodeToPNG());
            SetGlows(false);
            foreach (var n in Names)
            {
                var rect = PixelRect(Find(n));
                float a = MeanLuma(off, rect), b = MeanLuma(on, rect);
                Debug.Log($"[brilho] {n}: desligado {a:F3} ligado {b:F3} (+{(b / Mathf.Max(0.001f, a) - 1f) * 100f:F0}%) retangulo {rect}");
                Assert.Greater(b, a * 1.15f, n + ": o brilho ligado tem que ficar visivelmente mais claro que desligado (+15%)");
            }
        }
    }
}
