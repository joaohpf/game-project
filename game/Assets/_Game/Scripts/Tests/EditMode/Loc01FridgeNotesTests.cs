using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class Loc01FridgeNotesTests : Loc01SceneFixture
    {
        [TestCase(Loc01FridgeNotes.ListName)]
        [TestCase(Loc01FridgeNotes.CardName)]
        [TestCase(Loc01FridgeNotes.BillName)]
        public void Bilhete_ExisteComTexturaPresoNaGeladeira(string nome)
        {
            var fridge = Find(Loc01KitchenBuilder.FridgeName);
            var note = fridge.Find(Loc01KitchenBuilder.FridgeUpperHingeName + "/" + Loc01FridgeNotes.GroupName + "/" + nome);
            Assert.IsNotNull(note, "Bilhete não está preso à geladeira: " + nome);
            var mr = note.GetComponent<MeshRenderer>();
            Assert.IsNotNull(mr.sharedMaterial.GetTexture("_BaseMap"), "Sem textura: " + nome);
            Assert.IsNull(note.GetComponent<Collider>(), "Bilhete não deve ter colisão: " + nome);
        }

        [TestCase(Loc01FridgeNotes.ListName)]
        [TestCase(Loc01FridgeNotes.CardName)]
        [TestCase(Loc01FridgeNotes.BillName)]
        public void bilhetes_presos_na_porta(string nome)
        {
            var fridge = Find(Loc01KitchenBuilder.FridgeName);
            var hinge = fridge.Find(Loc01KitchenBuilder.FridgeUpperHingeName);
            var door = hinge.Find("PortaSuperior");
            Assert.IsNotNull(door);
            var group = hinge.Find(Loc01FridgeNotes.GroupName);
            Assert.IsNotNull(group, "Bilhetes devem ser filhos do pivô da porta de cima");
            Assert.AreSame(group, group.Find(nome).parent);
            var note = group.Find(nome);
            var p = hinge.InverseTransformPoint(note.position);
            Assert.LessOrEqual(p.z, -0.01f - 0.003f, "Recuo de pelo menos 3 mm da face da porta (z-fighting)");
            Assert.GreaterOrEqual(p.z, -0.03f, "Colado na porta, não solto no ar");
            Assert.That(p.x, Is.InRange(0.02f, 0.84f), "Dentro da largura da porta");
            Assert.That(p.y, Is.InRange(1.25f, 1.85f), "Dentro da altura da porta de cima");
        }

        [Test]
        public void bilhetes_examinaveis_diretor_tem_o_grupo_ligado()
        {
            var director = Find(Game.Editor.Loc01PrologueBuilder.DirectorName).GetComponent<Game.Prologue.PrologueDirector>();
            var notes = new UnityEditor.SerializedObject(director).FindProperty("notes").objectReferenceValue as Component;
            var t = notes != null ? notes : null;
            Assert.IsNotNull(t, "Diretor sem o grupo de bilhetes");
            Assert.AreEqual(Loc01FridgeNotes.GroupName, t.name);
        }
    }
}
