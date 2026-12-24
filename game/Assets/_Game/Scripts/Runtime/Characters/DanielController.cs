using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Characters
{
    /// <summary>
    /// Daniel andando: Input System (Move/Sprint), CharacterController, movimento relativo à câmera
    /// e pose de 8 direções. Velocidades e aceleração copiadas do chr_daniel.gd do Godot.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class DanielController : MonoBehaviour
    {
        public const float WalkSpeed = 3.2f;
        public const float RunSpeed = 5.6f;
        public const float Acceleration = 22f;
        public const float Gravity = 20f;
        public const int PoseCount = 8;

        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference sprintAction;
        [SerializeField] SheetAnimator animator; // folhas parada e de andar, 64x108 por quadro

        CharacterController _controller;
        Vector3 _horizontalVelocity;
        float _verticalVelocity;
        int _pose;

        public const int WalkFrames = 4;
        public const float WalkSheetHeight = 108f * WalkFrames;
        public const float FpsPerSpeed = 2.5f;  // 3,2 m/s andando = 8 quadros por segundo
        public const float MaxWalkFps = 12f;

        /// <summary>Trava o andar (falas e cenas do prólogo). A gravidade continua valendo.</summary>
        public bool InputLocked { get; set; }

        Vector3? _goal; // passos dados pela cena (ver StepTo)

        public bool IsStepping => _goal != null;

        /// <summary>Passos curtos encenados até o ponto, no plano do chão e sem colisão, com a animação de andar.</summary>
        public void StepTo(Vector3 point) => _goal = point;

        void Step(float dt)
        {
            var from = transform.position;
            var to = new Vector3(_goal.Value.x, from.y, _goal.Value.z);
            var next = Vector3.MoveTowards(from, to, WalkSpeed * dt);
            _controller.enabled = false;
            transform.position = next;
            _controller.enabled = true;
            _horizontalVelocity = Vector3.zero;
            bool arrived = (next - to).sqrMagnitude < 1e-4f;
            Animate(arrived ? 0f : WalkSpeed, !arrived, arrived ? _pose : SpriteWalker.PoseToward(from, to), dt);
            if (arrived) _goal = null;
        }

        /// <summary>Vira o sprite parado para a pose pedida (0 a 7), sem andar.</summary>
        public void FacePose(int pose) => Animate(0f, false, pose, 0f);

        public bool IsWalkAnimating => animator != null && animator.IsWalking;
        public int Frame => animator != null ? animator.Frame : 0; // quadro mostrado, parado ou andando
        public int WalkFrame => IsWalkAnimating ? Frame : 0;
        public int CurrentPose => _pose;
        public Texture2D WalkSheet => animator != null ? animator.WalkSheet : null;

        /// <summary>
        /// Pose (0 a 7) para uma direção na tela (x direita, y cima).
        /// 0 frente, 1 frente-direita, 2 direita, 3 costas-direita, 4 costas, 5 costas-esquerda, 6 esquerda, 7 frente-esquerda.
        /// </summary>
        public static int PoseForDirection(Vector2 screenDirection)
        {
            float step = Mathf.PI * 2f / PoseCount;
            int index = Mathf.RoundToInt(Mathf.Atan2(screenDirection.x, -screenDirection.y) / step);
            return ((index % PoseCount) + PoseCount) % PoseCount;
        }

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        void OnEnable()
        {
            if (moveAction != null) moveAction.action.Enable();
            if (sprintAction != null) sprintAction.action.Enable();
        }

        void OnDisable()
        {
            if (moveAction != null) moveAction.action.Disable();
            if (sprintAction != null) sprintAction.action.Disable();
        }

        void Update()
        {
            if (_goal != null) { Step(Time.deltaTime); return; }
            Vector2 input = moveAction != null && !InputLocked ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            input = Vector2.ClampMagnitude(input, 1f);
            bool running = sprintAction != null && sprintAction.action.IsPressed() && !InputLocked;
            float speed = running ? RunSpeed : WalkSpeed;

            // Relativo à câmera: "para cima" na tela = para longe da câmera, no plano do chão
            CameraGroundAxes.Get(out var forward, out var right);
            Vector3 wanted = (right * input.x + forward * input.y) * speed;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, wanted, Acceleration * Time.deltaTime);

            // No chão, empurra para baixo proporcional à velocidade: gruda na rampa ao descer a escada (sem quicar)
            _verticalVelocity = _controller.isGrounded ? GroundStick(_horizontalVelocity.magnitude) : _verticalVelocity - Gravity * Time.deltaTime;
            _controller.Move((_horizontalVelocity + Vector3.up * _verticalVelocity) * Time.deltaTime);

            bool hasInput = input.sqrMagnitude > 0.01f;
            Animate(_horizontalVelocity.magnitude, hasInput && _horizontalVelocity.sqrMagnitude > 0.01f, hasInput ? PoseForDirection(input) : _pose, Time.deltaTime);
        }

        /// <summary>Quadros por segundo do ciclo de andar: 2,5 x velocidade horizontal, no máximo 12 (correndo).</summary>
        public static float WalkFps(float horizontalSpeed) => Mathf.Min(MaxWalkFps, FpsPerSpeed * horizontalSpeed);

        /// <summary>Mostra o quadro da pose (coluna = direção): andando = folha de andar; parado = balanço da folha parada.</summary>
        public void Animate(float horizontalSpeed, bool moving, int pose, float deltaTime)
        {
            _pose = pose;
            if (animator != null) animator.Show(pose, moving, horizontalSpeed, deltaTime);
        }

        /// <summary>Recorte da célula (coluna = direção, linha 0 = topo da folha) na folha de andar 512x432, com folga de 0,02 px nos dois eixos.</summary>
        public static Vector4 WalkCellST(int pose, int frame)
        {
            const float sheetWidth = 64f * PoseCount, inset = 0.02f;
            float y0 = WalkSheetHeight - (frame + 1) * 108f; // linha 0 fica no topo (v maior)
            return new Vector4((64f - 2f * inset) / sheetWidth, (108f - 2f * inset) / WalkSheetHeight, (pose * 64f + inset) / sheetWidth, (y0 + inset) / WalkSheetHeight);
        }

        /// <summary>Velocidade vertical no chão (negativa): no mínimo -0,5 e cresce com a velocidade horizontal.</summary>
        public static float GroundStick(float horizontalSpeed) => -Mathf.Max(0.5f, horizontalSpeed * 1f);

        /// <summary>Recorta a célula da folha (8 quadros em linha), com folga mínima para não sangrar a vizinha.</summary>
        public static Vector4 CellST(int pose)
        {
            const float sheetWidth = 64f * PoseCount;
            const float inset = 0.02f; // em pixels
            return new Vector4((64f - 2f * inset) / sheetWidth, 1f, (pose * 64f + inset) / sheetWidth, 0f);
        }
    }
}
