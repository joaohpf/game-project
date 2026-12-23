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
            var rot = Quaternion.Euler(Loc01HouseBuilder.CameraPitch, Loc01HouseBuilder.CameraYaw, 0f);
            return danielPos + new Vector3(0f, 0.8f, 0f) - rot * Vector3.forward * Loc01HouseBuilder.CameraDistance;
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

        static Bounds FridgeBounds()
        {
            var rs = Find(Loc01KitchenBuilder.FridgeName).GetComponentsInChildren<MeshRenderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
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
            var spots = new[] { Loc01DanielBuilder.StartPosition, new Vector3(-9.2f, 0.03f, 1.0f), new Vector3(-8.5f, 0.03f, -1.0f), new Vector3(-10.2f, 0.03f, -4.3f),
                                new Vector3(-9.5f, 0.03f, 0.0f), new Vector3(-6.5f, 0.03f, 3.0f), new Vector3(-10.2f, 0.03f, 2.0f) };
            foreach (var p in spots)
            {
                var camPos = CameraFor(p);
                foreach (float y in new[] { 0.1f, 0.9f, 1.7f })
                    Assert.IsNull(StairRendererOnTheWay(camPos, p + Vector3.up * y), "Escada entre a câmera e o Daniel em " + p + " (y " + y + "): " + StairRendererOnTheWay(camPos, p + Vector3.up * y));
            }
            Assert.Less(Loc01DanielBuilder.StartPosition.x, Game.Prologue.PrologueDirector.LivingRoomMinX);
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
            var pos = new Vector3(-4f, 0.03f, 0f); // longe da geladeira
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
                daniel.position = new Vector3(-8.5f, 0.03f, -4.5f);
                cam.transform.position = CameraFor(daniel.position);
                for (int i = 0; i < 3; i++) fader.Tick(1f);
                // Afasta: o fader volta ao normal e não pode desfazer o "só sombra" do toggle
                daniel.position = new Vector3(-8.5f, 0.03f, 0f);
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
