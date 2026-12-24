#if UNITY_EDITOR
using System;
using System.Collections;
using Game.Characters;
using Game.Prologue;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Tests.PlayMode
{
    /// <summary>Entrada simulada: cada Press vale por um quadro.</summary>
    class FakeInput : IPrologueInput
    {
        public bool Interact, Examine, Advance, Held, HoldE;
        public bool InteractHeld => HoldE;
        public bool AdvanceKeyPressed => Advance;
        public Vector2 MoveValue;
        public Vector2 Move => MoveValue;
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

    /// <summary>O que os testes em Play têm em comum: carregar a Loc01, esperar, apertar teclas e levar o Daniel.</summary>
    public abstract class PlayTestSupport
    {
        protected const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";
        internal FakeInput _in;
        protected PrologueDirector _director;
        protected DanielController _daniel;

        /// <summary>Onde o teste estava, para a mensagem de falha.</summary>
        protected virtual string Where => _director != null && _director.Flow != null ? _director.Flow.Step.ToString() : "";

        /// <summary>Carrega a Loc01 do zero (ou numa cena do menu) com a entrada simulada ligada.</summary>
        protected IEnumerator LoadLoc01(int scene = 0)
        {
            UnityEditor.SessionState.SetInt(ChapterDirector.StartSceneKey, scene);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            Connect(UnityEngine.Object.FindFirstObjectByType<PrologueDirector>());
        }

        protected void Connect(PrologueDirector director)
        {
            Assert.IsNotNull(director);
            _director = director;
            _daniel = UnityEngine.Object.FindFirstObjectByType<DanielController>();
            _in = new FakeInput();
            _director.UseInput(_in);
        }

        protected IEnumerator Until(Func<bool> cond, string what, float timeout = 30f)
        {
            float t = 0f;
            while (!cond())
            {
                t += Time.unscaledDeltaTime;
                if (t > timeout) Assert.Fail("Tempo esgotado esperando: " + what + " (" + Where + ")");
                yield return null;
            }
        }

        protected IEnumerator Press(Action set, Action clear)
        {
            set();
            yield return null;
            clear();
            yield return null;
        }

        protected IEnumerator PressAdvance() { yield return Press(() => _in.Advance = true, () => _in.Advance = false); }
        protected IEnumerator PressInteract() { yield return Press(() => _in.Interact = true, () => _in.Interact = false); }
        protected IEnumerator PressExamine() { yield return Press(() => _in.Examine = true, () => _in.Examine = false); }

        /// <summary>E depois de um respiro, para não cair na tolerância do toque anterior.</summary>
        protected IEnumerator PressE()
        {
            yield return new WaitForSeconds(0.4f);
            yield return PressInteract();
        }

        /// <summary>Avança as falas (completa a digitação e passa) até a condição valer.</summary>
        protected IEnumerator AdvanceUntil(Func<bool> cond, string what)
        {
            float t = 0f;
            while (!cond())
            {
                yield return PressAdvance();
                yield return new WaitForSeconds(0.2f);
                t += 0.5f;
                if (t > 120f) Assert.Fail("Falas não terminaram: " + what + " (" + Where + ")");
            }
        }

        protected void Teleport(Vector3 p)
        {
            var cc = _daniel.GetComponent<CharacterController>();
            cc.enabled = false;
            _daniel.transform.position = p;
            cc.enabled = true;
        }
    }
}
#endif
