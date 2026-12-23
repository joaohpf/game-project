using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Malhas geradas pelos builders (cubos com UV em metros e caixas chanfradas) guardadas num asset só e reaproveitadas por
    /// tamanho, em vez de uma cópia embutida na cena para cada caixa.
    /// </summary>
    public static class Loc01MeshCache
    {
        public const string AssetPath = "Assets/_Game/Art/Environments/Loc01/Loc01_Malhas.asset";
        static readonly Dictionary<string, Mesh> _meshes = new Dictionary<string, Mesh>();

        /// <summary>Relê o asset; chamar no começo de cada montagem.</summary>
        public static void Reload()
        {
            _meshes.Clear();
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(AssetPath))
                if (asset is Mesh mesh) _meshes[mesh.name] = mesh;
        }

        public static Mesh Get(string key, System.Func<Mesh> build)
        {
            if (_meshes.TryGetValue(key, out var found) && found != null) return found;
            var mesh = build();
            mesh.name = key;
            if (AssetDatabase.LoadMainAssetAtPath(AssetPath) == null) AssetDatabase.CreateAsset(mesh, AssetPath);
            else AssetDatabase.AddObjectToAsset(mesh, AssetPath);
            _meshes[key] = mesh;
            return mesh;
        }

        /// <summary>Tamanho em milímetros, para a chave da malha.</summary>
        public static string Size(Vector3 s) => Mathf.RoundToInt(Mathf.Abs(s.x) * 1000f) + "x" + Mathf.RoundToInt(Mathf.Abs(s.y) * 1000f) + "x" + Mathf.RoundToInt(Mathf.Abs(s.z) * 1000f);

        /// <summary>Troca a malha do cubo por uma com UV em metros (projeção por caixa), pelo tamanho real do objeto.</summary>
        public static void ApplyWorldUV(GameObject go)
        {
            var mf = go.GetComponent<MeshFilter>();
            var scale = go.transform.lossyScale;
            var source = mf.sharedMesh;
            mf.sharedMesh = Get("Cube_UV_" + Size(scale), () =>
            {
                var mesh = Object.Instantiate(source);
                Loc01Prims.ProjectUV(mesh, scale);
                return mesh;
            });
        }
    }
}
