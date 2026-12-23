using System.Collections.Generic;
using Game.Prologue;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    /// <summary>Bilhetes da geladeira examináveis (F) e brilho dos 3 objetos da mesa (some depois de examinar; apagado em qualquer close).</summary>
    public class Loc01PrologueNotesTests
    {
        PrologueFlow _flow;
        readonly List<bool> _views = new List<bool>();
        List<string> _started;

        [SetUp]
        public void Setup()
        {
            _started = new List<string>();
            _views.Clear();
            _flow = new PrologueFlow(n => _started.Add(n));
            _flow.NotesViewChanged += v => _views.Add(v);
        }

        void ToExplore()
        {
            _flow.Begin(); _flow.NodeCompleted(PrologueNodes.Kitchen); _flow.NotifyMoved();
            _flow.Interact(PrologueTarget.Fridge); _flow.NodeCompleted(PrologueNodes.Fridge); _flow.Interact(PrologueTarget.Fridge);
            _flow.NotifyEnteredLiving();
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
        }

        [Test]
        public void bilhetes_examinaveis_F_perto_da_geladeira_abre_o_close_e_volta_ao_mesmo_passo()
        {
            _flow.Begin(); _flow.NodeCompleted(PrologueNodes.Kitchen);
            foreach (var step in new[] { PrologueStep.WalkHint, PrologueStep.FridgeHint, PrologueStep.BeerPickHint })
            {
                if (step == PrologueStep.FridgeHint) _flow.NotifyMoved();
                if (step == PrologueStep.BeerPickHint) { _flow.Interact(PrologueTarget.Fridge); _flow.NodeCompleted(PrologueNodes.Fridge); }
                Assert.AreEqual(step, _flow.Step);
                int nodes = _started.Count;
                Assert.AreEqual("[F] Examinar bilhetes", _flow.NotesPromptFor(PrologueTarget.Fridge));
                _flow.Examine(PrologueTarget.Fridge);
                Assert.IsTrue(_flow.NotesOpen, step.ToString());
                Assert.IsTrue(_flow.MovementLocked);
                Assert.AreEqual("Clique em um bilhete   [E] Fechar", _flow.HintText);
                Assert.AreEqual(nodes, _started.Count, "Sem fala nova");
                _flow.Interact(PrologueTarget.Fridge); // E fecha, não abre a geladeira nem pega a cerveja
                Assert.IsFalse(_flow.NotesOpen);
                Assert.AreEqual(step, _flow.Step, "Volta ao mesmo passo");
                Assert.IsFalse(_flow.HasBeer);
            }
            Assert.AreEqual(new[] { true, false, true, false, true, false }, _views.ToArray());
        }

        [Test]
        public void bilhetes_examinaveis_so_perto_da_geladeira_e_nao_durante_falas()
        {
            _flow.Begin();
            _flow.Examine(PrologueTarget.Fridge); // KitchenIntro: fala em andamento
            Assert.IsFalse(_flow.NotesOpen);
            _flow.NodeCompleted(PrologueNodes.Kitchen);
            _flow.Examine(PrologueTarget.None);
            Assert.IsFalse(_flow.NotesOpen);
            Assert.AreEqual("", _flow.NotesPromptFor(PrologueTarget.None));
            _flow.NotifyMoved(); _flow.Interact(PrologueTarget.Fridge); // FridgeScene
            _flow.Examine(PrologueTarget.Fridge);
            Assert.IsFalse(_flow.NotesOpen, "Durante a fala da geladeira não examina");
        }

        [Test]
        public void bilhetes_examinaveis_na_exploracao_e_no_done()
        {
            ToExplore();
            _flow.Examine(PrologueTarget.Fridge);
            Assert.IsTrue(_flow.NotesOpen);
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
            _flow.CloseNotes();
            Assert.IsFalse(_flow.NotesOpen);
        }

        [Test]
        public void brilho_some_depois_de_examinar_por_objeto()
        {
            ToExplore();
            foreach (var t in new[] { PrologueTarget.Badge, PrologueTarget.Phone, PrologueTarget.Photo }) Assert.IsTrue(_flow.GlowWanted(t));
            _flow.Examine(PrologueTarget.Badge);
            _flow.NodeCompleted(PrologueNodes.Badge);
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
            Assert.IsFalse(_flow.GlowWanted(PrologueTarget.Badge), "Distintivo já examinado não brilha mais");
            Assert.IsTrue(_flow.GlowWanted(PrologueTarget.Phone));
            Assert.IsTrue(_flow.GlowWanted(PrologueTarget.Photo));
            _flow.Examine(PrologueTarget.Phone);
            _flow.NodeCompleted(PrologueNodes.Phone);
            Assert.IsFalse(_flow.GlowWanted(PrologueTarget.Phone));
            Assert.IsTrue(_flow.GlowWanted(PrologueTarget.Photo));
            Assert.IsFalse(_flow.GlowWanted(PrologueTarget.Fridge), "Geladeira e bilhetes nunca brilham");
        }

        [Test]
        public void brilho_desligado_no_close()
        {
            ToExplore();
            _flow.Examine(PrologueTarget.Photo); // PhotoDescription: close da foto
            foreach (var t in new[] { PrologueTarget.Badge, PrologueTarget.Phone, PrologueTarget.Photo }) Assert.IsFalse(_flow.GlowWanted(t), "Close da foto");

            Setup(); ToExplore();
            _flow.Examine(PrologueTarget.Badge); // ExamineScene: close do distintivo
            foreach (var t in new[] { PrologueTarget.Badge, PrologueTarget.Phone, PrologueTarget.Photo }) Assert.IsFalse(_flow.GlowWanted(t), "Close do distintivo/celular");
            _flow.NodeCompleted(PrologueNodes.Badge);

            _flow.Examine(PrologueTarget.Fridge); // close dos bilhetes
            foreach (var t in new[] { PrologueTarget.Phone, PrologueTarget.Photo }) Assert.IsFalse(_flow.GlowWanted(t), "Close dos bilhetes");
            _flow.CloseNotes();
            Assert.IsTrue(_flow.GlowWanted(PrologueTarget.Phone), "Fechou o close: o que não foi examinado volta a brilhar");
        }
    }
}
