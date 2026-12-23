using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Game.Story;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Yarn;
using Yarn.Compiler;
using Yarn.Unity;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Diálogo do prólogo no Yarn Spinner: os .yarn compilam, o projeto importa, a escolha grava a flag certa pelo StoryVariableStorage
    /// e só a opção 3 tem a fala extra. Roda o Yarn.Dialogue de verdade (sem Play) com um responder de teste.
    /// </summary>
    public class Loc01PrologueYarnTests
    {
        const string Dir = "Assets/_Game/Dialogue";
        const string ProjectPath = Dir + "/WhileISleep.yarnproject";
        static string Full(string rel) => Path.GetFullPath(Path.Combine(Application.dataPath, "..", rel));

        CompilationResult Compiled;

        [OneTimeSetUp]
        public void CompileYarn() => Compiled = Compiler.Compile(CompilationJob.CreateFromFiles(Full(Dir + "/Flags.yarn"), Full(Dir + "/Cap00/Cap00_Prologo.yarn")));

        /// <summary>Responder de teste: guarda falas (texto cru do Yarn), comandos e escolhe a opção pedida.</summary>
        class Recorder : IDialogueResponder
        {
            readonly CompilationResult Compiled;
            public Recorder(CompilationResult compiled) { Compiled = compiled; }
            public readonly List<string> Lines = new List<string>();
            public readonly List<string> Commands = new List<string>();
            public readonly List<string> OptionTexts = new List<string>();
            public int Choose = -1;

            public ValueTask HandleLine(Line line, CancellationToken token)
            {
                Lines.Add(Compiled.StringTable[line.ID].text);
                return default;
            }

            public ValueTask<int> HandleOptions(OptionSet options, CancellationToken token)
            {
                foreach (var o in options.Options) OptionTexts.Add(Compiled.StringTable[o.Line.ID].text);
                return new ValueTask<int>(options.Options[Choose].ID);
            }

            public ValueTask HandleCommand(Command command, CancellationToken token) { Commands.Add(command.Text); return default; }
            public ValueTask HandleNodeStart(string node, CancellationToken token) => default;
            public ValueTask HandleNodeComplete(string node, CancellationToken token) => default;
            public ValueTask HandleDialogueComplete() => default;
            public ValueTask PrepareForLines(List<string> lineIDs, CancellationToken token) => default;
            public bool CanCallFunction(string functionName) => false;
            public ValueTask<IConvertible> InvokeFunction(string functionName, IConvertible[] parameters, CancellationToken token) => throw new NotSupportedException();
        }

        (Recorder rec, StoryState state) Run(string node, int choose = -1)
        {
            var go = new GameObject("TesteArmazenamento");
            try
            {
                var storage = go.AddComponent<StoryVariableStorage>();
                var state = new StoryState();
                storage.State = state;
                storage.Program = Compiled.Program;
                var rec = new Recorder(Compiled) { Choose = choose };
                var dialogue = new Yarn.Dialogue(storage) { Responder = rec, Program = Compiled.Program };
                dialogue.SetNode(node, CancellationToken.None).AsTask().GetAwaiter().GetResult();
                dialogue.Start(CancellationToken.None).AsTask().GetAwaiter().GetResult();
                return (rec, state);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        [Test]
        public void YarnFiles_CompileWithoutErrors()
        {
            Assert.IsFalse(Compiled.ContainsErrors, string.Join("\n", Compiled.Diagnostics.Select(d => d.ToString())));
            foreach (var node in new[] { "Cap00_Cena01_Cozinha", "Cap00_Cena01_Geladeira", "Cap00_Cena02_Distintivo", "Cap00_Cena02_Celular", "Cap00_Cena02_FotoDescricao", "Cap00_Cena02_Foto", "Cap00_Cena02_Bruna", "Flags" })
                Assert.IsTrue(Compiled.Program.Nodes.ContainsKey(node), "Nó faltando: " + node);
        }

        [Test]
        public void YarnProject_ImportsAsAssetWithProgram()
        {
            var project = AssetDatabase.LoadAssetAtPath<YarnProject>(ProjectPath);
            Assert.IsNotNull(project, "O .yarnproject não importou como YarnProject");
            Assert.IsNotNull(project.Program, "O Yarn Project não tem programa (erro nos .yarn?)");
            Assert.IsTrue(project.Program.Nodes.ContainsKey("Cap00_Cena02_Bruna"));
        }

        [Test]
        public void FlagIsDeclaredAsNumber_WithSameNameAsCSharp()
        {
            Assert.IsTrue(Compiled.Program.InitialValues.ContainsKey("$cap00_bruna_resposta"));
            Assert.AreEqual(Operand.ValueOneofCase.FloatValue, Compiled.Program.InitialValues["$cap00_bruna_resposta"].ValueCase);
        }

        [Test]
        public void KitchenAndFridge_UseScriptTextAndCommands()
        {
            var (kitchen, _) = Run("Cap00_Cena01_Cozinha");
            Assert.IsTrue(kitchen.Lines[0].StartsWith("Santa Aurora, tarde de sol."));
            StringAssert.StartsWith("GUSTAVO: Ô Daniel! Foi buscar a cerveja ou foi fabricar?", kitchen.Lines[1]);
            Assert.AreEqual("DANIEL: Tô indo, cara, calma!", kitchen.Lines[2]);

            var (fridge, _) = Run("Cap00_Cena01_Geladeira");
            CollectionAssert.AreEqual(new[] { "abrir_geladeira" }, fridge.Commands);
            StringAssert.Contains("Vinagrete, maionese, mais vinagrete... Quem traz três vinagretes?", fridge.Lines.Single());
        }

        [Test]
        public void ExamineNodes_HaveTheScriptLinesAndCloseTheView()
        {
            var (badge, _) = Run("Cap00_Cena02_Distintivo");
            StringAssert.Contains("Hoje não.", badge.Lines.Single());
            CollectionAssert.AreEqual(new[] { "fechar_exame" }, badge.Commands);
            var (phone, _) = Run("Cap00_Cena02_Celular");
            StringAssert.Contains("Três ligações da delegacia. Hoje não também.", phone.Lines.Single());
            var (photo, _) = Run("Cap00_Cena02_Foto");
            CollectionAssert.AreEqual(new[] { "tranco_pulso", "fechar_foto" }, photo.Commands);
            Assert.AreEqual(3, photo.Lines.Count);
            StringAssert.Contains("Caralho, que dor!", photo.Lines[2]);
        }

        [TestCase(0, 1)]
        [TestCase(1, 2)]
        [TestCase(2, 3)]
        public void BrunaChoice_WritesTheRightFlagViaVariableStorage(int option, int flag)
        {
            var (rec, state) = Run("Cap00_Cena02_Bruna", option);
            Assert.AreEqual(flag, state.GetInt("cap00_bruna_resposta"));
            Assert.AreEqual(3, rec.OptionTexts.Count);
            StringAssert.Contains("Desculpa, amor, é que tá doendo muito.", rec.OptionTexts[0]);
            StringAssert.Contains("Abraçar.", rec.OptionTexts[1]);
            StringAssert.Contains("Nem te vi aí. Desculpa, tá?", rec.OptionTexts[2]);
            Assert.AreEqual("bruna_aparece", rec.Commands.First());
            Assert.AreEqual("bruna_volta", rec.Commands.Last());
            Assert.AreEqual(option == 1, rec.Commands.Contains("abracar"), "O abraço só acontece na opção 2");
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(2, true)]
        public void ExtraLine_OnlyOnOption3(int option, bool expected)
        {
            var (rec, _) = Run("Cap00_Cena02_Bruna", option);
            const string extra = "Quer dizer, tava, até agora.";
            Assert.AreEqual(expected, rec.Lines.Any(l => l.Contains(extra)));
            int idx = rec.Lines.FindIndex(l => l.Contains("Cê tá rindo sozinho desde quinta."));
            Assert.GreaterOrEqual(idx, 0);
            if (expected) StringAssert.Contains(extra, rec.Lines[idx + 1], "A fala extra vem logo depois de 'rindo sozinho desde quinta'");
            StringAssert.Contains("Cê não contou, né?", rec.Lines.First(l => l.Contains("Cê não contou")));
            StringAssert.Contains("Falei que é antibiótico. Vai lá, depois da carne a gente conta.", rec.Lines.Last());
        }

        [Test]
        public void OptionBranches_HaveTheScriptLines()
        {
            var (o1, _) = Run("Cap00_Cena02_Bruna", 0);
            Assert.IsTrue(o1.Lines.Any(l => l.Contains("Deixa eu ver... Prometeu ir no médico em março.")));
            Assert.IsTrue(o1.Lines.Any(l => l.Contains("Não falei março de que ano.")));
            var (o2, _) = Run("Cap00_Cena02_Bruna", 1);
            Assert.IsTrue(o2.Lines.Any(l => l.Contains("Abraço não resolve boca suja.")));
            Assert.IsTrue(o2.Lines.Any(l => l.Contains("Um pouquinho.")));
            var (o3, _) = Run("Cap00_Cena02_Bruna", 2);
            Assert.IsTrue(o3.Lines.Any(l => l.Contains("O pulso não fala, Daniel.")));
            Assert.IsTrue(o3.Lines.Any(l => l.StartsWith("Silêncio. Ela cruza os braços.")));
            Assert.IsTrue(o3.Lines.Any(l => l.Contains("Vai lavar louça a semana toda.")));
        }

        [Test]
        public void StoryVariableStorage_ReadsAndWritesTheStoryState()
        {
            var go = new GameObject("TesteArmazenamento");
            try
            {
                var storage = go.AddComponent<StoryVariableStorage>();
                var state = new StoryState();
                storage.State = state;
                storage.Program = Compiled.Program;
                var changed = new List<string>();
                state.FlagChanged += (n, v) => changed.Add(n + "=" + v);
                Assert.IsTrue(storage.TryGetValue<float>("$cap00_bruna_resposta", out var initial));
                Assert.AreEqual(0f, initial, "Sem gravar, vale o valor inicial declarado no Flags.yarn");
                storage.SetValue("$cap00_bruna_resposta", 2f);
                Assert.AreEqual(2, state.GetInt("cap00_bruna_resposta"));
                Assert.IsTrue(storage.TryGetValue<float>("$cap00_bruna_resposta", out var now));
                Assert.AreEqual(2f, now);
                CollectionAssert.AreEqual(new[] { "cap00_bruna_resposta=2" }, changed);
                state.SetInt("cap00_bruna_resposta", 3); // gravar pelo C# também vale no Yarn: uma fonte só
                Assert.IsTrue(storage.TryGetValue<float>("$cap00_bruna_resposta", out var fromCs));
                Assert.AreEqual(3f, fromCs);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
    }
}
