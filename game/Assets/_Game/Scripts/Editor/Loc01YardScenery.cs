using UnityEngine;
using UnityEngine.Rendering;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Resto do quintal (quintal.tscn / montar_cenario.gd do Godot, Z invertido): botijão, bola, sacos, arbustos e vasos, vassoura e mangueira
    /// no muro, ar-condicionado e medidor na parede da casa, varal de luzinhas, árvore e as luzes quentes do fim de tarde.
    /// Suposição: ar-condicionado em primitivas (o FBX do Poly Haven traz 4 variantes juntas, sem como separar sem conferir no Editor).
    /// Grama, flores, canteiros e trepadeira: Loc01GardenBuilder.
    /// </summary>
    public static class Loc01YardScenery
    {
        public const string TreeName = "Arvore";
        public const string AirConName = "ArCondicionado";
        public const string LightsName = "VaralDeLuzinhas";
        public const string GasName = "Botijao";
        /// <summary>O que está preso na face externa da parede leste: some junto com ela (HouseFacadeToggle).</summary>
        public const string WallAttachmentsName = "EastWallAttachments";
        public static readonly Vector3 TreePosition = new Vector3(5.4f, 0f, 3.7f);

        public static void Build(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            BuildFloorObjects(yard, y);
            BuildPlants(yard, y);
            BuildWallObjects(yard, house, y);
            BuildStringLights(yard, y);
            BuildTree(yard, y);
            BuildYardLights(yard);
        }

        static void BuildFloorObjects(Transform yard, Loc01YardMaterials y)
        {
            var gas = Loc01Props.Place("small_lpg_tank", yard, GasName, P.G(10.6f, 0f, -4.5f), 180f - 30f, 0.64f);
            P.Solid(gas, 0f, 0.32f, 0f, 0.42f, 0.64f, 0.42f);
            Loc01Props.Place("dirty_football", yard, "Bola", P.G(9.5f, 0f, -2.1f), 0f, 0.22f, false, null, "LOD0");
            var bag1 = Loc01Props.Place("trashbag", yard, "SacoDeLixo1", P.G(15.35f, 0f, 2.2f), 180f - 20f, 0.57f);
            P.Solid(bag1, 0f, 0.28f, 0f, 0.5f, 0.56f, 0.45f);
            var bag2 = Loc01Props.Place("trashbag", yard, "SacoDeLixo2", P.G(15.2f, 0f, 3.2f), 180f + 40f, 0.48f);
            P.Solid(bag2, 0f, 0.24f, 0f, 0.45f, 0.48f, 0.4f);
            Loc01Props.Place("cement_bag", yard, "SacoDeCimento", P.G(3.4f, 0f, 4.2f), 180f - 25f, 0.18f);
        }

        static void BuildPlants(Transform yard, Loc01YardMaterials y)
        {
            var bush = Loc01Props.Place("shrub_02", yard, "ArbustoCanto", P.G(3.55f, 0f, -3.95f), 180f - 40f, 0.85f, false, null, "_b");
            P.Solid(bush, 0f, 0.5f, 0f, 0.9f, 1.0f, 0.9f);
            // Vasos de barro com plantas (pote e planta em escalas do Godot: 1,7 e 1,35)
            Pot(yard, "VasoA", 6.1f, -4.42f, 0.37f, "_a", 0.6f, 0.3f, 25f);
            Pot(yard, "VasoB", 6.85f, -4.5f, 0.30f, "_b", 0.52f, 0.23f, 25f);
        }

        static void Pot(Transform yard, string name, float x, float gz, float potHeight, string plantPart, float plantHeight, float plantY, float yaw)
        {
            var g = Loc01Props.Place("planter_pot_clay", yard, name, P.G(x, 0f, gz), 0f, potHeight);
            P.Solid(g, 0f, 0.17f, 0f, 0.4f, 0.34f, 0.4f);
            Loc01Props.Place("shrub_03", g, "Planta", new Vector3(0f, plantY, 0f), yaw, plantHeight, false, null, plantPart);
        }

        static void BuildWallObjects(Transform yard, Loc01Materials house, Loc01YardMaterials y)
        {
            // Vassoura em pé e mangueira no muro norte (face do quintal em z = 4,85)
            Loc01Props.Place("plastic_broom", yard, "Vassoura", new Vector3(9.55f, 0f, 4.7f), 0f, 1.2f);
            Loc01Props.Place("garden_hose_wall_mounted_01", yard, "Mangueira", new Vector3(8.2f, 0.78f, 4.72f), 180f, 0.56f);

            // Ar-condicionado na parede leste da casa (face externa em x = 2,15), com grade e abas
            var attached = Loc01Util.Group(WallAttachmentsName, yard);
            var ac = P.At(attached, AirConName, Loc01Plan.EastX + 0.3f, 0f, -2.6f);
            Loc01Util.Box("Corpo", ac, new Vector3(0f, 2.22f, 0f), new Vector3(0.3f, 0.55f, 0.8f), house.White);
            Loc01Util.Box("Frente", ac, new Vector3(0.152f, 2.22f, 0f), new Vector3(0.01f, 0.5f, 0.74f), house.DarkMetal, false, false);
            var fan = Loc01Prims.Cyl(ac, "Grade", 0f, 2.22f, 0f, 0.2f, 0.01f, house.Black);
            fan.transform.localPosition = new Vector3(0.16f, 2.22f, 0.12f);
            fan.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            for (int i = 0; i < 4; i++)
                Loc01Util.Box("Aba", ac, new Vector3(0.155f, 2.1f + i * 0.07f, -0.22f), new Vector3(0.012f, 0.02f, 0.28f), house.Skirting, false, false);
            Loc01Util.Box("Suporte", ac, new Vector3(-0.1f, 1.92f, 0f), new Vector3(0.12f, 0.04f, 0.7f), house.DarkMetal, false, false);

            // Medidor de luz (caixa do Poly Haven) e eletroduto
            var box = Loc01Props.Place("power_box_01", attached, "Medidor", new Vector3(Loc01Plan.EastX + 0.2f, 1.1f, -1.6f), 90f, 0.5f);
            P.Solid(box, 0f, 0.25f, 0f, 0.1f, 0.5f, 0.35f);
            var conduit = Loc01Util.Group("Eletroduto", attached);
            Loc01Util.Box("Subida", conduit, new Vector3(Loc01Plan.EastX + 0.22f, 1.91f, -1.6f), new Vector3(0.03f, 0.58f, 0.03f), y.Gray, false, false);
            Loc01Util.Box("Lateral", conduit, new Vector3(Loc01Plan.EastX + 0.22f, 2.2f, -1.99f), new Vector3(0.03f, 0.03f, 0.78f), y.Gray, false, false);
        }

        // ---------- Varal de luzinhas ----------

        static void BuildStringLights(Transform yard, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group(LightsName, yard);
            // início (parede da casa), fim, flecha da curva, quantas lâmpadas; z já na Unity
            var a1 = new Vector3(2.25f, 3.0f, 2.2f); var b1 = new Vector3(15.8f, 2.25f, 2.2f);
            var a2 = new Vector3(2.25f, 3.0f, -1.3f); var b2 = new Vector3(13.45f, 2.65f, -2.55f);
            var wire = Loc01Materials.Plain("M_Quintal_Fio", new Color(0.03f, 0.03f, 0.03f), 0.2f);
            var rng = new System.Random(8);
            int light = 0;
            foreach (var (a, b, sag, n) in new[] { (a1, b1, 0.5f, 15), (a2, b2, 0.38f, 12) })
            {
                var line = new GameObject("Fio").AddComponent<LineRenderer>();
                line.transform.SetParent(g, false);
                line.useWorldSpace = false;
                line.positionCount = 24;
                for (int i = 0; i < 24; i++) line.SetPosition(i, WirePoint(a, b, sag, i / 23f));
                line.widthMultiplier = 0.012f;
                line.sharedMaterial = wire;
                line.shadowCastingMode = ShadowCastingMode.Off;
                for (int i = 0; i < n; i++)
                {
                    float t = 0.05f + 0.9f * i / (n - 1) + ((float)rng.NextDouble() - 0.5f) * 0.02f;
                    var p = WirePoint(a, b, sag, t);
                    var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bulb.name = "Lampada";
                    Object.DestroyImmediate(bulb.GetComponent<Collider>());
                    bulb.transform.SetParent(g, false);
                    bulb.transform.localPosition = p + Vector3.down * 0.05f;
                    bulb.transform.localScale = Vector3.one * 0.07f;
                    var mr = bulb.GetComponent<MeshRenderer>();
                    mr.sharedMaterial = y.Bulb;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                    if (i % 4 != 2) continue;
                    light++;
                    Loc01LightingBuilder.AddLight(g, "LuzFio" + light, LightType.Point, p + Vector3.down * 0.2f, Quaternion.identity, new Color(1f, 0.7f, 0.38f), 2f, 3.6f, 0f, false, 0);
                }
            }
            var cloth = Loc01Util.Box("PanoDePrato", g, WirePoint(a1, b1, 0.5f, 0.3f) + Vector3.down * 0.4f, new Vector3(0.46f, 0.78f, 0.012f), y.Checker, false, false);
            cloth.transform.localRotation = Quaternion.Euler(0f, 4f, 0f);
        }

        /// <summary>Ponto da curva do fio: reta entre os extremos com flecha parabólica para baixo (t de 0 a 1).</summary>
        static Vector3 WirePoint(Vector3 a, Vector3 b, float sag, float t)
        {
            return Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        }

        // ---------- Árvore ----------

        /// <summary>
        /// Árvore nova (tronco, galhos e copa de cards de folha, veja Loc01TreeBuilder) no canto noroeste do quintal. Com a câmera a sudeste,
        /// a copa se projeta para o norte, fora da área jogável, e nunca cobre a churrasqueira, a mesa nem os personagens.
        /// </summary>
        static void BuildTree(Transform yard, Loc01YardMaterials y)
        {
            var t = Loc01TreeBuilder.Build(yard, TreeName, TreePosition, 1f, 123);
            var col = t.gameObject.AddComponent<CapsuleCollider>();
            col.radius = 0.3f; col.height = 1.6f; col.center = new Vector3(0f, 0.8f, 0f);
        }

        // ---------- Luz do fim de tarde ----------

        /// <summary>Luzes quentes sem sombra sobre o quintal: o churrasco é claro e quente de propósito (fim de tarde), não escuro como a casa.</summary>
        static void BuildYardLights(Transform yard)
        {
            var warm = new Color(1f, 0.78f, 0.5f);
            Loc01LightingBuilder.AddLight(yard, "LuzQuintal1", LightType.Point, new Vector3(6.5f, 4.5f, 0f), Quaternion.identity, warm, 9f, 13f, 0f, false, 0);
            Loc01LightingBuilder.AddLight(yard, "LuzQuintal2", LightType.Point, new Vector3(12.5f, 4.2f, 0f), Quaternion.identity, warm, 8f, 12f, 0f, false, 0);
        }
    }
}
