using System;
using Game.Characters;
using Game.Effects;
using Game.Examine;
using Game.Props;
using Game.UI;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>
    /// Liga o ChapterFlow (cenas 3, 4 e 5) à cena: rotas da Bruna, gelo, gaveta, caixinha, barra do E e o HUD. Só age depois que o
    /// prólogo chegou ao Done; o PrologueDirector pergunta a ele a dica e o aviso. Comandos Yarn e o começo por cena estão em
    /// ChapterDirector.Commands.cs.
    /// </summary>
    public partial class ChapterDirector : MonoBehaviour
    {
        public const float GroupRadius = 2.2f;     // cena 3: distância do grupo que abre a conversa
        public const float BrunaRadius = 1.7f;     // cena 5: o Daniel "chegou" ao lado da Bruna
        public const float FreezerRadius = 1.3f, CoolerRadius = 1.4f, DrawerRadius = 1.1f;
        public const float FloorSplit = 1.6f;      // daqui para cima é o 2º andar
        const float DoorReach = 1.1f;              // a Bruna abre a porta do quarto ao chegar perto

        [SerializeField] PrologueDirector director;
        [SerializeField] DialogueRunner runner;
        [SerializeField] HudTextView hud;
        [SerializeField] DanielController daniel;
        [SerializeField] SpriteWalker bruna;
        [SerializeField] ExamineView examine;
        [SerializeField] ScreenFade fade;
        [SerializeField] Transform freezerSpot, coolerSpot, drawerSpot;
        [SerializeField] Vector3[] upRoute;        // do quintal até ao lado do criado-mudo (a descida é a volta)
        [SerializeField] DoorInteraction bedroomDoor;
        [SerializeField] SlidingDrawer drawer;
        [SerializeField] GameObject testBox;       // caixinha com o teste, dentro da gaveta
        [SerializeField] HeldItem heldIce;
        [SerializeField] GameObject iceInCooler;
        [SerializeField] PaintDirector paint;      // cena 6 (depois da tela preta)

        ChapterFlow _flow;
        float _ignoreInputUntil;
        bool _climbing, _doorPending, _facePending;
        Renderer[] _brunaRenderers;
        int _paintScene = 6; // o menu pode entrar no berço (66) ou na cena 7
        readonly PlayerYield _yield = new PlayerYield();

        public ChapterFlow Flow => _flow ?? (_flow = CreateFlow());
        public Vector3[] UpRoute => upRoute;
        public Vector3 GroupSpot => upRoute[0];
        bool Running => director.Flow != null && director.Flow.Step == PrologueStep.Done;
        /// <summary>Passo que trava o jogador: o prólogo não examina nada por cima.</summary>
        public bool Blocks => InPaint ? paint.Blocks : _flow != null && _flow.MovementLocked;
        public string Hint => !Running ? "" : InPaint ? paint.Hint : Flow.Hint;
        public string Prompt => !Running ? "" : InPaint ? paint.Prompt : Flow.PromptFor(Near());
        bool InPaint => _flow != null && _flow.Step == ChapterStep.Finished;

        ChapterFlow CreateFlow()
        {
            var flow = new ChapterFlow(StartNode);
            flow.StepChanged += OnStepChanged;
            return flow;
        }

        async void StartNode(string node)
        {
            try
            {
                if (!await SceneWait.Until(this, () => !runner.IsDialogueRunning)) return;
                await runner.RunDialogue(node);
                if (this == null) return; // a cena foi descarregada no meio da fala
                Flow.NodeCompleted(node);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        public ChapterTarget Near()
        {
            var p = daniel.transform.position;
            if (Within(p, freezerSpot.position, FreezerRadius)) return ChapterTarget.Freezer;
            if (Within(p, coolerSpot.position, CoolerRadius)) return ChapterTarget.Cooler;
            if (!drawer.IsMoving && Within(p, drawerSpot.position, DrawerRadius)) return ChapterTarget.Drawer;
            return ChapterTarget.None;
        }

        static bool Within(Vector3 a, Vector3 b, float radius)
        {
            var d = a - b;
            if (Mathf.Abs(d.y) >= FloorSplit) return false;
            d.y = 0f;
            return d.sqrMagnitude <= radius * radius;
        }

        void OnStepChanged(ChapterStep step)
        {
            _ignoreInputUntil = Time.unscaledTime + PrologueDirector.InputGraceSeconds;
            daniel.InputLocked = Flow.MovementLocked;
            hud.SetObjective(HudTextView.Mission(Flow.Mission));
            hud.SetProgress(step == ChapterStep.HoldBox ? 0f : -1f);
            switch (step)
            {
                case ChapterStep.ReturnIce: heldIce.Show(); break;
                case ChapterStep.IceTalk: heldIce.Hide(); iceInCooler.SetActive(true); break;
                case ChapterStep.GoUpstairs: Walk(true); break;
                case ChapterStep.TakeBox: drawer.Open(); break;
                case ChapterStep.BoxView: ShowBox(); testBox.SetActive(false); break;
                case ChapterStep.BedroomTalk: examine.Close(); break;
                case ChapterStep.GoDownstairs: Walk(false); break;
                case ChapterStep.AnnounceTalk: StandBesideBruna(); break;
                case ChapterStep.HoldBox: ShowBox(); break;
                case ChapterStep.RevealTalk: examine.Close(); break;
                case ChapterStep.Finished: paint.Begin(_paintScene); break;
            }
        }

        /// <summary>A caixinha em close (o clone liga a cópia mesmo com a original guardada).</summary>
        void ShowBox() => examine.Open(testBox.transform, new Vector3(-55f, 0f, 0f), -15f, 0f, true);

        /// <summary>A Bruna sobe (rota) ou desce (a mesma, ao contrário) a partir de onde estiver.</summary>
        void Walk(bool up)
        {
            var points = (Vector3[])upRoute.Clone();
            if (!up) Array.Reverse(points);
            var end = points[points.Length - 1];
            if ((bruna.transform.position - end).sqrMagnitude < 0.01f) points = new[] { end }; // já está lá (começo pelo menu)
            SetBrunaSolid(false); // andando ela não empurra o Daniel na escada nem nas portas
            bruna.Teleport(bruna.transform.position);
            bruna.WalkTo(points);
            _climbing = true;
            _doorPending = true;
        }

        void SetBrunaSolid(bool solid)
        {
            var body = bruna.GetComponent<Collider>();
            if (body != null) body.enabled = solid;
        }

        void Update()
        {
            if (director == null || !Running || director.Flow.NotesOpen) return;
            if (InPaint) { hud.SetObjective(paint.Objective); return; } // examinar um objeto apaga o objetivo
            var flow = Flow;
            var input = director.Input;
            // um exame no meio da missão faz o PrologueDirector reescrever o objetivo: ele é nosso a partir da cena 3
            if (flow.Step != ChapterStep.Waiting) hud.SetObjective(HudTextView.Mission(flow.Mission));
            if (_facePending && !daniel.IsStepping) FaceBruna();
            if (flow.Step == ChapterStep.HoldBox)
            {
                flow.Hold(input.InteractHeld, Time.unscaledDeltaTime);
                if (flow.Step == ChapterStep.HoldBox) hud.SetProgress(flow.Progress);
                return;
            }
            if (runner.IsDialogueRunning) return;
            var p = daniel.transform.position;
            if (flow.Step == ChapterStep.Waiting && director.HasBeer && Within(p, GroupSpot, GroupRadius)) flow.NotifyNearGroup();
            if (flow.Step == ChapterStep.GoDownstairs && Within(p, bruna.transform.position, BrunaRadius)) flow.NotifyNearGroup();
            if (input.InteractPressed && Time.unscaledTime >= _ignoreInputUntil) flow.Interact(Near());
        }

        void LateUpdate()
        {
            // com a parede enquadrada quem manda no que aparece é o PaintDirector
            if (director != null && !(InPaint && paint.Framed != null)) WatchBruna();
        }

        void WatchBruna()
        {
            var at = bruna.transform.position;
            // o 2º andar some quando o Daniel está no térreo: ela some junto, para não flutuar sobre a casa
            if (_brunaRenderers == null) _brunaRenderers = bruna.GetComponentsInChildren<Renderer>(true); // o pincel começa desligado
            bool hidden = at.y > FloorSplit && daniel.transform.position.y < FloorSplit;
            foreach (var r in _brunaRenderers) r.forceRenderingOff = hidden;
            if (!_climbing) return;
            if (_doorPending && !bedroomDoor.IsOpen && Within(at, bedroomDoor.transform.position, DoorReach))
            {
                bedroomDoor.Toggle();
                _doorPending = false;
            }
            bruna.Paused = _yield.Wait(PlayerYield.InTheWay(at, bruna.Next, daniel.transform.position), Time.deltaTime);
            if (bruna.IsWalking) return;
            _climbing = false;
            SetBrunaSolid(true);
            bool atTop = Flow.Step == ChapterStep.GoUpstairs;
            bruna.SetPose(SpriteWalker.PoseToward(at, atTop ? drawerSpot.position : daniel.transform.position));
            Flow.NotifyBrunaArrived();
        }
    }
}
