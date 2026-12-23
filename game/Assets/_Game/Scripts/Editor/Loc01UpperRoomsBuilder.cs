using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Banheiro (ao sul, a leste do vão da escada) e corredor do 2º andar. A sala íntima e o escritório (sudeste) ficam em Loc01UpperHallBuilder e Loc01UpperStudyBuilder.</summary>
    public static class Loc01UpperRoomsBuilder
    {
        public const string BathroomName = "Banheiro";
        public const string CorridorName = "Corredor";
        public const string ConsoleName = "AparadorCorredor";
        const float Y0 = Loc01Util.UpperFloorY;
        const float ConsoleHeight = 0.7f;

        public static void Build(Transform upper, Loc01Materials m)
        {
            var bathroom = Loc01Util.Group(BathroomName, upper);
            bathroom.localPosition = new Vector3(Loc01UpperBuilder.BathroomShiftX, 0f, 0f); // montado em x -11,7..-8,6, depois movido para leste (a escada ocupa a faixa da parede oeste)
            BuildBathroom(bathroom, m);
            BuildCorridor(Loc01Util.Group(CorridorName, upper), m);
            Loc01UpperHallBuilder.Build(upper, m);
            Loc01UpperStudyBuilder.Build(upper, m);
        }

        static void BuildBathroom(Transform room, Loc01Materials m)
        {
            // Meia parede de azulejo (0,95 m, abaixo do peitoril das janelas) nas paredes externas
            Loc01Util.Box("AzulejoOeste", room, new Vector3(-11.68f, Y0 + 0.475f, -2.35f), new Vector3(0.02f, 0.95f, 4.4f), m.Azulejo, false, false);
            Loc01Util.Box("AzulejoSul", room, new Vector3(-10.1f, Y0 + 0.475f, -4.58f), new Vector3(3.2f, 0.95f, 0.02f), m.Azulejo, false, false);
            Loc01Util.Box("TapeteBanheiro", room, new Vector3(-10.0f, Y0 + 0.02f, -2.3f), new Vector3(0.9f, 0.03f, 0.6f), m.Curtain, false, false);

            // Vaso sanitário na parede oeste, de frente para o leste
            var wc = P.At(room, "VasoSanitario", -11.35f, Y0, -1.0f, 90f);
            Loc01Util.Box("Base", wc, new Vector3(0f, 0.18f, 0.1f), new Vector3(0.34f, 0.36f, 0.46f), m.Porcelain, false);
            Loc01Util.Box("Assento", wc, new Vector3(0f, 0.38f, 0.12f), new Vector3(0.38f, 0.04f, 0.5f), m.White, false);
            Loc01Util.Box("Caixa", wc, new Vector3(0f, 0.6f, -0.2f), new Vector3(0.4f, 0.42f, 0.18f), m.Porcelain, false);
            P.Solid(wc, 0f, 0.35f, 0f, 0.4f, 0.7f, 0.7f);
            Loc01Props.Place("ornate_mirror_01", room, "EspelhoBanheiro", new Vector3(-11.67f, Y0 + 1.2f, -2.6f), 90f, 0.75f);

            // Pia de coluna na divisória leste, de frente para o oeste
            var sink = P.At(room, "PiaBanheiro", -8.95f, Y0, -3.4f, 270f);
            P.Cyl(sink, "Coluna", 0f, 0.4f, -0.05f, 0.07f, 0.8f, m.Porcelain);
            Loc01Util.Box("Bacia", sink, new Vector3(0f, 0.84f, 0f), new Vector3(0.5f, 0.12f, 0.38f), m.Porcelain, false);
            P.Cyl(sink, "Torneira", 0f, 0.95f, -0.12f, 0.015f, 0.1f, m.Inox);
            P.Solid(sink, 0f, 0.45f, 0f, 0.5f, 0.9f, 0.4f);

            // Banheira no canto sul, com patinho
            var tub = P.At(room, "Banheira", -10.7f, Y0, -4.15f);
            Loc01Util.Box("Casco", tub, new Vector3(0f, 0.28f, 0f), new Vector3(1.6f, 0.56f, 0.78f), m.Porcelain, false);
            Loc01Util.Box("Agua", tub, new Vector3(0f, 0.55f, 0f), new Vector3(1.44f, 0.02f, 0.62f), m.Glass, false, false);
            P.Solid(tub, 0f, 0.28f, 0f, 1.6f, 0.56f, 0.78f);
            Loc01Props.Place("rubber_duck_toy", room, "PatinhoBorracha", new Vector3(-10.3f, Y0 + 0.57f, -4.2f), 20f, 0.1f);
            Loc01BedroomBuilder.AddLamp(room, "LuzBanheiro", new Vector3(-10.2f, Y0 + 2.4f, -2.3f), new Color(0.95f, 0.95f, 1f), 1.2f, 3.6f, false);
            Loc01DetailBuilder.Switch(room, m, new Vector3(-10.1f, Y0 + 1.2f, -0.12f), 180f);
            BuildBathroomExtras(room, m);
        }

        /// <summary>Armário de parede com espelho, toalheiro com toalhas, cortina de box, saboneteira, escova e cesto de lixo.</summary>
        static void BuildBathroomExtras(Transform room, Loc01Materials m)
        {
            var mirror = Loc01Materials.Plain("M_Loc01_EspelhoArmario", new Color(0.72f, 0.8f, 0.84f), 0.95f, 0.2f);
            var cab = P.At(room, "ArmarioBanheiro", -11.58f, Y0 + 1.6f, -0.9f, 90f);
            Loc01Util.Box("Corpo", cab, new Vector3(0f, 0f, 0f), new Vector3(0.55f, 0.65f, 0.16f), m.White, false);
            Loc01Util.Box("PortaEspelhada", cab, new Vector3(0f, 0f, 0.085f), new Vector3(0.5f, 0.6f, 0.012f), mirror, false, false);
            // Toalheiro com duas toalhas
            Loc01Util.Box("Toalheiro", room, new Vector3(-11.6f, Y0 + 1.15f, -3.3f), new Vector3(0.05f, 0.03f, 0.75f), m.Inox, false, false);
            var blue = Loc01Materials.Plain("M_Loc01_ToalhaAzul", new Color(0.3f, 0.5f, 0.72f), 0.05f);
            var pink = Loc01Materials.Plain("M_Loc01_ToalhaRosa", new Color(0.86f, 0.55f, 0.58f), 0.05f);
            Loc01Util.Box("ToalhaBanho", room, new Vector3(-11.57f, Y0 + 0.82f, -3.12f), new Vector3(0.02f, 0.68f, 0.34f), blue, false, false);
            Loc01Util.Box("ToalhaRosto", room, new Vector3(-11.57f, Y0 + 0.9f, -3.5f), new Vector3(0.02f, 0.5f, 0.28f), pink, false, false);
            // Cortina de box recolhida na ponta oeste da banheira (lado norte dela)
            Loc01Util.Box("VaraBox", room, new Vector3(-10.7f, Y0 + 1.85f, -3.72f), new Vector3(1.6f, 0.02f, 0.02f), m.Inox, false, false);
            Loc01Util.Box("CortinaBox", room, new Vector3(-11.1f, Y0 + 0.95f, -3.72f), new Vector3(0.75f, 1.8f, 0.015f), m.Curtain, false, false);
            // Pia: saboneteira, copo com escova; lixeira e papel higiênico (P.Cyl usa z do Godot: sinal invertido)
            P.Cyl(room, "Saboneteira", -9.0f, Y0 + 0.915f, 3.55f, 0.04f, 0.02f, m.White);
            P.Cyl(room, "CopoEscova", -8.97f, Y0 + 0.94f, 3.2f, 0.03f, 0.1f, m.Glass);
            Loc01Util.Box("Escova", room, new Vector3(-8.97f, Y0 + 1.0f, -3.2f), new Vector3(0.01f, 0.12f, 0.01f), m.PaintBlue, false, false);
            P.Cyl(room, "LixeiraBanheiro", -11.3f, Y0 + 0.15f, 0.45f, 0.12f, 0.3f, m.White);
            P.Cyl(room, "PapelHigienico", -11.57f, Y0 + 0.62f, 0.6f, 0.055f, 0.1f, m.White).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        static void BuildCorridor(Transform room, Loc01Materials m)
        {
            Loc01Util.Box("Passadeira", room, new Vector3(-4.0f, Y0 + 0.008f, 0.65f), new Vector3(6.2f, 0.016f, 0.8f), m.RugKitchen, false, false);
            Loc01Props.Place("hanging_picture_frame_02", room, "QuadroCorredor", new Vector3(-11.67f, Y0 + 1.5f, 0.65f), 90f, 0.5f);
            // Aparador (baixo e raso) encostado na divisória do quarto do casal, frente para o sul: sobra ~1 m de corredor livre
            Loc01Props.Place("ClassicConsole_01", room, ConsoleName, new Vector3(-5.7f, Y0, 1.24f), 180f, ConsoleHeight, true);
            float top = Y0 + ConsoleHeight;
            Loc01Props.Place("standing_picture_frame_01", room, "RetratoAparador1", new Vector3(-6.2f, top, 1.22f), 160f, 0.24f);
            Loc01Props.Place("standing_picture_frame_02", room, "RetratoAparador2", new Vector3(-5.95f, top, 1.27f), 190f, 0.26f);
            Loc01Props.Place("ceramic_vase_03", room, "VasoAparador", new Vector3(-5.1f, top, 1.22f), 0f, 0.38f);
            Loc01Props.NoShadows(Loc01Props.Place("alarm_clock_01", room, "RelogioAparador", new Vector3(-5.5f, top, 1.17f), 180f, 0.14f));
            Loc01Util.Box("ChavesBandeja", room, new Vector3(-5.5f, top + 0.01f, 1.12f), new Vector3(0.18f, 0.02f, 0.12f), m.Gold, false, false);
            Loc01Props.Place("potted_plant_04", room, "PlantaCorredor", new Vector3(-4.2f, Y0, 1.27f), 0f, 0.65f);
            Loc01Props.Place("wicker_basket_01", room, "CestaSapatos", new Vector3(-7.0f, Y0, 1.1f), 10f, 0.2f);
            Loc01BedroomBuilder.AddLamp(room, "LuzCorredor", new Vector3(-6.0f, Y0 + 2.3f, 0.65f), new Color(1f, 0.8f, 0.55f), 1.4f, 3.6f, false);
            Loc01BedroomBuilder.AddLamp(room, "LuzAparador", new Vector3(-5.7f, Y0 + 1.5f, 0.6f), new Color(1f, 0.75f, 0.45f), 1.0f, 3f, false);
        }
    }
}
