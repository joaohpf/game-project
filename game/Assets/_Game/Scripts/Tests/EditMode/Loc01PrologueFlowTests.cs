using System.Collections.Generic;
using Game.Prologue;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    /// <summary>Máquina de estados do prólogo (PrologueFlow) com entradas simuladas: geladeira, sala, foto frente/verso, pulso, Bruna, escolha, fim.</summary>
    public class Loc01PrologueFlowTests
    {
        List<string> _started;
        PrologueFlow _flow;
        readonly List<PrologueStep> _steps = new List<PrologueStep>();

        [SetUp]
        public void Setup()
        {
            _started = new List<string>();
            _steps.Clear();
            _flow = new PrologueFlow(n => _started.Add(n));
            _flow.StepChanged += s => _steps.Add(s);
        }

        void Finish(string node) => _flow.NodeCompleted(node);

        [Test]
        public void FullPrologue_AdvancesInOrder_FridgeLivingPhotoFrontBackPulseBrunaChoiceEnd()
        {
            _flow.Begin();
            Assert.AreEqual(PrologueStep.KitchenIntro, _flow.Step);
            Assert.AreEqual(new[] { PrologueNodes.Kitchen }, _started);
            Assert.IsFalse(_flow.MovementLocked, "A fala da cozinha não trava o andar");

            Finish(PrologueNodes.Kitchen);
            Assert.AreEqual(PrologueStep.WalkHint, _flow.Step);
            Assert.AreEqual("[W A S D] Andar", _flow.HintText);
            Assert.IsFalse(_flow.MovementLocked);
            _flow.Interact(PrologueTarget.Fridge); // E antes de andar não abre a geladeira
            Assert.AreEqual(PrologueStep.WalkHint, _flow.Step);

            _flow.NotifyMoved();
            Assert.AreEqual(PrologueStep.FridgeHint, _flow.Step);
            Assert.AreEqual("[E] Abrir a geladeira", _flow.HintText);
            Assert.AreEqual("", _flow.PromptFor(PrologueTarget.None), "O aviso só aparece perto da geladeira");
            Assert.AreEqual("[E] Abrir a geladeira", _flow.PromptFor(PrologueTarget.Fridge));
            _flow.Interact(PrologueTarget.None);
            Assert.AreEqual(PrologueStep.FridgeHint, _flow.Step, "Longe da geladeira o E não faz nada");

            _flow.Interact(PrologueTarget.Fridge);
            Assert.AreEqual(PrologueStep.FridgeScene, _flow.Step);
            Assert.AreEqual(PrologueNodes.Fridge, _started[_started.Count - 1]);
            Assert.IsFalse(_flow.HasBeer, "Ainda não pegou a cerveja");
            Finish(PrologueNodes.Fridge);
            Assert.AreEqual(PrologueStep.BeerPickHint, _flow.Step, "Depois da fala a geladeira fica aberta e pede o E");
            Assert.IsFalse(_flow.MovementLocked);
            Assert.AreEqual("[E] Pegar a cerveja", _flow.HintText);
            Assert.AreEqual("", _flow.PromptFor(PrologueTarget.None));
            Assert.AreEqual("[E] Pegar a cerveja", _flow.PromptFor(PrologueTarget.Fridge));
            _flow.Interact(PrologueTarget.None);
            Assert.AreEqual(PrologueStep.BeerPickHint, _flow.Step, "Longe da geladeira o E não pega a cerveja");
            int picked = 0;
            _flow.BeerPicked += () => picked++;
            _flow.Interact(PrologueTarget.Fridge);
            Assert.AreEqual(1, picked);
            Assert.IsTrue(_flow.HasBeer);
            Assert.AreEqual(PrologueStep.GoToLiving, _flow.Step);

            _flow.NotifyEnteredLiving();
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
            Assert.AreEqual("[F] Examinar objetos com brilho", _flow.HintText);

            _flow.Examine(PrologueTarget.Photo);
            Assert.AreEqual(PrologueStep.PhotoDescription, _flow.Step);
            Assert.AreEqual(PrologueNodes.PhotoDescription, _started[_started.Count - 1]);
            Finish(PrologueNodes.PhotoDescription);
            Assert.AreEqual(PrologueStep.PhotoPickHint, _flow.Step);
            Assert.AreEqual("[E] Pegar a foto (com a mão direita)", _flow.HintText);

            _flow.NotifyPhotoFlipped(); // ainda não pegou: virar não conta
            Assert.AreEqual(PrologueStep.PhotoPickHint, _flow.Step);
            _flow.Interact(PrologueTarget.Photo);
            Assert.AreEqual(PrologueStep.PhotoFront, _flow.Step);
            Assert.AreEqual("[Mouse] Virar", _flow.HintText);

            _flow.NotifyPhotoFlipped(); // verso à vista: lua de mel, pulso, "Caralho, que dor!"
            Assert.AreEqual(PrologueStep.PhotoScene, _flow.Step);
            Assert.AreEqual(PrologueNodes.Photo, _started[_started.Count - 1]);
            Finish(PrologueNodes.Photo);
            Assert.AreEqual(PrologueStep.BrunaScene, _flow.Step);
            Assert.AreEqual(PrologueNodes.Bruna, _started[_started.Count - 1]);
            Assert.IsFalse(_flow.MovementLocked, "A cena da Bruna não trava o andar");

            Finish(PrologueNodes.Bruna);
            Assert.AreEqual(PrologueStep.Done, _flow.Step);
            Assert.IsFalse(_flow.MovementLocked, "Daniel livre no fim do trecho");
            Assert.AreEqual("— Leve a cerveja pro quintal", _flow.ObjectiveText);

            CollectionAssert.AreEqual(new[]
            {
                PrologueNodes.Kitchen, PrologueNodes.Fridge, PrologueNodes.PhotoDescription, PrologueNodes.Photo, PrologueNodes.Bruna
            }, _started);
        }

        [Test]
        public void DialogueSteps_DoNotLockMovement() // dialogo-nao-trava-andar
        {
            _flow.Begin();
            Assert.IsFalse(_flow.MovementLocked, "KitchenIntro");
            Finish(PrologueNodes.Kitchen); _flow.NotifyMoved();
            _flow.Interact(PrologueTarget.Fridge);
            Assert.AreEqual(PrologueStep.FridgeScene, _flow.Step);
            Assert.IsFalse(_flow.MovementLocked, "FridgeScene");
            Finish(PrologueNodes.Fridge); _flow.Interact(PrologueTarget.Fridge); _flow.NotifyEnteredLiving();
            _flow.Examine(PrologueTarget.Photo);
            Assert.IsTrue(_flow.MovementLocked, "PhotoDescription continua em close");
            Finish(PrologueNodes.PhotoDescription); _flow.Interact(PrologueTarget.Photo); _flow.NotifyPhotoFlipped();
            Assert.IsTrue(_flow.MovementLocked, "PhotoScene continua em close");
            Finish(PrologueNodes.Photo);
            Assert.AreEqual(PrologueStep.BrunaScene, _flow.Step);
            Assert.IsFalse(_flow.MovementLocked, "BrunaScene");
        }

        [Test]
        public void Examine_BadgeAndPhone_ReturnToExploreAndNeverSkipPhoto()
        {
            _flow.Begin(); Finish(PrologueNodes.Kitchen); _flow.NotifyMoved();
            _flow.Interact(PrologueTarget.Fridge); Finish(PrologueNodes.Fridge); _flow.Interact(PrologueTarget.Fridge); _flow.NotifyEnteredLiving();

            _flow.Examine(PrologueTarget.Badge);
            Assert.AreEqual(PrologueStep.ExamineScene, _flow.Step);
            Assert.AreEqual(PrologueNodes.Badge, _started[_started.Count - 1]);
            Assert.IsTrue(_flow.MovementLocked);
            Finish(PrologueNodes.Badge);
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);

            _flow.Examine(PrologueTarget.Phone);
            Assert.AreEqual(PrologueNodes.Phone, _started[_started.Count - 1]);
            Finish(PrologueNodes.Phone);
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
            Assert.AreEqual("[F] Examinar distintivo", _flow.PromptFor(PrologueTarget.Badge));

            _flow.Interact(PrologueTarget.Photo); // E na foto sem ter examinado (F) não pega
            Assert.AreEqual(PrologueStep.ExploreLiving, _flow.Step);
        }

        void ToDone()
        {
            _flow.Begin(); Finish(PrologueNodes.Kitchen); _flow.NotifyMoved();
            _flow.Interact(PrologueTarget.Fridge); Finish(PrologueNodes.Fridge); _flow.Interact(PrologueTarget.Fridge); _flow.NotifyEnteredLiving();
            _flow.Examine(PrologueTarget.Photo); Finish(PrologueNodes.PhotoDescription); _flow.Interact(PrologueTarget.Photo);
            _flow.NotifyPhotoFlipped(); Finish(PrologueNodes.Photo); Finish(PrologueNodes.Bruna);
            Assert.AreEqual(PrologueStep.Done, _flow.Step);
        }

        [Test]
        public void exame_depois_do_done_distintivo_celular_repetem_e_foto_so_abre_o_close()
        {
            ToDone();
            Assert.AreEqual("[F] Examinar distintivo", _flow.PromptFor(PrologueTarget.Badge));
            Assert.AreEqual("[F] Examinar celular", _flow.PromptFor(PrologueTarget.Phone));
            Assert.AreEqual("[F] Examinar foto", _flow.PromptFor(PrologueTarget.Photo));
            Assert.AreEqual("", _flow.PromptFor(PrologueTarget.None));

            _flow.Examine(PrologueTarget.Badge);
            Assert.AreEqual(PrologueStep.ExamineScene, _flow.Step);
            Assert.AreEqual(PrologueNodes.Badge, _started[_started.Count - 1]);
            Finish(PrologueNodes.Badge);
            Assert.AreEqual(PrologueStep.Done, _flow.Step, "Volta para o Done, não para a sala");
            _flow.Examine(PrologueTarget.Phone);
            Assert.AreEqual(PrologueNodes.Phone, _started[_started.Count - 1]);
            Finish(PrologueNodes.Phone);
            Assert.AreEqual(PrologueStep.Done, _flow.Step);

            int nodes = _started.Count;
            _flow.Examine(PrologueTarget.Photo);
            Assert.AreEqual(PrologueStep.PhotoReview, _flow.Step);
            Assert.AreEqual(nodes, _started.Count, "A foto depois do Done não repete a cena do pulso nem da Bruna");
            Assert.IsTrue(_flow.MovementLocked);
            _flow.NotifyPhotoFlipped();
            Assert.AreEqual(PrologueStep.PhotoReview, _flow.Step, "Girar a foto no review não dispara a cena");
            _flow.Interact(PrologueTarget.None); // E fecha
            Assert.AreEqual(PrologueStep.Done, _flow.Step);
            Assert.AreEqual("— Leve a cerveja pro quintal", _flow.ObjectiveText);
        }

        [Test]
        public void EnteringLivingRoomTooEarly_DoesNothing()
        {
            _flow.Begin();
            _flow.NotifyEnteredLiving();
            Assert.AreEqual(PrologueStep.KitchenIntro, _flow.Step);
            _flow.Examine(PrologueTarget.Photo);
            Assert.AreEqual(PrologueStep.KitchenIntro, _flow.Step);
        }

        [Test]
        public void WrongNodeCompletion_DoesNotAdvance()
        {
            _flow.Begin();
            Finish(PrologueNodes.Bruna);
            Assert.AreEqual(PrologueStep.KitchenIntro, _flow.Step);
        }
    }
}
