using Game.Cameras;
using Game.Locations;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.Editor
{
    /// <summary>
    /// Monta a Loc01 (casa do Daniel em Santa Aurora) numa cena e salva. Planta copiada da casa antiga do Godot
    /// (Godot -Z = Unity +Z). Estrutura, fachada, 2º andar, escada, quintal (churrasco, mesa, cenário), luz, pós-processamento, Daniel e Bruna ficam em builders próprios.
    /// </summary>
    public static class Loc01HouseBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";

        // Câmera baixa e perto, no jeito do Enigma do Medo: pitch 18 graus, FOV 32 (perspectiva real, paredes vistas mais de frente),
        // distância tal que o Daniel (sprite de 1,89 m) ocupe ~37% da altura da tela: 1,89 / (2 x 9 x tan 16 graus) = 0,37.
        // Móveis e paredes cortadas entre a câmera e o Daniel ficam semitransparentes (OcclusionFader); a profundidade de campo
        // (Volume, Bokeh) foca na distância da câmera, ou seja, no Daniel.
        public const float CameraYaw = -45f;
        public const float CameraPitch = 18f;
        public const float CameraFieldOfView = 32f;
        public const float CameraDistance = 9f;
        public const string RootName = "Loc01_Casa";
        public const string CameraName = "CameraPrincipal";
        public const string InteriorTriggerName = "AreaInterior";
        public const string FurnitureName = "Moveis";

        [MenuItem("Game/Locais/Montar Loc01 (casa Santa Aurora)")]
        public static void BuildAndSave()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildInto(scene);
            Loc01LightingBuilder.RaiseAdditionalShadowResolution();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Loc01HouseBuilder: cena salva em " + ScenePath);
        }

        /// <summary>Constrói tudo na cena dada, sem salvar. Muda RenderSettings (quem chama restaura, se precisar).</summary>
        public static void BuildInto(Scene scene)
        {
            SceneManager.SetActiveScene(scene);
            // Importa os FBX/texturas novos antes de usar (o builder funciona já na 1ª execução)
            Loc01Props.PrepareAll();

            // Materiais PBR (reboco, parquet, ladrilho, grama, telha) com tiling em metros
            var m = Loc01Materials.Create();

            var root = new GameObject(RootName).transform;

            Loc01YardBuilder.Build(root, m);
            var structure = Loc01StructureBuilder.Build(root, m);
            var facade = Loc01FacadeBuilder.Build(root, m);
            var stair = Loc01StairBuilder.Build(root, m);
            var upper = Loc01UpperBuilder.Build(root, m);
            BuildFurniture(root, m, structure, facade);

            var daniel = Loc01DanielBuilder.Build(root);
            var bruna = Loc01BrunaBuilder.Build(root);
            Loc01GustavoBuilder.Build(root);
            var cam = BuildCamera(root, daniel.transform);
            var moveis = root.Find(FurnitureName);
            AddOcclusionFader(cam, daniel.transform, moveis, facade, structure, upper);
            Loc01LightingBuilder.Build(root);
            Loc01PostFxBuilder.Build(root);
            BuildFacadeToggle(root, facade, structure, upper, stair, daniel.transform);
            Loc01PrologueBuilder.Build(root, moveis, cam, daniel, bruna); // prólogo jogável: começa sozinho ao dar Play
        }

        /// <summary>Móveis do térreo (cozinha e sala) e decoração, num grupo só.</summary>
        static void BuildFurniture(Transform root, Loc01Materials m, Loc01StructureBuilder.Result structure, Loc01FacadeBuilder.Result facade)
        {
            var moveis = Loc01Util.Group(FurnitureName, root);
            Loc01KitchenBuilder.Build(moveis, m);
            Loc01LivingBuilder.Build(moveis, m);
            Loc01DecorBuilder.BuildWestWindows(root, moveis, m);
            Loc01DecorBuilder.BuildWallDecor(moveis);
            Loc01DetailBuilder.Build(moveis, m, structure.EastWallVisual.transform, structure.EastWallLow.transform, facade.FrontFull.transform, facade.FrontCut.transform);
        }

        static Camera BuildCamera(Transform parent, Transform target)
        {
            var go = new GameObject(CameraName);
            go.tag = "MainCamera";
            go.transform.SetParent(parent, false);
            var rotation = Quaternion.Euler(CameraPitch, CameraYaw, 0f);
            var focus = target.position + new Vector3(0f, 0.8f, 0f);
            go.transform.SetPositionAndRotation(focus - rotation * Vector3.forward * CameraDistance, rotation);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = false;
            cam.fieldOfView = CameraFieldOfView;
            cam.nearClipPlane = 1f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.Skybox; // pôr do sol; abaixo do horizonte vira o tom âmbar do chão do céu, nunca preto
            cam.backgroundColor = Loc01LightingBuilder.FogColor;
            var data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.renderShadows = true;
            var follow = go.AddComponent<FollowCamera>();
            var so = new SerializedObject(follow);
            so.FindProperty("target").objectReferenceValue = target;
            so.FindProperty("distance").floatValue = CameraDistance;
            so.ApplyModifiedPropertiesWithoutUndo();
            return cam;
        }

        /// <summary>Candidatos a tapar o Daniel: móveis e as paredes da frente (cortadas ou inteiras, térreo e 2º andar). A escada NÃO é candidata: fica opaca, colada na parede oeste.</summary>
        static void AddOcclusionFader(Camera cam, Transform target, Transform moveis, Loc01FacadeBuilder.Result facade, Loc01StructureBuilder.Result structure, Loc01UpperBuilder.Result upper)
        {
            var fader = cam.gameObject.AddComponent<OcclusionFader>();
            var so = new SerializedObject(fader);
            so.FindProperty("target").objectReferenceValue = target;
            var roots = new[] { moveis, facade.FrontFull.transform, facade.FrontCut.transform, structure.EastWallVisual.transform, structure.EastWallLow.transform, upper.Front.transform, upper.FrontCut.transform };
            SetArray(so.FindProperty("candidateRoots"), roots);
            var fridge = moveis.Find(Loc01KitchenBuilder.FridgeName);
            var fridgeRenderers = fridge != null ? fridge.GetComponentsInChildren<MeshRenderer>(true) : new MeshRenderer[0];
            var extra = so.FindProperty("extraTargets");
            extra.arraySize = fridgeRenderers.Length;
            for (int i = 0; i < fridgeRenderers.Length; i++) extra.GetArrayElementAtIndex(i).objectReferenceValue = fridgeRenderers[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(SerializedProperty prop, Transform[] items)
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        // Trigger do interior: casa inteira nos dois andares (x -12,2..2,2; z -5,2..5,2; y 0..6,4)
        static void BuildFacadeToggle(Transform parent, Loc01FacadeBuilder.Result facade, Loc01StructureBuilder.Result structure, Loc01UpperBuilder.Result upper, Loc01StairBuilder.Result stair, Transform player)
        {
            var go = new GameObject(InteriorTriggerName);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(-5f, 3.2f, 0f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(14.4f, 6.4f, 10.4f);
            var toggle = go.AddComponent<HouseFacadeToggle>();
            var so = new SerializedObject(toggle);
            SetArray(so.FindProperty("roof"), new[] { facade.Roof });
            SetArray(so.FindProperty("groundFront"), new[] { facade.FrontFull, structure.EastWallVisual });
            SetArray(so.FindProperty("groundFrontCut"), new[] { facade.FrontCut, structure.EastWallLow });
            SetArray(so.FindProperty("upperFloor"), new[] { upper.Base, stair.UpperGuard.gameObject }); // o guarda-corpo do vão é do 2º andar
            so.FindProperty("player").objectReferenceValue = player;
            SetArray(so.FindProperty("upperFront"), new[] { upper.Front });
            SetArray(so.FindProperty("upperFrontCut"), new[] { upper.FrontCut });
            so.ApplyModifiedPropertiesWithoutUndo();
            toggle.SetLevel(HouseLevel.Outside); // estado inicial gravado na cena: fora da casa
        }

        static void SetArray(SerializedProperty prop, GameObject[] items)
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
