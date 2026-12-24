using Game.Characters;
using Game.Prologue;
using Game.Props;
using Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Editor
{
    /// <summary>Berço, móbile, caixa e cartela na Loc01, com o CribDirector e o BoxDirector encadeados depois da pintura.</summary>
    public static class Loc01CribStageBuilder
    {
        public const string TitleName = "CartelaFim", RestartName = "VoltarAoComeco";
        const float Y0 = Loc01Util.UpperFloorY, Floor = Y0 + 0.03f;

        public static readonly Vector3 AssemblySpot = new Vector3(0.55f, Y0, 1.75f);
        public static readonly Vector3 BrunaSpot = new Vector3(-0.45f, Floor, 0.85f);
        public static Vector3 WindowGoal => new Vector3(Loc01NurseryBuilder.WindowX, Y0, Loc01Plan.Nursery.yMax - 0.33f);
        // SUPOSIÇÃO: a parede "que se vê da porta" é a oeste, já que a janela é a norte
        public static Vector3 WallGoal => new Vector3(Loc01Plan.Nursery.xMin + 0.32f, Y0, 1.85f); // a parede oeste, que se vê da porta
        public const float WindowRadius = 0.45f, WallRadius = 0.5f;

        // Peças soltas no chão (cabeceira e pé deitados, grades deitadas, colchão)
        static readonly Vector3[] Loose =
        {
            new Vector3(1.25f, Y0 + 0.04f, 2.75f), new Vector3(0.3f, Y0 + 0.04f, 2.75f), new Vector3(1.15f, Y0 + 0.04f, 1.15f),
            new Vector3(-0.22f, Y0 + 0.06f, 2.05f), new Vector3(0.12f, Y0 + 0.04f, 1.1f),
        };
        static readonly Vector3[] LooseEuler = { new Vector3(0f, 0f, 90f), new Vector3(0f, 0f, -90f), new Vector3(90f, 0f, 0f), Vector3.zero, new Vector3(90f, 0f, 0f) };

        public static void Build(Transform root, GameObject chapterObject, PaintDirector paint, GameObject daniel, GameObject bruna)
        {
            var upper = root.Find(Loc01UpperBuilder.UpperFloorName);
            var m = Loc01Materials.Create();
            var crib = Loc01CribBuilder.Build(upper, m, out var pieces, out var screws);
            crib.position = AssemblySpot;

            var mobile = Loc01MobileBuilder.Build(crib, m);
            mobile.localPosition = new Vector3(-0.5f, 0.88f, 0f);
            var leftover = Loc01CribBuilder.Screw(upper, Vector3.zero, Vector3.up, m);
            leftover.name = Loc01CribBuilder.LeftoverName;
            leftover.position = AssemblySpot + new Vector3(0.35f, 0.015f, -0.45f);
            leftover.localScale = Vector3.one * 1.3f;

            var cold = upper.Find(Loc01NurseryBuilder.ColdName);
            var box = Loc01BabyBoxBuilder.Build(cold, m);
            box.position = new Vector3(0.35f, Y0, 1.2f);
            box.rotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f); // o nome virado para a câmera

            var fade = root.GetComponentInChildren<ScreenFade>(true);
            var serif = Loc01PrologueArt.LoadFont(Loc01PrologueArt.SerifFont);
            var title = Card(fade.transform, TitleName, serif, 64, 0.5f, BoxDirector.Title);
            var restart = Card(fade.transform, RestartName, serif, 28, 0.22f, BoxDirector.RestartPrompt);

            var cribStage = chapterObject.AddComponent<CribDirector>();
            var boxStage = chapterObject.AddComponent<BoxDirector>();
            var shared = new SerializedObject(paint);
            foreach (var stage in new StageDirector[] { cribStage, boxStage })
            {
                var copy = new SerializedObject(stage);
                foreach (var field in new[] { "director", "runner", "presenter", "hud", "fade", "follow", "nursery", "daniel", "bruna" })
                    copy.FindProperty(field).objectReferenceValue = shared.FindProperty(field).objectReferenceValue;
                copy.ApplyModifiedPropertiesWithoutUndo();
            }
            shared.FindProperty("next").objectReferenceValue = cribStage;
            shared.ApplyModifiedPropertiesWithoutUndo();

            var so = new SerializedObject(cribStage);
            so.FindProperty("next").objectReferenceValue = boxStage;
            so.FindProperty("crib").objectReferenceValue = crib;
            Refs(so, "pieces", pieces);
            Refs(so, "screws", screws);
            Vectors(so, "assembled", Loc01CribBuilder.Assembled);
            Vectors(so, "loosePosition", Loose);
            Vectors(so, "looseEuler", LooseEuler);
            so.FindProperty("leftover").objectReferenceValue = leftover.gameObject;
            so.FindProperty("mobile").objectReferenceValue = mobile.GetComponent<Spin>();
            so.FindProperty("assemblySpot").vector3Value = AssemblySpot;
            so.FindProperty("brunaSpot").vector3Value = BrunaSpot;
            so.FindProperty("windowGoal").vector3Value = WindowGoal;
            so.FindProperty("wallGoal").vector3Value = WallGoal;
            so.FindProperty("windowRadius").floatValue = WindowRadius;
            so.FindProperty("wallRadius").floatValue = WallRadius;
            so.FindProperty("room").rectValue = Loc01Plan.Nursery;
            var furniture = so.FindProperty("furniture");
            furniture.arraySize = 1;
            furniture.GetArrayElementAtIndex(0).rectValue = Loc01NurseryBuilder.EmptyBox;
            so.FindProperty("cribHalf").vector2Value = Loc01CribBuilder.Half;
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(boxStage);
            so.FindProperty("cribStage").objectReferenceValue = cribStage;
            so.FindProperty("box").objectReferenceValue = box.GetComponent<TapedBox>();
            Refs(so, "panelSpots", PanelSpots(root));
            so.FindProperty("cribSpot").vector3Value = WallGoal;
            // SUPOSIÇÃO: onde cada um fica na cena 7
            so.FindProperty("danielSpot").vector3Value = new Vector3(0.3f, Floor, 1.75f);
            so.FindProperty("brunaSpot").vector3Value = new Vector3(1.1f, Floor, 2.65f); // de pé, longe dele
            foreach (var (field, who) in new[] { ("daniel", daniel), ("bruna", bruna) }) // as folhas de agora são as de casa
            {
                var animator = who.GetComponent<SheetAnimator>();
                so.FindProperty(field + "Idle").objectReferenceValue = animator.IdleSheet;
                so.FindProperty(field + "Walk").objectReferenceValue = animator.WalkSheet;
            }
            so.FindProperty("title").objectReferenceValue = title;
            so.FindProperty("restart").objectReferenceValue = restart;
            so.ApplyModifiedPropertiesWithoutUndo();

            title.gameObject.SetActive(false);
            restart.gameObject.SetActive(false);
            mobile.gameObject.SetActive(false);
            leftover.gameObject.SetActive(false);
            crib.gameObject.SetActive(false);
        }

        /// <summary>
        /// Grava o móbile e a caixa como prefabs e liga a cena a eles. Só o BuildAndSave chama: montar num teste não grava assets.
        /// O prefab fica na origem e ligado; o que a cena muda (lugar, desligado) vira ajuste da instância.
        /// </summary>
        public static void SavePrefabs(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var (name, path) in new[] { (Loc01MobileBuilder.Name, Loc01MobileBuilder.PrefabPath), (Loc01BabyBoxBuilder.Name, Loc01BabyBoxBuilder.PrefabPath) })
                foreach (var rootObject in scene.GetRootGameObjects())
                    foreach (var t in rootObject.GetComponentsInChildren<Transform>(true))
                    {
                        if (t.name != name) continue;
                        var (position, rotation, active) = (t.localPosition, t.localRotation, t.gameObject.activeSelf);
                        t.localPosition = Vector3.zero;
                        t.localRotation = Quaternion.identity;
                        t.gameObject.SetActive(true);
                        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                        PrefabUtility.SaveAsPrefabAssetAndConnect(t.gameObject, path, InteractionMode.AutomatedAction);
                        t.localPosition = position;
                        t.localRotation = rotation;
                        t.gameObject.SetActive(active);
                    }
        }

        /// <summary>As peças desmontadas, de pé encostadas na parede oeste.</summary>
        static Transform[] PanelSpots(Transform root)
        {
            float wall = Loc01Plan.Nursery.xMin;
            var poses = new (Vector3 at, Quaternion turn)[]
            {
                (new Vector3(wall + 0.04f, Y0 + 0.43f, 1.2f), Quaternion.identity),
                (new Vector3(wall + 0.04f, Y0 + 0.43f, 2.75f), Quaternion.identity),
                (new Vector3(wall + 0.08f, Y0 + 0.27f, 2f), Quaternion.Euler(0f, 90f, 0f)),
                (new Vector3(wall + 0.25f, Y0 + 0.24f, 2.05f), Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(90f, 0f, 0f)),
                (new Vector3(wall + 0.14f, Y0 + 0.27f, 1.95f), Quaternion.Euler(0f, 90f, 0f)),
            };
            var spots = new Transform[poses.Length];
            for (int i = 0; i < spots.Length; i++)
            {
                spots[i] = Loc01Util.Group("PainelEncostado" + i, root);
                spots[i].SetPositionAndRotation(poses[i].at, poses[i].turn);
            }
            return spots;
        }

        static Text Card(Transform canvas, string name, Font font, int size, float y, string text)
        {
            var t = Loc01PrologueUiBuilder.Text(canvas, name, font, size, new Color(0.9f, 0.88f, 0.84f), TextAnchor.MiddleCenter, new Vector2(0f, y), new Vector2(1f, y), new Vector2(0f, -60f), new Vector2(0f, 60f));
            t.text = text;
            return t;
        }

        static void Refs(SerializedObject so, string field, Object[] values)
        {
            var list = so.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        static void Vectors(SerializedObject so, string field, Vector3[] values)
        {
            var list = so.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).vector3Value = values[i];
        }
    }
}
