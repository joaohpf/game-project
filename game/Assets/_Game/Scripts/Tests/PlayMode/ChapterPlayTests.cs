#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Characters;
using Game.Examine;
using Game.Locations;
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
    /// <summary>Cenas 3, 4 e 5 em Play, com o Yarn de verdade e entrada simulada, começando pela mesma chave do menu.</summary>
    public class ChapterPlayTests
    {
        const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";
        FakeInput _in;
        PrologueDirector _director;
        ChapterDirector _chapter;
        DanielController _daniel;
        DialogueBoxView _box;
        HudTextView _hud;
        ExamineView _examine;
        readonly List<string> _speakers = new List<string>();

        ChapterStep Step => _chapter.Flow.Step;

        IEnumerator Load(int scene)
        {
            UnityEditor.SessionState.SetInt(ChapterDirector.StartSceneKey, scene);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            Attach();
            yield return Until(() => _director.Flow.Step == PrologueStep.Done, "começo pelo menu");
        }

        /// <summary>Liga o teste à cena que já está rodando (o prólogo inteiro vem direto das cenas 1 e 2).</summary>
        public void Attach()
        {
            _director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            _chapter = UnityEngine.Object.FindFirstObjectByType<ChapterDirector>();
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            _box = UnityEngine.Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
            _hud = UnityEngine.Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
            _examine = UnityEngine.Object.FindFirstObjectByType<ExamineView>();
            _in = new FakeInput();
            _director.UseInput(_in);
            _speakers.Clear();
        }

        IEnumerator Until(Func<bool> cond, string what, float timeout = 30f)
        {
            float t = 0f;
            while (!cond())
            {
                t += Time.unscaledDeltaTime;
                if (t > timeout) Assert.Fail("Tempo esgotado: " + what + " (passo " + Step + ")");
                yield return null;
            }
        }

        IEnumerator Advance(Func<bool> cond, string what)
        {
            float t = 0f;
            while (!cond())
            {
                if (_box.Visible && (_speakers.Count == 0 || _speakers[_speakers.Count - 1] != _box.NameShown)) _speakers.Add(_box.NameShown);
                _in.Advance = true;
                yield return null;
                _in.Advance = false;
                yield return new WaitForSeconds(0.2f);
                t += 0.2f;
                if (t > 60f) Assert.Fail("Falas não terminaram: " + what + " (passo " + Step + ")");
            }
        }

        IEnumerator PressE()
        {
            yield return new WaitForSeconds(0.4f);
            _in.Interact = true;
            yield return null;
            _in.Interact = false;
            yield return null;
        }

        void Teleport(Vector3 p)
        {
            var cc = _daniel.GetComponent<CharacterController>();
            cc.enabled = false;
            _daniel.transform.position = p;
            cc.enabled = true;
        }

        static Vector3 At(string name) => GameObject.Find(name).transform.position;
        static HeldItem Held(string name) => GameObject.Find("Daniel").transform.Find(name).GetComponent<HeldItem>();

        [UnityTest]
        public IEnumerator cenas_3_a_5_de_ponta_a_ponta()
        {
            yield return Load(3);
            yield return Cenas3a5();
        }

        public IEnumerator Cenas3a5()
        {
            var beer = Held("CervejaNaMao");
            Assert.IsTrue(beer.IsShown, "Começa com a cerveja");
            Assert.AreEqual(ChapterStep.Waiting, Step);

            Teleport(_chapter.GroupSpot + new Vector3(-1.4f, 0f, 0f));
            yield return Until(() => Step == ChapterStep.YardTalk && _box.Visible, "cena 3 abre perto do grupo");
            Assert.IsFalse(beer.IsShown, "Entregou a cerveja");
            yield return Advance(() => Step == ChapterStep.FetchIce, "cena 3");
            Assert.AreEqual("MISSÃO: buscar o gelo", _hud.ObjectiveText);
            yield return null;
            Assert.AreEqual("[Shift] Correr  [E] Pegar", _hud.HintText);

            Teleport(new Vector3(-6.3f, 0.03f, 2.05f));
            yield return null;
            StringAssert.StartsWith("[E] Pegar o gelo", _hud.PromptText);
            yield return PressE();
            Assert.AreEqual(ChapterStep.ReturnIce, Step);
            Assert.IsTrue(Held("GeloNaMao").IsShown);
            Teleport(new Vector3(12.0f, 0.03f, -1.4f));
            yield return PressE();
            Assert.AreEqual(ChapterStep.IceTalk, Step);
            Assert.IsFalse(Held("GeloNaMao").IsShown);
            Assert.IsNotNull(GameObject.Find("SacoDeGeloNaCaixa"), "Gelo na caixa");

            Assert.AreEqual("", _hud.ObjectiveText);
            _speakers.Clear();
            yield return Advance(() => Step == ChapterStep.GoUpstairs, "na volta");
            Assert.IsFalse(_daniel.InputLocked, "Livre para subir atrás");
            var bruna = GameObject.Find("Bruna").transform;
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(bruna.GetComponent<SpriteWalker>().IsWalking);
            yield return Until(() => _chapter.Flow.BrunaArrived, "Bruna sobe");
            Assert.Greater(bruna.position.y, 3f);
            Assert.IsTrue(GameObject.Find("PortaCasal").GetComponent<DoorInteraction>().IsOpen, "Ela abre a porta do quarto");
            Assert.IsTrue(bruna.GetComponentInChildren<Renderer>().forceRenderingOff, "Com o Daniel embaixo, ela não flutua sobre a casa");

            // cena 4
            Teleport(new Vector3(-2.75f, 3.1f, 2.2f));
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(bruna.GetComponentInChildren<Renderer>().forceRenderingOff);
            Assert.AreEqual("[E] Abrir a gaveta", _hud.PromptText);
            var drawer = UnityEngine.Object.FindFirstObjectByType<SlidingDrawer>();
            var closed = drawer.transform.position;
            yield return PressE();
            yield return Until(() => !drawer.IsMoving, "gaveta");
            Assert.Less(drawer.transform.position.z, closed.z - 0.2f, "Abriu de verdade");
            yield return null;
            Assert.AreEqual("[E] Pegar a caixinha com o teste", _hud.PromptText);
            yield return PressE();
            Assert.AreEqual(ChapterStep.BoxView, Step);
            Assert.IsTrue(_examine.IsOpen, "Caixinha em close");
            Assert.AreEqual("CaixinhaTeste_Exame", _examine.Object.name);
            yield return PressE();
            yield return Until(() => Step == ChapterStep.BedroomTalk && _box.Visible, "cena 4");
            Assert.IsFalse(_examine.IsOpen);
            Assert.IsTrue(_daniel.InputLocked);
            yield return Advance(() => Step == ChapterStep.GoDownstairs, "cena 4");

            // cena 5: chega antes dela e espera sem travar
            Teleport(bruna.position);
            Teleport(_chapter.GroupSpot + new Vector3(0.9f, 0f, 0.9f));
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(ChapterStep.GoDownstairs, Step);
            Assert.IsFalse(_daniel.InputLocked);
            yield return Until(() => Step == ChapterStep.AnnounceTalk, "os dois no quintal", 40f);
            yield return Until(() => !_daniel.IsStepping, "Daniel ao lado dela");
            Assert.Less(Vector3.Distance(_daniel.transform.position, _chapter.AnnounceSpot), 0.1f);
            yield return Advance(() => Step == ChapterStep.HoldBox, "anúncio");

            yield return null;
            Assert.AreEqual("[E, segurar] Mostrar a caixinha junto com Bruna", _hud.PromptText);
            Assert.IsTrue(_hud.ProgressVisible);
            Assert.IsTrue(_examine.IsOpen, "A caixinha à vista enquanto segura");
            _in.HoldE = true;
            yield return new WaitForSeconds(0.6f);
            float half = _hud.ProgressValue;
            Assert.Greater(half, 0.2f);
            _in.HoldE = false;
            yield return new WaitForSeconds(0.2f);
            Assert.Less(_hud.ProgressValue, half, "Soltou: a barra volta");
            _in.HoldE = true;
            yield return Until(() => Step == ChapterStep.RevealTalk, "segurar até o fim", 5f);
            _in.HoldE = false;
            Assert.IsFalse(_hud.ProgressVisible);

            var fade = UnityEngine.Object.FindFirstObjectByType<ScreenFade>();
            var nursery = UnityEngine.Object.FindFirstObjectByType<NurseryStates>(FindObjectsInactive.Include);
            Assert.AreEqual(NurseryState.Closed, nursery.State, "Fechado até a tela preta");
            yield return Advance(() => Step == ChapterStep.Finished, "revelação");
            Assert.IsTrue(_chapter.GrillOnFire, "A linguiça pega fogo");
            foreach (var (name, i) in new[] { ("Paty", 0), ("Gustavo", 1), ("Leo", 2) })
            {
                var route = _chapter.HugRoutes[i];
                Assert.Less(Vector3.Distance(At(name), route[route.Length - 1]), 0.05f, name + " no abraço");
            }

            // da tela preta direto para o quartinho
            yield return Until(() => fade.Alpha < 0.01f, "clareia na cena 6", 8f);
            Assert.AreEqual(NurseryState.Painting, nursery.State);
            Assert.Greater(_daniel.transform.position.y, 3f);
            Assert.Greater(At("Bruna").y, 3f);
            Assert.IsFalse(_daniel.InputLocked);
            yield return null;
            Assert.AreEqual("MISSÃO: pintar o quarto (0/3 paredes)", _hud.ObjectiveText);
            Assert.AreEqual("[Clique no balde] Molhar o rolo  [Mouse, arrastar] Pintar", _hud.HintText);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator menu_comeca_na_cena_4()
        {
            yield return Load(4);
            Assert.AreEqual(ChapterStep.GoUpstairs, Step);
            Assert.Greater(_daniel.transform.position.y, 3f);
            yield return Until(() => _chapter.Flow.BrunaArrived, "Bruna já está lá", 3f);
            Assert.Greater(At("Bruna").y, 3f);
            Assert.IsTrue(GameObject.Find("PortaCasal").GetComponent<DoorInteraction>().IsOpen);
            Assert.IsFalse(Held("CervejaNaMao").IsShown);
            Teleport(new Vector3(-2.75f, 3.1f, 2.2f));
            yield return null;
            yield return null;
            Assert.AreEqual("[E] Abrir a gaveta", _hud.PromptText);
        }

        [UnityTest]
        public IEnumerator menu_comeca_na_cena_5_e_descarregar_no_meio_da_fala_nao_da_erro()
        {
            yield return Load(5);
            Assert.AreEqual(ChapterStep.GoDownstairs, Step);
            Assert.Greater(_daniel.transform.position.y, 3f);
            Teleport(_chapter.GroupSpot + new Vector3(0.9f, 0f, 0.9f));
            yield return Until(() => Step == ChapterStep.AnnounceTalk && _box.Visible, "Bruna desce e a cena abre", 40f);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            Assert.AreEqual(PrologueStep.KitchenIntro, UnityEngine.Object.FindFirstObjectByType<PrologueDirector>().Flow.Step, "Sem a chave, começa do começo");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
