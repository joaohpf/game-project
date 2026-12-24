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

        public static HeldItem Build(GameObject daniel) => Build(daniel, HeldBeerName, "Garrafa", SheetPath, "M_Cerveja_Mao",
            new Vector2(HeldItem.TextureWidthPx, HeldItem.TextureHeightPx), new Vector2(HeldItem.GripPxX, HeldItem.GripPxY));

        /// <summary>Um objeto pixel art na mão esquerda (a garrafa ou o saco de gelo), começando escondido.</summary>
        public static HeldItem Build(GameObject daniel, string name, string quadName, string sheet, string material, Vector2 px, Vector2 grip)
        {
            var tex = Loc01SpriteCharacter.ConfigureSheet(sheet);
            var mat = Loc01SpriteCharacter.CreateSpriteMaterial(material, tex);
            mat.SetVector("_CellPixels", new Vector4(px.x, px.y, 0f, 0f));
            EditorUtility.SetDirty(mat);

            var root = new GameObject(name);
            root.transform.SetParent(daniel.transform, false);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = quadName;
            Object.DestroyImmediate(quad.GetComponent<MeshCollider>());
            quad.transform.SetParent(root.transform, false);
            quad.transform.localScale = new Vector3(px.x * HeldItem.PixelSize, px.y * HeldItem.PixelSize, 1f);
            quad.transform.rotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f);
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.enabled = false; // escondido até a cena pedir

            var item = root.AddComponent<HeldItem>();
            var so = new SerializedObject(item);
            so.FindProperty("daniel").objectReferenceValue = daniel.GetComponent<DanielController>();
            so.FindProperty("sprite").objectReferenceValue = daniel.transform.Find(Loc01SpriteCharacter.SpriteName);
            so.FindProperty("itemRenderer").objectReferenceValue = mr;
            so.FindProperty("texturePx").vector2Value = px;
            so.FindProperty("gripPx").vector2Value = grip;
            so.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }
    }
}
