using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Tecidos com dobras (não são caixas), peças torneadas e os objetos da cômoda sem se tocarem.</summary>
    public class Loc01ClothTests : Loc01SceneFixture
    {
        static MeshFilter[] All(string name) =>
            Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(f => f.name == name).ToArray();

        [Test]
        public void tecidos_tem_relevo_normais_validas_poucos_triangulos_e_sombra()
        {
            foreach (var name in new[] { "Colcha", "DobraColcha", "Travesseiro", "ToalhaBanho", "ToalhaRosto", "CortinaBox", "MantaSofa", "Cortina" })
            {
                var found = All(name);
                Assert.IsNotEmpty(found, name);
                foreach (var f in found)
                {
                    var mesh = f.sharedMesh;
                    Assert.IsFalse(Loc01Bevel.IsBox(f), name + " é uma caixa");
                    var normals = mesh.normals;
                    Assert.AreEqual(mesh.vertexCount, normals.Length, name);
                    Assert.IsTrue(normals.All(n => Mathf.Abs(n.magnitude - 1f) < 0.01f), name + " com normal inválida");
                    // relevo de verdade: as normais apontam para muitos lados diferentes, não só para as 6 faces de uma caixa
                    var directions = normals.Select(n => Vector3Int.RoundToInt(n * 4f)).Distinct().Count();
                    Assert.Greater(directions, 20, name + " sem dobras");
                    Assert.LessOrEqual(mesh.triangles.Length / 3, 3200, name + " pesado");
                    Assert.AreEqual(ShadowCastingMode.On, f.GetComponent<MeshRenderer>().shadowCastingMode, name + " sem sombra");
                    Assert.IsNotNull(f.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_BumpMap"), name + " sem trama");
                }
            }
        }

        /// <summary>Regressão: a chave do cache não levava as medidas e a malha antiga (ex.: a manta) sobrevivia à troca do sofá.</summary>
        [Test]
        public void cache_das_formas_guarda_a_forma_na_chave()
        {
            var names = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(f => f.sharedMesh != null && f.sharedMesh.name.StartsWith("Forma_")).Select(f => f.sharedMesh.name).Distinct().ToArray();
            CollectionAssert.IsNotEmpty(names);
            CollectionAssert.IsEmpty(names.Where(n => !System.Text.RegularExpressions.Regex.IsMatch(n, "_[0-9a-f]{8}$")));
        }

        [Test]
        public void colcha_nao_atravessa_piso_estrado_nem_colchao()
        {
            var cloth = All("Colcha").Single();
            var bed = Find(Loc01BedroomBuilder.BedName);
            foreach (var v in cloth.sharedMesh.vertices)
            {
                var p = bed.InverseTransformPoint(cloth.transform.TransformPoint(v));
                Assert.Greater(p.y, 0.12f, "Colcha encosta no piso ou cobre o vão de sombra: " + p);
                Assert.IsFalse(Mathf.Abs(p.x) < 0.8f && Mathf.Abs(p.z) < 1f && p.y < 0.3f, "Colcha dentro do estrado: " + p);
                // colchão: topo a 0,52 e laterais/pé arredondados
                Assert.IsFalse(Mathf.Abs(p.x) < 0.7f && p.z > -0.9f && p.z < 0.9f && p.y < 0.515f && p.y > 0.3f, "Colcha dentro do colchão: " + p);
            }
        }

        [Test]
        public void banheira_e_oca_com_agua_dentro()
        {
            var tub = Find("Banheira");
            float top = tub.Find("Casco").GetComponent<Renderer>().bounds.max.y, water = tub.Find("Agua").GetComponent<Renderer>().bounds.max.y;
            Assert.Less(water, top - 0.1f, "Água não está dentro");
            var shell = tub.Find("Casco").gameObject.AddComponent<MeshCollider>();
            try
            {
                Physics.SyncTransforms();
                var from = new Vector3(tub.position.x, top + 1f, tub.position.z);
                Assert.IsTrue(shell.Raycast(new Ray(from, Vector3.down), out var hit, 3f), "Sem fundo");
                Assert.Less(hit.point.y, water - 0.1f, "O casco é maciço");
            }
            finally { Object.DestroyImmediate(shell); }
        }

        [Test]
        public void objetos_da_comoda_nao_se_tocam()
        {
            var names = new[] { "EspelhoQuarto", "QuadroCasamento", "CaixaJoias", "Perfume1" };
            var bounds = names.Select(n => Loc01Props.Bounds(Find(n).gameObject)).ToArray();
            var top = Loc01Props.Bounds(Find("Comoda").gameObject);
            for (int i = 0; i < names.Length; i++)
            {
                Assert.That(bounds[i].min.z, Is.GreaterThanOrEqualTo(top.min.z - 0.001f), names[i] + " passa da cômoda");
                Assert.That(bounds[i].max.z, Is.LessThanOrEqualTo(top.max.z + 0.001f), names[i] + " passa da cômoda");
                for (int j = i + 1; j < names.Length; j++)
                    Assert.IsFalse(bounds[i].Intersects(bounds[j]), names[i] + " toca " + names[j]);
            }
        }
    }
}
