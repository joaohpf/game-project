using System;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Importa a arte PROVISÓRIA do prólogo (foto da praia e verso, sprites da caixa de fala) e as fontes livres (Alegreya, Caveat; OFL).
    /// PNGs gerados por script Python/PIL a partir das folhas do Daniel e da Bruna; trocar pela arte final quando houver.
    /// </summary>
    public static class Loc01PrologueArt
    {
        public const string Dir = "Assets/_Game/Art/UI/Prologo";
        public const string PhotoFront = Dir + "/SPR_Foto_Mexico2023_Frente.png";
        public const string PhotoBack = Dir + "/SPR_Foto_Mexico2023_Verso.png";
        public const string DialogueBox = Dir + "/UI_Prologo_Caixa.png";
        public const string NamePlate = Dir + "/UI_Prologo_Placa.png";
        public const string Arrow = Dir + "/UI_Prologo_Seta.png";
        public const string Vignette = Dir + "/UI_Prologo_Vinheta.png";
        public const string SerifFont = "Assets/_Game/Art/Fonts/Alegreya.ttf";
        public const string HandFont = "Assets/_Game/Art/Fonts/Caveat.ttf";

        static void Reimport(string path, Action<TextureImporter> configure)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) throw new InvalidOperationException("Arte do prólogo não encontrada: " + path + " (gere com a arte provisória)");
            configure(imp);
            imp.SaveAndReimport();
        }

        /// <summary>Sprite de UI: sem compressão nem mipmap, bordas suaves.</summary>
        public static Sprite UiSprite(string path)
        {
            Reimport(path, imp =>
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.filterMode = FilterMode.Bilinear;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.maxTextureSize = 2048;
            });
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Textura de objeto 3D (foto): mipmap e filtro anisotrópico para não borrar quando inclina.</summary>
        public static Texture2D ObjectTexture(string path)
        {
            Reimport(path, imp =>
            {
                imp.textureType = TextureImporterType.Default;
                imp.sRGBTexture = true;
                imp.mipmapEnabled = true;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 8;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.maxTextureSize = 1024;
            });
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static Font LoadFont(string path)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var f = AssetDatabase.LoadAssetAtPath<Font>(path);
            if (f == null) throw new InvalidOperationException("Fonte não encontrada: " + path);
            return f;
        }
    }
}
