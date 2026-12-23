using System.Collections.Generic;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Quinas chanfradas/arredondadas para as caixas dos móveis: troca o cubo por uma malha do mesmo tamanho (mesmo localScale e
    /// mesmos limites), com normais suaves na quina e UV em metros, deslocada por objeto para a textura não se repetir igual.
    /// </summary>
    public static class Loc01Bevel
    {
        /// <summary>Aplica em todas as caixas (primitivo Cube) abaixo de 'root' que tenham espessura para o chanfro.</summary>
        public static void ApplyAll(Transform root, float radius)
        {
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
                if (IsBox(mf)) Apply(mf.gameObject, radius);
        }

        public static bool IsBox(MeshFilter mf) => mf.sharedMesh != null && (mf.sharedMesh.name.StartsWith("Cube") || mf.sharedMesh.name.EndsWith("_UV"))
                                            && mf.sharedMesh.vertexCount == 24;

        public static void Apply(GameObject go, float radius)
        {
            var size = go.transform.lossyScale;
            size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
            float r = Mathf.Min(radius, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.4f);
            if (r < 0.003f) return;
            // 4 deslocamentos de textura por tamanho: não repete igual e a malha continua compartilhada
            var p = go.transform.position;
            int variant = Mathf.Abs(Mathf.RoundToInt(p.x * 7f + p.y * 3f + p.z * 5f)) % 4;
            var seed = new Vector3(variant * 0.35f, 0f, variant * 0.45f);
            go.GetComponent<MeshFilter>().sharedMesh = Loc01MeshCache.Get(
                "Cube_Chanfro_" + Loc01MeshCache.Size(size) + "_" + Mathf.RoundToInt(r * 1000f) + "_" + variant,
                () => Build(go.name, size, r, seed));
        }

        public static Mesh Build(string name, Vector3 size, float r, Vector3 seed)
        {
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            var half = size * 0.5f;
            var offset = new Vector2(Mathf.Repeat(seed.x * 0.73f + seed.y * 0.31f, 1f), Mathf.Repeat(seed.z * 0.57f + seed.y * 0.91f, 1f));
            for (int axis = 0; axis < 3; axis++)
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int u = (axis + 1) % 3, v = (axis + 2) % 3;
                    var us = Samples(half[u], r);
                    var vs = Samples(half[v], r);
                    int start = verts.Count;
                    foreach (float b in vs)
                        foreach (float a in us)
                        {
                            Vector3 p = Vector3.zero;
                            p[axis] = sign * half[axis];
                            p[u] = a;
                            p[v] = b;
                            var core = new Vector3(Mathf.Clamp(p.x, r - half.x, half.x - r), Mathf.Clamp(p.y, r - half.y, half.y - r), Mathf.Clamp(p.z, r - half.z, half.z - r));
                            var n = (p - core).normalized;
                            var q = core + n * r;
                            verts.Add(new Vector3(q.x / size.x, q.y / size.y, q.z / size.z));
                            normals.Add(Vector3.Scale(n, size).normalized); // a Unity desfaz a escala das normais
                            // veio/linhas na horizontal nas faces em pé
                            var uv = axis == 0 ? new Vector2(q.z, q.y) : axis == 1 ? new Vector2(q.x, q.z) : new Vector2(q.x, q.y);
                            uvs.Add(uv + offset);
                        }
                    for (int j = 0; j < vs.Length - 1; j++)
                        for (int i = 0; i < us.Length - 1; i++)
                        {
                            int c = start + j * us.Length + i, d = c + us.Length;
                            if (sign > 0) tris.AddRange(new[] { c, c + 1, d + 1, c, d + 1, d });
                            else tris.AddRange(new[] { c, d + 1, c + 1, c, d, d + 1 });
                        }
                }
            var mesh = new Mesh { name = name + "_Chanfro" };
            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static float[] Samples(float h, float r) => new[] { -h, -h + r * 0.45f, -h + r, h - r, h - r * 0.45f, h };
    }
}
