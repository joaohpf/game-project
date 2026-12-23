using System.Collections.Generic;
using System.IO;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Caminhada do Daniel nas diagonais de costas. Regressão da perna que afinava e se fundia ao andar com W+A (e W+D).</summary>
    public class Loc01WalkSheetTests
    {
        // Faixa de linhas da célula (contadas do topo) entre a barra da bermuda e o chinelo
        const int FirstShinLine = 89;
        const int LastShinLine = 92;
        const int ExtraGap = 3; // quanto o vão entre as pernas pode abrir além do desenho parado

        /// <summary>Pixels de uma folha, lidos por (pose, linha da folha, x, y a partir do topo da célula).</summary>
        static System.Func<int, int, int, int, Color32> Cells(string path)
        {
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(path));
            var px = tex.GetPixels32();
            int width = tex.width, height = tex.height;
            Object.DestroyImmediate(tex);
            return (pose, row, x, y) => px[(height - 1 - (row * 108 + y)) * width + pose * 64 + x];
        }

        static bool IsSkin(Color32 c) => c.a > 127 && c.r > 170 && c.r - c.g > 35;

        /// <summary>Trechos contínuos de pele de uma linha (um por perna), como (início, largura).</summary>
        static List<(int start, int width)> SkinRuns(System.Func<int, int, int, int, Color32> cells, int pose, int row, int line)
        {
            var runs = new List<(int start, int width)>();
            int start = -1;
            for (int x = 0; x <= 64; x++)
            {
                bool skin = x < 64 && IsSkin(cells(pose, row, x, line));
                if (skin && start < 0) start = x;
                if (!skin && start >= 0)
                {
                    runs.Add((start, x - start));
                    start = -1;
                }
            }
            return runs;
        }

        static int Gap(List<(int start, int width)> runs) => runs[1].start - (runs[0].start + runs[0].width);

        [TestCase(5, TestName = "WalkBackDiagonal_LegsKeepWidth_WPlusA")]
        [TestCase(3, TestName = "WalkBackDiagonal_LegsKeepWidth_WPlusD")]
        public void WalkBackDiagonal_LegsKeepWidth(int pose)
        {
            string sheet = Loc01DanielBuilder.SheetPath;
            var standing = Cells(sheet);
            var walking = Cells(Loc01SpriteCharacter.WalkSheetPathOf(sheet));

            // referência: a menor largura de cada perna e o maior vão no desenho parado
            int left = int.MaxValue, right = int.MaxValue, gap = 0;
            for (int line = FirstShinLine; line <= LastShinLine; line++)
            {
                var runs = SkinRuns(standing, pose, 0, line);
                Assert.AreEqual(2, runs.Count, $"parado, linha {line}: esperava duas pernas");
                left = Mathf.Min(left, runs[0].width);
                right = Mathf.Min(right, runs[1].width);
                gap = Mathf.Max(gap, Gap(runs));
            }

            for (int frame = 0; frame < 4; frame++)
                for (int line = FirstShinLine; line <= LastShinLine; line++)
                {
                    var runs = SkinRuns(walking, pose, frame, line);
                    string where = $"pose {pose} quadro {frame} linha {line}";
                    Assert.AreEqual(2, runs.Count, where + ": as pernas se fundiram ou sumiram");
                    Assert.GreaterOrEqual(runs[0].width, left - 1, where + ": perna esquerda afinou");
                    Assert.GreaterOrEqual(runs[1].width, right - 1, where + ": perna direita afinou");
                    Assert.LessOrEqual(Gap(runs), gap + ExtraGap, where + ": vão grande entre as pernas");
                }
        }
    }
}
