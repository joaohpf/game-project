using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Characters;
using Game.Editor;
using Game.Locations;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Yarn.Compiler;

namespace Game.Tests.EditMode
{
    /// <summary>Cena 6: rolo e cobertura, contador, falas, quartinho fechado e aberto, passagem, visibilidade e folhas.</summary>
    public class Loc01PaintTests : Loc01SceneFixture
    {
        const float Y0 = Loc01Util.UpperFloorY;
        static NurseryStates Nursery => Object.FindObjectsByType<NurseryStates>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
        static PaintDirector Paint => Object.FindObjectsByType<PaintDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single();

        static void Opened(System.Action check)
        {
            Toggle().SetLevel(HouseLevel.Upper);
            Nursery.SetState(NurseryState.Painting);
            try { Physics.SyncTransforms(); check(); }
            finally { Nursery.SetState(NurseryState.Closed); Physics.SyncTransforms(); }
        }

        [Test]
        public void rolo_pinta_gasta_a_tinta_falha_e_precisa_molhar_de_novo()
        {
            var mask = new PaintMask(100, 100);
            var load = new RollerLoad();
            Assert.IsFalse(mask.Stamp(50, 50, 8, 6, load.Strength), "Rolo seco não pinta");
            load.Dip();
            Assert.IsTrue(mask.Stamp(50, 50, 8, 6, load.Strength));
            float one = mask.Coverage;
            Assert.That(one, Is.InRange(0.01f, 0.04f));
            Assert.IsFalse(mask.Stamp(50, 50, 8, 6, 1f), "Passar de novo no mesmo lugar não conta");
            var weak = new PaintMask(100, 100);
            weak.Stamp(50, 50, 30, 30, 0.4f);
            var full = new PaintMask(100, 100);
            full.Stamp(50, 50, 30, 30, 1f);
            Assert.That(weak.Coverage, Is.InRange(full.Coverage * 0.15f, full.Coverage * 0.75f), "Perto do fim o traço falha");
            load.Use(RollerLoad.Meters * 0.5f);
            Assert.AreEqual(1f, load.Strength);
            load.Use(RollerLoad.Meters);
            Assert.AreEqual(0f, load.Strength);
            load.Dip();
            Assert.AreEqual(1f, load.Level);
            mask.Fill(1f);
            Assert.AreEqual(1f, mask.Coverage);
        }

        [Test]
        public void as_tres_paredes_chegam_a_85_por_cento_em_passadas_verticais()
        {
            foreach (var wall in Paint.Walls)
            {
                var mask = new PaintMask(Mathf.CeilToInt(wall.Size.x * PaintWall.PixelsPerMeter), Mathf.CeilToInt(wall.Size.y * PaintWall.PixelsPerMeter));
                float ppm = PaintWall.PixelsPerMeter;
                if (wall.Hole.width > 0f) mask.Exclude(new Rect(wall.Hole.position * ppm, wall.Hole.size * ppm)); // a janela
                for (float x = 0.15f; x < wall.Size.x + 0.15f; x += 0.3f)
                    for (float y = 0f; y <= wall.Size.y; y += 0.04f)
                        mask.Stamp(x * ppm, y * ppm, PaintWall.RollerHalfWidth * ppm, PaintWall.RollerHalfHeight * ppm, 1f);
                Assert.Greater(mask.Coverage, PaintWall.CompleteAt, wall.name);
                Assert.LessOrEqual(mask.Length, 40000, "Máscara pequena");
            }
        }

        [Test]
        public void contador_vai_de_0_a_3_e_as_conversas_saem_na_ordem()
        {
            var nodes = new List<string>();
            var done = new List<int>();
            var f = new PaintFlow(nodes.Add);
            f.WallCompleted += done.Add;
            Assert.IsFalse(f.Click());
            Assert.IsFalse(f.Interact());
            f.Begin();
            Assert.AreEqual("MISSÃO: pintar o quarto (0/3 paredes)", HudTextView.Mission(PaintFlow.Mission, f.Painted, 3, "paredes"));
            f.Coverage(0.1f, false);
            Assert.IsEmpty(nodes);
            f.Coverage(0.9f, true);
            Assert.AreEqual(0, f.Painted, "A conversa da parede não se perde: espera ela começar");
            f.Coverage(0.9f, false);
            Assert.AreEqual(1, f.Painted);
            f.Coverage(0.2f, false);
            f.Coverage(0.86f, true);
            Assert.AreEqual(2, f.Painted);
            f.Coverage(0.5f, false);
            Assert.AreEqual(PaintStep.Painting, f.Step);
            f.Coverage(0.76f, false);
            Assert.AreEqual(PaintStep.Smudge, f.Step);
            Assert.IsFalse(f.Click(), "Só depois das falas");
            f.NodeCompleted(PaintNodes.Wall3);
            Assert.AreEqual(3, f.Painted);
            Assert.IsFalse(f.Interact());
            Assert.IsTrue(f.Click());
            f.NodeCompleted(PaintNodes.Splash);
            Assert.IsTrue(f.Interact());
            f.Together();
            f.NodeCompleted(PaintNodes.Kiss);
            Assert.AreEqual(PaintStep.Done, f.Step);
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, done);
            CollectionAssert.AreEqual(new[] { PaintNodes.Wall1, PaintNodes.Wall2, PaintNodes.Wall3, PaintNodes.Splash, PaintNodes.Kiss }, nodes);
        }

