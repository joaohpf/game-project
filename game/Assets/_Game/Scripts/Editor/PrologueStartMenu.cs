using Game.Prologue;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Game.Editor
{
    /// <summary>Menu de teste: entra em Play já no começo de uma cena do prólogo.</summary>
    public static class PrologueStartMenu
    {
        const string Menu = "Game/Prólogo/Começar na cena ";

        [MenuItem(Menu + "3")] static void Scene3() => Play(3);
        [MenuItem(Menu + "4")] static void Scene4() => Play(4);
        [MenuItem(Menu + "5")] static void Scene5() => Play(5);
        [MenuItem(Menu + "6 (pintura)")] static void Scene6() => Play(6);
        [MenuItem(Menu + "6 (berço)")] static void Scene6Crib() => Play(66);
        [MenuItem(Menu + "7")] static void Scene7() => Play(7);

        static void Play(int scene)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(Loc01HouseBuilder.ScenePath);
            SessionState.SetInt(ChapterDirector.StartSceneKey, scene);
            EditorApplication.EnterPlaymode();
        }
    }
}
