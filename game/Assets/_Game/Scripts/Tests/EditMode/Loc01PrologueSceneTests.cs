using System.Collections.Generic;
using System.Linq;
using Game.Cameras;
using Game.Characters;
using Game.Dialogue;
using Game.Editor;
using Game.Examine;
using Game.Prologue;
using Game.Props;
using Game.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Prólogo montado na Loc01: ligações do diretor, UI (caixa, placa, retratos, escolhas), examinar em 3D, câmera baixa, geladeira e brilho.</summary>
    public class Loc01PrologueSceneTests : Loc01SceneFixture
    {
        static Camera Cam => Camera.main;
        static DialogueBoxView Box => Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
        static ExamineView Examine => Object.FindFirstObjectByType<ExamineView>();
        static Sprite NewSprite() => Sprite.Create(new Texture2D(8, 8), new Rect(0, 0, 8, 8), Vector2.one * 0.5f);

        // ---------- Montagem ----------

        [Test]
        public void Director_IsInTheSceneWithEverythingWired()
        {
            var director = Find(Loc01PrologueBuilder.DirectorName).GetComponent<PrologueDirector>();
            Assert.IsNotNull(director);
            var so = new SerializedObject(director);
            foreach (var field in new[] { "runner", "storage", "presenter", "hud", "daniel", "examine", "fridgeDoor", "beerInFridge", "bruna", "brunaYardSpot", "eastDoorEntry", "badge", "phone", "photoPrototype", "heldBeer" })
                Assert.IsNotNull(so.FindProperty(field).objectReferenceValue, "PrologueDirector sem '" + field + "'");
            Assert.AreEqual(4, so.FindProperty("targets").arraySize);
            Assert.AreEqual(3, so.FindProperty("glows").arraySize);
            Assert.IsTrue(so.FindProperty("autoStart").boolValue, "O fluxo deve começar sozinho ao dar Play");
        }

        [Test]
        public void Daniel_StartsInTheKitchenAwayFromTheFridgeAndLivingRoom()
        {
            var daniel = Find(Loc01DanielBuilder.DanielName).position;
            var fridge = Find("AlvoGeladeira").position;
            float d = Vector2.Distance(new Vector2(daniel.x, daniel.z), new Vector2(fridge.x, fridge.z));
            Assert.Greater(d, 1.3f, "Já começa perto da geladeira: o aviso apareceria sem andar");
            Assert.Less(d, 4f);
            Assert.Less(daniel.x, Object.FindFirstObjectByType<PrologueDirector>().LivingRoomMinX, "Começa na cozinha");
            Assert.AreEqual(PrologueTarget.None, PrologueTargetPoint.Nearest(Object.FindObjectsByType<PrologueTargetPoint>(FindObjectsSortMode.None), daniel));
            Assert.AreEqual(PrologueTarget.Fridge, PrologueTargetPoint.Nearest(Object.FindObjectsByType<PrologueTargetPoint>(FindObjectsSortMode.None), fridge));
        }

        [Test]
        public void TableObjects_GlowSoftlyAndAreTargets()
        {
            foreach (var (name, kind) in new[] { ("Distintivo", PrologueTarget.Badge), ("Celular", PrologueTarget.Phone), ("FotoMexico2023", PrologueTarget.Photo) })
            {
                var t = Find(name);
                var glow = t.GetComponent<PulseGlow>();
                Assert.IsNotNull(glow, name + " sem brilho");
                Assert.LessOrEqual(glow.MaxIntensity, 5f, name + ": brilho forte demais (não pode virar holofote)");
                Assert.AreEqual(kind, t.GetComponent<PrologueTargetPoint>().Kind);
            }
            Assert.AreNotEqual(PulseGlow.IntensityAt(0f, 0.05f, 0.45f, 2f), PulseGlow.IntensityAt(1f, 0.05f, 0.45f, 2f), "O brilho tem que pulsar");
            Assert.IsNull(Find("Geladeira").GetComponent<PulseGlow>());
        }

        [Test]
        public void FridgeLowerDoor_OpensAndCloses()
        {
            var fridge = Find(Loc01KitchenBuilder.FridgeName);
            var door = fridge.GetComponent<HingedDoor>();
            var hinge = fridge.Find(Loc01KitchenBuilder.FridgeHingeName);
            Assert.AreEqual(0f, hinge.localEulerAngles.y, 0.01f);
            door.SetOpen(true);
            Assert.IsTrue(door.IsMoving);
            door.Step(2f);
            Assert.IsFalse(door.IsMoving);
            Assert.AreEqual(door.OpenAngle, hinge.localEulerAngles.y, 0.5f);
            door.SetOpen(false);
            door.Step(2f);
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, hinge.localEulerAngles.y), 0.5f);
            Assert.IsNotNull(fridge.Find(Loc01KitchenBuilder.FridgeBeerName), "Falta a garrafa de cerveja");
        }

        [Test]
        public void Bruna_HasWalkerAndStartsInTheYard()
        {
            var bruna = Find(Loc01BrunaBuilder.BrunaName);
            var walker = bruna.GetComponent<SpriteWalker>();
            Assert.IsNotNull(walker);
            var start = bruna.position;
            walker.WalkTo(start + Vector3.right * 2f);
            Assert.IsTrue(walker.IsWalking);
            walker.Step(5f);
            Assert.IsFalse(walker.IsWalking);
            Assert.AreEqual(start.x + 2f, bruna.position.x, 0.01f);
            walker.Teleport(start);
        }

        // ---------- Câmera ----------

        [Test]
        public void Camera_IsLowAndCloseLikeTheReference_DanielIsAboutAThirdOfTheScreen()
        {
            Assert.That(Loc01HouseBuilder.CameraPitch, Is.InRange(20f, 24f));
            Assert.That(Loc01HouseBuilder.CameraFieldOfView, Is.InRange(44f, 48f));
            var daniel = Find(Loc01DanielBuilder.DanielName).position;
            var feet = Cam.WorldToViewportPoint(daniel);
            var head = Cam.WorldToViewportPoint(daniel + Vector3.up * Loc01SpriteCharacter.SpriteHeight);
            Assert.That(head.y - feet.y, Is.InRange(0.30f, 0.45f), "O Daniel deve ocupar ~35-40% da altura da tela");
            Assert.IsNotNull(Cam.GetComponent<OcclusionFader>());
        }

        [Test]
        public void OcclusionFader_FadesOnlyWhatIsBetweenCameraAndDaniel()
        {
            var cam = new Vector3(0f, 2f, -10f);
            var daniel = new Vector3(0f, 0.9f, 0f);
            Assert.IsTrue(OcclusionFader.Blocks(cam, daniel, new Bounds(new Vector3(0f, 1f, -5f), Vector3.one), 0.35f), "Móvel no meio da reta tapa");
            Assert.IsFalse(OcclusionFader.Blocks(cam, daniel, new Bounds(new Vector3(0f, 1f, 5f), Vector3.one), 0.35f), "Atrás do Daniel não tapa");
            Assert.IsFalse(OcclusionFader.Blocks(cam, daniel, new Bounds(new Vector3(4f, 1f, -5f), Vector3.one), 0.35f), "Fora da reta não tapa");
            Assert.IsFalse(OcclusionFader.Blocks(cam, daniel, new Bounds(new Vector3(0f, 0.9f, -0.1f), Vector3.one * 0.2f), 0.35f), "Colado no Daniel (chão, móvel em que encosta) não conta");
        }

        // ---------- Caixa de fala ----------

        [Test]
        public void NamePlate_SitsOnTheSideOfTheSpeaker()
        {
            var box = Box;
            box.ShowLine(new LineInfo { Speaker = "DANIEL", Text = "Tô indo, cara, calma!" });
            Assert.AreEqual(DialogueSide.Left, box.PlateSide);
            Assert.AreEqual(0f, box.Plate.anchorMin.x, "Placa do Daniel na esquerda");
            Assert.Greater(box.Plate.anchoredPosition.x, 0f);
            StringAssert.Contains("ANIEL", box.NameShown);

            box.ShowLine(new LineInfo { Speaker = "BRUNA", Text = "Olha a boca!" });
            Assert.AreEqual(DialogueSide.Right, box.PlateSide);
            Assert.AreEqual(1f, box.Plate.anchorMin.x, "Placa da Bruna na direita");
            Assert.Less(box.Plate.anchoredPosition.x, 0f);

            box.ShowLine(new LineInfo { Speaker = "GUSTAVO", Rubric = "de fora", Text = "Ô Daniel!" });
            Assert.AreEqual(DialogueSide.Right, box.PlateSide, "Quem não é o Daniel fala à direita");

            box.ShowLine(new LineInfo { Speaker = "", Text = "Silêncio. Ela cruza os braços." });
            Assert.IsFalse(box.Plate.gameObject.activeSelf, "Narração não tem placa de nome");
            box.Hide();
        }

        [Test]
        public void Portraits_EmptySlotsAreHidden_FilledOnesLightTheSpeakerOnly()
        {
            var box = Box;
            var saved = box.Portraits.ToList();
            try
            {
                box.Portraits.Clear();
                box.ShowLine(new LineInfo { Speaker = "DANIEL", Text = "x" });
                Assert.IsFalse(box.PortraitVisible(DialogueSide.Left), "Sem imagem o slot esquerdo deve ficar oculto");
                Assert.IsFalse(box.PortraitVisible(DialogueSide.Right));

                box.Portraits.Add(new PortraitEntry { key = "Daniel_neutro", sprite = NewSprite() });
                box.Portraits.Add(new PortraitEntry { key = "Bruna_neutro", sprite = NewSprite() });
                box.ShowLine(new LineInfo { Speaker = "BRUNA", Text = "x" });
                Assert.IsTrue(box.PortraitVisible(DialogueSide.Right));
                Assert.IsTrue(box.PortraitVisible(DialogueSide.Left));
                Assert.IsTrue(box.PortraitLit(DialogueSide.Right), "Quem fala fica aceso");
                Assert.IsFalse(box.PortraitLit(DialogueSide.Left), "O outro fica escurecido");
                box.ShowLine(new LineInfo { Speaker = "DANIEL", Text = "x" });
                Assert.IsTrue(box.PortraitLit(DialogueSide.Left));
                Assert.IsFalse(box.PortraitLit(DialogueSide.Right));

                box.Portraits.Clear();
                box.Portraits.Add(new PortraitEntry { key = "Daniel_neutro", sprite = NewSprite() });
                box.ShowLine(new LineInfo { Speaker = "BRUNA", Text = "x" });
                Assert.IsFalse(box.PortraitVisible(DialogueSide.Right), "Interlocutor sem imagem: slot some");
            }
            finally
            {
                box.Portraits.Clear();
                foreach (var e in saved) box.Portraits.Add(e);
                box.Hide();
            }
        }

        [Test]
        public void PortraitResolver_UsesTagThenDefaultThenAnyExpression()
        {
            var tag = NewSprite(); var neutro = NewSprite(); var brava = NewSprite();
            var list = new List<PortraitEntry>
            {
                new PortraitEntry { key = "Daniel_neutro", sprite = neutro },
                new PortraitEntry { key = "Daniel_sorrindo", sprite = tag },
                new PortraitEntry { key = "Bruna_brava", sprite = brava },
            };
            Assert.AreSame(tag, PortraitResolver.Resolve(list, "Daniel", "Daniel_sorrindo"));
            Assert.AreSame(neutro, PortraitResolver.Resolve(list, "DANIEL", null));
            Assert.AreSame(brava, PortraitResolver.Resolve(list, "Bruna", null), "Sem 'neutro', vale qualquer retrato do personagem");
            Assert.IsNull(PortraitResolver.Resolve(list, "Gustavo", null));
            Assert.IsNull(PortraitResolver.Resolve(new List<PortraitEntry>(), "Daniel", null));
            Assert.AreEqual("Daniel_neutro", PortraitResolver.KeyFromTags(new[] { "line:abc", "retrato:Daniel_neutro" }));
        }

        [Test]
        public void LineInfo_ReadsRubricAndPortraitFromYarnTags()
        {
            var info = PrologueDialoguePresenter.BuildInfo("GUSTAVO", " Ô Daniel! ", new[] { "line:1", "rubrica:de_fora", "retrato:Gustavo_neutro" });
            Assert.AreEqual("de fora", info.Rubric);
            Assert.AreEqual("Ô Daniel!", info.Text);
            Assert.AreEqual("Gustavo_neutro", info.PortraitKey);
        }

        [Test]
        public void Typewriter_CompletesOnDemandAndShowsTheArrow()
        {
            var box = Box;
            box.ShowLine(new LineInfo { Speaker = "DANIEL", Text = "Tô indo, cara, calma!" });
            Assert.IsTrue(box.IsTyping);
            Assert.IsFalse(box.ArrowVisible);
            box.CompleteTyping();
            Assert.IsFalse(box.IsTyping);
            Assert.IsTrue(box.ArrowVisible, "A seta de continuar aparece com a fala completa");
            box.Hide();
        }

        [Test]
        public void ChoiceView_ShowsThreeOptionsAndPicksByIndex()
        {
            var view = Object.FindFirstObjectByType<ChoiceView>(FindObjectsInactive.Include);
            view.Show(new[] { "um", "dois", "três" });
            Assert.AreEqual(3, view.OptionCount);
            StringAssert.StartsWith("1.", view.LabelAt(0));
            Assert.IsFalse(view.Pick(3));
            Assert.IsTrue(view.Pick(1));
            Assert.AreEqual(1, view.Picked);
            Assert.IsFalse(view.Pick(2), "Só vale a primeira escolha");
            view.Hide();
        }

        [Test]
        public void Hud_HintPromptAndObjectiveAreSeparateTexts()
        {
            var hud = Object.FindFirstObjectByType<HudTextView>(FindObjectsInactive.Include);
            hud.SetHint("[W A S D] Andar"); hud.SetPrompt(""); hud.SetObjective("— Leve a cerveja pro quintal");
            Assert.IsTrue(hud.HintVisible);
            Assert.IsFalse(hud.PromptVisible, "O aviso só aparece perto do objeto");
            Assert.IsTrue(hud.ObjectiveVisible);
            Assert.AreEqual("— Leve a cerveja pro quintal", hud.ObjectiveText);
            hud.SetHint(""); hud.SetObjective("");
            Assert.IsFalse(hud.HintVisible);
        }
    }
}
