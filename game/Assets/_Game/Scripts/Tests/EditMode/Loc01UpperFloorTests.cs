using System.Linq;
using Game.Cameras;
using Game.Editor;
using Game.Locations;
using Game.Props;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Regressões do 2º andar: porta que escondia o Daniel, quarto do bebê fechado e o custo de desenhar o andar.</summary>
    public class Loc01UpperFloorTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;

        [TearDown]
        public void Restore() => Toggle().SetLevel(HouseLevel.Outside);

        [Test]
        public void porta_tapa_daniel_no_andar_de_cima()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName);
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            var fader = cam.GetComponent<OcclusionFader>();
            var old = daniel.position;
            var oldCam = cam.transform.position;
            var oldRot = cam.transform.rotation;
            Toggle().SetLevel(HouseLevel.Upper);
            try
            {
                foreach (var (name, x) in new[] { (Loc01DoorBuilder.StudyDoorName, Loc01Plan.StudyDoorX), (Loc01DoorBuilder.BathroomDoorName, Loc01Plan.BathroomDoorX) })
                {
                    // no corredor, logo ao norte da porta fechada: a câmera (a sudeste) olha através dela
                    daniel.position = new Vector3(x - 0.45f, Y0 + 0.03f, -0.25f);
                    cam.GetComponent<FollowCamera>().PoseFor(daniel.position + Vector3.up * 0.8f, 1f, 0f, out var pos, out var rot);
                    cam.transform.SetPositionAndRotation(pos, rot);
                    for (int i = 0; i < 4; i++) fader.Tick(1f);
                    var door = Find(name);
                    var leaf = door.Find(Loc01DoorBuilder.PivotName + "/" + Loc01DoorBuilder.LeafName).GetComponent<Renderer>();
                    Assert.IsTrue(fader.IsFaded(leaf), name + " continuou opaca na frente do Daniel");
                    Assert.IsTrue(door.GetComponentsInChildren<Renderer>().All(fader.IsFaded), name + ": batente ou enfeite ficou opaco");
                    Assert.IsTrue(door.GetComponentsInChildren<Renderer>().All(r => r.forceRenderingOff), name + ": sobrou vulto da porta sobre o Daniel");
                    var walls = Find(Loc01UpperBuilder.PartitionsName).GetComponentsInChildren<Renderer>()
                        .Where(r => !r.transform.IsChildOf(door.parent) && fader.IsFaded(r)).Select(r => r.transform.parent.name).ToArray();
                    Assert.IsEmpty(walls, "Divisórias sumiram à toa: " + string.Join(", ", walls));
                }
            }
            finally
            {
                daniel.position = old;
                cam.transform.SetPositionAndRotation(oldCam, oldRot);
                for (int i = 0; i < 4; i++) fader.Tick(1f);
            }
        }

        [Test]
        public void quarto_bebe_porta_fechada_nao_entra_nem_ve()
        {
            var door = Find(Loc01DoorBuilder.NurseryDoorName);
            Assert.IsNull(door.GetComponent<DoorInteraction>(), "A porta do bebê não abre");
            Assert.IsNull(door.GetComponent<HingedDoor>());
            var leaf = door.Find(Loc01DoorBuilder.PivotName + "/" + Loc01DoorBuilder.LeafName);
            Assert.IsTrue(leaf.GetComponent<Collider>().enabled);
            Assert.IsNull(GameObject.Find(Loc01NurseryBuilder.RoomName), "Sem móveis");

            var r = Loc01Plan.Nursery;
            Toggle().SetLevel(HouseLevel.Upper);
            var inside = Object.FindObjectsByType<Renderer>().Where(x => HouseFacadeToggle.IsVisible(x) && x.bounds.center.y > Y0 + 0.05f && x.bounds.center.y < Y0 + 2.9f
                && r.Contains(new Vector2(x.bounds.center.x, x.bounds.center.z))).Select(x => x.name).ToArray();
            CollectionAssert.AreEquivalent(new[] { Loc01UpperBuilder.NurseryCapName, Loc01UpperBuilder.NurseryBackName, Loc01UpperBuilder.NurseryEastName }, inside, "Só o escuro dentro do quarto");
            Assert.IsEmpty(Object.FindObjectsByType<Light>().Where(l => l.transform.position.y > Y0 && r.Contains(new Vector2(l.transform.position.x, l.transform.position.z))).Select(l => l.name), "Sem luz");

            var cap = Find(Loc01UpperBuilder.NurseryCapName).GetComponent<Renderer>();
            Assert.Less(cap.sharedMaterial.GetColor("_BaseColor").maxColorComponent, 0.05f, "Quase preto");
            var b = cap.bounds;
            Assert.LessOrEqual(b.min.x, r.xMin + 0.02f);
            Assert.GreaterOrEqual(b.max.x, r.xMax - 0.02f);
            Assert.LessOrEqual(b.min.z, r.yMin + 0.02f);
            Assert.GreaterOrEqual(b.max.z, r.yMax - 0.02f);
            // entre o topo do corpo (1,00) e o da tampa (1,03) das divisórias: nenhuma face coincide
            Assert.That(b.max.y - Y0, Is.InRange(Loc01Util.LowCutHeight + 0.01f, Loc01Util.LowCutHeight + 0.025f));

            Physics.SyncTransforms();
            for (float x = r.xMin + 0.3f; x <= r.xMax - 0.3f; x += 0.4f)
                for (float z = r.yMin + 0.3f; z <= r.yMax - 0.3f; z += 0.4f)
                    Assert.IsTrue(Physics.CheckCapsule(new Vector3(x, Y0 + 0.6f, z), new Vector3(x, Y0 + 1.4f, z), 0.3f, ~0, QueryTriggerInteraction.Ignore), $"Dá para ficar em ({x}; {z})");
        }

        /// <summary>Regressão: a parede norte clara e o peitoril da janela apareciam acima da tampa e dava para "ver" o quarto.</summary>
        [Test]
        public void quarto_bebe_escuro_sem_parede_nem_janela_a_mostra()
        {
            var r = Loc01Plan.Nursery;
            Toggle().SetLevel(HouseLevel.Upper);
            var back = Find(Loc01UpperBuilder.NurseryBackName).GetComponent<Renderer>();
            Assert.AreEqual("Universal Render Pipeline/Unlit", back.sharedMaterial.shader.name, "Sem luz refletida");
            Assert.AreSame(back.sharedMaterial, Find(Loc01UpperBuilder.NurseryCapName).GetComponent<Renderer>().sharedMaterial);
            var b = back.bounds;
            Assert.LessOrEqual(b.min.x, r.xMin + 0.01f);
            Assert.GreaterOrEqual(b.max.x, r.xMax - 0.01f);
            Assert.LessOrEqual(b.min.y, Y0 + Loc01Util.LowCutHeight + 0.01f);
            Assert.GreaterOrEqual(b.max.y, Y0 + Loc01UpperBuilder.WallH - 0.01f, "Cobre a parede até em cima");
            Assert.Less(b.min.z, r.yMax, "Na frente da face da parede norte");
            var sills = Object.FindObjectsByType<Renderer>().Where(x => x.name == "PeitorilLesteBaixo" && x.bounds.center.z > r.yMin && x.bounds.center.z < r.yMax);
            Assert.IsEmpty(sills, "Janela leste do bebê aparecendo por dentro");
            // nada da casca da casa sobra visível acima da tampa do lado leste
            var east = Object.FindObjectsByType<Renderer>().Where(x => HouseFacadeToggle.IsVisible(x) && x.bounds.max.y > Y0 + Loc01Util.CutHeight + 0.1f
                && x.bounds.center.x > r.xMax && x.bounds.center.z > r.yMin && x.bounds.center.z < r.yMax && x.bounds.min.y > Y0 - 0.1f && x.bounds.min.y < Y0 + Loc01UpperBuilder.WallH && x.bounds.center.x < Loc01Plan.EastX + 0.5f && x.bounds.size.x < 1f).Select(x => x.name);
            Assert.IsEmpty(east, "Parede leste acima da tampa");
        }

        /// <summary>Regressão: sobrava uma faixa iluminada de ~43 cm na face interna da parede leste, acima da tampa.</summary>
        [Test]
        public void quarto_bebe_sem_faixa_clara_na_parede_leste()
        {
            var r = Loc01Plan.Nursery;
            Toggle().SetLevel(HouseLevel.Upper);
            var dark = Find(Loc01UpperBuilder.NurseryCapName).GetComponent<Renderer>().sharedMaterial;
            float top = Y0 + Loc01Util.CutHeight - 0.01f;
            Assert.IsTrue(Object.FindObjectsByType<Renderer>().Any(x => x.sharedMaterial == dark && x.bounds.min.x >= r.xMax - 0.02f
                && x.bounds.max.x >= r.xMax - 0.01f && x.bounds.min.y <= Y0 + Loc01Util.LowCutHeight + 0.03f && x.bounds.max.y >= top
                && x.bounds.min.z <= r.yMin + 0.02f && x.bounds.max.z >= r.yMax - 0.02f));
        }

        /// <summary>Quantas vezes algum objeto é desenhado em mapas de sombra: por luz ligada com sombra, o que está no alcance dela.</summary>
        static int ShadowCasters()
        {
            var casters = Object.FindObjectsByType<MeshRenderer>().Where(r => r.enabled && !r.forceRenderingOff && r.shadowCastingMode != ShadowCastingMode.Off).ToArray();
            return Object.FindObjectsByType<Light>().Where(l => l.enabled && l.type != LightType.Directional && l.shadows != LightShadows.None)
                .Sum(l => casters.Count(r => r.bounds.SqrDistance(l.transform.position) < l.range * l.range));
        }

        [Test]
        public void lag_andar_de_cima()
        {
            var furniture = Find(Loc01HouseBuilder.FurnitureName).GetComponentsInChildren<Renderer>();
            var kitchen = Find("LuzCozinha").GetComponent<Light>();
            var bedside = Find("LuzAbajur").GetComponent<Light>();

            Toggle().SetLevel(HouseLevel.Upper);
            int upper = ShadowCasters();
            Debug.Log("[lag] casters de sombra no 2º andar: " + upper);
            Assert.IsFalse(furniture.Any(HouseFacadeToggle.IsVisible), "Móveis do térreo desenhados embaixo da laje");
            Assert.IsFalse(kitchen.enabled, "Luz com sombra do térreo ligada no 2º andar");
            Assert.IsTrue(bedside.enabled);
            Assert.LessOrEqual(upper, 1200, "Sombras demais no 2º andar (antes da correção: 2922)");

            Toggle().SetLevel(HouseLevel.Ground);
            Assert.IsTrue(furniture.All(x => !x.forceRenderingOff), "Térreo sem móveis");
            Assert.IsTrue(kitchen.enabled);
            Assert.IsFalse(bedside.enabled);

            Toggle().SetLevel(HouseLevel.Outside);
            Assert.IsTrue(kitchen.enabled && bedside.enabled, "De fora todas acesas");
            Assert.IsTrue(furniture.All(x => !x.forceRenderingOff));
        }
    }
}
