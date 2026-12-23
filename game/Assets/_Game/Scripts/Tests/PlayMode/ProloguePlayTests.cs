#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Cameras;
using Game.Characters;
using Game.Examine;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Entrada simulada: cada Press vale por um quadro.</summary>
    class FakeInput : IPrologueInput
    {
        public bool Interact, Examine, Advance, Held;
        public int Choice;
        public Vector2 Delta;
        public bool Click;
        public Vector2 Pointer;
        public bool ClickPressed => Click;
        public Vector2 PointerPosition => Pointer;
        public bool InteractPressed => Interact;
        public bool ExaminePressed => Examine;
        public bool AdvancePressed => Advance;
        public int ChoicePressed => Choice;
        public bool PointerHeld => Held;
        public Vector2 PointerDelta => Delta;
    }

    /// <summary>
    /// Joga o prólogo de verdade (Play, Yarn Spinner real, apresentador próprio, comandos) com entrada simulada, da cozinha
    /// até o objetivo na tela, escolhendo a opção 3 da Bruna.
    /// </summary>
    public class ProloguePlayTests
    {
        const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";
        FakeInput _in;
        PrologueDirector _director;
        DanielController _daniel;

        static IEnumerator Until(Func<bool> cond, string what, float timeout = 12f)
        {
            float t = 0f;
            while (!cond())
            {
                t += Time.unscaledDeltaTime;
                if (t > timeout) Assert.Fail("Tempo esgotado esperando: " + what + " (passo " + UnityEngine.Object.FindFirstObjectByType<PrologueDirector>().Flow.Step + ")");
                yield return null;
            }
        }

        IEnumerator Press(Action set, Action clear)
        {
            set();
            yield return null;
            clear();
            yield return null;
        }

        IEnumerator PressAdvance() { yield return Press(() => _in.Advance = true, () => _in.Advance = false); }
        IEnumerator PressInteract() { yield return Press(() => _in.Interact = true, () => _in.Interact = false); }
        IEnumerator PressExamine() { yield return Press(() => _in.Examine = true, () => _in.Examine = false); }

        /// <summary>Avança as falas (completa a digitação e passa) até a condição valer.</summary>
        IEnumerator AdvanceUntil(Func<bool> cond, string what)
        {
            float t = 0f;
            while (!cond())
            {
                yield return PressAdvance();
                yield return new WaitForSeconds(0.2f);
                t += 0.5f;
                if (t > 60f) Assert.Fail("Falas não terminaram: " + what + " (passo " + _director.Flow.Step + ")");
            }
        }

        void Teleport(Vector3 p)
        {
            var cc = _daniel.GetComponent<CharacterController>();
            cc.enabled = false;
            _daniel.transform.position = p;
            cc.enabled = true;
        }

        static Vector3 InFrontOf(string item)
        {
            var p = GameObject.Find(item).transform.position;
            return new Vector3(p.x, 0.03f, p.z - 0.8f);
        }

        [UnityTest]
        public IEnumerator Prologue_PlaysFromKitchenToObjective_WithOption3()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            _director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            Assert.IsNotNull(_director);
            _in = new FakeInput();
            _director.UseInput(_in);
            var box = UnityEngine.Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
            var choices = UnityEngine.Object.FindFirstObjectByType<ChoiceView>(FindObjectsInactive.Include);
            var hud = UnityEngine.Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
            var examine = UnityEngine.Object.FindFirstObjectByType<ExamineView>();

            // Cena 1: Gustavo e Daniel; movimento travado
            yield return Until(() => _director.Flow != null && _director.Flow.Step == PrologueStep.KitchenIntro, "início do fluxo");
            yield return Until(() => box.Visible, "primeira fala na caixa");
            Assert.IsFalse(_daniel.InputLocked, "Na cozinha o Daniel anda durante a fala");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.WalkHint, "cena 1 (cozinha)");
            Assert.IsFalse(_daniel.InputLocked);
            Assert.IsFalse(box.Visible, "Caixa some quando a fala acaba");
            yield return null;
            Assert.AreEqual("[W A S D] Andar", hud.HintText);

            // Andar -> dica da geladeira; o aviso só aparece perto
            Teleport(new Vector3(-5.8f, 0.03f, 0.6f));
            yield return Until(() => _director.Flow.Step == PrologueStep.FridgeHint, "dica da geladeira");
            yield return null;
            Assert.AreEqual("[E] Abrir a geladeira", hud.HintText);
            Assert.IsFalse(hud.PromptVisible, "Aviso só perto da geladeira");
            Teleport(new Vector3(-6.3f, 0.03f, 2.05f));
            yield return Until(() => hud.PromptVisible, "aviso perto da geladeira");
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.FridgeScene, "cena da geladeira");
            yield return Until(() => GameObject.Find("Geladeira").GetComponent<HingedDoor>().IsOpen, "porta abrindo");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.BeerPickHint, "fala do vinagrete");
            Assert.IsTrue(GameObject.Find("Geladeira").GetComponent<HingedDoor>().IsOpen, "A geladeira fica aberta");
            Assert.IsFalse(_director.HasBeer, "Ainda não pegou a cerveja");
            yield return null;
            Assert.AreEqual("[E] Pegar a cerveja", hud.HintText);
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.GoToLiving, "pegar a cerveja");
            Assert.IsTrue(_director.HasBeer, "Daniel com a cerveja");
            Assert.IsFalse(GameObject.Find("Geladeira").transform.Find("CervejaGeladeira").gameObject.activeSelf, "A garrafa sai da geladeira");

            // Cena 2: sala, foto
            Teleport(InFrontOf("FotoMexico2023"));
            yield return Until(() => _director.Flow.Step == PrologueStep.ExploreLiving, "chegar na sala");
            yield return new WaitForSeconds(0.4f);
            yield return null;
            Assert.AreEqual("[F] Examinar objetos com brilho", hud.HintText);
            yield return PressExamine();
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoDescription, "examinar a foto");
            Assert.IsTrue(_daniel.InputLocked, "Daniel travado na descrição da foto");
            Assert.IsTrue(examine.IsOpen, "O objeto 3D da foto vem para a frente da câmera");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.PhotoPickHint, "descrição da foto");
            Assert.AreEqual("[E] Pegar a foto (com a mão direita)", hud.HintText);
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoFront, "pegar a foto");
            yield return null;
            Assert.AreEqual("[Mouse] Virar", hud.HintText);
            Assert.IsTrue(examine.Rotatable);

            // Arrasta o mouse até o verso aparecer
            _in.Held = true;
            for (int i = 0; i < 400 && !examine.BackVisible; i++)
            {
                _in.Delta = new Vector2(-6f, 0f);
                yield return null;
            }
            _in.Held = false; _in.Delta = Vector2.zero;
            Assert.IsTrue(examine.BackVisible, "O arrasto do mouse deveria mostrar o verso");
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoScene, "verso à vista por um instante");
            Assert.AreEqual(PrologueStep.PhotoScene, _director.Flow.Step, "Virar a foto dispara a cena do verso");

            var follow = Camera.main.GetComponent<FollowCamera>();
            bool kicked = false;
            float guard = 0f;
            while (_director.Flow.Step == PrologueStep.PhotoScene && guard < 60f)
            {
                kicked |= follow.IsKicking;
                yield return PressAdvance();
                yield return new WaitForSeconds(0.2f);
                kicked |= follow.IsKicking;
                guard += 0.5f;
            }
            Assert.IsTrue(kicked, "A câmera dá um tranco no pulso");
            Assert.IsFalse(examine.IsOpen, "O close fecha depois do 'Caralho, que dor!'");

            // Bruna aparece e a escolha
            Assert.AreEqual(PrologueStep.BrunaScene, _director.Flow.Step);
            yield return AdvanceUntil(() => choices.Visible, "falas até a escolha da Bruna");
            Assert.AreEqual(3, choices.OptionCount);
            yield return Press(() => _in.Choice = 3, () => _in.Choice = 0);
            Assert.AreEqual(3, _director.State.GetInt("cap00_bruna_resposta"));
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.Done, "falas da Bruna");
            yield return null;
            Assert.AreEqual("— Leve a cerveja pro quintal", hud.ObjectiveText);
            Assert.IsFalse(_daniel.InputLocked, "Daniel livre no fim");

            // Depois do Done: a foto abre só para olhar e E fecha
            Teleport(InFrontOf("FotoMexico2023"));
            yield return new WaitForSeconds(0.4f);
            yield return PressExamine();
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoReview, "examinar a foto depois do Done");
            Assert.IsTrue(examine.IsOpen);
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.Done, "fechar a foto");
            Assert.IsFalse(examine.IsOpen);
        }

        /// <summary>Regressão bilhete-clicado-abre-em-zoom: F, clique num bilhete, E volta, clique fora volta, E fecha.</summary>
        [UnityTest]
        public IEnumerator bilhete_clicado_abre_em_zoom_em_jogo()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            _director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            _in = new FakeInput();
            _director.UseInput(_in);
            var examine = UnityEngine.Object.FindFirstObjectByType<ExamineView>();
            var hud = UnityEngine.Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);

            yield return Until(() => _director.Flow != null && _director.Flow.Step == PrologueStep.KitchenIntro, "início do fluxo");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.WalkHint, "cozinha");
            Teleport(new Vector3(-6.3f, 0.03f, 2.05f));
            yield return new WaitForSeconds(0.4f);
            yield return PressExamine();
            yield return Until(() => _director.Flow.NotesOpen, "close dos bilhetes");
            var step = _director.Flow.Step;
            Assert.AreEqual("Clique em um bilhete   [E] Fechar", hud.HintText);
            Assert.IsTrue(Cursor.visible && Cursor.lockState == CursorLockMode.None, "Cursor livre");

            IEnumerator Click(Vector2 at)
            {
                _in.Pointer = at;
                yield return Press(() => _in.Click = true, () => _in.Click = false);
            }
            Vector2 OnScreen(string name) => Camera.main.WorldToScreenPoint(examine.Object.Find(name).position);

            yield return Click(new Vector2(-10f, -10f));
            Assert.IsNull(_director.Flow.ZoomedNote, "Clicar no vazio não faz nada no close dos três");
            yield return Click(OnScreen("BilheteLista"));
            Assert.AreEqual("BilheteLista", _director.Flow.ZoomedNote);
            Assert.AreEqual("BilheteLista_Exame", examine.Object.name);
            Assert.AreEqual("[E] Voltar", hud.HintText);
            yield return PressInteract();
            Assert.IsTrue(_director.Flow.NotesOpen && _director.Flow.ZoomedNote == null, "E volta aos três");

            yield return Click(OnScreen("CartaoTecnomassey"));
            Assert.AreEqual("CartaoTecnomassey", _director.Flow.ZoomedNote);
            yield return Click(new Vector2(-10f, -10f));
            Assert.IsNull(_director.Flow.ZoomedNote, "Clicar fora volta");
            Assert.IsTrue(_director.Flow.NotesOpen);
            yield return PressInteract();
            Assert.IsFalse(_director.Flow.NotesOpen);
            Assert.IsFalse(examine.IsOpen);
            Assert.AreEqual(step, _director.Flow.Step);
            Assert.IsFalse(_director.HasBeer);
        }

        /// <summary>Ligação em jogo: o Update do diretor marca o objeto perto do Daniel e limpa tudo no close e de longe.</summary>
        [UnityTest]
        public IEnumerator objeto_selecionado_nao_se_distingue_em_jogo()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            _director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            _in = new FakeInput();
            _director.UseInput(_in);
            var arrow = UnityEngine.Object.FindFirstObjectByType<SelectionArrow>();
            var outline = UnityEngine.Object.FindFirstObjectByType<SelectionOutline>();
            var examine = UnityEngine.Object.FindFirstObjectByType<ExamineView>();

            yield return Until(() => _director.Flow != null && _director.Flow.Step == PrologueStep.KitchenIntro, "início do fluxo");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.WalkHint, "cozinha");
            yield return null;
            Teleport(new Vector3(-5.8f, 0.03f, 0.6f));
            yield return Until(() => _director.Flow.Step == PrologueStep.FridgeHint, "dica da geladeira");
            Teleport(new Vector3(-6.3f, 0.03f, 2.05f));
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.BeerPickHint, "geladeira");
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.GoToLiving, "cerveja");
            Teleport(new Vector3(-1.5f, 0.03f, 0.8f));
            yield return Until(() => _director.Flow.Step == PrologueStep.ExploreLiving, "sala");
            yield return null;
            AssertNoMarker(arrow, outline, "longe da mesa");

            foreach (var (item, label) in new[] { ("Celular", "Celular"), ("FotoMexico2023", "Foto"), ("Distintivo", "Distintivo") })
            {
                var target = GameObject.Find(item).transform;
                Teleport(new Vector3(target.position.x, 0.03f, target.position.z - 0.8f));
                yield return null;
                yield return null;
                Assert.AreSame(target, arrow.Target, "setinha em " + label);
                Assert.IsTrue(arrow.IsVisible, label);
                Assert.AreSame(target, outline.Target, "contorno em " + label);
                Assert.IsTrue(arrow.Label.enabled, label);
                Assert.AreEqual(label, arrow.Label.text);
            }

            yield return new WaitForSeconds(0.4f);
            yield return PressExamine();
            yield return Until(() => examine.IsOpen, "close do distintivo");
            yield return null;
            AssertNoMarker(arrow, outline, "no close");
            Assert.AreEqual(0, examine.Object.GetComponentsInChildren<SelectionArrow>().Length + examine.Object.GetComponentsInChildren<SelectionOutline>().Length);

            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.ExploreLiving, "fala do distintivo");
            yield return null;
            Assert.IsNotNull(arrow.Target, "Objeto já examinado continua marcado");
            Teleport(new Vector3(-1.5f, 0.03f, 0.8f));
            yield return null;
            yield return null;
            AssertNoMarker(arrow, outline, "afastou");
        }

        /// <summary>Regressão comandos-yarn-presos-ao-recarregar-cena: o registro do Yarn é estático e sobrevivia à cena.</summary>
        [UnityTest]
        public IEnumerator comandos_yarn_presos_ao_recarregar_cena()
        {
            for (int i = 0; i < 2; i++)
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            LogAssert.NoUnexpectedReceived(); // "already been registered" seria um erro no log
        }

        static void AssertNoMarker(SelectionArrow arrow, SelectionOutline outline, string when)
        {
            Assert.IsFalse(arrow.IsVisible, "setinha " + when);
            Assert.IsFalse(arrow.Label.enabled, "nome " + when);
            Assert.IsNull(outline.Target, "contorno " + when);
        }
    }
}
#endif
