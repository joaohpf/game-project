using System.Collections.Generic;
using Game.Characters;
using Game.Props;
using UnityEngine;

namespace Game.Prologue
{
    /// <summary>Empurrar o berço (MEC-21) e a Bruna encostando no Daniel.</summary>
    public partial class CribDirector
    {
        // SUPOSIÇÃO: o berço gira para o comprido ao chegar na parede
        public const float SettleSeconds = 0.6f, LeanDistance = 0.45f;

        [SerializeField] Vector3 windowGoal, wallGoal;
        [SerializeField] float windowRadius, wallRadius;
        [SerializeField] Rect room;                 // cômodo por dentro, visto de cima (x, z)
        [SerializeField] Rect[] furniture;          // o que mais há no chão
        [SerializeField] Vector2 cribHalf;          // meia largura e meia profundidade, sem giro

        readonly List<Rect> _obstacles = new List<Rect>();
        bool _grabbed;
        float _settle = -1f;
        Vector3 _settleFrom, _settleTo;
        Quaternion _turnFrom, _turnTo;

        public bool Grabbed => _grabbed;
        public Vector3 WindowGoal => windowGoal;
        public Vector3 WallGoal => wallGoal;
        public float WindowRadius => windowRadius;
        public float WallRadius => wallRadius;
        public Rect Room => room;
        public Rect[] Furniture => furniture;
        public Vector2 CribHalf => cribHalf;
        public Vector3 BrunaSpot => brunaSpot;
        public Vector2 Half => Mathf.Abs(Mathf.Sin(crib.eulerAngles.y * Mathf.Deg2Rad)) > 0.7f ? new Vector2(cribHalf.y, cribHalf.x) : cribHalf;

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);

        List<Rect> Obstacles()
        {
            _obstacles.Clear();
            _obstacles.AddRange(furniture);
            _obstacles.Add(CribPush.Footprint(Flat(bruna.transform.position), Vector2.one * 0.2f));
            return _obstacles;
        }

        string PushPrompt => (Flow.Step == CribStep.ToWindow || Flow.Step == CribStep.ToWall) && !_grabbed && _settle < 0f && NearCrib() ? "[E, segurar] Agarrar" : "";

        void TickPush(IPrologueInput input, bool free)
        {
            if (_settle >= 0f) return;
            var goal = _flow.Step == CribStep.ToWindow ? windowGoal : wallGoal;
            bruna.SetPose(SpriteWalker.PoseToward(bruna.transform.position, goal)); // ela olha para o lugar certo
            if (!_grabbed)
            {
                if (!free || !input.InteractPressed || !NearCrib()) return;
                if (!CribPush.Grab(room, Obstacles(), Flat(crib.position), Half, Flat(daniel.transform.position), out var spot)) return;
                Place(new Vector3(spot.x, daniel.transform.position.y, spot.y));
                SetGrab(true);
                Face(daniel, crib.position);
                return;
            }
            if (!input.InteractHeld) { SetGrab(false); return; }
            CameraGroundAxes.Get(out var forward, out var right);
            var move = Vector2.ClampMagnitude(input.Move, 1f);
            var wanted = Flat(right * move.x + forward * move.y) * (CribPush.Speed * Time.deltaTime);
            var moved = CribPush.Move(room, Obstacles(), Flat(crib.position), Half, Flat(daniel.transform.position), wanted);
            var step = new Vector3(moved.x, 0f, moved.y);
            crib.position += step;
            Place(daniel.transform.position + step);
            daniel.Animate(CribPush.Speed, moved != Vector2.zero, SpriteWalker.PoseToward(daniel.transform.position, crib.position), Time.deltaTime);
            float radius = _flow.Step == CribStep.ToWindow ? windowRadius : wallRadius;
            if ((Flat(crib.position) - Flat(goal)).magnitude <= radius) Settle(goal);
        }

        void SetGrab(bool on)
        {
            _grabbed = on;
            daniel.InputLocked = on;
            daniel.enabled = !on; // quem anima e move é o empurrão
            crib.GetComponent<Collider>().enabled = !on;
            if (!on) daniel.FacePose(daniel.CurrentPose);
        }

        /// <summary>Ajeita o berço no lugar, suavemente; na parede que se vê da porta ele fica de comprido.</summary>
        void Settle(Vector3 goal)
        {
            SetGrab(false);
            _settle = 0f;
            _settleFrom = crib.position;
            _settleTo = new Vector3(goal.x, crib.position.y, goal.z);
            _turnFrom = crib.rotation;
            _turnTo = Quaternion.Euler(0f, _flow.Step == CribStep.ToWall ? 90f : 0f, 0f);
        }

        void TickSettle()
        {
            if (_settle < 0f) return;
            _settle += Time.deltaTime / SettleSeconds;
            float t = Mathf.SmoothStep(0f, 1f, _settle);
            crib.SetPositionAndRotation(Vector3.Lerp(_settleFrom, _settleTo, t), Quaternion.Slerp(_turnFrom, _turnTo, t));
            if (_settle < 1f) return;
            _settle = -1f;
            MakeWay();
            _flow.Arrived();
        }

        /// <summary>Se o berço parou em cima de onde o Daniel está, ele dá um passo para o lado livre.</summary>
        void MakeWay()
        {
            var p = Flat(daniel.transform.position);
            var footprint = CribPush.Footprint(Flat(crib.position), Half);
            if (CribPush.Gap(footprint, p) >= CribPush.Radius) return;
            var obstacles = Obstacles();
            obstacles.Add(footprint);
            for (float r = 0.1f; r < 2f; r += 0.1f)
                for (int a = 0; a < 16; a++)
                {
                    var spot = p + new Vector2(Mathf.Cos(a * Mathf.PI / 8f), Mathf.Sin(a * Mathf.PI / 8f)) * r;
                    if (!CribPush.PersonFits(room, obstacles, spot)) continue;
                    Place(new Vector3(spot.x, daniel.transform.position.y, spot.y));
                    return;
                }
        }

        /// <summary>A Bruna encosta nele, os dois olhando o berço.</summary>
        void Lean()
        {
            CameraGroundAxes.Get(out _, out var right);
            var at = daniel.transform.position;
            float side = Vector3.Dot(bruna.transform.position - at, right) < 0f ? -1f : 1f;
            bruna.WalkTo(at + right * (side * LeanDistance));
            _leaning = true;
        }

        bool _leaning;

        void LateUpdate()
        {
            if (!_leaning || bruna.IsWalking) return;
            _leaning = false;
            Face(daniel, crib.position);
            Face(bruna, crib.position);
        }

        protected override bool Settled => !_leaning;
    }
}
