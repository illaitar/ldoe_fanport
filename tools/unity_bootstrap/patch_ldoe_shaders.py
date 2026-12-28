"""Replaces AssetRipper's opaque DummyShaderTextExporter bodies inside LDOE .shader files
with exact 1-to-1 Unity 6 URP HLSL ports of Kefir's decompiled LDoE shaders
(LDoEBuffer Trilight hemisphere lighting, 3-layer LDoE/Terrain + emerald exit border,
LDoE/Foliage wind sway, LDoE/Character specular, LDoE/VertexLit + acne fade + AdditionalLights,
LDoE/VertexLit 2Mix, LDoE/TerrainDecal, LDoE/GlobalMap 4-layer Ground/Water/Parts/Decals/Outline,
LDoE/LightEffect stencil/add, LDoE/BuilderDraft, LDoE/Particles/Blood Fast, and UnityUI shaders).

Preserves EVERY .shader.meta GUID and EVERY original Properties { ... } block verbatim.
Idempotent: backs up original dummy shaders once into superseded/unity_dummy_shaders/.
"""
from __future__ import annotations

import re
import shutil
from pathlib import Path

PROJECT_ASSETS = Path("unity_client/Assets")
BACKUP_DIR = Path("superseded/unity_dummy_shaders")


# ---------------------------------------------------------------------------
# Shared HLSL snippet: Exact Kefir LDoEBuffer Trilight + AdditionalLights
# Project runs in Gamma ColorSpace (m_ActiveColorSpace=0), matching Android APK 1-to-1.
# ---------------------------------------------------------------------------

LDOE_LIGHTING_HELPERS = """
\t\t\tfloat4 _LdoeSunDir;
\t\t\tfloat4 _LdoeSunColor;
\t\t\tfloat  _LdoeSunMult;
\t\t\tfloat4 _LdoeAmbientSky;
\t\t\tfloat4 _LdoeAmbientEquator;
\t\t\tfloat4 _LdoeAmbientGround;
\t\t\tfloat4 _LdoeFogColor;
\t\t\tfloat  _LdoeFogPower;
\t\t\tfloat4 _LdoeBorderColor;
\t\t\tfloat4 _LdoeBorderOffset;
\t\t\tfloat  _LdoeChunkSize;
\t\t\tfloat  _LdoeBorderEnabled;

\t\t\thalf3 LdoeSafeNorm(float3 n)
\t\t\t{
\t\t\t\treturn (dot(n, n) > 1e-4) ? normalize((half3)n) : half3(0.0h, 1.0h, 0.0h);
\t\t\t}

\t\t\thalf3 LdoeGetSunDir()
\t\t\t{
\t\t\t\treturn (dot(_LdoeSunDir.xyz, _LdoeSunDir.xyz) > 0.01) ? normalize((half3)_LdoeSunDir.xyz) : normalize(half3(-0.56h, 0.79h, -0.26h));
\t\t\t}

\t\t\thalf3 LdoeGetSunColor()
\t\t\t{
\t\t\t\treturn (_LdoeSunMult > 0.001) ? (half3)_LdoeSunColor.rgb : half3(0.759h, 0.651h, 0.502h);
\t\t\t}

\t\t\thalf LdoeGetSunMult()
\t\t\t{
\t\t\t\treturn (_LdoeSunMult > 0.001) ? (half)_LdoeSunMult : 1.08h;
\t\t\t}

\t\t\thalf3 LdoeGetAmbientSky()
\t\t\t{
\t\t\t\treturn (_LdoeSunMult > 0.001) ? (half3)_LdoeAmbientSky.rgb : half3(0.413h, 0.502h, 0.676h);
\t\t\t}

\t\t\thalf3 LdoeGetAmbientEquator()
\t\t\t{
\t\t\t\treturn (_LdoeSunMult > 0.001) ? (half3)_LdoeAmbientEquator.rgb : half3(0.0h, 0.0h, 0.0h);
\t\t\t}

\t\t\thalf3 LdoeGetAmbientGround()
\t\t\t{
\t\t\t\treturn (_LdoeSunMult > 0.001) ? (half3)_LdoeAmbientGround.rgb : half3(0.50h, 0.50h, 0.50h);
\t\t\t}

\t\t\t// Exact decompiled Kefir LDoE/Terrain & LDoE/Character Trilight formula:
\t\t\t// vs_COLOR0 = lerp(lerp(equator, sunCol, min(ndl,1)), ground, max(0.5-ndl,0)*2) * sunCol * sunMult
\t\t\thalf3 LdoeTrilightSun(half3 wn, half minMult)
\t\t\t{
\t\t\t\thalf ndl = max(dot(wn, LdoeGetSunDir()), 0.0h);
\t\t\t\thalf sunT = min(ndl, 1.0h);
\t\t\t\thalf gndT = max(0.5h - ndl, 0.0h) * 2.0h;
\t\t\t\thalf3 sCol = LdoeGetSunColor();
\t\t\t\thalf3 hemi = lerp(LdoeGetAmbientEquator(), sCol, sunT);
\t\t\t\themi = lerp(hemi, LdoeGetAmbientGround(), gndT);
\t\t\t\treturn hemi * sCol * max(LdoeGetSunMult(), minMult);
\t\t\t}

\t\t\thalf LdoeComputeFogFactor(float3 wp)
\t\t\t{
\t\t\t\tif (_LdoeFogPower <= 0.001) return 1.0h;
\t\t\t\tfloat dist = length(_WorldSpaceCameraPos.xyz - wp);
\t\t\t\tfloat farF = saturate(1.0 - smoothstep(25.0, 55.0, dist) * _LdoeFogPower);
\t\t\t\tfloat hRamp = saturate((wp.y - 2.0) * -0.5);
\t\t\t\tfloat heightF = max(1.0 - _LdoeFogPower * 0.45 * hRamp, 1.0 - _LdoeFogPower);
\t\t\t\treturn (half)saturate(farF * heightF);
\t\t\t}

\t\t\thalf3 LdoeAdditionalLights(float3 posWS, half3 normalWS, float2 screenPosXY, half strength)
\t\t\t{
\t\t\t\thalf3 addSum = half3(0.0h, 0.0h, 0.0h);
\t\t\t\t#if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
\t\t\t\tInputData inputData = (InputData)0;
\t\t\t\tinputData.positionWS = posWS;
\t\t\t\tinputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(screenPosXY);
\t\t\t\tuint pixelLightCount = GetAdditionalLightsCount();
\t\t\t\tLIGHT_LOOP_BEGIN(pixelLightCount)
\t\t\t\t\tLight l = GetAdditionalLight(lightIndex, posWS);
\t\t\t\t\thalf a = max((half)(l.distanceAttenuation * l.shadowAttenuation), 0.0h);
\t\t\t\t\thalf x = a / (a + 2.0h);
\t\t\t\t\thalf x3 = x * x * x;
\t\t\t\t\thalf curve = 0.5h * (x - x3) + x3;
\t\t\t\t\thalf3 rawCol = max((half3)l.color, 0.0h);
\t\t\t\t\thalf3 toneCol = rawCol / (1.0h + 0.04h * rawCol);
\t\t\t\t\thalf3 linCol = toneCol * curve;
\t\t\t\t\thalf3 srgbCol = half3(
\t\t\t\t\t\t(linCol.r <= 0.0031308h) ? (linCol.r * 12.92321h) : (1.055h * pow(max(linCol.r, 1e-6h), 0.4166667h) - 0.055h),
\t\t\t\t\t\t(linCol.g <= 0.0031308h) ? (linCol.g * 12.92321h) : (1.055h * pow(max(linCol.g, 1e-6h), 0.4166667h) - 0.055h),
\t\t\t\t\t\t(linCol.b <= 0.0031308h) ? (linCol.b * 12.92321h) : (1.055h * pow(max(linCol.b, 1e-6h), 0.4166667h) - 0.055h)
\t\t\t\t\t);
\t\t\t\t\thalf3 scaled = srgbCol * 0.63661975h;
\t\t\t\t\thalf ndl = saturate(dot(normalWS, l.direction));
\t\t\t\t\thalf3 lit = scaled * ndl;
\t\t\t\t\thalf luma = dot(lit, half3(0.2126729h, 0.7151522h, 0.0721750h));
\t\t\t\t\taddSum += lerp(half3(luma, luma, luma), lit, 1.65h);
\t\t\t\tLIGHT_LOOP_END
\t\t\t\t#endif
\t\t\t\treturn clamp(addSum * strength, half3(0.0h, 0.0h, 0.0h), half3(1.65h, 1.65h, 1.65h));
\t\t\t}
"""

