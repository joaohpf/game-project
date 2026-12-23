// Personagens em folha de pixel art: recorte por alfa, recebem a luz principal e as adicionais (com sombra e cookie) sem depender do
// ângulo do billboard, têm um piso de luz para o rosto nunca sumir e um fio de luz na borda do lado da luz mais forte.
// No DepthNormals escrevem uma normal curta (marca de sprite): o Game/Contorno não desenha contorno por cima deles.
Shader "Game/SpriteLit"
{
    Properties
    {
        _BaseMap ("Folha", 2D) = "white" {}
        _BaseColor ("Cor", Color) = (1, 1, 1, 1)
        _Cutoff ("Recorte", Range(0, 1)) = 0.5
        [HideInInspector] _AlphaClip ("Recorte por alfa", Float) = 1
        _CellPixels ("Pixels da célula (x, y)", Vector) = (64, 108, 0, 0)
        _LightFloor ("Piso de luz", Range(0, 1)) = 0.42
        _LightGain ("Ganho da luz", Range(0, 2)) = 0.62
        _LightMax ("Teto da luz", Range(0.5, 2)) = 1.12
        _Tint ("Quanto a cor da luz tinge", Range(0, 1)) = 0.5
        _RimStrength ("Fio de luz na borda", Range(0, 1)) = 0.55
    }
    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _CellPixels;
            half _Cutoff, _AlphaClip, _LightFloor, _LightGain, _LightMax, _Tint, _RimStrength;
        CBUFFER_END

        struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
        struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; };

        Varyings Vert(Attributes input)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            return o;
        }

        half4 Albedo(float2 uv)
        {
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor;
            clip(c.a - _Cutoff);
            return c;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // soma uma luz (sem depender da normal do quad) e lembra a mais forte para o fio de borda
            void Add(Light light, float3 normal, inout half3 total, inout half3 strongColor, inout float3 strongDir, inout half strongest)
            {
                half3 radiance = light.color * light.distanceAttenuation * light.shadowAttenuation;
                radiance *= saturate(dot(light.direction, normal) * 0.35 + 0.65);
                total += radiance;
                half power = dot(radiance, half3(0.3, 0.6, 0.1));
                if (power > strongest) { strongest = power; strongColor = radiance; strongDir = light.direction; }
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 albedo = Albedo(input.uv);
                float3 positionWS = input.positionWS;
                float3 normal = normalize(normalize(GetCameraPositionWS() - positionWS) + float3(0, 0.6, 0));

                half3 total = SampleSH(normal);
                half3 strongColor = 0;
                float3 strongDir = float3(0, 1, 0);
                half strongest = 0;
                Add(GetMainLight(TransformWorldToShadowCoord(positionWS)), normal, total, strongColor, strongDir, strongest);

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Add(GetAdditionalLight(lightIndex, positionWS, half4(1, 1, 1, 1)), normal, total, strongColor, strongDir, strongest);
                LIGHT_LOOP_END
                #endif

                half luma = dot(total, half3(0.3, 0.6, 0.1));
                half3 light = min(_LightFloor + lerp(luma.xxx, total, _Tint) * _LightGain, _LightMax);
                half3 color = albedo.rgb * light;

                // fio de luz: este pixel está na borda se o vizinho (1 pixel da folha) do lado da luz é transparente
                float2 toward = float2(dot(strongDir, UNITY_MATRIX_V[0].xyz), dot(strongDir, UNITY_MATRIX_V[1].xyz));
                float2 uv = input.uv + round(normalize(toward + 0.0001)) * _BaseMap_ST.xy / _CellPixels.xy;
                bool inside = all(uv >= _BaseMap_ST.zw) && all(uv <= _BaseMap_ST.zw + _BaseMap_ST.xy);
                half neighbor = inside ? SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a : 0;
                if (neighbor < _Cutoff) color += min(strongColor, 1.0) * _RimStrength;

                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half Frag(Varyings input) : SV_Target { Albedo(input.uv); return input.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Varyings input) : SV_Target { Albedo(input.uv); return half4(0, 0.25, 0, 0); } // normal curta = sprite
            ENDHLSL
        }
    }
}
