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
            RenderSettings.ambientSkyColor = new Color(0.36f, 0.28f, 0.26f);
            RenderSettings.ambientEquatorColor = new Color(0.27f, 0.21f, 0.18f);
            RenderSettings.ambientGroundColor = new Color(0.14f, 0.11f, 0.09f);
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
            var kitchen = Loc01DetailBuilder.KitchenLampPos + Vector3.down * 0.12f;
            var living = Loc01DetailBuilder.LivingLampPos + Vector3.down * 0.12f;
            AddLight(parent, "LuzCozinha", LightType.Point, kitchen, Quaternion.identity, new Color(1f, 0.85f, 0.6f), 5f, 9f, 0f, true, UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium);
            AddLight(parent, "LuzSala", LightType.Point, living, Quaternion.identity, new Color(1f, 0.72f, 0.45f), 5f, 9f, 0f, true, UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow);
            // Manchas de luz entrando pelas janelas da frente (sem sombra, para atravessar a parede)
            var spotRot = Quaternion.Euler(58f, 0f, 0f);
            AddLight(parent, "LuzJanelaCozinha", LightType.Spot, new Vector3(-9f, 2.4f, -4.6f), spotRot, new Color(1f, 0.85f, 0.55f), 40f, 9f, 75f, false, 0);
            AddLight(parent, "LuzJanelaSala", LightType.Spot, new Vector3(-1.5f, 2.4f, -4.6f), spotRot, new Color(1f, 0.8f, 0.5f), 40f, 9f, 75f, false, 0);
        }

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
