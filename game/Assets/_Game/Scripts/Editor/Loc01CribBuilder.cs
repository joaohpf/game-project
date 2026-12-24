using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// O berço em cinco peças (cabeceira, pé, grade de trás, colchão e grade da frente), cada uma com a origem no próprio centro,
    /// e os parafusos. O grupo "Berco" tem o colisor do berço montado.
    /// </summary>
    public static class Loc01CribBuilder
    {
        public const string CribName = "Berco", LeftoverName = "ParafusoQueSobrou";
        public static readonly string[] PieceNames = { "Cabeceira", "PeDoBerco", "GradeDeTras", "Colchao", "GradeDaFrente" };
        public static readonly Vector2 Half = new Vector2(0.52f, 0.29f);

        /// <summary>Lugar de cada peça no berço montado.</summary>
        public static readonly Vector3[] Assembled =
        {
            new Vector3(-0.5f, 0.43f, 0f), new Vector3(0.5f, 0.43f, 0f), new Vector3(0f, 0.55f, 0.26f),
            new Vector3(0f, 0.34f, 0f), new Vector3(0f, 0.55f, -0.26f),
        };

        public static Transform Build(Transform parent, Loc01Materials m, out Transform[] pieces, out Transform[] screws)
        {
            var crib = Loc01Util.Group(CribName, parent);
            var white = Loc01Materials.Plain("M_Loc01_Berco", new Color(0.93f, 0.9f, 0.84f), 0.35f);
            var blanket = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_MantaBebe", new Color(0.72f, 0.83f, 0.86f), 0.05f));
            pieces = new Transform[PieceNames.Length];
            screws = new Transform[PieceNames.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i] = Loc01Util.Group(PieceNames[i], crib);
                pieces[i].localPosition = Assembled[i];
            }
            for (int i = 0; i < 2; i++) // cabeceira e pé: dois pés torneados e o painel
            {
                foreach (float z in new[] { -0.26f, 0.26f })
                {
                    Loc01Util.Box("Pe", pieces[i], new Vector3(0f, 0f, z), new Vector3(0.05f, 0.86f, 0.05f), white, false);
                    P.Cyl(pieces[i], "Ponteira", 0f, 0.44f, -z, 0.032f, 0.02f, m.WoodLight);
                }
                Loc01Util.Box("Painel", pieces[i], new Vector3(0f, 0.08f, 0f), new Vector3(0.03f, 0.48f, 0.47f), white, false);
                Loc01Util.Box("Travessa", pieces[i], new Vector3(0f, 0.35f, 0f), new Vector3(0.05f, 0.06f, 0.47f), m.WoodLight, false);
                screws[i] = Screw(pieces[i], new Vector3(0.03f, -0.05f, -0.2f), Vector3.right, m);
            }
            foreach (int i in new[] { 2, 4 }) // grades
            {
                Loc01Util.Box("BarraDeCima", pieces[i], new Vector3(0f, 0.24f, 0f), new Vector3(0.96f, 0.045f, 0.04f), m.WoodLight, false);
                Loc01Util.Box("BarraDeBaixo", pieces[i], new Vector3(0f, -0.24f, 0f), new Vector3(0.96f, 0.045f, 0.035f), white, false);
                for (int s = 0; s < 11; s++)
                    P.Cyl(pieces[i], "Ripa", -0.45f + s * 0.09f, 0f, 0f, 0.012f, 0.46f, white);
                screws[i] = Screw(pieces[i], new Vector3(0.42f, 0.24f, -0.025f), Vector3.back, m);
            }
            Loc01Util.Box("Espuma", pieces[3], Vector3.zero, new Vector3(0.95f, 0.1f, 0.47f), m.Sheet, false);
            Loc01Util.Box("MantaDobrada", pieces[3], new Vector3(0.24f, 0.064f, 0f), new Vector3(0.36f, 0.03f, 0.45f), blanket, false);
            Loc01Util.Box("Dobra", pieces[3], new Vector3(0.09f, 0.088f, 0f), new Vector3(0.09f, 0.022f, 0.45f), blanket, false);
            Loc01Util.Box("Travesseiro", pieces[3], new Vector3(-0.3f, 0.072f, 0f), new Vector3(0.22f, 0.05f, 0.32f), m.Sheet, false);
            Loc01Bevel.ApplyAll(crib, 0.014f);
            var col = crib.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.45f, 0f);
            col.size = new Vector3(Half.x * 2f, 0.9f, Half.y * 2f);
            return crib;
        }

        /// <summary>Cabeça de parafuso com fenda; o eixo Y dele sai da face, e é em torno dele que gira.</summary>
        public static Transform Screw(Transform parent, Vector3 at, Vector3 outward, Loc01Materials m)
        {
            var g = Loc01Util.Group("Parafuso", parent);
            g.localPosition = at;
            g.localRotation = Quaternion.FromToRotation(Vector3.up, outward);
            P.Cyl(g, "Cabeca", 0f, 0.006f, 0f, 0.022f, 0.012f, m.Inox);
            Loc01Util.Box("Fenda", g, new Vector3(0f, 0.013f, 0f), new Vector3(0.034f, 0.003f, 0.008f), m.DarkMetal, false, false);
            return g;
        }
    }
}
