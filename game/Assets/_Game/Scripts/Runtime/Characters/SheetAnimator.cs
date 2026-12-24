using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Folhas do personagem (8 colunas = pose, 4 linhas = quadros) e o relógio dos quadros, para o Daniel e o SpriteWalker:
    /// parado roda a folha Parado no ritmo do IdleBreathing; andando roda a folha de andar no ritmo da velocidade.
    /// </summary>
    public class SheetAnimator : MonoBehaviour
    {
        [SerializeField] Renderer target;
        [SerializeField] Texture2D idleSheet;
        [SerializeField] Texture2D walkSheet;
        [SerializeField] IdleBreathing breathing;
        [SerializeField, Tooltip("Quadro em que este personagem começa o balanço, para não ficarem sincronizados.")] int startFrame;

        static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        MaterialPropertyBlock _block;
        float _clock;
        bool _started;
        int _key = -1, _pose;

        public bool IsWalking { get; private set; }
        public int Frame { get; private set; }
        public Texture2D WalkSheet => walkSheet;
        public Texture2D IdleSheet => idleSheet;

        /// <summary>Troca de roupa em jogo: parado e andando juntos.</summary>
        public void SetSheets(Texture2D idle, Texture2D walk)
        {
            idleSheet = idle;
            walkSheet = walk;
            _key = -1;
            if (target != null) Show(_pose, IsWalking, 0f, 0f);
        }

        /// <summary>Avança o relógio e mostra o quadro da pose; 'velocidade' (m/s) só vale andando.</summary>
        public void Show(int pose, bool walking, float speed, float dt)
        {
            if (target == null) return;
            _pose = pose;
            walking &= walkSheet != null;
            if (!_started || walking != IsWalking)
            {
                _clock = walking ? 0f : startFrame;
                _started = true;
            }
            IsWalking = walking;
            float rate = walking ? DanielController.WalkFps(speed) : breathing != null ? breathing.FramesPerSecond : 0f;
            _clock += rate * dt;
            Frame = (int)_clock % DanielController.WalkFrames;

            int key = (walking ? 1000 : 0) + pose * 10 + Frame;
            if (key == _key) return;
            _key = key;
            if (_block == null) _block = new MaterialPropertyBlock();
            target.GetPropertyBlock(_block);
            _block.SetTexture(BaseMap, walking ? walkSheet : idleSheet);
            _block.SetVector(BaseMapST, DanielController.WalkCellST(pose, Frame));
            target.SetPropertyBlock(_block);
        }
    }
}
