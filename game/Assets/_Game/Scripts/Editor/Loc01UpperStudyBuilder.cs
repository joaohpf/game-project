using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Escritório do Daniel (detetive) ao sul do corredor (medidas em Loc01Plan), com porta para ele: de oeste para leste, o quadro de
    /// cortiça com fotos e barbante num cavalete, a escrivaninha na parede sul (cadeira, notebook, luminária, papéis e pastas de casos),
    /// a estante na divisória do corredor e, no fundo leste, caixas de arquivo e uma planta.
    /// </summary>
    public static class Loc01UpperStudyBuilder
    {
        public const string StudyName = "Escritorio";
        public const string DeskName = "Escrivaninha";
        public const string ChairName = "CadeiraEscritorio";
        public const string BoardName = "QuadroDeCortica";
        public const string LaptopName = "Notebook";
        public const string BookshelfName = "EstanteEscritorio";
        const float Y0 = Loc01Util.UpperFloorY;
        const float DeskTop = 0.76f, DeskX = -1.3f;

        public static Transform Build(Transform upper, Loc01Materials m)
        {
            var room = Loc01Util.Group(StudyName, upper);
            var r = Loc01Plan.Study;
            BuildDesk(room, m, DeskX, r.yMin + 0.45f);
            BuildBoard(room, m, r);
            BuildBookshelf(room, m, r);
            Loc01Util.Box("TapeteEscritorio", room, new Vector3(DeskX, Y0 + 0.008f, r.yMin + 1.2f), new Vector3(2.4f, 0.016f, 1.3f), m.RugKitchen, false, false);
            Loc01Props.Place("potted_plant_02", room, "PlantaEscritorio", new Vector3(r.xMax - 0.45f, Y0, r.yMin + 0.45f), 0f, 0.95f, true);
            Loc01Props.Place("cardboard_box_01", room, "CaixaArquivo", new Vector3(r.xMax - 0.34f, Y0, r.yMin + 1.2f), 0f, 0.3f, true);
            Loc01Props.Place("cardboard_box_01", room, "CaixaArquivoCima", new Vector3(r.xMax - 0.34f, Y0 + 0.3f, r.yMin + 1.2f), -8f, 0.24f);
            return room;
        }

        static void BuildDesk(Transform room, Loc01Materials m, float x, float z)
        {
            var desk = Loc01Props.Place("metal_office_desk", room, DeskName, new Vector3(x, Y0, z), 0f, DeskTop, true);
            var b = Loc01Props.Bounds(desk.gameObject);
            desk.position += Vector3.forward * (Loc01Plan.UpInSouth + 0.03f - b.min.z);
            z = desk.position.z;
            var chair = Loc01Props.Place("dining_chair_02", room, ChairName, new Vector3(x + 0.15f, Y0, z + 0.8f), 180f, 0.92f, true);
            var seat = Loc01Props.Bounds(chair.gameObject);
            chair.position += Vector3.forward * (Loc01Props.Bounds(desk.gameObject).max.z + 0.02f - seat.min.z);
            float top = Y0 + DeskTop;
            Loc01Props.Place("classic_laptop", room, LaptopName, new Vector3(x + 0.1f, top, z - 0.12f), 0f, 0.3f);
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, "LuminariaEscrivaninha", new Vector3(x - 0.55f, top, z - 0.18f), 30f, 0.5f));
            Loc01BedroomBuilder.AddLamp(room, "LuzEscrivaninha", new Vector3(x - 0.35f, top + 0.45f, z - 0.03f), new Color(1f, 0.8f, 0.5f), 1.6f, 3.6f, false);
            // Pilhas de papéis, pastas de casos e uma prancheta
            var rnd = new System.Random(3);
            for (int i = 0; i < 5; i++)
            {
                var sheet = Loc01Util.Box("PapelSolto", room, new Vector3(x + 0.4f + (float)rnd.NextDouble() * 0.1f, top + 0.004f + i * 0.004f, z + (float)rnd.NextDouble() * 0.1f), new Vector3(0.21f, 0.003f, 0.3f), m.White, false, false);
                sheet.transform.localRotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 40f - 20f, 0f);
            }
            for (int i = 0; i < 4; i++)
            {
                var folder = Loc01Util.Box("PastaCaso", room, new Vector3(x + 0.48f, top + 0.015f + i * 0.03f, z - 0.2f), new Vector3(0.24f, 0.028f, 0.3f), i % 2 == 0 ? m.Cardboard : m.PaintBlue, false, false);
                folder.transform.localRotation = Quaternion.Euler(0f, 6f * i - 8f, 0f);
            }
            Loc01Props.Place("clipboard", room, "Prancheta", new Vector3(x - 0.3f, top + 0.005f, z + 0.18f), 15f, 0.04f);
            Loc01Props.Place("stationery_supplies", room, "Canetas", new Vector3(x + 0.6f, top, z - 0.28f), 0f, 0.14f);
            P.Cyl(room, "CanecaCafe", x - 0.25f, top + 0.05f, -(z - 0.18f), 0.04f, 0.1f, m.Ceramic);
            Loc01Props.Place("book_encyclopedia_set_01", room, "LivrosEscrivaninha", new Vector3(x - 0.55f, top, z + 0.15f), 90f, 0.14f);
        }

        /// <summary>Estante com livros e enciclopédias em cima, na divisória do corredor, de frente para o sul.</summary>
        static void BuildBookshelf(Transform room, Loc01Materials m, Rect r)
        {
            var g = P.At(room, BookshelfName, 0.9f, Y0, r.yMax - 0.25f, 90f);
            Loc01Props.Place("wooden_bookshelf_worn", g, "EstanteModelo", Vector3.zero, 90f, 1.9f);
            var box = P.FitCollider(g);
            g.position += Vector3.forward * (r.yMax - 0.02f - box.bounds.max.z);
            Loc01LivingBuilder.FillBooks(g, m, 21);
            Loc01Props.Place("book_encyclopedia_set_01", room, "EnciclopediasEstante", new Vector3(g.position.x, Y0 + 1.9f, g.position.z), 180f, 0.22f);
        }

        /// <summary>Quadro de investigação num cavalete de madeira: cortiça, fotos presas com alfinete, post-its, mapa e barbante vermelho ligando as fotos.</summary>
        static void BuildBoard(Transform room, Loc01Materials m, Rect r)
        {
            var g = P.At(room, BoardName, r.xMin + 0.39f, Y0, r.yMin + 0.75f, 90f); // frente (+Z local) para o leste
            var wood = m.WoodDark;
            foreach (float x in new[] { -0.6f, 0.6f })
                Loc01Util.Box("PernaFrente", g, new Vector3(x, 0.95f, 0.04f), new Vector3(0.05f, 1.9f, 0.05f), wood, false);
            var back = Loc01Util.Box("PernaTras", g, new Vector3(0f, 0.9f, -0.22f), new Vector3(0.05f, 1.85f, 0.05f), wood, false);
            back.transform.localRotation = Quaternion.Euler(-9f, 0f, 0f);
            Loc01Util.Box("Moldura", g, new Vector3(0f, 1.25f, 0.06f), new Vector3(1.4f, 1.0f, 0.06f), wood, false);
            Loc01Util.Box("Apoio", g, new Vector3(0f, 0.6f, 0.08f), new Vector3(1.3f, 0.04f, 0.14f), wood, false);
            var cork = Loc01Materials.Plain("M_Loc01_Cortica", new Color(0.68f, 0.5f, 0.32f), 0.05f);
            Loc01Util.Box("Cortica", g, new Vector3(0f, 1.25f, 0.095f), new Vector3(1.28f, 0.88f, 0.012f), cork, false, false);
            P.Solid(g, 0f, 1.0f, -0.1f, 1.4f, 2.0f, 0.5f);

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
