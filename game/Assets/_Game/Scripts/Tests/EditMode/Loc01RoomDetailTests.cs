using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Sala e churrasco: a manta deitada no sofá e o lugar livre para quem ainda vai entrar no quintal.</summary>
    public class Loc01RoomDetailTests : Loc01SceneFixture
    {
        [Test]
        public void manta_do_sofa_encosta_no_assento()
        {
            var sofa = Find(Loc01LivingBuilder.SofaName);
            var colliders = sofa.GetComponentsInChildren<MeshFilter>().Select(f =>
            {
                var c = f.gameObject.AddComponent<MeshCollider>();
                c.sharedMesh = f.sharedMesh;
                return c;
            }).ToArray();
            try
            {
                Physics.SyncTransforms();
                var blanket = Find("MantaSofa");
                var mesh = blanket.GetComponent<MeshFilter>().sharedMesh;
                var vertices = mesh.vertices;
                var normals = mesh.normals;
                int checkedPoints = 0;
                float worst = 0f;
                for (int i = 0; i < vertices.Length; i++)
                {
                    var p = blanket.TransformPoint(vertices[i]);
                    // só o que está deitado no assento (a face de baixo do pano)
                    if (normals[i].y > -0.8f || p.z - sofa.position.z > 0.3f) continue;
                    var ray = new Ray(new Vector3(p.x, 0.62f, p.z), Vector3.down);
                    var seat = colliders.Select(c => c.Raycast(ray, out var h, 1f) ? h.point.y : float.MinValue).Max();
                    Assert.Greater(seat, 0.3f, "Fora do assento: " + p);
                    checkedPoints++;
                    worst = Mathf.Max(worst, p.y - seat);
                    Assert.Greater(p.y - seat, -0.004f, "Manta dentro do sofá em " + p);
                }
                Debug.Log($"[sala] manta: {checkedPoints} pontos, vão máximo {worst:F3} m");
                Assert.Greater(checkedPoints, 50);
                Assert.Less(worst, 0.022f, "Manta flutuando");
            }
            finally { foreach (var c in colliders) Object.DestroyImmediate(c); }
        }

        [Test]
        public void toalha_manta_e_casaco_sao_malhas_leves()
        {
            foreach (var name in new[] { Loc01TableSetBuilder.ClothName, "MantaSofa", "Casaco" })
            {
                int triangles = Find(name).GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3;
                Debug.Log($"[sala] {name}: {triangles} triângulos");
                Assert.LessOrEqual(triangles, 3200, name);
            }
        }

        [Test]
        public void quintal_paty_no_lugar_dela_sem_encostar_em_nada()
        {
            Physics.SyncTransforms();
            var spot = new Vector3(Loc01GuestsBuilder.PatyPosition.x, 0f, Loc01GuestsBuilder.PatyPosition.z); // ao lado da mesa, perto da churrasqueira
            var hits = Physics.OverlapCapsule(spot + Vector3.up * 0.6f, spot + Vector3.up * 1.4f, 0.5f, ~0, QueryTriggerInteraction.Ignore)
                .Where(h => h.name != Loc01GuestsBuilder.PatyName).Select(h => h.name).ToArray();
            Assert.IsEmpty(hits, $"Sem lugar em {spot}: {string.Join(", ", hits)}");
            Assert.Less(Find(Loc01TableFood.BreadName).position.x, Find(Loc01YardTableBuilder.TableName).position.x - 1.2f, "Pão na ponta oeste, ao lado do segundo lugar");
        }
    }
}
