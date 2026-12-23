#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Game.Cameras;
using Game.Characters;
using Game.Locations;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>A casa em jogo: o que precisa estar pronto no começo para o jogo não engasgar depois.</summary>
    public class HousePlayTests
    {
        static Material[] Ghosts() => Resources.FindObjectsOfTypeAll<Material>().Where(m => m.name.EndsWith("_Fantasma")).ToArray();

        /// <summary>Regressão: a primeira passada engasgava (materiais transparentes criados e carregados na hora).</summary>
        [UnityTest]
        public IEnumerator engasgo_na_primeira_vez_que_algo_tapa_o_daniel()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            var cam = Camera.main;
            var warmUp = cam.GetComponent<SceneWarmUp>();
            Assert.IsTrue(warmUp != null && warmUp.Done, "Casa não foi desenhada no começo");
            Assert.IsNull(cam.targetTexture, "A câmera voltou para a tela");
            var toggle = Object.FindFirstObjectByType<HouseFacadeToggle>();
            Assert.AreEqual(HouseLevel.Ground, toggle.Level, "O aquecimento devolve o corte do andar do Daniel");

            var ready = Ghosts();
            Assert.IsNotEmpty(ready, "Fantasmas deveriam estar prontos no começo");

            var daniel = Object.FindFirstObjectByType<DanielController>();
            daniel.enabled = false;
            var fader = cam.GetComponent<OcclusionFader>();
            bool faded = false;
            foreach (var spot in new[] { new Vector3(-4f, 0.03f, -3f), new Vector3(-6.3f, 0.03f, 2f), new Vector3(-3.2f, 3.1f, -0.25f), new Vector3(-5.05f, 3.1f, -0.25f) })
            {
                daniel.transform.position = spot;
                for (int i = 0; i < 40; i++) yield return null;
                faded |= fader.BlockingCount > 0;
            }
            Assert.IsTrue(faded, "Nada tapou o Daniel no passeio: o teste não prova nada");
            CollectionAssert.AreEquivalent(ready, Ghosts(), "Material fantasma criado no meio do jogo");
        }
    }
}
#endif
