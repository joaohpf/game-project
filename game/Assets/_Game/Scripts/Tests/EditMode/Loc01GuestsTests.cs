using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Characters;
using Game.Dialogue;
using Game.Editor;
using Game.Prologue;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Yarn.Compiler;

namespace Game.Tests.EditMode
{
    /// <summary>Léo e Bela no churrasco, e a conversa opcional com a Bela.</summary>
    public class Loc01GuestsTests : Loc01SceneFixture
    {
        class PressE : IPrologueInput
        {
            public bool InteractPressed { get; set; }
            public bool InteractHeld => false;
            public bool AdvanceKeyPressed => false;
            public Vector2 Move => default;
            public bool ExaminePressed => false;
            public bool AdvancePressed => false;
            public int ChoicePressed => 0;
            public bool PointerHeld => false;
            public Vector2 PointerDelta => Vector2.zero;
            public bool ClickPressed => false;
            public Vector2 PointerPosition => Vector2.zero;
        }

        static Transform Daniel => Find(Loc01DanielBuilder.DanielName);

        [Test]
        public void leo_e_bela_montados_com_folha_balanco_e_colisor()
        {
            var frames = new Dictionary<string, int>();
            foreach (var (name, sheet, pos, pose, radius, height) in new[]
            {
                (Loc01GuestsBuilder.LeoName, Loc01GuestsBuilder.LeoSheetPath, Loc01GuestsBuilder.LeoPosition, Loc01GuestsBuilder.LeoPose, 0.3f, 1.7f),
                (Loc01GuestsBuilder.BelaName, Loc01GuestsBuilder.BelaSheetPath, Loc01GuestsBuilder.BelaPosition, Loc01GuestsBuilder.BelaPose,
                    Loc01GuestsBuilder.BelaRadius, Loc01GuestsBuilder.BelaHeight)
            })
            {
                var t = Find(name);
                Assert.Less(Vector3.Distance(t.position, pos), 0.001f, name);
                var mat = t.Find(Loc01SpriteCharacter.SpriteName).GetComponent<Renderer>().sharedMaterial;
                Assert.AreEqual(sheet, AssetDatabase.GetAssetPath(mat.GetTexture("_BaseMap")), name);
                var capsule = t.GetComponent<CapsuleCollider>();
                Assert.AreEqual(radius, capsule.radius, 0.001f, name);
                Assert.AreEqual(height, capsule.height, 0.001f, name);
                Assert.AreEqual(height / 2f, capsule.center.y, 0.001f, name);
                Assert.AreEqual(pose, t.GetComponent<SpriteWalker>().Pose, name);
                var so = new SerializedObject(t.GetComponent<SheetAnimator>());
                Assert.AreEqual(Loc01SpriteCharacter.IdleSheetPath(sheet), AssetDatabase.GetAssetPath(so.FindProperty("idleSheet").objectReferenceValue), name);
                Assert.AreEqual(Loc01SpriteCharacter.WalkSheetPathOf(sheet), AssetDatabase.GetAssetPath(so.FindProperty("walkSheet").objectReferenceValue), name);
                frames[name] = so.FindProperty("startFrame").intValue;
            }
            var shadow = Find(Loc01GuestsBuilder.BelaName).Find("Sombra").localScale;
            Assert.Less(shadow.y, 0.5f, "Sombra de cachorra, não de pessoa");
            foreach (var other in new[] { Loc01DanielBuilder.DanielName, Loc01BrunaBuilder.BrunaName, Loc01GustavoBuilder.GustavoName })
                Assert.AreNotEqual(new SerializedObject(Find(other).GetComponent<SheetAnimator>()).FindProperty("startFrame").intValue,
                    frames[Loc01GuestsBuilder.LeoName], "Léo respira junto com " + other);
        }

        [Test]
        public void bela_vira_para_o_daniel_e_volta()
        {
            var bela = Find(Loc01GuestsBuilder.BelaName);
            var face = bela.GetComponent<FaceVisitor>();
            var walker = bela.GetComponent<SpriteWalker>();
            var daniel = Daniel;
            var home = daniel.position;
            try
            {
                face.Visitor = daniel;
                CameraGroundAxes.Get(out _, out var right);
                daniel.position = bela.position - right;
                face.Tick();
                Assert.AreEqual(FaceVisitor.LeftPose, walker.Pose);
                daniel.position = bela.position + right;
                face.Tick();
                Assert.AreEqual(FaceVisitor.RightPose, walker.Pose);
                daniel.position = bela.position - right;
                face.Tick();
                daniel.position = bela.position - right * 4f;
                face.Tick();
                Assert.AreEqual(Loc01GuestsBuilder.BelaPose, walker.Pose, "Longe: volta à pose dela");
            }
            finally { daniel.position = home; walker.SetPose(Loc01GuestsBuilder.BelaPose); }
        }

        /// <summary>Roda 'body' com o Daniel solto pela cena, a Bela com entrada falsa e sem DialogueRunner.</summary>
        static void WithBela(System.Action<TalkInteraction, Transform, PressE, List<string>> body)
        {
            var talk = Find(Loc01GuestsBuilder.BelaName).GetComponent<TalkInteraction>();
            var daniel = Daniel;
            var home = daniel.position;
            var input = new PressE();
            var said = new List<string>();
            try
            {
                TalkInteraction.Suppressed = false;
                talk.enabled = false;
                talk.enabled = true; // conversa do começo, sem carência de outro teste
                talk.Player = daniel;
                talk.Input = input;
                talk.IsTalking = () => false;
                talk.Say = said.Add;
                body(talk, daniel, input, said);
            }
            finally
            {
                daniel.position = home;
                talk.Input = null; talk.IsTalking = null; talk.Say = null;
                TalkInteraction.Suppressed = false;
            }
        }

