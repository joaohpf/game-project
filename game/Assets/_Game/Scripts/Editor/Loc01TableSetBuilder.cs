using System.Collections.Generic;
using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Mesa posta e caixa térmica aberta: a toalha com caimento, um lugar (prato, talheres, guardanapo e copo) por cadeira e gelo com latas.</summary>
    public static class Loc01TableSetBuilder
    {
        public const string ClothName = "Toalha";
        public const string PlaceName = "Lugar";
        public const string IceName = "Pedras";
        public const float TopY = 0.787f;   // topo da toalha: tudo na mesa apoia aqui
        const float HalfX = 1.52f, HalfZ = 0.57f, HemY = 0.62f;

        /// <summary>Toalha numa malha só: o tampo e uma barra que cai 17 cm em volta, ondulada. UV em metros, contínuo na dobra.</summary>
        public static void Cloth(Transform table, Material mat)
        {
            var verts = new List<Vector3>();
            var uv = new List<Vector2>();
            var tris = new List<int>();

            var corners = new[] { new Vector2(-HalfX, -HalfZ), new Vector2(-HalfX, HalfZ), new Vector2(HalfX, HalfZ), new Vector2(HalfX, -HalfZ) };
            foreach (var c in corners) { verts.Add(new Vector3(c.x, TopY, c.y)); uv.Add(c); }
            tris.AddRange(new[] { 0, 1, 2, 0, 2, 3 });

            // contorno no sentido horário visto de cima; nos cantos a normal gira aos poucos
            var ring = new List<(Vector2 p, Vector2 n, float s)>();
            float length = 0f;
            for (int side = 0; side < 4; side++)
            {
                Vector2 a = corners[side], b = corners[(side + 1) % 4], along = (b - a).normalized, normal = new Vector2(-along.y, along.x);
                var previous = new Vector2(-normal.y, normal.x) * -1f;
                if (Vector2.Dot(previous, along) > 0f) previous = -previous;
                for (int k = 0; k < 4; k++) ring.Add((a, ((Vector2)Vector3.Slerp(previous, normal, k / 4f)).normalized, length));
                int steps = Mathf.CeilToInt(Vector2.Distance(a, b) / 0.055f);
                for (int i = 0; i < steps; i++) ring.Add((Vector2.Lerp(a, b, (float)i / steps), normal, length + Vector2.Distance(a, b) * i / steps));
                length += Vector2.Distance(a, b);
            }
            ring.Add(ring[0]);

            int start = verts.Count;
            foreach (var (p, n, s) in ring)
            {
                float wave = Mathf.Sin(s * Mathf.PI * 2f / 0.33f);
                var mid = p + n * 0.014f;
                var hem = p + n * (0.035f + 0.018f * wave);
                foreach (var (q, height, drop) in new[] { (p, TopY, 0f), (mid, TopY - 0.03f, 0.035f), (hem, HemY + 0.008f * wave, 0.17f) })
                {
                    verts.Add(new Vector3(q.x, height, q.y));
                    uv.Add(p + n * drop);
                }
            }
            for (int i = 0; i + 1 < ring.Count; i++)
                for (int row = 0; row < 2; row++)
                {
                    int a = start + i * 3 + row, b = a + 3;
                    tris.AddRange(new[] { a, a + 1, b + 1, a, b + 1, b });
                }

            var mesh = new Mesh { name = "ToalhaComCaimento" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents();
            var go = new GameObject(ClothName);
            go.transform.SetParent(table, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        /// <summary>Cinco lugares, na frente das cadeiras (a sexta está afastada).</summary>
        public static void Places(Transform table, Loc01Materials house, Loc01YardMaterials y)
        {
            var places = new[] { (-1.12f, -0.38f), (0f, -0.38f), (1f, -0.38f), (-0.92f, 0.38f), (1f, 0.38f) };
            for (int i = 0; i < places.Length; i++)
            {
                var (x, gz) = places[i];
                var g = Loc01Util.Group(PlaceName + (i + 1), table);
                g.localPosition = P.G(x, TopY, gz);
                P.Cyl(g, "Prato", 0f, 0.007f, 0f, 0.12f, 0.014f, house.Porcelain);
                P.Cyl(g, "Fundo", 0f, 0.0145f, 0f, 0.085f, 0.002f, house.White);
                P.GBox(g, "Guardanapo", -0.17f, 0.003f, 0f, 0.085f, 0.006f, 0.15f, y.CapRed);
                P.GBox(g, "Garfo", -0.17f, 0.008f, 0f, 0.016f, 0.004f, 0.17f, y.Skewer);
                P.GBox(g, "FacaDeMesa", 0.155f, 0.002f, 0f, 0.02f, 0.004f, 0.19f, y.Skewer);
                P.Cyl(g, "Copo", 0.19f, 0.05f, gz < 0f ? 0.16f : -0.16f, 0.032f, 0.1f, y.Glass);
            }
        }

        public static void Cooler(Transform yard, Loc01YardMaterials y)
        {
            var g = P.Furniture(yard, Loc01YardTableBuilder.CoolerName, 12.6f, 1.4f, -14f);
            P.Solid(g, 0f, 0.2f, 0f, 0.6f, 0.4f, 0.42f);
            Loc01Util.Box("Fundo", g, new Vector3(0f, 0.035f, 0f), new Vector3(0.58f, 0.04f, 0.4f), y.Cooler);
            foreach (float s in new[] { -1f, 1f })
            {
                Loc01Util.Box("Parede", g, new Vector3(0f, 0.165f, s * 0.18f), new Vector3(0.58f, 0.3f, 0.04f), y.Cooler);
                Loc01Util.Box("Lado", g, new Vector3(s * 0.27f, 0.165f, 0f), new Vector3(0.04f, 0.3f, 0.32f), y.Cooler);
            }
            Loc01Util.Box("Gelo", g, new Vector3(0f, 0.14f, 0f), new Vector3(0.5f, 0.17f, 0.32f), y.Ice, false, false);
            var ice = Loc01Util.Group(IceName, g);
            var rng = new System.Random(19);
            for (int i = 0; i < 24; i++)
            {
                var cube = Loc01Util.Box("Pedra", ice, new Vector3(-0.21f + 0.06f * (i % 8), 0.235f + (float)rng.NextDouble() * 0.02f, -0.1f + 0.1f * (i / 8)),
                    Vector3.one * (0.045f + (float)rng.NextDouble() * 0.02f), y.Ice, false, false);
                cube.transform.localRotation = Quaternion.Euler((float)rng.NextDouble() * 40f, (float)rng.NextDouble() * 90f, (float)rng.NextDouble() * 40f);
            }
            var cans = new[] { (-0.15f, -0.04f, y.CapRed), (0.02f, 0.07f, y.GatePaint), (0.16f, -0.06f, y.CoolerLid) };
            foreach (var (x, z, mat) in cans)
            {
                var can = P.Cyl(g, "Lata", x, 0.26f, -z, 0.033f, 0.12f, mat);
                can.transform.localRotation = Quaternion.Euler(14f, 0f, x * 90f);
            }
            var hinge = Loc01Util.Group("Tampa", g);
            hinge.localPosition = new Vector3(0f, 0.315f, 0.2f);
            hinge.localRotation = Quaternion.Euler(102f, 0f, 0f); // aberta, caída um pouco para trás
            Loc01Util.Box("Capa", hinge, new Vector3(0f, 0.03f, -0.21f), new Vector3(0.6f, 0.06f, 0.42f), y.CoolerLid);
            Loc01Util.Box("Alca", hinge, new Vector3(0f, 0.07f, -0.34f), new Vector3(0.22f, 0.025f, 0.05f), y.CoolerLid, false, false);
        }
    }
}
