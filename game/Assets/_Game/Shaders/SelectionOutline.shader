// Contorno do objeto selecionado (SelectionOutline): o material "máscara" só marca a silhueta no stencil; o material "borda"
// desenha a malha deslocada alguns pixels e pinta só fora da marca, uma vez por pixel (o alfa do pulso não se acumula).
Shader "Game/SelectionOutline"
{
    Properties
    {
        _Color ("Cor", Color) = (1, 0.95, 0.8, 1)
        _Offset ("Deslocamento (pixels em 1080p)", Vector) = (0, 0, 0, 0)
        _ColorMask ("Canais (0 = só stencil)", Float) = 15
        _StencilComp ("Comparação do stencil", Float) = 6
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off
        ColorMask [_ColorMask]

        Stencil
        {
            Ref 128
            ReadMask 128
            WriteMask 128
            Comp [_StencilComp]
            Pass Replace
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            half4 _Color;
            float4 _Offset;

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                float4 p = TransformObjectToHClip(positionOS.xyz);
                float2 pixels = _Offset.xy * (_ScaledScreenParams.y / 1080.0);
                p.xy += pixels * 2.0 / _ScaledScreenParams.xy * p.w;
                return p;
            }

            half4 Frag() : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