        [Test]
        public void falas_da_cena_6_iguais_ao_roteiro_e_no_projeto()
        {
            var path = Path.GetFullPath(Path.Combine(Application.dataPath, "_Game/Dialogue/Cap00/Cap00_Cena06.yarn"));
            var compiled = Compiler.Compile(CompilationJob.CreateFromFiles(path));
            string[] Lines(string node) => compiled.StringTable.Values.Where(s => s.nodeName == node).OrderBy(s => s.lineNumber).Select(s => s.text).ToArray();
            CollectionAssert.AreEqual(new[] { "DANIEL: Esse é o amarelo que cê escolheu?", "BRUNA: É \"baunilha suave\".", "DANIEL: É amarelo.", "BRUNA: Custou mais caro, então é baunilha." }, Lines(PaintNodes.Wall1));
            CollectionAssert.AreEqual(new[] { "BRUNA: Já pensou em nome?", "DANIEL: Se for menino, Daniel Júnior.", "BRUNA: Deus me livre. Um já dá trabalho.", "DANIEL: E menina?", "BRUNA: Alice.", "DANIEL: Alice... Gostei." }, Lines(PaintNodes.Wall2));
            CollectionAssert.AreEqual(new[] { "BRUNA: Cê deixou uma falha ali.", "DANIEL: Onde?", "BRUNA: Aqui.", "DANIEL: Ah, é assim?" }, Lines(PaintNodes.Wall3));
            CollectionAssert.AreEqual(new[] { "BRUNA: DANIEL! Minha blusa!", "DANIEL: Blusa não. \"Baunilha suave\".", "BRUNA: Eu te odeio.", "DANIEL: Odeia nada." }, Lines(PaintNodes.Splash));
            CollectionAssert.AreEqual(new[] { "BRUNA: Cê vai limpar esse chão.", "DANIEL: Sabia." }, Lines(PaintNodes.Kiss));
            var project = AssetDatabase.LoadAssetAtPath<Yarn.Unity.YarnProject>(Loc01PrologueBuilder.YarnProjectPath);
            CollectionAssert.IsSubsetOf(new[] { PaintNodes.Wall1, PaintNodes.Wall2, PaintNodes.Wall3, PaintNodes.Splash, PaintNodes.Kiss }, project.Program.Nodes.Keys.ToArray());
        }

        [Test]
        public void quartinho_fechado_antes_da_cena_6_e_aberto_depois()
        {
            var nursery = Nursery;
            Assert.AreEqual(NurseryState.Closed, nursery.State);
            Assert.IsNull(GameObject.Find(Loc01NurseryBuilder.RoomName), "Sem móveis antes");
            Assert.IsNull(GameObject.Find(Loc01PaintBuilder.PaintedName), "Sem parede pintável antes");
            Assert.IsNotNull(GameObject.Find(Loc01UpperBuilder.NurseryCapName));
            Opened(() =>
            {
                Assert.IsNotNull(GameObject.Find(Loc01NurseryBuilder.RoomName));
                Assert.IsNull(GameObject.Find(Loc01UpperBuilder.NurseryCapName), "Sem o bloco escuro");
                Assert.IsFalse(Find(Loc01DoorBuilder.NurseryDoorName).Find(Loc01DoorBuilder.PivotName + "/" + Loc01DoorBuilder.LeafName).GetComponent<Collider>().enabled);
            });
            Assert.IsNotNull(GameObject.Find(Loc01UpperBuilder.NurseryCapName));
        }

        static bool Free(Vector3 p) => !Physics.OverlapCapsule(p + Vector3.up * 0.6f, p + Vector3.up * 1.4f, 0.3f, ~0, QueryTriggerInteraction.Ignore)
            .Any(c => !(c is CharacterController) && c.GetComponent<SpriteWalker>() == null);

