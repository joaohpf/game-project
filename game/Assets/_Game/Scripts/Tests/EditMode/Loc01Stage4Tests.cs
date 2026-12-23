using System.Linq;
using Game.Cameras;
using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Tests.EditMode
{
    /// <summary>Etapa 4 da Loc01: câmera mais perto, paredes cortadas, escada, 2º andar caminhável, toggle por andar e contorno.</summary>
    public class Loc01Stage4Tests
    {
        bool _fog;
        Color _ambient;
        AmbientMode _ambientMode;

        [OneTimeSetUp]
        public void BuildOnce()
        {
            _fog = RenderSettings.fog;
            _ambient = RenderSettings.ambientLight;
            _ambientMode = RenderSettings.ambientMode;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Loc01HouseBuilder.BuildInto(scene);
            Physics.SyncTransforms();
        }

        [OneTimeTearDown]
        public void Restore()
        {
            RenderSettings.fog = _fog;
            RenderSettings.ambientLight = _ambient;
            RenderSettings.ambientMode = _ambientMode;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, "Objeto não encontrado: " + name);
            return go.transform;
        }

        // ---------- Câmera ----------

        [Test]
        public void Camera_IsCloseLowFovPerspectiveFollowingDaniel()
        {
            var cam = Camera.main;
            Assert.IsNotNull(cam, "Câmera principal ausente");
            Assert.IsFalse(cam.orthographic);
            Assert.AreEqual(Loc01HouseBuilder.CameraFieldOfView, cam.fieldOfView, 0.001f);
            var e = cam.transform.eulerAngles;
            Assert.AreEqual(Loc01HouseBuilder.CameraPitch, e.x, 0.01f);
            Assert.AreEqual(360f + Loc01HouseBuilder.CameraYaw, e.y, 0.01f);

            // Distância até o foco (Daniel + 0,8 m) e tamanho do Daniel na tela: ~35-40% da altura (câmera baixa e perto)
            var daniel = Find(Loc01DanielBuilder.DanielName);
            float dist = Vector3.Distance(cam.transform.position, daniel.position + Vector3.up * 0.8f);
            Assert.AreEqual(Loc01HouseBuilder.CameraDistance, dist, 0.01f);
            float top = cam.WorldToViewportPoint(daniel.position + Vector3.up * Loc01DanielBuilder.SpriteHeight).y;
            float bottom = cam.WorldToViewportPoint(daniel.position).y;
            Assert.That(top - bottom, Is.InRange(0.30f, 0.42f), "Daniel deve ocupar ~35-40% da altura da tela");
            Assert.IsNotNull(cam.GetComponent<FollowCamera>());
            Assert.IsTrue(cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing);
        }

        [Test]
        public void FollowCamera_ClampsFocusInsideTerrain()
        {
            var min = new Vector3(-13f, -50f, -6f);
            var max = new Vector3(15f, 50f, 6f);
            Assert.AreEqual(new Vector3(-13f, 3f, 6f), FollowCamera.ClampFocus(new Vector3(-40f, 3f, 20f), min, max));
            Assert.AreEqual(new Vector3(2f, 3.8f, 0f), FollowCamera.ClampFocus(new Vector3(2f, 3.8f, 0f), min, max));
        }

        // ---------- Paredes cortadas ----------

        [Test]
        public void CutWalls_UsePlasterWithVisibleNonBlackCap()
        {
            foreach (var group in new[] { Loc01FacadeBuilder.FrontCutName, Loc01StructureBuilder.WallEastLowName, Loc01UpperBuilder.UpperFrontCutName })
            {
                var g = Find(group);
                var renderers = g.GetComponentsInChildren<Renderer>(true);
                var bodies = renderers.Where(r => r.sharedMaterial.name == "M_Loc01_Parede").ToArray();
                Assert.IsNotEmpty(bodies, group + ": sem corpo de parede cortada em reboco");
                foreach (var r in bodies) Assert.AreEqual(Loc01Util.CutHeight, r.bounds.size.y, 0.06f, group + "/" + r.name + ": altura do corte");
                foreach (var r in renderers)
                {
                    Assert.AreNotEqual("M_Loc01_VerdeEscuro", r.sharedMaterial.name, group + "/" + r.name + ": verde escuro parece preto");
                    Assert.AreNotEqual("M_Loc01_Preto", r.sharedMaterial.name, group + "/" + r.name);
                }
                foreach (var cap in renderers.Where(r => r.sharedMaterial.name == "M_Loc01_ParedeCorte"))
                    Assert.Greater(cap.sharedMaterial.GetColor("_BaseColor").maxColorComponent, 0.3f, "Topo do corte escuro demais (parece preto): " + cap.name);
                Assert.IsNotEmpty(renderers.Where(r => r.sharedMaterial.name == "M_Loc01_ParedeCorte"), group + ": sem topo do corte visível");
                Assert.IsEmpty(g.GetComponentsInChildren<Collider>(true), group + ": cortada não tem colisão (a parede inteira é quem colide)");
            }
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<Material>(Loc01Util.ArtDir + "/M_Loc01_ParedeBaixa.mat"), "Material verde escuro antigo deve ter sido apagado");
        }

        // ---------- Escada ----------

        [Test]
        public void Stair_SitsAgainstTheWestWallAndTheKitchenTableTookItsOldPlace()
        {
            var stair = Find(Loc01StairBuilder.StairName);
            var o = Loc01StairBuilder.Opening;
            Assert.AreEqual(-11.2f, o.center.x, 0.001f);
            Assert.GreaterOrEqual(o.xMin, -11.71f, "Escada atravessa a parede oeste");
            Assert.LessOrEqual(o.xMin, -11.65f, "Escada não está encostada na parede oeste");
            Assert.AreEqual(Loc01StairBuilder.Risers, stair.GetComponentsInChildren<Renderer>().Count(r => r.name.StartsWith("Espelho")));
            Assert.AreEqual(Loc01StairBuilder.Risers - 1, stair.GetComponentsInChildren<Renderer>().Count(r => r.name.StartsWith("Piso")));
            // A mesa fica no lugar antigo da escada (x -8,3..-7,3; z -3,8..-0,05)
            var tpos = Find(Loc01KitchenBuilder.TableName).position;
            Assert.That(tpos.x, Is.InRange(-8.3f, -7.3f));
            Assert.That(tpos.z, Is.InRange(-3.8f, -0.05f));
            var table = Find(Loc01KitchenBuilder.TableName).GetComponent<BoxCollider>();
            var tableBounds = table.bounds;
            Assert.IsFalse(tableBounds.Intersects(new Bounds(new Vector3(o.center.x, 1f, o.center.y), new Vector3(o.width + 0.2f, 3f, o.height + 0.2f))), "Mesa sobrepõe a escada");
        }

        [Test]
        public void StairOpening_HasNoPartitionOrFurnitureAbove_AndTopLandsInTheCorridorStrip()
        {
            var o = Loc01StairBuilder.Opening;
            var hits = Physics.OverlapBox(new Vector3(o.center.x, Loc01Util.UpperFloorY + 1.0f, o.center.y), new Vector3(o.width / 2f - 0.02f, 0.8f, o.height / 2f), Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                .Where(c => !c.transform.IsChildOf(Find(Loc01StairBuilder.StairName))).Select(c => c.name).ToArray();
            Assert.IsEmpty(hits, "Algo no 2º andar sobre o vão da escada: " + string.Join(", ", hits));
            // O topo (z do último degrau) fica antes do corredor (z -0,05) e a faixa até ele está livre de parede
            Assert.Less(Loc01StairBuilder.EndZ, -0.05f);
            Assert.That(Loc01StairBuilder.StartZ - 0.1f, Is.GreaterThan(Loc01UpperBuilder.InZ0), "Escada começa colada na parede da frente");
            // Banheiro encostado ao lado leste do vão, sem invadir a escada
            Assert.GreaterOrEqual(Loc01UpperBuilder.BathroomX0, o.xMax);
        }

        [Test]
        public void Stair_RampIsClimbableAndSlabOpeningMatches()
        {
            var ramp = Find(Loc01StairBuilder.RampName).GetComponent<BoxCollider>();
            Assert.IsFalse(ramp.isTrigger);
            Assert.Less(Loc01StairBuilder.RampDegrees, 45f, "Rampa acima do slopeLimit do Daniel");
            // Raios de cima: sobem juntos com a escada (altura cresce ~0,19 m por degrau)
            float last = -1f;
            for (int i = 1; i <= 14; i++)
            {
                float z = Loc01StairBuilder.StartZ + Loc01StairBuilder.Tread * (i - 0.5f);
                Assert.IsTrue(Physics.Raycast(new Vector3(Loc01StairBuilder.CenterX, 8f, z), Vector3.down, out var hit, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), "Sem chão no degrau " + i);
                Assert.AreEqual(Loc01StairBuilder.Riser * i, hit.point.y, 0.25f, "Altura do degrau " + i);
                Assert.Greater(hit.point.y, last);
                last = hit.point.y;
            }
            // Vão da laje: sem chão do 2º andar sobre a escada e com chão logo depois do topo
            Assert.IsTrue(Physics.Raycast(new Vector3(Loc01StairBuilder.CenterX, 8f, -2f), Vector3.down, out var inside, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore));
            Assert.AreEqual(Loc01StairBuilder.RampName, inside.collider.name);
            Assert.IsTrue(Physics.Raycast(new Vector3(Loc01StairBuilder.CenterX, 8f, Loc01StairBuilder.EndZ + 0.4f), Vector3.down, out var top, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore));
            Assert.AreEqual(Loc01Util.UpperFloorY, top.point.y, 0.03f);
        }

        // ---------- 2º andar ----------

        [Test]
        public void UpperFloor_IsWalkableAndHasBedroomNurseryBathroomWithColliders()
        {
            foreach (var spot in new[] { new Vector2(-8.2f, 2.0f), new Vector2(-3f, 3.0f), new Vector2(-6f, 0.65f), new Vector2(-10f, -2f), new Vector2(-2f, -1.5f) })
            {
                Assert.IsTrue(Physics.Raycast(new Vector3(spot.x, 8f, spot.y), Vector3.down, out var hit, 20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), "Sem chão em " + spot);
                Assert.AreEqual(Loc01Util.UpperFloorY, hit.point.y, 0.05f, "Chão do 2º andar em " + spot);
            }
            Assert.IsNotNull(Find(Loc01BedroomBuilder.BedName).GetComponent<BoxCollider>());
            Assert.AreEqual(2, Object.FindObjectsByType<Transform>().Count(t => t.name == Loc01BedroomBuilder.NightstandName));
            Assert.IsNotNull(Find(Loc01BedroomBuilder.WardrobeName).GetComponent<BoxCollider>());
            Assert.IsNotNull(Find(Loc01NurseryBuilder.RoomName));
            Assert.IsNotNull(Find(Loc01NurseryBuilder.LadderName).GetComponent<BoxCollider>(), "Escada de pintor sem colisão");
            Assert.IsNotNull(Find("LonaChao"));
            Assert.IsNotNull(Find("LataTinta"));
            Assert.IsNotNull(Find("PainelBerco1"));
            Assert.IsNotNull(Find(Loc01UpperRoomsBuilder.BathroomName));
            Assert.IsNotNull(Find("Banheira").GetComponent<BoxCollider>());
            Assert.IsNotNull(Find(Loc01UpperRoomsBuilder.CorridorName));
        }

        [Test]
        public void UpperPartitions_BlockWholeHeightButShowOnlyOneMeter()
        {
            var div = Find("DivBebe");
            var col = div.Find("Colisor").GetComponent<BoxCollider>();
            Assert.AreEqual(Loc01UpperBuilder.WallH, col.size.y, 0.01f);
            var body = div.Find("Corte").GetComponent<Renderer>();
            Assert.AreEqual(Loc01Util.CutHeight, body.bounds.size.y, 0.05f);
        }

        // ---------- Toggle por andar ----------

        [Test]
        public void FacadeToggle_ByLevel_HidesRightGroupsKeepsColliders()
        {
            var toggle = Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<HouseFacadeToggle>();
            var roof = Find(Loc01FacadeBuilder.RoofName).gameObject;
            var groundFront = Find(Loc01FacadeBuilder.FrontWallName).gameObject;
            var groundCut = Find(Loc01FacadeBuilder.FrontCutName).gameObject;
            var eastFull = Find("ParedesLeste").gameObject;
            var eastCut = Find(Loc01StructureBuilder.WallEastLowName).gameObject;
            var upper = Find(Loc01UpperBuilder.UpperFloorName).gameObject;
            var upperFront = Find(Loc01UpperBuilder.UpperFrontName).gameObject;
            var upperCut = Find(Loc01UpperBuilder.UpperFrontCutName).gameObject;
            var all = Object.FindObjectsByType<Collider>(FindObjectsInactive.Include);

            void Check(HouseLevel level, bool vRoof, bool vGround, bool vGroundCut, bool vUpper, bool vUpperFront, bool vUpperCut)
            {
                toggle.SetLevel(level);
                AssertVisible(roof, vRoof);
                AssertVisible(groundFront, vGround);
                AssertVisible(eastFull, vGround);
                AssertVisible(groundCut, vGroundCut);
                AssertVisible(eastCut, vGroundCut);
                AssertVisible(upper, vUpper);
                AssertVisible(upperFront, vUpperFront);
                AssertVisible(upperCut, vUpperCut);
                foreach (var c in all) Assert.IsTrue(c.enabled, level + ": colisor desligado: " + c.name);
            }

            Check(HouseLevel.Outside, true, true, false, true, true, false);
            Check(HouseLevel.Ground, false, false, true, false, false, false);
            Check(HouseLevel.Upper, false, true, false, true, false, true);
            Assert.IsNotNull(Find(Loc01FacadeBuilder.FrontWallSouthName).GetComponent<Collider>());

            // Escondido mantém a sombra (o telhado e a laje continuam bloqueando a luz)
            toggle.SetLevel(HouseLevel.Ground);
            Assert.AreEqual(ShadowCastingMode.ShadowsOnly, Find("TelhaSul").GetComponent<Renderer>().shadowCastingMode);
            toggle.SetLevel(HouseLevel.Outside);
            AssertVisible(roof, true);
            Assert.AreEqual(ShadowCastingMode.On, Find("TelhaSul").GetComponent<Renderer>().shadowCastingMode);
        }

        [Test]
        public void FacadeToggle_LevelFollowsHeight()
        {
            Assert.AreEqual(HouseLevel.Outside, HouseFacadeToggle.LevelFor(false, 0f, HouseLevel.Ground));
            Assert.AreEqual(HouseLevel.Ground, HouseFacadeToggle.LevelFor(true, 0.03f, HouseLevel.Ground));
            Assert.AreEqual(HouseLevel.Ground, HouseFacadeToggle.LevelFor(true, 1.5f, HouseLevel.Ground)); // no meio da escada
            Assert.AreEqual(HouseLevel.Upper, HouseFacadeToggle.LevelFor(true, 3.07f, HouseLevel.Ground));
        }

        static void AssertVisible(GameObject root, bool visible)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            Assert.IsNotEmpty(renderers, root.name + " sem renderers");
            foreach (var r in renderers) Assert.AreEqual(visible, HouseFacadeToggle.IsVisible(r), root.name + "/" + r.name);
        }

        // ---------- Visual: contorno, volume, luz ----------

        [Test]
        public void PcRenderer_HasOutlineFeatureAndOnlyOne()
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Loc01PostFxBuilder.PcRendererPath);
            var features = data.rendererFeatures.OfType<FullScreenPassRendererFeature>().Where(f => f.name == Loc01PostFxBuilder.OutlineFeatureName).ToArray();
            Assert.AreEqual(1, features.Length);
            Assert.AreEqual(Loc01PostFxBuilder.OutlineShaderName, features[0].passMaterial.shader.name);
            Assert.IsTrue(features[0].requirements.HasFlag(ScriptableRenderPassInput.Depth));
            Assert.IsTrue(features[0].requirements.HasFlag(ScriptableRenderPassInput.Normal));
            Assert.IsTrue(data.rendererFeatures.Any(f => f is ScreenSpaceAmbientOcclusion), "SSAO do PC_Renderer sumiu");
            Assert.IsTrue(features[0].passMaterial.shader.isSupported);
        }

        [Test]
        public void Volume_HasBloomVignetteWarmGradingAndSceneHasFogAndShadowedLights()
        {
            var volume = Find(Loc01PostFxBuilder.VolumeName).GetComponent<Volume>();
            Assert.IsTrue(volume.isGlobal);
            Assert.IsTrue(volume.sharedProfile.TryGet(out Bloom bloom) && bloom.intensity.value > 0f && bloom.intensity.value < 0.6f);
            Assert.IsTrue(volume.sharedProfile.TryGet(out Vignette vignette) && vignette.intensity.value < 0.4f);
            Assert.IsTrue(volume.sharedProfile.TryGet(out ColorAdjustments grading));
            Assert.Greater(grading.colorFilter.value.r, grading.colorFilter.value.b, "Color grading deve ser quente");
            Assert.IsTrue(RenderSettings.fog);
            var lights = Object.FindObjectsByType<Light>();
            Assert.GreaterOrEqual(lights.Count(l => l.shadows != LightShadows.None && l.type == LightType.Point), 3, "Luzes principais com sombra");
            Assert.AreEqual(LightShadows.Soft, Find("LuzCozinha").GetComponent<Light>().shadows);
            Assert.IsNotNull(Find(Loc01DetailBuilder.CeilingLampKitchenName), "Lâmpada de teto da cozinha");
        }

        [Test]
        public void HouseDetails_BaseboardsFramesSwitchesAndSideboardExist()
        {
            Assert.IsNotNull(Find("BatenteFrente"));
            Assert.IsNotNull(Find("BatenteLeste"));
            Assert.IsNotNull(Find("BatenteFrenteBaixo"));
            Assert.IsNotNull(Find("Interruptor"));
            Assert.IsNotNull(Find("Tomada"));
            Assert.IsNotNull(Find("RodapeNorte"));
            Assert.IsNotNull(Find(Loc01DetailBuilder.SideboardName).GetComponent<BoxCollider>(), "O canto da escada antiga deve ter móvel");
            Assert.IsNotNull(Find("Capacho"));
        }

        [Test]
        public void UnusedTextures_WereDeleted()
        {
            foreach (var f in new[] { "T_Grama_Diff.jpg", "T_Ladrilho_Diff.png", "T_ParedeReboco_Diff.jpg", "T_Parquet_Diff.jpg", "Tex/esmalte.png", "Tex/madeira_pintada.png", "Tex/manta.png" })
                Assert.IsFalse(System.IO.File.Exists(Loc01Util.ArtDir + "/" + f), f + " deveria ter sido apagada");
        }
    }
}
