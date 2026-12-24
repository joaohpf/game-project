using System.Collections.Generic;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Malhas em grade: a base dos tecidos (Loc01Cloth) e das peças torneadas (anéis empilhados: banheira, vaso, bacia).
    /// As normais saem da forma real, a UV é em metros e a frente da grade é Cross(dv, du).
    /// </summary>
    public static class Loc01Loft
    {
        public const string KeyPrefix = "Forma_v1_";

        /// <summary>Anel horizontal: meio eixo em x e z, altura, expoente (2 = elipse, maior = retângulo arredondado) e desvio em z.</summary>
        public readonly struct Ring
        {
            public readonly float Hx, Hz, Y, N, Dz;
            public Ring(float hx, float hz, float y, float n = 2f, float dz = 0f) { Hx = hx; Hz = hz; Y = y; N = n; Dz = dz; }
        }

        /// <summary>Resumo da forma (vértices a 0,1 mm, UV e triângulos): medida ou gerador mudou, a chave muda junto.</summary>
        static string ShapeHash(Mesh mesh)
        {
            unchecked
            {
                uint h = 2166136261;
                void Mix(float v) => h = (h ^ (uint)Mathf.RoundToInt(v * 10000f)) * 16777619;
                foreach (var v in mesh.vertices) { Mix(v.x); Mix(v.y); Mix(v.z); }
                foreach (var v in mesh.uv) { Mix(v.x); Mix(v.y); }
                Mix(mesh.triangles.Length);
                return h.ToString("x8");
            }
        }

        /// <summary>Objeto com a malha do cache, em metros (escala 1) e projetando sombra.</summary>
        public static GameObject Place(string name, Transform parent, Vector3 position, Material mat, string key, System.Func<Mesh> build)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            var built = build(); // gerar custa pouco; o que o cache evita é uma cópia por objeto embutida na cena
            var mesh = Loc01MeshCache.Get(KeyPrefix + key + "_" + ShapeHash(built), () => built);
            if (mesh != built) Object.DestroyImmediate(built);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        /// <summary>Anéis de baixo para fora, para cima e para dentro. Anel repetido = quina viva.</summary>
        public static Mesh Rings(int segments, params Ring[] rings)
        {
            var p = new Vector3[segments + 1, rings.Length];
            for (int j = 0; j < rings.Length; j++)
            {
                var r = rings[j];
                for (int i = 0; i <= segments; i++)
                {
                    float a = (i % segments) * 2f * Mathf.PI / segments, c = Mathf.Cos(a), s = Mathf.Sin(a);
                    p[i, j] = new Vector3(r.Hx * Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 2f / r.N), r.Y,
                        r.Dz + r.Hz * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 2f / r.N));
                }
            }
            var mesh = new Builder();
            mesh.Grid(p, 0f, false, true);
            return mesh.ToMesh();
        }

        public class Builder
        {
            readonly List<Vector3> _verts = new List<Vector3>(), _normals = new List<Vector3>();
            readonly List<Vector2> _uvs = new List<Vector2>();
            readonly List<int> _tris = new List<int>();

            /// <summary>
            /// Grade p[u, v]. 'thickness' > 0 faz a borda virada para trás; com 'back' faz também o verso (pano visto dos dois lados).
            /// 'closed' = a última coluna repete a primeira (anel), sem emenda na sombra.
            /// </summary>
            public void Grid(Vector3[,] p, float thickness = 0f, bool back = false, bool closed = false, System.Func<int, int, Vector2> map = null)
            {
                int w = p.GetLength(0), h = p.GetLength(1);
                var n = new Vector3[w * h];
                for (int j = 0; j < h - 1; j++)
                    for (int i = 0; i < w - 1; i++)
                    {
                        Accumulate(p, n, w, i, j, i, j + 1, i + 1, j);
                        Accumulate(p, n, w, i + 1, j, i, j + 1, i + 1, j + 1);
                    }
                if (closed)
                    for (int j = 0; j < h; j++) n[j * w] = n[j * w + w - 1] = n[j * w] + n[j * w + w - 1];
                for (int i = 0; i < n.Length; i++) n[i] = n[i].sqrMagnitude > 1e-14f ? n[i].normalized : Vector3.up;

                var uv = new Vector2[w * h];
                for (int j = 0; j < h; j++)
                    for (int i = 1; i < w; i++) uv[j * w + i].x = uv[j * w + i - 1].x + Vector3.Distance(p[i, j], p[i - 1, j]);
                for (int i = 0; i < w; i++)
                    for (int j = 1; j < h; j++) uv[j * w + i].y = uv[(j - 1) * w + i].y + Vector3.Distance(p[i, j], p[i, j - 1]);
                if (map != null) // desenho contínuo entre grades vizinhas
                    for (int j = 0; j < h; j++)
                        for (int i = 0; i < w; i++) uv[j * w + i] = map(i, j);

                int front = _verts.Count;
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++) Add(p[i, j], n[j * w + i], uv[j * w + i]);
                Faces(front, w, h, false);
                if (back)
                {
                    int start = _verts.Count;
                    for (int k = 0; k < w * h; k++) Add(_verts[front + k] - n[k] * thickness, -n[k], uv[k]);
                    Faces(start, w, h, true);
                }
                if (thickness <= 0f) return;

                // contorno: u em v=0, v em u=fim, u de volta em v=fim, v de volta em u=0
                var loop = new List<int>();
                for (int i = 0; i < w - 1; i++) loop.Add(i);
                for (int j = 0; j < h - 1; j++) loop.Add(j * w + w - 1);
                for (int i = w - 1; i > 0; i--) loop.Add((h - 1) * w + i);
                for (int j = h - 1; j > 0; j--) loop.Add(j * w);
                for (int k = 0; k < loop.Count; k++)
                {
                    int a = loop[k], b = loop[(k + 1) % loop.Count];
                    Vector3 pa = _verts[front + a], pb = _verts[front + b], qa = pa - n[a] * thickness, qb = pb - n[b] * thickness;
                    var side = Vector3.Cross(pb - pa, qa - pa);
                    if (side.sqrMagnitude < 1e-14f) continue;
                    side.Normalize();
                    int s = _verts.Count;
                    Add(pa, side, uv[a]); Add(pb, side, uv[b]); Add(qa, side, uv[a]); Add(qb, side, uv[b]);
                    _tris.AddRange(new[] { s, s + 1, s + 2, s + 1, s + 3, s + 2 });
                }
            }

            static void Accumulate(Vector3[,] p, Vector3[] n, int w, int ai, int aj, int bi, int bj, int ci, int cj)
            {
                var face = Vector3.Cross(p[bi, bj] - p[ai, aj], p[ci, cj] - p[ai, aj]);
                n[aj * w + ai] += face; n[bj * w + bi] += face; n[cj * w + ci] += face;
            }

            void Add(Vector3 v, Vector3 n, Vector2 uv) { _verts.Add(v); _normals.Add(n); _uvs.Add(uv); }

            void Faces(int start, int w, int h, bool reverse)
            {
                for (int j = 0; j < h - 1; j++)
                    for (int i = 0; i < w - 1; i++)
                    {
                        int a = start + j * w + i, b = a + w, c = a + 1, d = b + 1;
                        _tris.AddRange(reverse ? new[] { a, c, b, c, d, b } : new[] { a, b, c, c, b, d });
                    }
            }

            public Mesh ToMesh()
            {
                var mesh = new Mesh();
                mesh.SetVertices(_verts);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                mesh.SetTriangles(_tris, 0);
                mesh.RecalculateBounds();
                mesh.RecalculateTangents();
                return mesh;
            }
        }
    }
}
