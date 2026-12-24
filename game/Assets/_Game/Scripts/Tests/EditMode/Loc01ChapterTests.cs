using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Yarn.Compiler;

namespace Game.Tests.EditMode
{
    /// <summary>Cenas 3, 4 e 5: fluxo, falas, rotas, lugares e a arte da Paty.</summary>
    public class Loc01ChapterTests : Loc01SceneFixture
    {
        static ChapterDirector Chapter => Object.FindObjectsByType<ChapterDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();

        [Test]
        public void fluxo_das_tres_cenas_na_ordem_e_e_fora_de_hora_nao_faz_nada()
        {
            var nodes = new List<string>();
            var f = new ChapterFlow(nodes.Add);
            foreach (ChapterTarget t in System.Enum.GetValues(typeof(ChapterTarget))) Assert.IsFalse(f.Interact(t), "Antes da cena 3: " + t);
            f.NotifyNearGroup();
            Assert.AreEqual(ChapterStep.YardTalk, f.Step);
            Assert.IsFalse(f.Interact(ChapterTarget.Freezer), "Durante a fala");
            f.NodeCompleted(ChapterNodes.Yard);
            Assert.AreEqual("buscar o gelo", f.Mission);
            Assert.AreEqual("[Shift] Correr  [E] Pegar", f.Hint);
            Assert.IsFalse(f.Interact(ChapterTarget.Cooler), "Sem gelo na mão");
            Assert.IsTrue(f.Interact(ChapterTarget.Freezer));
            Assert.IsFalse(f.Interact(ChapterTarget.Freezer), "Já pegou");
            Assert.IsTrue(f.Interact(ChapterTarget.Cooler));
            f.NodeCompleted(ChapterNodes.Ice);
            Assert.AreEqual("", f.Mission);
            Assert.IsFalse(f.Interact(ChapterTarget.Drawer), "A Bruna ainda não chegou lá em cima");
            Assert.AreEqual("", f.PromptFor(ChapterTarget.Drawer));
            f.NotifyBrunaArrived();
            Assert.AreEqual("[E] Abrir a gaveta", f.PromptFor(ChapterTarget.Drawer));
            Assert.IsTrue(f.Interact(ChapterTarget.Drawer));
            Assert.IsTrue(f.Interact(ChapterTarget.Drawer));
            Assert.AreEqual(ChapterStep.BoxView, f.Step);
            Assert.IsTrue(f.Interact(ChapterTarget.None));
            f.NodeCompleted(ChapterNodes.Bedroom);
            f.NotifyNearGroup();
            Assert.AreEqual(ChapterStep.GoDownstairs, f.Step, "Chegou antes dela: espera sem travar");
            Assert.IsFalse(f.MovementLocked);
            f.NotifyBrunaArrived();
            f.NotifyNearGroup();
            Assert.IsTrue(f.MovementLocked);
            f.NodeCompleted(ChapterNodes.Announce);
            Assert.AreEqual(ChapterStep.HoldBox, f.Step);
            f.Hold(true, 5f);
            Assert.AreEqual(0f, f.Progress, "O E que já vinha apertado não conta");
            f.Hold(false, 0.1f);
            f.Hold(true, ChapterFlow.HoldSeconds * 0.6f);
            Assert.AreEqual(0.6f, f.Progress, 0.001f);
            f.Hold(false, ChapterFlow.RewindSeconds * 0.3f);
            Assert.AreEqual(0.3f, f.Progress, 0.001f, "Soltou: a barra volta");
            f.Hold(false, 10f);
            Assert.AreEqual(0f, f.Progress);
            f.Hold(true, ChapterFlow.HoldSeconds * 1.01f);
            Assert.AreEqual(ChapterStep.RevealTalk, f.Step);
            f.NodeCompleted(ChapterNodes.Reveal);
            Assert.AreEqual(ChapterStep.Finished, f.Step);
            Assert.IsTrue(f.MovementLocked);
            CollectionAssert.AreEqual(new[] { ChapterNodes.Yard, ChapterNodes.Ice, ChapterNodes.Bedroom, ChapterNodes.Announce, ChapterNodes.Reveal }, nodes);
        }

