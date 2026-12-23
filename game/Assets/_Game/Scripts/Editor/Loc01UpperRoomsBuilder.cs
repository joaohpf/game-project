using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Banheiro e corredor do 2º andar (medidas em Loc01Plan). O banheiro só tem divisórias cortadas a 1 m em volta:
    /// o que passa dessa altura precisa ficar de pé sozinho, nada pendurado nelas.
    /// </summary>
    public static class Loc01UpperRoomsBuilder
    {
        public const string BathroomName = "Banheiro";
        public const string CorridorName = "Corredor";
        public const string ConsoleName = "AparadorCorredor";
        const float Y0 = Loc01Util.UpperFloorY;
        const float ConsoleHeight = 0.7f;

        public static Transform[] Build(Transform upper, Loc01Materials m)
        {
            var finish = Loc01KitchenFinish.Create(m);
            var bathroom = Loc01Util.Group(BathroomName, upper);
            BuildBathroom(bathroom, m, finish);
            BuildBathroomExtras(bathroom, m, finish);
            var corridor = Loc01Util.Group(CorridorName, upper);
            BuildCorridor(corridor, m);
            return new[] { bathroom, corridor };
        }

        static void BuildBathroom(Transform room, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            var r = Loc01Plan.Bathroom;
            // Meia parede de azulejo (0,95 m) nas paredes oeste e sul
            Loc01Util.Box("AzulejoOeste", room, new Vector3(r.xMin + 0.01f, Y0 + 0.475f, r.center.y), new Vector3(0.02f, 0.95f, r.height), m.Azulejo, false, false);
            Loc01Util.Box("AzulejoSul", room, new Vector3(r.center.x, Y0 + 0.475f, r.yMin + 0.01f), new Vector3(r.width, 0.95f, 0.02f), m.Azulejo, false, false);
            Loc01Util.Box("TapeteBanheiro", room, new Vector3(r.xMin + 1.15f, Y0 + 0.02f, r.yMin + 1.2f), new Vector3(0.8f, 0.03f, 0.55f), m.Curtain, false, false);

            // Vaso sanitário na parede oeste, de frente para o leste
            var wc = P.At(room, "VasoSanitario", r.xMin + 0.34f, Y0, r.yMax - 0.53f, 90f);
            Loc01Util.Box("Base", wc, new Vector3(0f, 0.18f, 0.1f), new Vector3(0.34f, 0.36f, 0.46f), m.Porcelain, false);
            Loc01Util.Box("Assento", wc, new Vector3(0f, 0.38f, 0.12f), new Vector3(0.38f, 0.04f, 0.5f), m.White, false);
            Loc01Util.Box("Caixa", wc, new Vector3(0f, 0.6f, -0.2f), new Vector3(0.4f, 0.42f, 0.18f), m.Porcelain, false);
            P.Solid(wc, 0f, 0.35f, 0.04f, 0.4f, 0.7f, 0.66f);

            // Pia de coluna na parede leste, de frente para o oeste, fora do giro da porta
            var sink = P.At(room, "PiaBanheiro", r.xMax - 0.21f, Y0, r.yMin + 1.15f, 270f);
            P.Cyl(sink, "Coluna", 0f, 0.4f, -0.05f, 0.07f, 0.8f, m.Porcelain);
            Loc01Util.Box("Bacia", sink, new Vector3(0f, 0.84f, 0f), new Vector3(0.5f, 0.12f, 0.38f), m.Porcelain, false);
            P.Cyl(sink, "Torneira", 0f, 0.95f, 0.12f, 0.015f, 0.1f, m.Inox);
            P.Cyl(sink, "Saboneteira", 0.18f, 0.91f, 0.08f, 0.04f, 0.02f, m.White);
            P.Cyl(sink, "CopoEscova", -0.18f, 0.95f, 0.08f, 0.03f, 0.1f, m.Glass);
            Loc01Util.Box("Escova", sink, new Vector3(-0.18f, 1.01f, -0.08f), new Vector3(0.01f, 0.12f, 0.01f), m.PaintBlue, false, false);
            P.Solid(sink, 0f, 0.45f, 0f, 0.5f, 0.9f, 0.38f);

            // Banheira no fundo (sul), com patinho
            var tub = P.At(room, "Banheira", r.xMin + 0.83f, Y0, r.yMin + 0.4f);
            Loc01Util.Box("Casco", tub, new Vector3(0f, 0.28f, 0f), new Vector3(1.6f, 0.56f, 0.76f), m.Porcelain, false);
            Loc01Util.Box("Agua", tub, new Vector3(0f, 0.55f, 0f), new Vector3(1.44f, 0.02f, 0.6f), m.Glass, false, false);
            P.Solid(tub, 0f, 0.28f, 0f, 1.6f, 0.56f, 0.76f);
            Loc01Props.Place("rubber_duck_toy", room, "PatinhoBorracha", new Vector3(r.xMin + 1.25f, Y0 + 0.57f, r.yMin + 0.35f), 20f, 0.1f);

            // Armário baixo no canto noroeste, com o espelho de pé em cima (a divisória é baixa: nada pendurado)
            var cab = P.At(room, "ArmarioBanheiro", r.xMin + 0.17f, Y0, r.yMax - 0.14f, 180f);
            Loc01Util.Box("Corpo", cab, new Vector3(0f, 0.4f, 0f), new Vector3(0.32f, 0.8f, 0.24f), k.Body, false);
            var doorSide = Loc01Util.Group("Frente", cab);
            doorSide.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Loc01KitchenFinish.Door(doorSide, k, 1, 0f, 0.4f, 0.3f, 0.7f, 0.12f, 1, 0.55f);
            P.Solid(cab, 0f, 0.4f, 0f, 0.32f, 0.8f, 0.24f);
            var mirror = Loc01Materials.Plain("M_Loc01_EspelhoArmario", new Color(0.72f, 0.8f, 0.84f), 0.95f, 0.2f);
            var glass = P.At(room, "EspelhoBanheiro", r.xMin + 0.17f, Y0 + 0.8f, r.yMax - 0.04f);
            Loc01Util.Box("Moldura", glass, new Vector3(0f, 0.26f, 0f), new Vector3(0.3f, 0.52f, 0.03f), k.Table, false);
            Loc01Util.Box("Vidro", glass, new Vector3(0f, 0.26f, -0.018f), new Vector3(0.24f, 0.46f, 0.008f), mirror, false, false);

            Loc01BedroomBuilder.AddLamp(room, "LuzBanheiro", new Vector3(r.center.x, Y0 + 2.4f, r.center.y), new Color(1f, 0.96f, 0.9f), 1f, 3.2f, false);
            Loc01DetailBuilder.Switch(room, m, new Vector3(Loc01Plan.BathroomDoorX - 0.72f, Y0 + 0.9f, r.yMax - 0.005f), 180f);
        }

        /// <summary>Toalheiro com toalhas, cortina da banheira em suportes de pé, lixeira e papel higiênico.</summary>
        static void BuildBathroomExtras(Transform room, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            var r = Loc01Plan.Bathroom;
            float wall = r.xMin, towels = r.yMin + 1.12f;
            Loc01Util.Box("Toalheiro", room, new Vector3(wall + 0.06f, Y0 + 0.92f, towels), new Vector3(0.03f, 0.03f, 0.55f), k.Brass, false, false);
            var blue = Loc01Materials.Plain("M_Loc01_ToalhaAzul", new Color(0.3f, 0.5f, 0.72f), 0.05f);
            var pink = Loc01Materials.Plain("M_Loc01_ToalhaRosa", new Color(0.86f, 0.55f, 0.58f), 0.05f);
            Loc01Util.Box("ToalhaBanho", room, new Vector3(wall + 0.06f, Y0 + 0.64f, towels - 0.1f), new Vector3(0.04f, 0.55f, 0.28f), blue, false, false);
            Loc01Util.Box("ToalhaRosto", room, new Vector3(wall + 0.06f, Y0 + 0.72f, towels + 0.17f), new Vector3(0.04f, 0.38f, 0.18f), pink, false, false);

            float rail = r.yMin + 0.8f, x0 = wall + 0.05f, x1 = wall + 1.62f;
            Loc01Util.Box("VaraBox", room, new Vector3((x0 + x1) / 2f, Y0 + 1.85f, rail), new Vector3(x1 - x0, 0.02f, 0.02f), m.Inox, false, false);
            foreach (float x in new[] { x0, x1 })
                Loc01Util.Box("PosteBox", room, new Vector3(x, Y0 + 0.925f, rail), new Vector3(0.025f, 1.85f, 0.025f), m.Inox, false, false);
            Loc01Util.Box("CortinaBox", room, new Vector3(x0 + 0.24f, Y0 + 1.02f, rail), new Vector3(0.42f, 1.64f, 0.02f), m.Curtain, false, false);

            P.Cyl(room, "LixeiraBanheiro", r.xMax - 0.17f, Y0 + 0.15f, -(r.yMin + 0.35f), 0.11f, 0.3f, m.White);
            P.Cyl(room, "PapelHigienico", wall + 0.07f, Y0 + 0.62f, -(r.yMax - 0.88f), 0.05f, 0.1f, m.White).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        /// <summary>Corredor (quadros e plantas vão no hall da escada: as paredes do corredor são baixas) e o hall a noroeste.</summary>
        static void BuildCorridor(Transform room, Loc01Materials m)
        {
            var r = Loc01Plan.Corridor;
            var hall = Loc01Plan.Hall;
            float mid = r.center.y, north = hall.yMax;
            Loc01Util.Box("Passadeira", room, new Vector3(-2.7f, Y0 + 0.008f, mid), new Vector3(7.2f, 0.016f, 0.7f), m.RugKitchen, false, false);
            Loc01Props.Place("hanging_picture_frame_02", room, "QuadroCorredor", new Vector3(-7f, Y0 + 1.45f, north - 0.02f), 180f, 0.5f);
            Loc01Props.Place("hanging_picture_frame_01", room, "QuadroCorredor2", new Vector3(-6.2f, Y0 + 1.4f, north - 0.02f), 180f, 0.55f);
            // Aparador na ponta leste do corredor (depois da última porta): não estreita a passagem
            var console = Loc01Props.Place("ClassicConsole_01", room, ConsoleName, new Vector3(r.xMax - 0.25f, Y0, mid), 270f, ConsoleHeight, true);
            var b = Loc01Props.Bounds(console.gameObject);
            console.position += Vector3.right * (r.xMax - 0.02f - b.max.x);
            float x = console.position.x, top = Y0 + ConsoleHeight;
            Loc01Props.Place("standing_picture_frame_01", room, "RetratoAparador1", new Vector3(x, top, mid + 0.3f), 250f, 0.24f);
            Loc01Props.Place("standing_picture_frame_02", room, "RetratoAparador2", new Vector3(x + 0.04f, top, mid + 0.08f), 280f, 0.26f);
            Loc01Props.Place("ceramic_vase_03", room, "VasoAparador", new Vector3(x, top, mid - 0.3f), 0f, 0.36f);
            Loc01Props.NoShadows(Loc01Props.Place("alarm_clock_01", room, "RelogioAparador", new Vector3(x - 0.04f, top, mid - 0.08f), 270f, 0.14f));
            Loc01Util.Box("ChavesBandeja", room, new Vector3(x - 0.12f, top + 0.01f, mid + 0.18f), new Vector3(0.1f, 0.02f, 0.16f), m.Gold, false, false);
            Loc01Props.Place("potted_plant_04", room, "PlantaCorredor", new Vector3(hall.xMin + 0.28f, Y0, north - 0.26f), 0f, 0.6f, true);
            Loc01Props.Place("wicker_basket_01", room, "CestaSapatos", new Vector3(hall.xMax - 0.65f, Y0, north - 0.33f), 0f, 0.16f, true);
            Loc01BedroomBuilder.AddLamp(room, "LuzHall", new Vector3(hall.center.x, Y0 + 2.3f, north - 0.9f), new Color(1f, 0.8f, 0.55f), 0.9f, 3f, false);
            Loc01BedroomBuilder.AddLamp(room, "LuzCorredor", new Vector3(-3.6f, Y0 + 2.3f, mid), new Color(1f, 0.8f, 0.55f), 1.3f, 3.4f, false);
            Loc01BedroomBuilder.AddLamp(room, "LuzAparador", new Vector3(r.xMax - 0.5f, Y0 + 1.5f, mid), new Color(1f, 0.75f, 0.45f), 0.9f, 2.6f, false);
        }
    }
}
