using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Mesa do churrasco (3,0 x 1,1 m, toalha xadrez, vinagrete, pão, limões, bebidas, pratos e copos), seis cadeiras de plástico,
    /// caixa de som (boombox sobre dois engradados) e caixa térmica. Posições do quintal.tscn do Godot (Z invertido; giros: heading = 180 - yaw do Godot).
    /// </summary>
    public static class Loc01YardTableBuilder
    {
        public const string TableName = "MesaChurrasco";
        public const string ChairName = "CadeiraPlastico";
        public const string SoundBoxName = "CaixaDeSom";
        public const string CoolerName = "CaixaTermica";
        const float TopY = 0.792f; // topo da toalha

        public static void Build(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            BuildTable(yard, house, y);
            BuildChairs(yard);
            BuildSoundBox(yard);
            BuildCooler(yard, y);
        }

        static void BuildTable(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, TableName, 7.5f, 0.5f);
            P.Collider(g, 0f, 0.39f, 0f, 3.0f, 0.78f, 1.1f);
            P.GBox(g, "Tampo", 0f, 0.75f, 0f, 3.0f, 0.06f, 1.1f, house.WoodLight);
            foreach (float sx in new[] { -1.35f, 1.35f })
                foreach (float gz in new[] { -0.45f, 0.45f })
                    P.GBox(g, "Perna", sx, 0.36f, gz, 0.07f, 0.72f, 0.07f, house.WoodDark);
            P.GBox(g, "Travessa", 0f, 0.6f, 0f, 2.7f, 0.06f, 0.05f, house.WoodDark);
            P.GBox(g, "Toalha", 0f, 0.781f, 0f, 3.14f, 0.012f, 1.16f, y.Checker);

            // Três tigelas de vinagrete
            float[] bx = { -1.05f, -0.05f, 0.95f }, bz = { -0.05f, -0.08f, -0.05f };
            for (int i = 0; i < 3; i++)
            {
                var bowl = Loc01Props.Place("wooden_bowl_01", g, "Tigela" + (i + 1), P.G(bx[i], TopY, bz[i]), i * 37f, 0.085f + 0.004f * i);
                var v = P.Cyl(bowl, "Vinagrete", 0f, 0.06f, 0f, 0.075f, 0.02f, y.Vinaigrette);
                Object.DestroyImmediate(v.GetComponent<Collider>());
            }
            // Cesta com três pães
            var basket = Loc01Props.Place("wicker_basket_01", g, "CestaDePao", P.G(-0.5f, TopY, 0.3f), 20f, 0.12f);
            string[] bun = { "01", "02", "03" };
            for (int i = 0; i < 3; i++)
                Loc01Props.Place("hamburger_buns", basket, "Pao" + (i + 1), new Vector3(-0.07f + 0.06f * i, 0.04f, i == 1 ? 0.03f : -0.03f), 70f * i, 0.05f, false, null, "_" + bun[i]);
            // Tábua com limões e cebola
            var board = Loc01Props.Place("wooden_cutting_board", g, "TabuaLimoes", P.G(0.3f, TopY, 0.29f), 6f, 0.03f);
            Loc01Props.Place("food_lime_01", board, "Limao1", new Vector3(-0.1f, 0.03f, 0f), 0f, 0.05f);
            Loc01Props.Place("food_lime_01", board, "Limao2", new Vector3(-0.03f, 0.03f, -0.04f), 60f, 0.05f);
            Loc01Props.Place("yellow_onion", board, "Cebola", new Vector3(0.09f, 0.03f, 0.01f), 20f, 0.07f);
            // Bebidas, jarra, copos e pratos
            Bottle(g, "Cerveja1", P.G(1.2f, TopY, -0.32f), 0.03f, 0.24f, y.Beer, y.CapRed);
            Bottle(g, "Cerveja2", P.G(1.3f, TopY, -0.2f), 0.03f, 0.24f, y.Beer, y.CapRed);
            Bottle(g, "Refrigerante", P.G(1.38f, TopY, 0.3f), 0.04f, 0.3f, y.Soda, y.CapRed);
            Loc01Props.Place("jug_01", g, "Jarra", P.G(0.9f, TopY, 0.32f), 20f, 0.24f);
            float[] cx = { -0.75f, -0.6f, 0.4f, 0.55f }, cz = { -0.3f, -0.34f, -0.3f, -0.34f };
            for (int i = 0; i < 4; i++)
            {
                var cup = P.Cyl(g, "Copo" + (i + 1), cx[i], TopY + 0.045f, cz[i], 0.035f, 0.09f, house.Porcelain);
                Object.DestroyImmediate(cup.GetComponent<Collider>());
            }
            for (int i = 0; i < 3; i++)
            {
                var plate = P.Cyl(g, "Prato" + (i + 1), -1.12f + 0.01f * i, TopY + 0.008f + 0.009f * i, 0.3f, 0.12f, 0.016f, house.Porcelain);
                Object.DestroyImmediate(plate.GetComponent<Collider>());
            }
        }

        /// <summary>Garrafa simples: corpo cilíndrico, ombro e tampinha. 'pos' é o ponto da base.</summary>
        public static void Bottle(Transform parent, string name, Vector3 pos, float radius, float height, Material body, Material cap)
        {
            var g = Loc01Util.Group(name, parent);
            g.localPosition = pos;
            float bodyH = height * 0.7f, neckH = height * 0.3f;
            RemoveCollider(P.Cyl(g, "Corpo", 0f, bodyH / 2f, 0f, radius, bodyH, body));
            RemoveCollider(P.Cyl(g, "Gargalo", 0f, bodyH + neckH / 2f - 0.005f, 0f, radius * 0.38f, neckH, body));
            RemoveCollider(P.Cyl(g, "Tampinha", 0f, height - 0.008f, 0f, radius * 0.42f, 0.016f, cap));
        }

        static void RemoveCollider(GameObject go)
        {
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }

        static void BuildChairs(Transform yard)
        {
            // x, gz, yaw do Godot (0 = olha para +Z do Godot); a sexta fica afastada, virada para a churrasqueira
            var list = new[]
            {
                (6.4f, -0.74f, 4f), (7.55f, -0.84f, -9f), (8.6f, -0.72f, 2f),
                (6.7f, 1.76f, 175f), (8.45f, 1.84f, 191f), (11.0f, 1.75f, 162f)
            };
            for (int i = 0; i < list.Length; i++)
            {
                var c = Loc01Props.Place("plastic_monobloc_chair_01", yard, ChairName + (i + 1), P.G(list[i].Item1, 0f, list[i].Item2), 180f - list[i].Item3, 0.88f);
                P.Solid(c, 0f, 0.45f, 0f, 0.5f, 0.9f, 0.5f);
            }
        }

        static void BuildSoundBox(Transform yard)
        {
            var g = P.Furniture(yard, SoundBoxName, 10.9f, 2.5f);
            P.Solid(g, 0f, 0.4f, 0f, 0.58f, 0.8f, 0.5f);
            Loc01Props.Place("plastic_crate_02", g, "Engradado1", Vector3.zero, 180f - 4f, 0.254f);
            Loc01Props.Place("plastic_crate_02", g, "Engradado2", new Vector3(0.01f, 0.254f, 0f), 180f + 7f, 0.254f);
            Loc01Props.Place("boombox", g, "Boombox", new Vector3(0f, 0.508f, 0.02f), 180f, 0.3f);
        }

        static void BuildCooler(Transform yard, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, CoolerName, 12.6f, 1.4f, -14f);
            P.Solid(g, 0f, 0.2f, 0f, 0.6f, 0.4f, 0.42f);
            Loc01Util.Box("Corpo", g, new Vector3(0f, 0.15f, 0f), new Vector3(0.58f, 0.3f, 0.4f), y.Cooler);
            Loc01Util.Box("Tampa", g, new Vector3(0f, 0.34f, 0f), new Vector3(0.6f, 0.08f, 0.42f), y.CoolerLid);
            Loc01Util.Box("Alca", g, new Vector3(0f, 0.395f, 0f), new Vector3(0.22f, 0.03f, 0.05f), y.CoolerLid, false, false);
        }
    }
}
