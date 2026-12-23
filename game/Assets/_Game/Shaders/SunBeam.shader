// Feixe de sol pela janela: planos aditivos fracos que somem para o chão e nas bordas, com grãos de poeira derivando devagar.
Shader "Game/SunBeam"
{
    Properties
    {
        _Color ("Cor", Color) = (1, 0.8, 0.5, 1)
        _Strength ("Força", Range(0, 0.5)) = 0.028
        _Dust ("Poeira", Range(0, 2)) = 0.3
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+20" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Strength, _Dust;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = input.uv;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // uv.x atravessa o feixe, uv.y vai da janela (0) ao chão (1)
                half edge = smoothstep(0.0, 0.25, input.uv.x) * smoothstep(1.0, 0.75, input.uv.x);
                half fade = smoothstep(0.0, 0.08, input.uv.y) * (1.0 - smoothstep(0.35, 1.0, input.uv.y));
                float3 p = (input.positionWS + float3(0.03, -0.015, 0.02) * _Time.y) * 34.0;
                float3 cell = floor(p);
                float h = frac(sin(dot(cell, float3(12.9898, 78.233, 37.719))) * 43758.5453);
                half mote = step(0.995, h) * smoothstep(0.45, 0.1, length(frac(p) - 0.5));
                half a = edge * fade * (_Strength + mote * _Dust * 0.5);
                return half4(_Color.rgb * a, 0);
            }
            ENDHLSL
        }
    }
}
