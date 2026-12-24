using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Quarto do casal (noroeste do 2º andar, medidas em Loc01Plan): cama a oeste e guarda-roupa a leste, os dois na parede norte
    /// (inteira); cômoda na divisória leste, porta na divisória do corredor. Criados-mudos com abajur, retrato e espelho na cômoda, tapete.
    /// </summary>
    public static class Loc01BedroomBuilder
    {
        public const string BedroomName = "QuartoCasal";
        public const string BedName = "CamaCasal";
        public const string WardrobeName = "GuardaRoupa";
        public const string NightstandName = "CriadoMudo";
        const float Y0 = Loc01Util.UpperFloorY;
        public const float BedX = -4.15f;
        const float WardrobeX = -1.55f;

        public static Transform Build(Transform upper, Loc01Materials m)
        {
            var r = Loc01Plan.Bedroom;
            var finish = Loc01KitchenFinish.Create(m);
            var room = Loc01Util.Group(BedroomName, upper);
            BuildBed(room, m, finish);
            BuildWardrobe(room, finish);
            // Tapete centralizado na cama, aparecendo dos dois lados
            Loc01Util.Box("TapeteQuarto", room, new Vector3(BedX, Y0 + 0.008f, r.yMax - 1.07f), new Vector3(2.36f, 0.016f, 1.1f), m.RugLiving, false, false);

            foreach (var (x, lamp, light, power) in new[] { (BedX - 1.1f, "Abajur", "LuzAbajur", 1.7f), (BedX + 1.1f, "AbajurDireita", "LuzAbajurDireita", 1.4f) })
            {
                Loc01Props.Place("painted_wooden_nightstand", room, NightstandName, new Vector3(x, Y0, r.yMax - 0.26f), 180f, 0.55f, true);
                Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, lamp, new Vector3(x, Y0 + 0.55f, r.yMax - 0.22f), 180f, 0.4f));
                AddLamp(room, light, new Vector3(x, Y0 + 0.95f, r.yMax - 0.4f), new Color(1f, 0.72f, 0.42f), power, 3.6f);
            }
            // Tomada na divisória oeste (a do corredor ficou baixa demais para um interruptor)
            Loc01DetailBuilder.Socket(room, m, new Vector3(r.xMin + 0.005f, Y0 + 0.3f, r.center.y + 0.3f), 90f);
            BuildDresser(room, m);
            Loc01Props.Place("potted_plant_04", room, "PlantaQuarto", new Vector3(r.xMin + 0.24f, Y0, r.yMin + 0.28f), 0f, 0.65f, true);
            return room;
        }

        /// <summary>Cômoda baixa na divisória leste: espelho de pé ao fundo; na frente, o retrato do casamento, a caixa de joias e um perfume.</summary>
        static void BuildDresser(Transform room, Loc01Materials m)
        {
            var r = Loc01Plan.Bedroom;
            const float height = 0.85f;
            float z = r.yMin + 0.7f; // entre o canto da porta e a folga do guarda-roupa
            var dresser = Loc01Props.Place("drawer_cabinet", room, "Comoda", new Vector3(r.xMax - 0.3f, Y0, z), 270f, height, true);
            var b = Loc01Props.Bounds(dresser.gameObject);
            dresser.position += Vector3.right * (r.xMax - 0.02f - b.max.x);
            float x = dresser.position.x, top = Y0 + height;
            Loc01Props.Place("ornate_mirror_01", room, "EspelhoQuarto", new Vector3(x + 0.1f, top, z), 270f, 0.5f);
            Loc01Props.Place("fancy_picture_frame_01", room, "QuadroCasamento", new Vector3(x - 0.01f, top, z - 0.12f), 270f, 0.2f);
            var glass = Loc01Materials.Plain("M_Loc01_Perfume", new Color(0.8f, 0.55f, 0.65f), 0.9f);
            Loc01Util.Box("CaixaJoias", room, new Vector3(x - 0.06f, top + 0.035f, z + 0.115f), new Vector3(0.11f, 0.07f, 0.12f), m.WoodDark, false, false);
            P.Cyl(room, "Perfume1", x - 0.05f, top + 0.06f, -(z + 0.225f), 0.022f, 0.12f, glass);
        }

        /// <summary>Cama: base recuada (sombra embaixo), colchão arredondado, lençol à vista na cabeceira, colcha caindo e travesseiros.</summary>
        static void BuildBed(Transform room, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            var g = P.At(room, BedName, BedX, Y0, Loc01Plan.Bedroom.yMax - 1.07f); // cabeceira (+Z local) para o norte
            Loc01Util.Box("RodapeCama", g, new Vector3(0f, 0.06f, 0f), new Vector3(1.42f, 0.12f, 1.82f), k.Gap);
            Loc01Util.Box("Estrado", g, new Vector3(0f, 0.21f, 0f), new Vector3(1.6f, 0.18f, 2.0f), k.Body);
            var mattress = Loc01Util.Box("Colchao", g, new Vector3(0f, 0.41f, -0.02f), new Vector3(1.5f, 0.22f, 1.9f), m.Sheet);
            Loc01Bevel.Apply(mattress, 0.08f);
            Loc01Util.Box("Cabeceira", g, new Vector3(0f, 0.65f, 1.0f), new Vector3(1.7f, 1.0f, 0.08f), k.Door);
            Loc01Util.Box("MolduraCabeceira", g, new Vector3(0f, 1.17f, 1.0f), new Vector3(1.76f, 0.05f, 0.11f), k.Table);
            Loc01Loft.Place("Colcha", g, Vector3.zero, m.Blanket, "Colcha", () => Loc01Cloth.Bedspread(0.45f));
            Loc01Loft.Place("DobraColcha", g, Vector3.zero, m.Blanket, "DobraColcha", Loc01Cloth.Fold);
            var linen = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_Fronha", new Color(0.9f, 0.89f, 0.85f), 0.06f));
            foreach (float x in new[] { -0.37f, 0.37f })
            {
                float seed = x < 0f ? 0.5f : 3.6f;
                var pillow = Loc01Loft.Place("Travesseiro", g, new Vector3(x, 0.572f, 0.75f), linen, "Travesseiro_" + (x < 0f ? "E" : "D"),
                    () => Loc01Cloth.Pillow(0.6f, 0.37f, seed));
                pillow.transform.localRotation = Quaternion.Euler(-4f, x * 9f, 0f);
            }
            P.Solid(g, 0f, 0.3f, 0f, 1.7f, 0.6f, 2.1f);
        }

        /// <summary>Guarda-roupa alto de duas portas na parede norte (frente para o sul).</summary>
        static void BuildWardrobe(Transform room, Loc01KitchenFinish.Materials k)
        {
            var r = Loc01Plan.Bedroom;
            var g = P.At(room, WardrobeName, WardrobeX, Y0, r.yMax - 0.33f, 180f);
            Loc01Util.Box("RodapeRecuado", g, new Vector3(0f, 0.05f, -0.01f), new Vector3(1.08f, 0.1f, 0.46f), k.Gap);
            Loc01Util.Box("Corpo", g, new Vector3(0f, 1.1f, 0f), new Vector3(1.2f, 2.0f, 0.58f), k.Body);
            var front = Loc01Util.Group("Portas", g);
            front.localRotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (int side in new[] { -1, 1 })
                Loc01KitchenFinish.Door(front, k, side < 0 ? 1 : 2, side * 0.29f, 1.1f, 0.57f, 1.9f, 0.29f, -side, 1.05f);
            Loc01Util.Box("Cornija", g, new Vector3(0f, 2.12f, 0.02f), new Vector3(1.26f, 0.05f, 0.64f), k.Table);
            P.Solid(g, 0f, 1.05f, 0.01f, 1.26f, 2.1f, 0.62f);
        }

        public static void AddLamp(Transform parent, string name, Vector3 pos, Color color, float intensity, float range, bool shadows = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            Loc01LightingBuilder.ConfigureShadows(l, shadows, UnityEngine.Rendering.Universal.UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
        }
    }
}
