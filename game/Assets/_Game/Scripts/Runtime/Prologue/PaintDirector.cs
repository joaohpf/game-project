using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Locations;
using Game.Props;
using Game.UI;
using UnityEngine;

namespace Game.Prologue
{
    /// <summary>
    /// Liga o PaintFlow (cena 6) à cena: abre o quartinho, troca as roupas, enquadra a parede da vez, passa o rolo com o mouse e
    /// toca as conversas sem parar a pintura. O pincel, o arremesso e o beijo estão em PaintDirector.Finale.cs.
    /// </summary>
    public partial class PaintDirector : StageDirector
    {
        public const float SpotRadius = 0.55f;
        public const float BucketPixels = 0.06f; // raio do clique no balde, em fração da altura da tela
        public const float ShotPitch = 14f;

        [SerializeField] PaintWall[] walls;
        [SerializeField] Transform bucket, rollerCursor, danielStart, brunaSeat;
        [SerializeField] Transform kissSpot; // onde os dois estão quando se começa pelo menu do berço

        PaintFlow _flow;
        readonly RollerLoad _load = new RollerLoad();
        readonly List<Renderer> _hidden = new List<Renderer>();
        PaintWall _framed;
        MaterialPropertyBlock _rollerBlock;
        Vector2? _last;
        bool _armed = true, _rollerStopped, _cursorWas;
        float _unframeAt = -1f;

        public PaintFlow Flow => _flow ?? (_flow = CreateFlow());
        public PaintWall[] Walls => walls;
        public PaintWall Framed => _framed;
        public Transform Bucket => bucket;
        public float Load => _load.Level;
        public bool RollerStopped => _rollerStopped; // o Daniel parou de pintar (fala)
        PaintWall Current => Flow.Painted < walls.Length ? walls[Flow.Painted] : null;
        protected override bool OwnBlocks => Flow.Step != PaintStep.Painting && Flow.Step != PaintStep.Done || _framed != null;
        protected override string OwnHint => Flow.Step == PaintStep.Painting ? PaintFlow.PaintHint : "";

        protected override string OwnPrompt
        {
            get
            {
                if (Flow.Step == PaintStep.Throw) return "[Clique] Jogar tinta nela";
                if (Flow.Step == PaintStep.Pull) return "[E] Puxar Bruna pra perto";
                if (Flow.Step != PaintStep.Painting) return "";
                if (_framed != null) return "[E] Voltar";                                  // SUPOSIÇÃO: saída do enquadramento
                return !_armed && NearWall() ? "[E] Pintar" : "";
            }
        }

        PaintFlow CreateFlow()
        {
            var flow = new PaintFlow(node => Say(node, n => _flow.NodeCompleted(n)));
            flow.StepChanged += OnStepChanged;
            flow.WallCompleted += OnWallCompleted;
            return flow;
        }

        /// <summary>Do preto da cena 5 (ou do menu) para o quartinho. 'scene' 66 = direto no berço, 7 = direto na cena 7.</summary>
        public void Begin(int scene = 6)
        {
            Started = true;
            if (scene == 7)
            {
                ((CribDirector)next).SkipToBoxes();
                return;
            }
            nursery.SetState(NurseryState.Painting);
            daniel.InputLocked = false;
            Dress();
            fade.FadeTo(0f);
            if (scene == 66)
            {
                foreach (var wall in walls) wall.Fill();
                Place(kissSpot.position);
                bruna.Teleport(kissSpot.position + new Vector3(-0.5f, 0f, -0.3f));
                Wear(daniel, noseIdle, noseWalk);
                Wear(bruna, brunaIdle, brunaWalk);
                ((CribDirector)next).Begin();
                return;
            }
            Place(danielStart.position);
            SitDown();
            MoveBucket();
            _armed = true;
            Flow.Begin();
            ShowMission();
        }

        protected override string OwnObjective => HudTextView.Mission(PaintFlow.Mission, Flow.Painted, PaintFlow.Walls, "paredes");

        void ShowMission() => hud.SetObjective(OwnObjective);

        void MoveBucket()
        {
            var wall = Current;
            if (wall == null) return;
            bucket.position = wall.BucketSpot.position;
        }

        bool NearWall()
        {
            var wall = Current;
            if (wall == null || !SameFloor(wall.StandSpot.position.y)) return false;
            var d = daniel.transform.position - wall.StandSpot.position;
            d.y = 0f;
            return d.sqrMagnitude <= SpotRadius * SpotRadius;
        }

        void OnWallCompleted(int index)
        {
            walls[index].Finish();
            ShowMission();
            _unframeAt = Time.time + PaintWall.FinishSeconds; // vê a parede fechar antes de sair
        }

