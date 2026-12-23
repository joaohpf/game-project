using System.IO;
using System.Linq;
using Game.Editor;
using Game.Props;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Detalhes dos props da Loc01: conteúdo da geladeira, tela do celular, distintivo e brilho dos objetos da mesa.</summary>
    public class Loc01PropsDetailTests : Loc01SceneFixture
    {
        static int CountNamed(Transform root, string part) => root.GetComponentsInChildren<Transform>(true).Count(t => t.name.Contains(part));

        [Test]
        public void Fridge_HasThreeVinagretesAndMayonnaiseWithoutColliders()
        {
            var fridge = Find(Loc01KitchenBuilder.FridgeName);
            var content = fridge.Find(Loc01FridgeContents.ContentName);
            Assert.IsNotNull(content, "Geladeira sem o grupo de conteúdo");
            var vinagretes = content.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Vinagrete") && t.GetComponent<MeshRenderer>() != null).ToArray();
            Assert.GreaterOrEqual(vinagretes.Length, 3, "Faltam potes de vinagrete");
            Assert.GreaterOrEqual(CountNamed(content, "Maionese"), 1);
            Assert.GreaterOrEqual(CountNamed(content, "CervejaExtra"), 3);
            Assert.AreEqual(0, content.GetComponentsInChildren<Collider>().Length, "O conteúdo não pode ter colisão");
            Assert.IsNotNull(fridge.Find(Loc01KitchenBuilder.FridgeBeerName), "A cerveja que ele pega continua lá");
        }

        [Test]
        public void Phone_ScreenHasNonBlackLockScreenTexture()
        {
            var screen = Find("Celular").Find(Loc01DetailProps.PhoneScreenName);
            var mat = screen.GetComponent<MeshRenderer>().sharedMaterial;
            var tex = mat.mainTexture as Texture2D;
            Assert.IsNotNull(tex, "Tela do celular sem textura");
            var img = new Texture2D(2, 2);
            Assert.IsTrue(img.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(tex))));
            var pixels = img.GetPixels();
            float avg = pixels.Average(p => (p.r + p.g + p.b) / 3f);
            Assert.Greater(avg, 0.1f, "Tela preta");
            Assert.IsTrue(pixels.Any(p => p.r > 0.9f && p.g > 0.9f && p.b > 0.9f), "Sem o texto claro da hora");
            Assert.IsTrue(mat.IsKeywordEnabled("_EMISSION"), "Tela sem emissão");
            Assert.IsNotNull(screen.GetComponent<GlowIgnore>(), "O PulseGlow não pode sobrescrever a emissão da tela");
        }

        [Test]
        public void Badge_HasCrestAndOpenWallet()
        {
            var badge = Find("Distintivo");
            var crest = badge.Find(Loc01DetailProps.BadgeCrestName);
            Assert.IsNotNull(crest, "Distintivo sem brasão");
            Assert.IsNotNull(crest.GetComponent<MeshFilter>().sharedMesh);
            Assert.Greater(crest.GetComponent<MeshFilter>().sharedMesh.triangles.Length, 30);
            Assert.IsNotNull(crest.GetComponent<MeshRenderer>().sharedMaterial.mainTexture, "Brasão sem textura");
            Assert.IsNotNull(badge.Find("Face"), "Sem a face da carteira (couro + identidade)");
            var size = badge.GetComponentsInChildren<MeshRenderer>().Where(r => r.GetComponent<GlowIgnore>() == null).Select(r => r.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; }).size;
            Assert.Less(Mathf.Max(size.x, size.z), 0.45f, "Pequeno na mesa");
        }

        [Test]
        public void objetos_com_brilho_visiveis()
        {
            foreach (var name in new[] { "Distintivo", "Celular", "FotoMexico2023" })
            {
                var t = Find(name);
                var glow = t.GetComponent<PulseGlow>();
                Assert.GreaterOrEqual(glow.MaxIntensity, 1.2f, name + ": brilho fraco demais para ver na câmera do jogo");
                Assert.IsNotNull(glow.Aura, name + " sem halo");
                foreach (var r in t.GetComponentsInChildren<Renderer>())
                {
                    if (r.GetComponent<GlowIgnore>() != null) continue;
                    foreach (var mat in r.sharedMaterials)
                        Assert.IsTrue(mat.IsKeywordEnabled("_EMISSION"), name + ": material " + mat.name + " sem _EMISSION");
                }
            }
        }
    }
}
