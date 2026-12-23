using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Balanço parado (Daniel, Bruna, Gustavo) e caminhada da Bruna. Regressões personagem-parado-congelado e bruna-desliza-sem-andar.</summary>
    public class Loc01CharacterAnimationTests : Loc01SceneFixture
    {
        static readonly (string label, string sheet)[] Characters =
        {
            (Loc01DanielBuilder.DanielName, Loc01DanielBuilder.SheetPath),
            (Loc01BrunaBuilder.BrunaName, Loc01BrunaBuilder.SheetPath),
            (Loc01GustavoBuilder.GustavoName, Loc01GustavoBuilder.SheetPath),
        };

        static MaterialPropertyBlock BlockOf(string label)
        {
            var bloco = new MaterialPropertyBlock();
            Find(label).Find(Loc01SpriteCharacter.SpriteName).GetComponent<Renderer>().GetPropertyBlock(bloco);
            return bloco;
        }

        static string SheetOf(string label) => BlockOf(label).GetTexture("_BaseMap").name;
        static Vector4 CropOf(string label) => BlockOf(label).GetVector("_BaseMap_ST");

        /// <summary>Um quadro de jogo sem Play: o mesmo que o Update de cada personagem faz parado.</summary>
        static void Step(string label, float dt)
        {
            var daniel = Find(label).GetComponent<DanielController>();
            if (daniel != null) daniel.Animate(0f, false, daniel.CurrentPose, dt);
            else Find(label).GetComponent<SpriteWalker>().Step(dt);
        }

        [Test]
        public void personagem_parado_congelado_os_tres_balancam_sem_sair_do_lugar()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).GetComponent<DanielController>();
            daniel.InputLocked = true; // o balanço continua nas falas
            try
            {
                var firstFrames = new List<int>();
                foreach (var (label, _) in Characters)
                {
                    var raiz = Find(label);
                    var sprite = raiz.Find(Loc01SpriteCharacter.SpriteName);
                    Vector3 pos = raiz.position, local = sprite.localPosition;
                    var anim = raiz.GetComponent<SheetAnimator>();
                    Step(label, 0f);
                    firstFrames.Add(anim.Frame);
                    var crops = new HashSet<float>();
                    for (int i = 0; i < 12; i++)
                    {
                        Step(label, 0.1f);
                        Assert.IsFalse(anim.IsWalking, label);
                        StringAssert.EndsWith("_Parado", SheetOf(label));
                        crops.Add(CropOf(label).w);
                    }
                    Assert.AreEqual(4, crops.Count, label + ": parado tem que passar pelos 4 quadros");
                    Assert.AreEqual(pos, raiz.position, label);
                    Assert.AreEqual(local, sprite.localPosition, label);
                }
                Assert.AreEqual(3, firstFrames.Distinct().Count(), "Cada um começa num quadro diferente");
            }
            finally { daniel.InputLocked = false; }
        }

        [Test]
        public void personagem_parado_congelado_ritmo_vem_de_um_asset_so()
        {
            var breathing = AssetDatabase.LoadAssetAtPath<IdleBreathing>(Loc01SpriteCharacter.BreathingPath);
            Assert.IsNotNull(breathing);
            foreach (var (label, _) in Characters)
                Assert.AreSame(breathing, new SerializedObject(Find(label).GetComponent<SheetAnimator>()).FindProperty("breathing").objectReferenceValue, label);
        }

        [Test]
        public void personagem_parado_congelado_pes_fixos_nas_folhas()
        {
            foreach (var (label, sheet) in Characters)
            {
                var tex = new Texture2D(2, 2);
                tex.LoadImage(File.ReadAllBytes(Loc01SpriteCharacter.IdleSheetPath(sheet)));
                Assert.AreEqual(512, tex.width); Assert.AreEqual(432, tex.height);
                var px = tex.GetPixels32();
                for (int pose = 0; pose < 8; pose++)
                {
                    var bases = Enumerable.Range(0, 4).Select(row =>
                    {
                        int y0 = (3 - row) * 108;
                        for (int y = 0; y < 108; y++)
                            for (int x = 0; x < 64; x++)
                                if (px[(y0 + y) * 512 + pose * 64 + x].a > 127) return y;
                        return -1;
                    }).ToArray();
                    Assert.AreEqual(1, bases.Distinct().Count(), label + " pose " + pose + ": os pés mudam de altura");
                }
                Object.DestroyImmediate(tex);
            }
        }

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

        static bool Same(Color32 a, Color32 b) => (a.a == 0 && b.a == 0) || (a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a);

        /// <summary>A parte de cima do desenho parado original tem de aparecer inteira na folha, só deslocada: braço solto rasga a camisa.</summary>
        static void AssertTorsoIntact(string original, string sheet, int[] shifts, int lastLine, string who)
        {
            var source = Cells(original);
            var frames = Cells(sheet);
            for (int pose = 0; pose < 8; pose++)
                for (int frame = 0; frame < 4; frame++)
                {
                    int shift = shifts[frame], wrong = 0;
                    for (int line = Mathf.Max(0, -shift); line <= lastLine; line++)
                        for (int x = 0; x < 64; x++)
                            if (!Same(source(pose, 0, x, line), frames(pose, frame, x, line + shift))) wrong++;
                    Assert.AreEqual(0, wrong, $"{who} pose {pose} quadro {frame}: {wrong} pixels diferentes");
                }
        }

        [Test]
        public void braco_rasga_camisa_parado()
        {
            foreach (var (label, sheet) in Characters)
                AssertTorsoIntact(sheet, Loc01SpriteCharacter.IdleSheetPath(sheet), new[] { 0, 1, 2, 1 }, 81, label); // desce
        }

        [Test]
        public void braco_rasga_camisa_andando()
        {
            foreach (var (label, sheet) in Characters.Where(p => p.label != Loc01BrunaBuilder.BrunaName))
                AssertTorsoIntact(sheet, Loc01SpriteCharacter.WalkSheetPathOf(sheet), new[] { 0, -1, 0, -1 }, 77, label); // sobe
        }

        [Test]
        public void bruna_desliza_sem_andar_troca_quadros_e_volta_a_parar()
        {
            string label = Loc01BrunaBuilder.BrunaName;
            var bruna = Find(label);
            var walker = bruna.GetComponent<SpriteWalker>();
            var sprite = bruna.Find(Loc01SpriteCharacter.SpriteName);
            Vector3 inicio = bruna.position, local = sprite.localPosition;
            try
            {
                walker.WalkTo(inicio + Vector3.right * 2f);
                var crops = new HashSet<float>();
                for (int i = 0; i < 6; i++)
                {
                    walker.Step(0.1f);
                    Assert.AreEqual("SPR_Bruna_Casa_Andar", SheetOf(label));
                    Assert.AreEqual(local, sprite.localPosition, "Sem balançada vertical");
                    crops.Add(CropOf(label).w);
                }
                Assert.GreaterOrEqual(crops.Count, 3, "Andando tem que trocar de quadro");
                walker.Step(5f);
                Assert.IsFalse(walker.IsWalking);
                Assert.AreEqual("SPR_Bruna_Casa_Parado", SheetOf(label));
            }
            finally
            {
                walker.Teleport(inicio);
                walker.SetPose(Loc01BrunaBuilder.Pose);
            }
        }
    }
}
