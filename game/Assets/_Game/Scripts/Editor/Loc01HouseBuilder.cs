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
    /// Monta a Loc01 (casa do Daniel em Santa Aurora) numa cena e salva. Medidas em Loc01Plan
    /// (as coordenadas "do Godot" têm o z invertido). Estrutura, fachada, 2º andar, escada, quintal (churrasco, mesa, cenário), luz, pós-processamento, Daniel e Bruna ficam em builders próprios.
    /// </summary>
    public static class Loc01HouseBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/Locations/Loc01_CasaSantaAurora.unity";

        // Câmera baixa e perto, no jeito do Enigma do Medo: lente mais aberta e mais próxima (FOV 46, 6 m, pitch 22) para a perspectiva
        // mostrar o volume dos móveis; o Daniel (sprite de 1,89 m) ocupa ~37% da altura da tela: 1,89 / (2 x 6 x tan 23 graus) = 0,37.
        // Móveis e paredes cortadas entre a câmera e o Daniel ficam semitransparentes (OcclusionFader); a profundidade de campo
        // (Volume, Bokeh) foca na distância da câmera, ou seja, no Daniel.
        // Dentro de casa a câmera chega mais perto e inclina um grau a mais: não aparece céu acima das paredes de 3 m
        public const float IndoorCameraDistance = 5f;
        public const float IndoorCameraPitch = 23f;
        public const float CameraYaw = -45f;
        public const float CameraPitch = 22f;
        public const float CameraFieldOfView = 46f;
        public const float CameraDistance = 6f;
        public const string RootName = "Loc01_Casa";
        public const string CameraName = "CameraPrincipal";
        public const string InteriorTriggerName = "AreaInterior";
        public const string FurnitureName = "Moveis";

        [MenuItem("Game/Locais/Montar Loc01 (casa Santa Aurora)")]
        public static void BuildAndSave()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildInto(scene);
            Loc01CribStageBuilder.SavePrefabs(scene);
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
            Loc01MeshCache.Reload();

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
            Loc01Finish.Apply(moveis, upper.Rooms); // quinas chanfradas nos móveis dos dois andares
            Loc01PostFxBuilder.Build(root);
            BuildFacadeToggle(root, facade, structure, upper, stair, daniel.transform);
            Loc01PrologueBuilder.Build(root, moveis, cam, daniel, bruna); // prólogo jogável: começa sozinho ao dar Play
            Loc01GuestsBuilder.Build(root, root.Find(Loc01PrologueBuilder.DialogueName).GetComponent<Yarn.Unity.DialogueRunner>());
            Loc01ChapterBuilder.Build(root, moveis, cam, daniel, bruna); // cenas 3 a 5 (usa quem os builders acima puseram)
        }

        /// <summary>Móveis do térreo (cozinha e sala) e decoração, num grupo só.</summary>
        static void BuildFurniture(Transform root, Loc01Materials m, Loc01StructureBuilder.Result structure, Loc01FacadeBuilder.Result facade)
        {
            var moveis = Loc01Util.Group(FurnitureName, root);
            Loc01KitchenBuilder.Build(moveis, m);
            Loc01LivingBuilder.Build(moveis, m);
            Loc01DecorBuilder.BuildWestWindows(root, m);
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
            cam.nearClipPlane = 0.3f;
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
            var min = so.FindProperty("focusMin");
            min.vector3Value = new Vector3(Loc01Plan.WestX - 1f, min.vector3Value.y, min.vector3Value.z); // a casa começa em x = -8
            so.ApplyModifiedPropertiesWithoutUndo();
            return cam;
        }

        /// <summary>Candidatos a tapar o Daniel: móveis (dos dois andares) e as paredes da frente (cortadas ou inteiras, térreo e 2º andar). A escada NÃO é candidata: fica opaca, colada na parede oeste.</summary>
        static void AddOcclusionFader(Camera cam, Transform target, Transform moveis, Loc01FacadeBuilder.Result facade, Loc01StructureBuilder.Result structure, Loc01UpperBuilder.Result upper)
        {
            var fader = cam.gameObject.AddComponent<OcclusionFader>();
            var so = new SerializedObject(fader);
            so.FindProperty("target").objectReferenceValue = target;
            SetArray(so.FindProperty("vanishRoots"), new Object[] { upper.Doors }); // porta na frente do Daniel some de vez
            var roots = new System.Collections.Generic.List<Transform> { moveis, facade.FrontFull.transform, facade.FrontCut.transform, structure.EastWallVisual.transform, structure.EastWallLow.transform, upper.Front.transform, upper.FrontCut.transform };
            roots.AddRange(upper.Rooms); // móveis do 2º andar: os cômodos são apertados
            roots.Add(upper.Doors);      // cada porta com o batente é uma peça; as divisórias (1 m) ficam opacas
            SetArray(so.FindProperty("candidateRoots"), roots.ToArray());
            so.FindProperty("backZoneZ").floatValue = Loc01Plan.FaderBackZ;
            so.FindProperty("backZoneX").floatValue = Loc01Plan.FaderBackX;
            var fridge = moveis.Find(Loc01KitchenBuilder.FridgeName);
            var fridgeRenderers = fridge != null ? fridge.GetComponentsInChildren<MeshRenderer>(true) : new MeshRenderer[0];
            var extra = so.FindProperty("extraTargets");
            extra.arraySize = fridgeRenderers.Length;
            for (int i = 0; i < fridgeRenderers.Length; i++) extra.GetArrayElementAtIndex(i).objectReferenceValue = fridgeRenderers[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Trigger do interior: casa inteira nos dois andares (0,2 m além das paredes; y 0..6,4)
        static void BuildFacadeToggle(Transform parent, Loc01FacadeBuilder.Result facade, Loc01StructureBuilder.Result structure, Loc01UpperBuilder.Result upper, Loc01StairBuilder.Result stair, Transform player)
        {
            var go = new GameObject(InteriorTriggerName);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(Loc01Plan.CenterX, 3.2f, Loc01Plan.CenterZ);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(Loc01Plan.Width + 0.4f, 6.4f, Loc01Plan.Depth + 0.4f);
            var toggle = go.AddComponent<HouseFacadeToggle>();
            var ambient = new SerializedObject(go.AddComponent<InteriorAmbient>());
            ambient.FindProperty("outsideSky").colorValue = Loc01LightingBuilder.OutsideSky;
            ambient.FindProperty("outsideEquator").colorValue = Loc01LightingBuilder.OutsideEquator;
            ambient.FindProperty("outsideGround").colorValue = Loc01LightingBuilder.OutsideGround;
            ambient.FindProperty("insideSky").colorValue = Loc01LightingBuilder.InsideSky;
            ambient.FindProperty("insideEquator").colorValue = Loc01LightingBuilder.InsideEquator;
            ambient.FindProperty("insideGround").colorValue = Loc01LightingBuilder.InsideGround;
            ambient.ApplyModifiedPropertiesWithoutUndo();
            var so = new SerializedObject(toggle);
            SetArray(so.FindProperty("roof"), new[] { facade.Roof });
            SetArray(so.FindProperty("groundFront"), new[] { facade.FrontFull, structure.EastWallVisual, FindDeep(parent, Loc01YardScenery.WallAttachmentsName) });
            SetArray(so.FindProperty("groundFrontCut"), new[] { facade.FrontCut, structure.EastWallLow });
            SetArray(so.FindProperty("upperFloor"), new[] { upper.Base, stair.UpperGuard.gameObject }); // o guarda-corpo do vão é do 2º andar
            so.FindProperty("player").objectReferenceValue = player;
            SetArray(so.FindProperty("upperFront"), new[] { upper.Front });
            SetArray(so.FindProperty("upperFrontCut"), new[] { upper.FrontCut });
            // desempenho: o que o 2º andar não mostra do térreo não é desenhado, e luz com sombra do outro andar (a laje a barra) é desligada
            SetArray(so.FindProperty("groundInterior"), new[] { parent.Find(FurnitureName).gameObject });
            var shadowed = System.Array.FindAll(parent.GetComponentsInChildren<Light>(true), l => l.type != LightType.Directional && l.shadows != LightShadows.None);
            // só as da casa: as do quintal (brasa) continuam acesas com o Daniel no 2º andar
            SetArray(so.FindProperty("groundLights"), System.Array.FindAll(shadowed, l => l.transform.position.y < Loc01Util.UpperFloorY && InsideHouse(l.transform.position)));
            SetArray(so.FindProperty("upperLights"), System.Array.FindAll(shadowed, l => l.transform.position.y > Loc01Util.UpperFloorY));
            so.ApplyModifiedPropertiesWithoutUndo();
            var follow = new SerializedObject(parent.Find(CameraName).GetComponent<FollowCamera>());
            follow.FindProperty("house").objectReferenceValue = toggle;
            follow.FindProperty("indoorDistance").floatValue = IndoorCameraDistance;
            follow.FindProperty("indoorPitch").floatValue = IndoorCameraPitch;
            follow.ApplyModifiedPropertiesWithoutUndo();
            var warmUp = new SerializedObject(parent.Find(CameraName).gameObject.AddComponent<SceneWarmUp>());
            warmUp.FindProperty("house").objectReferenceValue = toggle;
            warmUp.ApplyModifiedPropertiesWithoutUndo();
            toggle.SetLevel(HouseLevel.Outside); // estado inicial gravado na cena: fora da casa
        }

        static bool InsideHouse(Vector3 p) => p.x >= Loc01Plan.WestX && p.x <= Loc01Plan.EastX && p.z >= Loc01Plan.FrontZ && p.z <= Loc01Plan.BackZ;

        static GameObject FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t.gameObject;
            throw new System.InvalidOperationException("Grupo não montado: " + name);
        }

        static void SetArray(SerializedProperty prop, Object[] items)
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
