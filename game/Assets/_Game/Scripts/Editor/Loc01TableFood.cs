using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>O que está em cima da mesa do churrasco (cada lugar já usado, o pão de forma que o Léo trouxe) e os copos do quintal.</summary>
    public static class Loc01TableFood
    {
        public const string BreadName = "PaoDeForma";

        public static void Place(Transform g, int index, float gz, Loc01Materials house, Loc01YardMaterials y)
        {
            Loc01Loft.Ring C(float r, float height) => new Loc01Loft.Ring(r, r, height);
            Loc01Loft.Place("Prato", g, Vector3.zero, house.Porcelain, "Prato", () => Loc01Loft.Rings(32,
                C(0f, 0f), C(0.078f, 0f), C(0.078f, 0f), C(0.1f, 0.005f), C(0.122f, 0.016f), C(0.117f, 0.018f), C(0.094f, 0.009f), C(0f, 0.008f)));
            var cloth = Loc01Materials.Cloth(Loc01Materials.Plain("M_Quintal_Guardanapo", new Color(0.72f, 0.14f, 0.12f), 0.05f));
            bool used = index % 2 == 1;
            var napkin = Loc01Loft.Place("Guardanapo", g, new Vector3(-0.17f, 0f, 0f), cloth, "Guardanapo" + (used ? "Usado" : ""), () => Loc01Garments.Napkin(used ? 1f : 0f));
            if (used) napkin.transform.localRotation = Quaternion.Euler(0f, 14f, 0f);
            P.GBox(g, "Garfo", -0.17f, used ? 0.02f : 0.01f, 0f, 0.016f, 0.004f, 0.17f, y.Skewer);
            P.GBox(g, "FacaDeMesa", 0.155f, 0.002f, 0f, 0.02f, 0.004f, 0.19f, y.Skewer);

            // Restos: mancha de vinagrete, pedaço de linguiça e farelo (miudeza, sem sombra)
            var rnd = new System.Random(70 + index);
            var leftovers = Loc01Util.Group("Restos", g);
            float Spread(float range) => ((float)rnd.NextDouble() - 0.5f) * range;
            var sauce = Loc01Loft.Place("Molho", leftovers, new Vector3(Spread(0.07f), 0.0085f, Spread(0.07f)), y.Vinaigrette, "Molho", () => Loc01Loft.Rings(12,
                new Loc01Loft.Ring(0.028f, 0.019f, 0f), new Loc01Loft.Ring(0.02f, 0.014f, 0.002f), new Loc01Loft.Ring(0f, 0f, 0.0025f)));
            sauce.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (index != 2)
                Loc01Util.Box("Pedaco", leftovers, new Vector3(Spread(0.08f), 0.019f, Spread(0.08f)), new Vector3(0.045f, 0.022f, 0.024f), y.Sausage, false, false)
                    .transform.localRotation = Quaternion.Euler(0f, Spread(180f), 0f);
            for (int i = 0; i < 4; i++)
                Loc01Util.Box("Farelo", leftovers, new Vector3(Spread(0.11f), 0.011f, Spread(0.11f)), Vector3.one * 0.007f, y.Paper, false, false);

            float level = new[] { 0.06f, 0.025f, 0.075f, 0f, 0.04f }[index]; // cada um bebeu um tanto
            Glass(g, new Vector3(0.19f, 0f, gz < 0f ? -0.16f : 0.16f), y, level, index % 2 == 0 ? y.Beer : y.Soda);
        }

        /// <summary>Copo americano com 'level' metros de bebida (0 = vazio).</summary>
        public static void Glass(Transform parent, Vector3 pos, Loc01YardMaterials y, float level, Material drink)
        {
            Loc01Loft.Ring C(float r, float height) => new Loc01Loft.Ring(r, r, height);
            Loc01Loft.Place("Copo", parent, pos, y.Glass, "Copo", () => Loc01Loft.Rings(20,
                C(0f, 0f), C(0.027f, 0f), C(0.027f, 0f), C(0.034f, 0.1f), C(0.031f, 0.101f), C(0.025f, 0.007f), C(0f, 0.007f)));
            if (level > 0f) P.Cyl(parent, "Bebida", pos.x, pos.y + 0.007f + level / 2f, -pos.z, 0.0245f, level, drink);
        }

        /// <summary>Saco de pão de forma com o rótulo e duas fatias de fora, na ponta oeste da mesa.</summary>
        public static void SlicedBread(Transform table, Loc01YardMaterials y)
        {
            var bread = Loc01Util.Group(BreadName, table);
            bread.localPosition = new Vector3(-1.37f, Loc01TableSetBuilder.TopY, -0.22f);
            var plastic = Loc01Materials.Plain("M_Quintal_SacoPao", new Color(0.93f, 0.9f, 0.82f), 0.75f);
            var label = Loc01Materials.Plain("M_Quintal_RotuloPao", new Color(0.15f, 0.36f, 0.7f), 0.5f);
            var crumb = Loc01Materials.Plain("M_Quintal_Miolo", new Color(0.93f, 0.8f, 0.55f), 0.05f);
            Loc01Loft.Ring L(float half, float along) => new Loc01Loft.Ring(half, half, along, 4f);
            var lying = Quaternion.Euler(90f, 0f, 0f); // o comprimento (y da malha) corre ao longo da mesa
            void Lay(string name, Material mat, string key, System.Func<Mesh> build) =>
                Loc01Loft.Place(name, bread, new Vector3(0f, 0.052f, 0f), mat, key, build).transform.localRotation = lying;
            Lay("Saco", plastic, "SacoPao", () => Loc01Loft.Rings(24, L(0f, 0f), L(0.046f, 0f), L(0.052f, 0.02f), L(0.049f, 0.1f), L(0.052f, 0.19f),
                L(0.04f, 0.22f), L(0.012f, 0.235f), L(0.022f, 0.26f), L(0f, 0.262f)));
            Lay("Rotulo", label, "RotuloPao", () => Loc01Loft.Rings(24, L(0.0505f, 0.055f), L(0.0515f, 0.07f), L(0.0515f, 0.13f), L(0.0515f, 0.15f)));
            for (int i = 0; i < 2; i++)
                Loc01Loft.Place("Fatia", bread, new Vector3(0.012f * i, 0.011f * i, 0.33f + 0.014f * i), crumb, "Fatia", () => Loc01Loft.Rings(20,
                    L(0f, 0f), L(0.048f, 0f), L(0.048f, 0f), L(0.048f, 0.011f), L(0.048f, 0.011f), L(0f, 0.012f)))
                    .transform.localRotation = Quaternion.Euler(0f, 12f - 28f * i, 0f);
        }
    }
}