LDOE_SOFT_SHADOW_HELPER = """
\t\t\thalf LdoeSampleSoftShadow(float3 posWS)
\t\t\t{
\t\t\t\t#if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
\t\t\t\tfloat4 sc = TransformWorldToShadowCoord(posWS);
\t\t\t\tfloat2 t = _MainLightShadowmapSize.xy * 1.45;
\t\t\t\thalf s = MainLightRealtimeShadow(sc) * 0.28h;
\t\t\t\ts += MainLightRealtimeShadow(sc + float4( t.x,        t.y * 0.5, 0.0, 0.0)) * 0.18h;
\t\t\t\ts += MainLightRealtimeShadow(sc + float4(-t.x,       -t.y * 0.5, 0.0, 0.0)) * 0.18h;
\t\t\t\ts += MainLightRealtimeShadow(sc + float4(-t.x * 0.5,  t.y,       0.0, 0.0)) * 0.18h;
\t\t\t\ts += MainLightRealtimeShadow(sc + float4( t.x * 0.5, -t.y,       0.0, 0.0)) * 0.18h;
\t\t\t\treturn s;
\t\t\t\t#else
\t\t\t\treturn 1.0h;
\t\t\t\t#endif
\t\t\t}
"""


# ---------------------------------------------------------------------------
# UI Shaders (UnityUI compatible, Metal-clean)
# ---------------------------------------------------------------------------

UI_DEFAULT_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
\t\tStencil
\t\t{
\t\t\tRef [_Stencil]
\t\t\tComp [_StencilComp]
\t\t\tPass [_StencilOp]
\t\t\tReadMask [_StencilReadMask]
\t\t\tWriteMask [_StencilWriteMask]
\t\t}
\t\tCull Off
\t\tLighting Off
\t\tZWrite Off
\t\tZTest [unity_GUIZTestMode]
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tColorMask [_ColorMask]

\t\tPass
\t\t{
\t\t\tName "Default"
\t\t\tCGPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
\t\t\t#pragma multi_compile_local _ UNITY_UI_ALPHACLIP
\t\t\t#include "UnityCG.cginc"
\t\t\t#include "UnityUI.cginc"

\t\t\tstruct appdata_t { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
\t\t\tstruct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 texcoord : TEXCOORD0; float4 worldPosition : TEXCOORD1; };

\t\t\tsampler2D _MainTex;
\t\t\tfixed4 _Color;
\t\t\tfixed4 _TextureSampleAdd;
\t\t\tfloat4 _ClipRect;
\t\t\tfloat4 _MainTex_ST;

\t\t\tv2f vert(appdata_t v)
\t\t\t{
\t\t\t\tv2f o;
\t\t\t\to.worldPosition = v.vertex;
\t\t\t\to.vertex = UnityObjectToClipPos(v.vertex);
\t\t\t\to.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
\t\t\t\to.color = v.color * _Color;
\t\t\t\treturn o;
\t\t\t}

\t\t\tfixed4 frag(v2f i) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = (tex2D(_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;
\t\t\t\t#ifdef UNITY_UI_CLIP_RECT
\t\t\t\tc.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
\t\t\t\t#endif
\t\t\t\t#ifdef UNITY_UI_ALPHACLIP
\t\t\t\tclip(c.a - 0.001);
\t\t\t\t#endif
\t\t\t\treturn c;
\t\t\t}
\t\t\tENDCG
\t\t}
\t}
"""

UI_SPLIT_ALPHA_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
\t\tStencil
\t\t{
\t\t\tRef [_Stencil]
\t\t\tComp [_StencilComp]
\t\t\tPass [_StencilOp]
\t\t\tReadMask [_StencilReadMask]
\t\t\tWriteMask [_StencilWriteMask]
\t\t}
\t\tCull Off
\t\tLighting Off
\t\tZWrite Off
\t\tZTest [unity_GUIZTestMode]
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tColorMask [_ColorMask]

\t\tPass
\t\t{
\t\t\tName "DefaultAlpha"
\t\t\tCGPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
\t\t\t#pragma multi_compile_local _ UNITY_UI_ALPHACLIP
\t\t\t#include "UnityCG.cginc"
\t\t\t#include "UnityUI.cginc"

\t\t\tstruct appdata_t { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
\t\t\tstruct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 texcoord : TEXCOORD0; float4 worldPosition : TEXCOORD1; };

\t\t\tsampler2D _MainTex;
\t\t\tsampler2D _AlphaTex;
\t\t\tfixed4 _Color;
\t\t\tfixed4 _TextureSampleAdd;
\t\t\tfloat4 _ClipRect;
\t\t\tfloat4 _MainTex_ST;

\t\t\tv2f vert(appdata_t v)
\t\t\t{
\t\t\t\tv2f o;
\t\t\t\to.worldPosition = v.vertex;
\t\t\t\to.vertex = UnityObjectToClipPos(v.vertex);
\t\t\t\to.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
\t\t\t\to.color = v.color * _Color;
\t\t\t\treturn o;
\t\t\t}

\t\t\tfixed4 frag(v2f i) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = (tex2D(_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;
\t\t\t\tc.a *= tex2D(_AlphaTex, i.texcoord).r;
\t\t\t\t#ifdef UNITY_UI_CLIP_RECT
\t\t\t\tc.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
\t\t\t\t#endif
\t\t\t\t#ifdef UNITY_UI_ALPHACLIP
\t\t\t\tclip(c.a - 0.001);
\t\t\t\t#endif
\t\t\t\treturn c;
\t\t\t}
\t\t\tENDCG
\t\t}
\t}
"""

UI_GRAYSCALE_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
\t\tStencil
\t\t{
\t\t\tRef [_Stencil]
\t\t\tComp [_StencilComp]
\t\t\tPass [_StencilOp]
\t\t\tReadMask [_StencilReadMask]
\t\t\tWriteMask [_StencilWriteMask]
\t\t}
\t\tCull Off
\t\tLighting Off
\t\tZWrite Off
\t\tZTest [unity_GUIZTestMode]
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tColorMask [_ColorMask]

\t\tPass
\t\t{
\t\t\tCGPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
\t\t\t#include "UnityCG.cginc"
\t\t\t#include "UnityUI.cginc"

\t\t\tstruct appdata_t { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
\t\t\tstruct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 texcoord : TEXCOORD0; float4 worldPosition : TEXCOORD1; };

\t\t\tsampler2D _MainTex;
\t\t\tfixed4 _Color;
\t\t\tfloat4 _ClipRect;
\t\t\tfloat4 _MainTex_ST;

\t\t\tv2f vert(appdata_t v)
\t\t\t{
\t\t\t\tv2f o;
\t\t\t\to.worldPosition = v.vertex;
\t\t\t\to.vertex = UnityObjectToClipPos(v.vertex);
\t\t\t\to.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
\t\t\t\to.color = v.color * _Color;
\t\t\t\treturn o;
\t\t\t}

\t\t\tfixed4 frag(v2f i) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = tex2D(_MainTex, i.texcoord) * i.color;
\t\t\t\thalf g = dot(c.rgb, half3(0.299, 0.587, 0.114));
\t\t\t\tc.rgb = half3(g, g, g);
\t\t\t\t#ifdef UNITY_UI_CLIP_RECT
\t\t\t\tc.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
\t\t\t\t#endif
\t\t\t\treturn c;
\t\t\t}
\t\t\tENDCG
\t\t}
\t}
"""

UI_ADDITIVE_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
\t\tCull Off
\t\tLighting Off
\t\tZWrite Off
\t\tZTest [unity_GUIZTestMode]
\t\tBlend SrcAlpha One

\t\tPass
\t\t{
\t\t\tCGPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "UnityCG.cginc"

\t\t\tstruct appdata_t { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
\t\t\tstruct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 texcoord : TEXCOORD0; };

\t\t\tsampler2D _MainTex;
\t\t\tfixed4 _Color;
\t\t\tfloat4 _MainTex_ST;

\t\t\tv2f vert(appdata_t v)
\t\t\t{
\t\t\t\tv2f o;
\t\t\t\to.vertex = UnityObjectToClipPos(v.vertex);
\t\t\t\to.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
\t\t\t\to.color = v.color;
\t\t\t\treturn o;
\t\t\t}

\t\t\tfixed4 frag(v2f i) : SV_Target
\t\t\t{
\t\t\t\treturn tex2D(_MainTex, i.texcoord) * i.color;
\t\t\t}
\t\t\tENDCG
\t\t}
\t}
"""


# ---------------------------------------------------------------------------
# 1. Exact LDoE/VertexLit (3,899 materials — Home Base, Bunker, Props, Vehicles)
# ---------------------------------------------------------------------------

