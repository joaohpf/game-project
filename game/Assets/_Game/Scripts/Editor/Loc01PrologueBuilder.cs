using Game.Characters;
using Game.Dialogue;
using Game.Prologue;
using Game.Props;
using Game.Story;
using UnityEditor;
using UnityEngine;
using Yarn.Unity;

namespace Game.Editor
{
    /// <summary>
    /// Prólogo (cenas 1 e 2) na Loc01: UI, Yarn Spinner (DialogueRunner + apresentador próprio + StoryVariableStorage),
    /// examinar em 3D, brilho dos 3 objetos da mesa, alvos de interação, a Bruna com SpriteWalker e o PrologueDirector que liga tudo.
    /// </summary>
    public static class Loc01PrologueBuilder
    {
        public const string DirectorName = "PrologueDirector";
        public const string DialogueName = "Dialogo";
        public const string EastDoorName = "EntradaPortaLeste";
        public const string YarnProjectPath = "Assets/_Game/Dialogue/WhileISleep.yarnproject";
        public static readonly Vector3 EastDoorEntry = new Vector3(3.0f, 0.03f, 0f);

        public static PrologueDirector Build(Transform root, Transform moveis, Camera cam, GameObject daniel, GameObject bruna)
        {
            var ui = Loc01PrologueUiBuilder.Build(root);
            var examine = Loc01ExamineBuilder.Build(root, cam, ui.Vignette);
            var dialogue = BuildDialogue(root, ui);

            var fridge = moveis.Find(Loc01KitchenBuilder.FridgeName);
            var badge = moveis.Find("Distintivo");
            var phone = moveis.Find("Celular");
            var photo = moveis.Find("FotoMexico2023");
            var glows = new[] { Glow(badge, PrologueTarget.Badge), Glow(phone, PrologueTarget.Phone), Glow(photo, PrologueTarget.Photo) };

            var fridgeTarget = new GameObject("AlvoGeladeira").transform;
            fridgeTarget.SetParent(moveis, false);
            fridgeTarget.position = Loc01Plan.FridgeTarget;
            var fridgePoint = fridgeTarget.gameObject.AddComponent<PrologueTargetPoint>();
            Set(fridgePoint, "kind", (int)PrologueTarget.Fridge);

            var entry = new GameObject(EastDoorName).transform;
            entry.SetParent(root, false);
            entry.position = EastDoorEntry;

            var walker = bruna.GetComponent<SpriteWalker>(); // criado no BuildStatic
            var yardSpot = new GameObject("PontoBrunaQuintal").transform;
            yardSpot.SetParent(root, false);
            yardSpot.position = bruna.transform.position;

            var go = new GameObject(DirectorName);
            go.transform.SetParent(root, false);
            var director = go.AddComponent<PrologueDirector>();
            var so = new SerializedObject(director);
            so.FindProperty("runner").objectReferenceValue = dialogue.Runner;
            so.FindProperty("storage").objectReferenceValue = dialogue.Storage;
            so.FindProperty("presenter").objectReferenceValue = dialogue.Presenter;
            so.FindProperty("hud").objectReferenceValue = ui.Hud;
            so.FindProperty("daniel").objectReferenceValue = daniel.GetComponent<DanielController>();
            so.FindProperty("examine").objectReferenceValue = examine.View;
            so.FindProperty("fridgeDoor").objectReferenceValue = fridge.GetComponent<HingedDoor>();
            so.FindProperty("beerInFridge").objectReferenceValue = fridge.Find(Loc01KitchenBuilder.FridgeBeerName).gameObject;
            so.FindProperty("heldBeer").objectReferenceValue = Loc01HeldBeerBuilder.Build(daniel);
            so.FindProperty("bruna").objectReferenceValue = walker;
            so.FindProperty("brunaYardSpot").objectReferenceValue = yardSpot;
            so.FindProperty("eastDoorEntry").objectReferenceValue = entry;
            so.FindProperty("livingRoomMinX").floatValue = Loc01Plan.KitchenLivingX;
            var notes = fridge.Find(Loc01KitchenBuilder.FridgeUpperHingeName + "/" + Loc01FridgeNotes.GroupName);
            so.FindProperty("notes").objectReferenceValue = notes;
            SetObjects(so.FindProperty("noteSheets"), new Object[] { notes.Find(Loc01FridgeNotes.ListName), notes.Find(Loc01FridgeNotes.CardName), notes.Find(Loc01FridgeNotes.BillName) });
            so.FindProperty("badge").objectReferenceValue = badge;
            so.FindProperty("phone").objectReferenceValue = phone;
            so.FindProperty("photoPrototype").objectReferenceValue = examine.PhotoPrototype;
            var points = new[] { fridgePoint, badge.GetComponent<PrologueTargetPoint>(), phone.GetComponent<PrologueTargetPoint>(), photo.GetComponent<PrologueTargetPoint>() };
            foreach (var point in points)
            {
                var floor = new SerializedObject(point);
                floor.FindProperty("upperFloorY").floatValue = Loc01Util.UpperFloorY;
                floor.ApplyModifiedPropertiesWithoutUndo();
            }
            SetObjects(so.FindProperty("targets"), points);
            SetObjects(so.FindProperty("glows"), glows);
            var arrow = Loc01DetailProps.BuildArrow(root, ui.SelectionLabel);
            so.FindProperty("arrow").objectReferenceValue = arrow;
            so.FindProperty("outline").objectReferenceValue = Loc01DetailProps.BuildOutline(arrow.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();
            return director;
        }

        class DialogueParts
        {
            public DialogueRunner Runner;
            public StoryVariableStorage Storage;
            public PrologueDialoguePresenter Presenter;
        }

        static DialogueParts BuildDialogue(Transform root, Loc01PrologueUiBuilder.Result ui)
        {
            AssetDatabase.ImportAsset(YarnProjectPath, ImportAssetOptions.ForceUpdate); // um .yarn novo nem sempre reimporta o projeto
            var project = AssetDatabase.LoadAssetAtPath<YarnProject>(YarnProjectPath);
            if (project == null) throw new System.InvalidOperationException("Yarn Project não importado: " + YarnProjectPath + " (confira o Console por erros nos .yarn)");
            var go = new GameObject(DialogueName);
            go.transform.SetParent(root, false);
            var storage = go.AddComponent<StoryVariableStorage>();
            var runner = go.AddComponent<DialogueRunner>();
            var presenter = go.AddComponent<PrologueDialoguePresenter>();

            var pso = new SerializedObject(presenter);
            pso.FindProperty("runner").objectReferenceValue = runner;
            pso.FindProperty("box").objectReferenceValue = ui.Box;
            pso.FindProperty("choices").objectReferenceValue = ui.Choices;
            pso.ApplyModifiedPropertiesWithoutUndo();

            var rso = new SerializedObject(runner);
            rso.FindProperty("yarnProject").objectReferenceValue = project;
            rso.FindProperty("variableStorage").objectReferenceValue = storage;
            var list = rso.FindProperty("dialoguePresenters");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = presenter;
            rso.ApplyModifiedPropertiesWithoutUndo();
            return new DialogueParts { Runner = runner, Storage = storage, Presenter = presenter };
        }

        /// <summary>Brilho leve e alvo de interação num objeto da mesa. Liga a emissão nos materiais dos renderers (cor de emissão preta = sem efeito nos outros).</summary>
        static PulseGlow Glow(Transform target, PrologueTarget kind)
        {
            foreach (var r in target.GetComponentsInChildren<Renderer>())
                foreach (var mat in r.sharedMaterials)
                    if (mat != null)
                    {
                        Loc01Materials.EnableEmission(mat);
                    }
            var point = target.gameObject.AddComponent<PrologueTargetPoint>();
            Set(point, "kind", (int)kind);
            Set(point, "radius", 1.2f);
            var glow = target.gameObject.AddComponent<PulseGlow>();
            var aura = Loc01DetailProps.BuildAura(target, 1.0f, 0.3f);
            var glowSo = new SerializedObject(glow);
            glowSo.FindProperty("aura").objectReferenceValue = aura;
            glowSo.ApplyModifiedPropertiesWithoutUndo();
            return glow;
        }

        static void Set(Object o, string field, int value)
        {
            var so = new SerializedObject(o);
            so.FindProperty(field).enumValueIndex = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Set(Object o, string field, float value)
        {
            var so = new SerializedObject(o);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetObjects(SerializedProperty prop, Object[] items)
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
