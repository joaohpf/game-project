using Game.Props;
using UnityEditor;
using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Móbile de estrelas, o objeto-símbolo que volta no fim do jogo: um prefab só, gerado aqui. Braço de madeira preso na
    /// cabeceira, cruzeta, fios e estrelas chanfradas. A origem é a presilha.
    /// </summary>
    public static class Loc01MobileBuilder
    {
        public const string PrefabPath = "Assets/_Game/Art/Props/Prologo/MobileEstrelas.prefab";
        public const string Name = "MobileEstrelas", TurningName = "Giro";

        public static Transform Build(Transform parent, Loc01Materials m)
        {
            var root = Loc01Util.Group(Name, parent);
            var gold = Loc01Materials.Plain("M_Loc01_Estrela", new Color(0.98f, 0.8f, 0.36f), 0.55f, 0.25f);
            Loc01Util.Box("Presilha", root, Vector3.zero, new Vector3(0.07f, 0.05f, 0.07f), m.WoodDark, false);
            Loc01Util.Box("Haste", root, new Vector3(0f, 0.25f, 0f), new Vector3(0.03f, 0.5f, 0.03f), m.WoodLight, false);
            Loc01Util.Box("Braco", root, new Vector3(0.24f, 0.49f, 0f), new Vector3(0.5f, 0.03f, 0.03f), m.WoodLight, false);
            Loc01Util.Box("Fio", root, new Vector3(0.47f, 0.43f, 0f), new Vector3(0.004f, 0.1f, 0.004f), m.White, false, false);
            var turning = Loc01Util.Group(TurningName, root);
            turning.localPosition = new Vector3(0.47f, 0.37f, 0f);
            Loc01Util.Box("Cruzeta", turning, Vector3.zero, new Vector3(0.34f, 0.016f, 0.016f), m.WoodDark, false);
            Loc01Util.Box("Cruzeta", turning, Vector3.zero, new Vector3(0.016f, 0.016f, 0.34f), m.WoodDark, false);
            Vector3[] tips = { new Vector3(0.16f, 0f, 0f), new Vector3(-0.16f, 0f, 0f), new Vector3(0f, 0f, 0.16f), new Vector3(0f, 0f, -0.16f), Vector3.zero };
            float[] drops = { 0.13f, 0.18f, 0.11f, 0.16f, 0.24f };
            var star = Loc01MeshCache.Get("Estrela_Chanfrada_v1", StarMesh);
            for (int i = 0; i < tips.Length; i++)
            {
                Loc01Util.Box("Fio", turning, tips[i] + Vector3.down * (drops[i] / 2f), new Vector3(0.003f, drops[i], 0.003f), m.White, false, false);
                var go = new GameObject("Estrela", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(turning, false);
                go.transform.localPosition = tips[i] + Vector3.down * (drops[i] + 0.045f);
                go.transform.localRotation = Quaternion.Euler(0f, 45f + i * 70f, 0f);
                go.transform.localScale = Vector3.one * (i == 4 ? 1.35f : 1f);
                go.GetComponent<MeshFilter>().sharedMesh = star;
                go.GetComponent<MeshRenderer>().sharedMaterial = gold;
            }
            var spin = root.gameObject.AddComponent<Spin>();
            var so = new SerializedObject(spin);
            so.FindProperty("turning").objectReferenceValue = turning;
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        /// <summary>Estrela de 5 pontas no plano XY: face, chanfro e lateral, dos dois lados.</summary>
        static Mesh StarMesh()
        {
            const float outer = 0.052f, inner = 0.023f, depth = 0.014f, bevel = 0.0045f;
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            Vector3 Point(int i, float scale, float z)
            {
                float a = (90f + i * 36f) * Mathf.Deg2Rad, radius = (i % 2 == 0 ? outer : inner) * scale;
                return new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, z);
            }
            void Tri(Vector3 a, Vector3 b, Vector3 c, float side)
            {
                int n = verts.Count; // vértices próprios por triângulo: quinas marcadas
                verts.Add(a);
                verts.Add(side < 0f ? b : c);
                verts.Add(side < 0f ? c : b);
                tris.Add(n);
                tris.Add(n + 1);
                tris.Add(n + 2);
            }
            foreach (float side in new[] { -1f, 1f }) // -1 = face virada para -Z
                for (int i = 0; i < 10; i++)
                {
                    float front = side * depth / 2f, edge = side * (depth / 2f - bevel);
                    Vector3 f0 = Point(i, 0.82f, front), f1 = Point(i + 1, 0.82f, front);
                    Vector3 e0 = Point(i, 1f, edge), e1 = Point(i + 1, 1f, edge);
                    Vector3 c0 = Point(i, 1f, 0f), c1 = Point(i + 1, 1f, 0f);
                    Tri(new Vector3(0f, 0f, front * 1.35f), f1, f0, side);
                    Tri(f0, f1, e1, side);
                    Tri(f0, e1, e0, side);
                    Tri(e0, e1, c1, side);
                    Tri(e0, c1, c0, side);
                }
            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