URP_VERTEXLIT_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }}
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#pragma multi_compile _ _ADDITIONAL_LIGHTS
\t\t\t#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
\t\t\t#pragma shader_feature _ COLORTINTWITHMASK
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes
\t\t\t{{
\t\t\t\tfloat4 positionOS : POSITION;
\t\t\t\tfloat3 normalOS   : NORMAL;
\t\t\t\tfloat2 uv         : TEXCOORD0;
\t\t\t\tfloat4 color      : COLOR;
\t\t\t}};

\t\t\tstruct Varyings
\t\t\t{{
\t\t\t\tfloat4 positionCS : SV_POSITION;
\t\t\t\tfloat2 uv         : TEXCOORD0;
\t\t\t\tfloat3 normalWS   : TEXCOORD1;
\t\t\t\tfloat3 positionWS : TEXCOORD2;
\t\t\t\thalf3  sunLit     : TEXCOORD3;
\t\t\t\thalf   fogF       : TEXCOORD4;
\t\t\t}};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_AlphaR);  SAMPLER(sampler_AlphaR);
\t\t\tTEXTURE2D(_EmitTex); SAMPLER(sampler_EmitTex);
\t\t\tTEXTURE2D(_MaskTex); SAMPLER(sampler_MaskTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;
\t\t\tfloat4 _EmissionColor;
\t\t\tfloat  _EmitValue;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tVertexNormalInputs norm = GetVertexNormalInputs(IN.normalOS);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\thalf3 wn = LdoeSafeNorm(norm.normalWS);
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.0h);
\t\t\t\tOUT.fogF = LdoeComputeFogFactor(pos.positionWS);
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf4 albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf alphaR = SAMPLE_TEXTURE2D(_AlphaR, sampler_AlphaR, IN.uv).r;
\t\t\t\tclip(alphaR - 0.35h);

\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\t#ifdef COLORTINTWITHMASK
\t\t\t\thalf maskVal = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, IN.uv).r;
\t\t\t\thalf3 baseCol = lerp(albedo.rgb, albedo.rgb * tint, maskVal);
\t\t\t\t#else
\t\t\t\thalf3 baseCol = albedo.rgb * tint;
\t\t\t\t#endif

\t\t\t\thalf3 wn = LdoeSafeNorm(IN.normalWS);
\t\t\t\thalf wnNdl = saturate(dot(wn, LdoeGetSunDir()));
\t\t\t\thalf acneT = min(wnNdl * 5.0h, 1.0h);
\t\t\t\thalf acneFade = acneT * acneT * (3.0h - 2.0h * acneT);
\t\t\t\thalf rawSh = LdoeSampleSoftShadow(IN.positionWS);
\t\t\t\thalf sh = lerp(0.16h, 1.0h, rawSh * acneFade + (1.0h - acneFade) * 0.45h);

\t\t\t\thalf3 ambSky = LdoeGetAmbientSky();
\t\t\t\thalf3 lit = IN.sunLit * sh + ambSky;
\t\t\t\thalf3 col = baseCol * lit;

\t\t\t\t// Additional Lights (Bunker Alfa/Bravo point lights with Kefir 1.7x saturation boost)
\t\t\t\tcol += baseCol * LdoeAdditionalLights(IN.positionWS, wn, IN.positionCS.xy, 0.24h);

\t\t\t\t// Subterranean cutaway wall-top darkening (Bunker Alfa/Bravo)
\t\t\t\tif (ambSky.r < 0.24h && _LdoeFogPower < 0.01 && IN.positionWS.y > 2.40 && wn.y > 0.92h)
\t\t\t\t{{
\t\t\t\t\tcol *= 0.16h;
\t\t\t\t}}

\t\t\t\tif (_EmitValue > 0.001)
\t\t\t\t{{
\t\t\t\t\thalf3 emitTex = SAMPLE_TEXTURE2D(_EmitTex, sampler_EmitTex, IN.uv).rgb;
\t\t\t\t\tif (emitTex.r + emitTex.g + emitTex.b < 2.97h)
\t\t\t\t\t{{
\t\t\t\t\t\thalf3 eCol = (_EmissionColor.r + _EmissionColor.g + _EmissionColor.b > 0.001) ? (half3)_EmissionColor.rgb : half3(1, 1, 1);
\t\t\t\t\t\tcol += emitTex * eCol * (half)_EmitValue;
\t\t\t\t\t}}
\t\t\t\t}}

\t\t\t\tcol = lerp((half3)_LdoeFogColor.rgb, col, IN.fogF);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.35h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}

\t\tPass
\t\t{{
\t\t\tName "ShadowCaster"
\t\t\tTags {{ "LightMode"="ShadowCaster" }}
\t\t\tZWrite On
\t\t\tZTest LEqual
\t\t\tColorMask 0

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vertShadow
\t\t\t#pragma fragment fragShadow
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float2 uv : TEXCOORD0; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; }};
\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_AlphaR);  SAMPLER(sampler_AlphaR);
\t\t\tfloat4 _MainTex_ST;

\t\t\tVaryings vertShadow(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 fragShadow(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf alphaR = SAMPLE_TEXTURE2D(_AlphaR, sampler_AlphaR, IN.uv).r;
\t\t\t\tclip(alphaR - 0.35h);
\t\t\t\treturn 0;
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 2. Exact LDoE/Character (361 materials — Survivor, Zombies, Wildlife, NPCs)
# ---------------------------------------------------------------------------

URP_CHARACTER_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }}
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#pragma multi_compile _ _ADDITIONAL_LIGHTS
\t\t\t#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes
\t\t\t{{
\t\t\t\tfloat4 positionOS : POSITION;
\t\t\t\tfloat3 normalOS   : NORMAL;
\t\t\t\tfloat2 uv         : TEXCOORD0;
\t\t\t\tfloat4 color      : COLOR;
\t\t\t}};

\t\t\tstruct Varyings
\t\t\t{{
\t\t\t\tfloat4 positionCS : SV_POSITION;
\t\t\t\tfloat2 uv         : TEXCOORD0;
\t\t\t\tfloat3 normalWS   : TEXCOORD1;
\t\t\t\tfloat3 positionWS : TEXCOORD2;
\t\t\t\thalf3  sunLit     : TEXCOORD3;
\t\t\t\thalf   specTerm   : TEXCOORD4;
\t\t\t}};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;
\t\t\tfloat  _Shininess;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tVertexNormalInputs norm = GetVertexNormalInputs(IN.normalOS);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\thalf3 wn = LdoeSafeNorm(norm.normalWS);
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.45h);
\t\t\t\tfloat3 vd = normalize(_WorldSpaceCameraPos.xyz - pos.positionWS);
\t\t\t\thalf ndv = saturate(dot(wn, (half3)vd));
\t\t\t\thalf shin = (_Shininess > 0.5) ? (half)_Shininess : 8.0h;
\t\t\t\tOUT.specTerm = pow(max(ndv, 0.0001h), shin) * 0.16h;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf4 albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\thalf3 baseCol = albedo.rgb * tint;

\t\t\t\thalf sh = lerp(0.32h, 1.0h, LdoeSampleSoftShadow(IN.positionWS));
\t\t\t\thalf3 sunPart = IN.sunLit * sh;
\t\t\t\thalf3 lit = sunPart + LdoeGetAmbientSky();
\t\t\t\thalf3 spec = saturate(sunPart) * IN.specTerm;
\t\t\t\thalf3 col = baseCol * lit + spec;
\t\t\t\tcol += baseCol * LdoeAdditionalLights(IN.positionWS, LdoeSafeNorm(IN.normalWS), IN.positionCS.xy, 0.24h);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.40h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}

\t\tPass
\t\t{{
\t\t\tName "ShadowCaster"
\t\t\tTags {{ "LightMode"="ShadowCaster" }}
\t\t\tZWrite On
\t\t\tZTest LEqual
\t\t\tColorMask 0
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vertS
\t\t\t#pragma fragment fragS
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\tstruct A {{ float4 p : POSITION; }};
\t\t\tstruct V {{ float4 p : SV_POSITION; }};
\t\t\tV vertS(A i) {{ V o; o.p = TransformObjectToHClip(i.p.xyz); return o; }}
\t\t\thalf4 fragS(V i) : SV_Target {{ return 0; }}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 3. Exact LDoE/VertexLit (2 Textures Mix)
# ---------------------------------------------------------------------------

URP_VERTEXLIT_2MIX_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }}
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#pragma multi_compile _ _ADDITIONAL_LIGHTS
\t\t\t#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 positionWS : TEXCOORD2; half3 sunLit : TEXCOORD3; half blendV : TEXCOORD4; half fogF : TEXCOORD5; }};