        [Test]
        public void aviso_da_bela_so_aparece_perto_e_no_terreo() => WithBela((talk, daniel, input, said) =>
        {
            var bela = talk.transform.position;
            daniel.position = bela + Vector3.left * 1.2f;
            Assert.AreEqual(Loc01GuestsBuilder.BelaPrompt, TalkInteraction.CurrentPrompt);
            daniel.position = bela + Vector3.left * 1.5f;
            Assert.AreEqual("", TalkInteraction.CurrentPrompt);
            input.InteractPressed = true;
            talk.Tick();
            daniel.position = bela + Vector3.up * Loc01Util.UpperFloorY;
            Assert.AreEqual("", TalkInteraction.CurrentPrompt, "No 2º andar não");
            talk.Tick();
            Assert.IsEmpty(said);
        });

        [Test]
        public void bela_nao_abre_durante_outra_fala_close_ou_aviso() => WithBela((talk, daniel, input, said) =>
        {
            daniel.position = talk.transform.position + Vector3.left;
            input.InteractPressed = true;
            TalkInteraction.Suppressed = true; // close, fala ou aviso do prólogo/porta
            talk.Tick();
            Assert.AreEqual("", TalkInteraction.CurrentPrompt);
            TalkInteraction.Suppressed = false;
            bool talking = true;
            talk.IsTalking = () => talking;
            talk.Tick();
            Assert.AreEqual("", TalkInteraction.CurrentPrompt);
            talking = false;
            talk.Tick(); // o mesmo E que fechou a fala não reabre
            Assert.IsEmpty(said);
        });

        /// <summary>Regressão: a câmera continuava "em conversa com a Bela" em qualquer fala seguinte.</summary>
        [Test]
        public void partner_bela_nao_fica_para_a_fala_seguinte() => WithBela((talk, daniel, input, said) =>
        {
            bool talking = false;
            talk.IsTalking = () => talking;
            talk.Say = _ => talking = true;
            daniel.position = talk.transform.position + Vector3.left;
            input.InteractPressed = true;
            talk.Tick();
            Assert.AreSame(talk.transform, TalkInteraction.Partner);
            input.InteractPressed = false;
            talking = false;
            talk.Tick();
            talking = true; // outra fala, de outra pessoa
            Assert.IsNull(TalkInteraction.Partner);
        });

        /// <summary>Regressão: entre a Bela e o Gustavo sobravam 0,604 m e o Daniel precisa de 0,64 m.</summary>
        [Test]
        public void daniel_passa_entre_a_bela_e_quem_esta_no_quintal()
        {
            var bela = Find(Loc01GuestsBuilder.BelaName).GetComponent<CapsuleCollider>();
            float daniel = 2f * Daniel.GetComponent<CharacterController>().radius;
            foreach (var name in new[] { Loc01GustavoBuilder.GustavoName, Loc01BrunaBuilder.BrunaName, Loc01GuestsBuilder.LeoName, Loc01GuestsBuilder.PatyName })
            {
                var other = Find(name).GetComponent<CapsuleCollider>();
                var d = other.transform.position - bela.transform.position;
                d.y = 0f;
                Assert.Greater(d.magnitude - bela.radius - other.radius, daniel + 0.15f, name);
            }
        }

        /// <summary>Regressão: entre a Paty e a Bruna sobravam 0,55 m e o Daniel não passava.</summary>
        [Test]
        public void daniel_passa_entre_a_paty_e_a_bruna()
        {
            var paty = Find(Loc01GuestsBuilder.PatyName).GetComponent<CapsuleCollider>();
            var bruna = Find(Loc01BrunaBuilder.BrunaName).GetComponent<CapsuleCollider>();
            var d = bruna.transform.position - paty.transform.position;
            d.y = 0f;
            Assert.GreaterOrEqual(d.magnitude - paty.radius - bruna.radius, 0.7f);
        }

        [Test]
        public void falas_da_bela_saem_na_ordem_e_recomecam() => WithBela((talk, daniel, input, said) =>
        {
            daniel.position = talk.transform.position + Vector3.left;
            input.InteractPressed = true;
            for (int i = 0; i < 4; i++) talk.Tick();
            var n = Loc01GuestsBuilder.BelaNodes;
            CollectionAssert.AreEqual(new[] { n[0], n[1], n[2], n[0] }, said);

            var compiled = Compiler.Compile(CompilationJob.CreateFromFiles(Path.GetFullPath(Path.Combine(Application.dataPath, "_Game/Dialogue/Cap00/Cap00_Bela.yarn"))));
            CollectionAssert.AreEqual(new[]
            {
                "DANIEL: Oi, Belinha. Cê já comeu, que eu vi.",
                "DANIEL: Você já comeu muito, não vai comer mais não.",
                "DANIEL: Quem é a gordinha mais linda dessa casa?"
            }, n.Select(node => compiled.StringTable.Values.Single(s => s.nodeName == node).text).ToArray());
        });
    }
}
