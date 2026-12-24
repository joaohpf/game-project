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
        public const int Frames = 8;                      // 0 a 3 = quadros da folha parada, 4 a 7 = quadros da folha de andar

        static readonly Vector2Int Hidden = new Vector2Int(-1, -1);

        /// <summary>
        /// Pixel da mão esquerda em cada célula 64x108 (x da esquerda, y do TOPO). Linha = pose (0 a 7); colunas 0 a 3 = quadros parados
        /// (mao_daniel_parado.json, do gerador da folha: nas poses visíveis a mão desce 0, 1, 2, 1 px), 4 a 7 = quadros de andar (folha
        /// SPR_Daniel_Casa_Andar.png com os braços presos ao tronco: nas poses 0 e 4 a mão sobe 0, 1, 0, 1 px). Nas poses 2 e 3 a mão
        /// esquerda não aparece.
        /// </summary>
        static readonly Vector2Int[][] HandTable =
        {
            Row(49,74, 49,75, 49,76, 49,75,   49,74, 49,73, 49,74, 49,73), // 0 frente
            Row(46,72, 46,73, 46,74, 46,73,   46,72, 46,71, 46,72, 46,71), // 1 frente-direita
            HiddenRow(),                                                     // 2 direita (mão esquerda longe da câmera)
            HiddenRow(),                                                     // 3 costas-direita (só a manga aparece)
            Row(15,74, 15,75, 15,76, 15,75,   15,74, 15,73, 15,74, 15,73), // 4 costas
            Row(17,74, 17,75, 17,76, 17,75,   17,74, 17,73, 17,74, 17,74), // 5 costas-esquerda
            Row(30,74, 30,75, 30,76, 30,75,   30,74, 30,73, 30,74, 30,74), // 6 esquerda
            Row(46,74, 46,75, 46,76, 46,75,   46,74, 46,73, 46,74, 46,73), // 7 frente-esquerda
        };

        static Vector2Int[] Row(params int[] xy)
        {
            var row = new Vector2Int[Frames];
            for (int i = 0; i < Frames; i++) row[i] = new Vector2Int(xy[i * 2], xy[i * 2 + 1]);
            return row;
        }

        static Vector2Int[] HiddenRow()
        {
            var row = new Vector2Int[Frames];
            for (int i = 0; i < Frames; i++) row[i] = Hidden;
            return row;
        }

        [SerializeField] DanielController daniel;
        [SerializeField] Transform sprite;   // o quad do Daniel (referência de posição e rotação do billboard)
        [SerializeField] Renderer itemRenderer;

        // tamanho da textura e ponto de agarre, em px (padrão: a garrafa)
        [SerializeField] Vector2 texturePx = new Vector2(TextureWidthPx, TextureHeightPx);
        [SerializeField] Vector2 gripPx = new Vector2(GripPxX, GripPxY);

        bool _shown;

        public bool IsShown => _shown;
        /// <summary>Verdadeiro quando a garrafa está de fato desenhada (mostrada e com a mão visível na pose atual).</summary>
        public bool IsDrawn => itemRenderer != null && itemRenderer.enabled;

        public void Show() { _shown = true; Refresh(); }
        public void Hide() { _shown = false; Refresh(); }

        /// <summary>Pixel da mão (x, y do topo da célula) ou (-1, -1) se a mão esquerda não aparece. walkFrame = quadro da folha mostrada.</summary>
        public static Vector2Int HandPixel(int pose, bool walking, int walkFrame)
        {
            int column = (walking ? DanielController.WalkFrames : 0) + Mathf.Clamp(walkFrame, 0, DanielController.WalkFrames - 1);
            return HandTable[Mathf.Clamp(pose, 0, HandTable.Length - 1)][column];
        }

        public static bool IsHandVisible(int pose, bool walking, int walkFrame) => HandPixel(pose, walking, walkFrame).x >= 0;

        /// <summary>Posição do ponto de agarre em relação ao centro do sprite do Daniel (no plano do billboard), em metros.</summary>
        public static Vector2 GripOffset(Vector2Int hand) =>
            GripOffset(hand, new Vector2(TextureWidthPx, TextureHeightPx), new Vector2(GripPxX, GripPxY));

        /// <summary>O mesmo para um objeto de outro tamanho.</summary>
        public static Vector2 GripOffset(Vector2Int hand, Vector2 texture, Vector2 grip)
        {
            float x = (hand.x - FrameWidthPx / 2f) * PixelSize;
            float y = (FrameHeightPx / 2f - hand.y) * PixelSize;
            // o quad da garrafa tem o centro no meio da textura; o agarre fica abaixo/à esquerda do centro dela
            x -= (grip.x - texture.x / 2f) * PixelSize;
            y += (grip.y - texture.y / 2f) * PixelSize;
            return new Vector2(x, y);
        }

        void LateUpdate() => Refresh();

        void Refresh()
        {
            if (itemRenderer == null) return;
            if (daniel == null || sprite == null) { itemRenderer.enabled = _shown; return; }
            var hand = HandPixel(daniel.CurrentPose, daniel.IsWalkAnimating, daniel.Frame);
            bool visible = _shown && hand.x >= 0;
            itemRenderer.enabled = visible;
            if (!visible) return;
            var offset = GripOffset(hand, texturePx, gripPx);
            var t = itemRenderer.transform;
            t.rotation = sprite.rotation;
            t.position = sprite.position + sprite.rotation * new Vector3(offset.x, offset.y, -TowardCamera);
        }
    }
}