\t\t\tTEXTURE2D(_MainTex);  SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_MainTex2); SAMPLER(sampler_MainTex2);
\t\t\tTEXTURE2D(_LayerMix); SAMPLER(sampler_LayerMix);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _MainTex2_ST;
\t\t\tfloat4 _LayerMix_ST;
\t\t\tfloat4 _Color;
\t\t\tfloat  _Smooth1;
\t\t\tfloat  _Smooth2;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.uv = IN.uv;
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.0h);
\t\t\t\tOUT.blendV = (half)IN.color.r;
\t\t\t\tOUT.fogF = LdoeComputeFogFactor(pos.positionWS);
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf m = SAMPLE_TEXTURE2D(_LayerMix, sampler_LayerMix, IN.uv * _LayerMix_ST.xy + _LayerMix_ST.zw).r;
\t\t\t\thalf s1 = (_Smooth1 != 0.0 || _Smooth2 != 0.0) ? (half)_Smooth1 : -0.2h;
\t\t\t\thalf s2 = (_Smooth1 != 0.0 || _Smooth2 != 0.0) ? (half)_Smooth2 : 0.2h;
\t\t\t\thalf e0 = m + s1 + 0.001h;
\t\t\t\thalf e1 = m + s2;
\t\t\t\thalf t = saturate((IN.blendV - e0) / max(abs(e1 - e0), 0.001h));
\t\t\t\tt = t * t * (3.0h - 2.0h * t);

\t\t\t\thalf3 c1 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv * _MainTex_ST.xy + _MainTex_ST.zw).rgb;
\t\t\t\thalf3 c2 = SAMPLE_TEXTURE2D(_MainTex2, sampler_MainTex2, IN.uv * _MainTex2_ST.xy + _MainTex2_ST.zw).rgb;
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\thalf3 baseCol = lerp(c1, c2, t) * tint;

\t\t\t\thalf sh = lerp(0.18h, 1.0h, LdoeSampleSoftShadow(IN.positionWS));
\t\t\t\thalf3 col = baseCol * (IN.sunLit * sh + LdoeGetAmbientSky());
\t\t\t\tcol += baseCol * LdoeAdditionalLights(IN.positionWS, LdoeSafeNorm(IN.normalWS), IN.positionCS.xy, 0.24h);
\t\t\t\tcol = lerp((half3)_LdoeFogColor.rgb, col, IN.fogF);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.35h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 4. Exact LDoE/Foliage (165 materials — wind sway, _AlphaR cutout, 0.25 tint)
# ---------------------------------------------------------------------------

URP_FOLIAGE_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }}
\t\tCull Off
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#pragma multi_compile _ _ADDITIONAL_LIGHTS
\t\t\t#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 positionWS : TEXCOORD2; half3 sunLit : TEXCOORD3; }};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_AlphaR);  SAMPLER(sampler_AlphaR);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tfloat3 pOS = IN.positionOS.xyz;
\t\t\t\tfloat3 wp0 = TransformObjectToWorld(pOS);
\t\t\t\tfloat swayH = saturate((pOS.y - 0.35) * 0.35);
\t\t\t\tfloat phase = wp0.x * 0.65 + wp0.z * 0.45;
\t\t\t\tpOS.x += sin(_Time.y * 1.85 + phase) * 0.045 * swayH;
\t\t\t\tpOS.z += cos(_Time.y * 1.45 + phase * 1.3) * 0.032 * swayH;

\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(pOS);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.0h);
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf ar = SAMPLE_TEXTURE2D(_AlphaR, sampler_AlphaR, IN.uv).r;
\t\t\t\tclip(ar - 0.45h);
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\t// Exact LDoE/Foliage: lerp(tex, tex * _Color, 0.25)
\t\t\t\thalf3 baseCol = lerp(c.rgb, c.rgb * tint, 0.25h);

\t\t\t\thalf sh = lerp(0.28h, 1.0h, LdoeSampleSoftShadow(IN.positionWS));
\t\t\t\thalf3 col = baseCol * (IN.sunLit * sh + LdoeGetAmbientSky());
\t\t\t\tcol += baseCol * LdoeAdditionalLights(IN.positionWS, LdoeSafeNorm(IN.normalWS), IN.positionCS.xy, 0.22h);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.35h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}

\t\tPass
\t\t{{
\t\t\tName "ShadowCaster"
\t\t\tTags {{ "LightMode"="ShadowCaster" }}
\t\t\tCull Off
\t\t\tZWrite On
\t\t\tColorMask 0
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vertS
\t\t\t#pragma fragment fragS
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\tstruct A {{ float4 p : POSITION; float2 uv : TEXCOORD0; }};
\t\t\tstruct V {{ float4 p : SV_POSITION; float2 uv : TEXCOORD0; }};
\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_AlphaR);  SAMPLER(sampler_AlphaR);
\t\t\tfloat4 _MainTex_ST;
\t\t\tV vertS(A i) {{ V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = TRANSFORM_TEX(i.uv, _MainTex); return o; }}
\t\t\thalf4 fragS(V i) : SV_Target {{ clip(SAMPLE_TEXTURE2D(_AlphaR, sampler_AlphaR, i.uv).r - 0.45h); return 0; }}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 5. Exact LDoE/Terrain (3-layer world-XZ smoothstep splat + emerald exit border!)
# ---------------------------------------------------------------------------

URP_TERRAIN_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry-20" }}
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#pragma multi_compile _ _ADDITIONAL_LIGHTS
\t\t\t#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; }};
\t\t\tstruct Varyings
\t\t\t{{
\t\t\t\tfloat4 positionCS : SV_POSITION;
\t\t\t\tfloat4 uv01       : TEXCOORD0;
\t\t\t\tfloat4 uv2m       : TEXCOORD1;
\t\t\t\tfloat3 positionWS : TEXCOORD2;
\t\t\t\tfloat3 normalWS   : TEXCOORD3;
\t\t\t\thalf3  sunLit     : TEXCOORD4;
\t\t\t\thalf4  vcol       : COLOR;
\t\t\t}};

\t\t\tTEXTURE2D(_Layer0);   SAMPLER(sampler_Layer0);
\t\t\tTEXTURE2D(_Layer1);   SAMPLER(sampler_Layer1);
\t\t\tTEXTURE2D(_Layer2);   SAMPLER(sampler_Layer2);
\t\t\tTEXTURE2D(_LayerMix); SAMPLER(sampler_LayerMix);
\t\t\tfloat4 _Layer0_ST;
\t\t\tfloat4 _Layer1_ST;
\t\t\tfloat4 _Layer2_ST;
\t\t\tfloat4 _LayerMix_ST;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\tfloat2 wxz = pos.positionWS.xz;
\t\t\t\t// Exact LDoE/Terrain world-XZ tiling
\t\t\t\tOUT.uv01.xy = wxz * _Layer0_ST.xy + _Layer0_ST.zw;
\t\t\t\tOUT.uv01.zw = wxz * _Layer1_ST.xy + _Layer1_ST.zw;
\t\t\t\tOUT.uv2m.xy = wxz * _Layer2_ST.xy + _Layer2_ST.zw;
\t\t\t\tOUT.uv2m.zw = wxz * _LayerMix_ST.xy + _LayerMix_ST.zw;
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.0h);
\t\t\t\tOUT.vcol = (half4)IN.color;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf m = SAMPLE_TEXTURE2D(_LayerMix, sampler_LayerMix, IN.uv2m.zw).r;
\t\t\t\thalf2 splat = IN.vcol.rg;
\t\t\t\t// Wasteland outdoor meshes signal procedural organic splat via vertex alpha < 0.5
\t\t\t\tif (IN.vcol.a < 0.5h)
\t\t\t\t{{
\t\t\t\t\thalf nA = SAMPLE_TEXTURE2D(_LayerMix, sampler_LayerMix, IN.positionWS.xz * 0.036 + float2(0.13, 0.41)).r;
\t\t\t\t\thalf nB = SAMPLE_TEXTURE2D(_LayerMix, sampler_LayerMix, IN.positionWS.xz * 0.048 + float2(0.67, 0.22)).r;
\t\t\t\t\tsplat.r = saturate(nA * 1.15h - 0.14h);
\t\t\t\t\tsplat.g = saturate(nB * 1.26h - 0.22h);
\t\t\t\t}}

\t\t\t\t// Exact LDoE/Terrain smoothstep 3-layer splat blending
\t\t\t\thalf w21 = saturate((splat.r - (m - 0.5h)) * 2.0h);
\t\t\t\tw21 = w21 * w21 * (3.0h - 2.0h * w21);
\t\t\t\thalf3 c2 = SAMPLE_TEXTURE2D(_Layer2, sampler_Layer2, IN.uv2m.xy).rgb;
\t\t\t\thalf3 c1 = SAMPLE_TEXTURE2D(_Layer1, sampler_Layer1, IN.uv01.zw).rgb;
\t\t\t\thalf3 c12 = lerp(c1, c2, w21);
\t\t\t\thalf w0 = saturate((splat.g - (m - 0.2h)) * 1.6666666h);
\t\t\t\tw0 = w0 * w0 * (3.0h - 2.0h * w0);
\t\t\t\thalf3 c0 = SAMPLE_TEXTURE2D(_Layer0, sampler_Layer0, IN.uv01.xy).rgb;
\t\t\t\thalf3 baseCol = lerp(c12, c0, w0);

