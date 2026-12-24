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
            Loc01LivingSoftBuilder.Rug(moveis, m);
            Loc01TvBuilder.Build(moveis, m, finish);
            var sofa = BuildSofa(moveis, m);
            BuildCoffeeTable(moveis, m);
            BuildBookshelf(moveis, m);
            BuildSideTable(moveis, sofa);
            Loc01LivingSoftBuilder.CoatRack(moveis, m);
        }

        static Transform BuildSofa(Transform moveis, Loc01Materials m)
        {
            // Sofá do Poly Haven num tecido verde (o do print); costas para a parede da frente, de frente para a TV
            var green = Loc01Props.Tinted("Sofa_01", "M_Sofa_Verde", new Color(0.45f, 0.75f, 0.5f));
            var sofa = Loc01Props.Place("Sofa_01", moveis, SofaName, new Vector3(Loc01Plan.SofaX, 0f, Loc01Plan.InSouth + 0.6f), 0f, 0.9f, true, green);
            var b = Loc01Props.Bounds(sofa.gameObject);
            sofa.position += Vector3.forward * (Loc01Plan.InSouth + WallGap - b.min.z);
            var p = sofa.position;
            Loc01Props.Place("throw_pillows_01", moveis, "Almofadas", new Vector3(p.x - 0.55f, 0.405f, p.z - 0.05f), 0f, 0.3f); // afundadas no assento
            Loc01LivingSoftBuilder.Throw(moveis, sofa, m);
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
            // porta-copo longe dos três: não disputa o clique
            P.Cyl(moveis, "PortaCopo", x + 0.5f, 0.424f, -(z - 0.17f), 0.052f, 0.008f, m.WoodDark);
        }

        static void BuildBookshelf(Transform moveis, Loc01Materials m)
        {
            // Uma estante na parede norte, de frente para o sul
            var g = P.At(moveis, BookshelfName, Loc01Plan.BookshelfX, 0f, Loc01Plan.InNorth - 0.25f, 90f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteModelo", Vector3.zero, 90f, 1.9f);
            var box = P.FitCollider(g);
            g.position += Vector3.forward * (Loc01Plan.InNorth - WallGap - box.bounds.max.z);
            FillBooks(g, m, 7, true);
            // Na prateleira sem livros: porta-retrato, caixinha com tampa e vaso
            Loc01Props.Place("standing_picture_frame_02", g, "RetratoEstante", new Vector3(0.02f, 1.17f, -0.3f), 90f, 0.22f);
            Loc01Util.Box("Caixinha", g, new Vector3(0.02f, 1.21f, 0f), new Vector3(0.15f, 0.08f, 0.2f), m.WoodDark);
            Loc01Util.Box("TampaCaixinha", g, new Vector3(0.02f, 1.26f, 0f), new Vector3(0.165f, 0.022f, 0.215f), m.WoodLight);
            Loc01Props.Place("ceramic_vase_03", g, "VasoEstante", new Vector3(0.02f, 1.17f, 0.3f), 0f, 0.22f);
        }

        /// <summary>Livros em pé nas prateleiras (alturas das tábuas medidas no modelo), com vãos e cores variadas.</summary>
        public static void FillBooks(Transform shelf, Loc01Materials m, int seed, bool leaning = false)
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
                if (leaning) Lean(books, m.Books[(level * 2 + 1) % m.Books.Length], boardTop[level], z, gap[level] * 0.75f);
            }
        }

        /// <summary>Último livro da fileira, tombado sobre os outros.</summary>
        static void Lean(Transform books, Material mat, float boardTop, float z, float height)
        {
            const float angle = 17f, thick = 0.038f;
            float sin = Mathf.Sin(angle * Mathf.Deg2Rad), cos = Mathf.Cos(angle * Mathf.Deg2Rad);
            var book = Loc01Util.Box("Livro", books, new Vector3(0.02f, boardTop + (height * cos + thick * sin) / 2f, z + (height * sin + thick * cos) / 2f), new Vector3(0.2f, height, thick), mat);
            book.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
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
    }
}
