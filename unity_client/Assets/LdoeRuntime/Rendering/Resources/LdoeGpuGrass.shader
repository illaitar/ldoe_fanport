// SOTA GPU-Instanced Opaque Geometric Grass for Apple Metal (macOS & iOS)
// Zero AlphaTest/discard -> full TBDR Hidden Surface Removal + hardware 4x MSAA.
// Features: 3D curved multi-blade tufts, dual-octave gust waves, real-time character/zombie bending,
// LDOE native sun/hemisphere/border/fog lighting, soft PCF shadows, and backlit tip translucency.
Shader "Hidden/Ldoe/GpuGrass"
{
    Properties
    {
        _RootColor ("Root Color", Color) = (0.20, 0.27, 0.12, 1)
        _MidColor  ("Mid Color", Color)  = (0.34, 0.44, 0.18, 1)
        _TipColor  ("Tip Color", Color)  = (0.52, 0.59, 0.26, 1)
        _DryColor  ("Dry Color", Color)  = (0.48, 0.46, 0.24, 1)
        _WindParams ("Wind Params (speed, strength, freq, gust)", Vector) = (1.65, 0.18, 0.26, 0.45)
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
                float2 scale;     // x = width scale, y = height scale
                float2 variation; // x = phase, y = dry/hue tint [0..1]
            };

            StructuredBuffer<GrassInstance> _GrassInstances;
            StructuredBuffer<uint> _VisibleIndices;

            CBUFFER_START(UnityPerMaterial)
                half4 _RootColor;
                half4 _MidColor;
                half4 _TipColor;
                half4 _DryColor;
                float4 _WindParams;
                float _UseCulling;
                float _FadeStartDist;
                float _FadeEndDist;
                float4 _CameraFocusWS;
            CBUFFER_END

            // Native LDOE global lighting / border / fog uniforms
            half4 _BorderColor;
            float2 _BorderOffset;
            half4 _FogColor;
            float _FogParamW;
            float _FogParamZ;
            float _LocationChunkSize;
            half3 _SunLightColor;
            half3 _SunLightData;

            // Up to 8 interactive entities (player + closest NPCs/zombies): xyz=posWS, w=radius
            float4 _LdoeGrassInteractors[8];
            int _LdoeGrassInteractorCount;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0; // x = blade shade [0..1], y = height t [0..1]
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

                // Distance-based smooth height scale-down near far edge so grass never pops
                float distToFocus = length(inst.posWS.xz - _CameraFocusWS.xz);
                float distFade = 1.0 - smoothstep(_FadeStartDist, _FadeEndDist, distToFocus);

                float s, c;
                sincos(inst.yaw, s, c);

                float3 localPos = input.positionOS;
                localPos.xz *= inst.scale.x;
                localPos.y  *= inst.scale.y * distFade;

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
                float gustWave = sin(time * 0.75 + dot(inst.posWS.xz, float2(0.24, 0.19)));
                float gustEnv = 0.55 + _WindParams.w * (0.5 + 0.5 * gustWave);
                float flutter = sin(time * 2.1 + dot(inst.posWS.xz, float2(-0.48, 0.37)) + inst.variation.x);
                float sway = (gustWave * 0.7 + flutter * 0.35) * _WindParams.y * gustEnv * inst.scale.y;

                float2 windDir = normalize(float2(0.82, 0.57));
                posWS.xz += windDir * (sway * bendMask);
                posWS.y  -= abs(sway) * 0.22 * bendMask;

                // Interactive character / zombie parting & flattening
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
                        float pushAmt = push * 0.42 * inst.scale.y * bendMask;
                        posWS.xz += dir * pushAmt;
                        posWS.y  -= push * 0.26 * inst.scale.y * bendMask;
                    }
                }

                output.positionWS = posWS;
                output.positionCS = TransformWorldToHClip(posWS);

                // Blend upward-biased ground normal with curved blade normal for smooth, non-noisy isometric shading
                half3 normWS = normalize(lerp(half3(0.0h, 1.0h, 0.0h), (half3)normalize(rotNorm), 0.45h));
                output.normalWS = normWS;

                // Rich root -> mid -> tip gradient + per-tuft organic dry variation + per-blade AO jitter
                half3 colLow = lerp(_RootColor.rgb, _MidColor.rgb, saturate((half)t * 1.85h));
                half3 colFull = lerp(colLow, _TipColor.rgb, saturate(((half)t - 0.38h) * 1.65h));
                half dryWeight = saturate((half)inst.variation.y * 0.45h);
                colFull = lerp(colFull, _DryColor.rgb * lerp(0.70h, 1.12h, (half)t), dryWeight);
                // Per-blade shade variation (0.88..1.08) gives individual blade separation even from isometric height
                colFull *= lerp(0.88h, 1.08h, (half)input.uv.x);
                // Root self-occlusion grounds every tuft naturally into the terrain
                half rootAo = lerp(0.66h, 1.0h, saturate((half)t * 1.5h));
                output.colorData = half4(colFull * rootAo, (half)t);

                // Native LDOE hemisphere sun lighting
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

                half3 lighting = input.sunAndFog.rgb * shadow + (half3)unity_AmbientSky.rgb;
                half3 col = albedo * lighting;

                // Subtle sunlit tip translucency + wind crest sheen
                half3 sunCol = (dot(_SunLightColor, _SunLightColor) > 0.001h) ? _SunLightColor : half3(1.0h, 0.96h, 0.88h);
                half tipGlow = t * t * (0.12h + 0.14h * input.gustCrest) * (0.35h + 0.65h * shadow);
                col += albedo * sunCol * tipGlow;

                #if defined(FOG)
                    col = lerp(_FogColor.rgb, col, input.sunAndFog.a);
                #endif

                // Respect LDOE green/red location border tint if set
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
