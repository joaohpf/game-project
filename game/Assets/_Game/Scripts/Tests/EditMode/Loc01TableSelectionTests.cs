using System.IO;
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
    public class Loc01TableSelectionTests : Loc01SceneFixture
    {
        static readonly (string label, PrologueTarget kind, string prompt)[] TableItems =
        {
            ("Distintivo", PrologueTarget.Badge, "[F] Examinar distintivo"),
            ("Celular", PrologueTarget.Phone, "[F] Examinar celular"),
            ("FotoMexico2023", PrologueTarget.Photo, "[F] Examinar foto"),
        };

        static PrologueDirector Director => Find(Loc01PrologueBuilder.DirectorName).GetComponent<PrologueDirector>();
        static SelectionArrow Arrow => (SelectionArrow)new SerializedObject(Director).FindProperty("arrow").objectReferenceValue;
        static SelectionOutline Outline => (SelectionOutline)new SerializedObject(Director).FindProperty("outline").objectReferenceValue;

        static PrologueFlow InLivingRoom()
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
            var flow = InLivingRoom();
            foreach (var (_, kind, prompt) in TableItems)
            {
                Assert.AreEqual(prompt, flow.PromptFor(kind));
                Assert.AreEqual(kind, flow.SelectedOnTable(kind));
            }
            Assert.AreEqual("[F] Examinar bilhetes", flow.NotesPromptFor(PrologueTarget.Fridge));
            Assert.AreEqual(PrologueTarget.None, flow.SelectedOnTable(PrologueTarget.Fridge));
            Assert.AreEqual(PrologueTarget.None, flow.SelectedOnTable(PrologueTarget.None));

            flow.Examine(PrologueTarget.Badge); // close com fala: nada selecionado
            Assert.AreEqual(PrologueTarget.None, flow.SelectedOnTable(PrologueTarget.Badge));
        }

        /// <summary>Emissão (vermelho) e alfa da aura aplicados agora, no mesmo instante do pulso.</summary>
        static (float emission, float aura) Glow(string label)
        {
            var glow = Find(label).GetComponent<PulseGlow>();
            glow.Tick(0f);
            var bloco = new MaterialPropertyBlock();
            glow.GetComponentsInChildren<Renderer>().First(r => r.GetComponent<GlowIgnore>() == null).GetPropertyBlock(bloco);
            float emission = bloco.GetColor("_EmissionColor").r;
            glow.Aura.GetComponent<Renderer>().GetPropertyBlock(bloco);
            return (emission, bloco.GetColor("_Color").a);
        }

        static void Advance(float dt)
        {
            foreach (var (label, _, _) in TableItems) Find(label).GetComponent<PulseGlow>().AdvanceHighlight(dt);
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_outros_brilham_menos()
        {
            foreach (var (label, _, _) in TableItems) Find(label).GetComponent<PulseGlow>().SetOn(true);
            Director.Highlight(PrologueTarget.None);
            Advance(1f);
            var full = TableItems.Select(m => Glow(m.label)).ToArray();
            Assert.AreEqual(0.10f, PulseGlow.DimmedFactor, 0.0001f);
            try
            {
                foreach (var (_, chosen, _) in TableItems)
                {
                    Director.Highlight(chosen);
                    Advance(1f);
                    for (int i = 0; i < TableItems.Length; i++)
                    {
                        bool selected = TableItems[i].kind == chosen;
                        var b = Glow(TableItems[i].label);
                        Assert.AreEqual(full[i].emission * (selected ? Outline.SelectedEmission : PulseGlow.DimmedFactor), b.emission, 0.001f, TableItems[i].label + " emissão");
                        Assert.AreEqual(full[i].aura * (selected ? Outline.SelectedHalo : PulseGlow.DimmedFactor), b.aura, 0.001f, TableItems[i].label + " aura");
                    }
                }

                Director.Highlight(PrologueTarget.None);
                Advance(PulseGlow.TransitionTime / 2f); // transição suave: no meio do caminho
                Assert.Less(Glow("Distintivo").emission, full[0].emission);
                Assert.Greater(Glow("Distintivo").emission, full[0].emission * PulseGlow.DimmedFactor);
                Advance(1f);
                for (int i = 0; i < TableItems.Length; i++) Assert.AreEqual(full[i].emission, Glow(TableItems[i].label).emission, 0.001f);
            }
            finally
            {
                Director.Highlight(PrologueTarget.None);
                Advance(1f);
            }
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_setinha_em_cima_dele()
        {
            var arrow = Arrow;
            Assert.IsNotNull(arrow, "PrologueDirector sem 'seta'");
            Assert.AreEqual(1, Object.FindObjectsByType<SelectionArrow>(FindObjectsInactive.Include).Length);
            Assert.IsFalse(arrow.IsVisible, "Começa escondida");
            Assert.IsNull(arrow.GetComponent<Collider>());
            Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, arrow.GetComponent<Renderer>().shadowCastingMode);
            Assert.AreEqual("Game/SelectionArrow", arrow.GetComponent<Renderer>().sharedMaterial.shader.name);
            try
            {
                foreach (var (label, kind, prompt) in TableItems)
                {
                    var item = Find(label);
                    Director.Highlight(kind);
                    Assert.IsTrue(arrow.IsVisible, label);
                    Assert.AreSame(item, arrow.Target);
                    Assert.AreSame(item, Outline.Target);
                    Assert.IsTrue(arrow.Label.enabled, label);
                    StringAssert.IsMatch("^(Distintivo|Celular|Foto)$", arrow.Label.text);
                    Assert.AreEqual(prompt, "[F] Examinar " + arrow.Label.text.ToLower());
                    arrow.Tick(Mathf.PI * 1.5f / 4f); // ponto mais baixo do sobe-e-desce
                    var bounds = item.GetComponentsInChildren<Renderer>().Where(r => r.GetComponent<GlowIgnore>() == null)
                        .Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });
                    Assert.Greater(arrow.transform.position.y, bounds.max.y, label + ": acima do objeto");
                    Assert.AreEqual(bounds.center.x, arrow.transform.position.x, 0.001f, label);
                    Assert.AreEqual(bounds.center.z, arrow.transform.position.z, 0.001f, label);
                    Assert.Less(Quaternion.Angle(Camera.main.transform.rotation, arrow.transform.rotation), 0.1f);
                }
            }
            finally { Director.Highlight(PrologueTarget.None); }
            Assert.IsFalse(arrow.IsVisible, "Sem alvo, escondida");
            Assert.IsFalse(arrow.Label.enabled);
            Assert.IsNull(Outline.Target);
        }

        static void Peak()
        {
            foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().Tick(Mathf.PI / 2f / 2.2f);
        }

        static Color32[] Shot() => Loc01GlowRenderTests.Shoot().GetPixels32();

        /// <summary>Teto do "estourado" depois do tonemapping: o branco do brilho chega a ~(234, 214, 187), nunca a 0,95.</summary>
        static bool Washed(Color32 c) => c.r > 220 && c.g > 200 && c.b > 170;

        static bool Differs(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) > 30;

        [Test]
        public void objeto_selecionado_estoura_em_branco_no_pico_e_sem_fio_escuro()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                Assert.Ignore("Sem GPU (-nographics)");
            var report = new System.Text.StringBuilder();
            bool failed = false;
            try
            {
                foreach (var (label, kind, _) in TableItems)
                {
                    var renderers = Find(label).GetComponentsInChildren<MeshRenderer>().Where(r => r.GetComponent<GlowIgnore>() == null || r.name == Loc01DetailProps.PhoneScreenName).ToArray();
                    Director.Highlight(PrologueTarget.None);
                    foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().SetOn(false);
                    var plain = Shot();
                    foreach (var r in renderers) r.enabled = false;
                    var without = Shot();
                    foreach (var r in renderers) r.enabled = true;

                    foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().SetOn(true);
                    Director.Highlight(kind);
                    Advance(1f);
                    Peak();
                    var glow = Shot();
                    Outline.Draw(0f);
                    var outlined = Shot();

                    int silhouette = 0, washed = 0, dark = 0;
                    for (int i = 0; i < plain.Length; i++)
                    {
                        if (Differs(plain[i], without[i]))
                        {
                            silhouette++;
                            if (Washed(glow[i]) && !Washed(plain[i])) washed++;
                        }
                        else if (Differs(outlined[i], glow[i]) && outlined[i].r < 160 && outlined[i].g < 120 && outlined[i].b < 85) dark++;
                    }
                    float fraction = washed / (float)Mathf.Max(1, silhouette);
                    report.Append($"{label}: silhueta {silhouette} px, estourados {fraction:P0}, fio escuro {dark} px; ");
                    failed |= silhouette < 100 || fraction > 0.10f || dark < 100;
                }
            }
            finally
            {
                Director.Highlight(PrologueTarget.None);
                Advance(1f);
                foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().SetOn(true);
            }
            Debug.Log("[selecionado] " + report);
            Assert.IsFalse(failed, report.ToString());
        }

        [Test]
        public void objeto_selecionado_nao_se_distingue_contorno_aparece_na_tela()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                Assert.Ignore("Sem GPU (-nographics)");
            string folder = Path.Combine(Application.dataPath, "../Logs");
            Directory.CreateDirectory(folder);
            foreach (var (label, _, _) in TableItems)
            {
                var g = Find(label).GetComponent<PulseGlow>();
                g.SetOn(true);
                g.Tick(Mathf.PI / 2f / 2.2f);
            }
            try
            {
                foreach (var (label, kind, _) in TableItems)
                {
                    Director.Highlight(PrologueTarget.None);
                    Advance(1f);
                    foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().Tick(Mathf.PI / 2f / 2.2f);
                    var before = Loc01GlowRenderTests.Shoot();

                    Director.Highlight(kind);
                    Advance(1f);
                    foreach (var m in TableItems) Find(m.label).GetComponent<PulseGlow>().Tick(Mathf.PI / 2f / 2.2f);
                    Arrow.Tick(0f);
                    Outline.Draw(0f);
                    Arrow.GetComponent<Renderer>().enabled = false; // mede só o contorno
                    var after = Loc01GlowRenderTests.Shoot();
                    Arrow.GetComponent<Renderer>().enabled = true;
                    Outline.Draw(0f);
                    var complete = Loc01GlowRenderTests.Shoot();
                    File.WriteAllBytes(Path.Combine(folder, "selecao_" + label + ".png"), complete.EncodeToPNG());

                    // pixels que viraram creme claro por causa do contorno
                    var a = before.GetPixels32();
                    var b = after.GetPixels32();
                    int cream = 0;
                    for (int i = 0; i < a.Length; i++)
                        if (b[i].r > 195 && b[i].g > 170 && b[i].b > 110 && Mathf.Abs(b[i].b - a[i].b) > 40) cream++;
                    Debug.Log($"[contorno] {label}: {cream} pixels creme");
                    Assert.Greater(cream, 150, label + ": contorno não apareceu");
                }
            }
            finally
            {
                Director.Highlight(PrologueTarget.None);
                Advance(1f);
            }
        }
    }
}
