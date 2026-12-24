using Game.Characters;
using Game.Dialogue;
using UnityEditor;
using UnityEngine;
using Yarn.Unity;

namespace Game.Editor
{
    /// <summary>
    /// Quem mais está no churrasco: a Paty, o Léo, em pé na ponta da mesa do pão de forma, e a Bela, a cachorra gordinha do casal, ao
    /// lado da grelha. Os dois parados (Loc01SpriteCharacter.BuildStatic); a Bela se vira para o Daniel e dá para falar com ela.
    /// </summary>
    public static class Loc01GuestsBuilder
    {
        public const string PatyName = "Paty", LeoName = "Leo", BelaName = "Bela", BelaPrompt = "[E] Falar com a Bela";
        public const string LeoSheetPath = "Assets/_Game/Art/Characters/SPR_Leo_Casa.png";
        public const string PatySheetPath = "Assets/_Game/Art/Characters/SPR_Paty_Casa.png"; // PROVISÓRIA: arte ainda sem aprovação
        public static readonly Vector3 PatyPosition = new Vector3(9.43f, 0.03f, 1.08f);
        public const int PatyPose = 2;                       // direita na tela: o grupo
        public const string BelaSheetPath = "Assets/_Game/Art/Characters/SPR_Bela.png";
        public static readonly Vector3 LeoPosition = new Vector3(5.35f, 0.03f, -0.5f);
        public static readonly Vector3 BelaPosition = new Vector3(12.8f, 0.03f, 1.7f);
        public const int LeoPose = 1;                        // frente-direita na tela: a mesa e o pão
        public const int BelaPose = FaceVisitor.RightPose;   // de lado, olhando a churrasqueira
        public static readonly string[] BelaNodes = { "Cap00_Bela_1", "Cap00_Bela_2", "Cap00_Bela_3" };
        // medidas de cachorra: baixa, e a sombra comprida no sentido do perfil
        public const float BelaRadius = 0.3f, BelaHeight = 0.6f;
        static readonly Vector2 BelaShadow = new Vector2(0.85f, 0.42f);

        public static void Build(Transform root, DialogueRunner runner)
        {
            Loc01SpriteCharacter.BuildStatic(root, PatyName, PatySheetPath, "M_Paty_Casa", PatyPosition, PatyPose, 2);
            Loc01SpriteCharacter.BuildStatic(root, LeoName, LeoSheetPath, "M_Leo_Casa", LeoPosition, LeoPose, 3);
            var bela = Loc01SpriteCharacter.BuildStatic(root, BelaName, BelaSheetPath, "M_Bela", BelaPosition, BelaPose, 1,
                BelaRadius, BelaHeight, BelaShadow, Loc01HouseBuilder.CameraYaw);
            bela.AddComponent<FaceVisitor>();
            var so = new SerializedObject(bela.AddComponent<TalkInteraction>());
            var nodes = so.FindProperty("nodes");
            nodes.arraySize = BelaNodes.Length;
            for (int i = 0; i < BelaNodes.Length; i++) nodes.GetArrayElementAtIndex(i).stringValue = BelaNodes[i];
            so.FindProperty("prompt").stringValue = BelaPrompt;
            so.FindProperty("runner").objectReferenceValue = runner;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