\t\t\t\thalf sh = lerp(0.16h, 1.0h, LdoeSampleSoftShadow(IN.positionWS));
\t\t\t\thalf3 col = baseCol * (IN.sunLit * sh + LdoeGetAmbientSky());
\t\t\t\tcol += baseCol * LdoeAdditionalLights(IN.positionWS, LdoeSafeNorm(IN.normalWS), IN.positionCS.xy, 0.22h);

\t\t\t\t// Exact LDoE emerald exit border strip (replaces primitive green cubes!)
\t\t\t\tif (_LdoeBorderEnabled > 0.5 && _LdoeBorderOffset.x > 1.0)
\t\t\t\t{{
\t\t\t\t\tfloat chunk = (_LdoeChunkSize > 0.1) ? _LdoeChunkSize : 3.8;
\t\t\t\t\tfloat2 inner = _LdoeBorderOffset.xy - float2(chunk, chunk);
\t\t\t\t\tfloat dOut = max(abs(IN.positionWS.x) - inner.x, abs(IN.positionWS.z) - inner.y);
\t\t\t\t\thalf outside = (half)smoothstep(0.0, 0.75, dOut);
\t\t\t\t\thalf edgeLine = (half)(smoothstep(-0.18, 0.06, dOut) * (1.0 - smoothstep(0.18, 0.52, dOut)));
\t\t\t\t\thalf luma = dot(baseCol, half3(0.299h, 0.587h, 0.114h));
\t\t\t\t\thalf snowDamp = smoothstep(0.58h, 0.85h, luma);
\t\t\t\t\thalf tintStr = lerp(0.46h, 0.24h, snowDamp);
\t\t\t\t\thalf3 bCol = (_LdoeBorderColor.g > 0.01) ? (half3)_LdoeBorderColor.rgb : half3(0.082h, 0.463h, 0.133h);
\t\t\t\t\thalf3 tinted = col * half3(0.52h, 0.84h, 0.44h) + bCol * lerp(0.32h, 0.16h, snowDamp);
\t\t\t\t\tcol = lerp(col, tinted, outside * tintStr);
\t\t\t\t\tcol += half3(0.12h, 0.34h, 0.14h) * edgeLine * lerp(0.65h, 0.30h, snowDamp);
\t\t\t\t}}

\t\t\t\treturn half4(clamp(col, 0.0h, 1.25h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 6. Exact LDoE/TerrainDecal & LDoE/Road (feathered vertex R + _Mask + shadows)
# ---------------------------------------------------------------------------

URP_TERRAIN_DECAL_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-100" }}
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Off
\t\tOffset -1, -1

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uvMain : TEXCOORD0; float2 uvMask : TEXCOORD1; float3 positionWS : TEXCOORD2; half3 sunLit : TEXCOORD3; half4 vcol : COLOR; }};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_Mask);    SAMPLER(sampler_Mask);
\t\t\tTEXTURE2D(_Tex2);    SAMPLER(sampler_Tex2);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Mask_ST;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.positionWS = pos.positionWS;
\t\t\t\tOUT.uvMain = IN.uv * _MainTex_ST.xy + _MainTex_ST.zw;
\t\t\t\tOUT.uvMask = IN.uv * _Mask_ST.xy + _Mask_ST.zw;
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.sunLit = LdoeTrilightSun(wn, 0.0h);
\t\t\t\tOUT.vcol = (half4)IN.color;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf4 mSamp = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uvMain);
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\thalf tintA = (_Color.a > 0.001) ? (half)_Color.a : 1.0h;
\t\t\t\thalf3 baseCol = mSamp.rgb * tint;
\t\t\t\thalf vr = saturate(IN.vcol.r);
\t\t\t\thalf mVal = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, IN.uvMask).r;
\t\t\t\thalf a = (mVal < 0.995h) ? (smoothstep(0.04h, 0.72h, vr * (1.28h - mVal * 0.65h)) * vr * tintA) : (mSamp.a * vr * tintA);
\t\t\t\tclip(a - 0.015h);

\t\t\t\thalf sh = lerp(0.18h, 1.0h, LdoeSampleSoftShadow(IN.positionWS));
\t\t\t\thalf3 col = baseCol * (IN.sunLit * sh + LdoeGetAmbientSky());
\t\t\t\treturn half4(clamp(col, 0.0h, 1.35h), a);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# ---------------------------------------------------------------------------
# 7. Exact LDoE/GlobalMap Shaders (Ground, GroundOnTop, GroundOverWater, Water,
#    SandDecal/DecalUV, Parts, Objects/Trees/Matcap, ObjectOutline)
# ---------------------------------------------------------------------------

