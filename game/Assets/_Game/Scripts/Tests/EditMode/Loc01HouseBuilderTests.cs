using System.Linq;
using System.IO;
using Game.Characters;
using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.Tests.EditMode
{
    public class Loc01HouseBuilderTests
    {
        // cópia limpa por teste (abrir a cena salva leva menos de 1 s; montar do zero a cada teste levava ~5 s)
        [SetUp]
        public void SetUp() => Loc01SceneCache.Open();

        [OneTimeTearDown]
        public void TearDown() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        [Test]
        public void monta_do_zero_pelo_builder()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Loc01HouseBuilder.BuildInto(scene);
            Find(Loc01HouseBuilder.RootName);
            Find(Loc01KitchenBuilder.FridgeName);
            Find(Loc01HouseBuilder.CameraName);
        }

        static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, "Objeto não encontrado: " + name);
            return go.transform;
        }

        [Test]
        public void Floors_FollowThePlan()
        {
            var kitchen = Find(Loc01StructureBuilder.FloorKitchenName);
            var living = Find(Loc01StructureBuilder.FloorLivingName);
            const float split = Loc01Plan.KitchenLivingX;
            Assert.AreEqual(new Vector3(split - Loc01Plan.WestX, 0.1f, Loc01Plan.Depth), kitchen.localScale);
            Assert.AreEqual((Loc01Plan.WestX + split) / 2f, kitchen.position.x, 0.001f);
            Assert.AreEqual(new Vector3(Loc01Plan.EastX - split, 0.1f, Loc01Plan.Depth), living.localScale);
            Assert.AreEqual((split + Loc01Plan.EastX) / 2f, living.position.x, 0.001f);
        }

        [Test]
        public void Walls_BackEastAndFront_FollowThePlan()
        {
            var north = Find(Loc01StructureBuilder.WallNorthName);
            var west = Find(Loc01StructureBuilder.WallWestName);
            Assert.AreEqual(3f, north.localScale.y, 0.001f);
            Assert.AreEqual(Loc01Plan.BackZ, north.position.z, 0.001f);
            Assert.AreEqual(3f, west.localScale.y, 0.001f);
            Assert.AreEqual(Loc01Plan.WestX, west.position.x, 0.001f);

            // Leste: dois trechos com o vão de porta e a verga
            var eastN = Find(Loc01StructureBuilder.WallEastNorthName);
            var eastS = Find(Loc01StructureBuilder.WallEastSouthName);
            var lintel = Find(Loc01StructureBuilder.WallEastLintelName);
            float side = Loc01Plan.BackZ + Loc01Plan.HalfWall - Loc01Plan.EastDoorWidth / 2f;
            float sideZ = Loc01Plan.EastDoorWidth / 2f + side / 2f;
            Assert.AreEqual(side, eastN.localScale.z, 0.001f);
            Assert.AreEqual(Loc01Plan.EastX, eastN.position.x, 0.001f);
            Assert.AreEqual(sideZ, eastN.position.z, 0.001f);
            Assert.AreEqual(-sideZ, eastS.position.z, 0.001f);
            Assert.AreEqual(new Vector3(0.3f, 0.75f, Loc01Plan.EastDoorWidth), lintel.localScale);
            Assert.AreEqual(2.625f, lintel.position.y, 0.001f);

            // Sul (frente)
            var south = Find(Loc01FacadeBuilder.FrontWallSouthName);
            Assert.AreEqual(new Vector3(Loc01Plan.Width + 0.3f, 3f, 0.3f), south.localScale);
            Assert.AreEqual(Loc01Plan.FrontZ, south.position.z, 0.001f);
            Assert.IsNotNull(Find("JanelaCozinha"));
            Assert.IsNotNull(Find("JanelaSala"));
            Assert.IsNotNull(Find("PortaDaFrente"));
        }

        [Test]
        public void KitchenLivingDivider_DoesNotExist()
        {
            Assert.IsNull(GameObject.Find("DivisoriaNorte"));
            Assert.IsNull(GameObject.Find("DivisoriaSul"));
            Assert.IsNull(GameObject.Find("VergaDivisoria"));
            Assert.IsNull(GameObject.Find(Loc01StructureBuilder.DividerName));
        }

        [Test]
        public void UpperFloorSlabAndRoof_MatchGodotWithStairOpening()
        {
            // A laje mantém o nível do Godot (topo a 3,07 m) mas é em peças ao redor do vão da escada
            var slab = Find(Loc01UpperBuilder.SlabName);
            Assert.AreEqual(4, slab.childCount);
            foreach (Transform piece in slab) Assert.AreEqual(3.01f, piece.position.y, 0.001f);
            Assert.AreEqual(Loc01Plan.Width + 0.6f, Find("LajeOeste").localScale.x + Loc01StairBuilder.Width + Find("LajeLeste").localScale.x, 0.001f);
            Assert.IsNotNull(Find(Loc01FacadeBuilder.RoofName));
            Assert.IsNotNull(Find("TelhaSul"));
            Assert.IsNotNull(Find("TelhaNorte"));
            Assert.IsNotNull(Find("Cumeeira"));
            var gable = Find("Frontao").GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(Loc01FacadeBuilder.GableHeight, gable.bounds.size.y, 0.001f);
            Assert.AreEqual(Loc01Plan.Depth - 0.2f, gable.bounds.size.z, 0.001f);
            Assert.AreEqual(Loc01Plan.Width - 0.2f, gable.bounds.size.x, 0.001f);
        }

        [Test]
        public void Daniel_HasGodotHeightFeetOnGroundAndBillboard()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName);
            var cc = daniel.GetComponent<CharacterController>();
            Assert.AreEqual(0.3f, cc.radius, 0.001f);
            Assert.AreEqual(1.7f, cc.height, 0.001f);
            Assert.IsNotNull(daniel.GetComponent<DanielController>());
            Assert.AreEqual(45f, cc.slopeLimit, 0.001f); // a rampa da escada tem 37,5 graus
            Assert.AreEqual(0.3f, cc.stepOffset, 0.001f);

            var sprite = daniel.Find(Loc01DanielBuilder.SpriteName);
            Assert.AreEqual(108f * 0.0175f, sprite.localScale.y, 0.001f);
            Assert.AreEqual(64f * 0.0175f, sprite.localScale.x, 0.001f);
            // Pé tocando o chão (y ~ 0), em pé (sem inclinar) e virado para a câmera
            float feetY = sprite.position.y - sprite.localScale.y / 2f;
            Assert.AreEqual(0f, feetY, 0.1f);
            Assert.AreEqual(0f, sprite.eulerAngles.x, 0.01f);
            Assert.IsNotNull(sprite.GetComponent<YBillboard>());
            Assert.AreEqual(Loc01SpriteCharacter.SpriteShaderName, sprite.GetComponent<MeshRenderer>().sharedMaterial.shader.name);
        }

        [Test]
        public void DanielSheet_ImportKeepsPixelsSharp()
        {
            Assert.IsTrue(File.Exists(Loc01DanielBuilder.SheetPath), "PNG do Daniel sumiu: " + Loc01DanielBuilder.SheetPath);
            var imp = (TextureImporter)AssetImporter.GetAtPath(Loc01DanielBuilder.SheetPath);
            Assert.AreEqual(FilterMode.Point, imp.filterMode);
            Assert.IsFalse(imp.mipmapEnabled);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, imp.textureCompression);
            Assert.AreEqual(TextureWrapMode.Clamp, imp.wrapMode);
            Assert.IsTrue(imp.sRGBTexture);
        }

        [Test]
        public void DanielPose_Follows8Directions()
        {
            Assert.AreEqual(0, DanielController.PoseForDirection(new Vector2(0f, -1f)));  // para a câmera: frente
            Assert.AreEqual(2, DanielController.PoseForDirection(new Vector2(1f, 0f)));   // direita
            Assert.AreEqual(4, DanielController.PoseForDirection(new Vector2(0f, 1f)));   // costas
            Assert.AreEqual(6, DanielController.PoseForDirection(new Vector2(-1f, 0f)));  // esquerda
            Assert.AreEqual(1, DanielController.PoseForDirection(new Vector2(1f, -1f)));  // frente-direita
            Assert.AreEqual(7, DanielController.PoseForDirection(new Vector2(-1f, -1f))); // frente-esquerda
            // A célula fica dentro da folha de 8 quadros
            var st = DanielController.CellST(7);
            Assert.LessOrEqual(st.z + st.x, 1f);
        }

        [Test]
        public void StructureMaterials_HaveBaseAndNormalMaps()
        {
            foreach (var name in new[] { Loc01StructureBuilder.WallNorthName, Loc01StructureBuilder.FloorKitchenName, Loc01StructureBuilder.FloorLivingName, "Grama", "TelhaSul" })
            {
                var mat = Find(name).GetComponent<Renderer>().sharedMaterial;
                Assert.IsNotNull(mat.GetTexture("_BaseMap"), name + ": sem _BaseMap");
                Assert.IsNotNull(mat.GetTexture("_BumpMap"), name + ": sem _BumpMap (normal)");
                Assert.IsTrue(mat.IsKeywordEnabled("_NORMALMAP"), name + ": normal map desligado");
            }
        }

        [Test]
        public void TextureTiling_FollowsWorldSizeNotObjectSize()
        {
            // UV em metros: a parede norte e a oeste têm extensões de UV proporcionais ao tamanho real
            float north = UvExtent(Find(Loc01StructureBuilder.WallNorthName).GetComponent<MeshFilter>().sharedMesh);
            float west = UvExtent(Find(Loc01StructureBuilder.WallWestName).GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(Loc01Plan.Width + 0.3f, north, 0.05f);
            Assert.AreEqual(Loc01Plan.Depth + 0.3f, west, 0.05f);
        }

        static float UvExtent(Mesh mesh)
        {
            float max = 0f;
            var uv = mesh.uv;
            var min2 = new Vector2(float.MaxValue, float.MaxValue);
            var max2 = new Vector2(float.MinValue, float.MinValue);
            foreach (var p in uv) { min2 = Vector2.Min(min2, p); max2 = Vector2.Max(max2, p); }
            max = Mathf.Max(max2.x - min2.x, max2.y - min2.y);
            return max;
        }

        [Test]
        public void MainFurniture_ExistsWithCollider()
        {
            foreach (var name in new[] { "Geladeira", "Fogao", "MesaCozinha", "Sofa", "Estante", "TV", "Tapete" })
                Assert.IsNotNull(Find(name).GetComponent<Collider>(), name + " sem colisor");
        }

        [Test]
        public void Furniture_DoesNotBlockEastDoorway()
        {
            // Vão da porta leste, com folga de 0,5 m para dentro e para fora
            var doorway = new Rect(Loc01Plan.EastX - 0.5f, -Loc01Plan.EastDoorWidth / 2f, 1f, Loc01Plan.EastDoorWidth);
            foreach (var c in SolidFurnitureColliders())
                Assert.IsFalse(FootprintOverlaps(c, doorway), "Móvel bloqueia a porta leste: " + c.name);
        }

        [Test]
        public void KitchenTable_SitsWhereTheStairWasAndLeavesStairFootprintFree()
        {
            // Mesa no lugar da planta e nenhum móvel sólido na pegada da escada (com folga de 0,3 m e a entrada pelo sul)
            var table = Find(Loc01KitchenBuilder.TableName);
            Assert.AreEqual(Loc01Plan.TableX, table.position.x, 0.01f);
            Assert.AreEqual(Loc01Plan.TableZ, table.position.z, 0.01f);
            var o = Loc01StairBuilder.Opening;
            var area = new Rect(o.x - 0.3f, o.y - 1.0f, o.width + 0.6f, o.height + 1.0f);
            foreach (var c in SolidFurnitureColliders())
                Assert.IsFalse(FootprintOverlaps(c, area), "Móvel na área da escada: " + c.name);
        }

        static System.Collections.Generic.List<BoxCollider> SolidFurnitureColliders()
        {
            var list = new System.Collections.Generic.List<BoxCollider>();
            foreach (var c in Find(Loc01HouseBuilder.FurnitureName).GetComponentsInChildren<BoxCollider>())
                if (!c.isTrigger) list.Add(c);
            Assert.IsNotEmpty(list);
            return list;
        }

        /// <summary>Pegada (x, z) do colisor no mundo, pelos 8 cantos da caixa.</summary>
        static bool FootprintOverlaps(BoxCollider c, Rect area)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 8; i++)
            {
                var corner = c.center + Vector3.Scale(c.size * 0.5f, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var w = c.transform.TransformPoint(corner);
                min = Vector2.Min(min, new Vector2(w.x, w.z));
                max = Vector2.Max(max, new Vector2(w.x, w.z));
            }
            return new Rect(min, max - min).Overlaps(area);
        }


        [Test]
        public void janela_oeste_livre_da_escada()
        {
            var st = Game.Editor.Loc01StairBuilder.Opening; // z da escada: yMin..yMax
            var janelas = Find("JanelasOeste").GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("JanelaOeste") && t.name != "JanelasOeste").ToList();
            Assert.IsNotEmpty(janelas, "Sem janela oeste");
            foreach (var j in janelas)
            {
                float z0 = j.position.z - j.lossyScale.z / 2f, z1 = j.position.z + j.lossyScale.z / 2f;
                Assert.That(z1 <= st.yMin || z0 >= st.yMax, j.name + " sobrepõe a faixa z da escada (" + z0 + ".." + z1 + ")");
            }
        }
    }
}
