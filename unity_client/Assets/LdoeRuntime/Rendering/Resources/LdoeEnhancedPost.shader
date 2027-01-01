Shader "Hidden/Ldoe/EnhancedAtmosphere"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "LdoeEnhancedAtmospherePass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _LdoeParams0; // x=contactIntensity, y=contactLen, z=cavityAo, w=sharpen
            float4 _LdoeParams1; // x=fogDensity, y=fogStartDist, z=fogHeightFalloff, w=vignette
            float4 _LdoeParams2; // x=exposure, y=contrast, z=saturation, w=isBunker
            float4 _LdoeFogColor;
            float4 _LdoeSunDir;  // xyz=normalized direction toward sun

            // Narkowicz ACES Filmic curve (4 instructions in half precision)
            inline half3 ACESFilmic(half3 x)
            {
                const half a = 2.51h;
                const half b = 0.03h;
                const half c = 2.43h;
                const half d = 0.59h;
                const half e = 0.14h;
                return saturate((x * (a * x + b)) / (x * (c * x + d) + e));
            }

            inline half Luma(half3 c)
            {
                return dot(c, half3(0.299h, 0.587h, 0.114h));
            }

            half ComputeContactShadow(float3 worldPos, float eyeDepth, float2 uv)
            {
                half intensity = (half)_LdoeParams0.x;
                if (intensity <= 0.001h || eyeDepth > 55.0)
                    return 1.0h;

                float3 rayDir = _LdoeSunDir.xyz;
                float rayLen = _LdoeParams0.y;
                // Interleaved gradient noise per pixel to eliminate banding across 6 steps
                float jitter = frac(52.9829189 * frac(dot(uv * _ScreenParams.xy, float2(0.06711056, 0.00583715))));

                half occluded = 0.0h;
                const int STEPS = 6;
                float stepLen = rayLen / (float)STEPS;

                [unroll]
                for (int i = 1; i <= STEPS; i++)
                {
                    float t = ((float)i - 0.5 + 0.45 * jitter) * stepLen;
                    float3 sampleWS = worldPos + rayDir * t;
                    float4 clipPos = TransformWorldToHClip(sampleWS);
                    float2 sUV = clipPos.xy / clipPos.w * 0.5 + 0.5;
                    #if UNITY_UV_STARTS_AT_TOP
                        sUV.y = 1.0 - sUV.y;
                    #endif
                    if (sUV.x < 0.0 || sUV.x > 1.0 || sUV.y < 0.0 || sUV.y > 1.0)
                        continue;

                    float sampleSceneRawDepth = SampleSceneDepth(sUV);
                    float sampleSceneEye = LinearEyeDepth(sampleSceneRawDepth, _ZBufferParams);
                    float rayEye = LinearEyeDepth(clipPos.z / clipPos.w, _ZBufferParams);

                    float diff = rayEye - sampleSceneEye;
                    // Thin contact shell prevents thick false-occlusion halos behind tall walls
                    if (diff > 0.035 && diff < 0.28)
                    {
                        half fade = saturate(1.0h - (half)((float)i / (float)STEPS));
                        occluded = max(occluded, fade);
                    }
                }

                half distFade = saturate((half)((55.0 - eyeDepth) / 18.0));
                return 1.0h - occluded * intensity * distFade;
            }

            half ComputeCavityAO(float2 uv, float centerEye)
            {
                half aoStrength = (half)_LdoeParams0.z;
                if (aoStrength <= 0.001h || centerEye > 60.0)
                    return 1.0h;

                float2 texel = _BlitTexture_TexelSize.xy * 1.5;
                float dL = LinearEyeDepth(SampleSceneDepth(uv + float2(-texel.x, 0.0)), _ZBufferParams);
                float dR = LinearEyeDepth(SampleSceneDepth(uv + float2( texel.x, 0.0)), _ZBufferParams);
                float dU = LinearEyeDepth(SampleSceneDepth(uv + float2(0.0,  texel.y)), _ZBufferParams);
                float dD = LinearEyeDepth(SampleSceneDepth(uv + float2(0.0, -texel.y)), _ZBufferParams);

                // Concavity: neighbors closer to camera than center within a local crease window
                half occ = 0.0h;
                half4 diffs = (half4)(centerEye - float4(dL, dR, dU, dD));
                half4 valid = step(0.02h, diffs) * step(diffs, 0.55h);
                occ = dot(saturate(diffs * 2.2h), valid) * 0.25h;
                return 1.0h - occ * aoStrength;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 src = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                half3 col = src.rgb;

                // 1. Subtle Contrast-Adaptive Sharpening (5-tap RCAS-lite)
                half sharpen = (half)_LdoeParams0.w;
                if (sharpen > 0.001h)
                {
                    float2 px = _BlitTexture_TexelSize.xy;
                    half3 cN = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(0, px.y)).rgb;
                    half3 cS = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - float2(0, px.y)).rgb;
                    half3 cE = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(px.x, 0)).rgb;
                    half3 cW = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - float2(px.x, 0)).rgb;
                    half3 minC = min(col, min(min(cN, cS), min(cE, cW)));
                    half3 maxC = max(col, max(max(cN, cS), max(cE, cW)));
                    half3 blur = (cN + cS + cE + cW) * 0.25h;
                    // Damp sharpening on high-contrast UI/edges to avoid halos
                    half contrastSpan = saturate(Luma(maxC - minC) * 4.0h);
                    half weight = sharpen * (1.0h - 0.55h * contrastSpan);
                    col = clamp(col + (col - blur) * weight, minC * 0.92h, maxC * 1.08h);
                }

                // 2. Depth-driven Contact Shadows, Cavity AO & Atmospheric Height Fog
                float rawDepth = SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                    bool isSky = (rawDepth <= 0.0001);
                #else
                    bool isSky = (rawDepth >= 0.9999);
                #endif

                if (!isSky)
                {
                    float eyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                    float3 worldPos = ComputeWorldSpacePosition(uv, rawDepth, UNITY_MATRIX_I_VP);

                    half contact = ComputeContactShadow(worldPos, eyeDepth, uv);
                    half cavity = ComputeCavityAO(uv, eyeDepth);
                    // Apply subtle cool fill only inside actual occluded contact/cavity creases
                    half shadowFactor = contact * cavity;
                    half3 shadowTint = lerp(half3(0.92h, 0.95h, 1.0h), half3(1.0h, 1.0h, 1.0h), shadowFactor);
                    col *= shadowFactor * shadowTint;

                    // Height-based atmospheric fog (subtle depth separation, stronger in valleys & far edge)
                    half fogDensity = (half)_LdoeParams1.x;
                    if (fogDensity > 0.0001h)
                    {
                        float distTerm = max(0.0, eyeDepth - _LdoeParams1.y);
                        float heightFactor = exp(-max(0.0, worldPos.y + 0.5) * _LdoeParams1.z);
                        half fogAmt = saturate((half)(1.0 - exp(-distTerm * fogDensity * (0.45 + 0.55 * heightFactor))));
                        fogAmt = min(fogAmt, _LdoeParams2.w > 0.5 ? 0.28h : 0.22h);
                        col = lerp(col, (half3)_LdoeFogColor.rgb, fogAmt);
                    }
                }

                // 3. Luminance-preserving gentle S-curve + Vibrance (keeps exact original brightness in Gamma color space!)
                half luma = Luma(col);
                // Vibrance boosts muted tones slightly without oversaturating already vivid colors
                half maxCh = max(col.r, max(col.g, col.b));
                half minCh = min(col.r, min(col.g, col.b));
                half sat = maxCh - minCh;
                half vibBoost = lerp((half)_LdoeParams2.z, 1.0h, saturate(sat * 1.5h));
                col = lerp(half3(luma, luma, luma), col, vibBoost);

                // Subtle contrast pivot around 0.45 so shadows gain depth while highlights stay crisp and bright
                col = saturate((col - 0.45h) * (half)_LdoeParams2.y + 0.45h);

                // 4. Very subtle edge Vignette
                half vig = (half)_LdoeParams1.w;
                if (vig > 0.001h)
                {
                    float2 centered = uv * 2.0 - 1.0;
                    half r2 = (half)dot(centered, centered);
                    col *= saturate(1.0h - r2 * vig * 0.30h);
                }

                return half4(saturate(col), src.a);
            }
            ENDHLSL
        }
    }
}
