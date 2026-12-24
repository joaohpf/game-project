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
    /// <summary>Etapa 5 da Loc01: correções do toggle da fachada (sem reaplicar por frame, histerese, sombra original), Daniel na rampa e créditos.</summary>
    public class Loc01Stage5ToggleTests : Loc01SceneFixture
    {
        // ---------- Toggle: sem reaplicar por frame, histerese, sombra original ----------

        [Test]
        public void FacadeToggle_DoesNotReapplyWhenLevelIsUnchanged()
        {
            var toggle = Toggle();
            toggle.SetLevel(HouseLevel.Ground);
            int count = toggle.ApplyCount;
            for (int i = 0; i < 120; i++) // 120 "frames" no mesmo nível
            {
                toggle.UpdateLevel(0.03f);
                toggle.SetLevel(HouseLevel.Ground);
            }
            Assert.AreEqual(count, toggle.ApplyCount, "Reaplicou os renderers sem o nível mudar");
            toggle.UpdateLevel(3.07f);
            Assert.AreEqual(count + 1, toggle.ApplyCount);
            Assert.AreEqual(HouseLevel.Upper, toggle.Level);
            toggle.SetLevel(HouseLevel.Outside);
        }

        [Test]
        public void brasa_nao_apaga_com_daniel_em_cima()
        {
            var toggle = Toggle();
            var ember = Find(Loc01BarbecueBuilder.EmberLightName).GetComponent<Light>();
            var kitchen = Find(Loc01HouseBuilder.RootName).GetComponentsInChildren<Light>(true)
                .Where(l => l.shadows != LightShadows.None && l.type == LightType.Point && l.transform.position.y < Loc01Util.UpperFloorY
                            && l.transform.position.x < Loc01Plan.EastX && l.transform.position.z > Loc01Plan.FrontZ).ToArray();
            Assert.AreNotEqual(LightShadows.None, ember.shadows, "A brasa tem sombra: é isso que a punha na lista do térreo");
            Assert.IsNotEmpty(kitchen);
            try
            {
                toggle.SetLevel(HouseLevel.Upper);
                Assert.IsTrue(ember.enabled, "A brasa do quintal apagou");
                Assert.IsTrue(kitchen.All(l => !l.enabled), "As luzes com sombra de dentro do térreo continuam apagando");
            }
            finally { toggle.SetLevel(HouseLevel.Outside); }
        }

        [Test]
        public void FacadeToggle_FloorThresholdHasHysteresis()
        {
            var toggle = Toggle();
            toggle.SetLevel(HouseLevel.Ground);
            toggle.UpdateLevel(2.6f);   // entre 2,5 e 2,7: continua no térreo
            Assert.AreEqual(HouseLevel.Ground, toggle.Level);
            toggle.UpdateLevel(2.8f);   // passou de 2,7: sobe
            Assert.AreEqual(HouseLevel.Upper, toggle.Level);
            toggle.UpdateLevel(2.6f);   // entre os dois limiares: continua no 2º andar
            Assert.AreEqual(HouseLevel.Upper, toggle.Level);
            toggle.UpdateLevel(2.4f);   // abaixo de 2,5: desce
            Assert.AreEqual(HouseLevel.Ground, toggle.Level);
            Assert.AreEqual(HouseLevel.Upper, HouseFacadeToggle.LevelFor(true, 2.6f, HouseLevel.Upper));
            Assert.AreEqual(HouseLevel.Ground, HouseFacadeToggle.LevelFor(true, 2.6f, HouseLevel.Ground));
            toggle.SetLevel(HouseLevel.Outside);
        }

        [Test]
        public void FacadeToggle_ShowingAgainRestoresOriginalShadowMode()
        {
            var root = new GameObject("ToggleTeste");
            try
            {
                root.AddComponent<BoxCollider>().isTrigger = true;
                var toggle = root.AddComponent<HouseFacadeToggle>();
                var twoSided = Cube(root.transform, "DuasFaces", ShadowCastingMode.TwoSided);
                var on = Cube(root.transform, "Normal", ShadowCastingMode.On);
                var off = Cube(root.transform, "SemSombra", ShadowCastingMode.Off);
                var so = new SerializedObject(toggle);
                var prop = so.FindProperty("roof");
                prop.arraySize = 3;
                prop.GetArrayElementAtIndex(0).objectReferenceValue = twoSided;
                prop.GetArrayElementAtIndex(1).objectReferenceValue = on;
                prop.GetArrayElementAtIndex(2).objectReferenceValue = off;
                so.ApplyModifiedPropertiesWithoutUndo();

                toggle.SetLevel(HouseLevel.Outside);
                toggle.SetLevel(HouseLevel.Ground); // some (telhado só aparece fora)
                Assert.AreEqual(ShadowCastingMode.ShadowsOnly, twoSided.GetComponent<Renderer>().shadowCastingMode);
                Assert.AreEqual(ShadowCastingMode.ShadowsOnly, on.GetComponent<Renderer>().shadowCastingMode);
                Assert.IsFalse(off.GetComponent<Renderer>().enabled);
                toggle.SetLevel(HouseLevel.Outside);
                Assert.AreEqual(ShadowCastingMode.TwoSided, twoSided.GetComponent<Renderer>().shadowCastingMode, "Não pode forçar On");
                Assert.AreEqual(ShadowCastingMode.On, on.GetComponent<Renderer>().shadowCastingMode);
                Assert.AreEqual(ShadowCastingMode.Off, off.GetComponent<Renderer>().shadowCastingMode);
                Assert.IsTrue(off.GetComponent<Renderer>().enabled);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static GameObject Cube(Transform parent, string name, ShadowCastingMode mode)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.GetComponent<Renderer>().shadowCastingMode = mode;
            return go;
        }

        // ---------- Daniel / assets ----------

        [Test]
        public void Daniel_StaysGluedToTheRampWhenWalkingDown()
        {
            Assert.AreEqual(-0.5f, DanielController.GroundStick(0f), 0.0001f);
            Assert.AreEqual(-0.5f, DanielController.GroundStick(0.3f), 0.0001f);
            Assert.AreEqual(-5.6f, DanielController.GroundStick(DanielController.RunSpeed), 0.0001f);
            Assert.Less(DanielController.GroundStick(DanielController.WalkSpeed), -3f);
        }

        [Test]
        public void NewModels_AreCreditedAsCc0()
        {
            var credits = File.ReadAllText("Assets/_Game/Art/CREDITOS.md");
            foreach (var id in new[] { "plastic_monobloc_chair_01", "plastic_crate_02", "boombox", "small_lpg_tank", "dirty_football", "trashbag", "cement_bag", "planter_pot_clay", "plastic_broom", "garden_hose_wall_mounted_01", "shrub_02", "shrub_03", "yellow_onion", "food_lime_01", "hamburger_buns", "power_box_01", "yellow_plaster", "concrete_floor_worn_001", "red_brick_03" })
                Assert.IsTrue(credits.Contains(id), "CREDITOS.md sem " + id);
            foreach (var id in new[] { "plastic_monobloc_chair_01", "plastic_crate_02", "boombox", "small_lpg_tank", "dirty_football", "trashbag", "cement_bag", "planter_pot_clay", "plastic_broom", "garden_hose_wall_mounted_01", "shrub_02", "shrub_03", "yellow_onion", "food_lime_01", "hamburger_buns", "power_box_01" })
                Assert.IsTrue(File.Exists(Loc01Props.Dir + "/" + id + "/" + id + "_1k.fbx"), "FBX ausente: " + id);
        }
    }
}