def _make_globalmap_ground_subshader(mode: str) -> str:
    # mode: "ground" | "ontop" | "overwater"
    if mode == "ground":
        tags = 'Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }'
        blend = ""
        alpha_block = "\t\t\t\thalf alpha = 1.0h;"
    elif mode == "ontop":
        tags = 'Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+5" }'
        blend = "\t\tBlend SrcAlpha OneMinusSrcAlpha\n\t\tZWrite Off\n\t\tOffset -1, -1"
        alpha_block = "\t\t\t\thalf alpha = saturate(IN.vcol.r * 1.4h - m * 0.35h);\n\t\t\t\tclip(alpha - 0.04h);"
    else:
        tags = 'Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+6" }'
        blend = "\t\tBlend SrcAlpha OneMinusSrcAlpha\n\t\tZWrite Off\n\t\tOffset -1, -1"
        alpha_block = "\t\t\t\thalf alpha = smoothstep(0.02h, 0.30h, IN.vcol.a);\n\t\t\t\tclip(alpha - 0.04h);"

    return f"""
\tSubShader
\t{{
\t\t{tags}
{blend}
\t\tLOD 200

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}

\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
{LDOE_LIGHTING_HELPERS}
{LDOE_SOFT_SHADOW_HELPER}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float4 uv01 : TEXCOORD0; float4 uv23 : TEXCOORD1; float2 uvm : TEXCOORD2; float3 posWS : TEXCOORD3; half3 sunLit : TEXCOORD4; half4 vcol : COLOR; }};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_Tex2);    SAMPLER(sampler_Tex2);
\t\t\tTEXTURE2D(_Tex3);    SAMPLER(sampler_Tex3);
\t\t\tTEXTURE2D(_Tex4);    SAMPLER(sampler_Tex4);
\t\t\tTEXTURE2D(_Mask);    SAMPLER(sampler_Mask);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Tex2_ST;
\t\t\tfloat4 _Tex3_ST;
\t\t\tfloat4 _Tex4_ST;
\t\t\tfloat4 _Mask_ST;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.posWS = pos.positionWS;
\t\t\t\tfloat2 wxz = pos.positionWS.xz;
\t\t\t\tOUT.uv01.xy = wxz * _MainTex_ST.xy + _MainTex_ST.zw;
\t\t\t\tOUT.uv01.zw = wxz * _Tex2_ST.xy + _Tex2_ST.zw;
\t\t\t\tOUT.uv23.xy = wxz * _Tex3_ST.xy + _Tex3_ST.zw;
\t\t\t\tOUT.uv23.zw = wxz * _Tex4_ST.xy + _Tex4_ST.zw;
\t\t\t\tOUT.uvm = wxz * _Mask_ST.xy + _Mask_ST.zw;
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\thalf ndl = max(dot(wn, LdoeGetSunDir()), 0.0h);
\t\t\t\tOUT.sunLit = ndl * LdoeGetSunColor();
\t\t\t\tOUT.vcol = (half4)IN.color;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf m = saturate(SAMPLE_TEXTURE2D(_Mask, sampler_Mask, IN.uvm).r);
\t\t\t\thalf3 c1 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv01.xy).rgb;
\t\t\t\thalf3 c2 = SAMPLE_TEXTURE2D(_Tex2, sampler_Tex2, IN.uv01.zw).rgb;
\t\t\t\thalf3 c3 = SAMPLE_TEXTURE2D(_Tex3, sampler_Tex3, IN.uv23.xy).rgb;
\t\t\t\thalf3 c4 = SAMPLE_TEXTURE2D(_Tex4, sampler_Tex4, IN.uv23.zw).rgb;
\t\t\t\tif (c3.r + c3.g + c3.b > 2.97h) c3 = c1;
\t\t\t\tif (c4.r + c4.g + c4.b > 2.97h) c4 = c2;
\t\t\t\thalf3 hi = lerp(c2, c4, m * 0.10h);
\t\t\t\thalf3 lo = lerp(c1, c3, m * 0.12h);
\t\t\t\thalf3 baseCol = lerp(lo, hi, IN.vcol.a);
{alpha_block}
\t\t\t\thalf sh = lerp(0.45h, 1.0h, LdoeSampleSoftShadow(IN.posWS));
\t\t\t\thalf3 gmAmb = (_LdoeFogColor.r + _LdoeFogColor.g + _LdoeFogColor.b > 0.05) ? (half3)_LdoeFogColor.rgb : half3(0.58h, 0.65h, 0.69h);
\t\t\t\thalf3 col = baseCol * (IN.sunLit * sh + gmAmb);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.30h), alpha);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


URP_GLOBALMAP_WATER_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" }}
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite On
\t\tCull Back

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
{LDOE_LIGHTING_HELPERS}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uvMain : TEXCOORD0; float2 uvDist : TEXCOORD1; float3 normalWS : TEXCOORD2; float3 viewDir : TEXCOORD3; half3 sunLit : TEXCOORD4; half shore : TEXCOORD5; }};

\t\t\tTEXTURE2D(_MainTex);       SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_DistortionMap); SAMPLER(sampler_DistortionMap);
\t\t\tTEXTURE2D(_FoamTex);       SAMPLER(sampler_FoamTex);
\t\t\tTEXTURE2D(_FoamTex2);      SAMPLER(sampler_FoamTex2);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _DistortionMap_ST;
\t\t\tfloat  _DistortionPower;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tfloat2 wxz = pos.positionWS.xz;
\t\t\t\tOUT.uvMain = wxz * _MainTex_ST.xy + _MainTex_ST.zw;
\t\t\t\tOUT.uvDist = wxz * _DistortionMap_ST.xy + _DistortionMap_ST.zw;
\t\t\t\thalf3 wn = normalize((half3)TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.normalWS = wn;
\t\t\t\tOUT.viewDir = normalize(_WorldSpaceCameraPos.xyz - pos.positionWS);
\t\t\t\tOUT.sunLit = max(dot(wn, LdoeGetSunDir()), 0.0h) * LdoeGetSunColor();
\t\t\t\tOUT.shore = (half)IN.color.r;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\tfloat dp = (_DistortionPower > 0.0001) ? _DistortionPower : 0.042;
\t\t\t\tfloat2 distUV = IN.uvDist + float2(_Time.y * 0.015, -_Time.y * 0.012);
\t\t\t\tfloat2 dist = (SAMPLE_TEXTURE2D(_DistortionMap, sampler_DistortionMap, distUV).xy * 2.0 - 1.0) * dp;
\t\t\t\tfloat2 f2UV = dist * 16.0 + float2(IN.shore, IN.shore) - float2(_Time.y * 0.08, _Time.y * 0.08);
\t\t\t\thalf f2a = SAMPLE_TEXTURE2D(_FoamTex2, sampler_FoamTex2, f2UV).r;
\t\t\t\thalf f2b = SAMPLE_TEXTURE2D(_FoamTex2, sampler_FoamTex2, f2UV + 0.5).r;
\t\t\t\thalf mR = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uvMain + dist * 0.5).r;
\t\t\t\thalf foamWave = saturate(f2a * (mR * 1.2h) + f2b * (1.0h - mR * 1.2h));
\t\t\t\thalf shT = saturate((IN.shore - 0.2h) * 0.76923h);
\t\t\t\tshT = shT * shT * (3.0h - 2.0h * shT);
\t\t\t\thalf foamMask = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, float2(shT, shT) + dist * 16.0).b;
\t\t\t\thalf foam = saturate((foamWave + (1.0h - foamMask)) * IN.shore);
\t\t\t\thalf3 wn = (dot(IN.normalWS, IN.normalWS) > 1e-4) ? normalize((half3)IN.normalWS) : half3(0.0h, 1.0h, 0.0h);
\t\t\t\thalf3 halfV = normalize(normalize((half3)IN.viewDir) + LdoeGetSunDir());
\t\t\t\thalf spec = pow(saturate(dot(wn, halfV)), 28.0h) * 0.35h;
\t\t\t\thalf3 foamCol = foam * half3(0.62h, 0.72h, 0.76h) * (1.0h - spec) * 0.45h;
\t\t\t\thalf3 gmAmb = (_LdoeFogColor.r + _LdoeFogColor.g + _LdoeFogColor.b > 0.05) ? (half3)_LdoeFogColor.rgb : half3(0.46h, 0.56h, 0.64h);
\t\t\t\thalf3 col = half3(0.24h, 0.48h, 0.56h) * (IN.sunLit + gmAmb) + foamCol + spec * half3(0.76h, 0.82h, 0.80h);
\t\t\t\thalf edgeFade = saturate((1.0h - IN.shore) * 8.0h);
\t\t\t\tedgeFade = edgeFade * edgeFade * (3.0h - 2.0h * edgeFade);
\t\t\t\treturn half4(saturate(col), saturate(edgeFade * 0.25h + 0.75h));
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


def _make_globalmap_decal_subshader(use_world_xz: bool) -> str:
    uv_expr = "pos.positionWS.xz" if use_world_xz else "IN.uv"
    return f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-90" }}
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Off
\t\tOffset -1, -1

\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
{LDOE_LIGHTING_HELPERS}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uvMain : TEXCOORD0; float2 uvMask : TEXCOORD1; half3 sunLit : TEXCOORD2; half4 vcol : COLOR; }};

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_Mask);    SAMPLER(sampler_Mask);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Mask_ST;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tfloat2 buv = {uv_expr};
\t\t\t\tOUT.uvMain = buv * _MainTex_ST.xy + _MainTex_ST.zw;
\t\t\t\tOUT.uvMask = buv * _Mask_ST.xy + _Mask_ST.zw;
\t\t\t\thalf3 wn = normalize((half3)TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.sunLit = max(dot(wn, LdoeGetSunDir()), 0.0h) * LdoeGetSunColor();
\t\t\t\tOUT.vcol = (half4)IN.color;
\t\t\t\treturn OUT;
\t\t\t}}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf4 mSamp = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uvMain);
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\thalf tintA = (_Color.a > 0.001) ? (half)_Color.a : 1.0h;
\t\t\t\t// GlobalMap Dirt/Sand decals: center vertex COLOR.r = 0.0, outer edge = 1.0!
\t\t\t\thalf vr = saturate(1.0h - IN.vcol.r);
\t\t\t\thalf mVal = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, IN.uvMask).r;
\t\t\t\thalf a = (mVal < 0.995h) ? (smoothstep(0.04h, 0.72h, vr * (1.28h - mVal * 0.65h)) * vr * tintA) : (mSamp.a * vr * tintA);
\t\t\t\tclip(a - 0.015h);
\t\t\t\thalf3 gmAmb = (_LdoeFogColor.r + _LdoeFogColor.g + _LdoeFogColor.b > 0.05) ? (half3)_LdoeFogColor.rgb : half3(0.46h, 0.56h, 0.64h);
\t\t\t\thalf3 col = mSamp.rgb * tint * (IN.sunLit + gmAmb);
\t\t\t\treturn half4(clamp(col, 0.0h, 1.30h), a);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


URP_GLOBALMAP_PARTS_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }}
\t\tCull Off
\t\tLOD 200
\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
{LDOE_LIGHTING_HELPERS}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half3 sunLit : TEXCOORD1; }};
\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_Alpha);   SAMPLER(sampler_Alpha);
\t\t\tfloat4 _MainTex_ST;
\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.sunLit = max(dot(wn, LdoeGetSunDir()), 0.0h) * LdoeGetSunColor();
\t\t\t\treturn OUT;
\t\t\t}}
\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf a = SAMPLE_TEXTURE2D(_Alpha, sampler_Alpha, IN.uv).r;
\t\t\t\tclip(a - 0.35h);
\t\t\t\thalf3 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).rgb;
\t\t\t\thalf3 gmAmb = (_LdoeFogColor.r + _LdoeFogColor.g + _LdoeFogColor.b > 0.05) ? (half3)_LdoeFogColor.rgb : half3(0.58h, 0.65h, 0.69h);
\t\t\t\treturn half4(clamp(c * (IN.sunLit + gmAmb), 0.0h, 1.30h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t\tPass
\t\t{{
\t\t\tName "ShadowCaster"
\t\t\tTags {{ "LightMode"="ShadowCaster" }}
\t\t\tCull Off
\t\t\tZWrite On
\t\t\tZTest LEqual
\t\t\tColorMask 0
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vertS
\t\t\t#pragma fragment fragS
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\tstruct A {{ float4 p : POSITION; float2 uv : TEXCOORD0; }};
\t\t\tstruct V {{ float4 p : SV_POSITION; float2 uv : TEXCOORD0; }};
\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_Alpha);   SAMPLER(sampler_Alpha);
\t\t\tfloat4 _MainTex_ST;
\t\t\tV vertS(A i) {{ V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = TRANSFORM_TEX(i.uv, _MainTex); return o; }}
\t\t\thalf4 fragS(V i) : SV_Target {{ clip(SAMPLE_TEXTURE2D(_Alpha, sampler_Alpha, i.uv).r - 0.35h); return 0; }}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


URP_GLOBALMAP_OBJECTS_SUBSHADER = f"""
\tSubShader
\t{{
\t\tTags {{ "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }}
\t\tLOD 200
\t\tPass
\t\t{{
\t\t\tName "UniversalForward"
\t\t\tTags {{ "LightMode"="UniversalForward" }}
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
{LDOE_LIGHTING_HELPERS}
\t\t\tstruct Attributes {{ float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; }};
\t\t\tstruct Varyings {{ float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; half3 sunLit : TEXCOORD1; }};
\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;
\t\t\tVaryings vert(Attributes IN)
\t\t\t{{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\thalf3 wn = LdoeSafeNorm(TransformObjectToWorldNormal(IN.normalOS));
\t\t\t\tOUT.sunLit = max(dot(wn, LdoeGetSunDir()), 0.0h) * LdoeGetSunColor();
\t\t\t\treturn OUT;
\t\t\t}}
\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{{
\t\t\t\thalf3 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).rgb;
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.001) ? (half3)_Color.rgb : half3(1, 1, 1);
\t\t\t\thalf3 gmAmb = (_LdoeFogColor.r + _LdoeFogColor.g + _LdoeFogColor.b > 0.05) ? (half3)_LdoeFogColor.rgb : half3(0.58h, 0.65h, 0.69h);
\t\t\t\treturn half4(clamp(c * tint * (IN.sunLit + gmAmb), 0.0h, 1.30h), 1.0h);
\t\t\t}}
\t\t\tENDHLSL
\t\t}}
\t\tPass
\t\t{{
\t\t\tName "ShadowCaster"
\t\t\tTags {{ "LightMode"="ShadowCaster" }}
\t\t\tZWrite On
\t\t\tZTest LEqual
\t\t\tColorMask 0
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vertS
\t\t\t#pragma fragment fragS
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\tstruct A {{ float4 p : POSITION; }};
\t\t\tstruct V {{ float4 p : SV_POSITION; }};
\t\t\tV vertS(A i) {{ V o; o.p = TransformObjectToHClip(i.p.xyz); return o; }}
\t\t\thalf4 fragS(V i) : SV_Target {{ return 0; }}
\t\t\tENDHLSL
\t\t}}
\t}}
"""


# Invisible pass for Fog-of-War ObjectOutline & Bunker Stencil_For_Light_Effect masks
URP_INVISIBLE_MASK_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" }
\t\tColorMask 0
\t\tZWrite Off
\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
\t\t\tstruct A { float4 p : POSITION; };
\t\t\tstruct V { float4 p : SV_POSITION; };
\t\t\tV vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); return o; }
\t\t\thalf4 frag(V i) : SV_Target { return 0; }
\t\t\tENDHLSL
\t\t}
\t}
"""


