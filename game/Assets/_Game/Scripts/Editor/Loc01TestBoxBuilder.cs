using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Caixinha aberta com o teste de gravidez dentro (cena 4): bandeja com quatro bordas, tampa caída para trás e o teste com
    /// tampinha azul, visor e as duas riscas. A frente é -Z local (ExamineView).
    /// </summary>
    public static class Loc01TestBoxBuilder
    {
        public const string BoxName = "CaixinhaTeste", StickName = "Teste";
        const float Width = 0.2f, Depth = 0.09f, Height = 0.03f, Wall = 0.005f, Chamfer = 0.0025f;

        public static Transform Build(Transform parent, Vector3 worldPosition)
        {
            var root = new GameObject(BoxName).transform;
            var card = Loc01Materials.Plain("M_Loc01_CaixaTeste", new Color(0.93f, 0.62f, 0.68f), 0.25f);
            var lining = Loc01Materials.Plain("M_Loc01_CaixaTesteForro", new Color(0.97f, 0.93f, 0.9f), 0.05f);
            var plastic = Loc01Materials.Plain("M_Loc01_TesteCorpo", new Color(0.95f, 0.96f, 0.97f), 0.6f);
            var cap = Loc01Materials.Plain("M_Loc01_TesteTampa", new Color(0.2f, 0.45f, 0.8f), 0.6f);
            var window = Loc01Materials.Plain("M_Loc01_TesteVisor", new Color(0.86f, 0.9f, 0.92f), 0.85f);
            var line = Loc01Materials.Plain("M_Loc01_TesteRisca", new Color(0.82f, 0.12f, 0.36f), 0.2f);

            void Part(Transform group, string name, Vector3 at, Vector3 size, Material mat, float chamfer = Chamfer)
            {
                var go = Loc01Util.Box(name, group, at, size, mat, false, false);
                if (chamfer > 0f) Loc01Bevel.Apply(go, chamfer);
            }

            Part(root, "Fundo", new Vector3(0f, Wall / 2f, 0f), new Vector3(Width, Wall, Depth), card);
            foreach (float z in new[] { -1f, 1f })
                Part(root, "BordaLonga", new Vector3(0f, Height / 2f, z * (Depth - Wall) / 2f), new Vector3(Width, Height, Wall), card);
            foreach (float x in new[] { -1f, 1f })
                Part(root, "BordaCurta", new Vector3(x * (Width - Wall) / 2f, Height / 2f, 0f), new Vector3(Wall, Height, Depth - Wall * 2f), card);
            Part(root, "Forro", new Vector3(0f, Wall + 0.004f, 0f), new Vector3(Width - Wall * 2f, 0.008f, Depth - Wall * 2f), lining);

            var lid = Loc01Util.Group("Tampa", root);
            lid.localPosition = new Vector3(0f, Height, Depth / 2f);
            lid.localRotation = Quaternion.Euler(-105f, 0f, 0f); // aberta, caída um pouco para trás
            Part(lid, "TampaPlaca", new Vector3(0f, 0f, -Depth / 2f), new Vector3(Width, Wall, Depth), card);
            Part(lid, "TampaForro", new Vector3(0f, -Wall * 0.7f, -Depth / 2f), new Vector3(Width - 0.02f, Wall * 0.5f, Depth - 0.02f), lining, 0f);

            var stick = Loc01Util.Group(StickName, root);
            stick.localPosition = new Vector3(0f, Wall + 0.015f, 0f);
            Part(stick, "Corpo", new Vector3(-0.012f, 0f, 0f), new Vector3(0.12f, 0.014f, 0.03f), plastic, 0.005f);
            Part(stick, "Tampinha", new Vector3(0.067f, 0f, 0f), new Vector3(0.038f, 0.017f, 0.034f), cap, 0.006f);
            Part(stick, "Visor", new Vector3(-0.008f, 0.0072f, 0f), new Vector3(0.036f, 0.0016f, 0.017f), window, 0f);
            foreach (float x in new[] { -0.016f, 0f })
                Part(stick, "Risca", new Vector3(x, 0.0082f, 0f), new Vector3(0.004f, 0.0008f, 0.015f), line, 0f);

            root.SetParent(parent, false);
            root.position = worldPosition;
            var s = parent.lossyScale;
            root.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            return root;
        }
    }
}
