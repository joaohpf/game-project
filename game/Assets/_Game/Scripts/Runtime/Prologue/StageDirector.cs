using System;
using Game.Cameras;
using Game.Characters;
using Game.Dialogue;
using Game.Locations;
using Game.UI;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>
    /// Base das partes do fim do prólogo (pintura, berço, caixas): referências da cena, falas com a tolerância de um toque e a
    /// passagem de vez para a parte seguinte, para o prólogo perguntar só à primeira.
    /// </summary>
    public abstract class StageDirector : MonoBehaviour
    {
        [SerializeField] protected PrologueDirector director;
        [SerializeField] protected DialogueRunner runner;
        [SerializeField] protected PrologueDialoguePresenter presenter;
        [SerializeField] protected HudTextView hud;
        [SerializeField] protected ScreenFade fade;
        [SerializeField] protected FollowCamera follow;
        [SerializeField] protected NurseryStates nursery;
        [SerializeField] protected DanielController daniel;
        [SerializeField] protected SpriteWalker bruna;
        [SerializeField] protected StageDirector next;

        float _ignoreUntil;

        /// <summary>A vez já é desta parte (ou de uma depois dela).</summary>
        public bool Started { get; protected set; }
        bool Handed => next != null && next.Started;
        public bool Blocks => Handed ? next.Blocks : OwnBlocks;
        public string Hint => Handed ? next.Hint : OwnHint;
        public string Prompt => Handed ? next.Prompt : OwnPrompt;
        protected abstract bool OwnBlocks { get; }
        protected virtual string OwnHint => "";
        protected abstract string OwnPrompt { get; }

        /// <summary>A missão desta parte, para reescrever se outra coisa apagar (examinar um objeto, por exemplo).</summary>
        public string Objective => Handed ? next.Objective : OwnObjective;
        protected virtual string OwnObjective => "";

        /// <summary>O Daniel está no mesmo andar do ponto? As distâncias são medidas no plano.</summary>
        protected bool SameFloor(float y) => Mathf.Abs(daniel.transform.position.y - y) < ChapterDirector.FloorSplit;

        /// <summary>Ninguém a caminho e nada voando: a próxima fala pode começar.</summary>
        protected virtual bool Settled => true;

        protected bool Talking => runner.IsDialogueRunning;

        /// <summary>Pode agir: sem fala, e o toque que fechou a fala já passou. Chamar uma vez por quadro.</summary>
        protected bool Free()
        {
            if (Talking) Grace();
            return Time.unscaledTime >= _ignoreUntil;
        }

        protected void Grace() => _ignoreUntil = Time.unscaledTime + PrologueDirector.InputGraceSeconds;

        protected async void Say(string node, Action<string> done)
        {
            try
            {
                if (!await SceneWait.Until(this, () => !runner.IsDialogueRunning && Settled)) return;
                await runner.RunDialogue(node);
                if (this == null) return; // a cena foi descarregada no meio da fala
                Grace();
                done(node);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        protected void Place(Vector3 at)
        {
            var body = daniel.GetComponent<CharacterController>();
            body.enabled = false;
            daniel.transform.position = at;
            body.enabled = true;
        }

        protected void ShowDaniel(bool on)
        {
            foreach (var r in daniel.GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff = !on;
        }

        protected static void Wear(Component who, Texture2D idle, Texture2D walk) => who.GetComponent<SheetAnimator>().SetSheets(idle, walk);

        protected void Face(Component who, Vector3 toward)
        {
            int pose = SpriteWalker.PoseToward(who.transform.position, toward);
            if (who == daniel) daniel.FacePose(pose);
            else bruna.SetPose(pose);
        }
    }
}
