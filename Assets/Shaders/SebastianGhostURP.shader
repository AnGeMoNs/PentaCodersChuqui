Shader "Ecos/SebastianGhostURP"
{
    Properties
    {
        _BaseMap ("Albedo (RGB) Alpha (A)", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (0.82, 0.86, 0.83, 1)
        _AlphaCutoff ("Alpha Cutoff", Range(0, 1)) = 0.25
        _Opacity ("Ghost Opacity", Range(0, 1)) = 0.88
        _RimColor ("Spectral Rim Color", Color) = (0.56, 0.72, 0.67, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.8
        _RimStrength ("Rim Strength", Range(0, 3)) = 0.7
        _EmissionColor ("Subtle Emission", Color) = (0.04, 0.06, 0.055, 1)
        _BottomFadeMin ("Bottom Fade Min Y", Float) = -0.02
        _BottomFadeMax ("Bottom Fade Max Y", Float) = 0.28
        _BottomFadeStrength ("Bottom Fade Strength", Range(0, 1)) = 0.55
        _SwayAmount ("Cloth/Ghost Sway", Range(0, 0.05)) = 0.008
        _Aggro ("Chase Aggression", Range(0, 1)) = 0.0
        _Dissolve ("Manifest Dissolve", Range(0, 1)) = 0.0
        _SpecGlint ("Wet/Eye Specular Glint", Range(0, 2)) = 0.25
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _AlphaCutoff;
            half _Opacity;
            half4 _RimColor;
            half _RimPower;
            half _RimStrength;
            half4 _EmissionColor;
            float _BottomFadeMin;
            float _BottomFadeMax;
            half _BottomFadeStrength;
            half _SwayAmount;
            half _Aggro;
            half _Dissolve;
            half _SpecGlint;
        CBUFFER_END

        float Hash31(float3 p)
        {
            p = frac(p * 0.1031);
            p += dot(p, p.yzx + 33.33);
            return frac((p.x + p.y) * p.z);
        }

        float3 ApplyGhostVertexOffset(float3 posOS)
        {
            float t = _Time.y;
            // Subtle ghostly cloth/hair float wave (stronger below waist; posOS.y is relative to Hips ~0)
            float swayMask = saturate(-posOS.y * 1.4);
            float wave = sin(t * 2.4 + posOS.y * 5.0 + posOS.x * 4.0) * _SwayAmount * swayMask;
            posOS.x += wave;
            posOS.z += cos(t * 1.9 + posOS.y * 4.5) * _SwayAmount * 0.65 * swayMask;

            // Brief sharp horror VHS micro-jitter when chasing (never rubbery legs)
            if (_Aggro > 0.05)
            {
                float burst = step(0.91, frac(sin(floor(t * 16.0) * 91.7) * 43758.5));
                float band = step(0.35, frac(posOS.y * 6.5 + floor(t * 24.0) * 0.37));
                posOS.x += (band - 0.5) * burst * _Aggro * 0.011;
            }
            return posOS;
        }
        ENDHLSL

        // Pass 1: Depth Pre-Pass so overlapping semi-transparent limbs/gown never sort through each other
        Pass
        {
            Name "GhostDepthPrepass"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite On
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex VertDepth
            #pragma fragment FragDepth

            struct Attr
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Vary
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 posOS : TEXCOORD1;
            };

            Vary VertDepth(Attr IN)
            {
                Vary OUT;
                float3 posOS = ApplyGhostVertexOffset(IN.positionOS.xyz);
                OUT.positionCS = TransformObjectToHClip(posOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.posOS = posOS;
                return OUT;
            }

            half4 FragDepth(Vary IN) : SV_Target
            {
                half alpha = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).a;
                float n = Hash31(floor(IN.posOS * 65.0) + floor(_Time.y * 6.0) * 0.01);
                clip(alpha - _AlphaCutoff - _Dissolve * 1.1 + (n - 0.5) * _Dissolve * 0.35);
                return 0;
            }
            ENDHLSL
        }

        // Pass 2: Forward URP Lit Ghost Rendering
        Pass
        {
            Name "GhostForward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fog

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float3 posOS : TEXCOORD3;
                float fogCoord : TEXCOORD4;
            };

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;
                float3 posOS = ApplyGhostVertexOffset(IN.positionOS.xyz);
                VertexPositionInputs posInputs = GetVertexPositionInputs(posOS);
                VertexNormalInputs nrmInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = nrmInputs.normalWS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.posOS = posOS;
                OUT.fogCoord = ComputeFogFactor(posInputs.positionCS.z);
                return OUT;
            }

            half4 Frag(Varyings IN, half facing : VFACE) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                float dissolveNoise = Hash31(floor(IN.posOS * 65.0) + floor(_Time.y * 6.0) * 0.01);
                clip(tex.a - _AlphaCutoff - _Dissolve * 1.1 + (dissolveNoise - 0.5) * _Dissolve * 0.35);

                half3 albedo = tex.rgb * _BaseColor.rgb;
                // Slightly darken & desaturate core when aggressive for a sinister shadowy silhouette
                albedo = lerp(albedo, albedo * half3(0.76, 0.78, 0.78), _Aggro * 0.55);

                float3 N = normalize(IN.normalWS) * (facing >= 0 ? 1.0 : -1.0);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));

                // Ambient + Hospital Hemisphere lighting
                half3 lighting = SampleSH(N) * 0.65 + half3(0.11, 0.14, 0.14);

                // Main directional light (if any)
                Light mainLight = GetMainLight();
                half NdotL = saturate(dot(N, mainLight.direction) * 0.5 + 0.5);
                lighting += mainLight.color * mainLight.distanceAttenuation * NdotL * 0.65;

                // Additional point & spot lights (flickering hospital lamps + Night Vision IR spotlight!)
                half specAcc = 0;
                #if defined(_ADDITIONAL_LIGHTS)
                uint lightCount = GetAdditionalLightsCount();
                for (uint i = 0u; i < lightCount; ++i)
                {
                    Light light = GetAdditionalLight(i, IN.positionWS);
                    half ndl = saturate(dot(N, light.direction) * 0.6 + 0.4);
                    lighting += light.color * (light.distanceAttenuation * light.shadowAttenuation) * ndl;

                    float3 H = normalize(light.direction + V);
                    specAcc += pow(saturate(dot(N, H)), 42.0) * light.distanceAttenuation;
                }
                #endif

                // Spectral Fresnel rim (subtle cold hospital mist edge, intensifies slightly in chase)
                half fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);
                half3 rimTint = lerp(_RimColor.rgb, half3(0.82, 0.88, 0.84), _Aggro * 0.45);
                half3 rim = rimTint * fresnel * (_RimStrength + _Aggro * 0.45);

                // Subtle ghostly flicker
                float flicker = 0.94 + 0.06 * sin(_Time.y * 7.3 + IN.positionWS.y * 4.0);
                half3 col = albedo * lighting + rim + _EmissionColor.rgb * flicker + specAcc * _SpecGlint;

                // Height-based bottom ghostly fade (bare feet & tattered hem softly dissolve into mist)
                half bottomFade = smoothstep(_BottomFadeMin, _BottomFadeMax, IN.posOS.y);
                half fadeFactor = lerp(1.0, bottomFade, _BottomFadeStrength);

                // Subtle chase static opacity flicker
                half staticFlicker = 1.0 - _Aggro * 0.18 * step(0.86, frac(sin(floor(_Time.y * 18.0) * 43.1) * 9183.7));
                half finalAlpha = saturate(tex.a * _Opacity * fadeFactor * (1.0 - _Dissolve) * staticFlicker + fresnel * 0.15 * (1.0 - _Dissolve));

                col = MixFog(col, IN.fogCoord);
                return half4(col, finalAlpha);
            }
            ENDHLSL
        }
    }
}
