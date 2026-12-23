using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Móveis da sala, na planta de Loc01Plan: TV e estante na parede norte, sofá de costas para a parede sul, mesa de centro com os
    /// objetos do prólogo, cabideiro e plantas. O que encosta em parede é ajustado pela caixa real do modelo.
    /// </summary>
    public static class Loc01LivingBuilder
    {
        public const string RugName = "Tapete";
        public const string SofaName = "Sofa";
        public const string BookshelfName = "Estante";
        public const string TvName = "TV";
        public const string TvStandName = "MovelTV";
        public const string CoffeeTableName = "MesaDeCentro";
        public const string CoatRackName = "Cabideiro";
        const float WallGap = 0.03f;

        public static void Build(Transform moveis, Loc01Materials m)
        {
            var finish = Loc01KitchenFinish.Create(m);
            BuildRug(moveis, m);
            BuildTvStand(moveis, m, finish);
            var sofa = BuildSofa(moveis, m);
            BuildCoffeeTable(moveis, m);
            BuildBookshelf(moveis, m);
            BuildSideTable(moveis, sofa);
            BuildCoatRack(moveis, m);
        }

        static void BuildRug(Transform moveis, Loc01Materials m)
        {
            const float w = Loc01Plan.RugWidth, d = Loc01Plan.RugDepth;
            var g = P.At(moveis, RugName, Loc01Plan.CoffeeTableX - 0.1f, 0f, Loc01Plan.CoffeeTableZ - 0.2f);
            Loc01Util.Box("Pano", g, new Vector3(0f, 0.01f, 0f), new Vector3(w, 0.02f, d), m.RugLiving);
            Loc01Util.Box("Franja", g, new Vector3(0f, 0.008f, 0f), new Vector3(w + 0.1f, 0.016f, d + 0.1f), m.WoodDark);
            var box = P.Solid(g, 0f, 0.01f, 0f, w, 0.02f, d);
            box.isTrigger = true; // fino e sem bloquear: o Daniel pisa em cima
        }

        static void BuildTvStand(Transform moveis, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            const float w = Loc01Plan.TvStandWidth, x = Loc01Plan.TvX;
            float gz = -(Loc01Plan.InNorth - 0.36f); // encostado na parede norte
            var g = P.Furniture(moveis, TvStandName, x, gz);
            P.GBox(g, "Base", 0f, 0.03f, 0f, w - 0.1f, 0.06f, 0.54f, m.Black);
            P.GBox(g, "Corpo", 0f, 0.27f, 0f, w, 0.42f, 0.6f, k.Body);
            P.GBox(g, "Tampo", 0f, 0.5f, 0f, w + 0.08f, 0.04f, 0.66f, k.Table);
            foreach (int side in new[] { -1, 1 })
                Loc01KitchenFinish.Door(g, k, side < 0 ? 1 : 2, side * w / 4f, 0.27f, w / 2f - 0.05f, 0.36f, 0.3f, -side, 0.27f);
            P.Collider(g, 0f, 0.26f, 0f, w + 0.08f, 0.52f, 0.66f);

            var tv = P.Furniture(moveis, TvName, x, gz);
            tv.localPosition += Vector3.up * 0.52f;
            P.GBox(tv, "Pe", 0f, 0.02f, 0f, 0.46f, 0.04f, 0.24f, m.Black);
            P.GBox(tv, "Painel", 0f, 0.39f, 0f, 1.15f, 0.68f, 0.06f, m.Black);
            P.GBox(tv, "Tela", 0f, 0.39f, 0.031f, 1.07f, 0.6f, 0.01f, m.TvScreen);
            P.Collider(tv, 0f, 0.39f, 0f, 1.15f, 0.72f, 0.25f);

            // Em cima do móvel: vaso, livros, controle remoto e uma caneca esquecida
            Loc01Props.Place("ceramic_vase_02", moveis, "Vaso", P.G(x - 0.74f, 0.52f, gz), 180f, 0.3f);
            Loc01Props.Place("book_encyclopedia_set_01", moveis, "Enciclopedias", P.G(x + 0.74f, 0.52f, gz), 180f, 0.2f);
            var use = P.Furniture(moveis, "UsoDaSala", x, gz);
            P.GBox(use, "ControleRemoto", 0.28f, 0.53f, 0.24f, 0.17f, 0.02f, 0.05f, m.Black);
            P.Cyl(use, "Caneca", -0.34f, 0.565f, 0.23f, 0.038f, 0.09f, m.Ceramic);
        }

        static Transform BuildSofa(Transform moveis, Loc01Materials m)
        {
            // Sofá do Poly Haven num tecido verde (o do print); costas para a parede da frente, de frente para a TV
            var green = Loc01Props.Tinted("Sofa_01", "M_Sofa_Verde", new Color(0.45f, 0.75f, 0.5f));
            var sofa = Loc01Props.Place("Sofa_01", moveis, SofaName, new Vector3(Loc01Plan.SofaX, 0f, Loc01Plan.InSouth + 0.6f), 0f, 0.9f, true, green);
            var b = Loc01Props.Bounds(sofa.gameObject);
            sofa.position += Vector3.forward * (Loc01Plan.InSouth + WallGap - b.min.z);
            var p = sofa.position;
            Loc01Props.Place("throw_pillows_01", moveis, "Almofadas", new Vector3(p.x - 0.55f, 0.42f, p.z - 0.05f), 0f, 0.3f);
            var throwCloth = Loc01Util.Box("MantaSofa", moveis, new Vector3(p.x + 0.5f, 0.5f, p.z + 0.05f), new Vector3(0.42f, 0.04f, 0.55f), m.Blanket, false, false);
            throwCloth.transform.localRotation = Quaternion.Euler(0f, 12f, 0f);
            return sofa;
        }

        static void BuildCoffeeTable(Transform moveis, Loc01Materials m)
        {
            const float x = Loc01Plan.CoffeeTableX, z = Loc01Plan.CoffeeTableZ;
            Loc01Props.Place("WoodenTable_01", moveis, CoffeeTableName, new Vector3(x, 0f, z), 0f, 0.42f, true);
            // Objetos do prólogo em cima da mesa de centro (tampo a ~0,43 m)
            var badge = P.At(moveis, "Distintivo", x - 0.45f, 0.43f, z + 0.05f, 12f);
            Loc01DetailProps.BuildBadge(badge, m);
            var phone = P.At(moveis, "Celular", x + 0.05f, 0.43f, z - 0.15f, -20f);
            Loc01DetailProps.BuildPhone(phone, m);
            Loc01Props.Place("standing_picture_frame_01", moveis, "FotoMexico2023", new Vector3(x + 0.5f, 0.43f, z + 0.15f), 150f, 0.22f);
        }

        static void BuildBookshelf(Transform moveis, Loc01Materials m)
        {
            // Uma estante na parede norte, de frente para o sul
            var g = P.At(moveis, BookshelfName, Loc01Plan.BookshelfX, 0f, Loc01Plan.InNorth - 0.25f, 90f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteModelo", Vector3.zero, 90f, 1.9f);
            var box = P.FitCollider(g);
            g.position += Vector3.forward * (Loc01Plan.InNorth - WallGap - box.bounds.max.z);
            FillBooks(g, m, 7);
        }

        /// <summary>Livros em pé nas prateleiras (alturas das tábuas medidas no modelo), com vãos e cores variadas.</summary>
        public static void FillBooks(Transform shelf, Loc01Materials m, int seed)
        {
            float[] boardTop = { 0.10f, 0.355f, 0.61f, 0.88f, 1.17f, 1.53f };
            float[] gap = { 0.24f, 0.24f, 0.25f, 0.27f, 0.33f, 0.33f };
            var rnd = new System.Random(seed);
            var books = Loc01Util.Group("Livros", shelf);
            for (int level = 0; level < boardTop.Length; level++)
            {
                if (level == 4) continue; // uma prateleira vazia
                float z = -0.5f + (float)rnd.NextDouble() * 0.15f;
                float end = 0.45f - (float)rnd.NextDouble() * 0.2f;
                while (z < end)
                {
                    float thick = 0.03f + (float)rnd.NextDouble() * 0.035f;
                    float h = gap[level] * (0.6f + (float)rnd.NextDouble() * 0.35f);
                    Loc01Util.Box("Livro", books, new Vector3(0.02f, boardTop[level] + h / 2f, z + thick / 2f), new Vector3(0.2f, h, thick), m.Books[rnd.Next(m.Books.Length)]);
                    z += thick + 0.002f;
                    if (rnd.NextDouble() < 0.12) z += 0.08f; // vão
                }
            }
        }

        /// <summary>Mesa lateral com luminária, ao lado do braço oeste do sofá; uma planta em cada canto livre.</summary>
        static void BuildSideTable(Transform moveis, Transform sofa)
        {
            var sofaBox = Loc01Props.Bounds(sofa.gameObject);
            float x = sofaBox.min.x - 0.32f, z = Loc01Plan.InSouth + 0.35f;
            Loc01Props.Place("side_table_01", moveis, "MesaLateral", new Vector3(x, 0f, z), 0f, 0.5f, true);
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", moveis, "Luminaria", new Vector3(x, 0.5f, z), 0f, 0.45f));
            var light = new GameObject("LuzLuminaria");
            light.transform.SetParent(moveis, false);
            light.transform.localPosition = new Vector3(x, 0.85f, z);
            var l = light.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.78f, 0.5f);
            l.intensity = 1.5f;
            l.range = 3.5f;
            Loc01LightingBuilder.ConfigureShadows(l, true, UnityEngine.Rendering.Universal.UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
            Loc01Props.Place("potted_plant_04", moveis, "PlantaSala", new Vector3(Loc01Plan.InEast - 0.3f, 0f, Loc01Plan.InSouth + 0.3f), 0f, 0.8f, true);
            Loc01Props.Place("potted_plant_04", moveis, "PlantaTV", new Vector3(Loc01Plan.KitchenLivingX + 0.135f, 0f, Loc01Plan.InNorth - 0.3f), 0f, 0.7f, true);
        }

        /// <summary>Cabideiro de pé ao lado da porta leste (fora do vão).</summary>
        static void BuildCoatRack(Transform moveis, Loc01Materials m)
        {
            var g = P.At(moveis, CoatRackName, Loc01Plan.InEast - 0.3f, 0f, Loc01Plan.EastDoorWidth / 2f + 0.75f);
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
