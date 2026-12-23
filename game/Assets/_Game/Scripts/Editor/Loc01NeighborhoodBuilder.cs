using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Entorno da casa: casas vizinhas simples mas texturizadas (reboco colorido, telhado de duas águas, janelas com luz, portão) atrás dos muros,
    /// rua na frente (sul) com calçada, meio-fio, faixa central e poste com luz, e árvores no fundo. Visual apenas (colisão só no meio-fio e calçada).
    /// </summary>
    public static class Loc01NeighborhoodBuilder
    {
        public const string GroupName = "Vizinhanca";
        public const string StreetName = "Rua";
        public const string PoleName = "PosteDeRua";
        public const string HouseName = "CasaVizinha";
        public const string PoleLightName = "LuzPoste";
        public const float SidewalkInnerZ = -8.0f, SidewalkOuterZ = -9.6f, RoadEndZ = -16.5f;

        public static void Build(Transform root, Loc01Materials m, Loc01YardMaterials y)
        {
            var g = Loc01Util.Group(GroupName, root);
            BuildStreet(g, m, y);
            BuildNeighbors(g, m, y);
            BuildBackgroundTrees(g);
        }

        // ---------- Rua ----------

        static void BuildStreet(Transform g, Loc01Materials m, Loc01YardMaterials y)
        {
            var street = Loc01Util.Group(StreetName, g);
            var asphalt = Loc01Materials.Pbr("M_Rua_Asfalto", "asphalt_02", new Color(1.25f, 1.2f, 1.2f), 3f, 0.2f, false);
            float len = 90f, cx = -2f;
            Loc01Util.Box("Calcada", street, new Vector3(cx, 0.06f, (SidewalkInnerZ + SidewalkOuterZ) / 2f), new Vector3(len, 0.12f, SidewalkInnerZ - SidewalkOuterZ), y.Concrete, true, false);
            Loc01Util.Box("MeioFio", street, new Vector3(cx, 0.075f, SidewalkOuterZ - 0.08f), new Vector3(len, 0.15f, 0.16f), y.ConcreteCap, true, false);
            Loc01Util.Box("Asfalto", street, new Vector3(cx, 0.004f, (SidewalkOuterZ + RoadEndZ) / 2f), new Vector3(len, 0.008f, SidewalkOuterZ - RoadEndZ), asphalt, false, false);
            var paint = Loc01Materials.Plain("M_Rua_Faixa", new Color(0.85f, 0.75f, 0.35f), 0.2f);
            for (float x = cx - len / 2f + 1f; x < cx + len / 2f - 1f; x += 3.2f)
                Loc01Util.Box("FaixaCentral", street, new Vector3(x, 0.011f, (SidewalkOuterZ + RoadEndZ) / 2f), new Vector3(1.6f, 0.004f, 0.14f), paint, false, false);
            Loc01Util.Box("CalcadaOposta", street, new Vector3(cx, 0.06f, RoadEndZ - 0.8f), new Vector3(len, 0.12f, 1.6f), y.Concrete, true, false);
            // Postes com luz quente (o FBX do Poly Haven tem 3,87 m; o braço aponta para a rua)
            foreach (float x in new[] { -2.5f, 11.5f, -16.5f })
            {
                var pole = Loc01Props.Place("street_lamp_01", street, PoleName, new Vector3(x, 0.12f, SidewalkInnerZ - 0.5f), 180f, 3.87f, true);
                Loc01LightingBuilder.AddLight(pole, PoleLightName, LightType.Point, new Vector3(0f, 3.5f, -0.5f), Quaternion.identity, new Color(1f, 0.78f, 0.5f), 6f, 11f, 0f, false, 0);
            }
        }

        // ---------- Casas ----------

        static void BuildNeighbors(Transform g, Loc01Materials m, Loc01YardMaterials y)
        {
            // Muro dos fundos (norte) e do leste, de reboco, com portões
            var green = Loc01Materials.Plain("M_Vizinho_Portao", new Color(0.35f, 0.28f, 0.2f), 0.4f);
            Wall(g, y, "MuroVizinhoNorte", new Vector3(2.5f, 1.1f, 8.3f), new Vector3(40f, 2.2f, 0.25f));
            Wall(g, y, "MuroVizinhoLeste", new Vector3(19.6f, 1.1f, 0.5f), new Vector3(0.25f, 2.2f, 17f));
            // cx, cz, largura (x), profundidade (z), altura, tom da parede, janelas acesas (bitmask)
            House(g, m, y, "N1", -9f, 13f, 8f, 6.5f, 3.4f, 0, 0b101);
            House(g, m, y, "N2", 0.5f, 13.5f, 8.5f, 6.5f, 6.2f, 1, 0b0110);
            House(g, m, y, "N3", 10.5f, 13f, 9f, 6.5f, 3.4f, 2, 0b011);
            House(g, m, y, "L1", 25f, 2.5f, 6f, 8f, 3.4f, 3, 0b10);
            House(g, m, y, "O1", -21f, 1f, 6f, 7f, 3.4f, 1, 0b01);
            foreach (float x in new[] { -9f, 0.5f, 10.5f })
                Loc01Util.Box("PortaoVizinho", g, new Vector3(x + 2.5f, 0.95f, 8.3f), new Vector3(2.4f, 1.9f, 0.3f), green, false, false);
        }

        static void Wall(Transform g, Loc01YardMaterials y, string name, Vector3 center, Vector3 size)
        {
            Loc01Util.Box(name, g, center, size, y.Plaster, true);
            Loc01Util.Box(name + "Pingadeira", g, center + Vector3.up * (size.y / 2f + 0.03f), new Vector3(size.x + 0.05f, 0.07f, size.z + 0.1f), y.ConcreteCap, false, false);
        }

        static void House(Transform g, Loc01Materials m, Loc01YardMaterials y, string id, float cx, float cz, float sx, float sz, float h, int tone, int lit)
        {
            var tints = new[] { new Color(1.5f, 1.4f, 1.1f), new Color(1.55f, 1.1f, 0.95f), new Color(1.0f, 1.25f, 1.45f), new Color(1.15f, 1.4f, 1.05f) };
            var wall = Loc01Materials.Pbr("M_Vizinho_Parede" + tone, "yellow_plaster", tints[tone % tints.Length], 1.0f, 0.1f, false);
            var house = Loc01Util.Group(HouseName + id, g);
            Loc01Util.Box("Corpo", house, new Vector3(cx, h / 2f, cz), new Vector3(sx, h, sz), wall, true);
            Roof(house, m, wall, cx, cz, sx, sz, h);
            var glass = Loc01Materials.Plain("M_Vizinho_Vidro", new Color(0.14f, 0.2f, 0.28f), 0.7f);
            var light = Loc01Materials.Plain("M_Vizinho_JanelaLuz", new Color(1f, 0.82f, 0.5f), 0.3f);
            Loc01Materials.EnableEmission(light);
            light.SetColor("_EmissionColor", new Color(2.4f, 1.55f, 0.65f));
            // Fachada sul (z menor) com porta e janelas; fachada leste com duas janelas
            int floors = h > 5f ? 2 : 1;
            int n = Mathf.Max(2, Mathf.RoundToInt(sx / 3f));
            for (int f = 0; f < floors; f++)
                for (int i = 0; i < n; i++)
                {
                    float x = cx - sx / 2f + sx * (i + 0.5f) / n;
                    if (f == 0 && i == n / 2) { Loc01Util.Box("Porta", house, new Vector3(x, 1.05f, cz - sz / 2f - 0.03f), new Vector3(1.0f, 2.1f, 0.08f), m.Wood, false, false); continue; }
                    Window(house, m, new Vector3(x, 1.7f + f * 3f, cz - sz / 2f - 0.03f), true, ((lit >> (i + f * n)) & 1) == 1 ? light : glass);
                }
            for (int i = 0; i < 2; i++)
                Window(house, m, new Vector3(cx + sx / 2f + 0.03f, 1.7f, cz - sz / 4f + i * sz / 2f), false, ((lit >> i) & 1) == 1 ? light : glass);
        }

        static void Window(Transform house, Loc01Materials m, Vector3 c, bool faceSouth, Material glass)
        {
            var size = faceSouth ? new Vector3(1.0f, 1.2f, 0.08f) : new Vector3(0.08f, 1.2f, 1.0f);
            var frame = faceSouth ? new Vector3(1.16f, 1.36f, 0.05f) : new Vector3(0.05f, 1.36f, 1.16f);
            Loc01Util.Box("MolduraJanela", house, c, frame, m.White, false, false);
            Loc01Util.Box("Janela", house, c + (faceSouth ? Vector3.back : Vector3.right) * 0.02f, size, glass, false, false);
        }

        /// <summary>Telhado de duas águas ao longo de X: duas placas de telha, cumeeira e as empenas (triângulos de parede).</summary>
        static void Roof(Transform house, Loc01Materials m, Material wall, float cx, float cz, float sx, float sz, float h)
        {
            const float rise = 1.5f, thick = 0.14f, over = 0.4f;
            float half = sz / 2f + over, slab = Mathf.Sqrt(half * half + rise * rise), ang = Mathf.Atan2(rise, half) * Mathf.Rad2Deg;
            var south = Loc01Util.Box("TelhadoSul", house, new Vector3(cx, h + rise / 2f + 0.05f, cz - half / 2f), new Vector3(sx + 0.7f, thick, slab), m.Tile, false);
            south.transform.localRotation = Quaternion.Euler(-ang, 0f, 0f);
            var north = Loc01Util.Box("TelhadoNorte", house, new Vector3(cx, h + rise / 2f + 0.05f, cz + half / 2f), new Vector3(sx + 0.7f, thick, slab), m.Tile, false);
            north.transform.localRotation = Quaternion.Euler(ang, 0f, 0f);
            Loc01Util.Box("Cumeeira", house, new Vector3(cx, h + rise + 0.1f, cz), new Vector3(sx + 0.75f, 0.12f, 0.35f), m.Tile, false, false);
            foreach (float s in new[] { -1f, 1f })
            {
                var mesh = new Mesh { name = "Empena" };
                float x = cx + s * (sx / 2f + 0.01f);
                mesh.vertices = new[] { new Vector3(x, h, cz - sz / 2f), new Vector3(x, h, cz + sz / 2f), new Vector3(x, h + rise, cz) };
                mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(sz, 0f), new Vector2(sz / 2f, rise) };
                mesh.triangles = s > 0 ? new[] { 0, 1, 2 } : new[] { 0, 2, 1 };
                mesh.RecalculateNormals(); mesh.RecalculateTangents();
                var go = new GameObject("Empena");
                go.transform.SetParent(house, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = wall;
            }
        }

        // ---------- Árvores do fundo ----------

        static void BuildBackgroundTrees(Transform g)
        {
            var spots = new[] { new Vector3(-16.5f, 0f, -2.5f), new Vector3(-4.5f, 0f, 6.9f), new Vector3(14.5f, 0f, 7.0f), new Vector3(18.3f, 0f, -6.2f), new Vector3(-17.5f, 0f, 6f) };
            for (int i = 0; i < spots.Length; i++)
                Loc01TreeBuilder.Build(g, "ArvoreFundo" + (i + 1), spots[i], 1.0f + 0.12f * (i % 3), 40 + i, 0.55f, false);
        }
    }
}
