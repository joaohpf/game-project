using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using Game.Effects;
using Game.Locations;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Etapa 5 da Loc01: mesa da cozinha com passagem até a escada, guarda-corpo do vão no 2º andar, quintal com área do churrasco e Bruna.</summary>
    public class Loc01Stage5Tests : Loc01SceneFixture
    {
        // ---------- Mesa da cozinha x escada ----------

        [Test]
        public void KitchenTable_LeavesAtLeast90cmBetweenTableOrChairsAndStairSide()
        {
            // Lateral leste da escada (colisor): borda mais a leste dela (a escada fica colada na parede oeste)
            var stairEast = Find(Loc01StairBuilder.StairName).GetComponentsInChildren<BoxCollider>()
                .Where(c => c.name == "ColisorLateral").Max(c => c.bounds.max.x);
            var parts = new[] { Find(Loc01KitchenBuilder.TableName), Find("Cadeira1"), Find("Cadeira2"), Find("Cadeira3") };
            foreach (var part in parts)
            {
                var colliders = part.GetComponents<BoxCollider>();
                Assert.IsNotEmpty(colliders, part.name + " sem colisor");
                foreach (var c in colliders)
                    Assert.GreaterOrEqual(c.bounds.min.x - stairEast, Loc01KitchenBuilder.StairClearance, part.name + ": folga até a escada menor que 0,9 m");
            }
            // Nenhum colisor de móvel na faixa de entrada da escada (pé dela até a parede da frente, 0,9 m a leste da lateral)
            float zMin = Loc01Plan.InSouth, zMax = Loc01StairBuilder.StartZ;
            var strip = new Bounds(new Vector3((Loc01Plan.InWest + stairEast + 0.9f) / 2f, 1f, (zMin + zMax) / 2f), new Vector3(stairEast + 0.9f - Loc01Plan.InWest, 2f, zMax - zMin));
            foreach (var c in Find(Loc01HouseBuilder.FurnitureName).GetComponentsInChildren<BoxCollider>().Where(c => !c.isTrigger))
                Assert.IsFalse(c.bounds.Intersects(strip), "Móvel na faixa de passagem da escada: " + c.name);
        }

        [Test]
        public void KitchenTable_StaysInTheKitchen()
        {
            var table = Find(Loc01KitchenBuilder.TableName);
            Assert.That(table.position.x, Is.InRange(Loc01StairBuilder.CenterX, Loc01Plan.KitchenLivingX - 1f));
            Assert.That(table.position.z, Is.InRange(Loc01Plan.InSouth, Loc01Plan.CounterZ - 1.5f));
            var b = table.GetComponent<BoxCollider>().bounds;
            Assert.GreaterOrEqual(Loc01Plan.CounterZ - 0.35f - b.max.z, 1f, "Mesa a menos de 1 m dos balcões");
        }

        // ---------- Guarda-corpo do vão ----------

        [Test]
        public void StairGuardrail_BelongsToUpperFloorGroupAndHidesOnGroundFloor()
        {
            var guard = Find(Loc01StairBuilder.UpperGuardName).gameObject;
            var renderers = guard.GetComponentsInChildren<Renderer>(true);
            Assert.IsNotEmpty(renderers.Where(r => r.name == "GuardaCorpo"), "Guarda-corpo do vão sumiu");
            Assert.IsNotEmpty(renderers.Where(r => r.name == "PosteGuarda"), "Postes do guarda-corpo do vão sumiram");
            var toggle = Toggle();
            toggle.SetLevel(HouseLevel.Ground);
            foreach (var r in renderers) Assert.IsFalse(HouseFacadeToggle.IsVisible(r), "No térreo o guarda-corpo aparece: " + r.name);
            toggle.SetLevel(HouseLevel.Upper);
            foreach (var r in renderers) Assert.IsTrue(HouseFacadeToggle.IsVisible(r), "No 2º andar o guarda-corpo some: " + r.name);
            toggle.SetLevel(HouseLevel.Outside);
            foreach (var r in renderers) Assert.IsTrue(HouseFacadeToggle.IsVisible(r), "Fora da casa o guarda-corpo some: " + r.name);
        }

        [Test]
        public void Stair_OwnPartsStayInsideTheOpening_OnlyRailsAndPostsRiseAboveTheSlab()
        {
            float topLimit = Loc01Util.UpperFloorY + Loc01StairBuilder.Riser * 0.125f + 0.9f + 0.06f; // altura do corrimão no último degrau
            foreach (var r in Find(Loc01StairBuilder.StairName).GetComponentsInChildren<Renderer>())
            {
                Assert.LessOrEqual(r.bounds.max.z, Loc01StairBuilder.EndZ + 0.1f, "Parte da escada passou do último degrau: " + r.name);
                if (r.name == "Corrimao" || r.name == "Balaustre" || r.name == "PosteTopo") Assert.LessOrEqual(r.bounds.max.y, topLimit, r.name);
                else Assert.LessOrEqual(r.bounds.max.y, Loc01Util.UpperFloorY + 0.06f, "Parte da escada acima da laje: " + r.name);
            }
            Assert.IsEmpty(Find(Loc01StairBuilder.StairName).GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("GuardaCorpo") || r.name == "PosteGuarda"));
        }

        [Test]
        public void StairRails_ReachTheLastStep_BothSides()
        {
            var stair = Find(Loc01StairBuilder.StairName);
            var rails = stair.GetComponentsInChildren<Renderer>().Where(r => r.name == "Corrimao").ToArray();
            Assert.AreEqual(2, rails.Length, "Um corrimão de cada lado");
            foreach (var rail in rails)
            {
                Assert.GreaterOrEqual(rail.bounds.max.z, Loc01StairBuilder.EndZ - 0.05f, "O corrimão termina antes do último degrau");
                Assert.LessOrEqual(rail.bounds.min.z, Loc01StairBuilder.StartZ + 0.2f, "O corrimão começa no 1º degrau");
            }
            var balusters = stair.GetComponentsInChildren<Renderer>().Where(r => r.name == "Balaustre").ToArray();
            Assert.AreEqual(2 * 8, balusters.Length);
            Assert.GreaterOrEqual(balusters.Max(b => b.bounds.center.z), Loc01StairBuilder.EndZ - 0.2f, "Balaústres também chegam ao fim da escada");
            var posts = stair.GetComponentsInChildren<Renderer>().Where(r => r.name == "PosteTopo").ToArray();
            Assert.AreEqual(2, posts.Length);
            foreach (var p in posts) Assert.GreaterOrEqual(p.bounds.min.y, Loc01Util.UpperFloorY - 0.01f, "Poste do topo apoiado no piso do 2º andar");
        }

        // ---------- Quintal / churrasco ----------

        [Test]
        public void Yard_WallsPillarsGateAndFloorExistWithColliders()
        {
            foreach (var n in new[] { Loc01YardBuilder.YardWallNorthName, Loc01YardBuilder.YardWallSouthName, Loc01YardBuilder.YardWallEastNorthName, Loc01YardBuilder.YardWallEastSouthName, "PilarPortaoNorte", "PilarPortaoSul", "FolhaNorte", "FolhaSul" })
                Assert.IsNotNull(Find(n).GetComponent<BoxCollider>(), n + " sem colisor");
            Assert.IsNotNull(Find(Loc01YardBuilder.FloorName).GetComponent<MeshCollider>(), "Piso de cimento sem colisor");
            Assert.AreEqual(2, Object.FindObjectsByType<Transform>().Count(t => t.name == "RemendoTijolo"), "Remendos de tijolo nos muros");
            Assert.AreEqual(4, Find("Manchas").childCount, "Manchas no chão");
            Assert.AreEqual(9, Find("FolhaNorte").GetComponentsInChildren<Transform>().Count(t => t.name == "Ripa"), "Ripas da folha do portão");
            // Portão fechado: as duas folhas em x=16 cobrem o vão de 2,8 m entre os pilares
            Assert.AreEqual(16f, Find("FolhaNorte").position.x, 0.01f);
            Assert.AreEqual(1.3f, Mathf.Abs(Find("FolhaNorte").position.z), 0.7f);
        }

        [Test]
        public void Barbecue_GrillCounterAndTableExistWithColliders()
        {
            var grill = Find(Loc01BarbecueBuilder.GrillName);
            Assert.AreEqual(13f, grill.position.x, 0.01f);
            Assert.AreEqual(4.4f, grill.position.z, 0.01f); // Godot z -4,4 invertido
            Assert.IsNotNull(grill.GetComponent<BoxCollider>());
            Assert.IsNotNull(Find(Loc01BarbecueBuilder.CounterName).GetComponent<BoxCollider>());
            Assert.IsNotNull(Find(Loc01YardTableBuilder.TableName).GetComponent<BoxCollider>());
            var all = grill.GetComponentsInChildren<Transform>();
            foreach (var part in new[] { "Corpo", "Coifa", Loc01BarbecueBuilder.ChimneyName, "Lenha", "Carvao", "Grelha", "Espeto1", "Espeto3", "Linguica1", "Linguica5", "Fumaca", "FumacaLeve", Loc01BarbecueBuilder.EmberLightName })
                Assert.IsTrue(all.Any(t => t.name == part), "Churrasqueira sem " + part);
            Assert.AreEqual(5, all.Count(t => t.name.StartsWith("Linguica")));
            Assert.IsNotNull(Find("TabuaDeCorte"));
            Assert.IsNotNull(Find("TabuaLimoes"));
            Assert.AreEqual(6, Object.FindObjectsByType<Transform>().Count(t => t.name.StartsWith(Loc01YardTableBuilder.ChairName)));
            Assert.IsNotNull(Find(Loc01YardTableBuilder.CoolerName).GetComponent<BoxCollider>(), "Caixa térmica sem colisor");
            Assert.IsNotNull(Find(Loc01YardTableBuilder.SoundBoxName).GetComponent<BoxCollider>());
            Assert.IsNotNull(Find(Loc01YardScenery.TreeName).GetComponent<CapsuleCollider>());
            Assert.IsNotNull(Find(Loc01YardScenery.GasName).GetComponent<BoxCollider>());
        }

        [Test]
        public void Barbecue_EmberLightFlickersAndSmokeIsAParticleSystem()
        {
            var light = Find(Loc01BarbecueBuilder.EmberLightName);
            Assert.IsNotNull(light.GetComponent<LightFlicker>());
            Assert.Greater(light.GetComponent<Light>().color.r, light.GetComponent<Light>().color.b, "Brasa laranja");
            Assert.AreEqual(6f, LightFlicker.IntensityAt(6f, 0.2f, 0.5f), 0.0001f);
            Assert.AreEqual(7.2f, LightFlicker.IntensityAt(6f, 0.2f, 1f), 0.0001f);
            Assert.AreEqual(4.8f, LightFlicker.IntensityAt(6f, 0.2f, 0f), 0.0001f);
            var smoke = Find("Fumaca").GetComponent<ParticleSystem>();
            Assert.IsNotNull(smoke);
            Assert.LessOrEqual(smoke.main.maxParticles, 40, "Fumaça deve ser leve");
        }

        [Test]
        public void YardProps_StandUpright()
        {
            // FBX de uma malha só vêm deitados: se o giro estiver errado, a altura vira a profundidade
            var chair = Find(Loc01YardTableBuilder.ChairName + "1");
            var b = Loc01Props.Bounds(chair.gameObject);
            Assert.AreEqual(0.88f, b.size.y, 0.02f);
            Assert.Less(Mathf.Max(b.size.x, b.size.z), 0.8f, "Cadeira de plástico deitada?");
            var tank = Loc01Props.Bounds(Find(Loc01YardScenery.GasName).gameObject);
            Assert.AreEqual(0.64f, tank.size.y, 0.02f);
            Assert.Less(Mathf.Max(tank.size.x, tank.size.z), 0.6f, "Botijão deitado?"); // 0,41 de diâmetro; a caixa do mundo cresce até 0,58 com o giro
            Assert.AreEqual(0f, tank.min.y, 0.02f);
        }

        // ---------- Bruna ----------

        [Test]
        public void Bruna_IsAStillSpriteWithCapsuleAndSameTreatmentAsDaniel()
        {
            var bruna = Find(Loc01BrunaBuilder.BrunaName);
            Assert.IsNull(bruna.GetComponent<DanielController>(), "Bruna é figurante: sem controle");
            var cap = bruna.GetComponent<CapsuleCollider>();
            Assert.IsNotNull(cap);
            Assert.IsFalse(cap.isTrigger);
            Assert.AreEqual(0.3f, cap.radius, 0.001f);
            Assert.AreEqual(1.7f, cap.height, 0.001f);
            Assert.AreEqual(0f, bruna.position.y, 0.1f, "Pé no chão");
            Assert.GreaterOrEqual(bruna.position.x, 2.5f, "Bruna fica no quintal");

            var sprite = bruna.Find(Loc01SpriteCharacter.SpriteName);
            Assert.AreEqual(108f * 0.0175f, sprite.localScale.y, 0.001f);
            Assert.AreEqual(64f * 0.0175f, sprite.localScale.x, 0.001f);
            Assert.AreEqual(0f, sprite.position.y - sprite.localScale.y / 2f - bruna.position.y, 0.05f, "Pé do sprite no chão");
            Assert.IsNotNull(sprite.GetComponent<YBillboard>());
            var mat = sprite.GetComponent<MeshRenderer>().sharedMaterial;
            Assert.AreEqual(Loc01SpriteCharacter.SpriteShaderName, mat.shader.name);
            Assert.AreEqual(1f, mat.GetFloat("_AlphaClip"));
            Assert.AreEqual("SPR_Bruna_Casa", mat.GetTexture("_BaseMap").name, "Folha errada");
            Assert.AreEqual(DanielController.CellST(Loc01BrunaBuilder.Pose), mat.GetVector("_BaseMap_ST"), "Pose de lado para a grelha");
            Assert.IsNotNull(bruna.Find("Sombra"), "Sombra em disco");
        }

        [Test]
        public void BrunaSheet_Is8PosesAndImportKeepsPixelsSharp()
        {
            Assert.IsTrue(File.Exists(Loc01BrunaBuilder.SheetPath));
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01BrunaBuilder.SheetPath);
            Assert.AreEqual(512, tex.width);
            Assert.AreEqual(108, tex.height);
            var imp = (TextureImporter)AssetImporter.GetAtPath(Loc01BrunaBuilder.SheetPath);
            Assert.AreEqual(FilterMode.Point, imp.filterMode);
            Assert.IsFalse(imp.mipmapEnabled);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, imp.textureCompression);
            Assert.AreEqual(TextureWrapMode.Clamp, imp.wrapMode);
        }

        [Test]
        public void Bruna_DoesNotOverlapAnyOtherCollider()
        {
            var bruna = Find(Loc01BrunaBuilder.BrunaName);
            var p = bruna.position;
            var hits = Physics.OverlapCapsule(p + Vector3.up * 0.35f, p + Vector3.up * 1.35f, 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                .Where(c => c.transform != bruna && !c.transform.IsChildOf(bruna)).Select(c => c.name).ToArray();
            // O chão (grama/cimento) aparece porque o pé encosta nele; o resto não pode
            Assert.IsEmpty(hits.Where(n => n != "Grama" && n != Loc01YardBuilder.FloorName), "Bruna em cima de: " + string.Join(", ", hits));
        }
    }
}