        [Test]
        public void da_porta_ate_as_paredes_e_a_janela_o_caminho_fica_livre() => Opened(() =>
        {
            // entra pelo meio do vão e desvia um pouco para o lado oposto ao banquinho
            var door = new Vector3(Loc01Plan.NurseryDoorX, Y0, Loc01Plan.CorridorNorthZ - 0.1f);
            var inside = new Vector3(Loc01Plan.NurseryDoorX + 0.2f, Y0, 1.2f);
            var center = new Vector3(0.45f, Y0, 1.8f);
            var window = new Vector3(Loc01Plan.Nursery.xMax - 0.5f, Y0, 1.8f);
            var routes = new List<Vector3[]> { new[] { door, new Vector3(Loc01Plan.NurseryDoorX + 0.05f, Y0, 0.9f), inside, center, window }, new[] { center, new Vector3(0.45f, Y0, 2.6f) } };
            routes.AddRange(Paint.Walls.Select(w => new[] { inside, center, new Vector3(w.StandSpot.position.x, Y0, w.StandSpot.position.z) }));
            var blocked = new List<string>();
            foreach (var route in routes)
                for (int i = 0; i + 1 < route.Length; i++)
                    for (int k = 0; k <= 20; k++)
                    {
                        var p = Vector3.Lerp(route[i], route[i + 1], k / 20f);
                        if (!Free(p)) blocked.Add(p.ToString("F2") + " " + string.Join(",", Physics.OverlapCapsule(p + Vector3.up * 0.6f, p + Vector3.up * 1.4f, 0.3f, ~0, QueryTriggerInteraction.Ignore).Select(c => c.transform.parent.name + "/" + c.name)));
                    }
            CollectionAssert.IsEmpty(blocked.Distinct());
        });

