using UnityEngine;

namespace Game.Characters
{
    /// <summary>
    /// Objeto na mão ESQUERDA do Daniel (hoje a cerveja). Um quad pixel art próprio, no mesmo tamanho de pixel do sprite do Daniel,
    /// que a cada LateUpdate vai para o pixel da mão da pose/quadro mostrado (tabela HandTable) e fica um pouco na frente do corpo.
    /// Nas poses em que a mão esquerda não aparece nos pixels da folha, a garrafa fica escondida.
    /// </summary>
    public class HeldItem : MonoBehaviour
    {
        public const float PixelSize = 0.0175f;           // igual ao do Daniel (Loc01SpriteCharacter.PixelSize)
        public const float FrameWidthPx = 64f, FrameHeightPx = 108f;
        public const float GripPxX = 5f, GripPxY = 13f;   // ponto da garrafa (em px da textura 10x22) que fica na mão: meio do corpo, gargalo para cima
        public const float TextureWidthPx = 10f, TextureHeightPx = 22f;
        public const float TowardCamera = 0.04f;          // metros à frente do sprite do Daniel (evita z-fight e fica sobre o corpo)
        public const int Frames = 5;                      // 0 = parado, 1 a 4 = quadros da folha de andar

        static readonly Vector2Int Hidden = new Vector2Int(-1, -1);

        /// <summary>
        /// Pixel da mão esquerda em cada célula 64x108 (x da esquerda, y do TOPO). Linha = pose (0 a 7), coluna = 0 parado, 1 a 4 quadros de andar.
        /// Tirada por script Python sobre SPR_Daniel_Casa.png e SPR_Daniel_Casa_Andar.png: pixels de pele (R>=200, 140<=G<200, R-B>=95) na faixa
        /// do braço (lado direito da célula nas poses 0, 1, 7; esquerdo nas 3, 4, 5; poses 2 e 3 a mão esquerda não aparece), ignorando a perna (y>84);
        /// o ponto é o centro das 8 linhas mais baixas desse bloco. Quadros em que a perna caía na faixa (y>=82) repetem o valor do parado.
        /// </summary>
        static readonly Vector2Int[][] HandTable =
        {
            new[] { new Vector2Int(49, 74), new Vector2Int(49, 76), new Vector2Int(49, 73), new Vector2Int(49, 73), new Vector2Int(49, 73) }, // 0 frente
            new[] { new Vector2Int(46, 72), new Vector2Int(46, 72), new Vector2Int(46, 71), new Vector2Int(46, 72), new Vector2Int(46, 71) }, // 1 frente-direita
            new[] { Hidden, Hidden, Hidden, Hidden, Hidden },                                                                              // 2 direita (mão esquerda longe da câmera)
            new[] { Hidden, Hidden, Hidden, Hidden, Hidden },                                                                              // 3 costas-direita (só a manga aparece)
            new[] { new Vector2Int(15, 74), new Vector2Int(15, 72), new Vector2Int(15, 73), new Vector2Int(14, 75), new Vector2Int(15, 73) }, // 4 costas
            new[] { new Vector2Int(17, 74), new Vector2Int(17, 74), new Vector2Int(17, 73), new Vector2Int(17, 74), new Vector2Int(17, 74) }, // 5 costas-esquerda
            new[] { new Vector2Int(30, 74), new Vector2Int(30, 74), new Vector2Int(30, 73), new Vector2Int(30, 74), new Vector2Int(30, 74) }, // 6 esquerda
            new[] { new Vector2Int(46, 74), new Vector2Int(46, 74), new Vector2Int(46, 73), new Vector2Int(46, 74), new Vector2Int(46, 73) }, // 7 frente-esquerda
        };

        [SerializeField] DanielController daniel;
        [SerializeField] Transform sprite;   // o quad do Daniel (referência de posição e rotação do billboard)
        [SerializeField] Renderer itemRenderer;

        bool _shown;

        public bool IsShown => _shown;
        /// <summary>Verdadeiro quando a garrafa está de fato desenhada (mostrada e com a mão visível na pose atual).</summary>
        public bool IsDrawn => itemRenderer != null && itemRenderer.enabled;

        public void Show() { _shown = true; Refresh(); }
        public void Hide() { _shown = false; Refresh(); }

        /// <summary>Pixel da mão (x, y do topo da célula) ou (-1, -1) se a mão esquerda não aparece. column: 0 parado, 1 a 4 quadro de andar + 1.</summary>
        public static Vector2Int HandPixel(int pose, bool walking, int walkFrame)
        {
            int column = walking ? 1 + Mathf.Clamp(walkFrame, 0, Frames - 2) : 0;
            return HandTable[Mathf.Clamp(pose, 0, HandTable.Length - 1)][column];
        }

        public static bool IsHandVisible(int pose, bool walking, int walkFrame) => HandPixel(pose, walking, walkFrame).x >= 0;

        /// <summary>Posição do ponto de agarre em relação ao centro do sprite do Daniel (no plano do billboard), em metros.</summary>
        public static Vector2 GripOffset(Vector2Int hand)
        {
            float x = (hand.x - FrameWidthPx / 2f) * PixelSize;
            float y = (FrameHeightPx / 2f - hand.y) * PixelSize;
            // o quad da garrafa tem o centro no meio da textura; o agarre fica abaixo/à esquerda do centro dela
            x -= (GripPxX - TextureWidthPx / 2f) * PixelSize;
            y += (GripPxY - TextureHeightPx / 2f) * PixelSize;
            return new Vector2(x, y);
        }

        void LateUpdate() => Refresh();

        void Refresh()
        {
            if (itemRenderer == null) return;
            if (daniel == null || sprite == null) { itemRenderer.enabled = _shown; return; }
            var hand = HandPixel(daniel.CurrentPose, daniel.IsWalkAnimating, daniel.WalkFrame);
            bool visible = _shown && hand.x >= 0;
            itemRenderer.enabled = visible;
            if (!visible) return;
            var offset = GripOffset(hand);
            var t = itemRenderer.transform;
            t.rotation = sprite.rotation;
            t.position = sprite.position + sprite.rotation * new Vector3(offset.x, offset.y, -TowardCamera);
        }
    }
}
