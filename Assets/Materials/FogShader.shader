// SPDX-License-Identifier: GPL-3.0-or-later
// Flat color, Lambert lit, then fogged. HLSL because the fog must blend over the lit result and
// the point lights need the 2014 falloff (ADR 0002). Supports the Forward path only.
Shader "Custom/FogShader"
{
    Properties
    {
        _ObjectColor ("Object color", Color) = (0.0, 0.0, 0.0, 1.0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 200

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _ObjectColor;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "DerivaFog.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half fog : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fog = DerivaFog(output.positionWS);
                return output;
            }

            #if defined(_ADDITIONAL_LIGHTS)
            // The built-in pipeline falloff, 1 / (1 + 25 * (distance / range)^2), fading out at the
            // range. URP's inverse square leaves the long range 2014 lights almost black.
            half3 PointLight(int index, float3 positionWS, float3 normalWS)
            {
            #if USE_STRUCTURED_BUFFER_FOR_LIGHT_DATA
                float4 position = _AdditionalLightsBuffer[index].position;
                half4 attenuation = _AdditionalLightsBuffer[index].attenuation;
                half4 spotDirection = _AdditionalLightsBuffer[index].spotDirection;
            #else
                float4 position = _AdditionalLightsPosition[index];
                half4 attenuation = _AdditionalLightsAttenuation[index];
                half4 spotDirection = _AdditionalLightsSpotDir[index];
            #endif
                Light light = GetAdditionalPerObjectLight(index, positionWS);
                float3 toLight = position.xyz - positionWS;
                float rangeFraction = dot(toLight, toLight) * attenuation.x; // x is 1 / range^2
                half falloff = saturate((1.0 - rangeFraction) * 5.0) / (1.0 + 25.0 * rangeFraction);
                falloff *= AngleAttenuation(spotDirection.xyz, light.direction, attenuation.zw);
                return light.color * falloff * saturate(dot(normalWS, light.direction));
            }
            #endif

            half4 Frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                half3 lighting = SampleSH(normalWS)
                    + mainLight.color * mainLight.distanceAttenuation * saturate(dot(normalWS, mainLight.direction));

            #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                for (uint i = 0u; i < count; i++)
                    lighting += PointLight(GetPerObjectLightIndex(i), input.positionWS, normalWS);
            #endif

                return half4(lerp(unity_FogColor.rgb, _ObjectColor.rgb * lighting, input.fog), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                return TransformObjectToHClip(input.positionOS.xyz);
            }

            half Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return positionCS.z;
            }
            ENDHLSL
        }
    }
}