        /// <summary>Regressão: o .yarn novo ficou fora do projeto compilado e os nós não existiam em jogo.</summary>
        [Test]
        public void nos_das_cenas_3_a_5_estao_no_projeto_do_jogo()
        {
            var project = AssetDatabase.LoadAssetAtPath<Yarn.Unity.YarnProject>(Loc01PrologueBuilder.YarnProjectPath);
            CollectionAssert.IsSubsetOf(new[] { ChapterNodes.Yard, ChapterNodes.Ice, ChapterNodes.Bedroom, ChapterNodes.Announce, ChapterNodes.Reveal },
                project.Program.Nodes.Keys.ToArray());
        }

        [Test]
        public void falas_das_cenas_3_a_5_iguais_ao_roteiro()
        {
            string Dir(string file) => Path.GetFullPath(Path.Combine(Application.dataPath, "_Game/Dialogue", file));
            var compiled = Compiler.Compile(CompilationJob.CreateFromFiles(Dir("Cap00/Cap00_Cenas345.yarn")));
            CollectionAssert.IsEmpty(compiled.Diagnostics.Where(d => d.Severity == Diagnostic.DiagnosticSeverity.Error).Select(d => d.Message));
            string[] Lines(string node) => compiled.StringTable.Values.Where(s => s.nodeName == node).OrderBy(s => s.lineNumber).Select(s => s.text).ToArray();

            CollectionAssert.AreEqual(new[]
            {
                "GUSTAVO: Olha ele! Achei que tinha ido morar na geladeira.", "PATY: Deixa o homem, Gu. Cê tá queimando a linguiça.",
                "GUSTAVO: Não tá queimada, tá selada.", "LÉO: Tá preta.",
                "GUSTAVO: O Léo trouxe pão de forma pro churrasco e quer opinar. Daniel, pega o gelo lá."
            }, Lines(ChapterNodes.Yard));
            CollectionAssert.AreEqual(new[]
            {
                "PATY: Só um golinho, Bruna, vai.", "BRUNA: Não posso. Antibiótico.", "PATY: Pra quê?", "BRUNA: ...Garganta.", "DANIEL: Dente.",
                "PATY: Garganta do dente?", "BRUNA: Amor, vem comigo lá em cima. Agora."
            }, Lines(ChapterNodes.Ice));
            CollectionAssert.AreEqual(new[]
            {
                "BRUNA: Tô com medo.", "DANIEL: De contar?", "BRUNA: De tudo. E se eu for péssima nisso?", "DANIEL: Aí somos dois. A criança que lute.",
                "BRUNA: Idiota. Promete que vai estar junto?", "DANIEL: Prometo. Atendo até no primeiro toque.",
                "BRUNA: Cê nunca atende no primeiro toque."
            }, Lines(ChapterNodes.Bedroom));
            CollectionAssert.AreEqual(new[] { "DANIEL: Gente, chega aqui. A gente precisa revelar uma coisa.", "GUSTAVO: Vocês vão me pedir dinheiro." },
                Lines(ChapterNodes.Announce));
            CollectionAssert.AreEqual(new[]
            {
                "GUSTAVO: É um termômetro?", "PATY: É um teste, sua anta!", "BRUNA: A gente tá grávido!", "GUSTAVO: Mentira. O Daniel vai ser pai?!",
                "LÉO: Coitada da criança.", "PATY: GUSTAVO, A CARNE!"
            }, Lines(ChapterNodes.Reveal));
        }

        static bool Free(Vector3 p) => !Physics.OverlapCapsule(p + Vector3.up * 0.62f, p + Vector3.up * 1.4f, 0.25f, ~0, QueryTriggerInteraction.Ignore)
            .Any(c => !(c is CharacterController) && c.GetComponent<SpriteWalker>() == null && c.name != Loc01DoorBuilder.LeafName);

