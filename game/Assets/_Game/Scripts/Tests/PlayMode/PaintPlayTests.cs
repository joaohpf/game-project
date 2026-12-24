#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Cameras;
using Game.Characters;
using Game.Prologue;
using Game.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Cena 6 em Play, do começo até "Sabia.", pintando com o mouse simulado.</summary>
    public class PaintPlayTests
    {
        const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";
        FakeInput _in;
        PaintDirector _paint;
        DanielController _daniel;
        DialogueBoxView _box;
        HudTextView _hud;
        FollowCamera _follow;
        bool _sawStopped, _talkChecked;

        IEnumerator Until(Func<bool> cond, string what, float timeout = 30f)
        {
            float t = 0f;
            while (!cond())
            {
                t += Time.unscaledDeltaTime;
                if (t > timeout) Assert.Fail("Tempo esgotado: " + what + " (passo " + _paint.Flow.Step + ")");
                yield return null;
            }
        }

        IEnumerator Frames(Action set, Action clear)
        {
            set();
            yield return null;
            clear();
            yield return null;
        }

        IEnumerator Advance(Func<bool> cond, string what)
        {
            float t = 0f;
            while (!cond())
            {
                yield return Frames(() => _in.Advance = true, () => _in.Advance = false);
                _sawStopped |= _paint.RollerStopped;
                yield return new WaitForSeconds(0.2f);
                t += 0.2f;
                if (t > 60f) Assert.Fail("Falas não terminaram: " + what + " (passo " + _paint.Flow.Step + ")");
            }
        }

        void Teleport(Vector3 p)
        {
            var cc = _daniel.GetComponent<CharacterController>();
            cc.enabled = false;
            _daniel.transform.position = p;
            cc.enabled = true;
        }

        Vector2 Screen(Vector3 world) => _follow.GetComponent<Camera>().WorldToScreenPoint(world);

        IEnumerator Dip()
        {
            _in.Held = false;
            _in.Pointer = Screen(_paint.Bucket.position + Vector3.up * 0.2f);
            yield return Frames(() => _in.Click = true, () => _in.Click = false);
        }

        /// <summary>Uma passada de baixo para cima na parede enquadrada.</summary>
        IEnumerator Stroke(float u)
        {
            var wall = _paint.Framed;
            for (int i = 0; i <= 12 && _paint.Framed == wall; i++)
            {
                _in.Pointer = Screen(wall.PointAt(u, i / 12f));
                _in.Held = true;
                yield return null;
            }
            _in.Held = false;
            yield return null;
        }

        /// <summary>Pinta a parede enquadrada, molhando o rolo, até a condição; as falas andam junto pelo teclado.</summary>
        IEnumerator PaintUntil(Func<bool> done, string what)
        {
            for (int pass = 0; pass < 8 && !done(); pass++)
                for (float u = 0.05f + pass * 0.02f; u < 1f && !done(); u += 0.11f)
                {
                    if (_paint.Framed == null || done()) break;
                    if (_paint.Load < 0.5f) yield return Dip();
                    yield return Stroke(u);
                    if (_box.Visible) yield return Frames(() => _in.Advance = true, () => _in.Advance = false);
                    _sawStopped |= _paint.RollerStopped;
                }
            Assert.IsTrue(done(), what + ": cobertura " + (_paint.Flow.Painted < 3 ? _paint.Walls[_paint.Flow.Painted].Coverage : 1f));
        }

        IEnumerator GoToWall(int index)
        {
            var wall = _paint.Walls[index];
            Teleport(wall.StandSpot.position);
            yield return Until(() => _paint.Framed == wall, "enquadrar a parede " + index);
            yield return new WaitForSeconds(1.2f); // a câmera chega
        }

        [UnityTest]
        public IEnumerator cena_6_do_comeco_ate_sabia()
        {
            UnityEditor.SessionState.SetInt(ChapterDirector.StartSceneKey, 6);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var director = UnityEngine.Object.FindFirstObjectByType<PrologueDirector>();
            yield return Cena6(director);
        }

        /// <summary>A cena 6 até "Sabia.", na cena já rodando (menu ou vinda da cena 5).</summary>
        public IEnumerator Cena6(PrologueDirector director)
        {
            _paint = UnityEngine.Object.FindFirstObjectByType<PaintDirector>();
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            _box = UnityEngine.Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
            _hud = UnityEngine.Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
            _follow = UnityEngine.Object.FindFirstObjectByType<FollowCamera>();
            _in = new FakeInput();
            director.UseInput(_in);
            _sawStopped = _talkChecked = false;
            var fade = UnityEngine.Object.FindFirstObjectByType<ScreenFade>();
            var bruna = GameObject.Find("Bruna");
            yield return Until(() => _paint.Flow.Step == PaintStep.Painting && fade.Alpha < 0.01f, "começo pelo menu");
            Assert.IsTrue(_paint.BrunaSitting);
            var sheets = _daniel.GetComponent<SheetAnimator>();
            Assert.AreEqual("SPR_Daniel_Tinta_Parado", sheets.IdleSheet.name);

            // parede 1: enquadra, o rolo seco não pinta, molha, sai no meio e volta sem perder
            yield return GoToWall(0);
            Assert.IsTrue(_follow.HasShot);
            Assert.IsTrue(_daniel.InputLocked);
            yield return Stroke(0.5f);
            Assert.AreEqual(0f, _paint.Walls[0].Coverage, "Rolo seco");
            yield return Dip();
            Assert.AreEqual(1f, _paint.Load);
            yield return Stroke(0.5f);
            float some = _paint.Walls[0].Coverage;
            Assert.Greater(some, 0.02f);
            yield return Frames(() => _in.Interact = true, () => _in.Interact = false);
            Assert.IsNull(_paint.Framed, "E sai do enquadramento");
            Assert.IsFalse(_daniel.InputLocked);
            Assert.IsFalse(_follow.HasShot);
            yield return new WaitForSeconds(0.5f);
            Assert.IsNull(_paint.Framed, "Não reenquadra sozinho no mesmo lugar");
            Assert.AreEqual("[E] Pintar", _hud.PromptText);
            yield return Frames(() => _in.Interact = true, () => _in.Interact = false);
            Assert.AreEqual(_paint.Walls[0], _paint.Framed);
            Assert.AreEqual(some, _paint.Walls[0].Coverage, "Progresso guardado");
            yield return new WaitForSeconds(1.2f);
            // com a fala aberta e a parede enquadrada, E só avança a fala (não sai do enquadramento), inclusive na última
            yield return PaintUntil(() => _box.Visible || _paint.Flow.Painted == 1, "começa a conversa 1");
            if (_box.Visible && _paint.Framed != null)
            {
                var framed = _paint.Framed;
                float limit = Time.time + 30f;
                while (_box.Visible && Time.time < limit)
                {
                    yield return new WaitForSeconds(0.25f);
                    _in.Interact = _in.Advance = true; // o mesmo toque
                    yield return null;
                    _in.Interact = _in.Advance = false;
                    yield return null;
                    Assert.AreEqual(framed, _paint.Framed, "E avançou a fala e também saiu do enquadramento");
                }
                _talkChecked = true;
            }
            yield return PaintUntil(() => _paint.Flow.Painted == 1, "parede 1");
            Assert.IsTrue(_talkChecked, "A conversa 1 não passou com a parede enquadrada");
            Assert.AreEqual("MISSÃO: pintar o quarto (1/3 paredes)", _hud.ObjectiveText);
            yield return Until(() => _paint.Framed == null, "sai da parede pronta");
            yield return Advance(() => !_box.Visible, "conversa 1");

            yield return GoToWall(1);
            yield return PaintUntil(() => _paint.Flow.Painted == 2, "parede 2");
            yield return Until(() => _paint.Framed == null, "sai da parede pronta");
            yield return Advance(() => !_box.Visible, "conversa 2");
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(_sawStopped, "O rolo para no 'Alice... Gostei.'");
            Assert.IsFalse(_paint.RollerStopped);

            // parede 3: a Bruna levanta com o pincel
            yield return GoToWall(2);
            yield return PaintUntil(() => _paint.Flow.Step == PaintStep.Smudge, "parede 3");
            Assert.IsNull(_paint.Framed);
            Assert.IsFalse(_paint.BrunaSitting);
            yield return Until(() => _box.Visible, "fala do pincel");
            yield return Advance(() => _paint.Flow.Step == PaintStep.Throw, "pincel");
            Assert.AreEqual("SPR_Daniel_TintaNariz_Parado", sheets.IdleSheet.name);
            Assert.AreEqual("MISSÃO: pintar o quarto (3/3 paredes)", _hud.ObjectiveText);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual("[Clique] Jogar tinta nela", _hud.PromptText);
            var splash = GameObject.Find("RespingoTinta").GetComponent<ParticleSystem>();
            _in.Click = true;
            yield return null;
            _in.Click = false;
            Assert.AreEqual(PaintStep.ThrowTalk, _paint.Flow.Step);
            yield return null;
            Assert.Greater(splash.particleCount, 0, "Respingo");
            yield return Until(() => _box.Visible, "minha blusa");
            Assert.AreEqual("SPR_Bruna_Tinta_Parado", bruna.GetComponent<SheetAnimator>().IdleSheet.name);
            yield return Advance(() => _paint.Flow.Step == PaintStep.Pull, "tinta");
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual("[E] Puxar Bruna pra perto", _hud.PromptText);
            yield return Frames(() => _in.Interact = true, () => _in.Interact = false);
            yield return Until(() => _box.Visible, "depois do beijo");
            float apart = Vector3.Distance(Vector3.ProjectOnPlane(bruna.transform.position, Vector3.up), Vector3.ProjectOnPlane(_daniel.transform.position, Vector3.up));
            Assert.AreEqual(PaintDirector.KissDistance, apart, 0.05f, "Bem juntos");
            Assert.IsTrue(_follow.HasShot, "Câmera próxima");
            Assert.IsNotNull(GameObject.Find("RoloCaido"));
            yield return Advance(() => _paint.Flow.Step == PaintStep.Done, "Sabia");

            yield return null;
            Assert.IsFalse(_box.Visible);
            foreach (var wall in _paint.Walls) Assert.AreEqual(1f, wall.Coverage, 0.001f, wall.name + " pintada por inteiro");
            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
