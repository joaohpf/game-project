#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Cameras;
using Game.Characters;
using Game.Examine;
using Game.Prologue;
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
            Assert.IsTrue(_daniel.InputLocked, "Movimento deve travar durante a fala");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.WalkHint, "cena 1 (cozinha)");
            Assert.IsFalse(_daniel.InputLocked);
            Assert.IsFalse(box.Visible, "Caixa some quando a fala acaba");
            yield return null;
            Assert.AreEqual("[W A S D] Andar", hud.HintText);

            // Andar -> dica da geladeira; o aviso só aparece perto
            Teleport(new Vector3(-10.6f, 0.03f, 2.0f));
            yield return Until(() => _director.Flow.Step == PrologueStep.FridgeHint, "dica da geladeira");
            yield return null;
            Assert.AreEqual("[E] Abrir a geladeira", hud.HintText);
            Assert.IsFalse(hud.PromptVisible, "Aviso só perto da geladeira");
            Teleport(new Vector3(-11.3f, 0.03f, 3.2f));
            yield return Until(() => hud.PromptVisible, "aviso perto da geladeira");
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.FridgeScene, "cena da geladeira");
            yield return Until(() => UnityEngine.Object.FindFirstObjectByType<Game.Props.HingedDoor>().IsOpen, "porta abrindo");
            yield return AdvanceUntil(() => _director.Flow.Step == PrologueStep.BeerPickHint, "fala do vinagrete");
            Assert.IsTrue(UnityEngine.Object.FindFirstObjectByType<Game.Props.HingedDoor>().IsOpen, "A geladeira fica aberta");
            Assert.IsFalse(_director.HasBeer, "Ainda não pegou a cerveja");
            yield return null;
            Assert.AreEqual("[E] Pegar a cerveja", hud.HintText);
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.GoToLiving, "pegar a cerveja");
            Assert.IsTrue(_director.HasBeer, "Daniel com a cerveja");
            Assert.IsFalse(GameObject.Find("Geladeira").transform.Find("CervejaGeladeira").gameObject.activeSelf, "A garrafa sai da geladeira");

            // Cena 2: sala, foto
            Teleport(new Vector3(-1.5f, 0.03f, -1.0f));
            yield return Until(() => _director.Flow.Step == PrologueStep.ExploreLiving, "chegar na sala");
            yield return new WaitForSeconds(0.4f);
            yield return null;
            Assert.AreEqual("[F] Examinar objetos com brilho", hud.HintText);
            yield return PressExamine();
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoDescription, "examinar a foto");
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
            Teleport(new Vector3(-1.0f, 0.03f, -1.0f));
            yield return new WaitForSeconds(0.4f);
            yield return PressExamine();
            yield return Until(() => _director.Flow.Step == PrologueStep.PhotoReview, "examinar a foto depois do Done");
            Assert.IsTrue(examine.IsOpen);
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
            yield return Until(() => _director.Flow.Step == PrologueStep.Done, "fechar a foto");
            Assert.IsFalse(examine.IsOpen);
        }
    }
}
#endif
