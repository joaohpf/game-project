using System;
using Game.Characters;
using UnityEngine;
using Yarn.Unity;

namespace Game.Prologue
{
    /// <summary>Roupas, a Bruna sentada, o pincel no nariz, a tinta jogada, o beijo e os comandos Yarn da cena 6.</summary>
    public partial class PaintDirector
    {
        public const float SitDrop = 0.4f;          // SUPOSIÇÃO: sem folha de sentada: o desenho desce e a caixa na frente cobre as pernas
        public const float SmudgeDistance = 0.7f, KissDistance = 0.62f; // em 0,62 m os perfis se encostam (18 px de rosto cada)
        public const float SplashSeconds = 0.6f, KissCameraDistance = 3.4f;

        [SerializeField] Texture2D danielIdle, danielWalk, noseIdle, noseWalk, brunaIdle, brunaWalk;
        [SerializeField] GameObject brush;          // pincel da Bruna
        [SerializeField] GameObject floorRoller;    // o rolo caído, pingando
        [SerializeField] ParticleSystem splash;

        static readonly string[] CommandNames = { "parar_rolo", "voltar_rolo", "pincel_no_nariz" };
        float _splashAt = -1f;
        bool _moving, _rising;

        /// <summary>Ninguém a caminho e nada voando: a próxima fala pode começar.</summary>
        protected override bool Settled => !_moving && _splashAt < 0f;
        public bool BrunaSitting { get; private set; }

        void Awake()
        {
            // lambdas de propósito: ver PrologueDirector.RegisterCommands
            runner.AddCommandHandler("parar_rolo", (Action)(() => _rollerStopped = true));
            runner.AddCommandHandler("voltar_rolo", (Action)(() => _rollerStopped = false));
            runner.AddCommandHandler("pincel_no_nariz", (Action)(() => Wear(daniel, noseIdle, noseWalk)));
        }

        void OnDestroy()
        {
            if (runner == null) return;
            foreach (var name in CommandNames) runner.RemoveCommandHandler(name);
        }

        void Dress() => Wear(daniel, danielIdle, danielWalk);

        void SitDown()
        {
            BrunaSitting = true;
            bruna.Teleport(brunaSeat.position);
            bruna.GetComponent<Collider>().enabled = false;
            bruna.SetPose(1);
            Sink(SitDrop);
        }

        void Sink(float drop)
        {
            var sprite = bruna.transform.Find("Sprite");
            var at = sprite.localPosition;
            at.y = sprite.localScale.y / 2f - drop;
            sprite.localPosition = at;
        }

        /// <summary>Ao levantar: um passo para trás, vai por trás e só então chega, sem passar pela caixa que está na frente.</summary>
        public static Vector3[] RisePath(Vector3 seat, Vector3 to)
        {
            var back = seat + new Vector3(0.2f, 0f, 0.45f);
            return new[] { back, new Vector3(to.x, to.y, back.z), to };
        }

        /// <summary>Vai até 'distance' do Daniel, pelo lado da tela em que ela já está.</summary>
        void Approach(float distance)
        {
            CameraGroundAxes.Get(out _, out var right);
            var from = daniel.transform.position;
            float side = Vector3.Dot(bruna.transform.position - from, right) < 0f ? -1f : 1f;
            var to = from + right * (side * distance);
            to.y = brunaSeat.position.y;
            if (_rising) bruna.WalkTo(RisePath(brunaSeat.position, to));
            else bruna.WalkTo(to);
            _rising = false;
            _moving = true;
        }

        void OnStepChanged(PaintStep step)
        {
            Grace();
            switch (step)
            {
                case PaintStep.Smudge:
                    Unframe();
                    _unframeAt = -1f;
                    daniel.InputLocked = true;
                    BrunaSitting = false;
                    _rising = true;
                    Sink(0f);
                    brush.SetActive(true);
                    Approach(SmudgeDistance);
                    break;
                case PaintStep.Throw: brush.SetActive(false); break;
                case PaintStep.Kiss:
                    Approach(KissDistance);
                    floorRoller.SetActive(true); // o rolo cai e pinga; ninguém liga
                    break;
                case PaintStep.Done:
                    follow.ClearShot();
                    daniel.InputLocked = false;
                    floorRoller.SetActive(false);
                    ((CribDirector)next).Begin();
                    break;
            }
        }

        void Throw()
        {
            _splashAt = Time.time + SplashSeconds; // antes do Click: a fala dele espera o respingo
            _flow.Click();
            var from = daniel.transform.position + Vector3.up * 1.1f;
            var to = bruna.transform.position + Vector3.up * 1.05f;
            var emit = new ParticleSystem.EmitParams { applyShapeToPosition = false };
            var random = new System.Random(7);
            float Spread() => (float)random.NextDouble() - 0.5f;
            const float flight = 0.3f;
            for (int i = 0; i < 45; i++)
            {
                emit.position = from;
                emit.velocity = (to - from) / flight + new Vector3(Spread(), Spread() + 0.8f, Spread()) * 1.2f;
                emit.startLifetime = flight + Spread() * 0.15f;
                splash.Emit(emit, 1);
            }
        }

        void TickFinale()
        {
            if (_moving && !bruna.IsWalking)
            {
                _moving = false;
                var at = daniel.transform.position;
                daniel.FacePose(SpriteWalker.PoseToward(at, bruna.transform.position));
                bruna.SetPose(SpriteWalker.PoseToward(bruna.transform.position, at));
                if (_flow.Step == PaintStep.Kiss)
                {
                    CloseShot();
                    _flow.Together();
                }
            }
            if (_splashAt >= 0f && Time.time >= _splashAt - SplashSeconds / 2f) Wear(bruna, brunaIdle, brunaWalk);
            if (_splashAt >= 0f && Time.time >= _splashAt) _splashAt = -1f;
        }

        /// <summary>Câmera próxima e calma nos dois.</summary>
        void CloseShot()
        {
            var rotation = follow.transform.rotation;
            var middle = (daniel.transform.position + bruna.transform.position) / 2f + Vector3.up * 1.05f;
            follow.SetShot(middle - rotation * Vector3.forward * KissCameraDistance, rotation);
        }
    }
}
