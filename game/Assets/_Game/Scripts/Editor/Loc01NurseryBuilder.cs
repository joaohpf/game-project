using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Quartinho do bebê, em pintura/obra. Guardado para quando o cômodo for revelado na história (hoje nada o monta; como reabrir: ver
    /// SealNursery em Loc01UpperBuilder): lona no chão, parede pela metade, latas de tinta,
    /// escada de pintor, berço desmontado (painéis e caixas) e luz de obra. O Daniel pinta aqui no prólogo.
    /// </summary>
    public static class Loc01NurseryBuilder
    {
        public const string RoomName = "QuartoBebe";
        public const string LadderName = "EscadaPintor";
        const float Y0 = Loc01Util.UpperFloorY;

        public static Transform Build(Transform upper, Loc01Materials m)
        {
            var room = Loc01Util.Group(RoomName, upper);
            // Os móveis foram montados em volta de (-1,45; 3,0); o grupo vai para o cômodo atual (falta rearrumar para o tamanho dele)
            var target = Loc01Plan.Nursery.center;
            room.localPosition = new Vector3(target.x + 1.45f, 0f, target.y - 3.0f);
            BuildDropCloth(room, m);
            BuildHalfPaintedWall(room, m);
            BuildPaintStuff(room, m);
            BuildCrib(room, m);
            BuildExtras(room, m);

            Loc01Props.Place("wooden_ladder_02", room, LadderName, new Vector3(-2.2f, Y0, 3.95f), 180f, 1.7f, true);
            // Luz de obra num tripé, com sombra
            var stand = P.At(room, "TripeLuzObra", -3.9f, Y0, 2.3f);
            Loc01Util.Box("Haste", stand, new Vector3(0f, 0.8f, 0f), new Vector3(0.04f, 1.6f, 0.04f), m.DarkMetal);
            Loc01Util.Box("Base", stand, new Vector3(0f, 0.03f, 0f), new Vector3(0.5f, 0.06f, 0.5f), m.DarkMetal);
            Loc01Util.Box("Refletor", stand, new Vector3(0f, 1.65f, 0f), new Vector3(0.3f, 0.22f, 0.12f), m.Gold, false, false);
            P.Solid(stand, 0f, 0.8f, 0f, 0.5f, 1.6f, 0.5f);
            Loc01BedroomBuilder.AddLamp(stand, "LuzObra", new Vector3(0f, 1.55f, 0.15f), new Color(1f, 0.9f, 0.7f), 2.6f, 6f);

            Loc01DetailBuilder.Switch(room, m, new Vector3(-3.5f, Y0 + 1.2f, 1.47f), 0f);
            Loc01DetailBuilder.Socket(room, m, new Vector3(0.6f, Y0 + 0.3f, 4.55f), 180f);
            return room;
        }

        static void BuildDropCloth(Transform room, Loc01Materials m)
        {
            var g = P.At(room, "LonaChao", -1.3f, Y0, 3.0f);
            Loc01Util.Box("Lona", g, new Vector3(0f, 0.008f, 0f), new Vector3(3.2f, 0.016f, 2.2f), m.Tarp, false, false);
            var rnd = new System.Random(11);
            for (int i = 0; i < 5; i++) // dobras e amassados
            {
                var fold = Loc01Util.Box("Dobra", g, new Vector3((float)(rnd.NextDouble() - 0.5) * 2.6f, 0.02f, (float)(rnd.NextDouble() - 0.5) * 1.8f), new Vector3(0.5f + (float)rnd.NextDouble() * 0.6f, 0.03f, 0.08f), m.Tarp, false, false);
                fold.transform.localRotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 180f, 0f);
            }
        }

        /// <summary>Parede norte pintada só até a metade (amarelo) com fita crepe na borda e uma faixa azul de teste.</summary>
        static void BuildHalfPaintedWall(Transform room, Loc01Materials m)
        {
            var g = Loc01Util.Group("ParedePintada", room);
            Loc01Util.Box("TintaAmarela", g, new Vector3(-3.0f, Y0 + 0.85f, 4.585f), new Vector3(2.8f, 1.7f, 0.02f), m.PaintYellow, false, false);
            Loc01Util.Box("TintaAmarelaAlta", g, new Vector3(-3.6f, Y0 + 1.55f, 4.585f), new Vector3(1.6f, 0.8f, 0.02f), m.PaintYellow, false, false);
            Loc01Util.Box("FitaCrepe", g, new Vector3(-1.58f, Y0 + 0.85f, 4.575f), new Vector3(0.05f, 1.7f, 0.01f), m.Tape, false, false);
            Loc01Util.Box("TesteAzul", g, new Vector3(0.1f, Y0 + 1.1f, 4.585f), new Vector3(0.5f, 0.3f, 0.02f), m.PaintBlue, false, false);
            // Parede da divisória (lado do quarto): tinta até onde a divisória visível alcança
            Loc01Util.Box("TintaDivisoria", g, new Vector3(-4.52f, Y0 + 0.5f, 2.6f), new Vector3(0.02f, 1.0f, 2.0f), m.PaintYellow, false, false);
        }

        static void BuildPaintStuff(Transform room, Loc01Materials m)
        {
            // Latas de tinta em cima da lona
            for (int i = 0; i < 3; i++)
            {
                var can = P.At(room, "LataTinta", -2.6f + i * 0.3f, Y0, 3.7f + (i % 2) * 0.25f);
                P.Cyl(can, "Corpo", 0f, 0.11f, 0f, 0.1f, 0.22f, m.DarkMetal);
                P.Cyl(can, "Tinta", 0f, 0.221f, 0f, 0.085f, 0.004f, i == 1 ? m.PaintBlue : m.PaintYellow);
                P.Solid(can, 0f, 0.11f, 0f, 0.2f, 0.22f, 0.2f);
            }
            Loc01Props.Place("wooden_bucket_01", room, "BaldeTinta", new Vector3(-3.3f, Y0, 3.4f), 0f, 0.33f, true);
            // Bandeja e rolo de tinta
            var tray = P.At(room, "BandejaTinta", -1.2f, Y0 + 0.016f, 4.1f, 20f);
            Loc01Util.Box("Bandeja", tray, new Vector3(0f, 0.015f, 0f), new Vector3(0.32f, 0.03f, 0.42f), m.White, false, false);
            Loc01Util.Box("TintaBandeja", tray, new Vector3(0f, 0.032f, 0.04f), new Vector3(0.26f, 0.004f, 0.3f), m.PaintYellow, false, false);
            var roller = P.At(room, "RoloTinta", -0.6f, Y0 + 0.06f, 3.6f, 70f);
            P.Cyl(roller, "Rolo", 0f, 0f, 0f, 0.045f, 0.22f, m.PaintYellow).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Loc01Util.Box("Cabo", roller, new Vector3(0.12f, 0.03f, 0f), new Vector3(0.28f, 0.015f, 0.015f), m.DarkMetal, false, false);
        }

        /// <summary>Berço desmontado: dois painéis de grades encostados na parede leste, colchão e caixas de papelão.</summary>
        static void BuildCrib(Transform room, Loc01Materials m)
        {
            CribPanel(room, m, "PainelBerco1", new Vector3(1.55f, Y0, 3.7f), 1.3f, 0.9f);
            CribPanel(room, m, "PainelBerco2", new Vector3(1.55f, Y0, 2.75f), 1.3f, 0.9f);
            var mattress = Loc01Util.Box("ColchaoBebe", room, new Vector3(0.7f, Y0 + 0.06f, 4.1f), new Vector3(1.2f, 0.12f, 0.65f), m.Sheet, true);
            mattress.transform.localRotation = Quaternion.Euler(0f, 8f, 0f);
            Loc01Util.Box("CaixaBerco", room, new Vector3(0.9f, Y0 + 0.2f, 1.95f), new Vector3(1.3f, 0.4f, 0.6f), m.Cardboard, true);
            Loc01Util.Box("FitaCaixa", room, new Vector3(0.9f, Y0 + 0.401f, 1.95f), new Vector3(1.3f, 0.004f, 0.08f), m.Tape, false, false);
            Loc01Props.Place("cardboard_box_01", room, "CaixaMenor1", new Vector3(-0.3f, Y0, 1.95f), 10f, 0.4f, true);
            Loc01Props.Place("cardboard_box_01", room, "CaixaMenor2", new Vector3(-0.3f, Y0 + 0.4f, 1.95f), -6f, 0.4f);
        }

        /// <summary>Bichinho de pelúcia no colchão, móbile preso no painel do berço, rolo e tira de papel de parede, manual de montagem.</summary>
        static void BuildExtras(Transform room, Loc01Materials m)
        {
            var fur = Loc01Materials.Plain("M_Loc01_Pelucia", new Color(0.72f, 0.52f, 0.3f), 0.05f);
            var teddy = P.At(room, "BichinhoDePelucia", 0.55f, Y0 + 0.12f, 4.1f, 200f);
            Ball(teddy, "Corpo", new Vector3(0f, 0.1f, 0f), 0.1f, fur);
            Ball(teddy, "Cabeca", new Vector3(0f, 0.25f, 0f), 0.075f, fur);
            Ball(teddy, "OrelhaE", new Vector3(-0.06f, 0.31f, 0f), 0.03f, fur);
            Ball(teddy, "OrelhaD", new Vector3(0.06f, 0.31f, 0f), 0.03f, fur);
            Ball(teddy, "Focinho", new Vector3(0f, 0.24f, 0.06f), 0.03f, m.Sheet);
            // Móbile: haste presa no topo do painel (inclinado) com um braço e 4 figuras penduradas por fios
            var mob = P.At(room, "MobileBebe", 1.43f, Y0 + 0.88f, 3.7f);
            Loc01Util.Box("Haste", mob, new Vector3(0f, 0.3f, 0f), new Vector3(0.025f, 0.6f, 0.025f), m.WoodLight, false, false);
            Loc01Util.Box("Braco", mob, new Vector3(-0.2f, 0.6f, 0f), new Vector3(0.4f, 0.022f, 0.022f), m.WoodLight, false, false);
            var colors = new[] { new Color(0.95f, 0.8f, 0.3f), new Color(0.5f, 0.7f, 0.9f), new Color(0.95f, 0.95f, 0.9f), new Color(0.9f, 0.55f, 0.6f) };
            for (int i = 0; i < 4; i++)
            {
                float x = -0.08f - i * 0.1f, drop = 0.14f + (i % 2) * 0.07f;
                Loc01Util.Box("Fio", mob, new Vector3(x, 0.6f - drop / 2f, 0f), new Vector3(0.004f, drop, 0.004f), m.Black, false, false);
                Ball(mob, "Figura", new Vector3(x, 0.6f - drop - 0.03f, 0f), 0.035f, Loc01Materials.Plain("M_Loc01_Mobile" + i, colors[i], 0.2f));
            }
            // Papel de parede: rolo deitado e uma tira desenrolada
            var roll = P.Cyl(room, "RoloPapelDeParede", -0.7f, Y0 + 0.11f, -2.55f, 0.11f, 0.55f, m.Blanket);
            roll.transform.localRotation = Quaternion.Euler(0f, 25f, 90f);
            var strip = Loc01Util.Box("TiraPapelDeParede", room, new Vector3(-0.75f, Y0 + 0.02f, 2.15f), new Vector3(0.5f, 0.004f, 0.8f), m.Blanket, false, false);
            strip.transform.localRotation = Quaternion.Euler(0f, 25f, 0f);
            Loc01Util.Box("ManualBerco", room, new Vector3(0.7f, Y0 + 0.403f, 1.95f), new Vector3(0.28f, 0.004f, 0.2f), m.White, false, false).transform.localRotation = Quaternion.Euler(0f, 15f, 0f);
        }

        static void Ball(Transform parent, string name, Vector3 pos, float radius, Material mat)
        {
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = name;
            Object.DestroyImmediate(s.GetComponent<Collider>());
            s.transform.SetParent(parent, false);
            s.transform.localPosition = pos;
            s.transform.localScale = Vector3.one * radius * 2f;
            s.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        /// <summary>Painel de grades (moldura + barras verticais), inclinado contra a parede leste.</summary>
        static void CribPanel(Transform room, Loc01Materials m, string name, Vector3 pos, float width, float height)
        {
            var g = P.At(room, name, pos.x, pos.y, pos.z, 90f);
            g.localRotation = Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(-9f, 0f, 0f);
            Loc01Util.Box("Base", g, new Vector3(0f, 0.04f, 0f), new Vector3(width, 0.06f, 0.04f), m.WoodLight, false);
            Loc01Util.Box("Topo", g, new Vector3(0f, height, 0f), new Vector3(width, 0.06f, 0.04f), m.WoodLight, false);
            for (int i = 0; i <= 12; i++)
                Loc01Util.Box("Barra", g, new Vector3(-width / 2f + 0.03f + i * (width - 0.06f) / 12f, height / 2f, 0f), new Vector3(0.025f, height, 0.025f), m.WoodLight, false);
            P.Solid(g, 0f, height / 2f, 0f, width, height, 0.08f);
        }
    }
}
