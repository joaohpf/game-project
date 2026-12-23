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
        [SerializeField] Renderer spriteRenderer;
        [SerializeField] Texture2D walkSheet; // 8 colunas (direções) x 4 linhas (ciclo de andar), 64x108 por quadro

        CharacterController _controller;
        Vector3 _horizontalVelocity;
        float _verticalVelocity;
        int _pose;
        MaterialPropertyBlock _block;
        Texture _idleSheet;
        float _walkClock;
        int _shownKey = -1;
        static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        public const int WalkFrames = 4;
        public const float WalkSheetHeight = 108f * WalkFrames;
        public const float FpsPerSpeed = 2.5f;  // 3,2 m/s andando = 8 quadros por segundo
        public const float MaxWalkFps = 12f;

        /// <summary>Trava o andar (falas e cenas do prólogo). A gravidade continua valendo.</summary>
        public bool InputLocked { get; set; }

        /// <summary>Vira o sprite parado para a pose pedida (0 a 7), sem andar.</summary>
        public void FacePose(int pose) => Animate(0f, false, pose, 0f);

        public bool IsWalkAnimating { get; private set; }
        public int WalkFrame { get; private set; }
        public int CurrentPose => _pose;
        public Texture2D WalkSheet => walkSheet;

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
            _block = new MaterialPropertyBlock();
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
            Vector2 input = moveAction != null && !InputLocked ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            input = Vector2.ClampMagnitude(input, 1f);
            bool running = sprintAction != null && sprintAction.action.IsPressed() && !InputLocked;
            float speed = running ? RunSpeed : WalkSpeed;

            // Relativo à câmera: "para cima" na tela = para longe da câmera, no plano do chão
            var cam = Camera.main;
            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;
            if (cam != null)
            {
                forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;
            }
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

        /// <summary>
        /// Escolhe o quadro mostrado: andando = folha de andar (coluna = direção, linha = quadro do ciclo, avançando por tempo);
        /// parado = folha parada na mesma direção, direto, sem transição.
        /// </summary>
        public void Animate(float horizontalSpeed, bool moving, int pose, float deltaTime)
        {
            if (spriteRenderer == null) return;
            if (_block == null) _block = new MaterialPropertyBlock();
            if (_idleSheet == null) _idleSheet = spriteRenderer.sharedMaterial.GetTexture(BaseMap);
            _pose = pose;
            if (moving && walkSheet != null)
            {
                if (!IsWalkAnimating) _walkClock = 0f;
                IsWalkAnimating = true;
                _walkClock += WalkFps(horizontalSpeed) * deltaTime;
                WalkFrame = (int)_walkClock % WalkFrames;
            }
            else
            {
                IsWalkAnimating = false;
                WalkFrame = 0;
            }
            int key = IsWalkAnimating ? 1000 + _pose * 10 + WalkFrame : _pose;
            if (key == _shownKey) return;
            _shownKey = key;
            spriteRenderer.GetPropertyBlock(_block);
            _block.SetTexture(BaseMap, IsWalkAnimating ? walkSheet : _idleSheet);
            _block.SetVector(BaseMapST, IsWalkAnimating ? WalkCellST(_pose, WalkFrame) : CellST(_pose));
            spriteRenderer.SetPropertyBlock(_block);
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

        public static void SetPose(Renderer target, int pose, MaterialPropertyBlock block)
        {
            target.GetPropertyBlock(block);
            block.SetVector(BaseMapST, CellST(pose));
            target.SetPropertyBlock(block);
        }
    }
}
