using System.Collections.Generic;
using Game.Effects;
using UnityEditor;
using UnityEngine;
using F = Game.Editor.Loc01Foliage;

namespace Game.Editor
{
    /// <summary>
    /// Árvore de quintal brasileiro (jacarandá-like) montada sem esferas: tronco e galhos em tubos afunilados com casca (Poly Haven, CC0)
    /// e copa de centenas de cards de folha recortados (alpha clip, 3 recortes e 3 tons), irregular e com balanço leve de vento (WindSway).
    /// Cada tom da copa vira uma malha só (poucos draw calls). A árvore do quintal fica no canto noroeste, longe da linha câmera-churrasqueira.
    /// </summary>
    public static class Loc01TreeBuilder
    {
        public const string CanopyName = "Copa";
        // Recortes do atlas de folhas (UV): ramo grande, ramo médio e ramo de baixo. Largura/altura em pixels dão a proporção do card.
        static readonly Rect[] Sprays =
        {
            new Rect(0.15f, 0.50f, 0.85f, 0.48f), new Rect(0.0f, 0.28f, 0.45f, 0.40f), new Rect(0.24f, 0.0f, 0.76f, 0.42f)
        };
        static readonly Color[] Tones = { new Color(0.92f, 1f, 0.82f), new Color(1f, 1f, 0.72f), new Color(0.78f, 0.95f, 0.78f) };

        /// <summary>Monta a árvore. 'scale' multiplica tudo (1 = ~4,6 m de altura); 'density' 1 = copa cheia; 'shadows' liga a sombra das folhas.</summary>
        public static Transform Build(Transform parent, string name, Vector3 pos, float scale, int seed, float density = 1f, bool shadows = true)
        {
            var rng = new System.Random(seed);
            var root = Loc01Util.Group(name, parent);
            root.localPosition = pos;
            root.localRotation = Quaternion.Euler(0f, F.Range(rng, 0f, 360f), 0f);

            var tubes = new TubeMesh();
            var tips = new List<Vector3>();
            float trunkH = 2.5f * scale;
            var lean = new Vector3(F.Range(rng, -0.25f, 0.25f), 0f, F.Range(rng, -0.25f, 0.25f)) * scale;
            tubes.Add(new[] { Vector3.zero, new Vector3(0f, trunkH * 0.35f, 0f) + lean * 0.3f, new Vector3(0f, trunkH * 0.7f, 0f) + lean * 0.7f, new Vector3(0f, trunkH, 0f) + lean },
                new[] { 0.3f * scale, 0.21f * scale, 0.17f * scale, 0.13f * scale });
            var top = new Vector3(0f, trunkH, 0f) + lean;
            int branches = 5 + rng.Next(0, 2);
            for (int i = 0; i < branches; i++)
            {
                float az = (i + F.Range(rng, -0.25f, 0.25f)) * 360f / branches;
                float elev = F.Range(rng, 30f, 55f);
                float len = F.Range(rng, 1.7f, 2.4f) * scale;
                var start = Vector3.Lerp(new Vector3(0f, trunkH * 0.72f, 0f), top, F.Range(rng, 0f, 1f)) + lean * 0.8f;
                var dir = Quaternion.Euler(0f, az, 0f) * (Quaternion.Euler(-elev, 0f, 0f) * Vector3.forward);
                AddBranch(tubes, tips, rng, start, dir, len, 0.1f * scale, 1);
            }
            tips.Add(top + Vector3.up * 0.6f * scale);

            var bark = Loc01Materials.Pbr("M_Arvore_Casca", "casca_tronco", new Color(0.8f, 0.7f, 0.62f), 1.5f, 0.05f, false);
            var wood = tubes.Spawn(root, "TroncoEGalhos", bark);
            wood.GetComponent<MeshRenderer>().shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;

            BuildCanopy(root, tips, rng, scale, density, shadows, top);
            return root;
        }

        static void AddBranch(TubeMesh tubes, List<Vector3> tips, System.Random rng, Vector3 start, Vector3 dir, float len, float r0, int depth)
        {
            // Curva suave: o galho sobe no fim (leve arco contra a gravidade)
            var p1 = start + dir * len * 0.35f;
            var p2 = start + dir * len * 0.7f + Vector3.up * len * 0.1f;
            var p3 = start + dir * len + Vector3.up * len * 0.22f;
            tubes.Add(new[] { start, p1, p2, p3 }, new[] { r0, r0 * 0.75f, r0 * 0.5f, r0 * 0.28f });
            if (depth >= 2) { tips.Add(p3); return; }
            tips.Add(p2);
            for (int k = 0; k < 2; k++)
            {
                var sub = Quaternion.Euler(F.Range(rng, -25f, 10f), F.Range(rng, -70f, 70f), 0f) * dir;
                AddBranch(tubes, tips, rng, Vector3.Lerp(p1, p2, F.Range(rng, 0.2f, 1f)), sub.normalized, len * F.Range(rng, 0.45f, 0.6f), r0 * 0.45f, depth + 1);
            }
            tips.Add(p3);
        }

