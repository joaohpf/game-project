using System;
using Game.Cameras;
using Game.Characters;
using Game.Dialogue;
using Game.Examine;
using Game.Props;
using Game.Story;
using Game.UI;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>
    /// Diretor do prólogo (cenas 1 e 2 na casa da Unity). Começa sozinho ao dar Play: liga o PrologueFlow (passos), o Yarn Spinner
    /// (DialogueRunner + apresentador próprio), o StoryState (flags), o HUD, o close 3D (ExamineView) e os atores (Daniel, Bruna, geladeira).
    /// Os comandos do Yarn (abrir_geladeira, tranco_pulso, bruna_aparece...) estão em PrologueDirector.Commands.cs.
    /// </summary>
    public partial class PrologueDirector : MonoBehaviour
    {
        public float LivingRoomMinX => livingRoomMinX;
        public const float WalkedDistance = 0.4f;      // quanto andar para a dica de andar sumir
        public const float FlipHoldSeconds = 0.35f;    // tempo com o verso à vista para contar como "virou"
        public const float InputGraceSeconds = 0.25f;  // ignora E/F logo depois de trocar de passo (o mesmo toque que fechou a fala)
        public const string Locale = "pt-BR";

        [SerializeField] DialogueRunner runner;
        [SerializeField] StoryVariableStorage storage;
        [SerializeField] PrologueDialoguePresenter presenter;
        [SerializeField] HudTextView hud;
        [SerializeField] DanielController daniel;
        [SerializeField] ExamineView examine;
        [SerializeField] HingedDoor fridgeDoor;
        [SerializeField] GameObject beerInFridge;
        [SerializeField] HeldItem heldBeer; // garrafa na mão esquerda do Daniel (fechar_geladeira mostra, largar_cerveja esconde)
        [SerializeField] SpriteWalker bruna;
        [SerializeField] Transform brunaYardSpot;
        [SerializeField] Transform eastDoorEntry;
        [SerializeField] PrologueTargetPoint[] targets;
        [SerializeField] PulseGlow[] glows;
        [SerializeField] SelectionArrow arrow; // setinha e nome sobre o objeto da mesa que o F vai examinar
        [SerializeField] SelectionOutline outline;
        [SerializeField] Transform notes; // grupo dos bilhetes na porta da geladeira (close 3D com F)
        [SerializeField] Transform[] noteSheets; // os bilhetes do grupo que dá para clicar (sem os ímãs)
        [SerializeField] float livingRoomMinX = -2.1f; // divisa cozinha/sala: daqui para leste está na sala (gravado pelo builder)
        [SerializeField] Transform badge;
        [SerializeField] Transform phone;
        [SerializeField] Transform photoPrototype;
        [SerializeField] bool autoStart = true;
        [SerializeField] ChapterDirector chapter; // cenas 3 em diante

        PrologueFlow _flow;
        StoryState _state;
        PrologueInput _input;
        IPrologueInput _inputOverride;
        PrologueTarget _examineTarget;
        PrologueTarget _near;
        Vector3 _stepStartPosition;
        float _ignoreInputUntil, _backHeld;
        PrologueTargetPoint[] _glowPoints; // ponto de cada brilho, na mesma ordem de glows

        public PrologueFlow Flow => _flow;
        public StoryState State => _state;
        Game.Cameras.FollowCamera _follow;

        public bool HasBeer => _flow != null && _flow.HasBeer;
        public IPrologueInput Input => _inputOverride ?? _input;

        /// <summary>Troca a entrada (testes usam uma entrada simulada).</summary>
        public void UseInput(IPrologueInput input) => _inputOverride = input;

        void Awake()
        {
            _state = new StoryState();
            storage.State = _state;
            _input = new PrologueInput();
            _flow = new PrologueFlow(StartNode);
            _flow.StepChanged += OnStepChanged;
            _flow.BeerPicked += PickBeer;
            _flow.NotesViewChanged += OnNotesView;
            _flow.NoteZoomChanged += OnNoteZoom;
            RegisterCommands();
        }

        System.Collections.IEnumerator Start()
        {
            _input.Enable();
            presenter.Input = Input;
            examine.Input = Input;

            if (runner.LineProvider is LineProviderBehaviour provider) provider.LocaleCode = Locale;
            if (runner.LineProvider is BuiltinLocalisedLineProvider builtin) builtin.AssetLocaleCode = Locale;
            foreach (var g in glows) g.SetOn(false);
            hud.SetHint(""); hud.SetPrompt(""); hud.SetObjective("");
            yield return null; // um quadro: deixa o Yarn e a câmera se acomodarem
            int startScene = chapter != null ? ChapterDirector.TakeStartScene() : 0;
            if (startScene > 0) chapter.StartAt(startScene);
            else if (autoStart) _flow.Begin();
        }

        public void SkipToDone()
        {
            if (beerInFridge != null) beerInFridge.SetActive(false);
            _flow.SkipToDone();
        }

        void OnDestroy()
        {
            UnregisterCommands();
            _input?.Dispose();
        }

        async void StartNode(string node)
        {
            try
            {
                await runner.RunDialogue(node);
                if (this == null) return; // a cena foi descarregada no meio da fala
                _flow.NodeCompleted(node);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        void OnStepChanged(PrologueStep step)
        {
            _ignoreInputUntil = Time.unscaledTime + InputGraceSeconds;
            _stepStartPosition = daniel.transform.position;
            _backHeld = 0f;
            daniel.InputLocked = _flow.MovementLocked;
            hud.SetObjective(_flow.ObjectiveText);
            RefreshGlows();
            switch (step)
            {
                case PrologueStep.ExamineScene:
                    if (_examineTarget == PrologueTarget.Badge) examine.Open(badge, new Vector3(-70f, 0f, 0f), -12f, 0f, true);
                    else examine.Open(phone, new Vector3(-70f, 0f, 0f), 15f, 0f, true);
                    break;
                case PrologueStep.PhotoDescription:
                    examine.Open(photoPrototype, Vector3.zero, -18f, 6f, false); // só olhar; o giro libera quando pegar a foto (E)
                    break;
                case PrologueStep.PhotoFront:
                    examine.SetRotatable(true);
                    break;
                case PrologueStep.PhotoReview:
                    examine.Open(photoPrototype, Vector3.zero, -18f, 6f, true); // depois do Done: só olhar e girar
                    break;
                case PrologueStep.Done:
                    if (examine.IsOpen) examine.Close(); // fechou o close da foto
                    break;
            }
        }

        /// <summary>Brilho só onde o fluxo quer (exploração, sem close, objeto ainda não examinado): em close fica tudo apagado, aura incluída.</summary>
        void RefreshGlows()
        {
            Highlight(runner.IsDialogueRunning || examine.IsOpen ? PrologueTarget.None : _flow.SelectedOnTable(_near));
            for (int i = 0; i < glows.Length; i++)
            {
                var g = glows[i];
                var point = GlowPoint(i);
                bool want = point != null && _flow.GlowWanted(point.Kind) && !examine.IsOpen;
                if (g.On != want) g.SetOn(want);
            }
        }

        PrologueTargetPoint GlowPoint(int index)
        {
            if (_glowPoints == null || _glowPoints.Length != glows.Length)
                _glowPoints = Array.ConvertAll(glows, g => g.GetComponent<PrologueTargetPoint>());
            return _glowPoints[index];
        }

        /// <summary>Selecionado com brilho cheio, contorno, setinha e nome; os outros da mesa reduzidos. None devolve todos ao normal.</summary>
        public void Highlight(PrologueTarget selected)
        {
            Transform target = null;
            for (int i = 0; i < glows.Length; i++)
            {
                var g = glows[i];
                var point = GlowPoint(i);
                bool chosen = point != null && point.Kind == selected;
                if (chosen) target = g.transform;
                if (selected == PrologueTarget.None) g.SetHighlight(1f, 1f);
                else if (chosen) g.SetHighlight(outline.SelectedEmission, outline.SelectedHalo);
                else g.SetHighlight(PulseGlow.DimmedFactor, PulseGlow.DimmedFactor);
            }
            arrow.Point(target, PrologueFlow.LabelOf(selected));
            outline.Point(target);
        }

        void OnNotesView(bool open)
        {
            daniel.InputLocked = _flow.MovementLocked;
            if (open) examine.Open(notes, Vector3.zero, 0f, 0f, false);
            else examine.Close();
            RefreshGlows();
        }

        void OnNoteZoom(string note)
        {
            if (note != null) examine.OpenZoom(notes.Find(note));
            else examine.Open(notes, Vector3.zero, 0f, 0f, false);
        }

        /// <summary>Clique no close dos bilhetes: num bilhete abre só ele; no zoom, clicar fora dele volta aos três.</summary>
        void ClickNotes(Vector2 pointer)
        {
            if (_flow.ZoomedNote != null)
            {
                if (!examine.ContainsScreenPoint(examine.Object, pointer)) _flow.UnzoomNote();
                return;
            }
            foreach (var sheet in noteSheets)
                if (examine.ContainsScreenPoint(examine.Object.Find(sheet.name), pointer)) { _flow.ZoomNote(sheet.name); return; }
        }

        void Update()
        {
            if (_flow == null || _flow.Step == PrologueStep.NotStarted) return;
            presenter.Input = Input; // reaplica a cada quadro: UseInput pode ser chamado depois do Start
            examine.Input = Input;
            bool talking = runner.IsDialogueRunning;
            if (_follow == null && Camera.main != null) _follow = Camera.main.GetComponent<Game.Cameras.FollowCamera>();
            var partner = TalkInteraction.Partner; // conversa opcional (Bela); senão é a Bruna
            if (_follow != null) _follow.SetConversation(talking && !examine.IsOpen ? (partner != null ? partner : bruna.transform) : null);
            hud.SetHint(talking ? "" : _flow.HintText);
            var near = _near = PrologueTargetPoint.Nearest(targets, daniel.transform.position);
            string prompt = talking ? "" : _flow.PromptFor(near);
            string notesPrompt = talking ? "" : _flow.NotesPromptFor(near);
            if (chapter != null && !talking && chapter.Prompt != "") prompt = chapter.Prompt;
            if (chapter != null && !talking && chapter.Hint != "") hud.SetHint(chapter.Hint);
            if (notesPrompt != "") prompt = prompt == "" ? notesPrompt : prompt + "   " + notesPrompt;
            RefreshGlows();
            // Portas só mandam no prompt e no E quando o prólogo não tem nada a dizer (ver DoorInteraction); conversa, depois das portas
            bool busy = talking || examine.IsOpen || (chapter != null && chapter.Blocks);
            DoorInteraction.Suppressed = busy || !string.IsNullOrEmpty(prompt);
            if (string.IsNullOrEmpty(prompt)) prompt = DoorInteraction.CurrentPrompt;
            TalkInteraction.Suppressed = busy || !string.IsNullOrEmpty(prompt);
            hud.SetPrompt(string.IsNullOrEmpty(prompt) ? TalkInteraction.CurrentPrompt : prompt);
            if (talking || Time.unscaledTime < _ignoreInputUntil || (chapter != null && chapter.Blocks)) return;

            var input = Input;
            if (input.InteractPressed || ((_flow.Step == PrologueStep.PhotoReview || _flow.NotesOpen) && EscapePressed())) _flow.Interact(near);
            else if (_flow.NotesOpen && input.ClickPressed) ClickNotes(input.PointerPosition);
            if (input.ExaminePressed)
            {
                _examineTarget = near;
                _flow.Examine(near);
            }
            Watch();
        }

        static bool EscapePressed()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
        }

        /// <summary>Condições de andamento que dependem do que o jogador faz na cena (andar, chegar na sala, virar a foto).</summary>
        void Watch()
        {
            var pos = daniel.transform.position;
            switch (_flow.Step)
            {
                case PrologueStep.WalkHint:
                    if ((pos - _stepStartPosition).sqrMagnitude > WalkedDistance * WalkedDistance) _flow.NotifyMoved();
                    break;
                case PrologueStep.GoToLiving:
                    if (pos.x > livingRoomMinX) _flow.NotifyEnteredLiving();
                    break;
                case PrologueStep.PhotoFront:
                    _backHeld = examine.BackVisible ? _backHeld + Time.unscaledDeltaTime : 0f;
                    if (_backHeld >= FlipHoldSeconds) _flow.NotifyPhotoFlipped();
                    break;
            }
        }
    }
}
