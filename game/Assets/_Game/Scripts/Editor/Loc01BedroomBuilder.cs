using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Quarto do casal (noroeste do 2º andar, medidas em Loc01Plan): cabeceira na parede norte (inteira), guarda-roupa na divisória
    /// oeste, cômoda na divisória leste, porta na divisória do corredor. Criados-mudos com abajur, retratos e espelho na cômoda, tapete.
    /// </summary>
    public static class Loc01BedroomBuilder
    {
        public const string BedroomName = "QuartoCasal";
        public const string BedName = "CamaCasal";
        public const string WardrobeName = "GuardaRoupa";
        public const string NightstandName = "CriadoMudo";
        const float Y0 = Loc01Util.UpperFloorY;
        const float BedX = -3.6f;

        public static Transform Build(Transform upper, Loc01Materials m)
        {
            var r = Loc01Plan.Bedroom;
            var finish = Loc01KitchenFinish.Create(m);
            var room = Loc01Util.Group(BedroomName, upper);
            BuildBed(room, m, finish);
            BuildWardrobe(room, finish);
            Loc01Util.Box("TapeteQuarto", room, new Vector3(BedX, Y0 + 0.008f, r.yMin + 0.68f), new Vector3(2.4f, 0.016f, 1.1f), m.RugLiving, false, false);

            foreach (var (x, lamp, light, power) in new[] { (BedX - 1.1f, "Abajur", "LuzAbajur", 1.7f), (BedX + 1.1f, "AbajurDireita", "LuzAbajurDireita", 1.4f) })
            {
                Loc01Props.Place("painted_wooden_nightstand", room, NightstandName, new Vector3(x, Y0, r.yMax - 0.26f), 180f, 0.55f, true);
                Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, lamp, new Vector3(x, Y0 + 0.55f, r.yMax - 0.22f), 180f, 0.4f));
                AddLamp(room, light, new Vector3(x, Y0 + 0.95f, r.yMax - 0.4f), new Color(1f, 0.72f, 0.42f), power, 3.6f);
            }
            // Tomada na divisória oeste; interruptor no corredor, ao lado da porta
            Loc01DetailBuilder.Socket(room, m, new Vector3(r.xMin + 0.005f, Y0 + 0.3f, r.center.y + 0.3f), 90f);
            Loc01DetailBuilder.Switch(room, m, new Vector3(Loc01Plan.BedroomDoorX - 0.72f, Y0 + 0.9f, Loc01Plan.CorridorNorthZ - 0.065f), 180f);
            BuildDresser(room, m);
            BuildExtras(room, m);
            return room;
        }

        /// <summary>Cômoda baixa na divisória leste, com o retrato do casamento, o quadro encostado, o espelho de pé, perfumes e joias.</summary>
        static void BuildDresser(Transform room, Loc01Materials m)
        {
            var r = Loc01Plan.Bedroom;
            const float height = 0.85f;
            float z = r.yMin + 1.3f;
            var dresser = Loc01Props.Place("drawer_cabinet", room, "Comoda", new Vector3(r.xMax - 0.3f, Y0, z), 270f, height, true);
            var b = Loc01Props.Bounds(dresser.gameObject);
            dresser.position += Vector3.right * (r.xMax - 0.02f - b.max.x);
            float x = dresser.position.x, top = Y0 + height;
            Loc01Props.Place("ornate_mirror_01", room, "EspelhoQuarto", new Vector3(x + 0.1f, top, z), 270f, 0.5f);
            Loc01Props.Place("fancy_picture_frame_01", room, "QuadroCasamento", new Vector3(x + 0.08f, top, z - 0.28f), 270f, 0.28f);
            Loc01Props.Place("standing_picture_frame_01", room, "RetratoCasamento", new Vector3(x, top, z + 0.27f), 290f, 0.22f);
            var glass = Loc01Materials.Plain("M_Loc01_Perfume", new Color(0.8f, 0.55f, 0.65f), 0.9f);
            P.Cyl(room, "Perfume1", x - 0.1f, top + 0.06f, -(z - 0.08f), 0.025f, 0.12f, glass);
            P.Cyl(room, "Perfume2", x - 0.08f, top + 0.045f, -(z + 0.02f), 0.03f, 0.09f, m.Glass);
            Loc01Util.Box("CaixaJoias", room, new Vector3(x - 0.08f, top + 0.04f, z + 0.14f), new Vector3(0.12f, 0.08f, 0.16f), m.WoodDark, false, false);
        }

        /// <summary>Cadeira com a roupa jogada, cesto de roupa e planta: o quarto de quem acabou de se casar.</summary>
        static void BuildExtras(Transform room, Loc01Materials m)
        {
            var r = Loc01Plan.Bedroom;
            float cx = r.xMin + 0.34f, cz = r.yMax - 0.87f;
            Loc01Props.Place("dining_chair_02", room, "CadeiraRoupa", new Vector3(cx, Y0, cz), 90f, 0.85f, true);
            var shirt = Loc01Materials.Plain("M_Loc01_CamisaCadeira", new Color(0.35f, 0.55f, 0.75f), 0.05f);
            var jeans = Loc01Materials.Plain("M_Loc01_JeansCadeira", new Color(0.18f, 0.25f, 0.42f), 0.05f);
            Loc01Util.Box("CamisaNoEncosto", room, new Vector3(cx + 0.12f, Y0 + 0.78f, cz - 0.14f), new Vector3(0.32f, 0.36f, 0.06f), shirt, false, false).transform.localRotation = Quaternion.Euler(0f, -40f, 5f);
            Loc01Util.Box("CalcaNoAssento", room, new Vector3(cx, Y0 + 0.5f, cz), new Vector3(0.3f, 0.07f, 0.34f), jeans, false, false).transform.localRotation = Quaternion.Euler(0f, 25f, 0f);
            Loc01Props.Place("wicker_basket_02", room, "CestoDeRoupa", new Vector3(r.xMax - 0.23f, Y0, r.yMax - 0.26f), 90f, 0.26f, true);
            Loc01Props.Place("potted_plant_04", room, "PlantaQuarto", new Vector3(r.xMin + 0.25f, Y0, r.yMax - 0.24f), 0f, 0.65f, true);
        }

        static void BuildBed(Transform room, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            var g = P.At(room, BedName, BedX, Y0, Loc01Plan.Bedroom.yMax - 1.07f); // cabeceira (+Z local) para o norte
            Loc01Util.Box("Estrado", g, new Vector3(0f, 0.15f, 0f), new Vector3(1.6f, 0.3f, 2.0f), k.Body);
            Loc01Util.Box("Colchao", g, new Vector3(0f, 0.41f, -0.02f), new Vector3(1.5f, 0.22f, 1.9f), m.Sheet, false);
            Loc01Util.Box("Cabeceira", g, new Vector3(0f, 0.65f, 1.0f), new Vector3(1.7f, 1.0f, 0.08f), k.Door, false);
            Loc01Util.Box("MolduraCabeceira", g, new Vector3(0f, 1.17f, 1.0f), new Vector3(1.76f, 0.05f, 0.11f), k.Table, false);
            Loc01Util.Box("PeDaCama", g, new Vector3(0f, 0.3f, -1.02f), new Vector3(1.6f, 0.4f, 0.06f), k.Body, false);
            Loc01Util.Box("Colcha", g, new Vector3(0f, 0.53f, -0.3f), new Vector3(1.54f, 0.05f, 1.3f), m.Blanket, false);
            Loc01Util.Box("DobraColcha", g, new Vector3(0f, 0.56f, 0.4f), new Vector3(1.54f, 0.06f, 0.2f), m.Blanket, false);
            foreach (float x in new[] { -0.37f, 0.37f })
            {
                var pillow = Loc01Util.Box("Travesseiro", g, new Vector3(x, 0.58f, 0.75f), new Vector3(0.58f, 0.13f, 0.36f), m.White, false);
                pillow.transform.localRotation = Quaternion.Euler(8f, x * 6f, 0f);
            }
            P.Solid(g, 0f, 0.3f, 0f, 1.7f, 0.6f, 2.1f);
        }

        /// <summary>Guarda-roupa alto de duas portas na divisória oeste (frente para o leste).</summary>
        static void BuildWardrobe(Transform room, Loc01KitchenFinish.Materials k)
        {
            var r = Loc01Plan.Bedroom;
            var g = P.At(room, WardrobeName, r.xMin + 0.34f, Y0, r.yMin + 0.66f, 90f);
            Loc01Util.Box("Corpo", g, new Vector3(0f, 1.05f, 0f), new Vector3(1.2f, 2.1f, 0.58f), k.Body, false);
            var front = Loc01Util.Group("Portas", g);
            front.localRotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (int side in new[] { -1, 1 })
                Loc01KitchenFinish.Door(front, k, side < 0 ? 1 : 2, side * 0.29f, 1.05f, 0.57f, 2.0f, 0.29f, -side, 1.05f);
            Loc01Util.Box("Cornija", g, new Vector3(0f, 2.12f, 0.02f), new Vector3(1.26f, 0.05f, 0.64f), k.Table, false);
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
