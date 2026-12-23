// Contorno escuro nas quinas e silhuetas (jeito "Enigma do Medo"): bordas por profundidade (segunda derivada,
// ignora planos inclinados como o chão) e por normal. Usado pelo Full Screen Pass Renderer Feature do PC_Renderer.
Shader "Game/Contorno"
{
    Properties
    {
        _CorContorno ("Cor do contorno", Color) = (0.06, 0.035, 0.025, 1)
        _Espessura ("Espessura (pixels)", Range(0.5, 3)) = 1.0
        _LimiarProfundidade ("Limiar de profundidade (relativo)", Range(0.001, 0.2)) = 0.012
        _LimiarNormal ("Limiar de normal", Range(0.05, 2)) = 0.55
        _Forca ("Força", Range(0, 1)) = 0.85
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "Contorno"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _CorContorno;
                float _Espessura;
                float _LimiarProfundidade;
                float _LimiarNormal;
                float _Forca;
            CBUFFER_END

            float ProfundidadeLinear(float2 uv)
            {
                return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
            }

            bool Sprite(float3 normal)
            {
                float length2 = dot(normal, normal);
                return length2 > 0.01 && length2 < 0.2;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 cor = LOAD_TEXTURE2D_X(_BlitTexture, uint2(input.positionCS.xy));

                float2 px = _BlitTexture_TexelSize.xy * _Espessura;
                float2 uvR = uv + float2(px.x, 0);
                float2 uvL = uv - float2(px.x, 0);
                float2 uvU = uv + float2(0, px.y);
                float2 uvD = uv - float2(0, px.y);

                float d = ProfundidadeLinear(uv);
                float dR = ProfundidadeLinear(uvR);
                float dL = ProfundidadeLinear(uvL);
                float dU = ProfundidadeLinear(uvU);
                float dD = ProfundidadeLinear(uvD);
                // Segunda derivada: nula em qualquer plano, grande só em degraus de profundidade
                float lap = abs(dR + dL - 2.0 * d) + abs(dU + dD - 2.0 * d);
                float bordaProfundidade = smoothstep(_LimiarProfundidade * 0.6, _LimiarProfundidade, lap / max(d, 0.01));

                float3 n = SampleSceneNormals(uv);
                float difNormal = (1.0 - dot(n, SampleSceneNormals(uvR))) + (1.0 - dot(n, SampleSceneNormals(uvL)))
                                + (1.0 - dot(n, SampleSceneNormals(uvU))) + (1.0 - dot(n, SampleSceneNormals(uvD)));
                float bordaNormal = smoothstep(_LimiarNormal * 0.6, _LimiarNormal, difNormal);

                float borda = saturate(max(bordaProfundidade, bordaNormal)) * _Forca;
                // Personagens (Game/SpriteLit) escrevem uma normal curta: a folha já tem o contorno dela, não somar outro por cima
                if (Sprite(n) || Sprite(SampleSceneNormals(uvR)) || Sprite(SampleSceneNormals(uvL)) || Sprite(SampleSceneNormals(uvU)) || Sprite(SampleSceneNormals(uvD))) borda = 0;
                return half4(lerp(cor.rgb, _CorContorno.rgb, borda), cor.a);
            }
            ENDHLSL
        }
    }
}
