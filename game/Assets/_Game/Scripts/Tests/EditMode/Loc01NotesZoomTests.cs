using System.Collections.Generic;
using Game.Editor;
using Game.Examine;
using Game.Prologue;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Clicar num bilhete da geladeira abre só ele, grande; E volta ao close dos três sem fechar tudo.</summary>
    public class Loc01NotesZoomTests : Loc01SceneFixture
    {
        static readonly string[] Names = { Loc01FridgeNotes.ListName, Loc01FridgeNotes.CardName, Loc01FridgeNotes.BillName };

        [Test]
        public void bilhete_clicado_abre_em_zoom_e_E_volta_sem_fechar_tudo()
        {
            var zoomed = new List<string>();
            var views = new List<bool>();
            var flow = new PrologueFlow(n => { });
            flow.NoteZoomChanged += zoomed.Add;
            flow.NotesViewChanged += views.Add;
            flow.Begin(); flow.NodeCompleted(PrologueNodes.Kitchen); flow.NotifyMoved();
            flow.Interact(PrologueTarget.Fridge); flow.NodeCompleted(PrologueNodes.Fridge); // [E] Pegar a cerveja

            flow.ZoomNote(Loc01FridgeNotes.ListName);
            Assert.IsNull(flow.ZoomedNote, "Sem o close aberto não há zoom");
            flow.Examine(PrologueTarget.Fridge);
            flow.ZoomNote(Loc01FridgeNotes.CardName);
            Assert.AreEqual(Loc01FridgeNotes.CardName, flow.ZoomedNote);
            Assert.AreEqual("[E] Voltar", flow.HintText);

            flow.Interact(PrologueTarget.Fridge);
            Assert.IsNull(flow.ZoomedNote);
            Assert.IsTrue(flow.NotesOpen, "O mesmo E não pode voltar e fechar");
            Assert.IsFalse(flow.HasBeer);
            flow.Interact(PrologueTarget.Fridge);
            Assert.IsFalse(flow.NotesOpen);
            Assert.IsFalse(flow.HasBeer, "E fechando os bilhetes não pega a cerveja");
            Assert.AreEqual(PrologueStep.BeerPickHint, flow.Step);
            CollectionAssert.AreEqual(new[] { Loc01FridgeNotes.CardName, null }, zoomed);
            CollectionAssert.AreEqual(new[] { true, false }, views);
        }

        [Test]
        public void vinheta_nao_pisca_no_zoom_dos_bilhetes()
        {
            var view = Object.FindFirstObjectByType<ExamineView>();
            var vignette = GameObject.Find(Loc01PrologueUiBuilder.VignetteName).GetComponent<CanvasGroup>();
            var group = Find(Loc01FridgeNotes.GroupName);
            try
            {
                view.Open(group, Vector3.zero, 0f, 0f, false);
                view.Tick(1f);
                float shown = vignette.alpha;
                Assert.Greater(shown, 0.3f, "A vinheta não apareceu");
                view.OpenZoom(group.Find(Loc01FridgeNotes.ListName));
                Assert.AreEqual(shown, vignette.alpha, 0.001f, "Piscou ao entrar no zoom");
                view.Open(group, Vector3.zero, 0f, 0f, false);
                Assert.AreEqual(shown, vignette.alpha, 0.001f, "Piscou ao sair do zoom");
            }
            finally { view.Close(); }
            Assert.AreEqual(0f, vignette.alpha, "Fechar de verdade continua zerando");
        }

        [Test]
        public void bilhete_clicado_abre_em_zoom_legivel_dentro_da_tela()
        {
            var view = Object.FindFirstObjectByType<ExamineView>();
            var cam = Camera.main;
            var group = Find(Loc01FridgeNotes.GroupName);
            try
            {
                view.Open(group, Vector3.zero, 0f, 0f, false);
                var centers = new List<Vector2>();
                foreach (var name in Names)
                {
                    var part = view.Object.Find(name);
                    Vector2 c = cam.WorldToScreenPoint(part.position);
                    Assert.IsTrue(view.ContainsScreenPoint(part, c), "Clique no meio de " + name);
                    foreach (var other in Names)
                        if (other != name) Assert.IsFalse(view.ContainsScreenPoint(view.Object.Find(other), c), name + " confundido com " + other);
                    centers.Add(c);
                }

                foreach (var name in Names)
                {
                    view.OpenZoom(group.Find(name));
                    var t = view.Object;
                    Vector2 min = Vector2.one, max = Vector2.zero;
                    foreach (var v in t.GetComponent<MeshFilter>().sharedMesh.vertices)
                    {
                        Vector2 p = cam.WorldToViewportPoint(t.TransformPoint(v));
                        min = Vector2.Min(min, p); max = Vector2.Max(max, p);
                    }
                    var size = max - min;
                    Assert.That(min.x >= 0.05f && min.y >= 0.1f && max.x <= 0.95f && max.y <= 0.9f, name + " saiu da tela: " + min + " " + max);
                    Assert.That(Mathf.Max(size.x / ExamineView.ZoomWidthFraction, size.y / ExamineView.ZoomHeightFraction), Is.EqualTo(1f).Within(0.02f), name + " pequeno: " + size);
                    Assert.AreEqual(0.5f, (min.x + max.x) / 2f, 0.01f, "No meio da tela");
                    Assert.Greater(Vector3.Dot(t.forward, cam.transform.forward), 0.99f, "De frente");
                }
            }
            finally { view.Close(); }
        }
    }
}
