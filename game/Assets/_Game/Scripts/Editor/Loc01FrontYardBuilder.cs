using UnityEngine;
using F = Game.Editor.Loc01Foliage;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Frente da casa (sul) com vida: tapete e vasos na porta, floreiras sob as janelas, luz da varanda, varal de roupa com peças penduradas
    /// e uma bicicleta encostada na parede. Tudo em primitivas texturizadas e FBX do Poly Haven (CC0).
    /// </summary>
    public static class Loc01FrontYardBuilder
    {
        public const string GroupName = "VidaDaFrente";
        public const string ClotheslineName = "Varal";
        public const string BikeName = "Bicicleta";
        public const float WallFaceZ = Loc01Plan.FrontFaceZ; // face externa da parede da frente

        public static void Build(Transform root, Loc01Materials m, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group(GroupName, root);
            BuildDoorDecor(g, m);
            BuildClothesline(g, m, y);
            BuildBike(g, m);
        }

        static void BuildDoorDecor(Transform g, Loc01Materials m)
        {
            Loc01Util.Box("TapeteEntrada", g, new Vector3(Loc01Plan.FrontDoorX, 0.012f, WallFaceZ - 0.4f), new Vector3(1.0f, 0.024f, 0.6f), m.RugKitchen, false, false);
            Loc01Props.Place("potted_plant_02", g, "PlantaPorta", new Vector3(Loc01Plan.FrontDoorX + 1.05f, 0f, WallFaceZ - 0.35f), 20f, 0.85f, true);
            var pot = Loc01Props.Place("planter_pot_clay", g, "VasoPorta", new Vector3(Loc01Plan.FrontDoorX - 1.05f, 0f, WallFaceZ - 0.35f), 0f, 0.4f, true);
            var flowers = new F.CardBatch();
            for (int i = 0; i < 4; i++)
                flowers.Cross(pot.position + new Vector3(Mathf.Lerp(-0.07f, 0.07f, i / 3f), 0.36f, (i % 2) * 0.05f), 0.35f, 0.4f, 35f * i, F.Cell(i % 4, 2, 2));
            flowers.Spawn(g, "FloresVasoPorta", F.Cutout("M_Folhagem_Flores", "flores.png", Color.white));

            // Floreiras sob as janelas da frente, com flores e tufos
            var box = new F.CardBatch();
            var rng = new System.Random(5);
            foreach (float x in new[] { Loc01Plan.KitchenWindowX, Loc01Plan.LivingWindowX })
            {
                var fl = Loc01Props.Place("planter_box_01", g, "Floreira", new Vector3(x, 0f, WallFaceZ - 0.3f), 0f, 0.42f, true);
                for (int i = 0; i < 9; i++)
                {
                    var p = fl.position + new Vector3(F.Range(rng, -0.38f, 0.38f), 0.34f, F.Range(rng, -0.1f, 0.1f));
                    float s = F.Range(rng, 0.3f, 0.5f);
                    if (i % 3 == 0) box.Cross(p, s * 1.4f, s * 0.8f, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2));
                    else box.Cross(p, s, s, F.Range(rng, 0f, 180f), F.Cell(rng.Next(0, 4), 2, 2));
                }
            }
            box.Spawn(g, "FloresFloreira", F.Cutout("M_Folhagem_Flores", "flores.png", Color.white));
            // Luz da varanda, quente, sobre a porta (sem sombra)
            // A luminária em si (presa na parede) é montada pela fachada, dentro do grupo que some com a parede (ver BuildPorchLamp)
            Loc01LightingBuilder.AddLight(g, "LuzVaranda", LightType.Point, new Vector3(Loc01Plan.FrontDoorX, 2.3f, WallFaceZ - 0.5f), Quaternion.identity, new Color(1f, 0.75f, 0.45f), 3.2f, 5f, 0f, false, 0);
        }

        public const string PorchLampName = "LuminariaPorta";
        public const float PorchLampX = Loc01Plan.FrontDoorX, PorchLampY = 2.45f;

        /// <summary>
        /// Luminária da porta: placa na parede, braço saindo para fora e cúpula com a lâmpada acesa pendurada. Fica DENTRO do grupo
        /// da parede da frente do térreo (quem chama passa o pai), para sumir junto com ela e não flutuar quando o Daniel entra.
        /// </summary>
        public static void BuildPorchLamp(Transform wallGroup, Loc01Materials m)
        {
            var lamp = P.At(wallGroup, PorchLampName, PorchLampX, PorchLampY, WallFaceZ);
            Loc01Util.Box("Placa", lamp, new Vector3(0f, 0f, -0.01f), new Vector3(0.12f, 0.2f, 0.02f), m.DarkMetal, false, false);
            Loc01Util.Box("Braco", lamp, new Vector3(0f, 0.08f, -0.12f), new Vector3(0.03f, 0.03f, 0.22f), m.DarkMetal, false, false);
            P.Cyl(lamp, "Haste", 0f, 0.045f, 0.23f, 0.01f, 0.07f, m.DarkMetal).GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            P.Cyl(lamp, "Cupula", 0f, 0.0f, 0.23f, 0.095f, 0.04f, m.Gold).GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var glow = Loc01Materials.Plain("M_Loc01_LampadaVaranda", new Color(1f, 0.9f, 0.65f), 0.3f);
            Loc01Materials.EnableEmission(glow);
            glow.SetColor("_EmissionColor", new Color(1.6f, 1.1f, 0.5f));
            P.Cyl(lamp, "Lampada", 0f, -0.07f, 0.23f, 0.06f, 0.1f, glow).GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // ---------- Varal ----------

        static void BuildClothesline(Transform g, Loc01Materials m, Loc01YardMaterials y)
        {
            var line = Loc01Util.Group(ClotheslineName, g);
            const float z = -6.6f, x0 = -11.3f, x1 = -6.7f, top = 2.0f;
            foreach (float x in new[] { x0, x1 })
            {
                var pole = P.At(line, "PosteVaral", x, 0f, z);
                P.Cyl(pole, "Poste", 0f, top / 2f, 0f, 0.045f, top, y.WoodPole);
                Loc01Util.Box("Travessa", pole, new Vector3(0f, top - 0.05f, 0f), new Vector3(0.05f, 0.05f, 0.7f), y.WoodPole, false);
                P.Solid(pole, 0f, top / 2f, 0f, 0.12f, top, 0.12f);
            }
            var wire = Loc01Materials.Plain("M_Quintal_Fio", new Color(0.03f, 0.03f, 0.03f), 0.2f);
            foreach (float dz in new[] { -0.3f, 0f, 0.3f })
                Loc01Util.Box("Corda", line, new Vector3((x0 + x1) / 2f, top - 0.06f, z + dz), new Vector3(x1 - x0, 0.012f, 0.012f), wire, false, false);
            var cloth = new[]
            {
                Loc01Materials.Plain("M_Roupa_Azul", new Color(0.25f, 0.45f, 0.7f), 0.05f), Loc01Materials.Plain("M_Roupa_Amarela", new Color(0.9f, 0.75f, 0.3f), 0.05f),
                Loc01Materials.Plain("M_Roupa_Branca", new Color(0.88f, 0.86f, 0.8f), 0.05f), Loc01Materials.Plain("M_Roupa_Rosa", new Color(0.85f, 0.5f, 0.55f), 0.05f)
            };
            // x, linha (z), largura, altura, material
            var pieces = new[]
            {
                (-10.8f, 0.3f, 0.5f, 0.7f, 0), (-10.1f, 0.3f, 0.55f, 0.75f, 1), (-9.3f, 0.3f, 0.5f, 0.45f, 3), (-8.6f, 0.3f, 0.4f, 0.8f, 2),
                (-10.0f, 0f, 1.3f, 0.9f, 2), (-8.4f, 0f, 0.55f, 0.7f, 0), (-7.6f, 0f, 0.5f, 0.65f, 3),
                (-10.6f, -0.3f, 0.45f, 0.6f, 1), (-9.6f, -0.3f, 0.6f, 0.4f, 0), (-8.7f, -0.3f, 0.5f, 0.7f, 2)
            };
            foreach (var (px, dz, w, h, mi) in pieces)
            {
                var piece = Loc01Util.Box("Roupa", line, new Vector3(px, top - 0.07f - h / 2f, z + dz), new Vector3(w, h, 0.012f), cloth[mi], false, false);
                piece.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(px * 7f) * 3f);
            }
        }

        // ---------- Bicicleta encostada na parede ----------

        static void BuildBike(Transform g, Loc01Materials m)
        {
            var bike = P.At(g, BikeName, Loc01Plan.WestX + 1.0f, 0f, WallFaceZ - 0.3f);
            bike.localRotation = Quaternion.Euler(14f, 0f, 0f); // top inclinado para a parede (norte)
            var tire = m.Black;
            var rimMat = Loc01Materials.Plain("M_Bicicleta_Aro", new Color(0.5f, 0.52f, 0.55f), 0.5f, 0.7f);
            var frameMat = Loc01Materials.Plain("M_Bicicleta_Quadro", new Color(0.7f, 0.12f, 0.1f), 0.5f, 0.4f);
            foreach (float wx in new[] { -0.52f, 0.52f })
            {
                Disc(bike, "Pneu", new Vector3(wx, 0.34f, 0f), 0.34f, 0.045f, tire);
                Disc(bike, "Aro", new Vector3(wx, 0.34f, 0f), 0.27f, 0.052f, rimMat);
                Disc(bike, "Cubo", new Vector3(wx, 0.34f, 0f), 0.04f, 0.09f, tire);
            }
            Rod(bike, "TuboSelim", new Vector3(-0.18f, 0.36f, 0f), new Vector3(-0.28f, 0.9f, 0f), 0.03f, frameMat);
            Rod(bike, "TuboSuperior", new Vector3(-0.28f, 0.82f, 0f), new Vector3(0.38f, 0.8f, 0f), 0.03f, frameMat);
            Rod(bike, "TuboDiagonal", new Vector3(-0.18f, 0.36f, 0f), new Vector3(0.38f, 0.8f, 0f), 0.035f, frameMat);
            Rod(bike, "BainhaTraseira", new Vector3(-0.52f, 0.34f, 0.04f), new Vector3(-0.18f, 0.36f, 0.03f), 0.02f, frameMat);
            Rod(bike, "Garfo", new Vector3(0.52f, 0.34f, 0.04f), new Vector3(0.4f, 0.84f, 0.03f), 0.022f, frameMat);
            Rod(bike, "Mesa", new Vector3(0.4f, 0.84f, 0f), new Vector3(0.36f, 0.98f, 0f), 0.025f, m.DarkMetal);
            Rod(bike, "Guidao", new Vector3(0.36f, 0.98f, -0.28f), new Vector3(0.36f, 0.98f, 0.28f), 0.022f, m.DarkMetal);
            Loc01Util.Box("Selim", bike, new Vector3(-0.3f, 0.93f, 0f), new Vector3(0.24f, 0.05f, 0.11f), m.Black, false);
            Loc01Util.Box("Pedal", bike, new Vector3(-0.18f, 0.28f, 0.13f), new Vector3(0.12f, 0.025f, 0.07f), m.Black, false, false);
            P.Solid(bike, 0f, 0.5f, 0f, 1.4f, 1.0f, 0.25f);
        }

        static void Disc(Transform parent, string name, Vector3 pos, float radius, float thick, Material mat)
        {
            var d = Loc01Prims.Cyl(parent, name, pos.x, pos.y, -pos.z, radius, thick, mat);
            d.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // eixo do cilindro vira o Z: disco em pé
            Object.DestroyImmediate(d.GetComponent<Collider>());
        }

        /// <summary>Barra fina entre dois pontos locais.</summary>
        static void Rod(Transform parent, string name, Vector3 a, Vector3 b, float thickness, Material mat)
        {
            var r = Loc01Util.Box(name, parent, (a + b) / 2f, new Vector3(thickness, (b - a).magnitude, thickness), mat, false, false);
            r.transform.localRotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
        }
    }
}
