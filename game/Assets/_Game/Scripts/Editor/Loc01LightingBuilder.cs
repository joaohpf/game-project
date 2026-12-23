using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Editor
{
    /// <summary>
    /// Luz da Loc01: fim de tarde quente. Sol baixo e alaranjado (sombras longas), ambiente em 3 tons (céu pêssego, chão marrom),
    /// céu procedural de pôr do sol e névoa quente leve: o terreno some num fundo âmbar, nunca preto. Dentro de casa a luz vem das lâmpadas e luminárias.
    /// </summary>
    public static class Loc01LightingBuilder
    {
        public static readonly Color FogColor = new Color(0.5f, 0.33f, 0.26f);
        public const string SkyMaterialPath = Loc01Util.ArtDir + "/M_Ceu_FimDeTarde.mat";

        // Ambiente: fora (o fim de tarde) e dentro de casa (mais baixo, para as lâmpadas e janelas darem volume)
        public static readonly Color OutsideSky = new Color(0.36f, 0.28f, 0.26f), OutsideEquator = new Color(0.27f, 0.21f, 0.18f), OutsideGround = new Color(0.14f, 0.11f, 0.09f);
        public static readonly Color InsideSky = new Color(0.22f, 0.185f, 0.19f), InsideEquator = new Color(0.165f, 0.135f, 0.128f), InsideGround = new Color(0.088f, 0.072f, 0.066f);
        public const string WindowCookiePath = Loc01Util.ArtDir + "/Cookie_Janela.asset";
        public const float SunElevation = 30f;
        public const float SunYaw = -50f;

        /// <summary>Céu procedural de pôr do sol (Skybox/Procedural): topo âmbar, horizonte alaranjado, o sol baixo aparece pela direção da luz principal.</summary>
        static Material SkyMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Skybox/Procedural"));
                AssetDatabase.CreateAsset(mat, SkyMaterialPath);
            }
            mat.SetColor("_SkyTint", new Color(0.9f, 0.55f, 0.38f));
            mat.SetColor("_GroundColor", new Color(0.5f, 0.34f, 0.27f));
            mat.SetFloat("_AtmosphereThickness", 1.5f);
            mat.SetFloat("_SunSize", 0.08f);
            mat.SetFloat("_Exposure", 1.15f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public const string PipelineAssetPath = "Assets/_Game/Settings/PC_RPAsset.asset";
        public const int AdditionalShadowResolution = 4096;

        /// <summary>Sobe a resolução do atlas de sombras das luzes adicionais do PC_RPAsset (pela API do Editor, sem editar o .asset à mão).</summary>
        public static void RaiseAdditionalShadowResolution()
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (asset == null) return;
            var so = new SerializedObject(asset);
            var prop = so.FindProperty("m_AdditionalLightsShadowmapResolution");
            if (prop == null || prop.intValue == AdditionalShadowResolution) return;
            prop.intValue = AdditionalShadowResolution;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        public static void Build(Transform parent)
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = OutsideSky;
            RenderSettings.ambientEquatorColor = OutsideEquator;
            RenderSettings.ambientGroundColor = OutsideGround;
            RenderSettings.skybox = SkyMaterial();
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.014f;
            RenderSettings.fogColor = FogColor;

            var sun = new GameObject("LuzPrincipal");
            sun.transform.SetParent(parent, false);
            sun.transform.rotation = Quaternion.Euler(SunElevation, SunYaw, 0f); // vem do leste-sudeste (atrás da câmera), baixo
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1f, 0.68f, 0.42f);
            l.intensity = 0.85f;
            l.shadows = LightShadows.Soft;
            RenderSettings.sun = l;

            // Lâmpadas de teto (o modelo do Poly Haven fica logo acima da luz)
            var kitchen = Loc01Plan.KitchenLamp + Vector3.down * 0.12f;
            var living = Loc01Plan.LivingLamp + Vector3.down * 0.12f;
            // poças de luz locais (alcance curto, com sombra)
            AddLight(parent, "LuzCozinha", LightType.Point, kitchen, Quaternion.identity, new Color(1f, 0.84f, 0.64f), 1.9f, 5f, 0f, true, UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium);
            AddLight(parent, "LuzSala", LightType.Point, living, Quaternion.identity, new Color(1f, 0.84f, 0.66f), 3.1f, 5.5f, 0f, true, UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
            // Sol pelas janelas: o cookie recorta a mancha no formato da janela e a sombra desenha os móveis nela
            var cookie = WindowCookie();
            // cozinha: sol baixo e forte, concentrado, entrando pela janela oeste (a que a câmera vê), com o feixe de poeira
            var high = UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierHigh;
            AddLight(parent, "LuzJanelaCozinha", LightType.Spot, Loc01SunBeam.LightPosition, Loc01SunBeam.Rotation, new Color(1f, 0.84f, 0.58f), 78f, 8f, 46f, true, high).cookie = cookie;
            Loc01SunBeam.Build(parent);
            // sala: mais fraca, cai na mesa (o brilho dos objetos precisa aparecer)
            AddLight(parent, "LuzJanelaSala", LightType.Spot, new Vector3(Loc01Plan.LivingWindowX + 0.1f, 2.6f, Loc01Plan.FrontZ + 0.4f), Quaternion.Euler(48f, -8f, 0f), new Color(1f, 0.8f, 0.56f), 28f, 8f, 68f, true,
                UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium).cookie = cookie;
        }

        /// <summary>Recorte de janela (2 x 3 vidros) para o cookie dos spots; gerado uma vez.</summary>
        static Texture2D WindowCookie()
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(WindowCookiePath);
            if (tex != null) return tex;
            const int size = 128;
            tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Cookie_Janela", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size, v = (y + 0.5f) / size;
                    float frame = Mathf.Min(Edge(u, 0.2f, 0.8f), Edge(v, 0.12f, 0.88f));
                    float muntins = Mathf.Min(Edge(Mathf.Abs(u - 0.5f), 0.02f, 1f), Edge(Mathf.Abs(Mathf.Repeat((v - 0.12f) / 0.2533f + 0.5f, 1f) - 0.5f), 0.07f, 1f));
                    byte b = (byte)(255f * frame * Mathf.Lerp(0.15f, 1f, muntins));
                    pixels[y * size + x] = new Color32(b, b, b, b);
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            AssetDatabase.CreateAsset(tex, WindowCookiePath);
            return tex;
        }

        static float Edge(float value, float min, float max) => Mathf.Clamp01((value - min) / 0.03f) * Mathf.Clamp01((max - value) / 0.03f);

        public static Light AddLight(Transform parent, string name, LightType type, Vector3 pos, Quaternion rot, Color color, float intensity, float range, float spotAngle, bool shadows, int shadowTier)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            if (type == LightType.Spot) l.spotAngle = spotAngle;
            ConfigureShadows(l, shadows, shadowTier);
            return l;
        }

        /// <summary>Sombra suave (ou nenhuma) e resolução no atlas de sombras (Low=256, Medium=512): vários pontos cabem no atlas de 2048.</summary>
        public static void ConfigureShadows(Light l, bool shadows, int tier)
        {
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            if (!shadows) return;
            l.shadowNormalBias = 0.5f;
            l.shadowStrength = 0.9f;
            var data = l.GetComponent<UniversalAdditionalLightData>();
            if (data == null) data = l.gameObject.AddComponent<UniversalAdditionalLightData>();
            // O setter público só funciona em Play Mode: grava o campo serializado
            var so = new UnityEditor.SerializedObject(data);
            so.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = tier;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
