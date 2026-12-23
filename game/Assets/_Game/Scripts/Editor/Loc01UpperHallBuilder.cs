using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Sala íntima do 2º andar (o hall grande, sudeste): sofá pequeno de frente para o rack com TV, tapete, mesa de centro com café e pastas,
    /// poltrona com manta e luminária de pé, estante com livros e poucas caixas da mudança num canto. O escritório do Daniel (escrivaninha,
    /// quadro de cortiça) fica em Loc01UpperStudyBuilder. Móveis altos ficam no lado norte; os da borda sul/leste (paredes cortadas a 1 m) são baixos.
    /// Corredor livre: z -0,05 a 1,4 (não entra móvel além de 0,3 m da parede).
    /// </summary>
    public static class Loc01UpperHallBuilder
    {
        public const string HallName = "SalaIntima";
        public const string SofaName = "SofaPequeno";
        public const string ArmchairName = "Poltrona";
        public const string TvName = "TVSalaIntima";
        public const string BookshelfName = "EstanteSala";
        public const string CoffeeTableName = "MesaDeCentro";
        const float Y0 = Loc01Util.UpperFloorY;

        public static void Build(Transform upper, Loc01Materials m)
        {
            var room = Loc01Util.Group(HallName, upper);
            Loc01Util.Box("TapeteSala", room, new Vector3(-2.0f, Y0 + 0.008f, -2.4f), new Vector3(3.2f, 0.016f, 2.4f), m.RugLiving, false, false);
            BuildSofaCorner(room, m);
            BuildTvRack(room, m);
            BuildArmchair(room, m);
            BuildBookshelf(room, m);
            BuildBoxesCorner(room, m);
            Loc01Props.Place("potted_plant_02", room, "PlantaSala", new Vector3(0.4f, Y0, -4.3f), 0f, 0.95f, true);
            Loc01Props.Place("wicker_basket_02", room, "CestoDeRoupa", new Vector3(-0.35f, Y0, -4.3f), 20f, 0.4f, true);
            Loc01BedroomBuilder.AddLamp(room, "LuzSalaIntima", new Vector3(-1.5f, Y0 + 2.3f, -2.3f), new Color(1f, 0.78f, 0.5f), 1.5f, 5f, false);
        }

        static void BuildSofaCorner(Transform room, Loc01Materials m)
        {
            Loc01Props.Place("sofa_02", room, SofaName, new Vector3(-2.0f, Y0, -4.1f), 0f, 0.78f, true);
            Loc01Props.Place("throw_pillows_01", room, "AlmofadasSofa", new Vector3(-2.65f, Y0 + 0.4f, -4.2f), 10f, 0.24f);
            // Mesa de centro com café, pastas de caso e controle remoto
            var table = Loc01Props.Place("small_wooden_table_01", room, CoffeeTableName, new Vector3(-2.0f, Y0, -2.7f), 0f, 0.42f, true);
            float top = Y0 + 0.42f;
            Loc01Util.Box("PastaCasoAberta", room, new Vector3(-2.15f, top + 0.012f, -2.7f), new Vector3(0.32f, 0.02f, 0.24f), m.Cardboard, false, false).transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            Loc01Util.Box("FolhasCaso", room, new Vector3(-2.1f, top + 0.03f, -2.68f), new Vector3(0.22f, 0.012f, 0.3f), m.White, false, false).transform.localRotation = Quaternion.Euler(0f, 8f, 0f);
            P.Cyl(room, "Caneca", -1.82f, top + 0.045f, 2.7f, 0.04f, 0.09f, m.Ceramic);
            Loc01Util.Box("ControleRemoto", room, new Vector3(-1.95f, top + 0.01f, -2.9f), new Vector3(0.05f, 0.02f, 0.16f), m.Black, false, false);
        }

        /// <summary>Rack baixo com TV pequena e rádio, de frente para o sul (e para o sofá). A luz azulada da TV é bem fraca.</summary>
        static void BuildTvRack(Transform room, Loc01Materials m)
        {
            var rack = P.At(room, "RackTV", -2.0f, Y0, -0.5f);
            Loc01Util.Box("Corpo", rack, new Vector3(0f, 0.25f, 0f), new Vector3(1.5f, 0.5f, 0.42f), m.WoodDark, false);
            Loc01Util.Box("Tampo", rack, new Vector3(0f, 0.51f, 0f), new Vector3(1.56f, 0.03f, 0.46f), m.WoodLight, false);
            foreach (float x in new[] { -0.37f, 0.37f })
            {
                Loc01Util.Box("PortaRack", rack, new Vector3(x, 0.25f, -0.215f), new Vector3(0.68f, 0.4f, 0.015f), m.WoodLight, false, false);
                Loc01Util.Box("PuxadorRack", rack, new Vector3(x * 0.2f, 0.3f, -0.228f), new Vector3(0.02f, 0.1f, 0.015f), m.Gold, false, false);
            }
            P.Solid(rack, 0f, 0.27f, 0f, 1.56f, 0.54f, 0.46f);
            Loc01Props.Place("Television_01", room, TvName, new Vector3(-1.75f, Y0 + 0.525f, -0.5f), 180f, 0.4f);
            Loc01Props.Place("boombox", room, "RadioRack", new Vector3(-2.55f, Y0 + 0.525f, -0.5f), 180f, 0.2f);
            Loc01Props.Place("ceramic_vase_02", room, "VasoSala", new Vector3(-1.4f, Y0 + 0.525f, -0.5f), 0f, 0.2f);
            Loc01BedroomBuilder.AddLamp(room, "LuzTV", new Vector3(-1.75f, Y0 + 0.9f, -1.0f), new Color(0.55f, 0.7f, 1f), 0.6f, 2.8f, false);
        }

        static void BuildArmchair(Transform room, Loc01Materials m)
        {
            // Frente para oeste-sudoeste, de olho na TV; manta dobrada no encosto e no assento
            Loc01Props.Place("ArmChair_01", room, ArmchairName, new Vector3(1.05f, Y0, -1.6f), 280f, 0.95f, true);
            var manta = Loc01Util.Box("MantaPoltrona", room, new Vector3(1.0f, Y0 + 0.5f, -1.55f), new Vector3(0.62f, 0.05f, 0.5f), m.Blanket, false, false);
            manta.transform.localRotation = Quaternion.Euler(0f, 10f, 0f);
            var dobra = Loc01Util.Box("MantaEncosto", room, new Vector3(1.32f, Y0 + 0.78f, -1.6f), new Vector3(0.08f, 0.5f, 0.6f), m.Blanket, false, false);
            dobra.transform.localRotation = Quaternion.Euler(0f, 10f, -8f);
            // Luminária de pé ao lado, com a cúpula acesa
            var lamp = P.At(room, "LuminariaDePe", 1.3f, Y0, -0.6f);
            P.Cyl(lamp, "Base", 0f, 0.02f, 0f, 0.16f, 0.04f, m.DarkMetal);
            P.Cyl(lamp, "Haste", 0f, 0.8f, 0f, 0.015f, 1.5f, m.Gold);
            var shade = Loc01Materials.Plain("M_Loc01_CupulaLuminaria", new Color(0.95f, 0.85f, 0.65f), 0.1f);
            shade.EnableKeyword("_EMISSION");
            shade.SetColor("_EmissionColor", new Color(1.4f, 0.95f, 0.5f));
            P.Cyl(lamp, "Cupula", 0f, 1.6f, 0f, 0.17f, 0.26f, shade);
            P.Solid(lamp, 0f, 0.8f, 0f, 0.35f, 1.7f, 0.35f);
            Loc01BedroomBuilder.AddLamp(room, "LuzLuminariaDePe", new Vector3(1.3f, Y0 + 1.5f, -0.6f), new Color(1f, 0.74f, 0.42f), 2.2f, 5.5f, false);
                    }

        /// <summary>Estante alta no limite norte da sala (de frente para o sul), com livros em pé nas tábuas e enciclopédias em cima.</summary>
        static void BuildBookshelf(Transform room, Loc01Materials m)
        {
            // Grupo girado 90: o eixo X local aponta para o sul (a frente do modelo, girado 90 no grupo, olha para +X local)
            var g = P.At(room, BookshelfName, -4.6f, Y0, -0.55f, 90f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteModelo", Vector3.zero, 90f, 1.9f);
            P.FitCollider(g);
            float[] boardTop = { 0.10f, 0.355f, 0.61f, 0.88f, 1.17f, 1.53f };
            float[] gap = { 0.24f, 0.24f, 0.25f, 0.27f, 0.33f, 0.33f };
            var rnd = new System.Random(21);
            var books = Loc01Util.Group("Livros", g);
            for (int level = 0; level < boardTop.Length; level++)
            {
                if (level == 4) continue;
                float z = -0.5f + (float)rnd.NextDouble() * 0.1f, end = 0.42f;
                while (z < end)
                {
                    float thick = 0.03f + (float)rnd.NextDouble() * 0.035f, h = gap[level] * (0.6f + (float)rnd.NextDouble() * 0.35f);
                    Loc01Util.Box("Livro", books, new Vector3(0.02f, boardTop[level] + h / 2f, z + thick / 2f), new Vector3(0.2f, h, thick), m.Books[rnd.Next(m.Books.Length)]);
                    z += thick + 0.002f;
                    if (rnd.NextDouble() < 0.12) z += 0.08f;
                }
            }
            Loc01Props.Place("book_encyclopedia_set_01", room, "EnciclopediasEstante", new Vector3(-4.4f, Y0 + 1.9f, -0.55f), 180f, 0.22f);
        }

        /// <summary>Poucas caixas da mudança, no canto sudeste (a casa já está quase toda arrumada).</summary>
        static void BuildBoxesCorner(Transform room, Loc01Materials m)
        {
            float[] xs = { 1.15f, 1.45f, 1.3f };
            float[] zs = { -4.15f, -4.15f, -3.6f };
            for (int i = 0; i < xs.Length; i++)
                Loc01Props.Place("cardboard_box_01", room, "CaixaMudanca" + (i + 1), new Vector3(xs[i], Y0, zs[i]), 15f * i, 0.4f, true);
            Loc01Props.Place("cardboard_box_01", room, "CaixaEmpilhada", new Vector3(1.3f, Y0 + 0.4f, -4.15f), -8f, 0.36f);
        }
    }
}
