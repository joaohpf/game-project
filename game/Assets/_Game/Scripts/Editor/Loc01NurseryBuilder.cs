using Game.Locations;
using UnityEngine;
using P = Game.Editor.Loc01Prims;

namespace Game.Editor
{
    /// <summary>
    /// Quartinho do bebê aberto (cenas 6 e 7): a janela e o sol, as sobras do berço, o quarto sem cor da cena 7 e a pintura: lona, balde, bandeja, escada, caixas com o berço desmontado, a lata e o banquinho
    /// da Bruna com o biscoito. Começa desligado; o NurseryStates troca o bloco escuro por ele em jogo. O caminho da porta até a
    /// janela (leste) e até a parede norte fica livre para o berço da etapa C.
    /// </summary>
    public static class Loc01NurseryBuilder
    {
        public const string RoomName = "QuartoBebe", OpenName = "QuartoBebeAberto";
        public const string LadderName = "EscadaPintor", CoverName = "CaixaDaBruna", CribBoxName = "CaixaBerco", StoolName = "Banquinho";
        const float Y0 = Loc01Util.UpperFloorY;

        public const string WindowName = "JanelaQuartinho", SunName = "SolDoQuartinho", CribStuffName = "SobraDoBerco";
        public const string ColdName = "QuartinhoCena7", BabyBoxSpotName = "CaixaQuartoDoBebe";
        // SUPOSIÇÃO: a janela do quartinho é na parede norte, a que a câmera mostra
        public const float WindowX = 0.75f, WindowY = Y0 + 1.55f, WindowW = 1f, WindowH = 1.1f;
        const float ProfileSaturation = -55f; // SUPOSIÇÃO: quanto a cena 7 perde de cor
        public const string ColdProfilePath = "Assets/_Game/Settings/Loc01Cena7Profile.asset";
        /// <summary>Caixa vazia que sobra no canto depois que o berço sai das caixas (x, z, largura, fundo).</summary>
        public static Rect EmptyBox => new Rect(Loc01Plan.Nursery.xMax - 0.42f, Loc01Plan.Nursery.yMin + 0.04f, 0.38f, 0.38f);

        public static readonly Vector3 BrunaSeat = new Vector3(-0.5f, Y0 + 0.03f, 1.45f);
        public static readonly Vector3 DanielStart = new Vector3(0.4f, Y0 + 0.03f, 1.2f);

        public class Parts
        {
            public GameObject Open, Painting, Crib, Cold, Sun;
            public Transform Window;
        }

