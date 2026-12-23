using System.Linq;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Regressão emissao-some-ao-reimportar: a URP recalcula o keyword _EMISSION pelos globalIlluminationFlags quando o material
    /// é revalidado; telas, cúpulas, brasa e janelas acesas ficavam apagadas depois de regravar a cena.
    /// </summary>
    public class Loc01EmissionTests : Loc01SceneFixture
    {
        static void Revalidate(Material mat)
        {
            var type = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.Rendering.Universal.ShaderGUI.LitShader")).First(t => t != null);
            ((ShaderGUI)System.Activator.CreateInstance(type, true)).ValidateMaterial(mat);
        }

        [Test]
        public void emissao_some_ao_reimportar()
        {
            var lit = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)
                .SelectMany(r => r.sharedMaterials)
                .Where(m => m != null && m.shader.name == "Universal Render Pipeline/Lit" && m.HasProperty("_EmissionColor") && m.GetColor("_EmissionColor").maxColorComponent > 0.01f)
                .Distinct().ToArray();
            Assert.GreaterOrEqual(lit.Length, 6, "Materiais com emissão na cena: " + string.Join(", ", lit.Select(m => m.name)));
            AssetDatabase.SaveAssets();
            foreach (var mat in lit)
            {
                var path = AssetDatabase.GetAssetPath(mat);
                if (!string.IsNullOrEmpty(path)) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                Revalidate(mat);
                Assert.IsTrue(mat.IsKeywordEnabled("_EMISSION"), mat.name + ": emissão desligada depois de reimportar");
            }
        }
    }
}
