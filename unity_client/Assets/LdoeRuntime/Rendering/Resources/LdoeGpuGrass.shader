// SOTA GPU-Instanced Opaque Geometric Grass for Apple Metal (macOS & iOS)
// Zero AlphaTest/discard -> full TBDR Hidden Surface Removal + hardware 4x MSAA.
// Features:
//  - Samples live top-down terrain color map (_LdoeGroundColorTex) so roots match exact ground/moss/dirt/snow!
//  - 4 botanical archetypes in 1 draw call (wild meadow, low ground-cover, tall dry grass, seed-head tips)
//  - Multi-scale macro+micro height variation + automatic dirt-edge tapering
//  - Dual-octave traveling wind gusts + real-time character/zombie bending + soft PCF shadows
Shader "Hidden/Ldoe/GpuGrass"
{
    Properties
    {
        _RootColor ("Fallback Root Color", Color) = (0.12, 0.15, 0.08, 1)
        _MidColor  ("Fallback Mid Color", Color)  = (0.20, 0.24, 0.12, 1)
        _TipColor  ("Fallback Tip Color", Color)  = (0.29, 0.31, 0.16, 1)
        _DryColor  ("Dry Straw Color", Color)     = (0.34, 0.30, 0.17, 1)
        _WindParams ("Wind Params (speed, strength, freq, gust)", Vector) = (1.35, 0.13, 0.24, 0.38)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+5" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ FOG
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct GrassInstance
            {
                float3 posWS;
                float  yaw;
                float2 scale;     // x = width scale, y = height scale (macro+micro varied)
                float2 variation; // x = phase [0..2pi], y = archetype/dryness [0..1]
            };

            StructuredBuffer<GrassInstance> _GrassInstances;
            StructuredBuffer<uint> _VisibleIndices;

            TEXTURE2D(_LdoeGroundColorTex);
            SAMPLER(sampler_LdoeGroundColorTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _RootColor;
                half4 _MidColor;
                half4 _TipColor;
                half4 _DryColor;
                float4 _WindParams;
                float4 _GroundBoundsMinInvSize; // xy = minXZ, zw = 1 / sizeXZ
                float _HasGroundColorMap;
                float _UseCulling;
                float _FadeStartDist;
                float _FadeEndDist;
                float4 _CameraFocusWS;
                half4 _CapturedAmbientSky;
            CBUFFER_END

            half4 _BorderColor;
            float2 _BorderOffset;
            half4 _FogColor;
            float _FogParamW;
            float _FogParamZ;
            float _LocationChunkSize;
            half3 _SunLightColor;
            half3 _SunLightData;
            half4 _TorchColor;
            float4 _TorchLightPosition;

            float4 _LdoeGrassInteractors[8];
            int _LdoeGrassInteractorCount;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0; // x = blade kind/shade [0..1], y = height t [0..1]
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3  normalWS   : TEXCOORD1;
                half4  colorData  : TEXCOORD2; // rgb = vertex albedo, a = height t
                half4  sunAndFog  : TEXCOORD3; // rgb = sun hemi light, a = fog factor
                half   gustCrest  : TEXCOORD4;
            };

            Varyings vert(Attributes input, uint instanceID : SV_InstanceID)
            {
                Varyings output = (Varyings)0;

                uint rawIdx = (_UseCulling > 0.5) ? _VisibleIndices[instanceID] : instanceID;
                GrassInstance inst = _GrassInstances[rawIdx];

                float t = input.uv.y; // 0 at root, 1 at tip
                float bendMask = t * t;
                float arch = inst.variation.y; // [0..1] botanical archetype selector

                // Sample shadow-free, sun-free terrain color map and divide out capture-time ambientSky -> pure unlit albedo!
                half3 groundCol = _MidColor.rgb;
                float dirtHeightScale = 1.0;
                if (_HasGroundColorMap > 0.5)
                {
                    float2 gUV = saturate((inst.posWS.xz - _GroundBoundsMinInvSize.xy) * _GroundBoundsMinInvSize.zw);
                    half4 sampled = SAMPLE_TEXTURE2D_LOD(_LdoeGroundColorTex, sampler_LdoeGroundColorTex, gUV, 0);
                    if (sampled.a > 0.1h)
                    {
                        half3 capAmb = max(_CapturedAmbientSky.rgb, half3(0.03h, 0.03h, 0.03h));
                        groundCol = saturate(sampled.rgb / capAmb);
                        // Wide smooth feathering: taper smoothly to tiny wispy sprigs on brown dirt/road edges
                        float greenDiff = (float)(groundCol.g - groundCol.r * 0.90h);
                        float greenSignal = smoothstep(-0.04, 0.13, greenDiff);
                        dirtHeightScale = lerp(0.24, 1.14, greenSignal);
                    }
                }

                // Distance smooth shrink near far edge
                float distToFocus = length(inst.posWS.xz - _CameraFocusWS.xz);
                float distFade = 1.0 - smoothstep(_FadeStartDist, _FadeEndDist, distToFocus);

                // Botanical archetype shaping:
                //   arch < 0.30 : compact low ground-cover clump (wider, shorter)
                //   arch 0.30..0.75 : natural varied meadow tuft
                //   arch > 0.75 : tall slender wild grass / dry seed-head cluster
                float archHeight = (arch < 0.30) ? 0.58 : ((arch > 0.75) ? 1.32 : 1.0);
                float archWidth  = (arch < 0.30) ? 1.28 : ((arch > 0.75) ? 0.82 : 1.0);
                float finalH = inst.scale.y * archHeight * dirtHeightScale * distFade;
                float finalW = inst.scale.x * archWidth;

                float s, c;
                sincos(inst.yaw, s, c);

                float3 localPos = input.positionOS;
                // Extra outward droop on taller tufts for graceful organic silhouette
                localPos.xz *= finalW * (1.0 + 0.18 * step(0.75, arch) * bendMask);
                localPos.y  *= finalH;

                float3 rotPos;
                rotPos.x = localPos.x * c - localPos.z * s;
                rotPos.y = localPos.y;
                rotPos.z = localPos.x * s + localPos.z * c;

                float3 rotNorm;
                rotNorm.x = input.normalOS.x * c - input.normalOS.z * s;
                rotNorm.y = input.normalOS.y;
                rotNorm.z = input.normalOS.x * s + input.normalOS.z * c;

                float3 posWS = inst.posWS + rotPos;

                // Dual-octave traveling wind gusts across the meadow
                float time = _Time.y * _WindParams.x;
                float gustWave = sin(time * 0.72 + dot(inst.posWS.xz, float2(0.22, 0.18)));
                float gustEnv = 0.55 + _WindParams.w * (0.5 + 0.5 * gustWave);
                float flutter = sin(time * 2.15 + dot(inst.posWS.xz, float2(-0.46, 0.39)) + inst.variation.x);
                float sway = (gustWave * 0.7 + flutter * 0.35) * _WindParams.y * gustEnv * finalH;

                float2 windDir = normalize(float2(0.82, 0.57));
                posWS.xz += windDir * (sway * bendMask);
                posWS.y  -= abs(sway) * 0.20 * bendMask;

                // Interactive character / zombie parting
                int count = min(_LdoeGrassInteractorCount, 8);
                [loop]
                for (int i = 0; i < count; i++)
                {
                    float4 actor = _LdoeGrassInteractors[i];
                    float2 delta = inst.posWS.xz - actor.xz;
                    float distSq = dot(delta, delta);
                    float rad = actor.w;
                    float radSq = rad * rad;
                    if (distSq < radSq && distSq > 0.0001)
                    {
                        float dist = sqrt(distSq);
                        float push = 1.0 - (dist / rad);
                        push = push * push;
                        float2 dir = delta / dist;
                        float pushAmt = push * 0.44 * finalH * bendMask;
                        posWS.xz += dir * pushAmt;
                        posWS.y  -= push * 0.28 * finalH * bendMask;
                    }
                }

                output.positionWS = posWS;
                output.positionCS = TransformWorldToHClip(posWS);

                // Upward normal transfer (BotW / Ghost of Tsushima): cohesive painterly shading without harsh triangle faceting
                half3 normWS = normalize(lerp(half3(0.0h, 1.0h, 0.0h), (half3)normalize(rotNorm), 0.26h));
                output.normalWS = normWS;

                // Calibrated post-apocalyptic palette matched 1:1 to terrain brightness:
                //   Gentle -14% desaturation (natural olive, never neon and never dark smudges)
                half3 mutedGround = groundCol;
                if (_HasGroundColorMap > 0.5)
                {
                    half luma = dot(groundCol, half3(0.299h, 0.587h, 0.114h));
                    mutedGround = lerp(half3(luma, luma, luma), groundCol, 0.86h);
                }

                half3 baseRoot = (_HasGroundColorMap > 0.5)
                    ? (mutedGround * 0.90h)
                    : _RootColor.rgb;
                half3 baseMid = (_HasGroundColorMap > 0.5)
                    ? (mutedGround * half3(1.02h, 1.04h, 0.96h))
                    : _MidColor.rgb;
                half3 baseTip = (_HasGroundColorMap > 0.5)
                    ? (mutedGround * half3(1.10h, 1.12h, 0.98h))
                    : _TipColor.rgb;

                half3 colLow = lerp(baseRoot, baseMid, saturate((half)t * 1.85h));
                half3 colFull = lerp(colLow, baseTip, saturate(((half)t - 0.36h) * 1.60h));

                // Voronoi clump personality: subtle shifts toward dry ochre/straw wasteland patches
                half dryWeight = saturate(((half)arch - 0.50h) * 1.35h);
                half3 dryTint = lerp(baseRoot, _DryColor.rgb * 1.08h, (half)t);
                colFull = lerp(colFull, dryTint, dryWeight * 0.48h);

                // Subtle dry reed/wheat tips on tallest ~8% of dry clumps
                if (arch > 0.91 && input.uv.x > 0.84 && t > 0.74)
                {
                    half seedBlend = saturate(((half)t - 0.74h) * 3.6h);
                    half3 seedCol = lerp(half3(0.54h, 0.50h, 0.30h), half3(0.60h, 0.56h, 0.36h), (half)frac(inst.variation.x));
                    colFull = lerp(colFull, seedCol, seedBlend * 0.50h);
                }

                // Soft per-blade shade separation + gentle root AO (keeps grass matched to terrain exposure)
                colFull *= lerp(0.90h, 1.08h, (half)input.uv.x);
                half rootAo = lerp(0.84h, 1.0h, saturate((half)t * 1.65h));
                output.colorData = half4(colFull * rootAo, (half)t);

                // Native LDOE lighting (note: when _HasGroundColorMap is active, groundCol already carries baked terrain albedo;
                // divide out approximate ambient so lighting matches terrain brightness cleanly without doubling!)
                half3 sunDir = (length(_SunLightData) > 0.01h) ? normalize(_SunLightData) : half3(0.45h, 0.78h, 0.42h);
                half3 sunCol = (dot(_SunLightColor, _SunLightColor) > 0.001h) ? _SunLightColor : half3(1.0h, 0.96h, 0.88h);
                half ndl = saturate(dot(normWS, sunDir));
                half back = saturate((0.5h - ndl) * 2.0h);
                half3 hemi = lerp((half3)unity_AmbientEquator.rgb, sunCol, ndl);
                hemi = lerp(hemi, (half3)unity_AmbientGround.rgb, back);
                output.sunAndFog.rgb = hemi * sunCol;

                half fogFactor = 1.0h;
                #if defined(FOG)
                    float viewZ = max(0.0, output.positionCS.z + _ProjectionParams.y);
                    fogFactor = saturate((half)(viewZ * _FogParamZ + _FogParamW));
                #endif
                output.sunAndFog.a = fogFactor;
                output.gustCrest = (half)saturate(gustWave * 0.5 + 0.5) * (half)t;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half shadow = 1.0h;
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                    shadow = MainLightRealtimeShadow(shadowCoord);
                #endif

                half3 albedo = input.colorData.rgb;
                half t = input.colorData.a;

                // Live dynamic torch/campfire light (same globals as Terrain.shader)
                half3 torchTerm = half3(0.0h, 0.0h, 0.0h);
                if (_TorchColor.a > 0.001h)
                {
                    float3 toTorch = input.positionWS - _TorchLightPosition.xyz;
                    float torchRad = max(_TorchLightPosition.w, 0.01);
                    float tAtten = saturate(1.0 - dot(toTorch, toTorch) / (torchRad * torchRad));
                    torchTerm = _TorchColor.rgb * (half)(tAtten * tAtten) * _TorchColor.a;
                }

                // Exact live Terrain.shader illumination (adapts 1:1 to day, dusk, night, rain, shadows & torch!)
                half3 directTerm = input.sunAndFog.rgb * shadow;
                half3 lighting = directTerm + (half3)unity_AmbientSky.rgb + torchTerm;
                half3 col = albedo * lighting;

                // Subtle sunlit tip sheen strictly proportional to live direct sunlight (0 glow at night or in shadow!)
                half tipGlow = t * t * (0.05h + 0.06h * input.gustCrest);
                col += albedo * directTerm * tipGlow;

                #if defined(FOG)
                    col = lerp(_FogColor.rgb, col, input.sunAndFog.a);
                #endif

                if (abs(_BorderOffset.x) > 0.1 && _LocationChunkSize > 0.1)
                {
                    float2 borderLim = _BorderOffset - _LocationChunkSize;
                    float2 inside = step(abs(input.positionWS.xz), abs(borderLim));
                    half edgeMask = (half)(1.0 - inside.x * inside.y);
                    if (edgeMask > 0.01h)
                    {
                        col = (_BorderColor.a > 0.5h)
                            ? (col + _BorderColor.rgb * edgeMask)
                            : (col * lerp(half3(1.0h, 1.0h, 1.0h), _BorderColor.rgb, edgeMask));
                    }
                }

                return half4(col, 1.0h);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
