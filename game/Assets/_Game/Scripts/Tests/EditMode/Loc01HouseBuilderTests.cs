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
        Scene _scene;
        Color _ambient;
        AmbientMode _ambientMode;
        bool _fog;
        Color _fogColor;
        float _fogDensity;
        FogMode _fogMode;

        [SetUp]
        public void SetUp()
        {
            // O builder mexe em RenderSettings (global): guarda para restaurar
            _ambient = RenderSettings.ambientLight;
            _ambientMode = RenderSettings.ambientMode;
            _fog = RenderSettings.fog;
            _fogColor = RenderSettings.fogColor;
            _fogDensity = RenderSettings.fogDensity;
            _fogMode = RenderSettings.fogMode;
            _scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Loc01HouseBuilder.BuildInto(_scene);
        }

        [TearDown]
        public void TearDown()
        {
            RenderSettings.ambientMode = _ambientMode;
            RenderSettings.ambientLight = _ambient;
            RenderSettings.fog = _fog;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogDensity = _fogDensity;
            RenderSettings.fogMode = _fogMode;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, "Objeto não encontrado: " + name);
            return go.transform;
        }

        [Test]
        public void Floors_MatchGodotSizeAndPosition()
        {
            var kitchen = Find(Loc01StructureBuilder.FloorKitchenName);
            var living = Find(Loc01StructureBuilder.FloorLivingName);
            Assert.AreEqual(new Vector3(7f, 0.1f, 10f), kitchen.localScale);
            Assert.AreEqual(-8.5f, kitchen.position.x, 0.001f);
            Assert.AreEqual(new Vector3(7f, 0.1f, 10f), living.localScale);
            Assert.AreEqual(-1.5f, living.position.x, 0.001f);
        }

        [Test]
        public void Walls_BackEastAndFront_HaveGodotSizes()
        {
            var north = Find(Loc01StructureBuilder.WallNorthName);
            var west = Find(Loc01StructureBuilder.WallWestName);
            Assert.AreEqual(3f, north.localScale.y, 0.001f);
            Assert.AreEqual(5f, north.position.z, 0.001f);
            Assert.AreEqual(3f, west.localScale.y, 0.001f);
            Assert.AreEqual(-12f, west.position.x, 0.001f);

            // Leste: dois trechos de 3 m com vão de porta de 3,2 m e verga
            var eastN = Find(Loc01StructureBuilder.WallEastNorthName);
            var eastS = Find(Loc01StructureBuilder.WallEastSouthName);
            var lintel = Find(Loc01StructureBuilder.WallEastLintelName);
            Assert.AreEqual(new Vector3(0.3f, 3f, 3.55f), eastN.localScale);
            Assert.AreEqual(2f, eastN.position.x, 0.001f);
            Assert.AreEqual(3.375f, eastN.position.z, 0.001f);
            Assert.AreEqual(-3.375f, eastS.position.z, 0.001f);
            Assert.AreEqual(new Vector3(0.3f, 0.75f, 3.2f), lintel.localScale);
            Assert.AreEqual(2.625f, lintel.position.y, 0.001f);

            // Sul (frente): 14,3 x 3 em z=-5
            var south = Find(Loc01FacadeBuilder.FrontWallSouthName);
            Assert.AreEqual(new Vector3(14.3f, 3f, 0.3f), south.localScale);
            Assert.AreEqual(-5f, south.position.z, 0.001f);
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
            Assert.AreEqual(14.6f, Find("LajeOeste").localScale.x + Loc01StairBuilder.Width + Find("LajeLeste").localScale.x, 0.001f);
            Assert.IsNotNull(Find(Loc01FacadeBuilder.RoofName));
            Assert.IsNotNull(Find("TelhaSul"));
            Assert.IsNotNull(Find("TelhaNorte"));
            Assert.IsNotNull(Find("Cumeeira"));
            var gable = Find("Frontao").GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(2.2f, gable.bounds.size.y, 0.001f);
            Assert.AreEqual(9.8f, gable.bounds.size.z, 0.001f);
            Assert.AreEqual(13.8f, gable.bounds.size.x, 0.001f);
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
            Assert.AreEqual("Universal Render Pipeline/Unlit", sprite.GetComponent<MeshRenderer>().sharedMaterial.shader.name);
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
            // UV em metros: a parede de 14,3 m e a de 10,3 m têm extensões de UV proporcionais ao tamanho real
            float north = UvExtent(Find(Loc01StructureBuilder.WallNorthName).GetComponent<MeshFilter>().sharedMesh);
            float west = UvExtent(Find(Loc01StructureBuilder.WallWestName).GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(14.3f, north, 0.05f);
            Assert.AreEqual(10.3f, west, 0.05f);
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
            // Vão da porta leste: x ~ 2, |z| < 1,6 (com folga de 0,5 m para dentro e para fora)
            var doorway = new Rect(1.5f, -1.6f, 1f, 3.2f);
            foreach (var c in SolidFurnitureColliders())
                Assert.IsFalse(FootprintOverlaps(c, doorway), "Móvel bloqueia a porta leste: " + c.name);
        }

        [Test]
        public void KitchenTable_SitsWhereTheStairWasAndLeavesStairFootprintFree()
        {
            // Mesa no lugar antigo da escada (x -7,8; z -1,9) e nenhum móvel sólido na pegada da escada nova (com folga de 0,3 m e a entrada pelo sul)
            var table = Find(Loc01KitchenBuilder.TableName);
            Assert.AreEqual(-7.8f, table.position.x, 0.01f);
            Assert.AreEqual(-1.9f, table.position.z, 0.01f);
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
