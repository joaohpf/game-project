using System.Collections.Generic;
using System.Linq;
using Game.Cameras;
using Game.Characters;
using Game.Dialogue;
using Game.Editor;
using Game.Examine;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Examinar em 3D (ExamineView): foto, distintivo e celular em close, luz própria, vinheta leve e tranco do pulso.</summary>
    public class Loc01PrologueExamineTests : Loc01SceneFixture
    {
        static Camera Cam => Camera.main;
        static ExamineView Examine => Object.FindFirstObjectByType<ExamineView>();

        // ---------- Examinar em 3D ----------

        [Test]
        public void Examine_Photo_FloatsLeftCenter_NotFullScreen_AndTurnsToTheBack()
        {
            var view = Examine;
            var proto = Examine.transform.Find(Loc01ExamineBuilder.PhotoPrototypeName);
            try
            {
                view.Open(proto, Vector3.zero, -18f, 6f, false);
                Assert.IsTrue(view.IsOpen);
                float h = view.ScreenHeightFraction();
                Assert.LessOrEqual(h, 0.70f, "Objeto em close ocupa mais de 70% da altura");
                Assert.GreaterOrEqual(h, 0.45f, "Close pequeno demais");
                var b = view.Object.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
                var c = Cam.WorldToViewportPoint(b.center);
                Assert.Less(c.x, 0.45f, "O objeto fica no lado esquerdo da tela");
                Assert.That(c.y, Is.InRange(0.35f, 0.65f), "e no centro vertical");
                Assert.IsFalse(view.BackVisible, "Começa mostrando a frente (a praia)");

                // Sem pegar a foto (E), o mouse ainda não gira
                float yaw0 = view.Yaw;
                view.ApplyDrag(new Vector2(-300f, 0f));
                Assert.AreEqual(yaw0, view.Yaw, 0.001f);

                view.SetRotatable(true);
                view.ApplyDrag(new Vector2(-300f, 0f));
                view.Tick(0f);
                Assert.AreNotEqual(yaw0, view.Yaw, "Arrastar o mouse gira a foto");
                view.ApplyDrag(new Vector2(-300f, 0f));
                view.Tick(0f);
                Assert.IsTrue(view.BackVisible, "Depois de girar ~180 graus o verso (México 2023) aparece");
                view.ApplyDrag(new Vector2(600f, 0f));
                view.Tick(0f);
                Assert.IsFalse(view.BackVisible, "Girando de volta mostra a frente");
            }
            finally { view.Close(); }
            Assert.IsFalse(view.IsOpen);
        }

        [Test]
        public void Examine_BadgeAndPhone_OpenAsCopiesOfTheTableObjects()
        {
            var view = Examine;
            foreach (var name in new[] { "Distintivo", "Celular" })
            {
                var original = Find(name);
                try
                {
                    view.Open(original, new Vector3(-70f, 0f, 0f), 0f, 0f, true);
                    Assert.AreNotSame(original, view.Object, "Deve examinar uma cópia, o da mesa continua lá");
                    Assert.AreEqual(0, view.Object.GetComponentsInChildren<PulseGlow>().Length);
                    Assert.AreEqual(0, view.Object.GetComponentsInChildren<Collider>().Length);
                    Assert.LessOrEqual(view.ScreenHeightFraction(), 0.70f, name);
                    Assert.GreaterOrEqual(view.ScreenHeightFraction(), 0.3f, name);
                }
                finally { view.Close(); }
                Assert.IsTrue(original.gameObject.activeInHierarchy);
            }
        }

        [Test]
        public void Examine_UsesOwnWarmKeyLight_AndOnlyAVignetteOverTheGame()
        {
            var view = Examine;
            var light = view.GetComponentInChildren<Light>(true);
            Assert.AreEqual(Loc01ExamineBuilder.KeyLightName, light.name);
            Assert.Greater(light.color.r, light.color.b, "Luz quente");
            Assert.IsFalse(light.enabled, "Desligada fora do examinar");
            view.Open(Examine.transform.Find(Loc01ExamineBuilder.PhotoPrototypeName), Vector3.zero, 0f, 0f, false);
            Assert.IsTrue(light.enabled);
            view.Close();
            Assert.IsFalse(light.enabled);
            var vignette = GameObject.Find(Loc01PrologueUiBuilder.VignetteName).GetComponent<CanvasGroup>();
            Assert.LessOrEqual(vignette.alpha, 0.01f);
            Assert.IsNull(GameObject.Find("PainelFoto"), "Não existe painel 2D da foto");
        }

        [Test]
        public void Examine_Jolt_ShakesThePhotoAndKicksTheCamera()
        {
            var view = Examine;
            view.Open(Examine.transform.Find(Loc01ExamineBuilder.PhotoPrototypeName), Vector3.zero, 0f, 0f, true);
            try
            {
                var follow = Cam.GetComponent<FollowCamera>();
                view.Jolt();
                Assert.IsTrue(view.IsJolting);
                Assert.IsTrue(follow.IsKicking);
                view.Tick(0.3f);
                Assert.IsTrue(view.IsJolting);
                view.Tick(1f);
                Assert.IsFalse(view.IsJolting);
            }
            finally { view.Close(); }
        }

        [Test]
        public void PhotoPrototype_HasThicknessAndTwoFaces()
        {
            var proto = Examine.transform.Find(Loc01ExamineBuilder.PhotoPrototypeName);
            Assert.IsFalse(proto.gameObject.activeSelf, "Protótipo fica inativo; só a cópia aparece");
            var names = proto.GetComponentsInChildren<Renderer>(true).Select(r => r.name).ToArray();
            CollectionAssert.IsSupersetOf(names, new[] { "Miolo", "Frente", "Verso" });
            Assert.AreEqual(Loc01ExamineBuilder.CardWidth / Loc01ExamineBuilder.CardHeight, 1.25f, 0.001f);
            Assert.Greater(proto.Find("Miolo").localScale.z, 0.004f, "A foto tem espessura");
        }

        [Test]
        public void FollowCamera_KickOffsetFallsToZero()
        {
            Assert.Greater(FollowCamera.KickOffset(0.2f, 0.1f, Vector3.right, Vector3.up).magnitude, 0f);
            Assert.AreEqual(0f, FollowCamera.KickOffset(0.2f, 1f, Vector3.right, Vector3.up).magnitude, 0.0001f);
        }
    }
}
