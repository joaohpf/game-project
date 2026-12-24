using System.Collections.Generic;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Tecidos com dobras, todos determinísticos e em metros: colcha drapeada e a dobra dela, travesseiro, pano pendurado
    /// (cortinas e toalhas) e pano jogado sobre um apoio (manta do sofá). Toalha de mesa: Loc01TableSetBuilder.
    /// </summary>
    public static class Loc01Cloth
    {
        /// <summary>Medidas da colcha no espaço da cama: meia largura e pé da parte plana, raio da quina e quanto cai.</summary>
        const float HalfTop = 0.75f, FootZ = -0.95f, Edge = 0.09f, Drop = 0.40f, TopY = 0.535f;

        /// <summary>Quanto o pano anda para fora e desce depois de passar 'd' metros da quina; th = inclinação.</summary>
        static void Drape(float d, float r, out float outward, out float down, out float th)
        {
            th = Mathf.Min(d / r, Mathf.PI / 2f);
            outward = r * Mathf.Sin(th);
            down = r * (1f - Mathf.Cos(th)) + Mathf.Max(0f, d - r * Mathf.PI / 2f);
        }

        static float Ridge(float phase) => Mathf.Pow(0.5f + 0.5f * Mathf.Sin(phase), 3f);

        /// <summary>Colcha: cobre o colchão, arredonda as quinas e cai pelos lados e pelos pés (cabeceira em +z).</summary>
        public static Mesh Bedspread(float headZ)
        {
            const int cols = 36, rows = 36;
            float half = HalfTop + Drop, z0 = FootZ - Drop;
            var p = new Vector3[cols + 1, rows + 1];
            for (int j = 0; j <= rows; j++)
                for (int i = 0; i <= cols; i++)
                {
                    float s = Mathf.Lerp(-half, half, i / (float)cols), t = Mathf.Lerp(z0, headZ, j / (float)rows);
                    float ox = Mathf.Max(0f, Mathf.Abs(s) - HalfTop), oz = Mathf.Max(0f, FootZ - t), side = Mathf.Sign(s);
                    var core = new Vector2(Mathf.Clamp(s, -HalfTop, HalfTop), Mathf.Max(t, FootZ));
                    // max (e não a diagonal) deixa a quina do pano redonda sem arrastar no chão
                    float d = Mathf.Max(ox, oz);
                    var dir = d > 0f ? new Vector2(side * ox, -oz).normalized : Vector2.zero;
                    float angle = d > 0f ? Mathf.Atan2(oz, ox) : 0f;
                    float q = core.x + core.y + side * 0.25f * (angle - Mathf.PI / 2f);
                    d *= 1f + 0.06f * Mathf.Sin(q * 11f + 0.6f); // barra ondulada
                    Drape(d, Edge, out float outward, out float down, out _);
                    float k = Mathf.Clamp01((d - 0.1f) / (Drop - 0.1f)); // as ondas abrem em direção à barra
                    float wave = k * Mathf.Max(0f, 0.022f + 0.019f * Mathf.Sin(q * 17f) + 0.006f * Mathf.Sin(q * 31f + 1.7f));
                    float wrinkle = (1f - k) * (0.014f * Ridge(11f * s + 5f * t + 2f * Mathf.Sin(3f * t)) + 0.008f * Ridge(-7f * s + 15f * t + 1f));
                    p[i, j] = new Vector3(core.x + dir.x * (outward + wave), TopY - down + wrinkle, core.y + dir.y * (outward + wave));
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, 0.012f);
            return mesh.ToMesh();
        }

        /// <summary>Dobra virada perto dos travesseiros: faixa enrolada por cima da colcha, descendo um pouco pelos lados.</summary>
        public static Mesh Fold()
        {
            // (z, altura acima da colcha): da ponta virada até a parte de baixo, na cabeceira
            var profile = new[]
            {
                new Vector2(0.27f, 0.024f), new Vector2(0.28f, 0.040f), new Vector2(0.33f, 0.046f), new Vector2(0.38f, 0.047f), new Vector2(0.43f, 0.050f),
                new Vector2(0.48f, 0.058f), new Vector2(0.52f, 0.052f), new Vector2(0.545f, 0.032f), new Vector2(0.525f, 0.012f), new Vector2(0.44f, 0.002f)
            };
            const int cols = 40;
            const float drop = 0.19f;
            var p = new Vector3[cols + 1, profile.Length];
            for (int j = 0; j < profile.Length; j++)
                for (int i = 0; i <= cols; i++)
                {
                    float s = Mathf.Lerp(-(HalfTop + drop), HalfTop + drop, i / (float)cols), side = Mathf.Sign(s);
                    Drape(Mathf.Max(0f, Mathf.Abs(s) - HalfTop), Edge, out float outward, out float down, out float th);
                    float lift = profile[j].y + 0.006f * Ridge(13f * s + j);
                    float x = Mathf.Clamp(s, -HalfTop, HalfTop) + side * (outward + Mathf.Sin(th) * lift);
                    p[i, j] = new Vector3(x, TopY - down + Mathf.Cos(th) * lift, profile[j].x + 0.008f * Mathf.Sin(s * 9f));
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, 0.01f);
            return mesh.ToMesh();
        }

        /// <summary>Travesseiro estufado no meio, cantos finos e a marca da cabeça. Origem no meio da costura.</summary>
        public static Mesh Pillow(float width, float depth, float seed)
        {
            const int cols = 18, rows = 12;
            var mesh = new Loc01Loft.Builder();
            foreach (bool top in new[] { true, false })
            {
                var p = new Vector3[cols + 1, rows + 1];
                for (int j = 0; j <= rows; j++)
                    for (int i = 0; i <= cols; i++)
                    {
                        // amostras mais juntas na beirada; o lado de baixo corre ao contrário para a frente apontar para baixo
                        float u = Mathf.Sin((i / (float)cols - 0.5f) * Mathf.PI), v = Mathf.Sin((j / (float)rows - 0.5f) * Mathf.PI) * (top ? 1f : -1f);
                        float puff = Mathf.Sqrt(Mathf.Max(0f, (1f - u * u * u * u) * (1f - v * v * v * v)));
                        float dent = 0.028f * Mathf.Exp(-4f * (u * u + 1.5f * v * v));
                        float crease = 0.007f * Mathf.Sin(u * 7f + v * 3f + seed) * (1f - u * u) * (1f - v * v);
                        float y = top ? 0.1f * puff - dent + crease : -0.045f * puff;
                        p[i, j] = new Vector3(u * width / 2f * (1f - 0.07f * (1f - v * v)), y, v * depth / 2f * (1f - 0.1f * (1f - u * u)));
                    }
                mesh.Grid(p);
            }
            return mesh.ToMesh();
        }

        /// <summary>
        /// Pano pendurado com pregas verticais, mais abertas embaixo; frente em +z, origem no alto. Com 'back' > 0 é uma toalha:
        /// passa por cima de uma barra de raio 'bar' e sobra atrás.
        /// </summary>
        public static Mesh Hanging(float width, float front, float back, float bar, float pleats, float depthTop, float depthBottom, float flare, float thickness, float seed)
        {
            int cols = Mathf.CeilToInt(pleats * 8f);
            // (y, z, quanto caiu 0..1, quanto a prega vale) ao longo do pano, da sobra de trás até a barra da frente
            var path = new List<Vector4>();
            if (back > 0f)
            {
                for (int i = 0; i < 6; i++) path.Add(new Vector4(-back + back * i / 6f, -bar, 0f, 0.2f));
                for (int i = 0; i <= 6; i++)
                {
                    float a = Mathf.PI * i / 6f;
                    path.Add(new Vector4(bar * Mathf.Sin(a), -bar * Mathf.Cos(a), 0f, 0.2f + 0.8f * i / 6f));
                }
            }
            int steps = back > 0f ? 18 : 20;
            for (int i = back > 0f ? 1 : 0; i <= steps; i++) path.Add(new Vector4(-front * i / steps, bar, i / (float)steps, 1f));

            var p = new Vector3[cols + 1, path.Count];
            for (int j = 0; j < path.Count; j++)
                for (int i = 0; i <= cols; i++)
                {
                    float u = i / (float)cols, down = path[j].z;
                    float fold = 0.8f * Mathf.Sin(u * pleats * 2f * Mathf.PI + 0.9f * Mathf.Sin(down * 2.5f + seed))
                               + 0.2f * Mathf.Sin(u * pleats * 4.6f * Mathf.PI + seed);
                    float y = path[j].x + down * 0.012f * Mathf.Sin(u * pleats * 2f * Mathf.PI + 1f);
                    float z = path[j].y + fold * Mathf.Lerp(depthTop, depthBottom, down) * path[j].w;
                    p[i, j] = new Vector3((u - 0.5f) * width * (1f + flare * down), y, z);
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, thickness, true);
            return mesh.ToMesh();
        }

        /// <summary>
        /// Manta jogada: segue o topo do apoio de 'startZ' até a beirada e desce rente à face da frente (+z). 'top' dá a altura do
        /// apoio em (x, z) e 'face' o z da frente em (x, y), no espaço da manta; nulo = não há apoio ali.
        /// </summary>
        public static Mesh Throw(float width, float startZ, float drop, float thickness, System.Func<float, float, float?> top, System.Func<float, float, float?> face)
        {
            const int cols = 20, rows = 30;
            const float step = 0.01f;
            var p = new Vector3[cols + 1, rows + 1];
            for (int i = 0; i <= cols; i++)
            {
                float u = i / (float)cols, x = (u - 0.5f) * width;
                var path = new System.Collections.Generic.List<Vector2> { new Vector2(startZ, top(x, startZ) ?? 0f) }; // (z, y) rente ao apoio
                var at = path[0];
                for (float z = startZ + step; z < startZ + 1f; z += step)
                {
                    var y = top(x, z);
                    if (y == null || y < at.y - 0.035f) break;
                    path.Add(at = new Vector2(z, y.Value));
                }
                int flatEnd = path.Count - 1;
                float edge = at.y;
                for (float y = edge - step; y > edge - drop * 1.5f; y -= step)
                {
                    float z = Mathf.Max(path[path.Count - 1].x, face(x, y) ?? float.MinValue); // nunca volta para dentro
                    path.Add(new Vector2(z, y));
                }

                var run = new float[path.Count];
                for (int k = 1; k < path.Count; k++) run[k] = run[k - 1] + Vector2.Distance(path[k], path[k - 1]);
                Vector2 At(float d)
                {
                    int k = 1;
                    while (k < path.Count - 1 && run[k] < d) k++;
                    return Vector2.Lerp(path[k - 1], path[k], Mathf.InverseLerp(run[k - 1], run[k], d));
                }
                float flat = run[flatEnd];
                float length = Mathf.Min(flat + drop * (1f + 0.12f * Mathf.Sin(u * 7f + 1f)), run[path.Count - 1]); // barra torta
                for (int j = 0; j <= rows; j++)
                {
                    float w = length * j / rows;
                    var along = At(w + 0.025f) - At(w - 0.025f);
                    var normal = new Vector2(-along.y, along.x).normalized; // (z, y) para fora do apoio
                    float k = Mathf.Clamp01((w - flat) / drop);
                    float wrinkle = (1f - k) * (0.004f * Ridge(23f * x + 9f * w) + 0.003f * Ridge(-11f * x + 27f * w + 2f));
                    float lift = thickness + 0.003f + wrinkle + k * (0.006f + 0.006f * Mathf.Sin(u * 19f));
                    var q = At(w) + normal * lift;
                    p[i, j] = new Vector3(x + (0.5f - u) * 0.05f * w + 0.012f * Mathf.Sin(w * 14f), q.y, q.x);
                }
            }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, thickness, true);
            return mesh.ToMesh();
        }
    }
}
