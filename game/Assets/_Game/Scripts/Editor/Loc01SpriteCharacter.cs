using System;
using Game.Characters;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>
    /// Parte comum dos personagens 2D da Loc01 (Daniel, Bruna): folha de 8 poses 64x108, quad Unlit com alpha-clip,
    /// billboard em Y, pé no chão e sombra em disco. Daniel e Bruna só mudam a folha, a posição e o comportamento.
    /// </summary>
    public static class Loc01SpriteCharacter
    {
        public const string SpriteName = "Sprite";
        public const float PixelSize = 0.0175f;
        public const float FrameWidthPx = 64f;
        public const float FrameHeightPx = 108f;
        public const float SpriteHeight = FrameHeightPx * PixelSize; // 1,89 m
        public const float SpriteWidth = FrameWidthPx * PixelSize;   // 1,12 m

        /// <summary>Importa a folha com filtro Point, sem mipmap, sem compressão e com borda Clamp (olhos nítidos).</summary>
        public static Texture2D ConfigureSheet(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                throw new InvalidOperationException("Folha não encontrada: " + path + ". Restaure o PNG antes de montar a cena.");
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// <summary>Material Unlit (sem luz) com alpha-clip, mostrando a pose pedida da folha.</summary>
        public static Material CreateMaterial(string materialName, Texture2D sheet, int pose)
        {
            var mat = Loc01Util.GetMaterial(materialName, null, Color.white, Vector2.one);
            mat.shader = Shader.Find("Universal Render Pipeline/Unlit"); // unshaded: as cores do sprite não são tingidas
            mat.SetTexture("_BaseMap", sheet);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetVector("_BaseMap_ST", DanielController.CellST(pose));
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>
        /// Figurante parado (Bruna, Gustavo...): folha configurada, material na pose pedida, cápsula sólida (mesmas medidas do Daniel),
        /// sprite em billboard e sombra em disco. Pose: 0 frente, 1 frente-direita, 2 direita... (veja DanielController.PoseForDirection).
        /// </summary>
        public static GameObject BuildStatic(Transform parent, string name, string sheetPath, string matName, Vector3 pos, int pose)
        {
            var sheet = ConfigureSheet(sheetPath);
            var mat = CreateMaterial(matName, sheet, pose);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.radius = 0.3f;
            capsule.height = 1.7f;
            capsule.center = new Vector3(0f, 0.85f, 0f);
            BuildSprite(root.transform, mat);
            BuildShadowBlob(root.transform);
            return root;
        }

        /// <summary>Quad em pé com o pé em y=0 do 'root', virado para a câmera (YBillboard), sem sombra própria.</summary>
        public static MeshRenderer BuildSprite(Transform root, Material mat)
        {
            var sprite = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sprite.name = SpriteName;
            UnityEngine.Object.DestroyImmediate(sprite.GetComponent<MeshCollider>());
            sprite.transform.SetParent(root, false);
            sprite.transform.localScale = new Vector3(SpriteWidth, SpriteHeight, 1f);
            sprite.transform.localPosition = new Vector3(0f, SpriteHeight / 2f, 0f);
            sprite.transform.rotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f);
            sprite.AddComponent<YBillboard>();
            var mr = sprite.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return mr;
        }

        /// <summary>Sombra em disco (cilindro 0,38 x 0,01) sob o personagem.</summary>
        public static void BuildShadowBlob(Transform parent)
        {
            var mat = Loc01Util.GetMaterial("M_Daniel_Sombra", null, new Color(0f, 0f, 0f, 0.4f), Vector2.one);
            mat.shader = Shader.Find("Universal Render Pipeline/Unlit");
            mat.SetColor("_BaseColor", new Color(0f, 0f, 0f, 0.4f));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);

            var blob = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            blob.name = "Sombra";
            UnityEngine.Object.DestroyImmediate(blob.GetComponent<Collider>());
            blob.transform.SetParent(parent, false);
            blob.transform.localPosition = new Vector3(0f, 0.015f, 0f);
            // Cilindro padrão tem altura 2 e diâmetro 1; queremos raio 0,38 e altura 0,01
            blob.transform.localScale = new Vector3(0.76f, 0.005f, 0.76f);
            var mr = blob.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }
}