        public static Parts Build(Transform upper, Loc01Materials m)
        {
            var r = Loc01Plan.Nursery;
            var open = Loc01Util.Group(OpenName, upper);
            var window = BuildWindow(open, m, r);
            var sun = BuildSun(upper, m, r);
            var crib = BuildLeftovers(upper, m);
            var cold = BuildCold(upper, m, r);

            var room = Loc01Util.Group(RoomName, upper);
            Loc01Util.Box("Lona", room, new Vector3(r.center.x + 0.1f, Y0 + 0.008f, r.center.y + 0.1f), new Vector3(r.width - 0.35f, 0.012f, r.height - 0.45f), m.Tarp, false, false);

            // canto sudeste: o berço ainda desmontado, em caixas empilhadas (altas para aparecer por cima das paredes cortadas)
            var boxes = Loc01Util.Group(CribBoxName, room);
            boxes.localPosition = new Vector3(r.xMax - 0.68f, Y0, r.yMin + 0.45f);
            Loc01Util.Box("Caixa", boxes, new Vector3(0f, 0.15f, 0f), new Vector3(0.46f, 0.3f, 0.56f), m.Cardboard, true);
            Loc01Util.Box("CaixaDoMeio", boxes, new Vector3(0.01f, 0.43f, -0.01f), new Vector3(0.42f, 0.26f, 0.5f), m.Cardboard, false);
            Loc01Util.Box("CaixaDeCima", boxes, new Vector3(-0.01f, 0.65f, 0.01f), new Vector3(0.38f, 0.18f, 0.42f), m.Cardboard, false);
            Loc01Util.Box("Fita", boxes, new Vector3(-0.01f, 0.742f, 0.01f), new Vector3(0.07f, 0.004f, 0.42f), m.Tape, false, false);
            Loc01Props.Place("wooden_ladder_02", room, LadderName, new Vector3(r.xMax - 0.2f, Y0, r.yMin + 0.24f), 0f, 1.15f, true);

            // a lata de tinta aberta e a bandeja
            var can = P.At(room, "LataTinta", r.xMax - 0.3f, Y0, -(r.yMax - 0.25f));
            P.Cyl(can, "Corpo", 0f, 0.11f, 0f, 0.1f, 0.22f, m.DarkMetal);
            P.Cyl(can, "Tinta", 0f, 0.221f, 0f, 0.085f, 0.004f, m.PaintYellow);
            var tray = Loc01Util.Group("BandejaTinta", room);
            tray.localPosition = new Vector3(r.xMin + 0.32f, Y0 + 0.016f, r.yMax - 0.28f);
            Loc01Util.Box("Bandeja", tray, new Vector3(0f, 0.015f, 0f), new Vector3(0.3f, 0.03f, 0.24f), m.White, false, false);
            Loc01Util.Box("TintaBandeja", tray, new Vector3(0f, 0.032f, 0f), new Vector3(0.24f, 0.004f, 0.18f), m.PaintYellow, false, false);

            // banquinho da Bruna, a caixa que cobre as pernas dela (do lado da câmera) e o pacote de biscoito
            var stool = Loc01Util.Group(StoolName, room);
            stool.localPosition = BrunaSeat;
            Loc01Util.Box("Assento", stool, new Vector3(0f, 0.4f, 0f), new Vector3(0.34f, 0.05f, 0.34f), m.WoodLight, false);
            foreach (float x in new[] { -0.13f, 0.13f })
                foreach (float z in new[] { -0.13f, 0.13f })
                    Loc01Util.Box("Pe", stool, new Vector3(x, 0.19f, z), new Vector3(0.04f, 0.38f, 0.04f), m.WoodDark, false, false);
            var cover = Loc01Util.Group(CoverName, room);
            cover.localPosition = BrunaSeat + new Vector3(0.19f, -0.03f, -0.19f);
            cover.localRotation = Quaternion.Euler(0f, Loc01HouseBuilder.CameraYaw, 0f);
            Loc01Util.Box("Caixa", cover, new Vector3(0f, 0.24f, 0f), new Vector3(0.48f, 0.48f, 0.2f), m.Cardboard, true);
            var pack = Loc01Materials.Plain("M_Loc01_Biscoito", new Color(0.78f, 0.2f, 0.16f), 0.45f);
            var cookie = Loc01Materials.Plain("M_Loc01_BiscoitoMassa", new Color(0.82f, 0.62f, 0.34f), 0.05f);
            Loc01Util.Box("PacoteBiscoito", cover, new Vector3(0.11f, 0.52f, 0f), new Vector3(0.17f, 0.075f, 0.08f), pack, false, false);
            P.Cyl(cover, "Biscoito", -0.07f, 0.488f, 0f, 0.035f, 0.012f, cookie);

            return new Parts { Open = open.gameObject, Painting = room.gameObject, Crib = crib.gameObject, Cold = cold.gameObject, Sun = sun.gameObject, Window = window };
        }

        /// <summary>Janela na parede norte, a que a câmera mostra: vidro, caixilho, cortinas e o céu atrás (por fora ela atravessa a parede).</summary>
        static Transform BuildWindow(Transform parent, Loc01Materials m, Rect r)
        {
            var g = Loc01Util.Group(WindowName, parent);
            var c = new Vector3(WindowX, WindowY, Loc01Plan.UpperNorthZ);
            Loc01Util.Box("CeuNublado", g, new Vector3(WindowX, WindowY, r.yMax - 0.004f), new Vector3(WindowW, WindowH, 0.004f), Unlit("M_Loc01_CeuFrio", new Color(0.55f, 0.6f, 0.66f)), false, false);
            Loc01Util.Box("Vidro", g, c, new Vector3(WindowW, WindowH, 0.36f), m.Glass, false, false);
            Loc01DecorBuilder.Dress(g, c, true, WindowW, WindowH, m, m.Curtain, -1f);
            return g;
        }

