using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Bruna (figurante) no quintal: folha 64x108 igual à do Daniel, parada, com cápsula sólida (Loc01SpriteCharacter.BuildStatic).
    /// Fica ~1 m mais longe, a oeste-sudoeste da churrasqueira, de lado para ela (pose 2: direita na tela), fora da faixa da frente da grelha
    /// (x 12-14, z 3,0-3,9) e longe da linha câmera-grelha, para o sprite não sobrepor a brasa.
    /// </summary>
    public static class Loc01BrunaBuilder
    {
        public const string BrunaName = "Bruna";
        public const string SheetPath = "Assets/_Game/Art/Characters/SPR_Bruna_Casa.png";
        public static readonly Vector3 Position = new Vector3(10.2f, 0.03f, 2.2f);
        public const int Pose = 2;

        public static GameObject Build(Transform parent) =>
            Loc01SpriteCharacter.BuildStatic(parent, BrunaName, SheetPath, "M_Bruna_Casa", Position, Pose, 1);
    }
}
