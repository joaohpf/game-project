using System.Linq;
using Game.Editor;
using Game.Prologue;
using Game.Props;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Distintivo, Celular e Foto juntos na mesa: aviso com nome, destaque do selecionado e setinha. Regressão objeto-selecionado-nao-se-distingue.</summary>
    public class Loc01SelecaoMesaTests : Loc01SceneFixture
    {
        static readonly (string nome, PrologueTarget tipo, string aviso)[] Mesa =
        {
            ("Distintivo", PrologueTarget.Badge, "[F] Examinar distintivo"),
            ("Celular", PrologueTarget.Phone, "[F] Examinar celular"),
            ("FotoMexico2023", PrologueTarget.Photo, "[F] Examinar foto"),
        };

        static PrologueDirector Diretor => Find(Loc01PrologueBuilder.DirectorName).GetComponent<PrologueDirector>();
        static SetaSelecao Seta => (SetaSelecao)new SerializedObject(Diretor).FindProperty("seta").objectReferenceValue;

        static PrologueFlow NaSala()
        {
            var flow = new PrologueFlow(_ => { });
            flow.Begin();
            flow.NodeCompleted(PrologueNodes.Kitchen);
            flow.NotifyMoved();
            flow.Interact(PrologueTarget.Fridge);
            flow.NodeCompleted(PrologueNodes.Fridge);
            flow.Interact(PrologueTarget.Fridge);
            flow.NotifyEnteredLiving();
            return flow;
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_aviso_diz_o_nome()
        {
            var flow = NaSala();
            foreach (var (_, tipo, aviso) in Mesa)
            {
                Assert.AreEqual(aviso, flow.PromptFor(tipo));
                Assert.AreEqual(tipo, flow.SelecionadoNaMesa(tipo));
            }
            Assert.AreEqual("[F] Examinar bilhetes", flow.NotesPromptFor(PrologueTarget.Fridge));
            Assert.AreEqual(PrologueTarget.None, flow.SelecionadoNaMesa(PrologueTarget.Fridge));
            Assert.AreEqual(PrologueTarget.None, flow.SelecionadoNaMesa(PrologueTarget.None));

            flow.Examine(PrologueTarget.Badge); // close com fala: nada selecionado
            Assert.AreEqual(PrologueTarget.None, flow.SelecionadoNaMesa(PrologueTarget.Badge));
        }

        /// <summary>Emissão (vermelho) e alfa da aura aplicados agora, no mesmo instante do pulso.</summary>
        static (float emissao, float aura) Brilho(string nome)
        {
            var glow = Find(nome).GetComponent<PulseGlow>();
            glow.Tick(0f);
            var bloco = new MaterialPropertyBlock();
            glow.GetComponentsInChildren<Renderer>().First(r => r.GetComponent<GlowIgnore>() == null).GetPropertyBlock(bloco);
            float emissao = bloco.GetColor("_EmissionColor").r;
            glow.Aura.GetComponent<Renderer>().GetPropertyBlock(bloco);
            return (emissao, bloco.GetColor("_Color").a);
        }

        static void Avancar(float dt)
        {
            foreach (var (nome, _, _) in Mesa) Find(nome).GetComponent<PulseGlow>().AvancarDestaque(dt);
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_outros_brilham_menos()
        {
            foreach (var (nome, _, _) in Mesa) Find(nome).GetComponent<PulseGlow>().SetOn(true);
            Diretor.Destacar(PrologueTarget.None);
            Avancar(1f);
            var cheio = Mesa.Select(m => Brilho(m.nome)).ToArray();
            try
            {
                foreach (var (_, escolhido, _) in Mesa)
                {
                    Diretor.Destacar(escolhido);
                    Avancar(1f);
                    for (int i = 0; i < Mesa.Length; i++)
                    {
                        float fator = Mesa[i].tipo == escolhido ? 1f : PulseGlow.DestaqueReduzido;
                        var b = Brilho(Mesa[i].nome);
                        Assert.AreEqual(cheio[i].emissao * fator, b.emissao, 0.001f, Mesa[i].nome + " emissão");
                        Assert.AreEqual(cheio[i].aura * fator, b.aura, 0.001f, Mesa[i].nome + " aura");
                    }
                }

                Diretor.Destacar(PrologueTarget.None);
                Avancar(PulseGlow.TempoTransicao / 2f); // transição suave: no meio do caminho
                Assert.Less(Brilho("Distintivo").emissao, cheio[0].emissao);
                Assert.Greater(Brilho("Distintivo").emissao, cheio[0].emissao * PulseGlow.DestaqueReduzido);
                Avancar(1f);
                for (int i = 0; i < Mesa.Length; i++) Assert.AreEqual(cheio[i].emissao, Brilho(Mesa[i].nome).emissao, 0.001f);
            }
            finally
            {
                Diretor.Destacar(PrologueTarget.None);
                Avancar(1f);
            }
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_setinha_em_cima_dele()
        {
            var seta = Seta;
            Assert.IsNotNull(seta, "PrologueDirector sem 'seta'");
            Assert.AreEqual(1, Object.FindObjectsByType<SetaSelecao>(FindObjectsInactive.Include).Length);
            Assert.IsFalse(seta.Visivel, "Começa escondida");
            Assert.IsNull(seta.GetComponent<Collider>());
            Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, seta.GetComponent<Renderer>().shadowCastingMode);
            Assert.AreEqual("Game/SetaSelecao", seta.GetComponent<Renderer>().sharedMaterial.shader.name);
            try
            {
                foreach (var (nome, tipo, _) in Mesa)
                {
                    var objeto = Find(nome);
                    Diretor.Destacar(tipo);
                    Assert.IsTrue(seta.Visivel, nome);
                    Assert.AreSame(objeto, seta.Alvo);
                    seta.Tick(Mathf.PI * 1.5f / 4f); // ponto mais baixo do sobe-e-desce
                    var limites = objeto.GetComponentsInChildren<Renderer>().Where(r => r.GetComponent<GlowIgnore>() == null)
                        .Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });
                    Assert.Greater(seta.transform.position.y, limites.max.y, nome + ": acima do objeto");
                    Assert.AreEqual(limites.center.x, seta.transform.position.x, 0.001f, nome);
                    Assert.AreEqual(limites.center.z, seta.transform.position.z, 0.001f, nome);
                    Assert.Less(Quaternion.Angle(Camera.main.transform.rotation, seta.transform.rotation), 0.1f);
                }
            }
            finally { Diretor.Destacar(PrologueTarget.None); }
            Assert.IsFalse(seta.Visivel, "Sem alvo, escondida");
        }
    }
}
