using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Materiais PBR da Loc01 (texturas CC0 do Poly Haven + as texturas desenhadas do projeto).
    /// O tiling é em metros: as malhas têm UV em metros do mundo (Loc01Prims), então a escala do material é 1/tamanho do ladrilho.
    /// Cores acima de 1 clareiam a textura (as do Poly Haven são cinzas e escuras).
    /// </summary>
    public class Loc01Materials
    {
        public const string TexDir = Loc01Util.ArtDir + "/Tex";

        public Material Wall, WallCap, Skirting, Kitchen, Living, Grass, Glass, Wood, Gold, Tile;
        public Material WoodDark, WoodLight, Inox, White, Black, DarkMetal, Azulejo, Curtain, CurtainLiving;
        public Material RugLiving, RugKitchen, TvScreen, Fabric, Ceramic, Green;
        public Material Sheet, Blanket, PaintYellow, PaintBlue, Tarp, Tape, Plaster, Cardboard, Porcelain;
        public Material[] Books;
        public Material StairPlaster;

        public static Loc01Materials Create()
        {
            var m = new Loc01Materials();
            m.Wall = Pbr("M_Loc01_Parede", "plastered_wall_04", new Color(1.55f, 1.45f, 1.28f), 2f, 0.08f, true, 2f);
            // Topo do corte da parede: o mesmo reboco em tom mais escuro (não preto)
            m.WallCap = Plain("M_Loc01_ParedeCorte", new Color(0.62f, 0.52f, 0.38f), 0.1f);
            m.Skirting = Plain("M_Loc01_Rodape", new Color(0.9f, 0.85f, 0.74f), 0.25f);
            m.Plaster = Plain("M_Loc01_Gesso", new Color(0.82f, 0.78f, 0.7f), 0.1f);
            m.Sheet = Plain("M_Loc01_Lencol", new Color(0.82f, 0.8f, 0.72f), 0.1f);
            m.Blanket = Single("M_Loc01_Colcha", "toalha_cozinha.png", new Color(0.7f, 0.85f, 1f), 0.6f, 0.05f);
            m.PaintYellow = Plain("M_Loc01_TintaAmarela", new Color(0.95f, 0.8f, 0.4f), 0.35f);
            m.PaintBlue = Plain("M_Loc01_TintaAzul", new Color(0.4f, 0.62f, 0.8f), 0.35f);
            m.Tarp = Plain("M_Loc01_Lona", new Color(0.75f, 0.78f, 0.8f), 0.45f);
            m.Cardboard = Plain("M_Loc01_Papelao", new Color(0.62f, 0.47f, 0.3f), 0.1f);
            m.Porcelain = Plain("M_Loc01_Porcelana", new Color(0.92f, 0.92f, 0.9f), 0.8f);
            m.Tape = Plain("M_Loc01_FitaCrepe", new Color(0.85f, 0.8f, 0.6f), 0.1f);
            m.StairPlaster = Pbr("M_Loc01_RebocoEscada", "plastered_wall_04", new Color(2.1f, 2.05f, 1.95f), 1.6f, 0.08f, false);
            m.Kitchen = Pbr("M_Loc01_PisoCozinha", "floor_tiles_06", new Color(1.48f, 1.45f, 1.34f), 1.4f, 0.3f, false);
            m.Living = Pbr("M_Loc01_PisoSala", "rectangular_parquet", new Color(1.22f, 1.12f, 0.98f), 1.8f, 0.3f, true);
            m.Grass = Pbr("M_Loc01_Grama", "leafy_grass", new Color(0.5f, 0.62f, 0.42f), 3f, 0f, false);
            m.Tile = Pbr("M_Loc01_Telha", "roof_09", new Color(1.1f, 0.85f, 0.75f), 2.5f, 0.2f, false);
            m.Wood = Pbr("M_Loc01_MadeiraEscura", "wood_floor_worn", new Color(0.68f, 0.53f, 0.4f), 1.2f, 0.3f, false);
            m.WoodDark = m.Wood;
            m.WoodLight = Pbr("M_Loc01_MadeiraClara", "wood_floor_worn", new Color(1.5f, 1.15f, 0.8f), 1.2f, 0.3f, false);
            m.Glass = Plain("M_Loc01_Vidro", new Color(0.45f, 0.62f, 0.7f), 0.6f);
            m.Gold = Plain("M_Loc01_Dourado", new Color(0.85f, 0.65f, 0.2f), 0.5f, 0.6f);
            m.Inox = Single("M_Loc01_Inox", "inox.png", Color.white, 0.8f, 0.55f, 0.6f);
            m.White = Plain("M_Loc01_Branco", new Color(0.88f, 0.88f, 0.85f), 0.45f);
            m.Black = Plain("M_Loc01_Preto", new Color(0.04f, 0.04f, 0.045f), 0.5f);
            m.DarkMetal = Plain("M_Loc01_MetalEscuro", new Color(0.2f, 0.2f, 0.22f), 0.45f, 0.5f);
            m.Azulejo = Single("M_Loc01_Azulejo", "azulejo.png", Color.white, 1.2f, 0.6f);
            m.Curtain = Single("M_Loc01_Cortina", "cortina.png", Color.white, 0.6f, 0.05f);
            m.CurtainLiving = Single("M_Loc01_CortinaSala", "cortina_sala.png", Color.white, 0.6f, 0.05f);
            m.RugLiving = Single("M_Loc01_TapeteSala", "tapete_sala.png", Color.white, 1f, 0.02f);
            m.RugLiving.SetTextureScale("_BaseMap", new Vector2(1f / Loc01Plan.RugWidth, 1f / Loc01Plan.RugDepth)); // uma imagem só sobre o tapete
            m.RugKitchen = Single("M_Loc01_TapeteCozinha", "tapete_cozinha.png", Color.white, 1f, 0.02f);
            m.RugKitchen.SetTextureScale("_BaseMap", new Vector2(1f / 1.4f, 1f / 0.7f));
            m.Fabric = Single("M_Loc01_Toalha", "toalha_cozinha.png", Color.white, 0.5f, 0.05f);
            m.Ceramic = Plain("M_Loc01_Ceramica", new Color(0.85f, 0.83f, 0.78f), 0.7f);
            m.Green = Plain("M_Loc01_VerdeEscuro", new Color(0.12f, 0.3f, 0.18f), 0.2f);
            var bookColors = new[]
            {
                new Color(0.45f, 0.1f, 0.1f), new Color(0.12f, 0.22f, 0.4f), new Color(0.12f, 0.3f, 0.18f),
                new Color(0.35f, 0.22f, 0.12f), new Color(0.7f, 0.55f, 0.18f), new Color(0.75f, 0.7f, 0.6f)
            };
            m.Books = new Material[bookColors.Length];
            for (int i = 0; i < bookColors.Length; i++) m.Books[i] = Plain("M_Loc01_Livro" + (i + 1), bookColors[i], 0.3f);
            foreach (var cloth in new[] { m.Sheet, m.Blanket, m.Curtain, m.CurtainLiving }) Cloth(cloth);
            m.TvScreen = Plain("M_Loc01_TvTela", new Color(0.02f, 0.03f, 0.05f), 0.9f);
            EnableEmission(m.TvScreen);
            m.TvScreen.SetColor("_EmissionColor", new Color(0.03f, 0.06f, 0.1f));
            EditorUtility.SetDirty(m.TvScreen);
            return m;
        }

        /// <summary>Material com Base + Normal (+ AO) do Poly Haven: arquivos {nome}_diff_1k, _nor_gl_1k e _ao_1k em TexDir.</summary>
        public static Material Pbr(string name, string tex, Color color, float tileMeters, float smooth, bool ao, float bump = 1f)
        {
            var mat = Loc01Util.GetMaterial(name, TexDir + "/" + tex + "_diff_1k.jpg", color, Vector2.one * (1f / tileMeters), smooth);
            var normal = LoadTex(TexDir + "/" + tex + "_nor_gl_1k.jpg", true);
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", bump);
            SetKeyword(mat, "_NORMALMAP", normal != null);
            var occlusion = ao ? LoadTex(TexDir + "/" + tex + "_ao_1k.jpg", false) : null;
            mat.SetTexture("_OcclusionMap", occlusion);
            SetKeyword(mat, "_OCCLUSIONMAP", occlusion != null);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Textura desenhada do projeto (sem normal).</summary>
        public static Material Single(string name, string file, Color color, float tileMeters, float smooth, float metallic = 0f)
        {
            var mat = Loc01Util.GetMaterial(name, TexDir + "/" + file, color, Vector2.one * (1f / tileMeters), smooth);
            mat.SetFloat("_Metallic", metallic);
            mat.SetTexture("_BumpMap", null);
            SetKeyword(mat, "_NORMALMAP", false);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Acabamento de tecido: relevo de trama e brilho baixo.</summary>
        public static Material Cloth(Material mat)
        {
            mat.SetTexture("_BumpMap", Loc01KitchenTextures.Weave());
            mat.SetFloat("_BumpScale", 1f);
            mat.SetFloat("_Smoothness", 0.06f);
            SetKeyword(mat, "_NORMALMAP", true);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static Material Plain(string name, Color color, float smooth, float metallic = 0f)
        {
            var mat = Loc01Util.GetMaterial(name, null, color, Vector2.one, smooth);
            mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>
        /// Liga a emissão de um jeito que sobrevive à reimportação: a URP recalcula o keyword _EMISSION a partir de
        /// globalIlluminationFlags (precisa de RealtimeDirectEmission); só EnableKeyword se perde.
        /// </summary>
        public static void EnableEmission(Material mat)
        {
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            mat.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(mat);
        }

        static void SetKeyword(Material mat, string keyword, bool on)
        {
            if (on) mat.EnableKeyword(keyword); else mat.DisableKeyword(keyword);
        }

        /// <summary>Carrega a textura; mapa normal é reimportado como Normal Map (a Unity espera OpenGL, igual ao nor_gl do Poly Haven).</summary>
        static Texture2D LoadTex(string path, bool normalMap)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return null;
            if (normalMap && imp.textureType != TextureImporterType.NormalMap)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
