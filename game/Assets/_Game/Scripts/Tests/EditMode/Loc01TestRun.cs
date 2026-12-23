using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Uma vez por execução: guarda as RenderSettings do Editor e, no fim, restaura e apaga a cena temporária.</summary>
    [SetUpFixture]
    public class Loc01TestRun
    {
        bool _fog;
        Color _ambient, _fogColor;
        float _fogDensity;
        FogMode _fogMode;
        AmbientMode _ambientMode;

        [OneTimeSetUp]
        public void Save()
        {
            _fog = RenderSettings.fog;
            _fogColor = RenderSettings.fogColor;
            _fogDensity = RenderSettings.fogDensity;
            _fogMode = RenderSettings.fogMode;
            _ambient = RenderSettings.ambientLight;
            _ambientMode = RenderSettings.ambientMode;
        }

        [OneTimeTearDown]
        public void Restore()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.fog = _fog;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogDensity = _fogDensity;
            RenderSettings.fogMode = _fogMode;
            RenderSettings.ambientMode = _ambientMode;
            RenderSettings.ambientLight = _ambient;
            Loc01SceneCache.Delete();
        }
    }
}