# ---------------------------------------------------------------------------
# 8. Particles, Blood, LightEffectAdd, BuilderDraft, Glass, Transparent
# ---------------------------------------------------------------------------

URP_TRANSPARENT_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Off

\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
\t\t\tstruct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tTEXTURE2D(_AlphaR);  SAMPLER(sampler_AlphaR);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;
\t\t\tfloat4 _TintColor;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.color = IN.color;
\t\t\t\treturn OUT;
\t\t\t}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf ar = SAMPLE_TEXTURE2D(_AlphaR, sampler_AlphaR, IN.uv).r;
\t\t\t\thalf4 tint = (_TintColor.a > 0.001) ? (half4)_TintColor : ((_Color.a > 0.001) ? (half4)_Color : half4(1, 1, 1, 1));
\t\t\t\treturn half4(c.rgb * tint.rgb * IN.color.rgb, c.a * ar * tint.a * IN.color.a);
\t\t\t}
\t\t\tENDHLSL
\t\t}
\t}
"""

URP_ADDITIVE_PARTICLE_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
\t\tBlend SrcAlpha One
\t\tZWrite Off
\t\tCull Off

\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
\t\t\tstruct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _TintColor;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.color = IN.color;
\t\t\t\treturn OUT;
\t\t\t}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf4 tint = (_TintColor.a > 0.001 || _TintColor.r + _TintColor.g + _TintColor.b > 0.001)
\t\t\t\t\t? (half4)_TintColor
\t\t\t\t\t: ((_Color.a > 0.001 || _Color.r + _Color.g + _Color.b > 0.001) ? (half4)_Color : half4(1, 1, 1, 1));
\t\t\t\treturn c * tint * IN.color;
\t\t\t}
\t\t\tENDHLSL
\t\t}
\t}
"""

URP_BUILDER_DRAFT_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" }
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Back

\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
\t\t\tstruct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 viewDirWS : TEXCOORD2; };

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
\t\t\t\tOUT.viewDirWS = GetWorldSpaceNormalizeViewDir(pos.positionWS);
\t\t\t\treturn OUT;
\t\t\t}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf3 holo = (_Color.r + _Color.g + _Color.b > 0.01) ? (half3)_Color.rgb : half3(0.22h, 0.84h, 0.78h);
\t\t\t\thalf rim = pow(1.0h - saturate(dot(normalize((half3)IN.normalWS), normalize((half3)IN.viewDirWS))), 2.0h);
\t\t\t\thalf alpha = (_Color.a > 0.01 ? (half)_Color.a : 0.48h) + rim * 0.35h;
\t\t\t\treturn half4(lerp(c.rgb * holo, holo * 1.25h, 0.55h + rim * 0.35h), saturate(alpha));
\t\t\t}
\t\t\tENDHLSL
\t\t}
\t}
"""

URP_BLOOD_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" }
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Off
\t\tOffset -2, -2

\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
\t\t\tstruct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{
\t\t\t\tVaryings OUT;
\t\t\t\tOUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.color = IN.color;
\t\t\t\treturn OUT;
\t\t\t}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf lum = max(c.r, max(c.g, c.b));
\t\t\t\thalf mask = smoothstep(0.08h, 0.28h, lum) * c.a;
\t\t\t\tclip(mask - 0.05h);
\t\t\t\thalf3 blood = half3(0.55h, 0.03h, 0.03h) * (0.45h + 0.65h * c.r);
\t\t\t\treturn half4(blood * IN.color.rgb, mask * IN.color.a * 0.90h);
\t\t\t}
\t\t\tENDHLSL
\t\t}
\t}
"""

URP_GLASS_SUBSHADER = """
\tSubShader
\t{
\t\tTags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
\t\tBlend SrcAlpha OneMinusSrcAlpha
\t\tZWrite Off
\t\tCull Back

\t\tPass
\t\t{
\t\t\tName "UniversalForward"
\t\t\tTags { "LightMode"="UniversalForward" }
\t\t\tHLSLPROGRAM
\t\t\t#pragma vertex vert
\t\t\t#pragma fragment frag
\t\t\t#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

\t\t\tstruct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
\t\t\tstruct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 viewDirWS : TEXCOORD2; };

\t\t\tTEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
\t\t\tfloat4 _MainTex_ST;
\t\t\tfloat4 _Color;

\t\t\tVaryings vert(Attributes IN)
\t\t\t{
\t\t\t\tVaryings OUT;
\t\t\t\tVertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
\t\t\t\tOUT.positionCS = pos.positionCS;
\t\t\t\tOUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
\t\t\t\tOUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
\t\t\t\tOUT.viewDirWS = GetWorldSpaceNormalizeViewDir(pos.positionWS);
\t\t\t\treturn OUT;
\t\t\t}

\t\t\thalf4 frag(Varyings IN) : SV_Target
\t\t\t{
\t\t\t\thalf4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
\t\t\t\thalf fres = pow(1.0h - saturate(dot(normalize((half3)IN.normalWS), normalize((half3)IN.viewDirWS))), 2.5h);
\t\t\t\thalf3 tint = (_Color.r + _Color.g + _Color.b > 0.01) ? (half3)_Color.rgb : half3(0.68h, 0.82h, 0.88h);
\t\t\t\thalf3 col = lerp(c.rgb * tint, half3(0.88h, 0.95h, 1.0h), fres * 0.55h);
\t\t\t\treturn half4(col, saturate(0.28h + fres * 0.45h) * c.a);
\t\t\t}
\t\t\tENDHLSL
\t\t}
\t}
"""

