using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Móvel da TV (rodapé recuado, portas e gaveta com moldura, nicho com aparelho, cabos) e a TV de moldura fina,
    /// na parede norte da sala.
    /// </summary>
    public static class Loc01TvBuilder
    {
        public static void Build(Transform moveis, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            const float w = Loc01Plan.TvStandWidth, x = Loc01Plan.TvX;
            float gz = -(Loc01Plan.InNorth - 0.36f); // encostado na parede norte
            Stand(moveis, m, k, x, gz, w);
            Screen(moveis, m, x, gz);

            // Em cima do móvel: vaso, livros, controle remoto e uma caneca esquecida
            Loc01Props.Place("ceramic_vase_02", moveis, "Vaso", P.G(x - 0.74f, 0.52f, gz), 180f, 0.3f);
            Loc01Props.Place("book_encyclopedia_set_01", moveis, "Enciclopedias", P.G(x + 0.74f, 0.52f, gz), 180f, 0.2f);
            var use = P.Furniture(moveis, "UsoDaSala", x, gz);
            P.GBox(use, "ControleRemoto", 0.28f, 0.53f, 0.24f, 0.17f, 0.02f, 0.05f, m.Black);
            P.Cyl(use, "Caneca", -0.34f, 0.565f, 0.23f, 0.038f, 0.09f, m.Ceramic);
        }

        static void Stand(Transform moveis, Loc01Materials m, Loc01KitchenFinish.Materials k, float x, float gz, float w)
        {
            var g = P.Furniture(moveis, Loc01LivingBuilder.TvStandName, x, gz);
            P.GBox(g, "Base", 0f, 0.04f, -0.04f, w - 0.18f, 0.08f, 0.46f, k.Gap);
            P.GBox(g, "Corpo", 0f, 0.28f, 0f, w, 0.4f, 0.6f, k.Body);
            P.GBox(g, "Tampo", 0f, 0.5f, 0f, w + 0.08f, 0.04f, 0.66f, k.Table);
            foreach (int side in new[] { -1, 1 })
                Loc01KitchenFinish.Door(g, k, side < 0 ? 1 : 2, side * (w / 2f - 0.3f), 0.28f, 0.54f, 0.34f, 0.3f, -side, 0.28f);

            // No meio: gaveta em cima e o nicho com o aparelho embaixo
            P.GBox(g, "Vao", 0f, 0.39f, 0.301f, 0.6f, 0.15f, 0.004f, k.Gap);
            P.GBox(g, "Gaveta", 0f, 0.39f, 0.31f, 0.57f, 0.12f, 0.016f, k.Door);
            foreach (float s in new[] { -1f, 1f })
            {
                P.GBox(g, "Moldura", 0f, 0.39f + s * 0.052f, 0.322f, 0.55f, 0.018f, 0.012f, k.Door);
                P.GBox(g, "Moldura", s * 0.266f, 0.39f, 0.322f, 0.018f, 0.09f, 0.012f, k.Door);
            }
            P.GBox(g, "Puxador", 0f, 0.39f, 0.338f, 0.12f, 0.018f, 0.018f, k.Brass);
            P.GBox(g, "Nicho", 0f, 0.2f, 0.301f, 0.6f, 0.19f, 0.004f, k.Gap);
            P.GBox(g, "Prateleira", 0f, 0.11f, 0.315f, 0.62f, 0.018f, 0.04f, k.Table);
            P.GBox(g, "Aparelho", -0.04f, 0.15f, 0.318f, 0.4f, 0.062f, 0.035f, m.DarkMetal);
            P.GBox(g, "Visor", -0.12f, 0.155f, 0.337f, 0.13f, 0.016f, 0.004f, m.TvScreen);
            P.GBox(g, "BotaoAparelho", 0.1f, 0.155f, 0.338f, 0.016f, 0.016f, 0.006f, m.Inox);

            // Cabos: da TV pelo tampo, descendo pela lateral até a parede
            var cables = Loc01Util.Group("Cabos", g);
            var path = new[]
            {
                new Vector3(-0.2f, 0.56f, -0.1f), new Vector3(-0.42f, 0.524f, -0.2f), new Vector3(-0.955f, 0.524f, -0.24f),
                new Vector3(-0.955f, 0.03f, -0.25f), new Vector3(-0.9f, 0.012f, -0.35f)
            };
            for (int i = 0; i + 1 < path.Length; i++)
            {
                Vector3 a = P.G(path[i].x, path[i].y, path[i].z), b = P.G(path[i + 1].x, path[i + 1].y, path[i + 1].z);
                var piece = Loc01Util.Box("Cabo", cables, (a + b) / 2f, new Vector3(0.008f, 0.008f, Vector3.Distance(a, b) + 0.006f), m.Black, false, false);
                piece.transform.localRotation = Quaternion.LookRotation(b - a);
            }
            P.Collider(g, 0f, 0.26f, 0f, w + 0.08f, 0.52f, 0.66f);
            Loc01Finish.DropSmallShadows(g, 0.025f); // molduras, visor e cabos: sombra que não se vê
        }

        static void Screen(Transform moveis, Loc01Materials m, float x, float gz)
        {
            var tv = P.Furniture(moveis, Loc01LivingBuilder.TvName, x, gz);
            tv.localPosition += Vector3.up * 0.52f;
            P.GBox(tv, "Pe", 0f, 0.008f, 0f, 0.46f, 0.016f, 0.22f, m.DarkMetal);
            P.GBox(tv, "Pescoco", 0f, 0.05f, -0.03f, 0.09f, 0.08f, 0.025f, m.DarkMetal);
            P.GBox(tv, "Painel", 0f, 0.41f, 0f, 1.15f, 0.65f, 0.035f, m.Black);
            P.GBox(tv, "Tela", 0f, 0.415f, 0.019f, 1.13f, 0.63f, 0.004f, m.TvScreen);
            P.GBox(tv, "Queixo", 0f, 0.086f, 0.004f, 1.15f, 0.022f, 0.04f, m.DarkMetal);
            P.GBox(tv, "Botao", 0f, 0.086f, 0.026f, 0.03f, 0.008f, 0.005f, m.Inox);
            P.Collider(tv, 0f, 0.39f, 0f, 1.15f, 0.72f, 0.25f);
            Loc01Finish.DropSmallShadows(tv, 0.025f);
        }
    }
}
