using Game.Dialogue;
using Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Editor
{
    /// <summary>
    /// Canvas do prólogo (uGUI, tela cheia só como contêiner): vinheta do examinar, retratos (slots vazios, ocultos), caixa de fala
    /// no estilo da referência (caixa escura chanfrada, placa de nome na borda de cima do lado de quem fala, seta de continuar),
    /// opções 1/2/3 e textos fixos (dica embaixo, aviso perto do objeto, objetivo no canto superior esquerdo).
    /// </summary>
    public static class Loc01PrologueUiBuilder
    {
        public const string CanvasName = "PrologoUI";
        public const string BoxName = "CaixaDeFala";
        public const string PlateName = "PlacaNome";
        public const string VignetteName = "VinhetaExame";
        public const string SelectionLabelName = "NomeSelecao", ProgressName = "BarraSegurar", FadeName = "TelaPreta";
        public static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
        public static readonly Color TextColor = new Color(0.93f, 0.9f, 0.84f);
        public static readonly Color NameColor = new Color(0.96f, 0.86f, 0.66f);
        public const float PortraitHeightFraction = 0.45f;

        public class Result
        {
            public Canvas Canvas;
            public DialogueBoxView Box;
            public ChoiceView Choices;
            public HudTextView Hud;
            public CanvasGroup Vignette;
            public Text SelectionLabel;
        }

        public static Result Build(Transform parent)
        {
            var serif = Loc01PrologueArt.LoadFont(Loc01PrologueArt.SerifFont);
            var go = new GameObject(CanvasName);
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            var t = go.transform;

            var vignette = Image(t, VignetteName, Loc01PrologueArt.UiSprite(Loc01PrologueArt.Vignette), Vector2.zero, Vector2.one, Vector2.one * 0.5f, Vector2.zero, Vector2.zero);
            vignette.raycastTarget = false;
            var vignetteGroup = vignette.gameObject.AddComponent<CanvasGroup>();
            vignetteGroup.alpha = 0f;
            vignetteGroup.blocksRaycasts = false;

            // Retratos atrás da caixa, ancorados embaixo, ~45% da altura da tela (sem arte ainda: ocultos)
            float ph = ReferenceResolution.y * PortraitHeightFraction;
            var left = Image(t, "RetratoEsquerda", null, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 0f), new Vector2(ph * 0.9f, ph));
            var right = Image(t, "RetratoDireita", null, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 0f), new Vector2(ph * 0.9f, ph));
            left.raycastTarget = right.raycastTarget = false;
            left.gameObject.SetActive(false);
            right.gameObject.SetActive(false);

            BuildBox(t, serif, out var view, left, right);
            var choices = BuildChoices(t, serif);
            var hud = BuildHud(t, serif);
            var label = BuildSelectionLabel(t, serif);
            choices.Hide();
            view.Hide();
            return new Result { Canvas = canvas, Box = view, Choices = choices, Hud = hud, Vignette = vignetteGroup, SelectionLabel = label };
        }

        static GameObject BuildBox(Transform canvas, Font serif, out DialogueBoxView view, Image left, Image right)
        {
            var box = Image(canvas, BoxName, Loc01PrologueArt.UiSprite(Loc01PrologueArt.DialogueBox), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1300f, 260f));
            box.raycastTarget = false;
            var text = Text(box.transform, "Texto", serif, 36, TextColor, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(70f, 40f), new Vector2(-70f, -50f));
            var rubric = Text(box.transform, "Rubrica", serif, 26, new Color(0.75f, 0.7f, 0.62f), TextAnchor.UpperCenter, new Vector2(0f, 1f), Vector2.one, new Vector2(70f, -48f), new Vector2(-70f, -14f));
            rubric.fontStyle = FontStyle.Italic;
            var arrow = Image(box.transform, "Seta", Loc01PrologueArt.UiSprite(Loc01PrologueArt.Arrow), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0.5f, 0.5f), new Vector2(46f, 44f), new Vector2(34f, 34f));
            arrow.raycastTarget = false;

            var plate = Image(box.transform, PlateName, Loc01PrologueArt.UiSprite(Loc01PrologueArt.NamePlate), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(DialogueBoxView.PlateMargin, -10f), new Vector2(400f, 96f));
            plate.raycastTarget = false;
            var name = Text(plate.transform, "Nome", serif, 40, NameColor, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(20f, 18f), new Vector2(-20f, -8f));
            name.supportRichText = true;
            name.fontStyle = FontStyle.Bold;

            view = box.gameObject.AddComponent<DialogueBoxView>();
            var so = new SerializedObject(view);
            so.FindProperty("root").objectReferenceValue = box.gameObject;
            so.FindProperty("plate").objectReferenceValue = plate.rectTransform;
            so.FindProperty("nameText").objectReferenceValue = name;
            so.FindProperty("rubricText").objectReferenceValue = rubric;
            so.FindProperty("lineText").objectReferenceValue = text;
            so.FindProperty("arrow").objectReferenceValue = arrow;
            so.FindProperty("portraitLeft").objectReferenceValue = left;
            so.FindProperty("portraitRight").objectReferenceValue = right;
            so.ApplyModifiedPropertiesWithoutUndo();
            return box.gameObject;
        }

        static ChoiceView BuildChoices(Transform canvas, Font serif)
        {
            var root = new GameObject("Escolhas", typeof(RectTransform));
            root.transform.SetParent(canvas, false);
            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0.5f, 0f); rt.anchorMax = new Vector2(0.5f, 0f); rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 330f); rt.sizeDelta = new Vector2(1100f, 300f);
            var labels = new Text[3];
            var bgs = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var bg = Image(root.transform, "Opcao" + (i + 1), null, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, i * 96f), new Vector2(1100f, 84f));
                bg.color = new Color(0.06f, 0.06f, 0.07f, 0.92f);
                var outline = bg.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.69f, 0.52f, 0.33f, 0.9f);
                outline.effectDistance = new Vector2(2f, -2f);
                labels[i] = Text(bg.transform, "Texto", serif, 32, TextColor, TextAnchor.MiddleLeft, Vector2.zero, Vector2.one, new Vector2(30f, 6f), new Vector2(-30f, -6f));
                bgs[i] = bg;
            }
            // Opção 1 em cima, 3 embaixo: inverte a ordem vertical
            for (int i = 0; i < 3; i++) ((RectTransform)bgs[i].transform).anchoredPosition = new Vector2(0f, (2 - i) * 96f);
            var view = root.AddComponent<ChoiceView>();
            var so = new SerializedObject(view);
            so.FindProperty("root").objectReferenceValue = root;
            SetArray(so.FindProperty("labels"), labels);
            SetArray(so.FindProperty("backgrounds"), bgs);
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        /// <summary>Canvas próprio, por cima de tudo, preto e começando transparente.</summary>
        public static ScreenFade BuildFade(Transform parent)
        {
            var go = new GameObject(FadeName);
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var black = Image(go.transform, "Preto", null, Vector2.zero, Vector2.one, Vector2.one * 0.5f, Vector2.zero, Vector2.zero);
            black.color = Color.black;
            black.raycastTarget = false;
            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var fade = go.AddComponent<ScreenFade>();
            var so = new SerializedObject(fade);
            so.FindProperty("black").objectReferenceValue = group;
            so.ApplyModifiedPropertiesWithoutUndo();
            return fade;
        }

        static HudTextView BuildHud(Transform canvas, Font serif)
        {
            var hint = Text(canvas, "DicaControle", serif, 28, new Color(0.9f, 0.86f, 0.78f, 0.9f), TextAnchor.LowerCenter, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(200f, 44f), new Vector2(-200f, 100f));
            var prompt = Text(canvas, "AvisoInteracao", serif, 32, new Color(1f, 0.93f, 0.78f, 1f), TextAnchor.LowerCenter, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(200f, 130f), new Vector2(-200f, 190f));
            var objective = Text(canvas, "Objetivo", serif, 34, new Color(1f, 0.93f, 0.78f, 1f), TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -110f), new Vector2(700f, -40f));
            foreach (var t in new[] { hint, prompt, objective })
            {
                t.raycastTarget = false;
                var shadow = t.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                shadow.effectDistance = new Vector2(2f, -2f);
            }
            var hud = canvas.gameObject.AddComponent<HudTextView>();
            var frame = Image(canvas, ProgressName, null, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 206f), new Vector2(420f, 18f));
            frame.color = new Color(0.06f, 0.05f, 0.05f, 0.85f);
            var fill = Image(frame.transform, "Preenchimento", null, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
            fill.color = NameColor;
            frame.raycastTarget = fill.raycastTarget = false;
            frame.gameObject.SetActive(false);
            var so = new SerializedObject(hud);
            so.FindProperty("progress").objectReferenceValue = frame.gameObject;
            so.FindProperty("progressFill").objectReferenceValue = fill.rectTransform;
            so.FindProperty("hint").objectReferenceValue = hint;
            so.FindProperty("prompt").objectReferenceValue = prompt;
            so.FindProperty("objective").objectReferenceValue = objective;
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        /// <summary>Nome flutuando acima da setinha (a SelectionArrow o posiciona na tela); começa escondido.</summary>
        static Text BuildSelectionLabel(Transform canvas, Font serif)
        {
            var label = Text(canvas, SelectionLabelName, serif, 44, new Color(1f, 0.93f, 0.78f, 1f), TextAnchor.LowerCenter, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            label.rectTransform.pivot = new Vector2(0.5f, 0f);
            label.rectTransform.sizeDelta = new Vector2(400f, 60f);
            label.fontStyle = FontStyle.Bold;
            var border = label.gameObject.AddComponent<Outline>();
            border.effectColor = new Color(0.12f, 0.07f, 0.03f, 1f);
            border.effectDistance = new Vector2(2.5f, -2.5f);
            label.enabled = false;
            return label;
        }

        static void SetArray<T>(SerializedProperty prop, T[] items) where T : Object
        {
            prop.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        /// <summary>Imagem ancorada: anchorMin/Max, pivô, posição e tamanho (em unidades de referência).</summary>
        static Image Image(Transform parent, string name, Sprite sprite, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            if (sprite == null) img.color = Color.white;
            return img;
        }

        /// <summary>Texto esticado entre anchors, com margens (offsetMin/Max em unidades de referência).</summary>
        public static Text Text(Transform parent, string name, Font font, int size, Color color, TextAnchor align, Vector2 aMin, Vector2 aMax, Vector2 offMin, Vector2 offMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = offMin; rt.offsetMax = offMax;
            var t = go.GetComponent<Text>();
            t.font = font; t.fontSize = size; t.color = color; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            t.raycastTarget = false;
            return t;
        }
    }
}
