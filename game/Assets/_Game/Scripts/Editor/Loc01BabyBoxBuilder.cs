using Game.Props;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// A caixa "Quarto do bebê", objeto-símbolo que volta no capítulo 1: um prefab só, com as abas, a fita e o nome escrito à mão
    /// (textura desenhada aqui, traço por traço). A frente é -Z e a origem fica no chão.
    /// </summary>
    public static class Loc01BabyBoxBuilder
    {
        public const string PrefabPath = "Assets/_Game/Art/Props/Prologo/CaixaQuartoDoBebe.prefab";
        public const string Name = "CaixaQuartoDoBebe", LabelName = "Etiqueta";
        const string LabelPath = "Assets/_Game/Art/Props/Prologo/nome_quarto_do_bebe.png";
        const float W = 0.5f, H = 0.34f, D = 0.4f, T = 0.015f;

        public static Transform Build(Transform parent, Loc01Materials m)
        {
            var root = Loc01Util.Group(Name, parent);
            Loc01Util.Box("Fundo", root, new Vector3(0f, T / 2f, 0f), new Vector3(W, T, D), m.Cardboard, false);
            Loc01Util.Box("Frente", root, new Vector3(0f, H / 2f, -D / 2f), new Vector3(W, H, T), m.Cardboard, false);
            Loc01Util.Box("Tras", root, new Vector3(0f, H / 2f, D / 2f), new Vector3(W, H, T), m.Cardboard, false);
            Loc01Util.Box("LadoE", root, new Vector3(-W / 2f, H / 2f, 0f), new Vector3(T, H, D), m.Cardboard, false);
            Loc01Util.Box("LadoD", root, new Vector3(W / 2f, H / 2f, 0f), new Vector3(T, H, D), m.Cardboard, false);
            Transform Flap(string name, float side)
            {
                var pivot = Loc01Util.Group(name, root);
                pivot.localPosition = new Vector3(side * W / 2f, H, 0f);
                Loc01Util.Box("Aba", pivot, new Vector3(-side * W / 4f, 0.006f, 0f), new Vector3(W / 2f, 0.01f, D), m.Cardboard, false);
                return pivot;
            }
            var left = Flap("AbaEsquerda", -1f);
            var right = Flap("AbaDireita", 1f);
            var tape = Loc01Util.Group("FitaAvancando", root);
            tape.localPosition = new Vector3(0f, H + 0.014f, -D / 2f);
            tape.localRotation = Quaternion.Euler(0f, -90f, 0f); // o X dela corre para o fundo da caixa
            Loc01Util.Box("Fita", tape, new Vector3(D / 2f, 0f, 0f), new Vector3(D, 0.003f, 0.075f), m.Tape, false, false);

            var label = GameObject.CreatePrimitive(PrimitiveType.Quad);
            label.name = LabelName;
            Object.DestroyImmediate(label.GetComponent<Collider>());
            label.transform.SetParent(root, false);
            label.transform.localPosition = new Vector3(0f, H * 0.52f, -D / 2f - T / 2f - 0.002f);
            label.transform.localScale = new Vector3(0.42f, 0.21f, 1f);
            var paper = Loc01Materials.Plain("M_Loc01_EtiquetaCaixa", Color.white, 0.05f);
            paper.SetTexture("_BaseMap", Handwriting());
            label.GetComponent<MeshRenderer>().sharedMaterial = paper;

            var box = root.gameObject.AddComponent<TapedBox>();
            var so = new SerializedObject(box);
            so.FindProperty("flapLeft").objectReferenceValue = left;
            so.FindProperty("flapRight").objectReferenceValue = right;
            so.FindProperty("tape").objectReferenceValue = tape;
            so.ApplyModifiedPropertiesWithoutUndo();
            box.SetClosed(0f);
            box.SetTaped(0f);
            return root;
        }

        // Traços de caneta: cada letra é uma lista de linhas; x em unidades da letra, y: 0 = linha de base, 1 = altura da maiúscula
        // SUPOSIÇÃO: a "letra à mão" é desenhada em traços, sem fonte manuscrita no projeto
        static float Width(char c) => c == ' ' ? 0.35f : c == 'Q' ? 0.75f : c == 't' || c == 'r' ? 0.36f : 0.5f;

        static string[] Strokes(char c)
        {
            switch (c)
            {
                case 'Q': return new[] { "35,100 12,92 0,65 0,35 12,8 35,0 58,8 70,35 70,65 58,92 35,100", "45,28 75,-6" };
                case 'u': return new[] { "4,58 3,14 14,0 30,3 40,16", "42,58 41,8 49,0" };
                case 'a': return new[] { "40,48 22,58 6,46 2,22 12,3 28,4 40,20", "41,58 40,8 49,0" };
                case 'r': return new[] { "4,56 6,0", "6,36 16,54 32,56" };
                case 't': return new[] { "14,86 13,12 20,0 32,4", "0,56 32,60" };
                case 'o': return new[] { "22,58 6,46 2,26 10,6 24,0 38,10 42,32 36,52 22,58" };
                case 'd': return new[] { "40,48 24,58 8,46 2,24 12,4 28,3 41,20", "44,100 41,8 49,0" };
                case 'b': return new[] { "6,100 5,2", "5,36 20,56 34,54 43,34 38,10 22,0 6,8" };
                case 'e': return new[] { "4,28 40,32 36,52 20,58 6,44 3,22 12,4 28,0 42,10" };
                case 'ê': return new[] { "4,28 40,32 36,52 20,58 6,44 3,22 12,4 28,0 42,10", "10,72 22,86 34,72" };
                default: return new string[0];
            }
        }

        static Texture2D Handwriting()
        {
            const int w = 512, h = 256;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(LabelPath) == null)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(LabelPath));
                var pixels = new Color32[w * h];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(236, 228, 208, 255);
                void Dot(Vector2 p)
                {
                    for (int y = -4; y <= 4; y++)
                        for (int x = -4; x <= 4; x++)
                        {
                            int px = (int)p.x + x, py = (int)p.y + y;
                            if (x * x + y * y <= 17 && px >= 0 && py >= 0 && px < w && py < h) pixels[py * w + px] = new Color32(38, 34, 52, 255);
                        }
                }
                void Line(string text, float baseline, float size)
                {
                    float total = 0f;
                    foreach (var c in text) total += Width(c) + 0.1f;
                    float x = (w - total * size) / 2f;
                    int n = 0;
                    foreach (var c in text)
                    {
                        float wobble = Mathf.Sin(n++ * 2.3f) * size * 0.05f; // a mão não anda em linha reta
                        foreach (var stroke in Strokes(c))
                        {
                            Vector2? last = null;
                            foreach (var pair in stroke.Split(' '))
                            {
                                var xy = pair.Split(',');
                                var p = new Vector2(x + (int.Parse(xy[0]) + int.Parse(xy[1]) * 0.1f) / 100f * size, baseline + wobble + int.Parse(xy[1]) / 100f * size);
                                if (last.HasValue)
                                    for (float t = 0f; t <= 1f; t += 0.02f) Dot(Vector2.Lerp(last.Value, p, t));
                                last = p;
                            }
                        }
                        x += (Width(c) + 0.1f) * size;
                    }
                }
                Line("Quarto do", 142f, 82f);
                Line("bebê", 30f, 82f);
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.SetPixels32(pixels);
                System.IO.File.WriteAllBytes(LabelPath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(LabelPath);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(LabelPath);
        }
    }
}