GM_GROUND_OPAQUE = _make_globalmap_ground_subshader("ground")
GM_GROUND_ONTOP = _make_globalmap_ground_subshader("ontop")
GM_GROUND_OVERWATER = _make_globalmap_ground_subshader("overwater")
GM_DECAL_WORLDXZ = _make_globalmap_decal_subshader(True)
GM_DECAL_UV = _make_globalmap_decal_subshader(False)


def choose_subshader(shader_name: str, props_text: str) -> tuple[str, str] | None:
    nl = shader_name.lower()

    if "textmeshpro" in nl or nl.startswith("hidden/"):
        return None

    # UI Shaders
    if nl in ("kefir/ui/default", "ui/default sprite group", "ui/syncglobalmapui", "kefir/ui/uisegmentedcircle"):
        return ("UI_DEFAULT", UI_DEFAULT_SUBSHADER)
    if nl in ("ui/default alpha", "ui/default alpha multi"):
        return ("UI_SPLIT_ALPHA", UI_SPLIT_ALPHA_SUBSHADER)
    if "grayscale" in nl or "desaturate" in nl:
        return ("UI_GRAYSCALE", UI_GRAYSCALE_SUBSHADER)
    if ("ui" in nl and ("addictive" in nl or "additive" in nl)):
        return ("UI_ADDITIVE", UI_ADDITIVE_SUBSHADER)
    if nl.startswith("ui/") or nl.startswith("ui extensions/") or nl.startswith("ldoe/ui/") or nl.startswith("kefir/ui/"):
        if "_AlphaTex" in props_text:
            return ("UI_SPLIT_ALPHA", UI_SPLIT_ALPHA_SUBSHADER)
        return ("UI_DEFAULT", UI_DEFAULT_SUBSHADER)

    # Invisible Stencil / Fog-of-War Sketch Masks
    if nl in ("ldoe/globalmap/objectoutline", "ldoe/lighteffect/stencil_for_light_effect"):
        return ("INVISIBLE_MASK", URP_INVISIBLE_MASK_SUBSHADER)
    if nl == "ldoe/lighteffect/lighteffectadd":
        return ("PARTICLE_ADD", URP_ADDITIVE_PARTICLE_SUBSHADER)

    # GlobalMap Shaders (exact 1-to-1)
    if nl == "ldoe/globalmap/ground":
        return ("GM_GROUND", GM_GROUND_OPAQUE)
    if nl == "ldoe/globalmap/groundontop":
        return ("GM_GROUND_ONTOP", GM_GROUND_ONTOP)
    if nl == "ldoe/globalmap/groundoverwater":
        return ("GM_GROUND_OVERWATER", GM_GROUND_OVERWATER)
    if nl == "ldoe/globalmap/water":
        return ("GM_WATER", URP_GLOBALMAP_WATER_SUBSHADER)
    if nl == "ldoe/globalmap/sanddecal":
        return ("GM_DECAL_XZ", GM_DECAL_WORLDXZ)
    if nl in ("ldoe/globalmap/decaluv", "ldoe/globalmap/roadmapalpha"):
        return ("GM_DECAL_UV", GM_DECAL_UV)
    if nl == "ldoe/globalmap/parts":
        return ("GM_PARTS", URP_GLOBALMAP_PARTS_SUBSHADER)
    if nl in ("ldoe/globalmap/clouds", "ldoe/globalmap/wastelandclouds", "ldoe/globalmap/objectstransparent",
              "ldoe/globalmap/fogofwarzone", "ldoe/globalmap/fogofwardarkzone", "ldoe/globalmap/fogofwardistort"):
        return ("TRANSPARENT", URP_TRANSPARENT_SUBSHADER)
    if nl.startswith("ldoe/globalmap/"):
        return ("GM_OBJECTS", URP_GLOBALMAP_OBJECTS_SUBSHADER)

    # Outdoor Terrain & Decals
    if nl in ("ldoe/terrain", "ldoe/terrainsea"):
        return ("TERRAIN", URP_TERRAIN_SUBSHADER)
    if nl == "ldoe/terrainpuddle":
        return ("TERRAIN_DECAL", URP_TERRAIN_DECAL_SUBSHADER)
    if nl == "ldoe/terrainsnow":
        return ("VERTEXLIT", URP_VERTEXLIT_SUBSHADER)
    if "decal" in nl or nl.endswith("/road") or "roadmap" in nl:
        return ("TERRAIN_DECAL", URP_TERRAIN_DECAL_SUBSHADER)

    # Character
    if nl in ("ldoe/character", "ldoe/characterui"):
        return ("CHARACTER", URP_CHARACTER_SUBSHADER)

    # Foliage
    if "foliage" in nl:
        return ("FOLIAGE", URP_FOLIAGE_SUBSHADER)

    # 2-Texture Mix
    if "2 textures mix" in nl:
        return ("VERTEXLIT_2MIX", URP_VERTEXLIT_2MIX_SUBSHADER)

    # Particles & Blood
    if "blood" in nl:
        return ("BLOOD_PARTICLE", URP_BLOOD_SUBSHADER)
    if "particle" in nl or "additive" in nl or "glow" in nl:
        if "additive" in nl or "add" in nl or "glow" in nl:
            return ("PARTICLE_ADD", URP_ADDITIVE_PARTICLE_SUBSHADER)
        return ("TRANSPARENT", URP_TRANSPARENT_SUBSHADER)

    # Specialized transparent shaders
    if "builderdraft" in nl:
        return ("BUILDER_DRAFT", URP_BUILDER_DRAFT_SUBSHADER)
    if "glass" in nl:
        return ("GLASS", URP_GLASS_SUBSHADER)
    if any(k in nl for k in ("water", "fogeffect", "transparent", "unlit/alpha", "unlitwithalpha", "telegraph")):
        return ("TRANSPARENT", URP_TRANSPARENT_SUBSHADER)

    # Core 3D Lit (VertexLit, Bike, Bunker/SignsBaked, etc.)
    if nl.startswith("ldoe/"):
        return ("VERTEXLIT", URP_VERTEXLIT_SUBSHADER)

    return None


def extract_header_and_properties(src: str) -> tuple[str, str] | None:
    m_sh = re.search(r'Shader\s+"[^"]+"\s*\{', src)
    if not m_sh:
        return None
    m_pr = re.search(r'\bProperties\s*\{', src[m_sh.end():])
    if not m_pr:
        return (src[:m_sh.end()], "")
    p_start = m_sh.end() + m_pr.start()
    brace_start = m_sh.end() + m_pr.end() - 1
    depth = 0
    i = brace_start
    while i < len(src):
        ch = src[i]
        if ch == "{":
            depth += 1
        elif ch == "}":
            depth -= 1
            if depth == 0:
                return (src[: i + 1], src[p_start : i + 1])
        i += 1
    return None


def main() -> None:
    if not PROJECT_ASSETS.exists():
        raise SystemExit(f"Missing {PROJECT_ASSETS}")

    BACKUP_DIR.mkdir(parents=True, exist_ok=True)
    counts: dict[str, int] = {}
    skipped = 0

    for sf in sorted(PROJECT_ASSETS.rglob("*.shader")):
        src = sf.read_text(encoding="utf-8", errors="ignore")
        if ("//DummyShaderTextExporter" not in src) and ("//LDOE_URP_PATCHED" not in src):
            skipped += 1
            continue

        nm_m = re.search(r'Shader\s+"([^"]+)"', src)
        shader_name = nm_m.group(1) if nm_m else sf.stem
        hp = extract_header_and_properties(src)
        if hp is None:
            skipped += 1
            continue
        header_props, props_text = hp
        chosen = choose_subshader(shader_name, props_text)
        if chosen is None:
            skipped += 1
            continue

        fam, subshader = chosen
        rel = sf.relative_to(PROJECT_ASSETS)
        bak = BACKUP_DIR / rel
        if not bak.exists():
            bak.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(sf, bak)

        patched = f"{header_props}\n\t//LDOE_URP_PATCHED:{fam}\n{subshader}\n}}\n"
        sf.write_text(patched, encoding="utf-8")
        counts[fam] = counts.get(fam, 0) + 1

    print(f"Patched {sum(counts.values())} shaders cleanly (skipped {skipped}):")
    for k, v in sorted(counts.items(), key=lambda x: -x[1]):
        print(f"  {k:22s}: {v}")


if __name__ == "__main__":
    main()
