using System;
using Game.Characters;
using Game.Props;
using Game.UI;
using UnityEngine;

namespace Game.Prologue
{
    /// <summary>
    /// Berço (cena 6, segunda metade): as peças seguindo o mouse, o parafuso, a grade que cai, o móbile e a tela preta. O empurrar
    /// está em CribDirector.Push.cs; as contas, em CribFlow, ScrewTurn e CribPush.
    /// </summary>
    public partial class CribDirector : StageDirector
    {
        // SUPOSIÇÃO: enquadramento fixo até montar tudo, sem "voltar"; o Daniel não aparece nele
        public const float FrameRadius = 1.3f, SnapRadius = 0.15f, FallSeconds = 0.6f;
        public const float SpinSeconds = 3.5f, SilenceSeconds = 3f, SpinSpeed = 28f;

        [SerializeField] Transform crib;            // o berço (raiz), com o colisor
        [SerializeField] Transform[] pieces;        // na ordem em que são montadas
        [SerializeField] Vector3[] assembled;       // lugar de cada peça dentro do berço
        [SerializeField] Vector3[] loosePosition;   // onde começa, no chão
        [SerializeField] Vector3[] looseEuler;
        [SerializeField] Transform[] screws;        // parafuso de cada peça (nulo no colchão)
        [SerializeField] GameObject leftover;       // o parafuso que sobra
        [SerializeField] Spin mobile;
        [SerializeField] Vector3 assemblySpot, brunaSpot;

        CribFlow _flow;
        readonly ScrewTurn _turn = new ScrewTurn();
        float _fall = -1f, _night = -1f, _frameAt;
        bool _framed, _cameFromOutside;

        public CribFlow Flow => _flow ?? (_flow = CreateFlow());
        public Transform Crib => crib;
        public Transform Piece(int i) => pieces[i];
        public Vector3 Target(int i) => crib.TransformPoint(assembled[i]);
        public bool Framing => _framed;
        public float ScrewProgress => _turn.Progress;
        public GameObject Leftover => leftover;
        public Spin Mobile => mobile;

        protected override bool OwnBlocks => _framed || _fall >= 0f || _grabbed || _night >= 0f || Flow.Step == CribStep.MobileTalk;
        protected override string OwnHint => Flow.Hint;
        protected override string OwnObjective => HudTextView.Mission(Flow.Mission);

        protected override string OwnPrompt
        {
            get
            {
                if (Flow.Step == CribStep.Assemble) return _framed && !_flow.Holding && !_flow.Snapped ? "[E] Pegar a peça" : "";
                if (Flow.Step == CribStep.Hang) return NearCrib() ? "[E] Pendurar" : "";
                return PushPrompt;
            }
        }

        CribFlow CreateFlow()
        {
            var flow = new CribFlow(node => Say(node, n => _flow.NodeCompleted(n)));
            flow.StepChanged += OnStepChanged;
            flow.RailFell += () => _fall = 0f;
            flow.PartPlaced += i => _turn.Reset();
            return flow;
        }

        /// <summary>Menu "cena 7": pula o berço.</summary>
        public void SkipToBoxes()
        {
            Started = true;
            ((BoxDirector)next).Begin();
        }

        void Awake() => runner.AddCommandHandler("encostar", (Action)(() => Lean())); // lambda de propósito: ver PrologueDirector.RegisterCommands

        void OnDestroy()
        {
            if (runner != null) runner.RemoveCommandHandler("encostar");
        }

        /// <summary>Começa com as peças soltas no chão.</summary>
        public void Begin()
        {
            Started = true;
            nursery.SetState(Locations.NurseryState.Crib);
            crib.gameObject.SetActive(true);
            crib.SetPositionAndRotation(assemblySpot, Quaternion.identity);
            crib.GetComponent<Collider>().enabled = false;
            for (int i = 0; i < pieces.Length; i++) pieces[i].SetPositionAndRotation(loosePosition[i], Quaternion.Euler(looseEuler[i]));
            mobile.gameObject.SetActive(false);
            bruna.GetComponent<Collider>().enabled = false;
            bruna.WalkTo(brunaSpot);
            _turn.Reset();
            _frameAt = Time.time + 1f; // um respiro depois do beijo
            Flow.Begin();
        }

        /// <summary>O berço já montado num lugar, com o móbile (cena 7 e o menu).</summary>
        public void ShowAssembled(Vector3 at)
        {
            crib.gameObject.SetActive(true);
            crib.SetPositionAndRotation(at, Quaternion.Euler(0f, 90f, 0f));
            crib.GetComponent<Collider>().enabled = true;
            for (int i = 0; i < pieces.Length; i++) Seat(i);
            mobile.gameObject.SetActive(true);
            mobile.transform.localScale = Vector3.one;
            mobile.Speed = 0f;
            leftover.SetActive(false);
        }

