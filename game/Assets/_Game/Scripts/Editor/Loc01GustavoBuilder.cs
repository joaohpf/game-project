using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Gustavo, o amigo churrasqueiro do começo do jogo: parado ao lado da churrasqueira, cuidando da grelha.
    /// Fica a oeste da grelha (x 11,0, z 3,6), fora da faixa da frente (x 12-14, z 3,0-3,9), virado para ela (pose 1: frente-direita na tela,
    /// que é a direção da grelha vista da câmera) e longe da Bruna. Folha 64x108, 8 poses, sem recolorir.
    /// </summary>
    public static class Loc01GustavoBuilder
    {
        public const string GustavoName = "Gustavo";
        public const string SheetPath = "Assets/_Game/Art/Characters/SPR_Gustavo_Casa.png";
        public static readonly Vector3 Position = new Vector3(11.0f, 0.03f, 3.6f);
        public const int Pose = 1;

        public static GameObject Build(Transform parent) =>
            Loc01SpriteCharacter.BuildStatic(parent, GustavoName, SheetPath, "M_Gustavo_Casa", Position, Pose, 2);
    }
}
