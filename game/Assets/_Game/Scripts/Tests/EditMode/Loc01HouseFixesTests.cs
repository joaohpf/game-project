using System.Collections.Generic;
using System.Linq;
using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Regressões de pedidos do dono sobre a casa: cadeiras da mesa e coisas presas na parede que some.</summary>
    public class Loc01HouseFixesTests : Loc01SceneFixture
    {
        static Bounds BoundsOf(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        [Test]
        public void mesa_da_cozinha_sem_cadeiras()
        {
            var table = Find(Loc01KitchenBuilder.TableName).position;
            var chairs = Enumerable.Range(1, 6).Select(i => BoundsOf(Find("Cadeira" + i))).ToArray();
            var offsets = chairs.Select(c => c.center - table).ToArray();
            Assert.AreEqual(2, offsets.Count(o => o.x < -0.5f), "duas a oeste");
            Assert.AreEqual(2, offsets.Count(o => o.x > 0.5f), "duas a leste");
            Assert.AreEqual(1, offsets.Count(o => o.z > 0.8f), "uma na ponta norte");
            Assert.AreEqual(1, offsets.Count(o => o.z < -0.8f), "uma na ponta sul");
            float stairEdge = Loc01StairBuilder.CenterX + Loc01StairBuilder.Width / 2f;
            foreach (var c in chairs) Assert.GreaterOrEqual(c.min.x - stairEdge, Loc01KitchenBuilder.StairClearance, "cadeira perto da escada");
        }

        [Test]
        public void mesa_da_cozinha_sem_cadeiras_e_com_passagem_livre()
        {
            // Passagem de 0,8 m (cápsula de 0,4 m de raio) do nascimento até a geladeira, o pé da escada e a sala
            Physics.SyncTransforms();
            var start = Loc01DanielBuilder.StartPosition;
            var goals = new[]
            {
                ("geladeira", Find("AlvoGeladeira").position),
                ("escada", new Vector3(Loc01StairBuilder.CenterX, 0f, Loc01StairBuilder.StartZ - 0.45f)),
                ("porta leste", new Vector3(1f, 0f, 0f)),
            };
            const float cell = 0.1f;
            var blocked = new Dictionary<Vector2Int, bool>();
            bool Free(Vector2Int c)
            {
                if (blocked.TryGetValue(c, out var b)) return !b;
                var p = new Vector3(c.x * cell, 0f, c.y * cell);
                b = p.x < Loc01Plan.WestX || p.x > Loc01Plan.EastX || p.z < Loc01Plan.FrontZ || p.z > Loc01Plan.BackZ || Physics.OverlapCapsule(p + Vector3.up * 0.55f, p + Vector3.up * 1.4f, 0.4f, ~0, QueryTriggerInteraction.Ignore)
                    .Any(h => !(h is CharacterController));
                blocked[c] = b;
                return !b;
            }
            var first = new Vector2Int(Mathf.RoundToInt(start.x / cell), Mathf.RoundToInt(start.z / cell));
            var seen = new HashSet<Vector2Int> { first };
            var queue = new Queue<Vector2Int>(seen);
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    if (seen.Add(c + d))
                    {
                        if (Free(c + d)) queue.Enqueue(c + d);
                    }
            }
            foreach (var (name, goal) in goals)
                Assert.IsTrue(seen.Any(c => Free(c) && new Vector2(c.x * cell - goal.x, c.y * cell - goal.z).magnitude < 0.35f), "sem passagem até " + name);
        }

        [Test]
        public void ar_condicionado_flutua_na_frente_da_foto()
        {
            var toggle = Toggle();
            var names = new[] { Loc01YardScenery.AirConName, "Medidor", "Eletroduto" };
            try
            {
                // Térreo: é onde se vê a foto em close e onde a Bruna chega; a parede leste some e o que está preso nela também
                toggle.SetLevel(HouseLevel.Ground);
                foreach (var n in names)
                {
                    var visible = Find(n).GetComponentsInChildren<Renderer>().Where(HouseFacadeToggle.IsVisible).Select(r => r.name).ToArray();
                    Assert.IsEmpty(visible, n + " continuou no ar: " + string.Join(", ", visible));
                }
                foreach (var level in new[] { HouseLevel.Outside, HouseLevel.Upper })
                {
                    toggle.SetLevel(level);
                    foreach (var n in names) Assert.IsTrue(Find(n).GetComponentsInChildren<Renderer>().All(HouseFacadeToggle.IsVisible), n + " não voltou em " + level);
                }
            }
            finally { toggle.SetLevel(HouseLevel.Outside); }
        }
    }
}
