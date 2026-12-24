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
        public const string SpriteShaderName = "Game/SpriteLit";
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
            var mat = CreateSpriteMaterial(materialName, sheet);
            mat.SetVector("_BaseMap_ST", DanielController.CellST(pose));
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Base dos materiais de sprite (personagens e item na mão): shader, textura e alpha-clip de duas faces.</summary>
        public static Material CreateSpriteMaterial(string materialName, Texture2D texture)
        {
            var mat = Loc01Util.GetMaterial(materialName, null, Color.white, Vector2.one);
            mat.shader = Shader.Find(SpriteShaderName); // recebe luz e sombra, com piso: a paleta continua reconhecível
            mat.SetTexture("_BaseMap", texture);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public const string BreathingPath = "Assets/_Game/Settings/IdleBreathing.asset";

        public static string IdleSheetPath(string sheetPath) => sheetPath.Replace(".png", "_Parado.png");
        public static string WalkSheetPathOf(string sheetPath) => sheetPath.Replace(".png", "_Andar.png");

        /// <summary>Liga as folhas Parado e Andar do personagem ao componente de animação.</summary>
        public static SheetAnimator BuildAnimator(GameObject root, string sheetPath, int startFrame)
        {
            var breathing = AssetDatabase.LoadAssetAtPath<IdleBreathing>(BreathingPath);
            if (breathing == null)
            {
                breathing = ScriptableObject.CreateInstance<IdleBreathing>();
                AssetDatabase.CreateAsset(breathing, BreathingPath);
            }
            var anim = root.AddComponent<SheetAnimator>();
            var so = new SerializedObject(anim);
            so.FindProperty("target").objectReferenceValue = root.transform.Find(SpriteName).GetComponent<Renderer>();
            so.FindProperty("idleSheet").objectReferenceValue = ConfigureSheet(IdleSheetPath(sheetPath));
            so.FindProperty("walkSheet").objectReferenceValue = ConfigureSheet(WalkSheetPathOf(sheetPath));
            so.FindProperty("breathing").objectReferenceValue = breathing;
            so.FindProperty("startFrame").intValue = startFrame;
            so.ApplyModifiedPropertiesWithoutUndo();
            return anim;
        }

        /// <summary>
        /// Figurante parado (Bruna, Gustavo...): folha configurada, material na pose pedida, cápsula sólida (padrão: as medidas do
        /// Daniel; bicho passa as dele, com o tamanho e o giro da sombra), sprite em billboard e sombra em disco. Pose: 0 frente, 1 frente-direita, 2 direita... (veja DanielController.PoseForDirection).
        /// </summary>
        public static GameObject BuildStatic(Transform parent, string name, string sheetPath, string matName, Vector3 pos, int pose, int startFrame,
            float radius = 0.3f, float height = 1.7f, Vector2? shadowSize = null, float shadowYaw = 0f)
        {
            var sheet = ConfigureSheet(sheetPath);
            var mat = CreateMaterial(matName, sheet, pose);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.radius = radius;
            capsule.height = height;
            capsule.center = new Vector3(0f, height / 2f, 0f);
            BuildSprite(root.transform, mat);
            BuildShadowBlob(root.transform, shadowSize, shadowYaw);
            var walker = root.AddComponent<SpriteWalker>();
            var so = new SerializedObject(walker);
            so.FindProperty("animator").objectReferenceValue = BuildAnimator(root, sheetPath, startFrame);
            so.FindProperty("startPose").intValue = pose;
            so.ApplyModifiedPropertiesWithoutUndo();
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

        /// <summary>Sombra em disco no chão sob o personagem: escura no centro, borda suave.</summary>
        public static void BuildShadowBlob(Transform parent, Vector2? size = null, float yaw = 0f)
        {
            var mat = Loc01Util.GetMaterial("M_Daniel_Sombra", null, Color.black, Vector2.one);
            mat.shader = Shader.Find("Game/SpriteShadow");
            mat.SetColor("_Color", new Color(0.05f, 0.02f, 0.01f, 0.8f));
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);

            var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
            blob.name = "Sombra";
            UnityEngine.Object.DestroyImmediate(blob.GetComponent<Collider>());
            blob.transform.SetParent(parent, false);
            blob.transform.localPosition = new Vector3(0f, 0.015f, 0f);
            blob.transform.localRotation = Quaternion.Euler(90f, yaw, 0f);
            var s = size ?? new Vector2(1f, 0.85f);
            blob.transform.localScale = new Vector3(s.x, s.y, 1f);
            var mr = blob.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }
}