        [Test]
        public void quartinho_aberto_aparece_da_camera() => Opened(() =>
        {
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
                var walls = new[] { Loc01UpperBuilder.PartitionsName, Loc01UpperBuilder.UpperFrontCutName }.SelectMany(n => Find(n).GetComponentsInChildren<Renderer>())
                    .Where(r => r.enabled && r.GetComponentsInParent<Transform>().All(t => t.name != Loc01DoorBuilder.NurseryDoorName && t.name != Loc01DoorBuilder.BedroomDoorName))
                    .Select(r => r.bounds).ToArray();
                follow.PoseFor(Game.Cameras.FollowCamera.ClampFocus(Loc01NurseryBuilder.DanielStart + Vector3.up * 0.8f, min, max), 1f, 0f, out var pos, out var rot);
                cam.transform.SetPositionAndRotation(pos, rot);
                foreach (var name in new[] { Loc01NurseryBuilder.CoverName, Loc01NurseryBuilder.CribBoxName, Loc01PaintBuilder.BucketName })
                {
                    var renderers = Find(name).GetComponentsInChildren<Renderer>(true);
                    var bounds = renderers[0].bounds;
                    foreach (var r in renderers) bounds.Encapsulate(r.bounds);
                    float seen = Loc01BedroomTests.Visible(cam, bounds, walls);
                    Debug.Log($"[quartinho] {name}: {seen:P0}");
                    Assert.Greater(seen, 0.45f, name);
                }
            }
            finally
            {
                cam.transform.SetPositionAndRotation(oldPos, oldRot);
                cam.aspect = oldAspect;
            }
        });

        [Test]
        public void folhas_de_tinta_importadas_como_as_outras()
        {
            var so = new SerializedObject(Paint);
            foreach (var (field, sheet) in new[] { ("daniel", Loc01PaintBuilder.DanielSheet), ("nose", Loc01PaintBuilder.NoseSheet), ("bruna", Loc01PaintBuilder.BrunaSheet) })
            {
                Assert.AreEqual(Loc01SpriteCharacter.IdleSheetPath(sheet), AssetDatabase.GetAssetPath(so.FindProperty(field + "Idle").objectReferenceValue));
                Assert.AreEqual(Loc01SpriteCharacter.WalkSheetPathOf(sheet), AssetDatabase.GetAssetPath(so.FindProperty(field + "Walk").objectReferenceValue));
                var tex = (Texture2D)so.FindProperty(field + "Walk").objectReferenceValue;
                Assert.AreEqual(FilterMode.Point, tex.filterMode);
                Assert.AreEqual(512, tex.width);
                Assert.AreEqual(432, tex.height);
            }
        }

        /// <summary>Regressão: a 0,42 m os rostos se sobrepunham uns 20 cm no beijo.</summary>
        [Test]
        public void no_beijo_os_perfis_se_encostam_sem_sobrepor_os_rostos()
        {
            float Front(string sheet, int pose) // metros do centro até a ponta do rosto, de perfil (2 = direita, 6 = esquerda)
            {
                var tex = new Texture2D(2, 2);
                tex.LoadImage(File.ReadAllBytes(Loc01SpriteCharacter.IdleSheetPath(sheet)));
                int top = -1, reach = 0;
                for (int y = 107; y >= 0; y--) // a primeira linha da folha é a de cima da textura
                    for (int x = 0; x < 64; x++)
                    {
                        if (tex.GetPixel(pose * 64 + x, tex.height - 108 + y).a < 0.5f) continue;
                        if (top < 0) top = y;
                        if (top - y < 30) reach = Mathf.Max(reach, pose == 2 ? x + 1 - 32 : 32 - x);
                    }
                Object.DestroyImmediate(tex);
                return reach * 0.0175f;
            }
            foreach (var (left, right) in new[] { (Loc01PaintBuilder.NoseSheet, Loc01PaintBuilder.BrunaSheet), (Loc01PaintBuilder.BrunaSheet, Loc01PaintBuilder.NoseSheet) })
                Assert.That(PaintDirector.KissDistance - Front(left, 2) - Front(right, 6), Is.InRange(-0.03f, 0.05f));
        }

        /// <summary>Regressão: a Bruna levantava do banquinho atravessando a caixa que cobre as pernas dela.</summary>
        [Test]
        public void ao_levantar_a_bruna_contorna_a_caixa() => Opened(() =>
        {
            var box = Find(Loc01NurseryBuilder.CoverName).Find("Caixa").GetComponent<Collider>();
            var seat = Loc01NurseryBuilder.BrunaSeat;
            var stand = Paint.Walls[2].StandSpot.position;
            for (int a = 0; a < 16; a++)
                foreach (float radius in new[] { 0f, PaintDirector.SpotRadius })
                {
                    var daniel = stand + new Vector3(Mathf.Cos(a * Mathf.PI / 8f), 0f, Mathf.Sin(a * Mathf.PI / 8f)) * radius;
                    CameraGroundAxes(out var right);
                    float side = Vector3.Dot(seat - daniel, right) < 0f ? -1f : 1f;
                    var target = daniel + right * (side * PaintDirector.SmudgeDistance);
                    var from = seat;
                    foreach (var to in PaintDirector.RisePath(seat, target))
                    {
                        for (int k = 0; k <= 30; k++)
                        {
                            var p = Vector3.Lerp(from, to, k / 30f) + Vector3.up * 0.2f;
                            var near = box.ClosestPoint(p) - p;
                            near.y = 0f;
                            Assert.Greater(near.magnitude, 0.12f, $"Atravessa a caixa em {p:F2}");
                        }
                        from = to;
                    }
                }
        });

        static void CameraGroundAxes(out Vector3 right) => right = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f) * Vector3.right;

        [Test]
        public void quem_anda_por_rota_espera_o_daniel_mas_nunca_trava()
        {
            var a = new Vector3(0f, 0f, 0f);
            var b = new Vector3(2f, 0f, 0f);
            Assert.IsTrue(PlayerYield.InTheWay(a, b, new Vector3(0.6f, 0f, 0f)));
            Assert.IsFalse(PlayerYield.InTheWay(a, b, new Vector3(-0.6f, 0f, 0f)), "Atrás dela");
            Assert.IsFalse(PlayerYield.InTheWay(a, b, new Vector3(0.6f, 3f, 0f)), "Outro andar");
            var y = new PlayerYield();
            float waited = 0f;
            while (y.Wait(true, 0.1f)) { waited += 0.1f; Assert.Less(waited, 10f, "Travou"); }
            Assert.That(waited, Is.InRange(PlayerYield.MaxWait - 0.2f, PlayerYield.MaxWait + 0.1f));
            Assert.IsFalse(y.Wait(true, 0.1f), "Depois de desistir, segue um tempo sem esperar");
            var go = new GameObject("andando");
            try
            {
                var walker = go.AddComponent<SpriteWalker>();
                walker.WalkTo(b);
                walker.Paused = true;
                walker.Step(1f);
                Assert.AreEqual(Vector3.zero, go.transform.position);
                walker.Paused = false;
                walker.Step(0.1f);
                Assert.Greater(go.transform.position.x, 0f);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
