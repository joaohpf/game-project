using System.IO;
using Game.Characters;
using Game.Editor;
using Game.Prologue;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Cerveja na mão esquerda do Daniel: aparece no fechar_geladeira (depois da fala dos vinagretes), some no largar_cerveja; tabela de offsets da mão.</summary>
    public class Loc01HeldBeerTests : Loc01SceneFixture
    {
        static HeldItem Held => Find(Loc01DanielBuilder.DanielName).GetComponentInChildren<HeldItem>(true);
        static PrologueDirector Director => Find(Loc01PrologueBuilder.DirectorName).GetComponent<PrologueDirector>();

        [Test]
        public void cerveja_na_mao_depois_do_vinagrete()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).GetComponent<DanielController>();
            daniel.FacePose(0); // de frente: a mão esquerda aparece
            var held = Held;
            Assert.IsNotNull(held, "Daniel sem a garrafa na mão (CervejaNaMao)");
            Assert.IsFalse(held.IsShown, "A garrafa começa escondida");
            Assert.IsFalse(held.IsDrawn);

            Director.HoldBeer(); // é o que o comando fechar_geladeira faz
            Assert.IsTrue(held.IsShown);
            Assert.IsTrue(held.IsDrawn, "Depois do fechar_geladeira a garrafa aparece na mão");

            Director.DropBeer(); // comando largar_cerveja
            Assert.IsFalse(held.IsShown);
            Assert.IsFalse(held.IsDrawn, "Depois do largar_cerveja a garrafa some");
        }

        [Test]
        public void cerveja_na_mao_escondida_na_pose_sem_mao_esquerda()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).GetComponent<DanielController>();
            daniel.FacePose(2);
            Director.HoldBeer();
            Assert.IsTrue(Held.IsShown);
            Assert.IsFalse(Held.IsDrawn, "De perfil virado para a direita a mão esquerda não aparece");
            Director.DropBeer();
        }

        [Test]
        public void cerveja_na_mao_so_depois_do_jogador_pegar_nao_no_yarn()
        {
            var dir = Path.Combine(Application.dataPath, "_Game/Dialogue/Cap00/Cap00_Prologo.yarn");
            var text = File.ReadAllText(dir);
            int start = text.IndexOf("title: Cap00_Cena01_Geladeira");
            int end = text.IndexOf("===", start);
            var node = text.Substring(start, end - start);
            StringAssert.Contains("<<abrir_geladeira>>", node);
            StringAssert.Contains("Vinagrete", node);
            StringAssert.DoesNotContain("<<pegar_cerveja>>", node, "A cerveja só sai da geladeira quando o jogador aperta E");
            StringAssert.DoesNotContain("<<fechar_geladeira>>", node, "A geladeira fica aberta depois da fala; fecha ao pegar a cerveja");
        }

        [Test]
        public void cerveja_na_mao_pegar_com_E_tira_da_prateleira_fecha_a_porta_e_poe_na_mao()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).GetComponent<DanielController>();
            daniel.FacePose(0);
            var fridge = Find(Loc01KitchenBuilder.FridgeName);
            var door = fridge.GetComponent<Game.Props.HingedDoor>();
            var beer = fridge.Find(Loc01KitchenBuilder.FridgeBeerName).gameObject;
            door.SetOpen(true); door.Step(2f);
            Director.PickBeer();
            Assert.IsFalse(beer.activeSelf, "A garrafa some da prateleira");
            Assert.IsTrue(Held.IsShown, "Cerveja na mão esquerda");
            door.Step(2f);
            Assert.IsFalse(door.IsOpen, "A geladeira fecha");
            Director.DropBeer();
            beer.SetActive(true);
        }

        [Test]
        public void cerveja_na_mao_tabela_de_offsets_8_poses_x_4_parados_e_4_andando()
        {
            for (int pose = 0; pose < DanielController.PoseCount; pose++)
            {
                var idle = HeldItem.HandPixel(pose, false, 0);
                for (int i = 0; i < DanielController.WalkFrames * 2; i++)
                {
                    bool walking = i >= DanielController.WalkFrames;
                    int frame = i % DanielController.WalkFrames;
                    var hand = HeldItem.HandPixel(pose, walking, frame);
                    bool visible = HeldItem.IsHandVisible(pose, walking, frame);
                    string quando = "pose " + pose + (walking ? " andando " : " parado ") + frame;
                    Assert.AreEqual(idle.x >= 0, visible, quando + ": visibilidade diferente");
                    if (!visible) continue;
                    Assert.That(hand.x, Is.InRange(0, 63), "x da mão fora da célula (" + quando + ")");
                    Assert.That(hand.y, Is.InRange(55, 90), "y da mão fora da faixa do quadril (" + quando + ")");
                    Assert.LessOrEqual(Mathf.Abs(hand.x - idle.x) + Mathf.Abs(hand.y - idle.y), 6, "Mão pula demais (" + quando + ")");
                }
            }
            // Mão esquerda: do lado direito da tela de frente, esquerdo de costas
            Assert.Greater(HeldItem.HandPixel(0, false, 0).x, 32);
            Assert.Less(HeldItem.HandPixel(4, false, 0).x, 32);
            Assert.IsFalse(HeldItem.IsHandVisible(2, false, 0));
            Assert.AreEqual(new Vector2Int(15, 76), HeldItem.HandPixel(4, false, 2), "A garrafa segue a mão no balanço parado");
        }
    }
}