        /// <summary>O sol: céu claro na janela, a mancha no chão com a cruz do caixilho e uma luz quente sem sombra.</summary>
        static Transform BuildSun(Transform upper, Loc01Materials m, Rect r)
        {
            var g = Loc01Util.Group(SunName, upper);
            Loc01Util.Box("CeuDeSol", g, new Vector3(WindowX, WindowY, r.yMax - 0.009f), new Vector3(WindowW, WindowH, 0.004f), Unlit("M_Loc01_CeuSol", new Color(1f, 0.93f, 0.72f)), false, false);
            var patch = Unlit("M_Loc01_ManchaDeSol", new Color(1f, 0.78f, 0.4f, 0.32f));
            patch.SetFloat("_Surface", 1f);
            patch.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            patch.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            patch.SetFloat("_ZWrite", 0f);
            patch.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            patch.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            UnityEditor.EditorUtility.SetDirty(patch);
            for (int row = 0; row < 2; row++)
                for (int col = 0; col < 2; col++)
                {
                    float z = r.yMax - 0.42f - row * 0.44f; // entra pela janela e cai para dentro, um pouco de lado
                    var pane = Loc01Util.Box("ManchaDeSol", g, new Vector3(WindowX - 0.24f + col * 0.48f - row * 0.14f, Y0 + 0.018f, z), new Vector3(0.44f, 0.002f, 0.4f), patch, false, false);
                    pane.GetComponent<MeshRenderer>().receiveShadows = false;
                }
            Loc01BedroomBuilder.AddLamp(g, "LuzDoSol", new Vector3(WindowX, Y0 + 1.5f, r.yMax - 0.5f), new Color(1f, 0.85f, 0.58f), 2.2f, 3.5f, false);
            return g;
        }

        static Material Unlit(string name, Color color)
        {
            var mat = Loc01Materials.Plain(name, color, 0f);
            mat.shader = Shader.Find("Universal Render Pipeline/Unlit");
            mat.SetColor("_BaseColor", color);
            UnityEditor.EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Depois que o berço sai: papelão dobrado no chão e uma caixa vazia no canto.</summary>
        static Transform BuildLeftovers(Transform upper, Loc01Materials m)
        {
            var g = Loc01Util.Group(CribStuffName, upper);
            var e = EmptyBox;
            Loc01Util.Box("CaixaVazia", g, new Vector3(e.center.x, Y0 + 0.14f, e.center.y), new Vector3(e.width, 0.28f, e.height), m.Cardboard, true);
            Loc01Util.Box("Papelao", g, new Vector3(e.center.x - 0.45f, Y0 + 0.012f, e.center.y), new Vector3(0.5f, 0.012f, 0.34f), m.Cardboard, false, false);
            return g;
        }

        /// <summary>Cena 7: caixas fechadas, luz fria e a imagem sem cor (Volume próprio, só enquanto este grupo está ligado).</summary>
        static Transform BuildCold(Transform upper, Loc01Materials m, Rect r)
        {
            var g = Loc01Util.Group(ColdName, upper);
            Vector3[] spots = { new Vector3(r.xMax - 0.3f, 0.18f, r.yMin + 0.3f), new Vector3(r.xMax - 0.3f, 0.5f, r.yMin + 0.3f), new Vector3(r.xMax - 0.28f, 0.18f, r.center.y) };
            foreach (var spot in spots)
            {
                var at = spot + Vector3.up * Y0;
                Loc01Util.Box("CaixaFechada", g, at, new Vector3(0.42f, 0.32f, 0.46f), m.Cardboard, true);
                Loc01Util.Box("Fita", g, at + Vector3.up * 0.162f, new Vector3(0.07f, 0.004f, 0.46f), m.Tape, false, false);
            }
            Loc01BedroomBuilder.AddLamp(g, "LuzFria", new Vector3(r.center.x, Y0 + 2f, r.center.y), new Color(0.62f, 0.72f, 0.9f), 1.2f, 4f, false);
            var volume = g.gameObject.AddComponent<UnityEngine.Rendering.Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = ColdProfile();
            return g;
        }

        static UnityEngine.Rendering.VolumeProfile ColdProfile()
        {
            var profile = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(ColdProfilePath);
            if (profile != null) return profile; // criado uma vez: recriar trocaria os IDs a cada montagem
            profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
            UnityEditor.AssetDatabase.CreateAsset(profile, ColdProfilePath);
            var grading = profile.Add<UnityEngine.Rendering.Universal.ColorAdjustments>();
            grading.name = "ColorAdjustments";
            grading.saturation.Override(ProfileSaturation);
            grading.postExposure.Override(-0.2f);
            grading.colorFilter.Override(new Color(0.82f, 0.9f, 1f));
            var balance = profile.Add<UnityEngine.Rendering.Universal.WhiteBalance>();
            balance.name = "WhiteBalance";
            balance.temperature.Override(-28f);
            UnityEditor.AssetDatabase.AddObjectToAsset(grading, profile);
            UnityEditor.AssetDatabase.AddObjectToAsset(balance, profile);
            UnityEditor.EditorUtility.SetDirty(profile);
            UnityEditor.AssetDatabase.SaveAssets();
            return profile;
        }
    }
}
