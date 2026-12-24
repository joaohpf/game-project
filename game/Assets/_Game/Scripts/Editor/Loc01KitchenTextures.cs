using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Texturas geradas por código (arquivos novos em Tex/Gen, criados só se faltarem): madeira, pedra do tampo, metal escovado,
    /// relevo do azulejo, trama de tecido e mapas de brilho a partir das texturas de rugosidade que o projeto já tem.
    /// </summary>
    public static class Loc01KitchenTextures
    {
        public const string Dir = Loc01Materials.TexDir + "/Gen";
        const int Size = 512;

        public class Set
        {
            public Texture2D Color, Normal, Mask; // Mask: metálico em R, brilho no alfa
        }

        public static Set Wood() => Generate("madeira", 2.2f, (u, v) =>
        {
            float warp = Noise(u, v, 4, 6) * 0.35f;
            float rings = Mathf.Abs(Mathf.Sin((v * 14f + warp * 6f) * Mathf.PI));
            float fiber = Noise(u, v, 6, 160);
            float blotch = Noise(u, v, 3, 3);
            float t = Mathf.Clamp01(0.22f * Mathf.Pow(rings, 0.6f) + 0.2f * fiber + 0.5f * blotch + 0.08f);
            var c = Color.Lerp(new Color(0.34f, 0.23f, 0.15f), new Color(0.6f, 0.45f, 0.3f), t);
            return (c, fiber * 0.6f + rings * 0.4f, 0.32f + 0.18f * blotch);
        });

        public static Set Stone() => Generate("pedra", 1.2f, (u, v) =>
        {
            float grain = Noise(u, v, 110, 110);
            float cloud = Noise(u, v, 4, 4);
            var c = Color.Lerp(new Color(0.55f, 0.52f, 0.47f), new Color(0.74f, 0.71f, 0.64f), cloud);
            if (grain > 0.72f) c *= 0.55f;
            else if (grain < 0.24f) c = Color.Lerp(c, Color.white, 0.4f);
            float stain = Mathf.SmoothStep(0f, 1f, (Noise(u, v, 7, 7) - 0.68f) * 5f);
            c = Color.Lerp(c, new Color(0.42f, 0.32f, 0.2f), stain * 0.25f);
            return (c, grain * 0.15f, 0.62f - stain * 0.3f);
        });

        public static Set Metal() => Generate("metal", 0.5f, (u, v) =>
        {
            float brush = Noise(u, v, 3, 220);
            float smudge = Noise(u, v, 5, 5);
            var c = Color.white * (0.86f + 0.14f * brush);
            return (c, brush * 0.25f, 0.5f + 0.2f * smudge);
        }, withMask: false); // o material metálico não usa mapa de brilho

        static Set Generate(string name, float bump, Func<float, float, (Color color, float height, float smooth)> paint, bool withMask = true)
        {
            string color = Dir + "/" + name + "_cor.png", normal = Dir + "/" + name + "_nor.png", mask = Dir + "/" + name + "_mask.png";
            if (!File.Exists(color) || !File.Exists(normal) || (withMask && !File.Exists(mask)))
            {
                var c = new Color[Size * Size];
                var h = new float[Size * Size];
                var m = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        var p = paint(x / (float)Size, y / (float)Size);
                        int i = y * Size + x;
                        c[i] = new Color(p.color.r, p.color.g, p.color.b, 1f);
                        h[i] = p.height;
                        m[i] = new Color(0f, 0f, 0f, p.smooth);
                    }
                Write(color, c, Size, Size);
                Write(normal, NormalFrom(h, Size, Size, bump), Size, Size);
                if (withMask) Write(mask, m, Size, Size);
            }
            return new Set { Color = Load(color, TextureImporterType.Default, true), Normal = Load(normal, TextureImporterType.NormalMap, false), Mask = withMask ? Load(mask, TextureImporterType.Default, false) : null };
        }

        /// <summary>Relevo de trama de tecido (64 fios por ladrilho), bem raso.</summary>
        public static Texture2D Weave()
        {
            string path = Dir + "/trama_nor.png";
            if (!File.Exists(path))
            {
                var h = new float[Size * Size];
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float u = x / (float)Size, v = y / (float)Size;
                        h[y * Size + x] = Mathf.Sin(u * 128f * Mathf.PI) * Mathf.Sin(v * 128f * Mathf.PI) * 0.6f + Noise(u, v, 24, 24) * 0.4f;
                    }
                Write(path, NormalFrom(h, Size, Size, 0.35f), Size, Size);
            }
            return Load(path, TextureImporterType.NormalMap, false);
        }

        /// <summary>Mapa de brilho (alfa = 1 - rugosidade) a partir de uma textura de rugosidade do projeto.</summary>
        public static Texture2D Gloss(string roughFile)
        {
            string path = Dir + "/" + Path.GetFileNameWithoutExtension(roughFile) + "_brilho.png";
            if (!File.Exists(path))
            {
                var src = Read(Loc01Materials.TexDir + "/" + roughFile);
                var px = src.GetPixels();
                for (int i = 0; i < px.Length; i++) px[i] = new Color(0f, 0f, 0f, 1f - px[i].r);
                Write(path, px, src.width, src.height);
                UnityEngine.Object.DestroyImmediate(src);
            }
            return Load(path, TextureImporterType.Default, false);
        }

        /// <summary>Relevo tirado do claro/escuro de um desenho (rejunte e motivo do azulejo).</summary>
        public static Texture2D ReliefOf(string file, float bump)
        {
            string path = Dir + "/" + Path.GetFileNameWithoutExtension(file) + "_nor.png";
            if (!File.Exists(path))
            {
                var src = Read(Loc01Materials.TexDir + "/" + file);
                var px = src.GetPixels();
                var h = new float[px.Length];
                for (int i = 0; i < px.Length; i++) h[i] = px[i].grayscale;
                Write(path, NormalFrom(h, src.width, src.height, bump), src.width, src.height);
                UnityEngine.Object.DestroyImmediate(src);
            }
            return Load(path, TextureImporterType.NormalMap, false);
        }

        static Texture2D Read(string path)
        {
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(path));
            return tex;
        }

        static Color[] NormalFrom(float[] h, int w, int height, float bump)
        {
            var n = new Color[h.Length];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < w; x++)
                {
                    float dx = h[y * w + (x + 1) % w] - h[y * w + (x + w - 1) % w];
                    float dy = h[(y + 1) % height * w + x] - h[(y + height - 1) % height * w + x];
                    var v = new Vector3(-dx * bump, -dy * bump, 1f).normalized;
                    n[y * w + x] = new Color(v.x * 0.5f + 0.5f, v.y * 0.5f + 0.5f, v.z * 0.5f + 0.5f, 1f);
                }
            return n;
        }

        static void Write(string path, Color[] pixels, int w, int h)
        {
            Directory.CreateDirectory(Dir);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels(pixels);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
        }

        static Texture2D Load(string path, TextureImporterType type, bool srgb)
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            if (imp.textureType != type || (type == TextureImporterType.Default && imp.sRGBTexture != srgb) || imp.wrapMode != TextureWrapMode.Repeat)
            {
                imp.textureType = type;
                if (type == TextureImporterType.Default) imp.sRGBTexture = srgb;
                imp.alphaSource = TextureImporterAlphaSource.FromInput;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// <summary>Ruído de valor que fecha nas bordas (period = número de células em cada eixo).</summary>
        static float Noise(float u, float v, int periodX, int periodY)
        {
            float x = u * periodX, y = v * periodY;
            int x0 = (int)x, y0 = (int)y;
            float fx = Mathf.SmoothStep(0f, 1f, x - x0), fy = Mathf.SmoothStep(0f, 1f, y - y0);
            float a = Hash(x0 % periodX, y0 % periodY), b = Hash((x0 + 1) % periodX, y0 % periodY);
            float c = Hash(x0 % periodX, (y0 + 1) % periodY), d = Hash((x0 + 1) % periodX, (y0 + 1) % periodY);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float Hash(int x, int y)
        {
            uint h = (uint)(x * 374761393 + y * 668265263);
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }
    }
}
