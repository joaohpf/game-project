#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Characters;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests.PlayMode
{
    /// <summary>Berço, empurrão, móbile e cena 7 em Play; e o prólogo inteiro, da cozinha até "Fim do prólogo.".</summary>
    public class CribPlayTests : PlayTestSupport
    {
        CribDirector _crib;
        BoxDirector _boxes;
        DialogueBoxView _talk;
        HudTextView _hud;
        Camera _cam;

        protected override string Where => _crib.Flow.Step + " / " + _boxes.Flow.Step;

        IEnumerator Talk(Func<bool> done, string what)
        {
            yield return Until(() => _talk.Visible, what + ": fala");
            yield return AdvanceUntil(done, what);
            yield return new WaitForSeconds(0.4f);
        }

        public void Attach(PrologueDirector director)
        {
            _crib = UnityEngine.Object.FindFirstObjectByType<CribDirector>();
            _boxes = UnityEngine.Object.FindFirstObjectByType<BoxDirector>();
            _talk = UnityEngine.Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
            _hud = UnityEngine.Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
            _cam = Camera.main;
            Connect(director);
        }

        IEnumerator Load(int scene)
        {
            yield return LoadLoc01(scene);
            Attach(_director);
        }

        /// <summary>E pega a peça, o mouse leva ao lugar e, se tiver parafuso, segurar e girar.</summary>
        IEnumerator Mount(int i)
        {
            Assert.AreEqual(i, _crib.Flow.Part);
            _in.Pointer = _cam.WorldToScreenPoint(_crib.Piece(i).position); // o mouse está sobre a peça solta
            yield return PressE();
            Assert.IsTrue(_crib.Flow.Holding, "Pegou a peça " + i);
            _in.Pointer = _cam.WorldToScreenPoint(_crib.Target(i));
            yield return Until(() => !_crib.Flow.Holding, "encaixa a peça " + i, 5f);
            if (i == CribFlow.Mattress) yield break;
            Assert.IsTrue(_crib.Flow.Snapped);
            _in.Held = true;
            float a = 0f;
            for (int f = 0; f < 40 && _crib.Flow.Snapped; f++)
            {
                _in.Delta = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 12f;
                a += 0.5f;
                yield return null;
                if (f == 8) // soltar guarda o progresso
                {
                    _in.Held = false;
                    float kept = _crib.ScrewProgress;
                    Assert.Greater(kept, 0.1f);
                    yield return null;
                    yield return null;
                    Assert.AreEqual(kept, _crib.ScrewProgress);
                    _in.Held = true;
                }
            }
            for (int f = 0; f < 80 && _crib.Flow.Snapped; f++)
            {
                _in.Delta = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 12f;
                a += 0.5f;
                yield return null;
            }
            _in.Held = false;
            _in.Delta = Vector2.zero;
            Assert.IsFalse(_crib.Flow.Snapped, "Parafusou a peça " + i);
        }

        IEnumerator Push(CribStep step)
        {
            var goal = step == CribStep.ToWindow ? _crib.WindowGoal : _crib.WallGoal;
            var at = _crib.Crib.position;
            Teleport(new Vector3(at.x, _daniel.transform.position.y, at.z - _crib.Half.y - 0.3f));
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("[E, segurar] Agarrar", _hud.PromptText);
            _in.HoldE = true;
            yield return PressE();
            Assert.IsTrue(_crib.Grabbed);
            CameraGroundAxes.Get(out var forward, out var right);
            var start = _crib.Crib.position;
            var offset = _daniel.transform.position - start;
            float t = 0f;
            while (_crib.Flow.Step == step && _crib.Grabbed)
            {
                var to = goal - _crib.Crib.position;
                to.y = 0f;
                to.Normalize();
                _in.MoveValue = new Vector2(Vector3.Dot(to, right), Vector3.Dot(to, forward));
                yield return null;
                t += Time.deltaTime;
                if (t > 12f) Assert.Fail($"Não chegou: berço {_crib.Crib.position:F2}, Daniel {_daniel.transform.position:F2}, alvo {goal:F2}");
                if (_crib.Grabbed)
                {
                    var now = _daniel.transform.position - _crib.Crib.position;
                    Assert.Less((now - offset).magnitude, 0.05f, "Os dois andam juntos");
                }
            }
            _in.MoveValue = Vector2.zero;
            _in.HoldE = false;
        }

        /// <summary>Do começo do berço até "Fim do prólogo.".</summary>
        public IEnumerator BercoAteOFim()
        {
            yield return Until(() => _crib.Flow.Step == CribStep.Assemble, "começa o berço");
            yield return null;
            Assert.AreEqual("MISSÃO: montar o berço", _hud.ObjectiveText);
            Assert.AreEqual("[E] Pegar a peça  [Mouse] Encaixar  [Segurar clique e girar] Parafusar", _hud.HintText);
            yield return Until(() => _crib.Framing, "enquadra as peças");
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < CribFlow.Parts; i++)
            {
                var view = _cam.WorldToViewportPoint(_crib.Piece(i).position);
                Assert.That(view.x, Is.InRange(0.03f, 0.97f), "Peça " + i + " na tela");
                Assert.That(view.y, Is.InRange(0.03f, 0.97f), "Peça " + i + " na tela");
            }
            yield return Talk(() => !_talk.Visible, "lê o manual");

            for (int i = 0; i < CribFlow.Parts; i++) yield return Mount(i);
            Assert.AreEqual(CribStep.Falling, _crib.Flow.Step, "A última grade cai");
            var rail = _crib.Piece(CribFlow.Parts - 1);
            yield return Talk(() => _crib.Flow.Step == CribStep.Assemble, "deduziu errado");
            Assert.Greater((rail.position - _crib.Target(CribFlow.Parts - 1)).magnitude, 0.3f, "Caiu");
            yield return Mount(CribFlow.Parts - 1);
            Assert.AreEqual(CribStep.ToWindow, _crib.Flow.Step, "Só cai uma vez");
            Assert.IsTrue(_crib.Leftover.activeSelf, "Sobrou parafuso");
            Assert.IsFalse(_crib.Framing);
            Assert.AreEqual("MISSÃO: colocar o berço perto da janela", _hud.ObjectiveText);

            yield return Push(CribStep.ToWindow);
            yield return Talk(() => _crib.Flow.Step == CribStep.ToWall, "na janela");
            Assert.AreEqual("MISSÃO: mudar o berço de parede", _hud.ObjectiveText);
            yield return Push(CribStep.ToWall);
            yield return Talk(() => _crib.Flow.Step == CribStep.Hang, "dá pra ver da porta");
            Assert.AreEqual(90f, Mathf.Abs(Mathf.DeltaAngle(0f, _crib.Crib.eulerAngles.y)), 1f, "De comprido na parede");

            Assert.AreEqual("MISSÃO: pendurar o móbile", _hud.ObjectiveText);
            var at = _crib.Crib.position;
            Teleport(new Vector3(at.x + 0.65f, _daniel.transform.position.y, at.z));
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("[E] Pendurar", _hud.PromptText);
            yield return PressE();
            Assert.IsTrue(_crib.Mobile.gameObject.activeInHierarchy);
            var turned = _crib.Mobile.Turning.rotation;
            yield return Talk(() => _crib.Flow.Step == CribStep.Done, "estrelas");
            Assert.AreNotEqual(turned, _crib.Mobile.Turning.rotation, "O móbile gira");

            var fade = UnityEngine.Object.FindFirstObjectByType<ScreenFade>();
            yield return Until(() => fade.Alpha > 0.99f, "tela preta", 10f);
            yield return Until(() => _boxes.Started, "cena 7", 12f);
            yield return Until(() => fade.Alpha < 0.01f, "clareia", 6f);
            yield return Cena7(fade);
        }

        IEnumerator Cena7(ScreenFade fade)
        {
            Assert.AreEqual("SPR_Daniel_Casa_Parado", _daniel.GetComponent<SheetAnimator>().IdleSheet.name);
            var bruna = GameObject.Find("Bruna");
            Assert.AreEqual("SPR_Bruna_Casa_Parado", bruna.GetComponent<SheetAnimator>().IdleSheet.name);
            Assert.Greater(Vector3.Distance(bruna.transform.position, _daniel.transform.position), 1f, "Longe dele");
            Assert.IsNull(GameObject.Find("SolDoQuartinho"), "Sem sol");
            Assert.IsNotNull(GameObject.Find("QuartinhoCena7"));
            Assert.AreEqual("", _hud.ObjectiveText);

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("[E] Guardar o móbile", _hud.PromptText);
            yield return PressE();
            yield return Until(() => !_boxes.Busy, "móbile na caixa");
            Assert.IsFalse(_crib.Mobile.gameObject.activeInHierarchy);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual("[E] Desmontar o berço", _hud.PromptText);
            yield return PressE();
            yield return Until(() => !_boxes.Busy, "painéis");
            Assert.Greater((_crib.Piece(4).position - _crib.Target(4)).magnitude, 0.1f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual("[E] Fechar a caixa", _hud.PromptText);
            yield return PressE();
            yield return Until(() => _talk.Visible, "a gente vai ficar bem");
            float taped = _boxes.Box.Taped;
            yield return new WaitForSeconds(1f);
            Assert.Greater(_boxes.Box.Taped, taped, "A fita avança");
            Assert.Less(_boxes.Box.Taped, 1f);
            yield return AdvanceUntil(() => !_talk.Visible, "cena 7");
            yield return Until(() => _boxes.Flow.Step == BoxStep.Card, "corte", 8f);
            Assert.AreEqual(1f, _boxes.Box.Taped);
            Assert.AreEqual(1f, fade.Alpha, 0.001f, "Corte seco");
            var title = GameObject.Find("CartelaFim").GetComponent<Text>();
            Assert.AreEqual("Fim do prólogo.", title.text);
            yield return Until(() => GameObject.Find("VoltarAoComeco") != null, "recomeçar", 6f);
        }

        [UnityTest, Timeout(400000)]
        public IEnumerator berco_cena_7_e_recomeco_limpo()
        {
            yield return Load(66);
            yield return BercoAteOFim();

            var old = _boxes;
            _in.Interact = true;
            yield return null;
            yield return null;
            yield return Until(() => old == null && UnityEngine.Object.FindFirstObjectByType<PrologueDirector>() != null, "recarrega");
            yield return new WaitForSeconds(1f);
            var director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            Assert.AreNotEqual(PrologueStep.Done, director.Flow.Step, "Do começo");
            Assert.IsNull(GameObject.Find("CartelaFim"));
            Assert.IsNull(GameObject.Find("QuartinhoCena7"));
            Assert.IsNotNull(GameObject.Find("QuartoBebeFechado"));
            Assert.IsTrue(Cursor.visible);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator menu_comeca_na_cena_7()
        {
            yield return Load(7);
            yield return Until(() => _boxes.Started && _boxes.Flow.Step == BoxStep.StoreMobile, "cena 7");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual("[E] Guardar o móbile", _hud.PromptText);
            Assert.IsTrue(_crib.Mobile.gameObject.activeInHierarchy);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator prologo_inteiro_da_cozinha_ao_fim()
        {
            UnityEditor.SessionState.SetInt(ChapterDirector.StartSceneKey, 0);
            yield return new ProloguePlayTests().Prologue_PlaysFromKitchenToObjective_WithOption3(); // cenas 1 e 2
            var director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            var chapter = new ChapterPlayTests();
            chapter.Attach();
            yield return chapter.Cenas3a5();
            yield return new PaintPlayTests().Cena6(director);
            Attach(director);
            yield return BercoAteOFim();
            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
