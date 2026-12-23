using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Quarto do casal (noroeste do 2º andar): cama de casal, criados-mudos com abajur, guarda-roupa, cômoda, espelho, tapete e quadro.</summary>
    public static class Loc01BedroomBuilder
    {
        public const string BedName = "CamaCasal";
        public const string WardrobeName = "GuardaRoupa";
        public const string NightstandName = "CriadoMudo";
        const float Y0 = Loc01Util.UpperFloorY;

        public static void Build(Transform upper, Loc01Materials m)
        {
            var room = Loc01Util.Group("QuartoCasal", upper);
            BuildBed(room, m);
            BuildWardrobe(room, m);
            Rug(room, m);

            foreach (float x in new[] { -9.5f, -6.9f })
                Loc01Props.Place("painted_wooden_nightstand", room, NightstandName, new Vector3(x, Y0, 4.3f), 180f, 0.55f, true);
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, "Abajur", new Vector3(-9.5f, Y0 + 0.55f, 4.3f), 180f, 0.4f));
            AddLamp(room, "LuzAbajur", new Vector3(-9.45f, Y0 + 0.95f, 4.2f), new Color(1f, 0.72f, 0.42f), 2.2f, 5f);

            Loc01Props.Place("drawer_cabinet", room, "Comoda", new Vector3(-5.5f, Y0, 4.35f), 180f, 1.3f, true);
            Loc01Props.Place("ornate_mirror_01", room, "EspelhoQuarto", new Vector3(-5.5f, Y0 + 1.4f, 4.56f), 180f, 0.8f);
            Loc01Props.Place("hanging_picture_frame_01", room, "QuadroCama", new Vector3(-8.2f, Y0 + 1.5f, 4.56f), 180f, 0.6f);
            Loc01Props.Place("potted_plant_04", room, "PlantaQuarto", new Vector3(-6.0f, Y0, 1.95f), 0f, 0.8f, true);
            // Interruptor ao lado da porta (no lado do corredor) e tomadas atrás dos criados-mudos
            Loc01DetailBuilder.Switch(room, m, new Vector3(-8.9f, Y0 + 1.2f, 1.45f), 0f);
            Loc01DetailBuilder.Socket(room, m, new Vector3(-9.0f, Y0 + 0.3f, 4.55f), 180f);
            BuildExtras(room, m);
        }

        /// <summary>Segundo abajur, objetos na cômoda, quadro do casamento, cadeira com roupa e cesto: o quarto de quem acabou de se casar.</summary>
        static void BuildExtras(Transform room, Loc01Materials m)
        {
            Loc01Props.NoShadows(Loc01Props.Place("desk_lamp_arm_01", room, "AbajurDireita", new Vector3(-6.9f, Y0 + 0.55f, 4.3f), 180f, 0.4f));
            AddLamp(room, "LuzAbajurDireita", new Vector3(-6.85f, Y0 + 0.95f, 4.2f), new Color(1f, 0.72f, 0.42f), 1.8f, 4.5f);
            Loc01Props.Place("fancy_picture_frame_01", room, "QuadroCasamento", new Vector3(-10.3f, Y0 + 1.6f, 4.56f), 180f, 0.46f);
            // Em cima da cômoda (topo a 1,3 m): retrato do casamento, vidros de perfume, caixinha de joias
            float top = Y0 + 1.3f;
            Loc01Props.Place("standing_picture_frame_01", room, "RetratoCasamento", new Vector3(-5.85f, top, 4.3f), 190f, 0.25f);
            var glass = Loc01Materials.Plain("M_Loc01_Perfume", new Color(0.8f, 0.55f, 0.65f), 0.9f);
            P.Cyl(room, "Perfume1", -5.35f, top + 0.06f, -4.3f, 0.025f, 0.12f, glass);
            P.Cyl(room, "Perfume2", -5.25f, top + 0.045f, -4.35f, 0.03f, 0.09f, m.Glass);
            Loc01Util.Box("CaixaJoias", room, new Vector3(-5.1f, top + 0.04f, 4.3f), new Vector3(0.18f, 0.08f, 0.12f), m.WoodDark, false, false);
            // Cadeira com roupa jogada, perto da janela oeste (fora do caminho da porta)
            var chair = Loc01Props.Place("dining_chair_02", room, "CadeiraRoupa", new Vector3(-11.1f, Y0, 2.0f), 90f, 0.9f, true);
            var shirt = Loc01Materials.Plain("M_Loc01_CamisaCadeira", new Color(0.35f, 0.55f, 0.75f), 0.05f);
            var jeans = Loc01Materials.Plain("M_Loc01_JeansCadeira", new Color(0.18f, 0.25f, 0.42f), 0.05f);
            Loc01Util.Box("CamisaNoEncosto", room, new Vector3(-11.3f, Y0 + 0.78f, 2.0f), new Vector3(0.06f, 0.4f, 0.4f), shirt, false, false).transform.localRotation = Quaternion.Euler(6f, 0f, 4f);
            Loc01Util.Box("CalcaNoAssento", room, new Vector3(-11.05f, Y0 + 0.5f, 2.0f), new Vector3(0.36f, 0.08f, 0.42f), jeans, false, false);
            Loc01Props.Place("wicker_basket_02", room, "CestoDeRoupa", new Vector3(-11.0f, Y0, 2.85f), 70f, 0.38f, true);
        }

        static void BuildBed(Transform room, Loc01Materials m)
        {
            var g = P.At(room, BedName, -8.2f, Y0, 3.45f);
            Loc01Util.Box("Estrado", g, new Vector3(0f, 0.15f, 0f), new Vector3(1.7f, 0.3f, 2.0f), m.WoodDark);
            Loc01Util.Box("Colchao", g, new Vector3(0f, 0.41f, -0.02f), new Vector3(1.6f, 0.22f, 1.9f), m.Sheet, false);
            Loc01Util.Box("Cabeceira", g, new Vector3(0f, 0.65f, 1.0f), new Vector3(1.8f, 1.0f, 0.08f), m.WoodLight, false);
            Loc01Util.Box("PeDaCama", g, new Vector3(0f, 0.4f, -1.02f), new Vector3(1.7f, 0.5f, 0.06f), m.WoodDark, false);
            Loc01Util.Box("Colcha", g, new Vector3(0f, 0.53f, -0.3f), new Vector3(1.64f, 0.05f, 1.3f), m.Blanket, false);
            Loc01Util.Box("DobraColcha", g, new Vector3(0f, 0.56f, 0.4f), new Vector3(1.64f, 0.06f, 0.2f), m.Blanket, false);
            foreach (float x in new[] { -0.4f, 0.4f })
            {
                var pillow = Loc01Util.Box("Travesseiro", g, new Vector3(x, 0.58f, 0.75f), new Vector3(0.62f, 0.13f, 0.38f), m.White, false);
                pillow.transform.localRotation = Quaternion.Euler(8f, x * 6f, 0f);
            }
            P.Solid(g, 0f, 0.3f, 0f, 1.8f, 0.6f, 2.1f);
        }

        /// <summary>Guarda-roupa de duas portas no canto noroeste (frente para o leste).</summary>
        static void BuildWardrobe(Transform room, Loc01Materials m)
        {
            var g = P.At(room, WardrobeName, -11.35f, Y0, 3.95f, 90f);
            Loc01Util.Box("Corpo", g, new Vector3(0f, 1.05f, 0f), new Vector3(1.3f, 2.1f, 0.6f), m.WoodLight, false);
            foreach (float x in new[] { -0.32f, 0.32f })
            {
                Loc01Util.Box("Porta", g, new Vector3(x, 1.05f, 0.31f), new Vector3(0.6f, 2.0f, 0.02f), m.WoodDark, false);
                Loc01Util.Box("Puxador", g, new Vector3(Mathf.Sign(x) * 0.05f, 1.0f, 0.34f), new Vector3(0.02f, 0.25f, 0.03f), m.Gold, false, false);
            }
            Loc01Util.Box("Cornija", g, new Vector3(0f, 2.12f, 0.02f), new Vector3(1.36f, 0.05f, 0.66f), m.WoodDark, false);
            P.Solid(g, 0f, 1.05f, 0f, 1.3f, 2.1f, 0.6f);
        }

        static void Rug(Transform room, Loc01Materials m)
        {
            Loc01Util.Box("TapeteQuarto", room, new Vector3(-8.2f, Y0 + 0.008f, 2.5f), new Vector3(2.6f, 0.016f, 1.5f), m.RugLiving, false, false);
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
