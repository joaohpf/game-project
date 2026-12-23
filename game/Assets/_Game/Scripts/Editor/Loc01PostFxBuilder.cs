using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Editor
{
    /// <summary>
    /// Pós-processamento da Loc01: Volume global (bloom leve, vinheta leve, color grading quente) e o contorno escuro
    /// nas quinas, como Full Screen Pass Renderer Feature do renderer do PC (shader Game/Contorno, sem pacote novo).
    /// O AO (SSAO) já é uma feature do PC_Renderer.
    /// </summary>
    public static class Loc01PostFxBuilder
    {
        public const string SettingsDir = "Assets/_Game/Settings";
        public const string PcRendererPath = SettingsDir + "/PC_Renderer.asset";
        public const string ProfilePath = SettingsDir + "/Loc01VolumeProfile.asset";
        public const string OutlineMaterialPath = SettingsDir + "/M_Loc01_Contorno.mat";
        public const string OutlineShaderName = "Game/Contorno";
        public const string OutlineShaderPath = "Assets/_Game/Shaders/Loc01Contorno.shader";
        public const string OutlineFeatureName = "ContornoEscuro";
        public const string VolumeName = "VolumePosProcessamento";

        public static void Build(Transform parent)
        {
            EnsureOutlineFeature();
            var volumeGo = new GameObject(VolumeName);
            volumeGo.transform.SetParent(parent, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = EnsureProfile();
        }

        /// <summary>Perfil do Volume: criado uma vez e regravado a cada build (valores sempre os do código).</summary>
        static VolumeProfile EnsureProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }
            foreach (var c in profile.components.ToArray()) profile.Remove(c.GetType());

            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(0.95f);
            bloom.intensity.Override(0.3f);
            bloom.scatter.Override(0.6f);
            bloom.tint.Override(new Color(1f, 0.9f, 0.75f));

            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.04f, 0.02f, 0.01f));

            var grading = profile.Add<ColorAdjustments>();
            grading.postExposure.Override(0.15f);
            grading.contrast.Override(12f);
            grading.saturation.Override(8f);
            grading.colorFilter.Override(new Color(1f, 0.95f, 0.88f));

            var balance = profile.Add<WhiteBalance>();
            balance.temperature.Override(12f);

            // Profundidade de campo leve (Bokeh): foco na distância da câmera ao Daniel; fundo e primeiro plano ficam suavemente desfocados
            var dof = profile.Add<DepthOfField>();
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focusDistance.Override(Loc01HouseBuilder.CameraDistance);
            dof.focalLength.Override(85f);
            dof.aperture.Override(2.0f);
            dof.bladeCount.Override(5);

            var tone = profile.Add<Tonemapping>();
            tone.mode.Override(TonemappingMode.Neutral);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        /// <summary>Shader do contorno. Na 1ª execução ele ainda pode não estar importado: importa de forma síncrona antes de falhar.</summary>
        public static Shader LoadOutlineShader()
        {
            var shader = Shader.Find(OutlineShaderName);
            if (shader != null) return shader;
            AssetDatabase.ImportAsset(OutlineShaderPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            shader = Shader.Find(OutlineShaderName);
            if (shader == null) shader = AssetDatabase.LoadAssetAtPath<Shader>(OutlineShaderPath);
            return shader;
        }

        /// <summary>Material do contorno (cor e espessura fixas aqui) e a feature no renderer do PC, sem duplicar.</summary>
        public static FullScreenPassRendererFeature EnsureOutlineFeature()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath);
            var shader = LoadOutlineShader();
            if (shader == null) throw new System.InvalidOperationException("Shader não encontrado: " + OutlineShaderName);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, OutlineMaterialPath);
            }
            mat.shader = shader;
            mat.SetColor("_CorContorno", new Color(0.06f, 0.035f, 0.025f));
            mat.SetFloat("_Espessura", 1f);
            mat.SetFloat("_LimiarProfundidade", 0.012f);
            mat.SetFloat("_LimiarNormal", 0.55f);
            mat.SetFloat("_Forca", 0.85f);
            EditorUtility.SetDirty(mat);

            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PcRendererPath);
            if (data == null) throw new System.InvalidOperationException("Renderer do PC não encontrado: " + PcRendererPath);
            FullScreenPassRendererFeature feature = null;
            foreach (var f in data.rendererFeatures)
                if (f is FullScreenPassRendererFeature fs && fs.name == OutlineFeatureName) feature = fs;
            bool isNew = feature == null;
            if (isNew)
            {
                feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
                feature.name = OutlineFeatureName;
            }
            feature.passMaterial = mat;
            feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing;
            feature.fetchColorBuffer = true;
            feature.requirements = ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal;
            feature.passIndex = 0;
            EditorUtility.SetDirty(feature);

            if (isNew)
            {
                AssetDatabase.AddObjectToAsset(feature, data);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);
                var so = new SerializedObject(data);
                var features = so.FindProperty("m_RendererFeatures");
                var map = so.FindProperty("m_RendererFeatureMap");
                features.arraySize++;
                features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = feature;
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return feature;
        }
    }
}
