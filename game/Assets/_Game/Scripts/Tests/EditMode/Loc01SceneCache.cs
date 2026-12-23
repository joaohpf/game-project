using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Monta a Loc01 uma vez por execução dos testes, salva numa cena temporária (fora de Scenes/) e entrega a cada classe uma cópia
    /// limpa, aberta do disco. RenderSettings vêm gravadas na própria cena. O temporário é apagado no fim (Loc01TestRun).
    /// </summary>
    public static class Loc01SceneCache
    {
        public const string Folder = "Assets/_Game/TestsTemp";
        const string Path = Folder + "/Loc01_Cache.unity";

        static bool _built;

        /// <summary>Quantas vezes a cena foi montada do zero nesta execução.</summary>
        public static int Builds { get; private set; }

        public static Scene Open()
        {
            if (!_built || !System.IO.File.Exists(Path))
            {
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Game", "TestsTemp");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                Loc01HouseBuilder.BuildInto(scene);
                Assert.IsTrue(EditorSceneManager.SaveScene(scene, Path), "Não salvou a cena temporária");
                _built = true;
                Builds++;
            }
            var copy = EditorSceneManager.OpenScene(Path, OpenSceneMode.Single);
            Physics.SyncTransforms();
            return copy;
        }

        public static void Delete()
        {
            _built = false;
            if (AssetDatabase.IsValidFolder(Folder)) AssetDatabase.DeleteAsset(Folder);
        }
    }
}
