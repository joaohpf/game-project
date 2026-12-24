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

        /// <summary>Toalha: tampo com vincos rasos e barra caindo em volta, com pregas e as pontas mais compridas. UV em metros, contínuo na dobra.</summary>
        public static void Cloth(Transform table, Material mat) => Loc01Loft.Place(ClothName, table, Vector3.zero, mat, "Toalha2", ClothMesh);

        static Mesh ClothMesh()
        {
            var mesh = new Loc01Loft.Builder();
            const int nx = 40, nz = 16;
            var top = new Vector3[nx + 1, nz + 1];
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = Mathf.Lerp(-HalfX, HalfX, i / (float)nx), z = Mathf.Lerp(-HalfZ, HalfZ, j / (float)nz);
                    float inside = Mathf.Clamp01(Mathf.Min(HalfX - Mathf.Abs(x), HalfZ - Mathf.Abs(z)) / 0.1f);
                    // vincos só para baixo: tudo o que está na mesa continua apoiado em TopY
                    float crease = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(9f * x + 4f * z + 2f * Mathf.Sin(5f * z)), 6f)
                                 + Mathf.Pow(Mathf.Max(0f, Mathf.Cos(x * 4.1f)), 30f) * 0.7f; // vinco de toalha guardada dobrada
                    top[i, j] = new Vector3(x, TopY - 0.0035f * Mathf.Min(1f, crease) * inside, z);
                }
            mesh.Grid(top, map: (i, j) => new Vector2(top[i, j].x, top[i, j].z));

            // contorno horário visto de cima; a última coluna repete a primeira
            var corners = new[] { new Vector2(-HalfX, HalfZ), new Vector2(HalfX, HalfZ), new Vector2(HalfX, -HalfZ), new Vector2(-HalfX, -HalfZ) };
            var ring = new System.Collections.Generic.List<(Vector2 p, Vector2 n, float s, float corner)>();
            float length = 0f;
            for (int side = 0; side < 4; side++)
            {
                Vector2 a = corners[side], b = corners[(side + 1) % 4], along = (b - a).normalized, normal = new Vector2(-along.y, along.x);
                var previous = new Vector2(-along.x, -along.y);
                for (int k = 0; k < 4; k++) ring.Add((a, ((Vector2)Vector3.Slerp(previous, normal, k / 4f)).normalized, length, 1f));
                float run = Vector2.Distance(a, b);
                int steps = Mathf.CeilToInt(run / 0.06f);
                for (int i = 0; i < steps; i++)
                {
                    float d = run * i / steps;
                    ring.Add((Vector2.Lerp(a, b, d / run), normal, length + d, Mathf.Clamp01(1f - Mathf.Min(d, run - d) / 0.2f)));
                }
                length += run;
            }
            ring.Add(ring[0]);

            const int rows = 5;
            var skirt = new Vector3[ring.Count, rows + 1];
            var drop = new float[ring.Count, rows + 1];
            for (int i = 0; i < ring.Count; i++)
            {
                var (p, n, s, corner) = ring[i];
                float fold = Mathf.Sin(s * Mathf.PI * 2f / 0.29f + 1.6f * Mathf.Sin(s * 4.3f));
                for (int j = 0; j <= rows; j++)
                {
                    float t = j / (float)rows;
                    drop[i, j] = t * (TopY - HemY + 0.07f * corner * corner + 0.01f * fold);
                    float outward = 0.014f * Mathf.Min(1f, t * 4f) + t * (0.024f + 0.024f * fold + 0.015f * corner);
                    var q = p + n * outward;
                    skirt[i, j] = new Vector3(q.x, TopY - drop[i, j], q.y);
                }
            }
            mesh.Grid(skirt, map: (i, j) => ring[i].p + ring[i].n * drop[i, j]);
            return mesh.ToMesh();
        }

        /// <summary>Cinco lugares usados, na frente das cadeiras (a sexta está afastada): guardanapo de pano, prato com restos e copo.</summary>
        public static void Places(Transform table, Loc01Materials house, Loc01YardMaterials y)
        {
            var places = new[] { (-1.12f, -0.38f), (0f, -0.38f), (1f, -0.38f), (-0.92f, 0.38f), (1f, 0.38f) };
            for (int i = 0; i < places.Length; i++)
            {
                var (x, gz) = places[i];
                var g = Loc01Util.Group(PlaceName + (i + 1), table);
                g.localPosition = P.G(x, TopY, gz);
                Loc01TableFood.Place(g, i, gz, house, y);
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
            // duas garrafas enfiadas no gelo
            foreach (var (x, z) in new[] { (-0.07f, 0.08f), (0.11f, 0.05f) })
                Loc01YardTableBuilder.Bottle(g, "Garrafa", new Vector3(x, 0.19f, z), 0.031f, 0.25f, y.Beer, y.CapRed);
            var hinge = Loc01Util.Group("Tampa", g);
            hinge.localPosition = new Vector3(0f, 0.315f, 0.2f);
            hinge.localRotation = Quaternion.Euler(72f, 0f, 0f); // entreaberta
            Loc01Util.Box("Capa", hinge, new Vector3(0f, 0.03f, -0.21f), new Vector3(0.6f, 0.06f, 0.42f), y.CoolerLid);
            Loc01Util.Box("Alca", hinge, new Vector3(0f, 0.07f, -0.34f), new Vector3(0.22f, 0.025f, 0.05f), y.CoolerLid, false, false);
        }
    }
}