        void Update()
        {
            if (_flow == null || _flow.Step == PaintStep.NotStarted || _flow.Step == PaintStep.Done) return; // daqui em diante é o berço
            var input = director.Input;
            presenter.KeysOnly = _framed != null;
            bool talking = Talking;
            bool free = Free();
            if (_unframeAt >= 0f && Time.time >= _unframeAt)
            {
                _unframeAt = -1f;
                Unframe();
                MoveBucket();
                _armed = true;
            }
            switch (_flow.Step)
            {
                case PaintStep.Painting: TickPainting(input, free, talking); break;
                case PaintStep.Throw: if (free && input.ClickPressed) Throw(); break;
                case PaintStep.Pull: if (free && input.InteractPressed) _flow.Interact(); break;
                default: TickFinale(); break;
            }
        }

        void TickPainting(IPrologueInput input, bool free, bool talking)
        {
            if (_unframeAt >= 0f) return;
            var wall = Current;
            if (_framed == null)
            {
                bool near = NearWall();
                if (!near) _armed = true;
                else if (_armed || (free && input.InteractPressed)) Frame(wall);
                return;
            }
            if (free && input.InteractPressed)
            {
                Unframe();
                _armed = false;
                return;
            }
            Paint(input);
            _flow.Coverage(wall.Coverage, talking);
        }

        void Paint(IPrologueInput input)
        {
            var camera = follow.GetComponent<Camera>();
            Vector2 pointer = input.PointerPosition;
            var onScreen = (Vector2)camera.WorldToScreenPoint(bucket.position + Vector3.up * 0.2f);
            bool onBucket = (pointer - onScreen).magnitude < BucketPixels * camera.pixelHeight;
            if (input.ClickPressed && onBucket) _load.Dip();
            bool hit = _framed.Hit(camera.ScreenPointToRay(pointer), out var at);
            ShowRoller(camera.ScreenPointToRay(pointer));
            if (!input.PointerHeld || !hit || onBucket || _rollerStopped) { _last = null; return; }
            if (_last.HasValue) _framed.Roll(_last.Value, at, _load);
            _last = at;
        }

        void ShowRoller(Ray ray)
        {
            var plane = new Plane(_framed.transform.forward, _framed.transform.position - _framed.transform.forward * 0.08f);
            if (plane.Raycast(ray, out float d)) rollerCursor.SetPositionAndRotation(ray.GetPoint(d), _framed.transform.rotation);
            var tint = Color.Lerp(new Color(0.55f, 0.53f, 0.5f), new Color(0.98f, 0.87f, 0.55f), _load.Level);
            if (_rollerBlock == null) _rollerBlock = new MaterialPropertyBlock(); // um só: isto roda todo quadro
            _rollerBlock.SetColor("_BaseColor", tint);
            rollerCursor.GetChild(0).GetComponent<Renderer>().SetPropertyBlock(_rollerBlock); // o rolo mostra quanta tinta ainda há
        }

        /// <summary>Plano de frente para a parede, com o que ficaria na frente dela escondido.</summary>
        void Frame(PaintWall wall)
        {
            _framed = wall;
            _last = null;
            wall.SetFramed(true);
            var camera = follow.GetComponent<Camera>();
            float tan = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float distance = Mathf.Max(wall.Size.y * 0.62f / tan, wall.Size.x * 0.62f / (tan * camera.aspect));
            var rotation = wall.transform.rotation * Quaternion.Euler(ShotPitch, 0f, 0f);
            var center = wall.PointAt(0.5f, 0.45f);
            var eye = center - rotation * Vector3.forward * distance;
            follow.SetShot(eye, rotation);
            HideInFront(wall, eye);
            daniel.InputLocked = true;
            rollerCursor.gameObject.SetActive(true);
            _cursorWas = Cursor.visible;
            Cursor.visible = false;
        }

        void HideInFront(PaintWall wall, Vector3 eye)
        {
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (r.forceRenderingOff || r.transform.IsChildOf(wall.transform) || (wall.Keep != null && r.transform.IsChildOf(wall.Keep)) || r.transform.IsChildOf(rollerCursor) || r.transform.IsChildOf(bucket)) continue;
                if (!r.transform.IsChildOf(daniel.transform) && !Covers(r.bounds, eye, wall)) continue;
                r.forceRenderingOff = true;
                _hidden.Add(r);
            }
        }

        static bool Covers(Bounds bounds, Vector3 eye, PaintWall wall)
        {
            for (int i = 0; i <= 6; i++)
                for (int j = 0; j <= 6; j++)
                {
                    var to = wall.PointAt(i / 6f, j / 6f) - eye;
                    if (bounds.IntersectRay(new Ray(eye, to.normalized), out float d) && d < to.magnitude - 0.05f) return true;
                }
            return false;
        }

        void Unframe()
        {
            if (_framed == null) return;
            _framed.SetFramed(false);
            _framed = null;
            presenter.KeysOnly = false;
            follow.ClearShot();
            foreach (var r in _hidden) if (r != null) r.forceRenderingOff = false;
            _hidden.Clear();
            daniel.InputLocked = false;
            rollerCursor.gameObject.SetActive(false);
            Cursor.visible = _cursorWas;
        }
    }
}
