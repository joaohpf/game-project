using Game.Characters;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>
    /// Garrafa de cerveja na mão esquerda do Daniel (pixel art 10x22 px, mesmo pixel do Daniel). Cria o quad e o componente HeldItem
    /// como filho do Daniel; começa escondida (aparece no comando Yarn fechar_geladeira).
    /// </summary>
    public static class Loc01HeldBeerBuilder
    {
        public const string HeldBeerName = "CervejaNaMao";
        public const string SheetPath = "Assets/_Game/Art/Characters/SPR_Cerveja_Mao.png";

        public static HeldItem Build(GameObject daniel)
        {
            var tex = Loc01SpriteCharacter.ConfigureSheet(SheetPath);
            var mat = Loc01Util.GetMaterial("M_Cerveja_Mao", null, Color.white, Vector2.one);
            mat.shader = Shader.Find("Universal Render Pipeline/Unlit");
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
            EditorUtility.SetDirty(mat);

            var root = new GameObject(HeldBeerName);
            root.transform.SetParent(daniel.transform, false);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Garrafa";
            Object.DestroyImmediate(quad.GetComponent<MeshCollider>());
            quad.transform.SetParent(root.transform, false);
            quad.transform.localScale = new Vector3(HeldItem.TextureWidthPx * HeldItem.PixelSize, HeldItem.TextureHeightPx * HeldItem.PixelSize, 1f);
            quad.transform.rotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f);
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.enabled = false; // escondida até o fechar_geladeira

            var item = root.AddComponent<HeldItem>();
            var so = new SerializedObject(item);
            so.FindProperty("daniel").objectReferenceValue = daniel.GetComponent<DanielController>();
            so.FindProperty("sprite").objectReferenceValue = daniel.transform.Find(Loc01SpriteCharacter.SpriteName);
            so.FindProperty("itemRenderer").objectReferenceValue = mr;
            so.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }
    }
}
