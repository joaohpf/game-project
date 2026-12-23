using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Sinais de uso em cima dos móveis da cozinha: louça, pano de prato, potes, fruta, revista, fio e ímãs. Sem colisão e sem brilho
    /// (nada que pareça pista ou atrapalhe andar). Coordenadas no padrão do Godot (z invertido).
    /// </summary>
    public static class Loc01KitchenLife
    {
        public const string GroupName = "KitchenLife";

        public static void Build(Transform moveis, Loc01Materials m, Loc01KitchenFinish.Materials k)
        {
            var g = Loc01Util.Group(GroupName, moveis);
            var red = Loc01Materials.Plain("M_Loc01_FrutaVermelha", new Color(0.55f, 0.1f, 0.07f), 0.45f);
            var orange = Loc01Materials.Plain("M_Loc01_FrutaLaranja", new Color(0.8f, 0.42f, 0.08f), 0.3f);
            var yellow = Loc01Materials.Plain("M_Loc01_FrutaAmarela", new Color(0.82f, 0.66f, 0.15f), 0.3f);
            var paper = Loc01Materials.Plain("M_Loc01_Revista", new Color(0.78f, 0.76f, 0.7f), 0.25f);

            // Panos de prato pendurados no forno e na pia
            const float wall = -Loc01Plan.InNorth; // "gz" da parede norte
            P.GBox(g, "PanoDePrato", Loc01Plan.StoveX - 0.03f, 0.6f, wall + 0.74f, 0.24f, 0.32f, 0.016f, m.Fabric);
            P.GBox(g, "PanoDePrato", Loc01Plan.SinkX - 0.3f, 0.55f, wall + 0.79f, 0.2f, 0.28f, 0.016f, m.Fabric);

            // Louça: pilha de pratos no balcão direito e dois pratos com copo na mesa
            for (int i = 0; i < 5; i++) P.Cyl(g, "Prato", Loc01Plan.EastCounterX - 0.27f, 0.916f + i * 0.014f, wall + 0.53f, 0.11f - i * 0.002f, 0.01f, m.Ceramic);
            foreach (var (dx, dz) in new[] { (-0.24f, -0.18f), (0.2f, 0.55f) })
            {
                float x = Loc01KitchenBuilder.TableX + dx, gz = Loc01KitchenBuilder.TableGz + dz;
                P.Cyl(g, "Prato", x, 0.792f, gz, 0.13f, 0.01f, m.Ceramic);
                P.Cyl(g, "Prato", x, 0.8f, gz, 0.08f, 0.006f, m.Porcelain);
                P.Cyl(g, "Copo", x + 0.17f, 0.835f, gz - 0.08f, 0.032f, 0.1f, m.Glass);
            }

            // Potes com tampa de madeira e utensílios junto da pia
            float px = Loc01Plan.WestCounterX - 0.25f;
            foreach (var (r, h, body) in new[] { (0.07f, 0.2f, m.Ceramic), (0.06f, 0.16f, m.Green), (0.05f, 0.12f, m.Ceramic) })
            {
                P.Cyl(g, "Pote", px, 0.91f + h / 2f, wall + 0.19f, r, h, body);
                P.Cyl(g, "TampaPote", px, 0.922f + h, wall + 0.19f, r * 1.04f, 0.024f, k.Table);
                px += r + 0.09f;
            }

            // Fruta na fruteira
            var fruit = new[] { (-0.05f, 0.01f, red), (0.045f, 0.035f, orange), (0.02f, -0.05f, yellow), (-0.02f, 0.06f, orange) };
            foreach (var (dx, dz, mat) in fruit) Ball(g, new Vector3(Loc01KitchenBuilder.TableX + dx, 0.855f, -(Loc01KitchenBuilder.TableGz - 0.35f) + dz), 0.075f, mat);

            // Revista esquecida no canto da mesa
            float rx = Loc01KitchenBuilder.TableX + 0.25f, rz = Loc01KitchenBuilder.TableGz + 0.03f;
            var magazine = P.GBox(g, "Revista", rx, 0.792f, rz, 0.2f, 0.01f, 0.28f, paper);
            magazine.transform.localRotation = Quaternion.Euler(0f, 24f, 0f);
            var title = P.GBox(g, "CapaRevista", rx, 0.798f, rz, 0.16f, 0.002f, 0.12f, red);
            title.transform.localRotation = Quaternion.Euler(0f, 24f, 0f);

            // Fio do micro-ondas até a tomada
            const float n = Loc01Plan.InNorth, cx = Loc01Plan.EastCounterX;
            var path = new[] { new Vector3(cx + 0.22f, 0.93f, n - 0.15f), new Vector3(cx + 0.35f, 0.925f, n - 0.11f), new Vector3(cx + 0.36f, 1.13f, n - 0.02f) };
            for (int i = 0; i < path.Length - 1; i++)
            {
                var wire = Loc01Util.Box("Fio", g, (path[i] + path[i + 1]) / 2f, new Vector3(0.012f, 0.012f, (path[i + 1] - path[i]).magnitude), m.Black, false, false);
                wire.transform.localRotation = Quaternion.LookRotation(path[i + 1] - path[i]);
            }

            // Ímãs e um postal na lateral da geladeira
            const float side = Loc01Plan.FridgeX + 0.466f, front = Loc01Plan.FridgeZ;
            P.GBox(g, "Postal", side, 1.42f, -(front + 0.02f), 0.006f, 0.16f, 0.22f, paper);
            var magnets = new[] { (1.52f, 0.06f, red), (1.1f, -0.13f, yellow), (0.95f, 0.14f, m.PaintBlue), (1.3f, -0.2f, orange) };
            foreach (var (y, dz, mat) in magnets) P.GBox(g, "Ima", side + 0.008f, y, -(front + dz), 0.014f, 0.05f, 0.05f, mat);
        }

        static void Ball(Transform parent, Vector3 pos, float diameter, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Fruta";
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * diameter;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }
}
