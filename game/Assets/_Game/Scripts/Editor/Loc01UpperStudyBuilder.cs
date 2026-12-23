using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Escritório do Daniel (detetive) no 2º andar, fechado por divisórias (x -7,48..-4,0; z -4,6..-0,05) com porta para o corredor: escrivaninha encostada na parede sul com cadeira, notebook,
    /// luminária, pilhas de papéis e pastas de casos, caneca, e o quadro de cortiça com fotos, recortes e barbante vermelho num cavalete
    /// virado para a câmera (leste). Móveis baixos na borda sul; o quadro (alto) fica mais ao norte, longe das paredes cortadas.
    /// </summary>
    public static class Loc01UpperStudyBuilder
    {
        public const string DeskName = "Escrivaninha";
        public const string ChairName = "CadeiraEscritorio";
        public const string BoardName = "QuadroDeCortica";
        public const string LaptopName = "Notebook";
        const float Y0 = Loc01Util.UpperFloorY;
        const float DeskTop = 0.76f;

        public static void Build(Transform upper, Loc01Materials m)
        {
            var room = Loc01Util.Group("Escritorio", upper);
            BuildDesk(room, m);
            BuildBoard(room, m);
        }

        static void BuildDesk(Transform room, Loc01Materials m)
        {
            Loc01Props.Place("metal_office_desk", room, DeskName, new Vector3(-5.3f, Y0, -4.1f), 0f, DeskTop, true);
            Loc01Props.Place("dining_chair_02", room, ChairName, new Vector3(-5.15f, Y0, -3.1f), 195f, 0.92f, true);
            float top = Y0 + DeskTop;
            Loc01Props.Place("classic_laptop", room, LaptopName, new Vector3(-5.2f, top, -4.25f), 0f, 0.3f);
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, "LuminariaEscrivaninha", new Vector3(-5.95f, top, -4.3f), 30f, 0.5f));
            Loc01BedroomBuilder.AddLamp(room, "LuzEscrivaninha", new Vector3(-5.75f, top + 0.45f, -4.15f), new Color(1f, 0.8f, 0.5f), 1.8f, 4.2f, false);
            // Pilhas de papéis, pastas de casos e uma prancheta
            var rnd = new System.Random(3);
            for (int i = 0; i < 5; i++)
            {
                var sheet = Loc01Util.Box("PapelSolto", room, new Vector3(-4.75f + (float)rnd.NextDouble() * 0.25f, top + 0.004f + i * 0.004f, -4.0f + (float)rnd.NextDouble() * 0.2f), new Vector3(0.21f, 0.003f, 0.3f), m.White, false, false);
                sheet.transform.localRotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 40f - 20f, 0f);
            }
            for (int i = 0; i < 4; i++)
            {
                var folder = Loc01Util.Box("PastaCaso", room, new Vector3(-4.7f, top + 0.015f + i * 0.03f, -4.35f), new Vector3(0.24f, 0.028f, 0.32f), i % 2 == 0 ? m.Cardboard : m.PaintBlue, false, false);
                folder.transform.localRotation = Quaternion.Euler(0f, 6f * i - 8f, 0f);
            }
            Loc01Props.Place("clipboard", room, "Prancheta", new Vector3(-5.6f, top + 0.005f, -3.85f), 15f, 0.04f);
            Loc01Props.Place("stationery_supplies", room, "Canetas", new Vector3(-4.45f, top, -4.45f), 0f, 0.14f);
            P.Cyl(room, "CanecaCafe", -5.55f, top + 0.05f, 4.3f, 0.04f, 0.1f, m.Ceramic);
            Loc01Props.Place("book_encyclopedia_set_01", room, "LivrosEscrivaninha", new Vector3(-5.8f, top, -3.9f), 90f, 0.14f);
        }

        /// <summary>Quadro de investigação num cavalete de madeira: cortiça, fotos presas com alfinete, post-its, mapa e barbante vermelho ligando as fotos.</summary>
        static void BuildBoard(Transform room, Loc01Materials m)
        {
            var g = P.At(room, BoardName, -6.1f, Y0, -1.9f, 90f); // frente (+Z local) para o leste
            var wood = m.WoodDark;
            foreach (float x in new[] { -0.6f, 0.6f })
                Loc01Util.Box("PernaFrente", g, new Vector3(x, 0.95f, 0.04f), new Vector3(0.05f, 1.9f, 0.05f), wood, false);
            var back = Loc01Util.Box("PernaTras", g, new Vector3(0f, 0.9f, -0.3f), new Vector3(0.05f, 1.85f, 0.05f), wood, false);
            back.transform.localRotation = Quaternion.Euler(-9f, 0f, 0f);
            Loc01Util.Box("Moldura", g, new Vector3(0f, 1.25f, 0.06f), new Vector3(1.4f, 1.0f, 0.06f), wood, false);
            Loc01Util.Box("Apoio", g, new Vector3(0f, 0.6f, 0.08f), new Vector3(1.3f, 0.04f, 0.14f), wood, false);
            var cork = Loc01Materials.Plain("M_Loc01_Cortica", new Color(0.68f, 0.5f, 0.32f), 0.05f);
            Loc01Util.Box("Cortica", g, new Vector3(0f, 1.25f, 0.095f), new Vector3(1.28f, 0.88f, 0.012f), cork, false, false);
            P.Solid(g, 0f, 1.0f, -0.1f, 1.4f, 2.0f, 0.6f);

            var photo = Loc01Materials.Plain("M_Loc01_FotoCaso", new Color(0.35f, 0.33f, 0.32f), 0.3f);
            var pin = Loc01Materials.Plain("M_Loc01_Alfinete", new Color(0.8f, 0.1f, 0.08f), 0.5f);
            var yarn = Loc01Materials.Plain("M_Loc01_Barbante", new Color(0.75f, 0.08f, 0.06f), 0.1f);
            var pts = new[] { new Vector2(-0.45f, 0.25f), new Vector2(-0.1f, 0.3f), new Vector2(0.38f, 0.22f), new Vector2(-0.35f, -0.12f), new Vector2(0.1f, -0.05f), new Vector2(0.45f, -0.25f), new Vector2(-0.05f, -0.3f) };
            const float z = 0.104f;
            for (int i = 0; i < pts.Length; i++)
            {
                var c = new Vector3(pts[i].x, 1.25f + pts[i].y, z);
                var rot = Quaternion.Euler(0f, 0f, (i * 37 % 25) - 12f);
                var frame = Loc01Util.Box("FotoBorda", g, c, new Vector3(0.15f, 0.19f, 0.006f), m.White, false, false);
                frame.transform.localRotation = rot;
                var img = Loc01Util.Box("FotoImagem", g, c + Vector3.forward * 0.004f, new Vector3(0.12f, 0.12f, 0.004f), photo, false, false);
                img.transform.localRotation = rot;
                Loc01Util.Box("Alfinete", g, c + new Vector3(0f, 0.08f, 0.01f), Vector3.one * 0.02f, pin, false, false);
            }
            // Barbante: liga pares de fotos
            foreach (var (a, b) in new[] { (0, 1), (1, 4), (4, 5), (3, 4), (2, 5), (6, 4), (0, 3) })
                Yarn(g, yarn, new Vector3(pts[a].x, 1.25f + pts[a].y + 0.08f, z + 0.012f), new Vector3(pts[b].x, 1.25f + pts[b].y + 0.08f, z + 0.012f));
            // Post-its e um mapa
            var note = Loc01Util.Box("PostIt", g, new Vector3(0.2f, 1.62f, z), new Vector3(0.1f, 0.1f, 0.004f), m.PaintYellow, false, false);
            note.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
            Loc01Util.Box("PostIt", g, new Vector3(-0.55f, 1.56f, z), new Vector3(0.1f, 0.1f, 0.004f), m.PaintBlue, false, false).transform.localRotation = Quaternion.Euler(0f, 0f, -10f);
            Loc01Util.Box("Mapa", g, new Vector3(0.38f, 1.58f, z), new Vector3(0.34f, 0.24f, 0.004f), m.Sheet, false, false);
        }

        static void Yarn(Transform g, Material mat, Vector3 a, Vector3 b)
        {
            var d = b - a;
            var s = Loc01Util.Box("Barbante", g, (a + b) / 2f, new Vector3(d.magnitude, 0.004f, 0.004f), mat, false, false);
            s.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }
    }
}
