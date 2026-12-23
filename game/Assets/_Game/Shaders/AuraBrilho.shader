// Halo quente atrás dos objetos que brilham (PulseGlow): quad virado para a câmera, soma luz (aditivo) para aparecer
// mesmo sobre o chão alaranjado. Existe porque o "Sprites/Default" não desenhava o halo num MeshRenderer no URP.
Shader "Game/AuraBrilho"
{
    Properties
    {
        _MainTex ("Gradiente radial", 2D) = "white" {}
        _Color ("Cor e intensidade (alfa)", Color) = (1, 0.9, 0.55, 0.9)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha One
        ZWrite Off
        ZTest Always // sem teste de profundidade: a mesa não pode cortar a metade de baixo do halo
        Cull Off

        Pass
        {
            Name "Aura"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half a = tex.a * _Color.a;
                return half4(_Color.rgb * tex.rgb * 2.0h, a); // x2: aditivo forte, para se destacar do chão alaranjado
            }
            ENDHLSL
        }
    }
}
