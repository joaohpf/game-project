using Game.Editor;
using Game.Locations;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Base dos testes que precisam da Loc01 montada: cada classe recebe uma cópia limpa da cena montada uma vez por execução.</summary>
    public abstract class Loc01SceneFixture
    {

        [OneTimeSetUp]
        public void OpenCopy() => Loc01SceneCache.Open();

        [OneTimeTearDown]
        public void Close() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        protected static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, "Objeto não encontrado: " + name);
            return go.transform;
        }

        protected static HouseFacadeToggle Toggle() => Find(Loc01HouseBuilder.InteriorTriggerName).GetComponent<HouseFacadeToggle>();
    }
}
