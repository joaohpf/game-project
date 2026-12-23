using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Folhagem com cards (quads) de textura recortada: materiais com alpha clip dupla face e um acumulador de quads que vira UMA malha
    /// (tufos, flores, folhas de árvore e trepadeira saem em poucos draw calls). Texturas do Poly Haven (CC0) recortadas em Tex/.
    /// </summary>
    public static class Loc01Foliage
    {
        public static readonly Rect FullUV = new Rect(0f, 0f, 1f, 1f);

        /// <summary>Material URP Lit com recorte de alfa (sem sombra dura nas bordas), dupla face, sem brilho. Liga alfa-como-transparência na textura.</summary>
        public static Material Cutout(string name, string texFile, Color tint)
        {
            string path = Loc01Materials.TexDir + "/" + texFile;
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && (!imp.alphaIsTransparency || imp.wrapMode != TextureWrapMode.Clamp || !imp.mipMapsPreserveCoverage))
            {
                imp.alphaSource = TextureImporterAlphaSource.FromInput;
                imp.alphaIsTransparency = true;
                imp.mipMapsPreserveCoverage = true;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.SaveAndReimport();
            }
            var mat = Loc01Util.GetMaterial(name, path, tint, Vector2.one, 0.02f);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetFloat("_Cull", 0f);
            mat.SetFloat("_Metallic", 0f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Acumulador de quads (cards). Cada quad tem centro, eixo da largura e eixo da altura (vetores com o tamanho total) e um retângulo de UV.</summary>
        public class CardBatch
        {
            readonly List<Vector3> _v = new List<Vector3>();
            readonly List<Vector3> _n = new List<Vector3>();
            readonly List<Vector2> _uv = new List<Vector2>();
            readonly List<int> _t = new List<int>();

            public int Count => _v.Count / 4;

            /// <param name="up">Normal usada na luz: puxada para cima, para o card não ficar escuro na face de baixo (folhagem macia).</param>
            public void Quad(Vector3 center, Vector3 width, Vector3 height, Rect uv, float upBias = 0.65f, bool flipU = false)
            {
                var normal = Vector3.Cross(width, height).normalized;
                normal = Vector3.Slerp(normal, Vector3.up, upBias).normalized;
                int i0 = _v.Count;
                _v.Add(center - width / 2f - height / 2f); _v.Add(center + width / 2f - height / 2f);
                _v.Add(center + width / 2f + height / 2f); _v.Add(center - width / 2f + height / 2f);
                float u0 = flipU ? uv.xMax : uv.xMin, u1 = flipU ? uv.xMin : uv.xMax;
                _uv.Add(new Vector2(u0, uv.yMin)); _uv.Add(new Vector2(u1, uv.yMin)); _uv.Add(new Vector2(u1, uv.yMax)); _uv.Add(new Vector2(u0, uv.yMax));
                for (int k = 0; k < 4; k++) _n.Add(normal);
                _t.AddRange(new[] { i0, i0 + 3, i0 + 2, i0, i0 + 2, i0 + 1 });
            }

            /// <summary>Card em pé com a base em 'basePos': largura w, altura h, virado para o ângulo 'yaw' (graus), com inclinação 'tilt' para frente.</summary>
            public void Standing(Vector3 basePos, float w, float h, float yaw, Rect uv, float tilt = 0f, bool flipU = false)
            {
                var rot = Quaternion.Euler(tilt, yaw, 0f);
                Quad(basePos + rot * Vector3.up * (h / 2f), rot * Vector3.right * w, rot * Vector3.up * h, uv, 0.65f, flipU);
            }

            /// <summary>Dois cards cruzados em X (tufo visto de qualquer lado).</summary>
            public void Cross(Vector3 basePos, float w, float h, float yaw, Rect uv, bool flipU = false)
            {
                Standing(basePos, w, h, yaw, uv, 0f, flipU);
                Standing(basePos, w, h, yaw + 90f, uv, 0f, !flipU);
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(_v); mesh.SetNormals(_n); mesh.SetUVs(0, _uv); mesh.SetTriangles(_t, 0);
                mesh.RecalculateBounds();
                return mesh;
            }

            public GameObject Spawn(Transform parent, string name, Material mat, bool castShadow = false, Vector3? pivot = null)
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                if (pivot.HasValue) go.transform.localPosition = pivot.Value;
                var mesh = ToMesh(name);
                if (pivot.HasValue) mesh = Shift(mesh, -pivot.Value);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = castShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = true;
                return go;
            }

            static Mesh Shift(Mesh mesh, Vector3 delta)
            {
                var v = mesh.vertices;
                for (int i = 0; i < v.Length; i++) v[i] += delta;
                mesh.vertices = v;
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        /// <summary>UV de uma célula da folha de texturas (colunas x linhas), contando a linha 0 de cima.</summary>
        public static Rect Cell(int index, int cols, int rows)
        {
            int c = index % cols, r = index / cols;
            return new Rect(c / (float)cols, 1f - (r + 1) / (float)rows, 1f / cols, 1f / rows);
        }

        public static float Range(System.Random rng, float a, float b) => a + (float)rng.NextDouble() * (b - a);
    }
}
