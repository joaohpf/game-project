#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.Prologue;
using Game.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Regressões da revisão do prólogo (cenas 6 e 7) em Play.</summary>
    public class BugfixPlayTests : PlayTestSupport
    {
        const float Ground = 0.03f;
        HudTextView Hud => Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
        DialogueBoxView Box => Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
        PaintDirector Paint => Object.FindFirstObjectByType<PaintDirector>();
        CribDirector Crib => Object.FindFirstObjectByType<CribDirector>();
        BoxDirector Boxes => Object.FindFirstObjectByType<BoxDirector>();
        static Vector3 Below(Vector3 p) => new Vector3(p.x, Ground, p.z);

        /// <summary>Embaixo do ponto: nenhum aviso e o E não faz nada.</summary>
        IEnumerator NothingBelow(Vector3 point, string what)
        {
            Teleport(Below(point));
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual("", Hud.PromptVisible ? Hud.PromptText : "", "Aviso no térreo: " + what);
            _in.HoldE = true;
            yield return PressE();
            _in.HoldE = false;
        }

        IEnumerator StartCrib()
        {
            yield return LoadLoc01(66);
            yield return Until(() => Crib.Flow.Step == CribStep.Assemble, "berço");
        }

        IEnumerator Manual()
        {
            yield return Until(() => Crib.Framing && Box.Visible, "lê o manual");
            yield return AdvanceUntil(() => !Box.Visible, "manual");
            yield return new WaitForSeconds(0.4f);
        }

        /// <summary>Regressão quartinho-responde-no-terreo (pintura).</summary>
        [UnityTest]
        public IEnumerator quartinho_nao_responde_do_terreo_na_parede()
        {
            yield return LoadLoc01(6);
            yield return Until(() => Paint.Flow.Step == PaintStep.Painting, "pintura");
            var wall = Paint.Walls[0];
            var stand = wall.StandSpot.position;
            yield return NothingBelow(stand, "parede");
            Assert.IsNull(Paint.Framed, "Enquadrou com o Daniel no térreo");
            Teleport(stand);
            yield return Until(() => Paint.Framed == wall, "subindo de novo, enquadra", 5f);
            yield return PressE(); // sai do enquadramento
            yield return NothingBelow(stand, "[E] Pintar");
            Assert.IsNull(Paint.Framed);
        }

        /// <summary>Regressão quartinho-responde-no-terreo (peças, agarrar, pendurar).</summary>
        [UnityTest]
        public IEnumerator quartinho_nao_responde_do_terreo_no_berco()
        {
            yield return StartCrib();
            var spot = Crib.Crib.position;
            yield return NothingBelow(spot, "peças");
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(Crib.Framing, "Enquadrou as peças com o Daniel no térreo");
            Teleport(spot + Vector3.up * 0.03f);
            yield return Manual();
            var flow = Crib.Flow;
            for (int i = 0; i < CribFlow.Parts; i++)
            {
                flow.Pick();
                flow.Snap();
                if (flow.Snapped) flow.Screwed();
            }
            yield return AdvanceUntil(() => flow.Step == CribStep.Assemble && !Box.Visible, "grade");
            flow.Pick();
            flow.Snap();
            flow.Screwed();
            Assert.AreEqual(CribStep.ToWindow, flow.Step);

            var crib = Crib.Crib.position;
            var side = new Vector3(crib.x, spot.y + 0.03f, crib.z - Crib.Half.y - 0.3f);
            yield return NothingBelow(side, "agarrar");
            Assert.IsFalse(Crib.Grabbed, "Agarrou do térreo");
            Teleport(side); // desceu no meio da missão e voltou: continua
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("[E, segurar] Agarrar", Hud.PromptText);

            flow.Arrived();
            yield return AdvanceUntil(() => flow.Step == CribStep.ToWall && !Box.Visible, "janela");
            flow.Arrived();
            yield return AdvanceUntil(() => flow.Step == CribStep.Hang && !Box.Visible, "parede");
            var near = new Vector3(crib.x + 0.65f, spot.y + 0.03f, crib.z);
            yield return NothingBelow(near, "pendurar");
            Assert.AreEqual(CribStep.Hang, flow.Step, "Pendurou do térreo");
            Teleport(near);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("[E] Pendurar", Hud.PromptText);
        }

        /// <summary>Regressão quartinho-responde-no-terreo (três ações da cena 7).</summary>
        [UnityTest]
        public IEnumerator quartinho_nao_responde_do_terreo_na_cena_7()
        {
            yield return LoadLoc01(7);
            yield return Until(() => Boxes.Started && Boxes.Flow.Step == BoxStep.StoreMobile, "cena 7");
            var at = _daniel.transform.position;
            foreach (var step in new[] { BoxStep.StoreMobile, BoxStep.Dismantle, BoxStep.CloseBox })
            {
                yield return NothingBelow(at, step.ToString());
                Assert.AreEqual(step, Boxes.Flow.Step, "Agiu do térreo");
                Teleport(at);
                yield return PressE();
                Assert.AreNotEqual(step, Boxes.Flow.Step);
                yield return Until(() => !Boxes.Busy, "ação");
            }
        }

        /// <summary>Regressão bruna-flutua-sobre-a-casa (cenas 6 e 7 com o Daniel no térreo).</summary>
        [UnityTest]
        public IEnumerator bruna_some_com_o_andar_de_cima_nas_cenas_6_e_7()
        {
            foreach (int scene in new[] { 6, 7 })
            {
                yield return LoadLoc01(scene);
                yield return new WaitForSeconds(0.5f);
                var renderers = GameObject.Find("Bruna").GetComponentsInChildren<Renderer>(true);
                var up = _daniel.transform.position;
                Teleport(new Vector3(-1.5f, Ground, 0.8f));
                yield return null;
                yield return null;
                CollectionAssert.IsEmpty(renderers.Where(r => !r.forceRenderingOff).Select(r => r.name), "Cena " + scene);
                Teleport(up);
                yield return null;
                yield return null;
                CollectionAssert.IsEmpty(renderers.Where(r => r.forceRenderingOff).Select(r => r.name), "Volta a aparecer");
            }
        }

        /// <summary>Regressão peca-encaixa-sozinha: o mouse já estava no lugar quando o E pegou a peça.</summary>
        [UnityTest]
        public IEnumerator peca_so_encaixa_depois_de_vir_de_fora()
        {
            yield return StartCrib();
            yield return Manual();
            var cam = Camera.main;
            _in.Pointer = cam.WorldToScreenPoint(Crib.Target(0));
            yield return PressE();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(Crib.Flow.Holding, "Encaixou sem o jogador mover");
            _in.Pointer = cam.WorldToScreenPoint(Crib.Piece(0).position + Vector3.right * 0.6f);
            yield return null;
            yield return null;
            _in.Pointer = cam.WorldToScreenPoint(Crib.Target(0));
            yield return Until(() => !Crib.Flow.Holding, "encaixa voltando", 5f);
        }

        /// <summary>Regressão missao-some-ao-examinar (F num objeto da mesa durante pintura e berço).</summary>
        [UnityTest]
        public IEnumerator examinar_um_objeto_nao_apaga_a_missao()
        {
            foreach (var (scene, mission) in new[] { (6, "MISSÃO: pintar o quarto (0/3 paredes)"), (66, "MISSÃO: montar o berço") })
            {
                yield return LoadLoc01(scene);
                yield return Until(() => scene == 6 ? Paint.Flow.Step == PaintStep.Painting : Crib.Flow.Step == CribStep.Assemble, "começo");
                var photo = GameObject.Find("FotoMexico2023").transform.position;
                Teleport(new Vector3(photo.x, Ground, photo.z - 0.8f));
                yield return new WaitForSeconds(0.5f);
                yield return PressExamine();
                yield return Until(() => _director.Flow.Step == PrologueStep.PhotoReview, "examinar", 5f);
                yield return PressE();
                yield return Until(() => _director.Flow.Step == PrologueStep.Done, "fechar", 5f);
                yield return null;
                yield return null;
                Assert.AreEqual(mission, Hud.ObjectiveText);
            }
        }

        /// <summary>Regressão daniel-anda-travado-na-pose: na última fala a entrada fica travada.</summary>
        [UnityTest]
        public IEnumerator a_ultima_fala_da_cena_7_trava_o_daniel()
        {
            yield return LoadLoc01(7);
            yield return Until(() => Boxes.Started, "cena 7");
            for (int i = 0; i < 3; i++)
            {
                yield return PressE();
                if (i < 2) yield return Until(() => !Boxes.Busy, "ação");
            }
            yield return Until(() => Box.Visible, "a gente vai ficar bem");
            Assert.IsTrue(_daniel.InputLocked);
        }
    }
}
#endif
