using System.Collections.Generic;
using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Área do churrasco: objetos apoiados sem se atravessar, toalha com caimento, quinas e caminho livre.</summary>
    public class Loc01YardDetailTests : Loc01SceneFixture
    {
        const float FloorY = 0.015f;

        static Bounds WorldBounds(Transform t)
        {
            var renderers = t.GetComponentsInChildren<Renderer>();
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b;
        }

        static void AssertSupportedAndApart(IList<Transform> items, float top)
        {
            var problems = new List<string>();
            foreach (var item in items)
                if (Mathf.Abs(WorldBounds(item).min.y - top) > 0.008f) problems.Add($"{item.name}: base em {WorldBounds(item).min.y:F3}, apoio em {top:F3}");
            for (int i = 0; i < items.Count; i++)
                for (int j = i + 1; j < items.Count; j++)
                {
                    var a = WorldBounds(items[i]); var b = WorldBounds(items[j]);
                    a.Expand(-0.004f);
                    if (a.Intersects(b)) problems.Add(items[i].name + " atravessa " + items[j].name);
                }
            Assert.IsEmpty(problems, string.Join("; ", problems));
        }

        [Test]
        public void churrasco_mesa_posta_apoiada_sem_atravessar()
        {
            var structure = new[] { "Tampo", "Perna", "Travessa", Loc01TableSetBuilder.ClothName };
            var items = Find(Loc01YardTableBuilder.TableName).Cast<Transform>().Where(t => !structure.Contains(t.name)).ToList();
            Assert.AreEqual(5, items.Count(t => t.name.StartsWith(Loc01TableSetBuilder.PlaceName)), "Um lugar por cadeira à mesa");
            AssertSupportedAndApart(items, Loc01TableSetBuilder.TopY);
        }

        [Test]
        public void churrasco_bancada_objetos_apoiados_sem_atravessar()
        {
            var counter = Find(Loc01BarbecueBuilder.CounterName);
            var names = new[] { "PratoDeCarne", "SalGrosso", "Faca", "Pegador", "TabuaDeCorte", "Refrigerante" };
            var items = names.Select(n => counter.Find(n)).ToList();
            CollectionAssert.AllItemsAreNotNull(items);
            AssertSupportedAndApart(items, Loc01BarbecueToolsBuilder.CounterTopY);
            Assert.AreEqual(Loc01BarbecueToolsBuilder.CounterTopY, counter.Find("Pano/Dobra").GetComponent<Renderer>().bounds.min.y, 0.008f, "Pano apoiado");

            var bag = WorldBounds(Find(Loc01BarbecueToolsBuilder.CoalBagName));
            Assert.AreEqual(FloorY, bag.min.y, 0.008f, "Saco de carvão no chão");
            foreach (var other in new[] { Loc01BarbecueBuilder.GrillName, Loc01YardScenery.GasName })
                Assert.IsFalse(bag.Intersects(WorldBounds(Find(other).name == Loc01BarbecueBuilder.GrillName ? Find(other).Find("Corpo") : Find(other))), "Saco atravessa " + other);
        }

        [Test]
        public void churrasco_toalha_com_caimento_quinas_e_relevo()
        {
            var table = Find(Loc01YardTableBuilder.TableName);
            var cloth = table.Find(Loc01TableSetBuilder.ClothName).GetComponent<Renderer>().bounds;
            Assert.AreEqual(Loc01TableSetBuilder.TopY, cloth.max.y, 0.002f);
            Assert.Less(cloth.min.y, Loc01TableSetBuilder.TopY - 0.14f, "A toalha cai nas bordas");

            var pedestal = Find(Loc01BarbecueBuilder.GrillName).Find("Corpo/Pedestal").GetComponent<MeshFilter>();
            StringAssert.Contains("Chanfro", pedestal.sharedMesh.name);
            foreach (var n in new[] { "M_Quintal_TintaPortao", "M_Quintal_MadeiraPoste", "M_Quintal_Pedra", "M_Quintal_Concreto", "M_Quintal_CaixaGelo" })
            {
                var mat = Find(Loc01YardBuilder.YardName).GetComponentsInChildren<Renderer>().Select(r => r.sharedMaterial).First(m => m != null && m.name == n);
                Assert.IsNotNull(mat.GetTexture("_BumpMap"), n + " sem relevo");
            }
        }

        [Test]
        public void churrasco_caminho_livre_da_porta_leste()
        {
            Physics.SyncTransforms();
            var door = new Vector3(Loc01Plan.EastX + 0.8f, 0f, 0f);
            var table = new Vector3(5.6f, 0f, 0.4f); // na ponta da mesa está o Léo
            var routes = new[]
            {
                new[] { door, table },
                // a Paty fica entre a mesa e a Bruna (vãos menores que o Daniel dos dois lados dela): passa-se ao norte da Bruna
                new[] { door, new Vector3(4.6f, 0f, 1.6f), new Vector3(8.6f, 0f, 1.8f), new Vector3(9.6f, 0f, 3f), new Vector3(10.5f, 0f, 2.95f), new Vector3(11.6f, 0f, 1.4f), new Vector3(13f, 0f, 3.2f) },  // churrasqueira
                new[] { door, new Vector3(4.6f, 0f, 1.6f), new Vector3(8.6f, 0f, 1.8f), new Vector3(9.6f, 0f, 3f), new Vector3(10.5f, 0f, 2.95f), new Vector3(11.6f, 0f, 1.4f), new Vector3(11f, 0f, 0.3f), new Vector3(15.2f, 0f, 0f) },   // portão
            };
            foreach (var route in routes)
                for (int i = 0; i + 1 < route.Length; i++)
                    for (float t = 0f; t <= 1f; t += 0.1f / Vector3.Distance(route[i], route[i + 1]))
                    {
                        var p = Vector3.Lerp(route[i], route[i + 1], t);
                        var hits = Physics.OverlapCapsule(p + Vector3.up * 0.45f, p + Vector3.up * 1.3f, 0.3f, ~0, QueryTriggerInteraction.Ignore)
                            .Where(c => c.GetComponentInParent<Game.Characters.DanielController>() == null).Select(c => c.name).ToArray();
                        Assert.IsEmpty(hits, $"Caminho fechado em {p}: {string.Join(", ", hits)}");
                    }
        }
    }
}
