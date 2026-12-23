using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// O uso da área do churrasco: na bancada o prato de carne crua, o sal grosso, a faca, o pegador e o pano; no chão, o saco de
    /// carvão com pedaços caídos. Cada objeto é um grupo, apoiado no tampo ou no cimento. Coordenadas no padrão do Godot.
    /// </summary>
    public static class Loc01BarbecueToolsBuilder
    {
        public const string CoalBagName = "SacoDeCarvao";
        public const float CounterTopY = 0.91f;
        const float FloorY = 0.015f; // topo do cimento

        public static void Build(Transform yard, Transform counter, Loc01Materials house, Loc01YardMaterials y)
        {
            var meat = Item(counter, "PratoDeCarne", 0.2f, 0.1f);
            P.Cyl(meat, "Prato", 0f, 0.008f, 0f, 0.14f, 0.016f, house.Porcelain);
            for (int i = 0; i < 3; i++)
                P.GBox(meat, "Bife", -0.072f + 0.072f * i, 0.03f, 0.008f * (i - 1), 0.064f, 0.028f, 0.15f, y.Meat)
                    .transform.localRotation = Quaternion.Euler(0f, -7f + 8f * i, 0f);

            var salt = Item(counter, "SalGrosso", 0.2f, -0.24f);
            P.Cyl(salt, "Pote", 0f, 0.045f, 0f, 0.06f, 0.09f, y.Clay);
            P.Cyl(salt, "Sal", 0f, 0.092f, 0f, 0.05f, 0.008f, y.Salt);

            var knife = Item(counter, "Faca", 0.19f, 0.31f);
            P.GBox(knife, "Cabo", -0.06f, 0.01f, 0f, 0.1f, 0.02f, 0.026f, y.WoodPole);
            P.GBox(knife, "Lamina", 0.075f, 0.002f, 0f, 0.17f, 0.004f, 0.032f, y.Skewer);

            var tongs = Item(counter, "Pegador", 0.01f, 0.19f);
            foreach (float s in new[] { -1f, 1f })
            {
                P.GBox(tongs, "Haste", s * 0.014f, 0.006f, 0f, 0.012f, 0.012f, 0.26f, y.Skewer).transform.localRotation = Quaternion.Euler(0f, s * 3f, 0f);
                P.GBox(tongs, "Ponta", s * 0.022f, 0.006f, -0.135f, 0.026f, 0.012f, 0.035f, y.Skewer);
            }
            P.GBox(tongs, "Argola", 0f, 0.008f, 0.125f, 0.045f, 0.016f, 0.024f, y.SteelBlack);

            // Pano dobrado na borda da frente, com a ponta caindo
            var cloth = Item(counter, "Pano", -0.78f, 0.3f);
            P.GBox(cloth, "Dobra", 0f, 0.007f, 0.008f, 0.2f, 0.014f, 0.15f, y.Checker);
            P.GBox(cloth, "Ponta", 0f, -0.085f, 0.089f, 0.2f, 0.19f, 0.012f, y.Checker);

            BuildCoalBag(yard, y);
        }

        static Transform Item(Transform counter, string name, float x, float gz)
        {
            var t = Loc01Util.Group(name, counter);
            t.localPosition = P.G(x, CounterTopY, gz);
            return t;
        }

        static void BuildCoalBag(Transform yard, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, CoalBagName, 11.6f, -4.5f);
            g.localPosition += Vector3.up * FloorY;
            P.Solid(g, 0f, 0.24f, 0f, 0.36f, 0.48f, 0.24f);
            var body = Loc01Util.Box("Saco", g, new Vector3(0f, 0.22f, 0f), new Vector3(0.36f, 0.44f, 0.22f), y.Paper);
            var fold = Loc01Util.Box("Boca", g, new Vector3(0f, 0.465f, 0f), new Vector3(0.33f, 0.05f, 0.1f), y.Paper);
            var label = Loc01Util.Box("Rotulo", g, new Vector3(0f, 0.22f, 0f), new Vector3(0.366f, 0.14f, 0.226f), y.CapRed, false, false);
            foreach (var box in new[] { body, fold, label }) Loc01Bevel.Apply(box, 0.03f);
            var rng = new System.Random(31);
            for (int i = 0; i < 6; i++)
            {
                float size = 0.04f + (float)rng.NextDouble() * 0.025f;
                var piece = P.GBox(g, "Caido", -0.14f + 0.065f * i, size / 2f, 0.18f + (float)rng.NextDouble() * 0.1f, size, size, size * 0.8f, y.Charcoal);
                piece.transform.localRotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 180f, 0f);
            }
        }
    }
}
