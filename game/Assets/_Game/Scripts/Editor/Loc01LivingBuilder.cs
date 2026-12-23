using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Móveis da sala (sala.tscn do Godot). Posições copiadas (coordenadas do Godot, z invertido na Unity).
    /// O canto nordeste (onde a escada ficava no Godot) agora tem o aparador (Loc01DetailBuilder); a escada nova fica na cozinha.
    /// </summary>
    public static class Loc01LivingBuilder
    {
        public const string RugName = "Tapete";
        public const string SofaName = "Sofa";
        public const string BookshelfName = "Estante";
        public const string TvName = "TV";
        public const string TvStandName = "MovelTV";
        public const string CoffeeTableName = "MesaDeCentro";

        public static void Build(Transform moveis, Loc01Materials m)
        {
            BuildRug(moveis, m);
            BuildTvStand(moveis, m);
            BuildSofa(moveis, m);
            BuildCoffeeTable(moveis, m);
            BuildBookshelf(moveis, m);
            BuildSideTable(moveis, m);
            BuildCoatRack(moveis, m);
        }

        static void BuildRug(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, RugName, -1.5f, 1.4f);
            P.GBox(g, "Pano", 0f, 0.01f, 0f, 3.2f, 0.02f, 2.4f, m.RugLiving);
            P.GBox(g, "Franja", 0f, 0.008f, 0f, 3.3f, 0.016f, 2.5f, m.WoodDark);
            P.Collider(g, 0f, 0.01f, 0f, 3.2f, 0.02f, 2.4f, true); // fino e sem bloquear: o Daniel pisa em cima
        }

        static void BuildTvStand(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, TvStandName, -3.5f, -4.5f);
            P.GBox(g, "Base", 0f, 0.03f, 0f, 2.3f, 0.06f, 0.6f, m.Black);
            P.GBox(g, "Corpo", 0f, 0.27f, 0f, 2.3f, 0.42f, 0.66f, m.WoodDark);
            P.GBox(g, "Tampo", 0f, 0.5f, 0f, 2.44f, 0.04f, 0.74f, m.WoodLight);
            P.GBox(g, "Gaveta1", -0.6f, 0.27f, 0.335f, 1.0f, 0.32f, 0.02f, m.WoodLight);
            P.GBox(g, "Gaveta2", 0.6f, 0.27f, 0.335f, 1.0f, 0.32f, 0.02f, m.WoodLight);
            P.GBox(g, "Puxador1", -0.6f, 0.33f, 0.36f, 0.24f, 0.025f, 0.03f, m.Black);
            P.GBox(g, "Puxador2", 0.6f, 0.33f, 0.36f, 0.24f, 0.025f, 0.03f, m.Black);
            P.Collider(g, 0f, 0.25f, 0f, 2.4f, 0.5f, 0.7f);

            var tv = P.Furniture(moveis, TvName, -3.5f, -4.5f);
            tv.localPosition += Vector3.up * 0.52f;
            P.GBox(tv, "Pe", 0f, 0.02f, 0f, 0.5f, 0.04f, 0.25f, m.Black);
            P.GBox(tv, "Painel", 0f, 0.44f, 0f, 1.4f, 0.8f, 0.06f, m.Black);
            P.GBox(tv, "Tela", 0f, 0.44f, 0.031f, 1.3f, 0.72f, 0.01f, m.TvScreen);
            P.Collider(tv, 0f, 0.44f, 0f, 1.4f, 0.8f, 0.25f);

            // Em cima do móvel da TV
            Loc01Props.Place("ceramic_vase_02", moveis, "Vaso", P.G(-4.45f, 0.52f, -4.5f), 180f, 0.32f);
            Loc01Props.Place("book_encyclopedia_set_01", moveis, "Enciclopedias", P.G(-2.6f, 0.52f, -4.5f), 180f, 0.22f);
        }

        static void BuildSofa(Transform moveis, Loc01Materials m)
        {
            // Sofá do Poly Haven num tecido verde (o do print); costas para a parede da frente, de frente para a TV
            var green = Loc01Props.Tinted("Sofa_01", "M_Sofa_Verde", new Color(0.45f, 0.75f, 0.5f));
            var sofa = Loc01Props.Place("Sofa_01", moveis, SofaName, P.G(-1.5f, 0f, 3.8f), 0f, 0.9f, true, green);
            Loc01Props.Place("throw_pillows_01", moveis, "Almofadas", P.G(-2.1f, 0.42f, 3.9f), 0f, 0.3f);
        }

        static void BuildCoffeeTable(Transform moveis, Loc01Materials m)
        {
            Loc01Props.Place("WoodenTable_01", moveis, CoffeeTableName, P.G(-1.5f, 0f, 1.9f), 0f, 0.42f, true);
            // Objetos da cena do Godot em cima da mesa de centro (tampo a ~0,43 m)
            var badge = P.Furniture(moveis, "Distintivo", -1.95f, 1.85f, 12f);
            badge.localPosition += Vector3.up * 0.43f;
            Loc01DetailProps.BuildBadge(badge, m);
            var phone = P.Furniture(moveis, "Celular", -1.45f, 2.05f, -20f);
            phone.localPosition += Vector3.up * 0.43f;
            Loc01DetailProps.BuildPhone(phone, m);
            Loc01Props.Place("standing_picture_frame_01", moveis, "FotoMexico2023", P.G(-1.0f, 0.43f, 1.75f), 150f, 0.22f);
        }

        static void BuildBookshelf(Transform moveis, Loc01Materials m)
        {
            // Duas estantes lado a lado ocupando os 2,4 m do Godot, de frente para o leste (sala)
            var g = P.Furniture(moveis, BookshelfName, -4.65f, 3.5f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteA", new Vector3(0f, 0f, 0.63f), 90f, 1.9f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteB", new Vector3(0f, 0f, -0.63f), 90f, 1.9f);
            P.FitCollider(g);
            FillBooks(g, m);
        }

        /// <summary>Livros em pé nas prateleiras (alturas das tábuas medidas no modelo), com vãos e cores variadas.</summary>
        static void FillBooks(Transform shelf, Loc01Materials m)
        {
            float[] boardTop = { 0.10f, 0.355f, 0.61f, 0.88f, 1.17f, 1.53f };
            float[] gap = { 0.24f, 0.24f, 0.25f, 0.27f, 0.33f, 0.33f };
            var rnd = new System.Random(7);
            var books = Loc01Util.Group("Livros", shelf);
            foreach (float unitZ in new[] { 0.63f, -0.63f })
            {
                for (int level = 0; level < boardTop.Length; level++)
                {
                    if (level == 4) continue; // uma prateleira vazia por estante
                    float z = unitZ - 0.5f + (float)rnd.NextDouble() * 0.15f;
                    float end = unitZ + 0.45f - (float)rnd.NextDouble() * 0.35f;
                    while (z < end)
                    {
                        float thick = 0.03f + (float)rnd.NextDouble() * 0.035f;
                        float h = gap[level] * (0.6f + (float)rnd.NextDouble() * 0.35f);
                        var book = Loc01Util.Box("Livro", books, new Vector3(0.02f, boardTop[level] + h / 2f, z + thick / 2f), new Vector3(0.2f, h, thick), m.Books[rnd.Next(m.Books.Length)]);
                        z += thick + 0.002f;
                        if (rnd.NextDouble() < 0.12) z += 0.08f; // vão
                    }
                }
            }
        }

        static void BuildSideTable(Transform moveis, Loc01Materials m)
        {
            Loc01Props.Place("side_table_01", moveis, "MesaLateral", P.G(0.1f, 0f, 3.95f), 180f, 0.5f, true);
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", moveis, "Luminaria", P.G(0.1f, 0.5f, 3.95f), 180f, 0.45f));
            var light = new GameObject("LuzLuminaria");
            light.transform.SetParent(moveis, false);
            light.transform.localPosition = P.G(0.1f, 0.85f, 3.95f);
            var l = light.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.78f, 0.5f);
            l.intensity = 1.8f;
            l.range = 4f;
            Loc01LightingBuilder.ConfigureShadows(l, true, UnityEngine.Rendering.Universal.UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
            Loc01Props.Place("potted_plant_04", moveis, "PlantaSala", P.G(1.55f, 0f, 4.2f), 0f, 0.8f, true);
            Loc01Props.Place("potted_plant_04", moveis, "PlantaTV", P.G(-1.95f, 0f, -4.35f), 0f, 0.7f, true);
        }

        /// <summary>Cabideiro de pé ao lado da porta leste (fora do vão |z| &lt; 1,6).</summary>
        static void BuildCoatRack(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, "Cabideiro", 1.55f, 2.45f);
            P.Cyl(g, "Base", 0f, 0.02f, 0f, 0.2f, 0.04f, m.WoodDark);
            P.Cyl(g, "Haste", 0f, 0.9f, 0f, 0.025f, 1.8f, m.WoodDark);
            P.Cyl(g, "Topo", 0f, 1.82f, 0f, 0.05f, 0.05f, m.Gold);
            for (int i = 0; i < 4; i++)
            {
                var hook = P.GBox(g, "Gancho" + (i + 1), 0f, 1.7f, 0f, 0.2f, 0.025f, 0.025f, m.WoodDark);
                hook.transform.localRotation = Quaternion.Euler(0f, 90f * i + 45f, 0f);
                hook.transform.localPosition += hook.transform.right * 0.09f + Vector3.up * 0.04f * (i % 2);
            }
            P.Collider(g, 0f, 0.9f, 0f, 0.4f, 1.8f, 0.4f);
        }
    }
}
