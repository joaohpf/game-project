using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>
    /// Materiais do quintal e da área do churrasco: reboco amarelado, concreto, tijolo à vista (com fuligem), tinta verde do portão,
    /// pedra da bancada, carvão, brasa e fumaça. Texturas CC0 do Poly Haven (acervo do jogo antigo) e as do próprio projeto.
    /// Mesmos tons do materiais_quintal.gd do Godot.
    /// </summary>
    public class Loc01YardMaterials
    {
        public Material Plaster, Concrete, ConcreteCap, Brick, BrickSoot, GatePaint, Stone, Charcoal, Ember, Skewer, SteelBlack;
        public Material Sausage, Meat, WoodPole, Checker, Smoke, Metal;
        public Material Soda, Beer, CapRed, Vinaigrette, Cooler, CoolerLid, Bulb, Gray;
        public Material Glass, Ice, Clay, Salt, Paper;

        public static Loc01YardMaterials Create(Loc01Materials house)
        {
            var m = new Loc01YardMaterials();
            m.Plaster = Loc01Materials.Pbr("M_Quintal_Reboco", "yellow_plaster", new Color(1.28f, 1.2f, 1.12f), 1.0f, 0.1f, false);
            m.Concrete = Loc01Materials.Pbr("M_Quintal_Cimento", "concrete_floor_worn_001", new Color(2.0f, 1.85f, 1.65f), 1.0f, 0.12f, false);
            m.ConcreteCap = Loc01Materials.Pbr("M_Quintal_Concreto", "concrete_floor_worn_001", new Color(1.5f, 1.4f, 1.3f), 0.6f, 0.14f, false, 2f);
            m.Brick = Loc01Materials.Pbr("M_Quintal_Tijolo", "red_brick_03", new Color(1.15f, 1.05f, 1.0f), 1.0f, 0.1f, false);
            // Tijolo com fuligem da coifa: o mesmo tijolo bem mais escuro
            m.BrickSoot = Loc01Materials.Pbr("M_Quintal_TijoloFuligem", "red_brick_03", new Color(0.42f, 0.38f, 0.36f), 1.0f, 0.1f, false);
            m.Stone = Loc01KitchenFinish.Textured("M_Quintal_Pedra", Loc01KitchenTextures.Stone(), new Color(0.92f, 0.86f, 0.78f), 0.8f);
            // Pinturas e plástico: o reboco em relevo, tingido, dá mancha e marca de uso no lugar da cor lisa
            m.GatePaint = Loc01Materials.Pbr("M_Quintal_TintaPortao", "plastered_wall_04", new Color(0.27f, 0.56f, 0.44f), 0.7f, 0.5f, false, 0.9f);
            m.Charcoal = Loc01Materials.Plain("M_Quintal_Carvao", new Color(0.06f, 0.055f, 0.05f), 0.05f);
            m.Ember = Loc01Materials.Plain("M_Quintal_Brasa", new Color(0.55f, 0.13f, 0.03f), 0.1f);
            Loc01Materials.EnableEmission(m.Ember);
            m.Ember.SetColor("_EmissionColor", new Color(1.9f, 0.45f, 0.08f));
            m.Skewer = Loc01Materials.Plain("M_Quintal_Espeto", new Color(0.7f, 0.7f, 0.72f), 0.35f, 1f);
            m.SteelBlack = Loc01Materials.Plain("M_Quintal_MetalPreto", new Color(0.1f, 0.1f, 0.11f), 0.55f, 0.75f);
            m.Metal = house.Inox;
            m.WoodPole = Loc01Materials.Pbr("M_Quintal_MadeiraPoste", "casca_tronco", new Color(1.5f, 1.2f, 0.95f), 0.35f, 0.15f, false);
            m.Sausage = Loc01Materials.Single("M_Quintal_Linguica", "linguica.png", Color.white, 0.5f, 0.4f);
            m.Meat = Loc01Materials.Single("M_Quintal_Carne", "carne.png", Color.white, 0.5f, 0.4f);
            m.Checker = Loc01Materials.Single("M_Quintal_ToalhaXadrez", "toalha_xadrez.png", Color.white, 0.5f, 0.05f);
            m.Soda = Loc01Materials.Plain("M_Quintal_Refrigerante", new Color(0.22f, 0.09f, 0.04f), 0.94f);
            m.Beer = Loc01Materials.Plain("M_Quintal_Cerveja", new Color(0.3f, 0.16f, 0.04f), 0.94f);
            m.CapRed = Loc01Materials.Plain("M_Quintal_Tampinha", new Color(0.75f, 0.12f, 0.1f), 0.4f);
            m.Vinaigrette = Loc01Materials.Plain("M_Quintal_Vinagrete", new Color(0.72f, 0.2f, 0.12f), 0.6f);
            m.Cooler = Loc01Materials.Pbr("M_Quintal_CaixaGelo", "plastered_wall_04", new Color(0.2f, 0.45f, 0.82f), 0.4f, 0.55f, false, 0.35f);
            m.CoolerLid = Loc01Materials.Plain("M_Quintal_CaixaGeloTampa", new Color(0.85f, 0.86f, 0.85f), 0.5f);
            m.Bulb = Loc01Materials.Plain("M_Quintal_Lampadinha", new Color(1f, 0.82f, 0.5f), 0.3f);
            Loc01Materials.EnableEmission(m.Bulb);
            m.Bulb.SetColor("_EmissionColor", new Color(2.4f, 1.5f, 0.6f));
            m.Glass = Loc01Materials.Plain("M_Quintal_VidroCopo", Color.white, 0.95f);
            Configure(m.Glass, new Color(0.78f, 0.92f, 0.95f, 0.38f));
            m.Ice = Loc01Materials.Plain("M_Quintal_Gelo", new Color(0.8f, 0.9f, 0.95f), 0.9f);
            m.Clay = Loc01Materials.Plain("M_Quintal_Barro", new Color(0.62f, 0.32f, 0.2f), 0.25f);
            m.Salt = Loc01Materials.Plain("M_Quintal_Sal", new Color(0.93f, 0.92f, 0.9f), 0.15f);
            m.Paper = Loc01Materials.Pbr("M_Quintal_PapelKraft", "plastered_wall_04", new Color(0.72f, 0.52f, 0.32f), 0.5f, 0.08f, false, 0.8f);
            m.Gray = Loc01Materials.Plain("M_Quintal_CinzaEletroduto", new Color(0.55f, 0.55f, 0.55f), 0.3f);
            // Fumaça: nuvem macia (disco com ruído, borda suave), cinza quente
            m.Smoke = Transparent("M_Quintal_Fumaca", "fumaca_nuvem.png", new Color(0.64f, 0.58f, 0.53f, 1f), "Universal Render Pipeline/Particles/Unlit");
            return m;
        }

        /// <summary>Material translúcido sem escrita de profundidade (fumaça, manchas no chão). A cor da mancha é dada por quem usa (veja Stain).</summary>
        static Material Transparent(string name, string file, Color color, string shaderName)
        {
            var mat = Loc01Util.GetMaterial(name, Loc01Materials.TexDir + "/" + file, color, Vector2.one);
            mat.shader = Shader.Find(shaderName);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Loc01Materials.TexDir + "/" + file));
            Configure(mat, color);
            return mat;
        }

        static void Configure(Material mat, Color color)
        {
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
        }

        /// <summary>Mancha no chão: uma cópia translúcida (cor e opacidade próprias) da textura de mancha. Sem decal (a Unity pede uma feature do renderer).</summary>
        public Material Stain(string name, Color color)
        {
            var mat = Transparent("M_Quintal_" + name, "mancha_cinza.png", color, "Universal Render Pipeline/Unlit");
            return mat;
        }
    }
}
