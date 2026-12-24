using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>Ajudantes comuns dos builders da Loc01: caixas, materiais e as medidas copiadas do Godot.</summary>
    public static class Loc01Util
    {
        public const string ArtDir = "Assets/_Game/Art/Environments/Loc01";

        // Medidas do Godot (Godot -Z = Unity +Z)
        public const float WallHeight = 3f;
        public const float WallThickness = 0.3f;
        public const float FrontZ = Loc01Plan.FrontZ; // parede da frente (sul)
        public const float BackZ = Loc01Plan.BackZ;   // parede do fundo (norte)
        public const float EastX = Loc01Plan.EastX;
        public const float WestX = Loc01Plan.WestX;
        public const float YardMuroHeight = 2.3f;
        public const float UpperFloorY = 3.07f; // topo da laje do 2º andar
        public const float CutHeight = 1.0f;    // altura das paredes da frente cortadas (= peitoril das janelas)
        public const float LowCutHeight = 0.55f; // divisórias entre a câmera e o quarto do casal

        public static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material mat, bool collider = false, bool castShadow = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = size;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            if (!castShadow) mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (!collider) Object.DestroyImmediate(go.GetComponent<BoxCollider>());
            // Material com textura: UV em metros do mundo, para o tiling não esticar em objetos de tamanhos diferentes
            if (mat != null && mat.GetTexture("_BaseMap") != null) Loc01MeshCache.ApplyWorldUV(go);
            return go;
        }

        /// <summary>
        /// Trecho de parede cortada: corpo de reboco até 'height' acima de baseY e tampa fina em tom mais escuro (a espessura da parede).
        /// Só visual (sem colisão e sem sombra): a colisão fica na parede inteira.
        /// </summary>
        public static void CutWall(Transform parent, string name, float cx, float cz, float sx, float sz, float baseY, Loc01Materials m, float height = CutHeight)
        {
            Box(name, parent, new Vector3(cx, baseY + height / 2f, cz), new Vector3(sx, height, sz), m.Wall, false, false);
            Box(name + "Topo", parent, new Vector3(cx, baseY + height + 0.015f, cz), new Vector3(sx + 0.01f, 0.03f, sz + 0.01f), m.WallCap, false, false);
        }

        public static Transform Group(string name, Transform parent)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        public static Material GetMaterial(string name, string texturePath, Color color, Vector2 tiling, float smoothness = 0.1f)
        {
            string path = ArtDir + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            if (texturePath == null)
            {
                mat.SetTexture("_BaseMap", null); // cor lisa
            }
            else
            {
                mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
                mat.SetTextureScale("_BaseMap", tiling);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
