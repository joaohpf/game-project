using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Primitivas dos móveis da Loc01: caixas/cilindros em coordenadas locais do Godot (Z invertido),
    /// UV em metros do mundo e colisores simples.
    /// </summary>
    public static class Loc01Prims
    {
        /// <summary>Grupo de móvel na posição do Godot (x, z do Godot invertido). Filhos usam coordenadas locais do Godot.</summary>
        public static Transform Furniture(Transform parent, string name, float x, float gz, float yawDegrees = 0f)
        {
            var t = Loc01Util.Group(name, parent);
            t.localPosition = new Vector3(x, 0f, -gz);
            t.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            return t;
        }

        /// <summary>Grupo na posição do mundo da Unity (x, y, z), com giro em Y. Os filhos usam coordenadas locais da Unity.</summary>
        public static Transform At(Transform parent, string name, float x, float y, float z, float yawDegrees = 0f)
        {
            var t = Loc01Util.Group(name, parent);
            t.localPosition = new Vector3(x, y, z);
            t.localRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            return t;
        }

        /// <summary>Colisor simples no grupo, com centro em coordenadas locais da Unity.</summary>
        public static BoxCollider Solid(Transform group, float cx, float cy, float cz, float sx, float sy, float sz)
        {
            var box = group.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(cx, cy, cz);
            box.size = new Vector3(sx, sy, sz);
            return box;
        }

        /// <summary>Posição no padrão do Godot (z invertido) para a Unity.</summary>
        public static Vector3 G(float x, float y, float gz) => new Vector3(x, y, -gz);

        /// <summary>Caixa com posição local no padrão do Godot (z do Godot, invertido para a Unity).</summary>
        public static GameObject GBox(Transform parent, string name, float x, float y, float gz, float sx, float sy, float sz, Material mat)
        {
            return Loc01Util.Box(name, parent, new Vector3(x, y, -gz), new Vector3(sx, sy, sz), mat);
        }

        /// <summary>Cilindro em pé: raio e altura reais (o primitivo da Unity tem 2 m de altura e 1 m de diâmetro).</summary>
        public static GameObject Cyl(Transform parent, string name, float x, float y, float gz, float radius, float height, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, -gz);
            go.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
            return go;
        }

        /// <summary>Colisor simples (caixa) no grupo: centro no padrão do Godot, tamanho em metros.</summary>
        public static BoxCollider Collider(Transform group, float cx, float cy, float cgz, float sx, float sy, float sz, bool trigger = false)
        {
            var box = group.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(cx, cy, -cgz);
            box.size = new Vector3(sx, sy, sz);
            box.isTrigger = trigger;
            return box;
        }

        /// <summary>Colisor do grupo = caixa que envolve todos os renderers dele (no espaço local do grupo).</summary>
        public static BoxCollider FitCollider(Transform group, bool trigger = false)
        {
            var renderers = group.GetComponentsInChildren<Renderer>();
            var b = new Bounds();
            bool first = true;
            foreach (var r in renderers)
            {
                var wb = r.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = wb.center + Vector3.Scale(wb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var local = group.InverseTransformPoint(corner);
                    if (first) { b = new Bounds(local, Vector3.zero); first = false; }
                    else b.Encapsulate(local);
                }
            }
            var box = group.gameObject.AddComponent<BoxCollider>();
            box.center = b.center;
            box.size = b.size;
            box.isTrigger = trigger;
            return box;
        }

        /// <summary>Troca a malha do objeto por uma cópia com UV em metros (projeção por caixa), pelo tamanho real dele.</summary>
        public static void ApplyWorldUV(GameObject go)
        {
            var mf = go.GetComponent<MeshFilter>();
            var mesh = Object.Instantiate(mf.sharedMesh);
            mesh.name = go.name + "_UV";
            ProjectUV(mesh, go.transform.lossyScale);
            mf.sharedMesh = mesh;
        }

        /// <summary>UV por projeção de caixa em metros: cada vértice usa os dois eixos perpendiculares à normal dele.</summary>
        public static void ProjectUV(Mesh mesh, Vector3 scale)
        {
            var verts = mesh.vertices;
            var normals = mesh.normals;
            var uv = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                var p = Vector3.Scale(verts[i], scale);
                var n = new Vector3(Mathf.Abs(normals[i].x), Mathf.Abs(normals[i].y), Mathf.Abs(normals[i].z));
                if (n.x >= n.y && n.x >= n.z) uv[i] = new Vector2(p.z, p.y);
                else if (n.y >= n.z) uv[i] = new Vector2(p.x, p.z);
                else uv[i] = new Vector2(p.x, p.y);
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
        }
    }
}