        void OnStepChanged(CribStep step)
        {
            Grace();
            hud.SetObjective(OwnObjective);
            switch (step)
            {
                case CribStep.ToWindow:
                    Unframe();
                    for (int i = 0; i < pieces.Length; i++) Seat(i);
                    leftover.SetActive(true);
                    crib.GetComponent<Collider>().enabled = true;
                    break;
                case CribStep.Hang: bruna.SetPose(SpriteWalker.PoseToward(bruna.transform.position, crib.position)); break;
                case CribStep.MobileTalk:
                    mobile.gameObject.SetActive(true);
                    mobile.Speed = SpinSpeed;
                    break;
                case CribStep.Done:
                    CloseShot();
                    _night = 0f;
                    break;
            }
        }

        void Seat(int i) => pieces[i].SetPositionAndRotation(Target(i), crib.rotation);

        bool NearCrib() => SameFloor(crib.position.y) && CribPush.Gap(CribPush.Footprint(Flat(crib.position), Half), Flat(daniel.transform.position)) <= CribPush.Reach + 0.15f;

        void Frame()
        {
            _framed = true;
            daniel.InputLocked = true;
            ShowDaniel(false);
            var rotation = Quaternion.Euler(48f, follow.transform.eulerAngles.y, 0f);
            follow.SetShot(assemblySpot + Vector3.up * 0.2f - rotation * Vector3.forward * 3.4f, rotation);
            _flow.Framed();
        }

        void Unframe()
        {
            if (!_framed) return;
            _framed = false;
            presenter.KeysOnly = false;
            daniel.InputLocked = false;
            ShowDaniel(true);
            follow.ClearShot();
        }

        /// <summary>Câmera próxima no móbile girando.</summary>
        void CloseShot()
        {
            var rotation = Quaternion.Euler(8f, follow.transform.eulerAngles.y, 0f);
            follow.SetShot(mobile.Turning.position - rotation * Vector3.forward * 2f, rotation);
            daniel.InputLocked = true;
        }

        void Update()
        {
            if (!Started || next.Started) return;
            var input = director.Input;
            bool free = Free();
            presenter.KeysOnly = _framed;
            switch (_flow.Step)
            {
                case CribStep.Assemble: TickAssemble(input, free); break;
                case CribStep.Falling: TickFall(); break;
                case CribStep.ToWindow:
                case CribStep.ToWall: TickPush(input, free); break;
                case CribStep.Hang: if (free && input.InteractPressed && NearCrib()) _flow.Hang(); break;
                case CribStep.Done: TickNight(); break;
            }
            TickSettle();
        }

        void TickAssemble(IPrologueInput input, bool free)
        {
            var at = daniel.transform.position - assemblySpot;
            at.y = 0f;
            if (!_framed)
            {
                if (Time.time >= _frameAt && SameFloor(assemblySpot.y) && at.magnitude <= FrameRadius) Frame();
                return;
            }
            int i = _flow.Part;
            if (_flow.Holding) Carry(input, i);
            else if (_flow.Snapped) Screw(input, i);
            else if (free && input.InteractPressed && _flow.Pick())
            {
                pieces[i].rotation = crib.rotation;
                _cameFromOutside = false;
            }
        }

        /// <summary>A peça anda num plano na altura do lugar dela; perto, gruda.</summary>
        void Carry(IPrologueInput input, int i)
        {
            var target = Target(i);
            var ray = follow.GetComponent<Camera>().ScreenPointToRay(input.PointerPosition);
            if (!new Plane(Vector3.up, target).Raycast(ray, out float d)) return;
            var p = ray.GetPoint(d);
            pieces[i].position = p;
            if ((p - target).sqrMagnitude > SnapRadius * SnapRadius) { _cameFromOutside = true; return; }
            if (!_cameFromOutside) return; // o mouse já estava no lugar: só encaixa quando o jogador trouxer a peça
            Seat(i);
            _turn.Reset();
            _flow.Snap();
        }

        void Screw(IPrologueInput input, int i)
        {
            if (!input.PointerHeld) { _turn.Release(); return; }
            float before = _turn.Turned;
            _turn.Add(input.PointerDelta);
            screws[i].Rotate(0f, _turn.Turned - before, 0f, Space.Self);
            if (!_turn.Done) return;
            _turn.Reset();
            _flow.Screwed();
        }

        /// <summary>A grade da frente tomba para o chão (roteirizado).</summary>
        void TickFall()
        {
            if (_fall < 0f) return;
            _fall += Time.deltaTime / FallSeconds;
            int i = CribFlow.Parts - 1;
            float t = Mathf.Clamp01(_fall);
            t *= t;
            pieces[i].SetPositionAndRotation(Vector3.Lerp(Target(i), loosePosition[i], t), Quaternion.Slerp(crib.rotation, Quaternion.Euler(looseEuler[i]), t));
            if (_fall >= 1f) _fall = -1f;
        }

        /// <summary>O móbile gira, tela preta, silêncio; então a cena 7.</summary>
        void TickNight()
        {
            if (_night < 0f) return;
            float before = _night;
            _night += Time.deltaTime;
            if (before < SpinSeconds && _night >= SpinSeconds) fade.FadeTo(1f);
            if (_night < SpinSeconds + ScreenFade.Seconds + SilenceSeconds) return;
            _night = -1f;
            ((BoxDirector)next).Begin();
        }
    }
}
