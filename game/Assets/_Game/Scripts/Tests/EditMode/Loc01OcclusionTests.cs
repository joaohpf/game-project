using System.Collections.Generic;
using System.Linq;
using Game.Cameras;
using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Regressões da câmera na casa: escada tapando o Daniel, ponto de nascer visível e parede/laje reaparecendo no térreo.</summary>
    public class Loc01OcclusionTests : Loc01SceneFixture
    {
        static Camera Cam => Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();

        /// <summary>Posição da câmera como o FollowCamera a põe para um Daniel nesse ponto.</summary>
        static Vector3 CameraFor(Vector3 danielPos)
        {
            // todos os pontos destes testes são dentro de casa
            var rot = Quaternion.Euler(Loc01HouseBuilder.IndoorCameraPitch, Loc01HouseBuilder.CameraYaw, 0f);
            return danielPos + new Vector3(0f, 0.8f, 0f) - rot * Vector3.forward * Loc01HouseBuilder.IndoorCameraDistance;
        }

        /// <summary>Põe Daniel e câmera no ponto, roda o fader e devolve tudo no fim.</summary>
        static void WithDanielAt(Vector3 pos, System.Action<OcclusionFader, Camera> check)
        {
            var daniel = Find(Loc01DanielBuilder.DanielName);
            var cam = Cam;
            var fader = cam.GetComponent<OcclusionFader>();
            var oldDaniel = daniel.position;
            var oldCam = cam.transform.position;
            try
            {
                daniel.position = pos;
                cam.transform.position = CameraFor(pos);
                for (int i = 0; i < 4; i++) fader.Tick(1f);
                check(fader, cam);
            }
            finally
            {
                daniel.position = oldDaniel;
                cam.transform.position = oldCam;
                for (int i = 0; i < 4; i++) fader.Tick(1f);
            }
        }

        /// <summary>Regressão: desligar o fader deixava a porta que tinha sumido invisível para sempre.</summary>
        [Test]
        public void desligar_o_fader_devolve_a_porta_que_sumiu()
        {
            var doors = Find(Loc01DoorBuilder.BedroomDoorName).GetComponentsInChildren<MeshRenderer>(true);
            Toggle().SetLevel(HouseLevel.Upper);
            WithDanielAt(new Vector3(Loc01Plan.BedroomDoorX - 0.3f, Loc01Util.UpperFloorY, 0.95f), (fader, cam) =>
            {
                Assert.IsTrue(doors.Any(r => r.forceRenderingOff), "A porta some com o Daniel atrás dela");
                // fora do Play o Unity não chama OnDisable sozinho
                typeof(OcclusionFader).GetMethod("OnDisable", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(fader, null);
                Assert.IsFalse(doors.Any(r => r.forceRenderingOff));
            });
        }

        static Bounds FridgeBounds()
        {
            var rs = Find(Loc01KitchenBuilder.FridgeName).GetComponentsInChildren<MeshRenderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        static Vector3[] NearFridge() => new[]
        {
            Find("AlvoGeladeira").position, Loc01DanielBuilder.StartPosition,
            new Vector3(-5.6f, 0.03f, 0.9f), new Vector3(-5.0f, 0.03f, 1.9f), new Vector3(-6.3f, 0.03f, 1.1f),
        };

        [Test]
        public void lag_perto_da_geladeira_projeta_pouco()
        {
            int far = 0;
            WithDanielAt(new Vector3(-1.5f, 0.03f, 0f), (fader, cam) => { fader.Tick(0.016f); far = fader.RayTestsLastTick; });
            Assert.Greater(far, 0);
            foreach (var pos in NearFridge())
                WithDanielAt(pos, (fader, cam) =>
                {
                    fader.Tick(0.016f);
                    Debug.Log($"[fader] longe {far} testes de raio, perto {fader.RayTestsLastTick} em {pos}");
                    Assert.LessOrEqual(fader.RayTestsLastTick, far * 3, "Testes de raio demais perto da geladeira em " + pos);
                });
        }

        /// <summary>Fração de uma grade fina de pontos (no corpo do Daniel) que a caixa esconde: medida independente da amostragem do fader.</summary>
        static float Coverage(Camera cam, Vector3 danielPos, Bounds b)
        {
            int hit = 0, total = 0;
            for (float y = 0.15f; y <= 1.75f; y += 0.1f)
                for (float x = -0.3f; x <= 0.3f; x += 0.1f, total++)
                {
                    var p = danielPos + Vector3.up * y + cam.transform.right * x;
                    if (OcclusionFader.Blocks(cam.transform.position, p, b, 0.35f)) hit++;
                }
            return hit / (float)total;
        }

        static IEnumerable<MeshRenderer> Candidates(OcclusionFader fader)
        {
            var roots = new SerializedObject(fader).FindProperty("candidateRoots");
            return Enumerable.Range(0, roots.arraySize).SelectMany(i => ((Transform)roots.GetArrayElementAtIndex(i).objectReferenceValue).GetComponentsInChildren<MeshRenderer>())
                .Where(r => r.enabled && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly);
        }

        [Test]
        public void armario_da_cozinha_fica_invisivel()
        {
            Toggle().SetLevel(HouseLevel.Ground);
            try
            {
                var spots = NearFridge().Concat(new[] { new Vector3(-5.0f, 0.03f, 2.3f), new Vector3(-4.4f, 0.03f, 2.1f), new Vector3(-5.4f, 0.03f, 2.1f), new Vector3(-1.5f, 0.03f, 0f) });
                foreach (var pos in spots)
                    WithDanielAt(pos, (fader, cam) =>
                    {
                        foreach (var name in new[] { "ArmarioAltoEsquerdo", "ArmarioAltoDireito", "Coifa", "Azulejos" })
                            Assert.IsFalse(Find(name).GetComponentsInChildren<MeshRenderer>().Any(fader.IsFaded), name + " ficou transparente com o Daniel em " + pos);
                        Assert.IsFalse(Find(Loc01KitchenBuilder.FridgeName).GetComponentsInChildren<MeshRenderer>().Any(fader.IsFaded), "A geladeira virou fantasma");
                    });
            }
            finally { Toggle().SetLevel(HouseLevel.Outside); }
        }

        [Test]
        public void armario_da_cozinha_fica_invisivel_mas_o_que_tapa_continua_transparente()
        {
            Toggle().SetLevel(HouseLevel.Ground);
            try
            {
                int hidden = 0;
                var spots = new[] { new Vector3(-3.0f, 0.03f, -0.6f), new Vector3(-4.4f, 0.03f, -3.0f), new Vector3(0.2f, 0.03f, -3.0f), new Vector3(-0.5f, 0.03f, -0.4f), new Vector3(-2.0f, 0.03f, 0.4f), new Vector3(-1.5f, 0.03f, 0f) };
                foreach (var pos in spots.Concat(NearFridge()))
                    WithDanielAt(pos, (fader, cam) =>
                    {
                        foreach (var r in Candidates(fader))
                        {
                            if (r.bounds.min.z >= Loc01Plan.FaderBackZ || r.bounds.max.x <= Loc01Plan.FaderBackX || r.transform.IsChildOf(Find(Loc01KitchenBuilder.FridgeName))) continue;
                            if (r.bounds.Contains(pos + Vector3.up * 0.05f) || Coverage(cam, pos, r.bounds) < 0.3f) continue;
                            hidden++;
                            Assert.IsTrue(fader.IsFaded(r), $"{r.transform.parent.name}/{r.name} tapa o Daniel em {pos} e ficou opaco");
                        }
                        Assert.LessOrEqual(fader.BlockingCount, 60, "Transparente demais em " + pos);
                    });
                Assert.Greater(hidden, 0, "Nenhum ponto de teste tem algo na frente do Daniel");
            }
            finally { Toggle().SetLevel(HouseLevel.Outside); }
        }

        [Test]
        public void EscadaNaoEhCandidataDoFader() // escada-fica-opaca (pedido do usuário: ela não fica mais transparente)
        {
            var stair = Find(Loc01StairBuilder.StairName);
            var roots = new SerializedObject(Cam.GetComponent<OcclusionFader>()).FindProperty("candidateRoots");
            for (int i = 0; i < roots.arraySize; i++)
            {
                var root = roots.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                Assert.IsFalse(root != null && (root == stair || stair.IsChildOf(root) || root.IsChildOf(stair)), "A escada está entre os candidatos do OcclusionFader");
            }
        }

        /// <summary>Algum renderer da escada cruza o segmento câmera-alvo? (por caixa de limites: conservador)</summary>
        static string StairRendererOnTheWay(Vector3 from, Vector3 to)
        {
            var dir = to - from;
            float len = dir.magnitude;
            var ray = new Ray(from, dir / len);
            foreach (var r in Find(Loc01StairBuilder.StairName).GetComponentsInChildren<MeshRenderer>())
                if (r.bounds.IntersectRay(ray, out float d) && d < len) return r.name;
            return null;
        }

        [Test]
        public void EscadaNaoCruzaRaioDaCameraAteODanielNaCozinha() // escada-tapa-daniel, daniel-nasce-visivel
        {
            var spots = new[] { Loc01DanielBuilder.StartPosition, new Vector3(-4.6f, 0.03f, 0.9f), new Vector3(-3.4f, 0.03f, 0.6f), new Vector3(-5.7f, 0.03f, -3.0f),
                                new Vector3(-5.6f, 0.03f, 0.0f), new Vector3(-3.0f, 0.03f, 2.2f), new Vector3(-6.0f, 0.03f, 1.8f) };
            foreach (var p in spots)
            {
                var camPos = CameraFor(p);
                foreach (float y in new[] { 0.1f, 0.9f, 1.7f })
                    Assert.IsNull(StairRendererOnTheWay(camPos, p + Vector3.up * y), "Escada entre a câmera e o Daniel em " + p + " (y " + y + "): " + StairRendererOnTheWay(camPos, p + Vector3.up * y));
            }
        }

        [Test]
        public void EscadaNaoCruzaRaioDaCameraAteOsCantosDaGeladeira()
        {
            var b = FridgeBounds();
            foreach (var p in new[] { Find("AlvoGeladeira").position, Loc01DanielBuilder.StartPosition })
            {
                var camPos = CameraFor(p);
                for (int i = 0; i < 8; i++)
                {
                    var corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Assert.IsNull(StairRendererOnTheWay(camPos, corner), "Escada entre a câmera e o canto " + i + " da geladeira (Daniel em " + p + "): " + StairRendererOnTheWay(camPos, corner));
                }
            }
        }

        [Test]
        public void FurnitureBehindDanielStaysOpaque()
        {
            var pos = new Vector3(-1.5f, 0.03f, 0f); // longe da geladeira
            WithDanielAt(pos, (fader, cam) =>
            {
                float dDaniel = Vector3.Dot(pos - cam.transform.position, cam.transform.forward);
                var wrong = Find(Loc01HouseBuilder.FurnitureName).GetComponentsInChildren<MeshRenderer>()
                    .Where(r => Vector3.Dot(r.bounds.center - cam.transform.position, cam.transform.forward) > dDaniel + 0.1f && fader.IsFaded(r))
                    .Select(r => r.name).ToArray();
                Assert.IsEmpty(wrong, "Móveis atrás do Daniel ficaram fantasma: " + string.Join(", ", wrong));
            });
        }

        [Test]
        public void GroundLevel_NothingFromRoofOrUpperFloorShowsEvenAfterTheFaderFaded() // teto-aparece-no-terreo
        {
            var daniel = Find(Loc01DanielBuilder.DanielName);
            var cam = Cam;
            var fader = cam.GetComponent<OcclusionFader>();
            var toggle = Toggle();
            var oldDaniel = daniel.position;
            var oldCam = cam.transform.position;
            try
            {
                toggle.SetLevel(HouseLevel.Ground);
                // Encostado na parede da frente: o fader marca a parede inteira (escondida) como tapando
                daniel.position = new Vector3(-4f, 0.03f, -3.0f);
                cam.transform.position = CameraFor(daniel.position);
                for (int i = 0; i < 3; i++) fader.Tick(1f);
                // Afasta: o fader volta ao normal e não pode desfazer o "só sombra" do toggle
                daniel.position = new Vector3(-4f, 0.03f, 0f);
                cam.transform.position = CameraFor(daniel.position);
                for (int i = 0; i < 3; i++) fader.Tick(1f);

                foreach (var name in new[] { Loc01FacadeBuilder.RoofName, Loc01UpperBuilder.UpperFloorName, Loc01UpperBuilder.UpperFrontName,
                                             Loc01UpperBuilder.UpperFrontCutName, Loc01FacadeBuilder.FrontWallName, "ParedesLeste" })
                {
                    var visible = Find(name).GetComponentsInChildren<Renderer>().Where(HouseFacadeToggle.IsVisible).Select(r => r.name).ToArray();
                    Assert.IsEmpty(visible, name + " apareceu no térreo: " + string.Join(", ", visible.Take(5)));
                }
            }
            finally
            {
                daniel.position = oldDaniel;
                cam.transform.position = oldCam;
                toggle.SetLevel(HouseLevel.Outside);
            }
        }
    }
}
