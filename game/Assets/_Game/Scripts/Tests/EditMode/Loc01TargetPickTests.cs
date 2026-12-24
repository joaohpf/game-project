using System.Linq;
using Game.Editor;
using Game.Prologue;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Escolha do objeto a examinar perto da mesa de centro. Regressão celular-nao-examina.</summary>
    public class Loc01TargetPickTests : Loc01SceneFixture
    {
        static PrologueTargetPoint[] Points => Object.FindObjectsByType<PrologueTargetPoint>(FindObjectsSortMode.None);

        /// <summary>Faixas de x, nos dois lados da mesa, em que cada alvo é o escolhido (Daniel a 0,3 m da borda da mesa).</summary>
        static System.Collections.Generic.HashSet<PrologueTarget> PickedAlong(float z)
        {
            var found = new System.Collections.Generic.HashSet<PrologueTarget>();
            for (float x = Loc01Plan.CoffeeTableX - 1.7f; x <= Loc01Plan.CoffeeTableX + 1.7f; x += 0.02f) found.Add(PrologueTargetPoint.Nearest(Points, new Vector3(x, 0f, z)));
            return found;
        }

        [Test]
        public void celular_nao_examina_o_celular_e_o_alvo_mais_proximo_em_algum_ponto_dos_dois_lados_da_mesa()
        {
            var table = Find(Loc01LivingBuilder.CoffeeTableName);
            var colliders = table.GetComponentsInChildren<Collider>();
            var bounds = colliders.Length > 0 ? colliders.Select(c => c.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; }) : new Bounds(table.position, new Vector3(1.4f, 0.5f, 0.8f));
            foreach (float z in new[] { bounds.max.z + 0.3f, bounds.min.z - 0.3f })
            {
                var found = PickedAlong(z);
                Assert.IsTrue(found.Contains(PrologueTarget.Phone), "Celular nunca é o alvo andando ao longo da mesa em z=" + z);
                if (z < bounds.max.z) continue; // do lado de trás da mesa só se exige o celular (os outros podem ficar fora do raio)
                Assert.IsTrue(found.Contains(PrologueTarget.Badge), "Distintivo nunca é o alvo em z=" + z);
                Assert.IsTrue(found.Contains(PrologueTarget.Photo), "Foto nunca é o alvo em z=" + z);
            }
        }

        [Test]
        public void aviso_do_terreo_nao_aparece_no_andar_de_cima()
        {
            var up = Vector3.up * Loc01Util.UpperFloorY;
            var phone = Find("Celular").position;
            var below = new Vector3(phone.x, 0f, phone.z + 0.5f);
            Assert.AreEqual(PrologueTarget.Phone, PrologueTargetPoint.Nearest(Points, below));
            Assert.AreEqual(PrologueTarget.None, PrologueTargetPoint.Nearest(Points, below + up));
            Assert.AreEqual(PrologueTarget.None, PrologueTargetPoint.Nearest(Points, Loc01Plan.FridgeTarget + up));

            // alvo alto no térreo (altura dos bilhetes da porta de cima da geladeira): vale embaixo, não em cima
            var source = Points.First(p => p.Kind == PrologueTarget.Fridge);
            var tall = Object.Instantiate(source);
            try
            {
                tall.transform.position = Loc01Plan.FridgeTarget + Vector3.up * 1.8f;
                Assert.AreEqual(PrologueTarget.Fridge, PrologueTargetPoint.Nearest(new[] { tall }, Loc01Plan.FridgeTarget));
                Assert.AreEqual(PrologueTarget.None, PrologueTargetPoint.Nearest(new[] { tall }, Loc01Plan.FridgeTarget + up));
            }
            finally { Object.DestroyImmediate(tall.gameObject); }
        }

        [Test]
        public void celular_nao_examina_em_cima_do_celular_o_alvo_e_ele()
        {
            var phone = Find("Celular").position;
            Assert.AreEqual(PrologueTarget.Phone, PrologueTargetPoint.Nearest(Points, phone + new Vector3(0f, 0f, 0.5f)));
            Assert.AreEqual(PrologueTarget.Phone, PrologueTargetPoint.Nearest(Points, phone + new Vector3(0f, 0f, -0.5f)));
        }
    }
}
