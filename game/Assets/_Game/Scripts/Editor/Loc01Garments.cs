using UnityEngine;

namespace Game.Editor
{
    /// <summary>Peças de tecido pequenas: casaco pendurado, almofada de assento e guardanapo.</summary>
    public static class Loc01Garments
    {
        /// <summary>Casaco no gancho: gola estreita, ombros, pregas que abrem até a barra, abertura na frente (+z) e as mangas caídas.</summary>
        public static Mesh Coat()
        {
            var mesh = new Loc01Loft.Builder();
            // (altura, meia largura, meia espessura), do forro da barra até a gola
            var rows = new[]
            {
                new Vector3(-0.73f, 0.13f, 0.045f), new Vector3(-0.78f, 0.19f, 0.082f), new Vector3(-0.66f, 0.178f, 0.076f), new Vector3(-0.5f, 0.158f, 0.066f),
                new Vector3(-0.34f, 0.148f, 0.058f), new Vector3(-0.18f, 0.172f, 0.06f), new Vector3(-0.09f, 0.165f, 0.05f), new Vector3(-0.03f, 0.085f, 0.036f),
                new Vector3(0.015f, 0.04f, 0.028f), new Vector3(0f, 0f, 0f)
            };
            const int cols = 40;
            var body = new Vector3[cols + 1, rows.Length];
            for (int j = 0; j < rows.Length; j++)
                for (int i = 0; i <= cols; i++)
                {
                    float a = (i % cols) * 2f * Mathf.PI / cols, down = Mathf.Clamp01(-rows[j].x / 0.78f);
                    float fold = 1f + down * 0.2f * Mathf.Sin(a * 7f + down * 2.5f);
                    float opening = Mathf.Sin(a) > 0f ? Mathf.Exp(-60f * Mathf.Cos(a) * Mathf.Cos(a)) : 0f;
                    body[i, j] = new Vector3(Mathf.Cos(a) * rows[j].y, rows[j].x, Mathf.Sin(a) * rows[j].z * fold - 0.022f * opening * down);
                }
            mesh.Grid(body, closed: true);

            foreach (float side in new[] { -1f, 1f })
            {
                const int around = 12, along = 9;
                var sleeve = new Vector3[around + 1, along + 1];
                for (int j = 0; j <= along; j++)
                    for (int i = 0; i <= around; i++)
                    {
                        float t = j / (float)along, a = (i % around) * 2f * Mathf.PI / around; // t: punho (0) até o ombro (1)
                        float radius = Mathf.Lerp(0.03f, 0.048f, t) * (1f + 0.14f * Mathf.Sin(t * 19f + a * 2f));
                        if (j == 0 || j == along) radius *= 0.6f;
                        var center = new Vector3(side * Mathf.Lerp(0.19f, 0.135f, t * t), Mathf.Lerp(-0.62f, -0.07f, t), 0.012f * Mathf.Sin(t * 3f));
                        sleeve[i, j] = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                    }
                mesh.Grid(sleeve, closed: true);
            }
            return mesh.ToMesh();
        }

        /// <summary>Almofada fina no assento da cadeira da cozinha (assento medido no modelo a 0,417 m).</summary>
        public static void SeatCushion(Transform chair)
        {
            var mat = Loc01Materials.Cloth(Loc01Materials.Plain("M_Loc01_Assento", new Color(0.4f, 0.2f, 0.12f), 0.05f));
            Loc01Loft.Ring R(float half, float y) => new Loc01Loft.Ring(half, half, y, 5f);
            Loc01Loft.Place("AlmofadaAssento", chair, new Vector3(0f, 0.415f, 0.045f), mat, "AlmofadaAssento", () => Loc01Loft.Rings(24,
                R(0f, 0f), R(0.155f, 0f), R(0.172f, 0.012f), R(0.16f, 0.026f), R(0.07f, 0.03f), R(0f, 0.022f)));
        }

        /// <summary>Guardanapo de pano dobrado; 'crumple' = quanto foi usado e largado.</summary>
        public static Mesh Napkin(float crumple)
        {
            const int cols = 8, rows = 12;
            var p = new Vector3[cols + 1, rows + 1];
            for (int j = 0; j <= rows; j++)
                for (int i = 0; i <= cols; i++)
                {
                    float u = i / (float)cols - 0.5f, v = j / (float)rows - 0.5f;
                    float ridge = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(u * 13f + v * 9f + crumple * 4f), 2f);
                    float x = u * 0.088f * (1f - crumple * 0.25f * Mathf.Sin(v * 8f)), z = v * 0.15f * (1f - crumple * 0.15f * Mathf.Cos(u * 7f));
                    p[i, j] = new Vector3(x, 0.0055f + 0.002f * ridge + crumple * 0.016f * ridge * (1f - 2f * Mathf.Abs(v)), z);
                }
            var mesh = new Loc01Loft.Builder();
            mesh.Grid(p, 0.0045f);
            return mesh.ToMesh();
        }
    }
}
