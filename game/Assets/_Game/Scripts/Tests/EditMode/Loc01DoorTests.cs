using Game.Editor;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Portas dos quartos do 2º andar (HingedDoor + DoorInteraction) e a luminária da porta que não pode flutuar.</summary>
    public class Loc01DoorTests : Loc01SceneFixture
    {
        static readonly string[] DoorNames = { Loc01DoorBuilder.BedroomDoorName, Loc01DoorBuilder.BathroomDoorName, Loc01DoorBuilder.StudyDoorName };

        class FakeInput : IPrologueInput
        {
            public bool Interact;
            public bool InteractPressed => Interact;
            public bool InteractHeld => false;
            public bool AdvanceKeyPressed => false;
            public Vector2 Move => default;
            public bool ExaminePressed => false;
            public bool AdvancePressed => false;
            public int ChoicePressed => 0;
            public bool PointerHeld => false;
            public Vector2 PointerDelta => Vector2.zero;
            public bool ClickPressed => false;
            public Vector2 PointerPosition => Vector2.zero;
        }

        GameObject _probe;

        [SetUp]
        public void SetUp()
        {
            DoorInteraction.Suppressed = false;
            _probe = new GameObject("SondaJogador");
            foreach (var n in DoorNames) Door(n).Player = _probe.transform;
            _probe.transform.position = new Vector3(0f, 50f, 0f); // longe de tudo
        }

        [TearDown]
        public void TearDown()
        {
            DoorInteraction.Suppressed = false;
            foreach (var n in DoorNames)
            {
                var d = Door(n);
                if (d.IsOpen) { d.Player = null; d.Toggle(); }
                d.Player = null;
            }
            Object.DestroyImmediate(_probe);
        }

        static DoorInteraction Door(string name) => Find(name).GetComponent<DoorInteraction>();
        void PlaceNear(string doorName, float dz = 0.8f) => _probe.transform.position = Find(doorName).position + new Vector3(0f, 0f, dz);

        [TestCase(Loc01DoorBuilder.BedroomDoorName)]
        [TestCase(Loc01DoorBuilder.BathroomDoorName)]
        [TestCase(Loc01DoorBuilder.StudyDoorName)]
        public void QuartoTemPortaComDobradicaEInteracaoFechada(string name)
        {
            var t = Find(name);
            Assert.IsNotNull(t.GetComponent<HingedDoor>(), name + " sem HingedDoor");
            var d = t.GetComponent<DoorInteraction>();
            Assert.IsNotNull(d, name + " sem DoorInteraction");
            Assert.IsFalse(d.IsOpen, "porta começa fechada");
            Assert.IsNotNull(d.Blocker);
            Assert.IsTrue(d.Blocker.enabled, "porta fechada bloqueia");
            Assert.IsNotNull(t.Find(Loc01DoorBuilder.PivotName + "/" + Loc01DoorBuilder.LeafName), "folha no pivô");
        }

        [Test]
        public void AbrirEFecharAlternaEstadoEColisor()
        {
            var d = Door(Loc01DoorBuilder.BedroomDoorName);
            d.Toggle();
            Assert.IsTrue(d.IsOpen);
            Assert.IsFalse(d.Blocker.enabled, "porta aberta não bloqueia");
            d.Toggle();
            Assert.IsFalse(d.IsOpen);
            Assert.IsTrue(d.Blocker.enabled, "porta fechada bloqueia");
        }

        [Test]
        public void PromptAbrirDepoisFecharEVazioLonge()
        {
            var d = Door(Loc01DoorBuilder.StudyDoorName);
            Assert.AreEqual("", DoorInteraction.CurrentPrompt, "longe: sem prompt");
            PlaceNear(Loc01DoorBuilder.StudyDoorName, 0.6f); // a do casal fica quase em frente
            Assert.AreEqual("[E] Abrir", DoorInteraction.CurrentPrompt);
            d.Toggle();
            Assert.AreEqual("[E] Fechar", DoorInteraction.CurrentPrompt);
        }

        [Test]
        public void NaoFechaComJogadorNoVao()
        {
            var d = Door(Loc01DoorBuilder.BedroomDoorName);
            d.Toggle();
            _probe.transform.position = Find(Loc01DoorBuilder.BedroomDoorName).position;
            d.Toggle();
            Assert.IsTrue(d.IsOpen, "não pode fechar em cima do Daniel");
            Assert.AreEqual("", DoorInteraction.CurrentPrompt);
        }

        [Test]
        public void SuprimidoSemPromptENaoAbre()
        {
            var d = Door(Loc01DoorBuilder.BathroomDoorName);
            d.Input = new FakeInput { Interact = true };
            PlaceNear(Loc01DoorBuilder.BathroomDoorName, 0.5f); // a porta do casal está a ~0,8 m: chega mais perto para a do banheiro ser a mais próxima
            DoorInteraction.Suppressed = true; // fala em andamento
            Assert.AreEqual("", DoorInteraction.CurrentPrompt);
            d.Tick();
            Assert.IsFalse(d.IsOpen);
            DoorInteraction.Suppressed = false;
            d.Tick();
            Assert.IsTrue(d.IsOpen, "E perto abre");
            d.Input = null;
        }

        [Test]
        public void ProloguePromptTemPrioridade_DiretorSuprimeAsPortas()
        {
            // O diretor liga Suppressed quando o prólogo tem prompt: a porta não escreve nada
            PlaceNear(Loc01DoorBuilder.BedroomDoorName);
            DoorInteraction.Suppressed = true;
            Assert.AreEqual("", DoorInteraction.CurrentPrompt);
        }

        [Test]
        public void LuminariaFlutuando_SomeComAParedeNoTerreo()
        {
            var lamp = Find(Loc01FrontYardBuilder.PorchLampName);
            Assert.IsTrue(lamp.IsChildOf(Find(Loc01FacadeBuilder.FrontWallName)), "luminária presa ao grupo da parede da frente");
            var toggle = Toggle();
            var before = toggle.Level;
            try
            {
                toggle.SetLevel(HouseLevel.Outside);
                Assert.IsTrue(HouseFacadeToggle.IsVisible(lamp.GetComponentInChildren<Renderer>()), "fora: visível");
                toggle.SetLevel(HouseLevel.Ground);
                foreach (var r in lamp.GetComponentsInChildren<Renderer>())
                    Assert.IsFalse(HouseFacadeToggle.IsVisible(r), "térreo: parede some, luminária também (" + r.name + ")");
            }
            finally { toggle.SetLevel(before); }
        }
    }
}