        static void BuildCanopy(Transform root, List<Vector3> tips, System.Random rng, float s, float density, bool shadows, Vector3 pivot)
        {
            var batches = new[] { new F.CardBatch(), new F.CardBatch(), new F.CardBatch() };
            void Leaf(Vector3 c)
            {
                int tone = rng.Next(0, 3);
                var uv = Sprays[rng.Next(0, Sprays.Length)];
                float w = F.Range(rng, 1.0f, 1.6f) * s;
                float h = w * (uv.height / uv.width);
                // Card quase deitado (folhas de copa vistas de cima) com giro livre e queda nas pontas
                var rot = Quaternion.Euler(F.Range(rng, 20f, 80f), F.Range(rng, 0f, 360f), F.Range(rng, -25f, 25f));
                batches[tone].Quad(c, rot * Vector3.right * w, rot * Vector3.up * h, uv, 0.7f, rng.Next(0, 2) == 0);
            }
            foreach (var tip in tips)
            {
                int n = Mathf.RoundToInt(13 * density);
                for (int i = 0; i < n; i++)
                    Leaf(tip + new Vector3(F.Range(rng, -0.9f, 0.9f), F.Range(rng, -0.55f, 0.75f), F.Range(rng, -0.9f, 0.9f)) * s);
            }
            // Enchimento da copa: pontos numa meia elipse sobre a ponta do tronco
            int fill = Mathf.RoundToInt(80 * density);
            for (int i = 0; i < fill; i++)
            {
                var d = new Vector3(F.Range(rng, -1f, 1f), F.Range(rng, 0f, 1f), F.Range(rng, -1f, 1f));
                if (d.sqrMagnitude > 1f) d.Normalize();
                d.y *= 0.8f;
                Leaf(pivot + new Vector3(d.x * 2.3f, 0.5f + d.y * 1.6f, d.z * 2.2f) * s);
            }
            var group = Loc01Util.Group(CanopyName, root);
            for (int i = 0; i < 3; i++)
            {
                var mat = F.Cutout("M_Arvore_Folha" + (i + 1), "folhas_jacaranda.png", Tones[i]);
                var go = batches[i].Spawn(group, "Folhas" + (i + 1), mat, shadows, pivot);
                var sway = go.AddComponent<WindSway>();
                var so = new SerializedObject(sway);
                so.FindProperty("amplitude").floatValue = 0.9f;
                so.FindProperty("speed").floatValue = 0.6f + 0.15f * i;
                so.FindProperty("phase").floatValue = i * 2.1f + (float)rng.NextDouble();
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>Soma de tubos afunilados (tronco e galhos) numa malha só. UV em metros (u em volta, v ao longo), para a casca não esticar.</summary>
        class TubeMesh
        {
            const int Sides = 8;
            readonly List<Vector3> _v = new List<Vector3>();
            readonly List<Vector2> _uv = new List<Vector2>();
            readonly List<int> _t = new List<int>();

            public void Add(Vector3[] ctrl, float[] radii)
            {
                const int rings = 7;
                var up = Vector3.up;
                float along = 0f;
                Vector3 prev = ctrl[0];
                int first = _v.Count;
                for (int i = 0; i <= rings; i++)
                {
                    float t = i / (float)rings;
                    var p = Bezier(ctrl, t);
                    var tangent = (Bezier(ctrl, Mathf.Min(1f, t + 0.02f)) - Bezier(ctrl, Mathf.Max(0f, t - 0.02f))).normalized;
                    var side = Vector3.Cross(Mathf.Abs(tangent.y) > 0.95f ? Vector3.right : up, tangent).normalized;
                    var fwd = Vector3.Cross(tangent, side);
                    float r = Radius(radii, t);
                    along += (p - prev).magnitude; prev = p;
                    for (int k = 0; k <= Sides; k++)
                    {
                        float a = k / (float)Sides * Mathf.PI * 2f;
                        _v.Add(p + (side * Mathf.Cos(a) + fwd * Mathf.Sin(a)) * r);
                        _uv.Add(new Vector2(k / (float)Sides * 2f * Mathf.PI * Mathf.Max(radii[0], 0.1f), along));
                    }
                }
                for (int i = 0; i < rings; i++)
                    for (int k = 0; k < Sides; k++)
                    {
                        int a = first + i * (Sides + 1) + k, b = a + Sides + 1;
                        _t.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                    }
            }

            static Vector3 Bezier(Vector3[] c, float t)
            {
                float u = 1f - t;
                return u * u * u * c[0] + 3f * u * u * t * c[1] + 3f * u * t * t * c[2] + t * t * t * c[3];
            }

            static float Radius(float[] radii, float t)
            {
                float f = t * (radii.Length - 1);
                int i = Mathf.Min((int)f, radii.Length - 2);
                return Mathf.Lerp(radii[i], radii[i + 1], f - i);
            }

            public GameObject Spawn(Transform parent, string name, Material mat)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(_v); mesh.SetUVs(0, _uv); mesh.SetTriangles(_t, 0);
                mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
                return go;
            }
        }
    }
}
