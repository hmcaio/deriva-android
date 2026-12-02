// SPDX-License-Identifier: GPL-3.0-or-later
// Camera-facing soft glow, standing in for the built-in light halo. Drawn by LightHalo.cs.
Shader "Custom/LightHalo"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend OneMinusDstColor One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "DerivaFog.hlsl"

            half4 _HaloColor;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half fog : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings output;
                float3 centerWS = TransformObjectToWorld(float3(0, 0, 0));
                float diameter = length(float3(UNITY_MATRIX_M[0][0], UNITY_MATRIX_M[1][0], UNITY_MATRIX_M[2][0]));
                float3 positionVS = TransformWorldToView(centerWS) + float3(positionOS.xy * diameter, 0);
                output.positionCS = TransformWViewToHClip(positionVS);
                output.uv = positionOS.xy * 2.0;
                output.fog = DerivaFog(centerWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half glow = saturate(1.0 - length(input.uv));
                return half4(_HaloColor.rgb * (glow * glow * input.fog), 1.0);
            }
            ENDHLSL
        }
    }
}
