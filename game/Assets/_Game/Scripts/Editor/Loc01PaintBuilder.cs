using Game.Cameras;
using Game.Characters;
using Game.Dialogue;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Yarn.Unity;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>Cena 6 na Loc01: quartinho com os estados, as três paredes pintáveis, balde, rolo, pincel, respingo e o PaintDirector.</summary>
    public static class Loc01PaintBuilder
    {
        public const string WallName = "ParedePintavel", PaintedName = "ParedesPintadas", BucketName = "BaldeTinta", RollerName = "RoloCursor";
        public const string BrushName = "PincelDaBruna", FloorRollerName = "RoloCaido", SplashName = "RespingoTinta";
        const string EmptyPaintPath = "Assets/_Game/Art/Environments/Loc01/Tex/pintura_vazia.png";
        const string Characters = "Assets/_Game/Art/Characters/";
        public const string DanielSheet = Characters + "SPR_Daniel_Tinta.png", NoseSheet = Characters + "SPR_Daniel_TintaNariz.png";
        public const string BrunaSheet = Characters + "SPR_Bruna_Tinta.png";
        const float Y0 = Loc01Util.UpperFloorY, Base = 0.2f; // a tinta começa acima do rodapé
        const float TallWall = 1.9f;                         // parede cortada: altura pintada no enquadramento

        public static PaintDirector Build(Transform root, GameObject chapterObject, Camera cam, GameObject daniel, GameObject bruna)
        {
            var upper = root.Find(Loc01UpperBuilder.UpperFloorName);
            var m = Loc01Materials.Create();
            var r = Loc01Plan.Nursery;
            var parts = Loc01NurseryBuilder.Build(upper, m);
            var painting = parts.Painting;
            var paint = Loc01Util.Group(PaintedName, upper);
            float low = Loc01Util.LowCutHeight - Base, cut = Loc01Util.CutHeight - Base, north = Loc01UpperBuilder.WallH - Base - 0.02f;
            // SUPOSIÇÃO: as três paredes são a norte, a oeste (divisória) e a leste; a leste só se vê por dentro no enquadramento
            var walls = new[]
            {
                Wall(paint, m, 1, new Vector3(r.xMin, Y0 + Base, r.yMax), Vector3.forward, new Vector2(r.width, north), north, false),
                Wall(paint, m, 2, new Vector3(r.xMin, Y0 + Base, r.yMin), Vector3.left, new Vector2(r.height, TallWall), low, true),
                Wall(paint, m, 3, new Vector3(r.xMax, Y0 + Base, r.yMax), Vector3.right, new Vector2(r.height, TallWall), cut, true),
            };
            var nursery = BuildStates(upper, paint.gameObject, parts);
            KeepWindow(walls[0], parts.Window);
            AddUpperLights(root, parts.Sun);
            AddUpperLights(root, parts.Cold); // apaga com as outras do 2º andar quando o Daniel está no térreo

            var bucket = Loc01Props.Place("wooden_bucket_01", painting.transform, BucketName, new Vector3(r.center.x, Y0, r.center.y), 0f, 0.3f);
            P.Cyl(bucket, "Tinta", 0f, 0.23f, 0f, 0.1f, 0.006f, m.PaintYellow);
            var roller = BuildRoller(root, RollerName, m);
            var fallen = BuildRoller(root, FloorRollerName, m);
            fallen.SetPositionAndRotation(Loc01NurseryBuilder.DanielStart, Quaternion.identity);
            var brush = BuildBrush(bruna.transform, m);

            var director = root.GetComponentInChildren<PrologueDirector>(true);
            var go = chapterObject.AddComponent<PaintDirector>();
            var so = new SerializedObject(go);
            void Ref(string field, Object value) => so.FindProperty(field).objectReferenceValue = value;
            var dialogue = root.Find(Loc01PrologueBuilder.DialogueName);
            Ref("director", director);
            Ref("runner", dialogue.GetComponent<DialogueRunner>());
            Ref("presenter", dialogue.GetComponent<PrologueDialoguePresenter>());
            Ref("hud", root.GetComponentInChildren<HudTextView>(true));
            Ref("fade", root.GetComponentInChildren<ScreenFade>(true));
            Ref("follow", cam.GetComponent<FollowCamera>());
            Ref("nursery", nursery);
            Ref("daniel", daniel.GetComponent<DanielController>());
            Ref("bruna", bruna.GetComponent<SpriteWalker>());
            Ref("bucket", bucket);
            Ref("rollerCursor", roller);
            Ref("danielStart", Spot(root, "PontoQuartinhoDaniel", Loc01NurseryBuilder.DanielStart));
            Ref("brunaSeat", Spot(root, "PontoBanquinhoBruna", Loc01NurseryBuilder.BrunaSeat));
            Ref("brush", brush);
            Ref("floorRoller", fallen.gameObject);
            Ref("splash", BuildSplash(root, m));
            Ref("kissSpot", Spot(root, "PontoDoBeijo", Loc01NurseryBuilder.DanielStart));
            foreach (var (field, sheet) in new[] { ("daniel", DanielSheet), ("nose", NoseSheet), ("bruna", BrunaSheet) })
            {
                Ref(field + "Idle", Loc01SpriteCharacter.ConfigureSheet(Loc01SpriteCharacter.IdleSheetPath(sheet)));
                Ref(field + "Walk", Loc01SpriteCharacter.ConfigureSheet(Loc01SpriteCharacter.WalkSheetPathOf(sheet)));
            }
            var list = so.FindProperty("walls");
            list.arraySize = walls.Length;
            for (int i = 0; i < walls.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = walls[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            roller.gameObject.SetActive(false);
            fallen.gameObject.SetActive(false);
            brush.SetActive(false);
            foreach (var group in new[] { parts.Painting, parts.Open, parts.Sun, parts.Crib, parts.Cold }) group.SetActive(false);
            paint.gameObject.SetActive(false);
            return go;
        }

        static Transform Spot(Transform parent, string name, Vector3 at)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.position = at;
            return t;
        }

        static NurseryStates BuildStates(Transform upper, GameObject paint, Loc01NurseryBuilder.Parts parts)
        {
            var states = upper.gameObject.AddComponent<NurseryStates>();
            var door = upper.Find(Loc01UpperBuilder.PartitionsName + "/" + Loc01DoorBuilder.GroupName + "/" + Loc01DoorBuilder.NurseryDoorName);
            var pivot = door.Find(Loc01DoorBuilder.PivotName);
            var so = new SerializedObject(states);
            so.FindProperty("closed").objectReferenceValue = upper.Find(Loc01UpperBuilder.NurseryBlockName).gameObject;
            so.FindProperty("open").objectReferenceValue = parts.Open;
            so.FindProperty("crib").objectReferenceValue = parts.Crib;
            so.FindProperty("boxes").objectReferenceValue = parts.Cold;
            so.FindProperty("sun").objectReferenceValue = parts.Sun;
            so.FindProperty("paint").objectReferenceValue = paint;
            so.FindProperty("painting").objectReferenceValue = parts.Painting;
            so.FindProperty("doorPivot").objectReferenceValue = pivot;
            so.FindProperty("doorBlocker").objectReferenceValue = pivot.Find(Loc01DoorBuilder.LeafName).GetComponent<Collider>();
            so.ApplyModifiedPropertiesWithoutUndo();
            return states;
        }

        /// <summary>A tinta contorna a janela: o buraco vai do peitoril ao alto do caixilho.</summary>
        static void KeepWindow(PaintWall north, Transform window)
        {
            const float side = Loc01NurseryBuilder.WindowW / 2f + 0.08f, below = Loc01NurseryBuilder.WindowH / 2f + 0.08f, above = Loc01NurseryBuilder.WindowH / 2f + 0.06f;
            var origin = north.transform.position;
            var so = new SerializedObject(north);
            so.FindProperty("hole").rectValue = new Rect(Loc01NurseryBuilder.WindowX - side - origin.x, Loc01NurseryBuilder.WindowY - below - origin.y, side * 2f, below + above);
            so.FindProperty("keep").objectReferenceValue = window;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void AddUpperLights(Transform root, GameObject group)
        {
            var so = new SerializedObject(root.GetComponentInChildren<Game.Locations.HouseFacadeToggle>(true));
            var list = so.FindProperty("upperLights");
            foreach (var light in group.GetComponentsInChildren<Light>(true))
            {
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = light;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static PaintWall Wall(Transform parent, Loc01Materials m, int number, Vector3 corner, Vector3 into, Vector2 size, float shown, bool backed)
        {
            var wall = new GameObject(WallName + number).transform;
            wall.SetParent(parent, false);
            wall.SetPositionAndRotation(corner, Quaternion.LookRotation(into));

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Tinta";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.transform.SetParent(wall, false);
            quad.transform.localScale = new Vector3(size.x, shown, 1f);
            quad.transform.localPosition = new Vector3(size.x / 2f, shown / 2f, -0.006f);
            var renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = PaintMaterial();
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            GameObject backing = null;
            if (backed) // a parede cortada "sobe" enquanto está sendo pintada
            {
                var box = Loc01Util.Box("ParedeInteira", wall, Vector3.zero, new Vector3(size.x, size.y + Base, 0.02f), m.Wall, false, false);
                box.transform.localPosition = new Vector3(size.x / 2f, (size.y - Base) / 2f, 0.008f);
                box.transform.localRotation = Quaternion.identity;
                backing = box.gameObject;
                backing.SetActive(false);
            }
            Vector3 Floor(float along, float back) // 'along' 0 a 1 na parede, 'back' metros para longe dela
            {
                var at = corner + wall.right * (along * size.x) - into * back;
                at.y = Y0 + 0.03f;
                return at;
            }
            var paintWall = wall.gameObject.AddComponent<PaintWall>();
            var so = new SerializedObject(paintWall);
            so.FindProperty("size").vector2Value = size;
            so.FindProperty("shownHeight").floatValue = shown;
            so.FindProperty("surface").objectReferenceValue = renderer;
            so.FindProperty("backing").objectReferenceValue = backing;
            so.FindProperty("standSpot").objectReferenceValue = Spot(wall, "LugarDoDaniel", Floor(0.5f, 0.55f));
            so.FindProperty("bucketSpot").objectReferenceValue = Spot(wall, "LugarDoBalde", Floor(number == 3 ? 0.14f : 0.86f, 0.22f));
            so.ApplyModifiedPropertiesWithoutUndo();
            return paintWall;
        }

        /// <summary>Lit com recorte: a textura da máscara (posta em jogo) diz onde há tinta. Sem ela, nada aparece.</summary>
        static Material PaintMaterial()
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(EmptyPaintPath) == null)
            {
                var empty = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                empty.SetPixels32(new Color32[16]);
                System.IO.File.WriteAllBytes(EmptyPaintPath, empty.EncodeToPNG());
                Object.DestroyImmediate(empty);
                AssetDatabase.ImportAsset(EmptyPaintPath);
            }
            var mat = Loc01Materials.Plain("M_Loc01_PinturaParede", Color.white, 0.2f);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(EmptyPaintPath));
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Rolo de pintura; o primeiro filho é o cilindro (muda de cor com a tinta).</summary>
        static Transform BuildRoller(Transform parent, string name, Loc01Materials m)
        {
            var g = Loc01Util.Group(name, parent);
            var head = P.Cyl(g, "Rolo", 0f, 0.05f, 0f, 0.05f, 0.34f, m.PaintYellow);
            head.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Loc01Util.Box("Haste", g, new Vector3(0.19f, -0.04f, 0f), new Vector3(0.015f, 0.19f, 0.015f), m.DarkMetal, false, false);
            Loc01Util.Box("Cabo", g, new Vector3(0.12f, -0.2f, 0f), new Vector3(0.035f, 0.2f, 0.035f), m.WoodDark, false, false).transform.localRotation = Quaternion.Euler(0f, 0f, -35f);
            if (name == FloorRollerName)
                for (int i = 0; i < 6; i++) // pingos no chão
                    P.Cyl(g, "Pingo", -0.12f + 0.07f * i, 0.012f, (i % 3 - 1) * 0.08f, 0.018f + 0.008f * (i % 2), 0.004f, m.PaintYellow);
            return g;
        }

        static GameObject BuildBrush(Transform bruna, Loc01Materials m)
        {
            var g = Loc01Util.Group(BrushName, bruna);
            var right = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f) * Vector3.right;
            var toCamera = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f) * Vector3.back;
            g.position = bruna.position + right * 0.24f + toCamera * 0.12f + Vector3.up * 0.95f;
            g.rotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, -35f);
            Loc01Util.Box("Cabo", g, Vector3.zero, new Vector3(0.025f, 0.2f, 0.02f), m.WoodLight, false, false);
            Loc01Util.Box("Virola", g, new Vector3(0f, 0.11f, 0f), new Vector3(0.055f, 0.03f, 0.022f), m.DarkMetal, false, false);
            Loc01Util.Box("Cerdas", g, new Vector3(0f, 0.15f, 0f), new Vector3(0.06f, 0.05f, 0.024f), m.PaintYellow, false, false);
            return g.gameObject;
        }

        static ParticleSystem BuildSplash(Transform root, Loc01Materials m)
        {
            var go = new GameObject(SplashName);
            go.transform.SetParent(root, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.09f);
            main.startSpeed = 0f;
            main.maxParticles = 80;
            main.gravityModifier = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.enabled = false;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            renderer.mesh = ball.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(ball);
            renderer.sharedMaterial = m.PaintYellow;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return ps;
        }
    }
}
