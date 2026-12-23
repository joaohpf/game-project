using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using Game.Effects;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Etapa 6 da Loc01, parte de fora: árvore nova, jardim, vizinhança e rua, céu de fim de tarde, fumaça macia, Bruna, Gustavo e animação de andar do Daniel.</summary>
    public class Loc01Stage6ExteriorTests : Loc01SceneFixture
    {
        // ---------- Árvore ----------

        [Test]
        public void Tree_IsLeafCardsAndBranchesNotSpheres()
        {
            var tree = Find(Loc01YardScenery.TreeName);
            var filters = tree.GetComponentsInChildren<MeshFilter>();
            Assert.IsEmpty(filters.Where(f => f.sharedMesh != null && f.sharedMesh.name == "Sphere"), "Copa feita de esferas");
            var leaves = tree.GetComponentsInChildren<MeshRenderer>().Where(r => r.sharedMaterial.GetFloat("_AlphaClip") == 1f).ToArray();
            Assert.GreaterOrEqual(leaves.Length, 3, "Folhas em 3 tons com alpha clip");
            int quads = leaves.Sum(r => r.GetComponent<MeshFilter>().sharedMesh.vertexCount / 4);
            Assert.GreaterOrEqual(quads, 250, "Copa precisa de muitos cards de folha");
            Assert.AreEqual("folhas_jacaranda", leaves[0].sharedMaterial.GetTexture("_BaseMap").name);
            Assert.IsNotNull(tree.Find("TroncoEGalhos"), "Tronco com galhos");
            Assert.GreaterOrEqual(tree.GetComponentsInChildren<WindSway>().Length, 3, "Copa balança com o vento");
            Assert.IsNotNull(tree.GetComponent<CapsuleCollider>());
        }

        [Test]
        public void Tree_DoesNotSitBetweenCameraAndTheBarbecueTableOrPeople()
        {
            // Câmera com o Daniel andando pelo quintal (a câmera segue o Daniel, que agora começa na cozinha)
            var rotation = Quaternion.Euler(Loc01HouseBuilder.CameraPitch, Loc01HouseBuilder.CameraYaw, 0f);
            var cam = new Vector3(8f, 0.83f, 0f) - rotation * Vector3.forward * Loc01HouseBuilder.CameraDistance;
            var canopy = Find(Loc01YardScenery.TreeName).Find(Loc01TreeBuilder.CanopyName).GetComponentsInChildren<Renderer>();
            var targets = new[] { Find(Loc01BarbecueBuilder.GrillName).position + Vector3.up, Find(Loc01YardTableBuilder.TableName).position + Vector3.up,
                Find(Loc01BrunaBuilder.BrunaName).position + Vector3.up, Find(Loc01GustavoBuilder.GustavoName).position + Vector3.up };
            foreach (var target in targets)
            {
                var ray = new Ray(cam, (target - cam).normalized);
                float dist = Vector3.Distance(cam, target);
                foreach (var r in canopy)
                    if (r.bounds.IntersectRay(ray, out float hit)) Assert.Greater(hit, dist, "Copa entre a câmera e " + target);
            }
        }

        // ---------- Exterior com vida ----------

        [Test]
        public void Garden_HasTuftsFlowersBedsVineHerbsClotheslineAndBike()
        {
            var tufts = Find(Loc01GardenBuilder.TuftsName).GetComponent<MeshFilter>().sharedMesh;
            Assert.GreaterOrEqual(tufts.vertexCount / 4, 300, "Tufos de grama");
            // há outros "Flores" menores (canteiros); o do jardim é o maior, seja qual for a ordem do Find
            Assert.GreaterOrEqual(Object.FindObjectsByType<MeshFilter>().Where(f => f.name == Loc01GardenBuilder.FlowersName).Max(f => f.sharedMesh.vertexCount) / 4, 100, "Flores");
            Assert.AreEqual(1f, Find(Loc01GardenBuilder.TuftsName).GetComponent<MeshRenderer>().sharedMaterial.GetFloat("_AlphaClip"));
            Assert.IsNotNull(Find(Loc01GardenBuilder.VineName));
            Assert.AreEqual(2, Object.FindObjectsByType<Transform>().Count(t => t.name == "CanteiroSul" || t.name == "CanteiroCasa"));
            Assert.IsNotNull(Find("CanteiroSul").GetComponent<BoxCollider>());
            Assert.AreEqual(3, Object.FindObjectsByType<Transform>().Count(t => t.name.StartsWith(Loc01GardenBuilder.HerbName)), "Vasos de temperos");
            Assert.IsNotNull(Find(Loc01FrontYardBuilder.ClotheslineName));
            Assert.GreaterOrEqual(Find(Loc01FrontYardBuilder.ClotheslineName).GetComponentsInChildren<Transform>().Count(t => t.name == "Roupa"), 6);
            Assert.IsNotNull(Find(Loc01FrontYardBuilder.BikeName).GetComponent<BoxCollider>());
        }

        [Test]
        public void Garden_NothingGrowsOnTheConcreteOrInsideTheHouse()
        {
            Assert.IsTrue(Loc01GardenBuilder.Blocked(-5f, 0f), "Dentro da casa");
            Assert.IsTrue(Loc01GardenBuilder.Blocked(9f, 2f), "Sobre o cimento do quintal");
            Assert.IsTrue(Loc01GardenBuilder.Blocked(0f, -9f), "Na calçada/rua");
            Assert.IsFalse(Loc01GardenBuilder.Blocked(9f, -4.5f), "Faixa de grama junto ao muro sul");
        }

        [Test]
        public void Neighborhood_HasHousesStreetCurbAndLitPole()
        {
            var houses = Object.FindObjectsByType<Transform>().Where(t => t.name.StartsWith(Loc01NeighborhoodBuilder.HouseName)).ToArray();
            Assert.GreaterOrEqual(houses.Length, 3);
            foreach (var h in houses)
            {
                Assert.IsNotNull(h.Find("Corpo").GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap"), "Parede texturizada");
                Assert.IsNotNull(h.Find("TelhadoSul"), "Telhado");
                Assert.IsNotEmpty(h.GetComponentsInChildren<Transform>().Where(t => t.name == "Janela"), "Janelas");
            }
            Assert.IsNotNull(Find("Calcada"));
            Assert.IsNotNull(Find("MeioFio").GetComponent<BoxCollider>());
            Assert.IsNotNull(Find("Asfalto").GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap"));
            var pole = Object.FindObjectsByType<Transform>().First(t => t.name == Loc01NeighborhoodBuilder.PoleName);
            Assert.IsNotNull(pole.GetComponentInChildren<Light>(), "Poste com luz");
            Assert.Less(Find("Calcada").position.z, Loc01Util.FrontZ, "Rua na frente (sul) da casa");
        }

        [Test]
        public void SkyAndFog_AreWarmDuskNotBlack()
        {
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            Assert.AreEqual(CameraClearFlags.Skybox, cam.clearFlags);
            Assert.IsNotNull(RenderSettings.skybox, "Céu procedural");
            Assert.Greater(cam.backgroundColor.maxColorComponent, 0.3f, "Fundo não pode ser preto");
            Assert.Greater(RenderSettings.fogColor.r, RenderSettings.fogColor.b, "Névoa quente");
            Assert.Greater(RenderSettings.fogColor.maxColorComponent, 0.3f);
            var sun = RenderSettings.sun;
            Assert.IsNotNull(sun);
            Assert.That(sun.transform.eulerAngles.x, Is.InRange(15f, 40f), "Sol baixo");
            Assert.Greater(sun.color.r, sun.color.b + 0.3f, "Sol alaranjado");
            Assert.AreEqual(LightShadows.Soft, sun.shadows);
            Assert.Greater(Find("Grama").localScale.x, 150f, "Chão se estende até o horizonte");
        }

        [Test]
        public void BarbecueSmoke_IsSoftBigCloudParticles()
        {
            foreach (var n in new[] { "Fumaca", "FumacaLeve" })
            {
                var ps = Find(n).GetComponent<ParticleSystem>();
                Assert.LessOrEqual(ps.main.maxParticles, 40);
                Assert.GreaterOrEqual(ps.main.startSize.constantMax, n == "Fumaca" ? 1.0f : 0.8f, n + ": partículas pequenas viram bolinhas");
                Assert.IsTrue(ps.sizeOverLifetime.enabled);
                Assert.IsTrue(ps.noise.enabled);
                var mat = ps.GetComponent<ParticleSystemRenderer>().sharedMaterial;
                Assert.AreEqual("fumaca_nuvem", mat.GetTexture("_BaseMap").name);
                Assert.Less(mat.GetColor("_BaseColor").g, 0.8f, "Cinza quente, não branco");
            }
        }

        // ---------- Bruna e Gustavo ----------

        static Rect ScreenSpan(Vector3 center, float half)
        {
            float x = (center.x + center.z) * 0.7071f; // eixo "direita" da câmera (yaw -45)
            return new Rect(x - half, 0f, half * 2f, 1f);
        }

        [Test]
        public void BrunaAndGustavo_StandBesideTheGrillFacingItWithoutCoveringIt()
        {
            var grill = Find(Loc01BarbecueBuilder.GrillName);
            var grillBounds = grill.GetComponent<BoxCollider>().bounds;
            float gMin = float.MaxValue, gMax = float.MinValue;
            foreach (var cx in new[] { grillBounds.min.x, grillBounds.max.x })
                foreach (var cz in new[] { grillBounds.min.z, grillBounds.max.z }) { float sx = (cx + cz) * 0.7071f; gMin = Mathf.Min(gMin, sx); gMax = Mathf.Max(gMax, sx); }
            var people = new[] { Find(Loc01BrunaBuilder.BrunaName), Find(Loc01GustavoBuilder.GustavoName) };
            foreach (var p in people)
            {
                bool inFront = p.position.x >= 12f && p.position.x <= 14f && p.position.z >= 3.0f && p.position.z <= 3.9f;
                Assert.IsFalse(inFront, p.name + " na faixa da frente da grelha");
                Assert.Greater(Vector2.Distance(new Vector2(p.position.x, p.position.z), new Vector2(grill.position.x, grill.position.z)), 1.4f, p.name + " colado na grelha");
                var span = ScreenSpan(p.position, 0.56f);
                Assert.IsTrue(span.xMax < gMin || span.xMin > gMax, p.name + " sobrepõe a grelha na tela");
            }
            Assert.IsFalse(ScreenSpan(people[0].position, 0.56f).Overlaps(ScreenSpan(people[1].position, 0.56f)), "Bruna e Gustavo se sobrepõem na tela");
            Assert.AreEqual(Loc01BrunaBuilder.Pose, 2);
            Assert.AreEqual(Loc01GustavoBuilder.Pose, 1);
        }

        [Test]
        public void Gustavo_IsAStillSpriteWithCapsuleShadowAndFeetOnTheGround()
        {
            var g = Find(Loc01GustavoBuilder.GustavoName);
            Assert.IsNull(g.GetComponent<DanielController>());
            var cap = g.GetComponent<CapsuleCollider>();
            Assert.IsNotNull(cap);
            Assert.AreEqual(0.3f, cap.radius, 0.001f);
            Assert.AreEqual(1.7f, cap.height, 0.001f);
            Assert.AreEqual(0f, g.position.y, 0.1f);
            Assert.IsNotNull(g.Find("Sombra"));
            var sprite = g.Find(Loc01SpriteCharacter.SpriteName);
            Assert.IsNotNull(sprite.GetComponent<YBillboard>());
            var mat = sprite.GetComponent<MeshRenderer>().sharedMaterial;
            Assert.AreEqual("SPR_Gustavo_Casa", mat.GetTexture("_BaseMap").name);
            Assert.AreEqual(DanielController.CellST(Loc01GustavoBuilder.Pose), mat.GetVector("_BaseMap_ST"));
            Assert.IsTrue(File.Exists(Loc01GustavoBuilder.SheetPath));
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01GustavoBuilder.SheetPath);
            Assert.AreEqual(512, tex.width); Assert.AreEqual(108, tex.height);
            var hits = Physics.OverlapCapsule(g.position + Vector3.up * 0.35f, g.position + Vector3.up * 1.35f, 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                .Where(c => !c.transform.IsChildOf(g)).Select(c => c.name).Where(n => n != "Grama" && n != Loc01YardBuilder.FloorName).ToArray();
            Assert.IsEmpty(hits, "Gustavo em cima de: " + string.Join(", ", hits));
        }

        [Test]
        public void BuildStatic_IsTheSharedPathOfAllStillCharacters()
        {
            foreach (var n in new[] { Loc01BrunaBuilder.BrunaName, Loc01GustavoBuilder.GustavoName })
            {
                var t = Find(n);
                Assert.IsNotNull(t.GetComponent<CapsuleCollider>());
                Assert.IsNotNull(t.Find("Sombra"));
                Assert.IsNotNull(t.Find(Loc01SpriteCharacter.SpriteName));
            }
        }

        // ---------- Animação de andar do Daniel ----------

        [Test]
        public void WalkSheet_Is8ColumnsBy4RowsAndImportKeepsPixelsSharp()
        {
            Assert.IsTrue(File.Exists(Loc01DanielBuilder.WalkSheetPath));
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01DanielBuilder.WalkSheetPath);
            Assert.AreEqual(512, tex.width); Assert.AreEqual(432, tex.height);
            var imp = (TextureImporter)AssetImporter.GetAtPath(Loc01DanielBuilder.WalkSheetPath);
            Assert.AreEqual(FilterMode.Point, imp.filterMode);
            Assert.IsFalse(imp.mipmapEnabled);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, imp.textureCompression);
            Assert.AreEqual(TextureWrapMode.Clamp, imp.wrapMode);
        }

        [Test]
        public void WalkCellST_PicksTheRightColumnAndRow()
        {
            var st = DanielController.WalkCellST(3, 0); // direção 3, linha 0 (topo)
            Assert.AreEqual((64f - 0.04f) / 512f, st.x, 1e-6f);
            Assert.AreEqual((108f - 0.04f) / 432f, st.y, 1e-6f);
            Assert.AreEqual((3 * 64f + 0.02f) / 512f, st.z, 1e-6f);
            Assert.AreEqual((324f + 0.02f) / 432f, st.w, 1e-6f, "Linha 0 fica no topo da folha");
            Assert.AreEqual((0f + 0.02f) / 432f, DanielController.WalkCellST(0, 3).w, 1e-6f, "Linha 3 fica embaixo");
            Assert.AreEqual(8f, DanielController.WalkFps(3.2f), 1e-4f);
            Assert.AreEqual(12f, DanielController.WalkFps(5.6f), 1e-4f, "Correndo: limite de 12 quadros por segundo");
        }

        [Test]
        public void Daniel_AnimatesWhileMovingAndGoesBackToTheStillPoseWhenStopped()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).GetComponent<DanielController>();
            Assert.IsNotNull(daniel.WalkSheet, "Folha de andar ligada ao controle");
            var sprite = daniel.transform.Find(Loc01SpriteCharacter.SpriteName).GetComponent<MeshRenderer>();
            var block = new MaterialPropertyBlock();
            daniel.Animate(0f, false, 2, 0.016f);
            sprite.GetPropertyBlock(block);
            Assert.AreEqual(DanielController.WalkCellST(2, daniel.Frame), block.GetVector("_BaseMap_ST"), "Parado: folha parada, coluna 2");
            var seen = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 60; i++)
            {
                daniel.Animate(3.2f, true, 2, 0.05f);
                Assert.IsTrue(daniel.IsWalkAnimating);
                seen.Add(daniel.WalkFrame);
            }
            Assert.AreEqual(4, seen.Count, "Os 4 quadros do ciclo passam com o tempo");
            sprite.GetPropertyBlock(block);
            Assert.AreEqual(DanielController.WalkCellST(2, daniel.WalkFrame), block.GetVector("_BaseMap_ST"));
            Assert.AreEqual(daniel.WalkSheet, block.GetTexture("_BaseMap"));
            daniel.Animate(0f, false, 2, 0.016f);
            Assert.IsFalse(daniel.IsWalkAnimating);
            sprite.GetPropertyBlock(block);
            Assert.AreEqual(DanielController.WalkCellST(2, daniel.Frame), block.GetVector("_BaseMap_ST"), "Ao parar volta direto à pose parada da mesma direção");
            Assert.AreEqual("SPR_Daniel_Casa_Parado", block.GetTexture("_BaseMap").name);
        }
    }
}
