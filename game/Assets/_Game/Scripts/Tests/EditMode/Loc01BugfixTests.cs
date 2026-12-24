using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Game.Editor;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode
{
    /// <summary>Regressões da revisão do prólogo: alocação por quadro, cache das formas, Bruna no banquinho e prefabs.</summary>
    public class Loc01BugfixTests : Loc01SceneFixture
    {
        /// <summary>Regressão alocacao-por-quadro: o texto da missão é pedido todo quadro.</summary>
        [Test]
        public void texto_da_missao_nao_aloca_a_cada_pedido()
        {
            var first = HudTextView.Mission("pintar o quarto", 1, 3, "paredes");
            Assert.AreEqual("MISSÃO: pintar o quarto (1/3 paredes)", first);
            Assert.AreSame(first, HudTextView.Mission("pintar o quarto", 1, 3, "paredes"));
            TestDelegate again = () => { HudTextView.Mission("pintar o quarto", 1, 3, "paredes"); };
            again(); // a primeira chamada compila o delegate (e cria os textos literais dele)
            Assert.That(again, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void empurrar_o_berco_nao_aloca()
        {
            var room = new Rect(0f, 0f, 3f, 3f);
            var obstacles = new List<Rect> { new Rect(2.5f, 2.5f, 0.4f, 0.4f) };
            var half = new Vector2(0.52f, 0.29f);
            Vector2 crib = new Vector2(1.5f, 1.5f), person = new Vector2(1.5f, 0.9f);
            var moved = CribPush.Move(room, obstacles, crib, half, person, Vector2.up * 0.02f);
            Assert.Greater(moved.y, 0f);
            Assert.That(() => { CribPush.Move(room, obstacles, crib, half, person, Vector2.up * 0.02f); }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void o_rolo_no_cursor_nao_aloca()
        {
            var paint = Object.FindObjectsByType<PaintDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
            var framed = typeof(PaintDirector).GetField("_framed", BindingFlags.NonPublic | BindingFlags.Instance);
            framed.SetValue(paint, paint.Walls[0]);
            try
            {
                var show = (Action<Ray>)typeof(PaintDirector).GetMethod("ShowRoller", BindingFlags.NonPublic | BindingFlags.Instance).CreateDelegate(typeof(Action<Ray>), paint);
                var ray = new Ray(paint.Walls[0].PointAt(0.5f, 0.5f) - paint.Walls[0].transform.forward, paint.Walls[0].transform.forward);
                show(ray);
                Assert.That(() => { show(ray); }, Is.Not.AllocatingGCMemory());
            }
            finally { framed.SetValue(paint, null); }
        }

        [Test]
        public void cache_do_loft_da_malha_diferente_para_medida_diferente()
        {
            var parent = new GameObject("teste_loft").transform;
            Mesh Place(float width) => Loc01Loft.Place("forma", parent, Vector3.zero, null, "teste_cache",
                () => Loc01Loft.Rings(8, new Loc01Loft.Ring(width, 0.2f, 0f), new Loc01Loft.Ring(width, 0.2f, 0.1f))).GetComponent<MeshFilter>().sharedMesh;
            var made = new List<Mesh>();
            try
            {
                made.Add(Place(0.3f));
                made.Add(Place(0.4f));
                Assert.AreNotSame(made[0], made[1]);
                Assert.AreNotEqual(made[0].name, made[1].name);
                Assert.AreSame(made[0], Place(0.3f), "Mesma medida, mesma malha");
            }
            finally
            {
                Object.DestroyImmediate(parent.gameObject);
                foreach (var mesh in made.Distinct()) Object.DestroyImmediate(mesh, true);
                Loc01MeshCache.Reload();
            }
        }

        [Test]
        public void a_bruna_sentada_no_banquinho_aparece_da_camera()
        {
            var nursery = Object.FindObjectsByType<NurseryStates>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
            var bruna = Find(Loc01BrunaBuilder.BrunaName);
            var sprite = bruna.Find("Sprite");
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            var oldBruna = bruna.position;
            var oldSprite = sprite.localPosition;
            var oldPos = cam.transform.position;
            var oldRot = cam.transform.rotation;
            float oldAspect = cam.aspect;
            Toggle().SetLevel(HouseLevel.Upper);
            nursery.SetState(NurseryState.Painting);
            try
            {
                bruna.position = Loc01NurseryBuilder.BrunaSeat;
                var local = sprite.localPosition;
                local.y = sprite.localScale.y / 2f - PaintDirector.SitDrop;
                sprite.localPosition = local;
                var follow = cam.GetComponent<Game.Cameras.FollowCamera>();
                var so = new SerializedObject(follow);
                cam.aspect = 16f / 9f;
                follow.PoseFor(Game.Cameras.FollowCamera.ClampFocus(Loc01NurseryBuilder.DanielStart + Vector3.up * 0.8f,
                    so.FindProperty("focusMin").vector3Value, so.FindProperty("focusMax").vector3Value), 1f, 0f, out var pos, out var rot);
                cam.transform.SetPositionAndRotation(pos, rot);
                var occluders = new[] { Loc01UpperBuilder.PartitionsName, Loc01UpperBuilder.UpperFrontCutName, Loc01NurseryBuilder.CoverName, Loc01NurseryBuilder.CribBoxName }
                    .SelectMany(n => Find(n).GetComponentsInChildren<Renderer>())
                    .Where(r => r.enabled && r.GetComponentsInParent<Transform>().All(t => t.name != Loc01DoorBuilder.NurseryDoorName && t.name != Loc01DoorBuilder.BedroomDoorName))
                    .Select(r => r.bounds).ToArray();
                // cabeça e tronco: do tampo da caixa para cima, na largura do desenho
                float bottom = Loc01NurseryBuilder.BrunaSeat.y + 0.55f, top = sprite.position.y + sprite.localScale.y / 2f - 0.25f;
                var upper = new Bounds(new Vector3(bruna.position.x, (bottom + top) / 2f, bruna.position.z), new Vector3(0.3f, top - bottom, 0.3f));
                float seen = Loc01BedroomTests.Visible(cam, upper, occluders);
                Debug.Log($"[quartinho] Bruna sentada: {seen:P0}");
                Assert.Greater(seen, 0.75f);
                var view = cam.WorldToViewportPoint(upper.center);
                Assert.That(view.x, Is.InRange(0.05f, 0.95f));
                Assert.That(view.y, Is.InRange(0.05f, 0.95f));
            }
            finally
            {
                bruna.position = oldBruna;
                sprite.localPosition = oldSprite;
                cam.transform.SetPositionAndRotation(oldPos, oldRot);
                cam.aspect = oldAspect;
                nursery.SetState(NurseryState.Closed);
            }
        }

        /// <summary>Regressão teste-regrava-prefab: montar a casa num teste não grava os prefabs; a cena salva aponta para eles.</summary>
        [Test]
        public void montar_a_casa_no_teste_nao_regrava_os_prefabs()
        {
            string[] paths = { Loc01MobileBuilder.PrefabPath, Loc01BabyBoxBuilder.PrefabPath };
            var before = paths.Select(File.GetLastWriteTimeUtc).ToArray();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            try
            {
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
                Loc01HouseBuilder.BuildInto(scene);
            }
            finally
            {
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(active);
                EditorSceneManager.CloseScene(scene, true);
            }
            CollectionAssert.AreEqual(before, paths.Select(File.GetLastWriteTimeUtc).ToArray());
            var saved = File.ReadAllText(Loc01HouseBuilder.ScenePath);
            foreach (var path in paths) StringAssert.Contains(AssetDatabase.AssetPathToGUID(path), saved, "A cena salva usa o prefab " + path);
        }
    }
}
