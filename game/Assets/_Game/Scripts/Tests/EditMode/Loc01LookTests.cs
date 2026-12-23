using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Game.Editor;
using Game.Locations;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode
{
    /// <summary>Visual da Loc01 pela câmera do jogo: grava as vistas em Logs e mede fração escura e tempo de render.</summary>
    public class Loc01LookTests : Loc01SceneFixture
    {
        static void RequireGpu()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Sem GPU (-nographics)");
        }

        static float Luma(Color32 c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

        /// <summary>Luma média dos pixels do sprite do Daniel, num palco isolado (longe da casa) com uma luz pontual a certa distância.</summary>
        static float SpriteLuma(Material material, float lightDistance)
        {
            var origin = new Vector3(0f, 200f, 0f);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.position = origin;
            quad.GetComponent<MeshRenderer>().sharedMaterial = material;
            var camGo = new GameObject("CamPalco");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 0.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.magenta;
            cam.transform.position = origin + Vector3.back * 3f;
            var lightGo = new GameObject("LuzPalco");
            if (lightDistance > 0f)
            {
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 8f;
                light.intensity = 3f;
                lightGo.transform.position = origin + Vector3.back * lightDistance;
            }
            var rt = RenderTexture.GetTemporary(128, 128, 24);
            var old = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(128, 128, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
            float sum = 0f;
            int count = 0;
            foreach (var p in tex.GetPixels32())
            {
                if (p.r > 200 && p.b > 200 && p.g < 60) continue; // fundo magenta
                sum += Luma(p);
                count++;
            }
            cam.targetTexture = null;
            RenderTexture.active = old;
            RenderTexture.ReleaseTemporary(rt);
            foreach (var o in new Object[] { tex, quad, camGo, lightGo }) Object.DestroyImmediate(o);
            Assert.Greater(count, 500, "sprite não apareceu no palco");
            return sum / count;
        }

        [Test]
        public void personagem_parece_adesivo_sem_luz()
        {
            RequireGpu();
            var sprite = Find(Loc01DanielBuilder.DanielName).Find(Loc01DanielBuilder.SpriteName).GetComponent<MeshRenderer>();
            var material = new Material(sprite.sharedMaterial);
            var unlit = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            unlit.SetTexture("_BaseMap", material.GetTexture("_BaseMap"));
            unlit.SetTextureScale("_BaseMap", material.GetTextureScale("_BaseMap"));
            unlit.SetTextureOffset("_BaseMap", material.GetTextureOffset("_BaseMap"));
            unlit.SetFloat("_AlphaClip", 1f);
            unlit.EnableKeyword("_ALPHATEST_ON");

            var lights = Object.FindObjectsByType<Light>().Where(l => l.enabled).ToArray();
            var ambient = (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor);
            var probe = RenderSettings.ambientProbe;
            bool fog = RenderSettings.fog;
            foreach (var l in lights) l.enabled = false;
            RenderSettings.fog = false;
            RenderSettings.ambientSkyColor = RenderSettings.ambientEquatorColor = RenderSettings.ambientGroundColor = Color.black;
            RenderSettings.ambientProbe = default;
            try
            {
                float near = SpriteLuma(material, 1f), far = SpriteLuma(material, 6f), none = SpriteLuma(material, 0f);
                float flat = SpriteLuma(unlit, 0f);
                Debug.Log($"[sprite] perto {near:F0}, longe {far:F0}, sem luz {none:F0}, chapado {flat:F0}");
                Assert.Greater(near, far + 8f, "o sprite não reage à luz");
                Assert.GreaterOrEqual(far, none - 1f);
                Assert.Greater(none, flat * 0.55f, "abaixo do piso: o rosto sumiria");
                Assert.Less(none, flat * 0.85f, "sem luz nenhuma ele não pode ficar igual a um adesivo");
            }
            finally
            {
                foreach (var l in lights) l.enabled = true;
                RenderSettings.fog = fog;
                (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor) = ambient;
                RenderSettings.ambientProbe = probe;
                Object.DestroyImmediate(material);
                Object.DestroyImmediate(unlit);
            }
        }

        /// <summary>Luma média num retângulo (em pixels da imagem) em volta de um ponto do mundo.</summary>
        static float Around(Texture2D tex, Camera cam, Vector3 world, int half)
        {
            var v = cam.WorldToViewportPoint(world);
            Assert.That(v.x, Is.InRange(0f, 1f));
            Assert.That(v.y, Is.InRange(0f, 1f));
            int cx = (int)(v.x * tex.width), cy = (int)(v.y * tex.height);
            float sum = 0f;
            int n = 0;
            for (int y = Mathf.Max(0, cy - half); y < Mathf.Min(tex.height, cy + half); y++)
                for (int x = Mathf.Max(0, cx - half); x < Mathf.Min(tex.width, cx + half); x++) { sum += Luma(tex.GetPixel(x, y)); n++; }
            return sum / n;
        }

        [Test]
        public void interior_sem_volume_tudo_claro()
        {
            RequireGpu();
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            foreach (var (name, pos) in new[] { ("cozinha", Loc01ViewRenderer.Kitchen), ("sala", Loc01ViewRenderer.Living) })
            {
                var tex = Loc01ViewRenderer.Shoot(pos, HouseLevel.Ground);
                cam.targetTexture = null;
                cam.aspect = Loc01ViewRenderer.Width / (float)Loc01ViewRenderer.Height;
                float dark = Loc01ViewRenderer.DarkFraction(tex);
                Assert.That(dark, Is.InRange(0.22f, 0.45f), name + ": fração escura");
                Assert.Greater(Around(tex, cam, pos + Vector3.up * 1.4f, 20), 60f, name + ": rosto escuro");
                if (name == "sala")
                    foreach (var table in new[] { "Distintivo", "Celular" })
                    {
                        var go = GameObject.Find(table);
                        if (go != null) Assert.Greater(Around(tex, cam, go.transform.position, 14), 60f, table + " escuro");
                    }
                cam.ResetAspect();
                Object.DestroyImmediate(tex);
            }
        }

        [Test]
        public void grava_as_vistas_do_jogo()
        {
            RequireGpu();
            string prefix = Environment.GetEnvironmentVariable("LOC01_LOOK") ?? "depois";
            string dir = Path.Combine(Application.dataPath, "../Logs");
            Directory.CreateDirectory(dir);
            var bruna = Find(Loc01BrunaBuilder.BrunaName);
            var brunaHome = bruna.position;
            foreach (var (name, pos, level, talk) in Loc01ViewRenderer.Views)
            {
                if (!talk) bruna.position = brunaHome;
                var partner = talk ? Loc01ViewRenderer.BrunaBeside(pos) : null;
                Texture2D Shoot() => Loc01ViewRenderer.Shoot(pos, level, partner);
                for (int i = 0; i < 3; i++) Object.DestroyImmediate(Shoot()); // aquece shaders e sombras
                var watch = Stopwatch.StartNew();
                for (int i = 0; i < 20; i++) Object.DestroyImmediate(Shoot());
                double ms = watch.Elapsed.TotalMilliseconds / 20;
                var tex = Shoot();
                File.WriteAllBytes(Path.Combine(dir, prefix + "_cozinha2_" + name + ".png"), tex.EncodeToPNG());
                Debug.Log($"[vista] {prefix} {name}: escuro {Loc01ViewRenderer.DarkFraction(tex):P1}, {ms:F1} ms por quadro");
                Object.DestroyImmediate(tex);
            }
            bruna.position = brunaHome;

            // close do examinar (deve continuar igual quando a câmera mudar)
            Loc01ViewRenderer.Shoot(Loc01ViewRenderer.Living, Game.Locations.HouseLevel.Ground);
            var view = Object.FindFirstObjectByType<Game.Examine.ExamineView>();
            var cam = GameObject.Find(Game.Editor.Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            foreach (var (name, source, euler, yaw) in new[]
            {
                ("exame_foto", view.transform.Find(Game.Editor.Loc01ExamineBuilder.PhotoPrototypeName), Vector3.zero, -18f),
                ("exame_distintivo", GameObject.Find("Distintivo").transform, new Vector3(-70f, 0f, 0f), -12f),
            })
            {
                view.Open(source, euler, yaw, name == "exame_foto" ? 6f : 0f, true);
                var tex = Loc01ViewRenderer.Render(cam);
                File.WriteAllBytes(Path.Combine(dir, prefix + "_" + name + ".png"), tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                view.Close();
            }
        }
    }
}
