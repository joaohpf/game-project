using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>O sol baixo que entra pela janela oeste da cozinha: a direção (usada pela luz) e a malha do feixe com poeira.</summary>
    public static class Loc01SunBeam
    {
        public const string Name = "SunBeam";
        public static Vector3 LightPosition => new Vector3(Loc01Plan.WestX + 0.25f, 2.0f, Loc01Plan.WestWindowZ);
        public static Vector3 Target => new Vector3(Loc01Plan.WestX + 3.7f, 0f, 0.9f); // quase todo ao norte da escada
        public static Quaternion Rotation => Quaternion.LookRotation(Target - LightPosition);

        public static void Build(Transform parent)
        {
            var dir = (Target - LightPosition).normalized;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            const int slices = 5;
            Vector3 Window(float across, float up) => new Vector3(Loc01Plan.WestX + 0.2f, 1.65f + up * 0.5f, Loc01Plan.WestWindowZ + across * (Loc01Plan.WestWindowWidth / 2f - 0.08f));
            Vector3 Floor(Vector3 from) => from + dir * ((from.y - 0.03f) / -dir.y);
            void Quad(Vector3 a, Vector3 b)
            {
                int s = verts.Count;
                verts.AddRange(new[] { a, b, Floor(b), Floor(a) });
                uvs.AddRange(new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) });
                tris.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
            }
            for (int i = 0; i < slices; i++)
            {
                float t = i / (slices - 1f) * 2f - 1f;
                Quad(Window(t, -1f), Window(t, 1f));   // lâminas em pé
                Quad(Window(-1f, t), Window(1f, t));   // lâminas deitadas
            }
            var mesh = new Mesh { name = "FeixeDeSol" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();

            var mat = Loc01Util.GetMaterial("M_Loc01_FeixeDeSol", null, Color.white, Vector2.one);
            mat.shader = Shader.Find("Game/SunBeam");
            mat.renderQueue = (int)RenderQueue.Transparent + 20;
            EditorUtility.SetDirty(mat);

            var go = new GameObject(Name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }
}