        [Test]
        public void rotas_da_bruna_e_do_abraco_nao_atravessam_parede_nem_movel()
        {
            var chapter = Chapter;
            Physics.SyncTransforms();
            var routes = new List<(string name, Vector3[] points)> { ("Bruna", chapter.UpRoute) };
            var names = new[] { Loc01GuestsBuilder.PatyName, Loc01GustavoBuilder.GustavoName, Loc01GuestsBuilder.LeoName };
            for (int i = 0; i < names.Length; i++)
                routes.Add((names[i], new[] { Find(names[i]).position }.Concat(chapter.HugRoutes[i]).ToArray()));
            var blocked = new List<string>();
            foreach (var (name, points) in routes)
                for (int i = 0; i + 1 < points.Length; i++)
                {
                    var a = points[i];
                    var b = points[i + 1];
                    bool stair = Mathf.Abs(a.y - b.y) > 0.5f;
                    if (stair) // na escada: a rota segue a rampa
                    {
                        Assert.AreEqual(Loc01StairBuilder.CenterX, a.x, 0.001f);
                        Assert.AreEqual(Loc01StairBuilder.CenterX, b.x, 0.001f);
                        continue;
                    }
                    int n = Mathf.CeilToInt(Vector3.Distance(a, b) / 0.05f);
                    for (int k = 0; k <= n; k++)
                    {
                        var p = Vector3.Lerp(a, b, k / (float)n);
                        if (!Free(p)) { blocked.Add($"{name} {i}: {p}"); break; }
                    }
                }
            CollectionAssert.IsEmpty(blocked);
            Assert.Less(Vector3.Distance(chapter.UpRoute[0], Find(Loc01BrunaBuilder.BrunaName).position), 0.01f);
        }

        [Test]
        public void lugares_da_cena_livres_e_sem_sprites_empilhados()
        {
            var chapter = Chapter;
            Physics.SyncTransforms();
            foreach (var p in new[] { chapter.AnnounceSpot, Loc01ChapterBuilder.YardDanielStart, Loc01ChapterBuilder.BedroomDanielStart, Loc01GuestsBuilder.PatyPosition })
                Assert.IsTrue(Free(p) || Vector3.Distance(p, Loc01GuestsBuilder.PatyPosition) < 0.01f, p.ToString());
            var hug = chapter.HugRoutes.Select(r => r[r.Length - 1]).Concat(new[] { chapter.AnnounceSpot, chapter.GroupSpot }).ToArray();
            for (int i = 0; i < hug.Length; i++)
                for (int j = i + 1; j < hug.Length; j++)
                    Assert.Greater(Vector3.Distance(hug[i], hug[j]), 0.6f, $"{i} e {j} empilhados");
        }

        [Test]
        public void paty_montada_com_a_folha_provisoria()
        {
            var paty = Find(Loc01GuestsBuilder.PatyName);
            Assert.Less(Vector3.Distance(paty.position, Loc01GuestsBuilder.PatyPosition), 0.001f);
            var mat = paty.Find(Loc01SpriteCharacter.SpriteName).GetComponent<Renderer>().sharedMaterial;
            Assert.AreEqual(Loc01GuestsBuilder.PatySheetPath, AssetDatabase.GetAssetPath(mat.GetTexture("_BaseMap")));
            var so = new SerializedObject(paty.GetComponent<SheetAnimator>());
            Assert.AreEqual(Loc01SpriteCharacter.WalkSheetPathOf(Loc01GuestsBuilder.PatySheetPath), AssetDatabase.GetAssetPath(so.FindProperty("walkSheet").objectReferenceValue));
            Assert.AreEqual(Loc01GuestsBuilder.PatyPose, paty.GetComponent<SpriteWalker>().Pose);
        }

        [Test]
        public void gaveta_caixinha_gelo_e_fogo_comecam_guardados()
        {
            var box = Find(Loc01TestBoxBuilder.BoxName);
            var drawer = box.parent.GetComponent<SlidingDrawer>();
            Assert.IsNotNull(drawer, "A caixinha vai dentro da gaveta");
            Assert.Less(drawer.OpenOffset.z, -0.15f, "Abre para a frente");
            Assert.IsNotNull(box.Find(Loc01TestBoxBuilder.StickName));
            var front = drawer.GetComponent<Renderer>().bounds;
            foreach (var r in box.GetComponentsInChildren<Renderer>())
                Assert.IsTrue(r.bounds.min.x > front.min.x && r.bounds.max.x < front.max.x, r.name + " mais larga que a gaveta");
            Assert.IsFalse(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Single(t => t.name == Loc01ChapterBuilder.FireName).gameObject.activeSelf);
            Assert.AreEqual("MISSÃO: buscar o gelo", HudTextView.Mission(ChapterFlow.IceMission));
            Assert.AreEqual("MISSÃO: pintar o quarto (0/3 paredes)", HudTextView.Mission("pintar o quarto", 0, 3, "paredes"));
        }
    }
}
