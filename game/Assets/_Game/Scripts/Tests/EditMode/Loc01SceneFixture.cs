using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>Base dos testes que precisam da Loc01 montada: monta a cena uma vez e restaura o que o builder muda em RenderSettings.</summary>
    public abstract class Loc01SceneFixture
    {
        bool _fog;
        Color _ambient;
        AmbientMode _ambientMode;

        [OneTimeSetUp]
        public void BuildOnce()
        {
            _fog = RenderSettings.fog;
            _ambient = RenderSettings.ambientLight;
            _ambientMode = RenderSettings.ambientMode;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Loc01HouseBuilder.BuildInto(scene);
            Physics.SyncTransforms();
        }

        [OneTimeTearDown]
        public void Restore()
        {
            RenderSettings.fog = _fog;
            RenderSettings.ambientLight = _ambient;
            RenderSettings.ambientMode = _ambientMode;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        protected static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, "Objeto não encontrado: " + name);
            return go.transform;
        }

        protected static HouseFacadeToggle Toggle() => Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<HouseFacadeToggle>();
    }
}
