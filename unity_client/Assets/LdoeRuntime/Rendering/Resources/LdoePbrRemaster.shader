// Native Unity 6 URP PBR + Tangent-Space Normal Map + Crevice AO shader for remastered LDOE props/rocks.
// Uses derivative-based screen-space cotangent frame (Christian Schuler) so tangent-space normal maps
// work on 100% of existing ripped LDOE meshes WITHOUT requiring precomputed vertex tangents!
Shader "Hidden/Ldoe/PbrRemaster"
{
    Properties
    {
        _MainTex    ("Albedo", 2D) = "white" {}
        _BumpMap    ("Normal Map", 2D) = "bump" {}
        _AoMap      ("Crevice AO", 2D) = "white" {}
        _EmitTex    ("Emission Map", 2D) = "black" {}
        _Color      ("Tint", Color) = (1, 1, 1, 1)
        _EmissionColor ("Emission Color", Color) = (1, 0.7, 0, 1)
        _EmitValue  ("Emission Value", Range(0, 4)) = 0
        _BumpScale  ("Normal Strength", Range(0, 3)) = 1.35
        _Roughness  ("Roughness", Range(0.08, 1.0)) = 0.72
        _SpecStrength ("Specular Strength", Range(0, 1)) = 0.28
        _AoStrength ("AO Strength", Range(0, 1)) = 0.65
        _RimStrength ("Rim Light Strength", Range(0, 0.5)) = 0.12
        _NormalIsRgb ("RGB Normal (Non-DXT5nm)", Float) = 0
        [HideInInspector] _SrcBlend ("SrcBlend", Float) = 1
        [HideInInspector] _DstBlend ("DstBlend", Float) = 0
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ FOG
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_AoMap);   SAMPLER(sampler_AoMap);
            TEXTURE2D(_EmitTex); SAMPLER(sampler_EmitTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4  _Color;
                half4  _EmissionColor;
                half   _EmitValue;
                half   _BumpScale;
                half   _Roughness;
                half   _SpecStrength;
                half   _AoStrength;
                half   _RimStrength;
                half   _NormalIsRgb;
            CBUFFER_END

            half4  _FogColor;
            float  _FogParamW;
            float  _FogParamZ;
            half3  _SunLightColor;
            half3  _SunLightData;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                half4  color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3  normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                half   fogFactor  : TEXCOORD3;
            };

            // Tangent-less cotangent frame (Schuler 2013): builds TBN purely from ddx/ddy of posWS & UV
            half3x3 BuildCotangentFrame(half3 N, float3 p, float2 uv)
            {
                float3 dp1 = ddx(p);
                float3 dp2 = ddy(p);
                float2 duv1 = ddx(uv);
                float2 duv2 = ddy(uv);

                float3 dp2perp = cross(dp2, (float3)N);
                float3 dp1perp = cross((float3)N, dp1);
                float3 T = dp2perp * duv1.x + dp1perp * duv2.x;
                float3 B = dp2perp * duv1.y + dp1perp * duv2.y;

                float invMax = rsqrt(max(dot(T, T), dot(B, B)) + 1e-6);
                return half3x3((half3)(T * invMax), (half3)(B * invMax), N);
            }

            Varyings vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = pos.positionCS;
                o.positionWS = pos.positionWS;
                o.normalWS = (half3)TransformObjectToWorldNormal(input.normalOS);
                o.uv = TRANSFORM_TEX(input.uv, _MainTex);

                half fog = 1.0h;
                #if defined(FOG)
                    float viewZ = max(0.0, o.positionCS.z + _ProjectionParams.y);
                    fog = saturate((half)(viewZ * _FogParamZ + _FogParamW));
                #endif
                o.fogFactor = fog;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb * _Color.rgb;
                half  aoTex  = SAMPLE_TEXTURE2D(_AoMap, sampler_AoMap, input.uv).r;
                half  ao     = lerp(1.0h, aoTex, _AoStrength);

                // Unpack tangent-space normal map (standard RGB PNG when _NormalIsRgb > 0.5, or Unity NormalMap otherwise)
                half4 nSample = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv);
                half3 nTS;
                if (_NormalIsRgb > 0.5h)
                {
                    nTS = nSample.rgb * 2.0h - 1.0h;
                    nTS.xy *= _BumpScale;
                    nTS = normalize(nTS);
                }
                else
                {
                    nTS = UnpackNormalScale(nSample, _BumpScale);
                }

                half3 Ngeom = normalize(input.normalWS);
                half3x3 TBN = BuildCotangentFrame(Ngeom, input.positionWS, input.uv);
                half3 N = normalize(mul(nTS, TBN));

                // Match native LDOE sun direction/color with URP real-time shadows
                half3 L = (length(_SunLightData) > 0.01h)
                    ? normalize(_SunLightData)
                    : normalize((half3)_MainLightPosition.xyz);
                half3 sunCol = (dot(_SunLightColor, _SunLightColor) > 0.001h)
                    ? _SunLightColor
                    : half3(1.0h, 0.96h, 0.88h);

                half shadow = 1.0h;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                    shadow = MainLightRealtimeShadow(shadowCoord);
                #endif

                half3 V = (half3)normalize(GetWorldSpaceViewDir(input.positionWS));
                half3 H = normalize(L + V);

                // Energy-matched diffuse vs LDoE/VertexLit (NO double ambient, NO overexposure!)
                // Compare NdotL of normal-mapped surface against geometric Ngeom so average brightness matches Panel B 1:1
                half ndlGeom = saturate(dot(Ngeom, L));
                half ndlBump = saturate(dot(N, L));
                half ndl = lerp(ndlGeom, ndlBump, 0.85h);

                half3 skyAmb = max((half3)unity_AmbientEquator.rgb, half3(0.32h, 0.30h, 0.27h));
                half3 gndAmb = max((half3)unity_AmbientGround.rgb, half3(0.20h, 0.18h, 0.15h));
                half3 amb = lerp(gndAmb, skyAmb, N.y * 0.5h + 0.5h) * ao;

                // Subtle dry-stone directional key light (warm-calibrated to match VertexLit exposure)
                half3 warmSun = sunCol * half3(1.04h, 1.00h, 0.92h);
                half3 direct = warmSun * (ndl * 0.74h * lerp(0.35h, 1.0h, shadow));

                // Very restrained matte mineral specular (dry limestone, NOT glossy!)
                half ndh = saturate(dot(N, H));
                half spec = pow(ndh, 24.0h) * _SpecStrength * ndl * shadow * ao;

                // Deep crevice cavity shading: cracks stay genuinely darker & sculpted
                half cavity = lerp(0.55h, 1.0h, ao);
                half3 col = albedo * (amb + direct * cavity) + warmSun * spec;

                // Optional emissive fire/furnace glow controlled by game scripts (_EmitValue)
                if (_EmitValue > 0.001h)
                {
                    half3 emitTex = SAMPLE_TEXTURE2D(_EmitTex, sampler_EmitTex, input.uv).rgb;
                    col += emitTex * _EmissionColor.rgb * _EmitValue;
                }

                #if defined(FOG)
                    col = lerp(_FogColor.rgb, col, input.fogFactor);
                #endif

                return half4(col, _Color.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
    }
    Fallback Off
}
