using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Móveis da cozinha (cozinha.tscn do Godot). Posições copiadas (coordenadas do Godot, z invertido na Unity);
    /// geladeira, balcões, pia, armários e mesa em primitivas texturizadas; fogão, cadeiras e objetos em modelos do Poly Haven.
    /// </summary>
    public static class Loc01KitchenBuilder
    {
        public const string FridgeName = "Geladeira";
        public const string StoveName = "Fogao";
        public const string TableName = "MesaCozinha";
        // Mesa no lugar antigo da escada (centro x -7,8; z -1,9), girada 90 graus (lado comprido no eixo z).
        // A escada agora fica colada na parede oeste (x -11,7..-10,7): sobra mais de 1,4 m livre entre a lateral dela e as cadeiras.
        public const float TableX = -7.8f;
        public const float TableGz = 1.9f;
        public const float StairClearance = 0.9f; // folga mínima exigida entre a mesa/cadeiras e a lateral da escada

        public static void Build(Transform moveis, Loc01Materials m)
        {
            BuildFridge(moveis, m);
            Counter(moveis, m, "BalcaoEsquerdo", -9.95f, 1.4f, m.WoodDark, 2);
            Counter(moveis, m, "BalcaoDireito", -6.63f, 1.05f, m.WoodDark, 2);
            BuildSink(moveis, m);
            BuildStove(moveis, m);
            BuildUpperCabinets(moveis, m);
            BuildTable(moveis, m);
            BuildTrash(moveis, m);
            BuildItems(moveis, m);
        }

        public const string FridgeHingeName = "PivotePortaInferior";
        public const string FridgeUpperHingeName = "PivotePortaSuperior";
        public const string FridgeBeerName = "CervejaGeladeira";

        /// <summary>
        /// Geladeira oca (laterais, teto, fundo e prateleiras) para a porta de baixo abrir de verdade (HingedDoor, pivô na dobradiça
        /// esquerda) e mostrar o interior com a garrafa de cerveja. A porta de cima fica fechada.
        /// </summary>
        static void BuildFridge(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, FridgeName, -11.3f, -4.3f);
            P.GBox(g, "Base", 0f, 0.04f, 0f, 0.86f, 0.08f, 0.76f, m.Black);
            P.GBox(g, "Costas", 0f, 0.95f, -0.38f, 0.9f, 1.9f, 0.04f, m.Inox);
            P.GBox(g, "LadoEsquerdo", -0.43f, 0.95f, 0f, 0.04f, 1.9f, 0.8f, m.Inox);
            P.GBox(g, "LadoDireito", 0.43f, 0.95f, 0f, 0.04f, 1.9f, 0.8f, m.Inox);
            P.GBox(g, "Teto", 0f, 1.88f, 0f, 0.9f, 0.04f, 0.8f, m.Inox);
            P.GBox(g, "FundoInterno", 0f, 0.95f, -0.355f, 0.82f, 1.76f, 0.01f, m.White);
            P.GBox(g, "Piso", 0f, 0.1f, 0f, 0.82f, 0.04f, 0.72f, m.White);
            foreach (float y in new[] { 0.45f, 0.8f, 1.15f })
                P.GBox(g, "Prateleira", 0f, y, 0f, 0.82f, 0.015f, 0.7f, m.White);

            // Garrafa de cerveja na prateleira do meio (some quando o Daniel a pega)
            var beerMat = Loc01Util.GetMaterial("M_Cerveja", null, new Color(0.32f, 0.17f, 0.05f), Vector2.one, 0.6f);
            var beer = Loc01Util.Group(FridgeBeerName, g);
            P.Cyl(beer, "Corpo", 0.12f, 0.8f + 0.1f, 0.15f, 0.032f, 0.18f, beerMat);
            P.Cyl(beer, "Gargalo", 0.12f, 0.8f + 0.235f, 0.15f, 0.014f, 0.09f, beerMat);
            P.Cyl(beer, "Tampinha", 0.12f, 0.8f + 0.285f, 0.15f, 0.017f, 0.012f, m.Gold);

            Loc01FridgeContents.Build(g, m);

            BuildFridgeDoor(g, m, "PortaInferior", FridgeHingeName, 0.65f, 1.2f, 0.80f, 0.5f);
            BuildFridgeDoor(g, m, "PortaSuperior", FridgeUpperHingeName, 1.55f, 0.6f, 1.55f, 0.4f);
            Loc01FridgeNotes.Build(g.Find(FridgeUpperHingeName)); // bilhetes presos na porta (filhos do pivô da porta de cima)
            P.GBox(g, "DivisaoPortas", 0f, 1.26f, 0.41f, 0.88f, 0.02f, 0.02f, m.Black);

            // Só a porta de baixo abre
            var door = g.gameObject.AddComponent<Game.Props.HingedDoor>();
            var so = new UnityEditor.SerializedObject(door);
            so.FindProperty("pivot").objectReferenceValue = g.Find(FridgeHingeName);
            so.FindProperty("openAngle").floatValue = 105f;
            so.ApplyModifiedPropertiesWithoutUndo();
            P.Collider(g, 0f, 0.95f, 0f, 0.9f, 1.9f, 0.8f);
        }

        /// <summary>Porta presa a um pivô na dobradiça esquerda (x -0,43, na frente da geladeira). Posições em coordenadas do Godot.</summary>
        static void BuildFridgeDoor(Transform fridge, Loc01Materials m, string name, string hingeName, float centerY, float height, float handleY, float handleHeight)
        {
            var hinge = Loc01Util.Group(hingeName, fridge);
            hinge.localPosition = new Vector3(-0.43f, 0f, -0.405f);
            Loc01Util.Box(name, hinge, new Vector3(0.43f, centerY, 0f), new Vector3(0.86f, height, 0.02f), m.Inox);
            Loc01Util.Box("Puxador", hinge, new Vector3(0.75f, handleY, -0.025f), new Vector3(0.04f, handleHeight, 0.04f), m.Black);
        }

        /// <summary>Balcão de baixo: corpo, tampo, portas e puxadores. 'doors' = número de portas na frente.</summary>
        static Transform Counter(Transform moveis, Loc01Materials m, string name, float x, float width, Material top, int doors)
        {
            var g = P.Furniture(moveis, name, x, -4.5f);
            P.GBox(g, "Rodape", 0f, 0.04f, 0f, width - 0.04f, 0.08f, 0.64f, m.Black);
            P.GBox(g, "Armario", 0f, 0.47f, 0f, width, 0.78f, 0.7f, m.WoodLight);
            P.GBox(g, "Tampo", 0f, 0.88f, 0.01f, width + 0.02f, 0.06f, 0.74f, top);
            float doorW = (width - 0.1f) / doors;
            for (int i = 0; i < doors; i++)
            {
                float dx = -width / 2f + 0.05f + doorW * (i + 0.5f);
                P.GBox(g, "Porta" + (i + 1), dx, 0.47f, 0.355f, doorW - 0.02f, 0.7f, 0.02f, m.WoodDark);
                float hx = dx + (i % 2 == 0 ? 1 : -1) * (doorW / 2f - 0.1f);
                P.GBox(g, "Puxador" + (i + 1), hx, 0.72f, 0.38f, 0.025f, 0.12f, 0.025f, m.Black);
            }
            P.Collider(g, 0f, 0.45f, 0f, width, 0.9f, 0.7f);
            return g;
        }

        static void BuildSink(Transform moveis, Loc01Materials m)
        {
            var g = Counter(moveis, m, "Pia", -8.7f, 1.2f, m.Inox, 2);
            P.GBox(g, "Cuba", 0f, 0.915f, 0.02f, 0.8f, 0.02f, 0.45f, m.DarkMetal);
            P.GBox(g, "RalosCuba", 0f, 0.93f, 0.02f, 0.78f, 0.005f, 0.43f, m.Black);
            P.Cyl(g, "Torneira", 0f, 1.05f, -0.25f, 0.025f, 0.3f, m.Inox);
            P.GBox(g, "BicaTorneira", 0f, 1.19f, -0.15f, 0.04f, 0.04f, 0.22f, m.Inox);
            P.GBox(g, "RegistroEsquerdo", -0.12f, 0.96f, -0.25f, 0.05f, 0.05f, 0.05f, m.Inox);
            P.GBox(g, "RegistroDireito", 0.12f, 0.96f, -0.25f, 0.05f, 0.05f, 0.05f, m.Inox);
        }

        static void BuildStove(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, StoveName, -7.63f, -4.5f);
            // Fogão do Poly Haven (0,5 m de largura) dentro do vão de 0,95 m do Godot, com balcões de enchimento dos lados
            Loc01Props.Place("electric_stove", g, "ModeloFogao", Vector3.zero, 180f, 0.9f);
            foreach (float side in new[] { -1f, 1f })
            {
                P.GBox(g, "Enchimento", side * 0.37f, 0.45f, 0f, 0.21f, 0.86f, 0.68f, m.WoodLight);
                P.GBox(g, "TampoEnchimento", side * 0.37f, 0.88f, 0.01f, 0.23f, 0.06f, 0.74f, m.WoodDark);
            }
            P.Collider(g, 0f, 0.45f, 0f, 0.95f, 0.9f, 0.7f);
        }

        static void BuildUpperCabinets(Transform moveis, Loc01Materials m)
        {
            // Azulejo atrás da bancada, do tampo até os armários de cima
            P.GBox(moveis, "Azulejos", -8.35f, 1.25f, -4.84f, 4.6f, 0.69f, 0.03f, m.Azulejo);
            UpperCabinet(moveis, m, "ArmarioAltoEsquerdo", -9.5f, 2.3f, 3);
            // Suposição: 1,0 m (no Godot 1,4 m) para não entrar na coifa
            UpperCabinet(moveis, m, "ArmarioAltoDireito", -6.6f, 1.0f, 2);

            var hood = P.Furniture(moveis, "Coifa", -7.63f, -4.55f);
            P.GBox(hood, "Corpo", 0f, 1.7f, 0f, 0.9f, 0.3f, 0.6f, m.Inox);
            P.GBox(hood, "Aba", 0f, 1.54f, 0.04f, 0.9f, 0.04f, 0.64f, m.DarkMetal);
            P.GBox(hood, "Chamine", 0f, 2.3f, -0.1f, 0.3f, 0.9f, 0.25f, m.Inox);
        }

        static void UpperCabinet(Transform moveis, Loc01Materials m, string name, float x, float width, int doors)
        {
            var g = P.Furniture(moveis, name, x, -4.65f);
            P.GBox(g, "Corpo", 0f, 1.95f, 0f, width, 0.7f, 0.4f, m.WoodLight);
            float doorW = width / doors;
            for (int i = 0; i < doors; i++)
            {
                float dx = -width / 2f + doorW * (i + 0.5f);
                P.GBox(g, "Porta" + (i + 1), dx, 1.95f, 0.205f, doorW - 0.04f, 0.62f, 0.02f, m.WoodDark);
                P.GBox(g, "Puxador" + (i + 1), dx + (i % 2 == 0 ? 1 : -1) * (doorW / 2f - 0.1f), 1.7f, 0.23f, 0.025f, 0.1f, 0.025f, m.Black);
            }
            P.Collider(g, 0f, 1.95f, 0f, width, 0.7f, 0.4f);
        }

        static void BuildTable(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, TableName, TableX, TableGz, 90f); // tampo 1,5 x 0,9 (x local vira z do mundo)
            P.GBox(g, "Tampo", 0f, 0.75f, 0f, 1.5f, 0.06f, 0.9f, m.WoodLight);
            P.GBox(g, "Toalha", 0f, 0.783f, 0f, 1.0f, 0.008f, 0.76f, m.Fabric);
            P.GBox(g, "TravessaFrente", 0f, 0.68f, 0.37f, 1.3f, 0.08f, 0.04f, m.WoodDark);
            P.GBox(g, "TravessaTras", 0f, 0.68f, -0.37f, 1.3f, 0.08f, 0.04f, m.WoodDark);
            foreach (float sx in new[] { -0.65f, 0.65f })
                foreach (float sz in new[] { -0.35f, 0.35f })
                    P.Cyl(g, "Perna", sx, 0.36f, sz, 0.04f, 0.72f, m.WoodDark);
            P.Collider(g, 0f, 0.39f, 0f, 1.5f, 0.78f, 0.9f);

            // Três cadeiras: duas do lado oeste e uma na ponta sul
            Chair(moveis, "Cadeira1", TableX - 0.95f, TableGz - 0.35f, 90f);   // oeste, olha para o leste
            Chair(moveis, "Cadeira2", TableX - 0.95f, TableGz + 0.35f, 90f);
            Chair(moveis, "Cadeira3", TableX, TableGz + 1.05f, 0f);            // ponta sul, olha para o norte
        }

        static void Chair(Transform moveis, string name, float x, float gz, float heading)
        {
            Loc01Props.Place("dining_chair_02", moveis, name, P.G(x, 0f, gz), heading, 0.9f, true);
        }

        static void BuildTrash(Transform moveis, Loc01Materials m)
        {
            var g = P.Furniture(moveis, "Lixeira", -11.45f, -2.55f); // junto da parede oeste, ao norte da escada (o canto sul agora é a entrada dela)
            P.Cyl(g, "Corpo", 0f, 0.3f, 0f, 0.25f, 0.6f, m.DarkMetal);
            P.Cyl(g, "Tampa", 0f, 0.62f, 0f, 0.26f, 0.04f, m.Inox);
            P.GBox(g, "Pedal", 0f, 0.04f, 0.27f, 0.12f, 0.03f, 0.08f, m.Black);
            P.Collider(g, 0f, 0.32f, 0f, 0.5f, 0.64f, 0.5f);
        }

        /// <summary>Objetos de cena em cima dos móveis (tampos a 0,91 m), cesto, tapete e coisas na parede.</summary>
        static void BuildItems(Transform moveis, Loc01Materials m)
        {
            var rug = P.Furniture(moveis, "TapeteCozinha", -8.7f, -3.55f);
            P.GBox(rug, "PanoDoTapete",0f, 0.012f, 0f, 1.4f, 0.024f, 0.7f, m.RugKitchen);

            Loc01Props.Place("pot_enamel_01", moveis, "PanelaFogao", P.G(-7.63f, 0.91f, -4.5f), 180f, 0.2f);
            Loc01Props.Place("jug_01", moveis, "Jarra", P.G(-10.35f, 0.91f, -4.45f), 180f, 0.24f);
            Loc01Props.Place("wooden_cutting_board", moveis, "TabuaCorte", P.G(-9.7f, 0.91f, -4.45f), 180f, 0.03f);
            Loc01Props.Place("vintage_microwave", moveis, "Microondas", P.G(-6.63f, 0.91f, -4.45f), 180f, 0.3f);
            Loc01Props.Place("brass_pan_01", moveis, "FrigideiraLatao", P.G(-9.1f, 0.91f, -4.6f), 180f, 0.06f);

            Loc01Props.Place("wooden_bowl_01", moveis, "Fruteira", P.G(TableX, 0.79f, TableGz - 0.35f), 0f, 0.1f);
            Loc01Props.Place("tea_set_01", moveis, "ServicoDeCha", P.G(TableX, 0.79f, TableGz + 0.3f), 0f, 0.1f);
            Loc01Props.Place("wicker_basket_01", moveis, "Cesto", P.G(-11.45f, 0f, -0.9f), 90f, 0.22f);
        }
    }
}
