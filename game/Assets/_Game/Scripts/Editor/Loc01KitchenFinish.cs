using UnityEditor;
using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Acabamento da cozinha: materiais próprios, portas de armário com moldura e vão, e puxadores.</summary>
    public static class Loc01KitchenFinish
    {
        public const float BevelRadius = 0.015f;

        public class Materials
        {
            public Material Door, Body, Counter, Table, Steel, Brass, Gap;
        }

        public static Materials Create(Loc01Materials m)
        {
            var wood = Loc01KitchenTextures.Wood();
            var stone = Loc01KitchenTextures.Stone();
            var metal = Loc01KitchenTextures.Metal();
            var k = new Materials
            {
                Door = Textured("M_Loc01_CozinhaPorta", wood, new Color(1.3f, 1.25f, 1.15f), 0.9f),
                Body = Textured("M_Loc01_CozinhaCorpo", wood, new Color(0.92f, 0.87f, 0.82f), 0.9f),
                Table = Textured("M_Loc01_CozinhaMesa", wood, new Color(1.3f, 1.26f, 1.18f), 1.1f),
                Counter = Textured("M_Loc01_CozinhaTampo", stone, Color.white, 0.8f),
                Steel = Textured("M_Loc01_CozinhaInox", metal, new Color(0.78f, 0.8f, 0.82f), 0.6f, 0.45f),
                Brass = Loc01Materials.Plain("M_Loc01_CozinhaLatao", new Color(0.72f, 0.6f, 0.38f), 0.62f, 0.8f),
                Gap = Loc01Materials.Plain("M_Loc01_CozinhaVao", new Color(0.07f, 0.045f, 0.03f), 0.05f),
            };
            Relief(m.Azulejo, Loc01KitchenTextures.ReliefOf("azulejo.png", 1.6f), 1f);
            Gloss(m.Kitchen, Loc01KitchenTextures.Gloss("floor_tiles_06_rough_1k.jpg"), 0.85f);
            Gloss(m.Living, Loc01KitchenTextures.Gloss("rectangular_parquet_rough_1k.jpg"), 0.7f);
            Gloss(m.Wood, Loc01KitchenTextures.Gloss("wood_floor_worn_rough_1k.jpg"), 0.7f);
            return k;
        }

        public static Material Textured(string name, Loc01KitchenTextures.Set set, Color tint, float tileMeters, float metallic = 0f)
        {
            var mat = Loc01Util.GetMaterial(name, AssetDatabase.GetAssetPath(set.Color), tint, Vector2.one / tileMeters, 1f);
            mat.SetFloat("_Metallic", metallic);
            Relief(mat, set.Normal, 1f);
            if (set.Mask != null) Gloss(mat, set.Mask, 1f);
            if (metallic > 0f) { mat.SetTexture("_MetallicGlossMap", null); mat.DisableKeyword("_METALLICSPECGLOSSMAP"); mat.SetFloat("_Smoothness", 0.55f); }
            return mat;
        }

        static void Relief(Material mat, Texture2D normal, float strength)
        {
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", strength);
            mat.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(mat);
        }

        static void Gloss(Material mat, Texture2D mask, float scale)
        {
            mat.SetTexture("_MetallicGlossMap", mask);
            mat.SetFloat("_Smoothness", scale);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            EditorUtility.SetDirty(mat);
        }

        /// <summary>
        /// Porta com vão escuro em volta, moldura saliente, almofada recuada e puxador em barra. 'front' = face da frente do armário
        /// (z local do Godot); 'handleSide' = +1 puxador à direita, -1 à esquerda.
        /// </summary>
        public static void Door(Transform g, Materials k, int index, float x, float y, float width, float height, float front, int handleSide, float handleY)
        {
            const float rail = 0.055f, gap = 0.012f;
            float w = width - gap, h = height;
            P.GBox(g, "Vao" + index, x, y, front + 0.001f, width + 0.004f, h + gap, 0.004f, k.Gap);
            P.GBox(g, "Porta" + index, x, y, front + 0.008f, w - rail * 2f + 0.004f, h - rail * 2f + 0.004f, 0.012f, k.Door);
            foreach (float s in new[] { -1f, 1f })
            {
                P.GBox(g, "Moldura" + index, x + s * (w - rail) / 2f, y, front + 0.016f, rail, h, 0.028f, k.Door);
                P.GBox(g, "Moldura" + index, x, y + s * (h - rail) / 2f, front + 0.016f, w - rail * 2f, rail, 0.028f, k.Door);
            }
            float hx = x + handleSide * (w / 2f - rail / 2f);
            P.GBox(g, "Puxador" + index, hx, handleY, front + 0.055f, 0.022f, 0.14f, 0.022f, k.Brass);
            foreach (float s in new[] { -1f, 1f })
                P.GBox(g, "Haste" + index, hx, handleY + s * 0.05f, front + 0.038f, 0.012f, 0.012f, 0.03f, k.Brass);
        }
    }
}
