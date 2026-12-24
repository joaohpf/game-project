using Game.Locations;
using Game.Props;
using Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Prologue
{
    /// <summary>Cena 7: o quarto sem sol, guardar o móbile, desmontar o berço, fechar e passar a fita; corte para "Fim do prólogo.".</summary>
    public class BoxDirector : StageDirector
    {
        // SUPOSIÇÃO: a fita anda devagar durante as falas e termina depois delas
        public const float MoveSeconds = 0.9f, TapeWhileTalking = 0.6f, TapeSlow = 0.07f, TapeFast = 0.4f;
        public const float RestartAfter = 2f, NearRadius = 1.3f;
        public const string Title = "Fim do prólogo.", RestartPrompt = "[E] Voltar ao começo";

        [SerializeField] CribDirector cribStage;
        [SerializeField] TapedBox box;
        [SerializeField] Transform[] panelSpots;     // onde cada peça do berço encosta, na ordem das peças
        [SerializeField] Vector3 cribSpot, danielSpot, brunaSpot;
        [SerializeField] Texture2D danielIdle, danielWalk, brunaIdle, brunaWalk; // roupas normais, limpas
        [SerializeField] Text title, restart;

        BoxFlow _flow;
        float _move = -1f, _card = -1f;
        BoxStep _moving;
        Vector3[] _from;
        Quaternion[] _turnFrom;

        public BoxFlow Flow => _flow ?? (_flow = new BoxFlow(node => Say(node, n => _flow.NodeCompleted(n))));
        public TapedBox Box => box;
        public bool Busy => _move >= 0f;

        protected override bool OwnBlocks => true; // nada mais responde no último quadro do prólogo
        protected override string OwnPrompt => _move < 0f && Near() ? Flow.Prompt : "";

        bool Near()
        {
            if (!SameFloor(cribSpot.y)) return false;
            var d = daniel.transform.position - cribSpot;
            d.y = 0f;
            return d.magnitude <= NearRadius;
        }

        public void Begin()
        {
            Started = true;
            nursery.SetState(NurseryState.Boxes);
            cribStage.ShowAssembled(cribSpot);
            Wear(daniel, danielIdle, danielWalk);
            Wear(bruna, brunaIdle, brunaWalk);
            bruna.Teleport(brunaSpot);
            bruna.SetPose(0);
            daniel.enabled = true;
            daniel.InputLocked = false;
            ShowDaniel(true);
            Place(danielSpot);
            Face(daniel, cribSpot);
            presenter.KeysOnly = false;
            follow.ClearShot();
            box.SetClosed(0f);
            box.SetTaped(0f);
            hud.SetObjective("");
            fade.FadeTo(0f);
            Flow.Begin();
        }

        void Update()
        {
            if (!Started) return;
            var input = director.Input;
            bool free = Free();
            if (_flow.Step == BoxStep.Card) { TickCard(input); return; }
            if (_move >= 0f) { TickMove(); return; }
            if (_flow.Step == BoxStep.Talk) { TickTape(); return; }
            if (free && input.InteractPressed && Near()) Act();
        }

        void Act()
        {
            _moving = _flow.Step;
            _move = 0f;
            var moved = _moving == BoxStep.StoreMobile ? new[] { cribStage.Mobile.transform } : null;
            if (_moving == BoxStep.Dismantle)
            {
                moved = new Transform[panelSpots.Length];
                for (int i = 0; i < moved.Length; i++) moved[i] = cribStage.Piece(i);
                cribStage.Crib.GetComponent<Collider>().enabled = false;
            }
            _from = moved == null ? null : System.Array.ConvertAll(moved, t => t.position);
            _turnFrom = moved == null ? null : System.Array.ConvertAll(moved, t => t.rotation);
            if (_moving == BoxStep.CloseBox) daniel.InputLocked = true; // na última fala ele não anda: fica virado para a caixa
            _flow.Interact(); // na última ação começam as falas
        }

        void TickMove()
        {
            _move += Time.deltaTime / MoveSeconds;
            float t = Mathf.SmoothStep(0f, 1f, _move);
            if (_moving == BoxStep.StoreMobile)
            {
                var m = cribStage.Mobile.transform;
                var into = box.transform.position + Vector3.up * 0.15f;
                m.position = Vector3.Lerp(_from[0], into, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.5f;
                m.localScale = Vector3.one * Mathf.Lerp(1f, 0.25f, t);
                if (_move >= 1f) m.gameObject.SetActive(false);
            }
            else if (_moving == BoxStep.Dismantle)
                for (int i = 0; i < panelSpots.Length; i++)
                    cribStage.Piece(i).SetPositionAndRotation(Vector3.Lerp(_from[i], panelSpots[i].position, t), Quaternion.Slerp(_turnFrom[i], panelSpots[i].rotation, t));
            else box.SetClosed(t);
            if (_move >= 1f) _move = -1f;
        }

        /// <summary>A fita avança devagar durante as falas e termina depois delas; ele não responde.</summary>
        void TickTape()
        {
            float to = _flow.Talked ? 1f : TapeWhileTalking;
            box.SetTaped(Mathf.MoveTowards(box.Taped, to, (_flow.Talked ? TapeFast : TapeSlow) * Time.deltaTime));
            Face(daniel, box.transform.position);
            if (box.Taped < 1f) return;
            _flow.TapeDone();
            fade.FadeTo(1f); // corte seco
            fade.Step(ScreenFade.Seconds);
            title.gameObject.SetActive(true);
            daniel.InputLocked = true;
            _card = 0f;
        }

        void TickCard(IPrologueInput input)
        {
            _card += Time.deltaTime;
            if (_card < RestartAfter) return;
            restart.gameObject.SetActive(true);
            if (input.InteractPressed) Restart();
        }

        // SUPOSIÇÃO: até existir menu e capítulo 1, "voltar ao começo" recarrega a cena
        void Restart()
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(gameObject.scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(gameObject.scene.name);
#endif
            enabled = false;
        }
    }
}
