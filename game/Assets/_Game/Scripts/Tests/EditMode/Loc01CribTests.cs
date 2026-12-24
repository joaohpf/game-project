using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Editor;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Yarn.Compiler;

namespace Game.Tests.EditMode
{
    /// <summary>Berço, empurrão, móbile, cena 7: contas, falas, janela e objetos-símbolo.</summary>
    public class Loc01CribTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;
        static T One<T>() where T : Object => Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();

        static void Opened(NurseryState state, System.Action check)
        {
            var nursery = One<NurseryStates>();
            Toggle().SetLevel(HouseLevel.Upper);
            nursery.SetState(state);
            try { Physics.SyncTransforms(); check(); }
            finally { nursery.SetState(NurseryState.Closed); Physics.SyncTransforms(); }
        }

        [Test]
        public void girar_em_circulo_parafusa_em_qualquer_sentido_e_tremer_nao()
        {
            foreach (float way in new[] { 1f, -1f })
            {
                var turn = new ScrewTurn();
                int frames = 0;
                while (!turn.Done && frames < 500)
                {
                    float a = way * frames++ * 0.4f;
                    turn.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 9f);
                }
                Assert.That(frames, Is.InRange(28, 40), "Duas voltas");
                turn.Release();
                Assert.AreEqual(1f, turn.Progress, "Soltar guarda");
            }
            var shake = new ScrewTurn();
            for (int i = 0; i < 200; i++) shake.Add(new Vector2(i % 2 == 0 ? 20f : -20f, 0f));
            Assert.AreEqual(0f, shake.Progress);
            var still = new ScrewTurn();
            for (int i = 0; i < 200; i++) still.Add(new Vector2(12f, 0f));
            Assert.AreEqual(0f, still.Progress, "Linha reta não parafusa");
        }

        [Test]
        public void a_grade_cai_uma_vez_so_e_os_passos_seguem_o_roteiro()
        {
            var nodes = new List<string>();
            var f = new CribFlow(nodes.Add);
            int falls = 0;
            f.RailFell += () => falls++;
            f.Begin();
            f.Framed();
            f.Framed();
            void Mount()
            {
                Assert.IsTrue(f.Pick());
                Assert.IsFalse(f.Pick());
                f.Snap();
                if (f.Snapped) f.Screwed();
            }
            for (int i = 0; i < CribFlow.Parts; i++) Mount();
            Assert.AreEqual(CribStep.Falling, f.Step);
            Assert.AreEqual(CribFlow.Parts - 1, f.Part, "A última grade volta a ser a peça da vez");
            Assert.IsFalse(f.Pick());
            f.NodeCompleted(CribNodes.Fall);
            Mount();
            Assert.AreEqual(1, falls);
            Assert.AreEqual(CribStep.ToWindow, f.Step);
            Assert.AreEqual(CribFlow.WindowMission, f.Mission);
            Assert.IsFalse(f.Hang());
            f.Arrived();
            f.NodeCompleted(CribNodes.Window);
            Assert.AreEqual(CribFlow.WallMission, f.Mission);
            f.Arrived();
            f.NodeCompleted(CribNodes.Wall);
            Assert.IsTrue(f.Hang());
            f.NodeCompleted(CribNodes.Mobile);
            Assert.AreEqual(CribStep.Done, f.Step);
            CollectionAssert.AreEqual(new[] { CribNodes.Manual, CribNodes.Fall, CribNodes.Window, CribNodes.Wall, CribNodes.Mobile }, nodes);

            var box = new BoxFlow(nodes.Add);
            box.Begin();
            var prompts = new List<string>();
            while (box.Prompt != "") { prompts.Add(box.Prompt); box.Interact(); }
            CollectionAssert.AreEqual(new[] { "[E] Guardar o móbile", "[E] Desmontar o berço", "[E] Fechar a caixa" }, prompts);
            box.TapeDone();
            Assert.AreEqual(BoxStep.Talk, box.Step, "Sem as falas não corta");
            box.NodeCompleted(CribNodes.Boxes);
            box.TapeDone();
            Assert.AreEqual(BoxStep.Card, box.Step);
        }

        [Test]
        public void falas_do_berco_e_da_cena_7_iguais_ao_roteiro_e_no_projeto()
        {
            string[] Lines(string file, string node)
            {
                var path = Path.GetFullPath(Path.Combine(Application.dataPath, "_Game/Dialogue/Cap00/" + file));
                return Compiler.Compile(CompilationJob.CreateFromFiles(path)).StringTable.Values.Where(s => s.nodeName == node).OrderBy(s => s.lineNumber).Select(s => s.text).ToArray();
            }
            const string crib = "Cap00_Cena06_Berco.yarn";
            CollectionAssert.AreEqual(new[] { "BRUNA: Lê o manual.", "DANIEL: Sou investigador. Eu deduzo." }, Lines(crib, CribNodes.Manual));
            CollectionAssert.AreEqual(new[] { "BRUNA: Deduziu errado, detetive.", "DANIEL: Sobrou parafuso, isso é bom sinal.", "BRUNA: Não é, não." }, Lines(crib, CribNodes.Fall));
            CollectionAssert.AreEqual(new[] { "BRUNA: Aí... Não sei. Na janela bate sol.", "DANIEL: Cê que pediu na janela.", "BRUNA: Eu pedi antes de ver na janela. Põe naquela parede?", "DANIEL: Meu pulso manda lembranças.", "BRUNA: Manda ele empurrar também." }, Lines(crib, CribNodes.Window));
            CollectionAssert.AreEqual(new[] { "BRUNA: Agora sim. Dá pra ver da porta.", "DANIEL: Certeza?", "BRUNA: Não. Mas cê tá com uma cara de dó que eu vou deixar.", "BRUNA: Vai dar certo, né?", "DANIEL: Já deu." }, Lines(crib, CribNodes.Wall));
            CollectionAssert.AreEqual(new[] { "DANIEL: Estrela? Achei que ia ser bicho.", "BRUNA: Estrela. Pra quando você chegar tarde, ela ter companhia.", "DANIEL: Ela? Já decidiu que é menina?", "BRUNA: Eu não. Ela." }, Lines(crib, CribNodes.Mobile));
            CollectionAssert.AreEqual(new[] { "DANIEL: A gente vai ficar bem. A gente precisa dessa mudança.", "BRUNA: Não é hora de ficar isolado, Daniel. É hora de ficar perto de quem ama a gente.", "DANIEL: Aqui eu não consigo.", "BRUNA: E lá você consegue? Eu não entendo por que ir embora." }, Lines("Cap00_Cena07.yarn", CribNodes.Boxes));
            Assert.AreEqual("Fim do prólogo.", BoxDirector.Title);
            var project = AssetDatabase.LoadAssetAtPath<Yarn.Unity.YarnProject>(Loc01PrologueBuilder.YarnProjectPath);
            CollectionAssert.IsSubsetOf(new[] { CribNodes.Manual, CribNodes.Fall, CribNodes.Window, CribNodes.Wall, CribNodes.Mobile, CribNodes.Boxes }, project.Program.Nodes.Keys.ToArray());
        }

        [Test]
        public void empurrar_nao_atravessa_e_nunca_fica_sem_saida()
        {
            var crib = One<CribDirector>();
            var room = crib.Room;
            var obstacles = crib.Furniture.ToList();
            obstacles.Add(CribPush.Footprint(new Vector2(crib.BrunaSpot.x, crib.BrunaSpot.z), Vector2.one * 0.2f));
            var half = crib.CribHalf;
            foreach (var h in new[] { half, new Vector2(half.y, half.x) })
                for (float x = room.xMin; x <= room.xMax; x += 0.07f)
                    for (float y = room.yMin; y <= room.yMax; y += 0.07f)
                    {
                        var c = new Vector2(x, y);
                        if (!CribPush.CribFits(room, obstacles, c, h)) continue;
                        bool way = false;
                        Vector2[] sides = { new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, -1), new Vector2(0, 1) };
                        foreach (var side in sides)
                        {
                            var person = c + Vector2.Scale(side, h + Vector2.one * (CribPush.Radius + 0.03f));
                            if (!CribPush.PersonFits(room, obstacles, person)) continue;
                            foreach (var dir in sides) way |= CribPush.Move(room, obstacles, c, h, person, dir * 0.2f).magnitude > 0.09f;
                        }
                        Assert.IsTrue(way, $"Sem saída em {c:F2}");
                    }
            // empurrando sempre para o norte, para na parede sem passar dela
            var at = new Vector2(0.55f, 1.75f);
            var moved = CribPush.Move(room, obstacles, at, half, at + Vector2.down * 0.6f, Vector2.up * 5f);
            Assert.LessOrEqual(at.y + moved.y + half.y, room.yMax + 1e-3f);
            Assert.Greater(moved.y, 0.5f);
            Assert.LessOrEqual(Vector2.Distance(at + moved, new Vector2(crib.WindowGoal.x, crib.WindowGoal.z)), crib.WindowRadius, "A janela é alcançável");
            // não atravessa a Bruna
            var start = new Vector2(-0.2f, 1.9f);
            var down = CribPush.Move(room, obstacles, start, half, start + Vector2.right * 0.85f, Vector2.down * 3f);
            Assert.IsFalse(CribPush.Footprint(start + down, half).Overlaps(obstacles[obstacles.Count - 1]));
        }

        [Test]
        public void janela_aparece_da_camera_e_a_tinta_contorna() => Opened(NurseryState.Painting, () =>
        {
            var window = Find(Loc01NurseryBuilder.WindowName);
            foreach (var piece in new[] { "Vidro", "CaixilhoTopo", "CaixilhoBase", "Cortina" }) Assert.IsNotNull(window.Find(piece), piece);
            Assert.IsNotNull(GameObject.Find("ManchaDeSol"), "Sol no chão");
            var cam = Find(Loc01HouseBuilder.CameraName).GetComponent<Camera>();
            var follow = cam.GetComponent<Game.Cameras.FollowCamera>();
            var so = new SerializedObject(follow);
            Vector3 min = so.FindProperty("focusMin").vector3Value, max = so.FindProperty("focusMax").vector3Value;
            var oldPos = cam.transform.position;
            var oldRot = cam.transform.rotation;
            float oldAspect = cam.aspect;
            try
            {
                cam.aspect = 16f / 9f;
                follow.PoseFor(Game.Cameras.FollowCamera.ClampFocus(Loc01NurseryBuilder.DanielStart + Vector3.up * 0.8f, min, max), 1f, 0f, out var pos, out var rot);
                cam.transform.SetPositionAndRotation(pos, rot);
                var walls = new[] { Loc01UpperBuilder.PartitionsName, Loc01UpperBuilder.UpperFrontCutName }.SelectMany(n => Find(n).GetComponentsInChildren<Renderer>())
                    .Where(r => r.enabled && r.GetComponentsInParent<Transform>().All(t => t.name != Loc01DoorBuilder.NurseryDoorName && t.name != Loc01DoorBuilder.BedroomDoorName))
                    .Select(r => r.bounds).ToArray();
                var glass = window.Find("Vidro").GetComponent<Renderer>().bounds;
                Assert.Greater(Loc01BedroomTests.Visible(cam, glass, walls), 0.6f, "Janela vista de dentro");
                var view = cam.WorldToViewportPoint(glass.center);
                Assert.That(view.x, Is.InRange(0.05f, 0.95f));
                Assert.That(view.y, Is.InRange(0.05f, 0.95f));
            }
            finally
            {
                cam.transform.SetPositionAndRotation(oldPos, oldRot);
                cam.aspect = oldAspect;
            }
            var north = One<PaintDirector>().Walls[0];
            var mask = north.Mask;
            var center = window.Find("Vidro").position;
            var local = north.transform.InverseTransformPoint(new Vector3(center.x, center.y, north.transform.position.z));
            Assert.IsTrue(north.Hole.Contains(new Vector2(local.x, local.y)), "O buraco é onde está a janela");
            mask.Fill(1f);
            int px = Mathf.FloorToInt(local.x * PaintWall.PixelsPerMeter), py = Mathf.FloorToInt(local.y * PaintWall.PixelsPerMeter);
            Assert.IsFalse(mask[py * mask.Width + px], "Não pinta a janela");
            Assert.AreEqual(1f, mask.Coverage, 0.001f, "A janela fora da conta");
        });

        [Test]
        public void quartinho_na_cena_7_sem_sol_e_frio()
        {
            Opened(NurseryState.Crib, () =>
            {
                Assert.IsNotNull(GameObject.Find(Loc01NurseryBuilder.SunName));
                Assert.IsNotNull(GameObject.Find(Loc01NurseryBuilder.CribStuffName));
                Assert.IsNull(GameObject.Find(Loc01NurseryBuilder.RoomName), "Sem as coisas da pintura");
                Assert.IsNotNull(GameObject.Find(Loc01PaintBuilder.PaintedName));
            });
            Opened(NurseryState.Boxes, () =>
            {
                Assert.IsNull(GameObject.Find(Loc01NurseryBuilder.SunName), "Sem sol");
                var cold = GameObject.Find(Loc01NurseryBuilder.ColdName);
                Assert.IsNotNull(cold.GetComponent<UnityEngine.Rendering.Volume>().sharedProfile);
                Assert.IsNotNull(cold.transform.Find(Loc01BabyBoxBuilder.Name));
                Assert.IsNotNull(GameObject.Find(Loc01NurseryBuilder.WindowName));
            });
        }

        [Test]
        public void mobile_e_caixa_sao_um_prefab_cada()
        {
            foreach (var (name, path) in new[] { (Loc01MobileBuilder.Name, Loc01MobileBuilder.PrefabPath), (Loc01BabyBoxBuilder.Name, Loc01BabyBoxBuilder.PrefabPath) })
            {
                var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(t => t.name == name).ToArray();
                Assert.AreEqual(1, all.Length, name);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (var f in prefab.GetComponentsInChildren<MeshFilter>(true)) Assert.IsNotNull(f.sharedMesh, name);
                foreach (var r in prefab.GetComponentsInChildren<MeshRenderer>(true)) Assert.IsNotNull(r.sharedMaterial, name);
            }
            var mobile = AssetDatabase.LoadAssetAtPath<GameObject>(Loc01MobileBuilder.PrefabPath);
            Assert.AreEqual(5, mobile.GetComponentsInChildren<MeshFilter>(true).Count(f => f.sharedMesh.name.StartsWith("Estrela")));
        }

        [Test]
        public void berco_montado_cabe_na_janela_e_na_parede_e_aparece()
        {
            var crib = One<CribDirector>();
            var room = crib.Room;
            var h = crib.CribHalf;
            Assert.IsTrue(CribPush.CribFits(room, new Rect[0], new Vector2(crib.WindowGoal.x, crib.WindowGoal.z), h));
            Assert.IsTrue(CribPush.CribFits(room, crib.Furniture, new Vector2(crib.WallGoal.x, crib.WallGoal.z), new Vector2(h.y, h.x)));
            for (int i = 0; i < CribFlow.Parts; i++)
                Assert.Greater(crib.Piece(i).GetComponentsInChildren<Renderer>(true).Length, 0);
        }
    }
}
