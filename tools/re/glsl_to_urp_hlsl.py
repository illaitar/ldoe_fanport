#!/usr/bin/env python3
"""Deterministic 1-to-1 HLSLcc-GLES3 -> Unity 6 URP HLSL translator for LDOE 1.55.2 shaders.

Reads exact extracted GLES3 subprograms + Pass/RenderState/Keyword/Stencil metadata from
decompile/shaders_glsl_all/{<safe>.json, <safe>.glsl}, preserves the exact original
Properties {} block and .shader.meta GUID in unity_client/Assets/**/*.shader, and emits
100% mathematically equivalent URP 6 HLSL tagged with `// PORTED_GLSL:`.
"""
from __future__ import annotations

import argparse
import json
import re
from collections import defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
GLSL_DIR = ROOT / "decompile/shaders_glsl_all"

# Runtime / global keywords that must remain multi_compile (not stripped by material keyword usage)
GLOBAL_KEYWORDS = {
    "_MAIN_LIGHT_SHADOWS",
    "_MAIN_LIGHT_SHADOWS_CASCADE",
    "_MAIN_LIGHT_SHADOWS_SCREEN",
    "_ADDITIONAL_LIGHTS",
    "_ADDITIONAL_LIGHTS_VERTEX",
    "_ADDITIONAL_LIGHT_SHADOWS",
    "_SHADOWS_SOFT",
    "FOG",
    "FOG_LINEAR",
    "FOG_EXP",
    "FOG_EXP2",
    "ULTRA",
    "HIGH",
    "MEDIUM",
    "LOW",
    "UNITY_UI_CLIP_RECT",
    "UNITY_UI_ALPHACLIP",
    "INSTANCING_ON",
    "SOFTPARTICLES_ON",
    "FOGMASKDISABLED",
    "FORCE_XRAY",
    "FORCEXRAY",
    "DISABLE_XRAY",
    "LAYERWET",
    "GLOBALEFFECT_ICE",
    "SNOWCOVERAGE",
    "GE_SNOW_BLENDMODE_UV",
    "GE_SNOW_BLENDMODE_TRIPLANAR",
    "GE_SNOW_BLENDMODE_WORLDPOSITION",
    "SNOWCOVERAGE_MAPPING_UV",
    "SNOWCOVERAGE_DIRECTION",
    "SNOWCOVERAGE_HEIGHT",
}

# Built-in Unity/URP uniforms already declared by Core.hlsl + Lighting.hlsl
URP_BUILTIN_UNIFORMS = {
    "unity_ObjectToWorld",
    "unity_WorldToObject",
    "unity_MatrixVP",
    "unity_MatrixV",
    "unity_MatrixInvV",
    "glstate_matrix_projection",
    "unity_MatrixPreviousM",
    "unity_MatrixPreviousMI",
    "unity_LODFade",
    "unity_WorldTransformParams",
    "unity_RenderingLayer",
    "unity_LightData",
    "unity_LightIndices",
    "unity_ProbesOcclusion",
    "unity_SpecCube0_HDR",
    "unity_SpecCube1_HDR",
    "unity_SpecCube0_BoxMax",
    "unity_SpecCube0_BoxMin",
    "unity_SpecCube0_ProbePosition",
    "unity_SpecCube0_Rotation",
    "unity_SpecCube1_BoxMax",
    "unity_SpecCube1_BoxMin",
    "unity_SpecCube1_ProbePosition",
    "unity_SpecCube1_Rotation",
    "unity_LightmapST",
    "unity_DynamicLightmapST",
    "unity_SHAr",
    "unity_SHAg",
    "unity_SHAb",
    "unity_SHBr",
    "unity_SHBg",
    "unity_SHBb",
    "unity_SHC",
    "unity_RendererBounds_Min",
    "unity_RendererBounds_Max",
    "unity_MotionVectorsParams",
    "unity_SpriteColor",
    "unity_SpriteProps",
    "_WorldSpaceCameraPos",
    "_Time",
    "_SinTime",
    "_CosTime",
    "unity_DeltaTime",
    "_ScreenParams",
    "_ProjectionParams",
    "_ZBufferParams",
    "unity_OrthoParams",
    "unity_CameraProjection",
    "unity_CameraInvProjection",
    "unity_CameraWorldClipPlanes",
    "unity_AmbientSky",
    "unity_AmbientEquator",
    "unity_AmbientGround",
    "unity_FogColor",
    "unity_FogParams",
    "unity_ColorSpaceGrey",
    "unity_ColorSpaceDouble",
    "unity_ColorSpaceDielectricSpec",
    "unity_ColorSpaceLuminance",
    "unity_LightShadowBias",
    "_MainLightPosition",
    "_MainLightColor",
    "_MainLightOcclusionProbes",
    "_MainLightLayerMask",
    "_MainLightWorldToShadow",
    "_MainLightShadowParams",
    "_MainLightShadowOffset0",
    "_MainLightShadowOffset1",
    "_MainLightShadowmapSize",
    "_MainLightShadowmapTexture",
    "_AdditionalLightsCount",
    "_AdditionalLightsPosition",
    "_AdditionalLightsColor",
    "_AdditionalLightsAttenuation",
    "_AdditionalLightsSpotDir",
    "_AdditionalLightsOcclusionProbes",
    "_AdditionalLightsLayerMasks",
    "_AdditionalLightsWorldToShadow",
    "_AdditionalLightsShadowmapTexture",
    "unity_BaseInstanceID",
    "unity_StereoEyeIndex",
    "_CameraDepthTexture",
    "_CameraOpaqueTexture",
    "unity_Lightmap",
    "unity_LightmapInd",
    "unity_ShadowMask",
    "unity_SpecCube0",
    "unity_SpecCube1",
    "unity_LightColor0",
    "_WorldSpaceLightPos0",
}

BUILTIN_MATRIX_MAP = {
    "hlslcc_mtx4x4unity_ObjectToWorld": ("UNITY_MATRIX_M", False),
    "hlslcc_mtx4x4unity_WorldToObject": ("UNITY_MATRIX_I_M", False),
    "hlslcc_mtx4x4unity_MatrixVP": ("UNITY_MATRIX_VP", False),
    "hlslcc_mtx4x4unity_MatrixV": ("UNITY_MATRIX_V", False),
    "hlslcc_mtx4x4unity_MatrixInvV": ("UNITY_MATRIX_I_V", False),
    "hlslcc_mtx4x4glstate_matrix_projection": ("UNITY_MATRIX_P", False),
    "hlslcc_mtx4x4unity_MatrixPreviousM": ("unity_MatrixPreviousM", False),
    "hlslcc_mtx4x4unity_MatrixPreviousMI": ("unity_MatrixPreviousMI", False),
    "hlslcc_mtx4x4_MainLightWorldToShadow": ("_MainLightWorldToShadow", True),
}

GLSL_TYPE_MAP = {
    "vec2": "float2",
    "vec3": "float3",
    "vec4": "float4",
    "ivec2": "int2",
    "ivec3": "int3",
    "ivec4": "int4",
    "uvec2": "uint2",
    "uvec3": "uint3",
    "uvec4": "uint4",
    "bvec2": "bool2",
    "bvec3": "bool3",
    "bvec4": "bool4",
    "float": "float",
    "int": "int",
    "uint": "uint",
    "bool": "bool",
}

SEMANTIC_MAP = {
    "in_POSITION0": ("float4", "POSITION"),
    "in_NORMAL0": ("float3", "NORMAL"),
    "in_TANGENT0": ("float4", "TANGENT"),
    "in_COLOR0": ("float4", "COLOR"),
    "in_TEXCOORD0": ("float4", "TEXCOORD0"),
    "in_TEXCOORD1": ("float4", "TEXCOORD1"),
    "in_TEXCOORD2": ("float4", "TEXCOORD2"),
    "in_TEXCOORD3": ("float4", "TEXCOORD3"),
    "in_TEXCOORD4": ("float4", "TEXCOORD4"),
    "in_TEXCOORD5": ("float4", "TEXCOORD5"),
}


def extract_properties_block(unity_shader_path: Path) -> str:
    txt = unity_shader_path.read_text(errors="ignore")
    m = re.search(r"\bProperties\s*\{", txt)
    if not m:
        return "    Properties\n    {\n    }"
    i = m.start()
    depth = 0
    started = False
    end = len(txt)
    for idx in range(i, len(txt)):
        ch = txt[idx]
        if ch == "{":
            depth += 1
            started = True
        elif ch == "}":
            depth -= 1
            if started and depth == 0:
                end = idx + 1
                break
    return txt[i:end]


def parse_glsl_file(glsl_path: Path) -> dict[int, tuple[str, str]]:
    """Returns dict[blob_index] = (vertex_glsl, fragment_glsl)."""
    txt = glsl_path.read_text(encoding="utf-8", errors="ignore")
    blocks = re.split(r"(?m)^// =+\n// Shader: [^\n]+ \| Blob=(\d+)\n// Keywords: [^\n]+\n// =+\n", txt)
    out: dict[int, tuple[str, str]] = {}
    for i in range(1, len(blocks), 2):
        bi = int(blocks[i])
        body = blocks[i + 1]
        vm = re.search(r"#ifdef VERTEX\b(.*?)#endif\s*#ifdef FRAGMENT\b(.*?)#endif\s*$", body, re.S)
        if vm:
            out[bi] = (vm.group(1), vm.group(2))
        else:
            # Handle vertex-only or slightly different delimiters
            parts = re.split(r"#ifdef\s+FRAGMENT\b", body, maxsplit=1)
            vsrc = re.sub(r"^.*?#ifdef\s+VERTEX\b", "", parts[0], count=1, flags=re.S)
            vsrc = re.sub(r"#endif\s*$", "", vsrc.strip())
            fsrc = re.sub(r"#endif\s*$", "", parts[1].strip()) if len(parts) > 1 else ""
            out[bi] = (vsrc, fsrc)
    return out


def split_top_level_args(s: str) -> list[str]:
    args = []
    depth = 0
    cur = []
    for ch in s:
        if ch == "(" or ch == "[" or ch == "{":
            depth += 1
            cur.append(ch)
        elif ch == ")" or ch == "]" or ch == "}":
            depth -= 1
            cur.append(ch)
        elif ch == "," and depth == 0:
            args.append("".join(cur).strip())
            cur = []
        else:
            cur.append(ch)
    if cur:
        args.append("".join(cur).strip())
    return args


def rewrite_call(code: str, func_name: str, replacer) -> str:
    """Replaces all calls `func_name(arg1, arg2, ...)` using balanced parens."""
    pattern = re.compile(rf"\b{re.escape(func_name)}\s*\(")
    out = []
    pos = 0
    while True:
        m = pattern.search(code, pos)
        if not m:
            out.append(code[pos:])
            break
        out.append(code[pos:m.start()])
        i = m.end()
        depth = 1
        while i < len(code) and depth > 0:
            if code[i] == "(":
                depth += 1
            elif code[i] == ")":
                depth -= 1
            i += 1
        inner = code[m.end():i - 1]
        args = split_top_level_args(inner)
        # Recursively rewrite nested calls inside args first
        args = [rewrite_call(a, func_name, replacer) for a in args]
        out.append(replacer(args))
        pos = i
    return "".join(out)


def parse_stage(glsl: str, stage: str) -> dict:
    """Extracts uniforms, cbuffers, samplers, inputs, outputs, locals, and main() body."""
    cbuffers: dict[str, list[tuple[str, str, str]]] = defaultdict(list)  # cb -> [(hlsl_type, name, arr)]
    globals_u: list[tuple[str, str, str]] = []
    samplers: list[tuple[str, str]] = []  # (sampler_type, name)
    inputs: list[tuple[str, str, bool]] = []  # (hlsl_type, name, is_flat)
    outputs: list[tuple[str, str, bool]] = []  # (hlsl_type, name, is_flat)
    locals_decls: list[str] = []

    # Strip boilerplate preprocessor lines
    lines = []
    for raw in glsl.splitlines():
        s = raw.strip()
        if s.startswith("#version") or s.startswith("#define HLSLCC_") or s.startswith("#define UNITY_") or s.startswith("#if HLSLCC_") or s.startswith("#if UNITY_") or s.startswith("#else") or s.startswith("#endif") or s.startswith("precision "):
            continue
        lines.append(raw)
    clean = "\n".join(lines)

    # Extract main() body
    m_main = re.search(r"\bvoid\s+main\s*\(\s*\)\s*\{", clean)
    if not m_main:
        return {"cbuffers": {}, "globals": [], "samplers": [], "inputs": [], "outputs": [], "locals": [], "body": ""}
    header = clean[:m_main.start()]
    # Find matching brace of main
    depth = 0
    end_idx = len(clean)
    for idx in range(m_main.end() - 1, len(clean)):
        if clean[idx] == "{":
            depth += 1
        elif clean[idx] == "}":
            depth -= 1
            if depth == 0:
                end_idx = idx
                break
    body = clean[m_main.end():end_idx]

    # Parse cbuffer blocks in header
    def parse_uniform_decl(decl: str):
        decl = decl.strip().rstrip(";").strip()
        decl = re.sub(r"\b(UNITY_UNIFORM|uniform|highp|mediump|lowp)\b", "", decl).strip()
        m = re.match(r"(\w+)\s+(\w+)(\[[^\]]+\])?$", decl)
        if not m:
            return None
        gtype, name, arr = m.group(1), m.group(2), m.group(3) or ""
        if name.startswith("Xhlslcc_UnusedX"):
            return None
        return GLSL_TYPE_MAP.get(gtype, gtype), name, arr

    # Remove struct unity_Builtins*Array_Type { ... }; and cbuffer blocks
    header = re.sub(r"struct\s+unity_Builtins\w+\s*\{.*?\}\s*;", "", header, flags=re.S)
    cb_pat = re.compile(r"(?:UNITY_BINDING\(\d+\)\s+)?uniform\s+(\w+)\s*\{(.*?)\}\s*;", re.S)
    for m in cb_pat.finditer(header):
        cb_name = m.group(1)
        for line in m.group(2).splitlines():
            u = parse_uniform_decl(line)
            if u:
                cbuffers[cb_name].append(u)
    header_no_cb = cb_pat.sub("", header)

    for line in header_no_cb.splitlines():
        s = line.strip()
        if not s:
            continue
        # Samplers
        ms = re.match(r"(?:UNITY_LOCATION\(\d+\)\s+)?uniform\s+(?:highp\s+|mediump\s+|lowp\s+)?(sampler\w+)\s+(\w+)\s*;", s)
        if ms:
            samplers.append((ms.group(1), ms.group(2)))
            continue
        # Global uniforms
        if s.startswith("uniform ") or s.startswith("uniform\t"):
            u = parse_uniform_decl(s)
            if u:
                globals_u.append(u)
            continue
        # Vertex/Fragment inputs
        mi = re.match(r"(?:layout\([^)]*\)\s+)?(flat\s+)?in\s+(?:highp\s+|mediump\s+|lowp\s+)?(\w+)\s+(\w+)\s*;", s)
        if mi:
            inputs.append((GLSL_TYPE_MAP.get(mi.group(2), mi.group(2)), mi.group(3), bool(mi.group(1))))
            continue
        # Vertex/Fragment outputs
        mo = re.match(r"(?:layout\([^)]*\)\s+)?(flat\s+)?out\s+(?:highp\s+|mediump\s+|lowp\s+)?(\w+)\s+(\w+)\s*;", s)
        if mo:
            outputs.append((GLSL_TYPE_MAP.get(mo.group(2), mo.group(2)), mo.group(3), bool(mo.group(1))))
            continue
        # Local file-scope temps (u_xlat*, ImmCB_*, vs_* without out)
        ml = re.match(r"(?:highp\s+|mediump\s+|lowp\s+)?(\w+)\s+(\w+)(\[\d+\])?\s*;", s)
        if ml:
            ht = GLSL_TYPE_MAP.get(ml.group(1), ml.group(1))
            vname = ml.group(2)
            arr = ml.group(3) or ""
            if vname.startswith("SV_Target"):
                continue
            locals_decls.append(f"    {ht} {vname}{arr};")
            continue

    return {
        "cbuffers": dict(cbuffers),
        "globals": globals_u,
        "samplers": samplers,
        "inputs": inputs,
        "outputs": outputs,
        "locals": locals_decls,
        "body": body,
    }


def translate_body(
    body: str,
    stage: str,
    input_names: set[str],
    output_names: set[str],
    sampler_types: dict[str, str],
    custom_matrices: set[str],
) -> str:
    code = body

    # 1. Strip precision qualifiers inside expressions/locals
    code = re.sub(r"\b(highp|mediump|lowp)\s+", "", code)

    # 2. Replace hlslcc_FragCoord initialization
    code = re.sub(
        r"vec4\s+hlslcc_FragCoord\s*=\s*vec4\s*\(\s*gl_FragCoord\.xyz\s*,\s*1\.0\s*/\s*gl_FragCoord\.w\s*\)\s*;",
        "float4 hlslcc_FragCoord = input.positionCS;",
        code,
    )
    code = re.sub(r"\bgl_FragCoord\b", "input.positionCS", code)
    code = re.sub(r"\bgl_VertexID\b", "input.vertexID", code)
    code = re.sub(r"\bgl_InstanceID\b", "input.instanceID", code)

    # 2.5 Replace Unity GPU Instancing matrix array accesses (handled via UNITY_SETUP_INSTANCE_ID + UNITY_MATRIX_M/I_M)
    code = re.sub(
        r"unity_Builtins0Array\[[^\]]+\]\.hlslcc_mtx4x4unity_ObjectToWorldArray\[([^\]]+)\]",
        r"_col(UNITY_MATRIX_M, \1)",
        code,
    )
    code = re.sub(
        r"unity_Builtins0Array\[[^\]]+\]\.hlslcc_mtx4x4unity_WorldToObjectArray\[([^\]]+)\]",
        r"_col(UNITY_MATRIX_I_M, \1)",
        code,
    )
    code = re.sub(r"\bgl_InstanceID\s*\+\s*unity_BaseInstanceID\b", "0", code)

    # 3. Replace hlslcc_mtx4x4 matrix column accesses: hlslcc_mtx4x4Foo[expr]
    def repl_mtx(m):
        mname = m.group(1)
        idx_expr = m.group(2)
        if mname in BUILTIN_MATRIX_MAP:
            target, is_arr = BUILTIN_MATRIX_MAP[mname]
            if is_arr:
                return f"_col({target}[((int)({idx_expr})) >> 2], ((int)({idx_expr})) & 3)"
            return f"_col({target}, {idx_expr})"
        # Custom matrix (e.g. hlslcc_mtx4x4_shadowMatrix -> _shadowMatrix)
        clean_name = mname[len("hlslcc_mtx4x4"):]
        if clean_name.endswith("Array"):
            base = clean_name
            return f"_col({base}[((int)({idx_expr})) >> 2], ((int)({idx_expr})) & 3)"
        custom_matrices.add(clean_name)
        return f"_col({clean_name}, {idx_expr})"

    code = re.sub(r"\b(hlslcc_mtx4x4\w+)\[([^\]]+)\]", repl_mtx, code)

    # 4. Texture sampling & textureSize
    def repl_tex_size(args):
        tex = args[0]
        return f"_texSize({tex})"

    code = rewrite_call(code, "textureSize", repl_tex_size)

    def repl_texture_lod(args):
        tex, uv, lod = args[0], args[1], args[2]
        if tex == "hlslcc_zcmp_MainLightShadowmapTexture":
            return f"SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, {uv})"
        st = sampler_types.get(tex, "sampler2D")
        if st == "samplerCube":
            return f"SAMPLE_TEXTURECUBE_LOD({tex}, sampler{tex}, {uv}, {lod})"
        if st == "sampler2DShadow":
            return f"SAMPLE_TEXTURE2D_SHADOW({tex}, sampler_LinearClampCompare, {uv})"
        return f"SAMPLE_TEXTURE2D_LOD({tex}, sampler{tex}, {uv}, {lod})"

    code = rewrite_call(code, "textureLod", repl_texture_lod)

    def repl_texture(args):
        tex, uv = args[0], args[1]
        if tex == "hlslcc_zcmp_MainLightShadowmapTexture":
            return f"SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, {uv})"
        st = sampler_types.get(tex, "sampler2D")
        if st == "samplerCube":
            return f"SAMPLE_TEXTURECUBE({tex}, sampler{tex}, {uv})"
        if st == "sampler2DShadow":
            return f"SAMPLE_TEXTURE2D_SHADOW({tex}, sampler_LinearClampCompare, {uv})"
        if len(args) >= 3:
            return f"SAMPLE_TEXTURE2D_BIAS({tex}, sampler{tex}, {uv}, {args[2]})"
        return f"SAMPLE_TEXTURE2D({tex}, sampler{tex}, {uv})"

    code = rewrite_call(code, "texture", repl_texture)

    # 5. GLSL relational & math functions -> HLSL
    code = rewrite_call(code, "lessThan", lambda a: f"(({a[0]}) < ({a[1]}))")
    code = rewrite_call(code, "lessThanEqual", lambda a: f"(({a[0]}) <= ({a[1]}))")
    code = rewrite_call(code, "greaterThan", lambda a: f"(({a[0]}) > ({a[1]}))")
    code = rewrite_call(code, "greaterThanEqual", lambda a: f"(({a[0]}) >= ({a[1]}))")
    code = rewrite_call(code, "equal", lambda a: f"(({a[0]}) == ({a[1]}))")
    code = rewrite_call(code, "notEqual", lambda a: f"(({a[0]}) != ({a[1]}))")
    code = rewrite_call(code, "mix", lambda a: f"lerp({a[0]}, {a[1]}, {a[2]})")
    code = rewrite_call(code, "mod", lambda a: f"(({a[0]}) - ({a[1]}) * floor(({a[0]}) / ({a[1]})))")
    code = rewrite_call(code, "atan", lambda a: f"atan2({a[0]}, {a[1]})" if len(a) == 2 else f"atan({a[0]})")
    code = re.sub(r"\bfract\s*\(", "frac(", code)
    code = re.sub(r"\binversesqrt\s*\(", "rsqrt(", code)
    code = re.sub(r"\bdFdx\s*\(", "ddx(", code)
    code = re.sub(r"\bdFdy\s*\(", "ddy(", code)
    code = re.sub(r"\broundEven\s*\(", "round(", code)
    code = re.sub(r"\buintBitsToFloat\s*\(", "asfloat(", code)
    code = re.sub(r"\bintBitsToFloat\s*\(", "asfloat(", code)
    code = re.sub(r"\bfloatBitsToUint\s*\(", "asuint(", code)
    code = re.sub(r"\bfloatBitsToInt\s*\(", "asint(", code)

    # 6. Single-argument vector broadcasts: vec3(x) -> ((float3)(x)), ivec4(x) -> ((int4)(x)), etc.
    for gtype, htype in GLSL_TYPE_MAP.items():
        if gtype in ("float", "int", "uint", "bool"):
            continue
        code = rewrite_call(
            code,
            gtype,
            lambda args, ht=htype: f"(({ht})({args[0]}))" if len(args) == 1 else f"{ht}({', '.join(args)})",
        )

    # Scalar C-style casts: float(x) -> ((float)(x)), int(x) -> ((int)(x)), uint(x) -> ((uint)(x)), bool(x) -> ((bool)(x))
    for st in ("float", "int", "uint", "bool"):
        code = rewrite_call(code, st, lambda args, s=st: f"(({s})({args[0]}))")

    # Remaining type keywords in local variable declarations (e.g., `bvec2 hlslcc_orTemp = ...`)
    for gtype, htype in GLSL_TYPE_MAP.items():
        if gtype != htype:
            code = re.sub(rf"\b{gtype}\b", htype, code)

    # 7. Map vertex/fragment I/O variables to struct fields
    if stage == "vertex":
        for inp in input_names:
            code = re.sub(rf"\b{re.escape(inp)}\b", f"input.{inp}", code)
        for outp in output_names:
            code = re.sub(rf"\b{re.escape(outp)}\b", f"output.{outp}", code)
        code = re.sub(r"\bgl_Position\b", "output.positionCS", code)
        code = re.sub(r"\breturn\s*;", "return output;", code)
    else:
        for inp in input_names:
            code = re.sub(rf"\b{re.escape(inp)}\b", f"input.{inp}", code)
        code = re.sub(r"\bSV_Target0\b", "svTarget0", code)
        code = re.sub(r"\breturn\s*;", "return svTarget0;", code)

    return code


def pack_keyword_groups(variants: list[dict]) -> tuple[list[list[str]], list[list[str]]]:
    """Splits pass keywords into (global_groups, local_groups), packing mutually exclusive
    local keywords onto single `#pragma shader_feature_local _ K1 K2 ...` lines."""
    all_kws = sorted({kw for v in variants for kw in v["keywords"]})
    global_kws = [k for k in all_kws if k in GLOBAL_KEYWORDS]
    local_kws = [k for k in all_kws if k not in GLOBAL_KEYWORDS]

    # Build co-occurrence graph for local keywords
    cooccur: dict[str, set[str]] = {k: set() for k in local_kws}
    for v in variants:
        lks = [k for k in v["keywords"] if k not in GLOBAL_KEYWORDS]
        for a in lks:
            for b in lks:
                if a != b:
                    cooccur[a].add(b)

    # Greedy independent-set packing (mutually exclusive keywords share one pragma line)
    local_groups: list[list[str]] = []
    remaining = list(local_kws)
    while remaining:
        group = [remaining.pop(0)]
        i = 0
        while i < len(remaining):
            cand = remaining[i]
            if all(cand not in cooccur[g] for g in group):
                group.append(remaining.pop(i))
            else:
                i += 1
        local_groups.append(group)

    global_groups = [[k] for k in global_kws]
    return global_groups, local_groups


def render_state_lines(p: dict) -> list[str]:
    lines = []
    if p["name"]:
        lines.append(f'            Name "{p["name"]}"')
    if p["tags"]:
        # Preserve original tags (fix LightMode capitalization for URP)
        tag_items = []
        for k, v in p["tags"].items():
            kk = "LightMode" if k.upper() == "LIGHTMODE" else ("Queue" if k.upper() == "QUEUE" else k)
            vv = "ShadowCaster" if vv_upper(v) == "SHADOWCASTER" else v
            tag_items.append(f'"{kk}" = "{vv}"')
        lines.append("            Tags { " + " ".join(tag_items) + " }")

    # Blend
    bp = p.get("blend_props", ["", ""])
    b = p.get("blend", ["One", "Zero", "One", "Zero"])
    if bp[0] and bp[0] != "<noninit>" and bp[1] and bp[1] != "<noninit>":
        lines.append(f"            Blend [{bp[0]}] [{bp[1]}]")
    elif b[0] != "One" or b[1] != "Zero" or b[2] != "One" or b[3] != "Zero":
        if b[0] == b[2] and b[1] == b[3]:
            lines.append(f"            Blend {b[0]} {b[1]}")
        else:
            lines.append(f"            Blend {b[0]} {b[1]}, {b[2]} {b[3]}")

    bop = p.get("blend_op", ["Add", "Add"])
    if bop[0] != "Add" or bop[1] != "Add":
        if bop[0] == bop[1]:
            lines.append(f"            BlendOp {bop[0]}")
        else:
            lines.append(f"            BlendOp {bop[0]}, {bop[1]}")

    # Cull
    cp = p.get("cull_prop", "")
    if cp and cp != "<noninit>":
        lines.append(f"            Cull [{cp}]")
    elif p.get("cull", "Back") != "Back":
        lines.append(f"            Cull {p['cull']}")

    # ZWrite
    zwp = p.get("zwrite_prop", "")
    if zwp and zwp != "<noninit>":
        lines.append(f"            ZWrite [{zwp}]")
    elif p.get("zwrite", "On") != "On":
        lines.append(f"            ZWrite {p['zwrite']}")

    # ZTest
    ztp = p.get("ztest_prop", "")
    zt = p.get("ztest", "LEqual")
    if ztp and ztp != "<noninit>":
        lines.append(f"            ZTest [{ztp}]")
    elif zt != "LEqual":
        lines.append(f"            ZTest {'Off' if zt == 'Disabled' else zt}")

    # ColorMask
    cmp = p.get("color_mask_prop", "")
    cm = p.get("color_mask", 15)
    if cmp and cmp != "<noninit>":
        lines.append(f"            ColorMask [{cmp}]")
    elif cm != 15:
        if cm == 0:
            lines.append("            ColorMask 0")
        else:
            ch = "".join(c for bit, c in ((8, "R"), (4, "G"), (2, "B"), (1, "A")) if cm & bit)
            lines.append(f"            ColorMask {ch or '0'}")

    # Offset
    off = p.get("offset", [0.0, 0.0])
    if off[0] != 0.0 or off[1] != 0.0:
        lines.append(f"            Offset {off[0]:g}, {off[1]:g}")

    if p.get("alpha_to_mask"):
        lines.append("            AlphaToMask On")

    # Stencil
    st = p.get("stencil")
    if st:
        has_stencil = (
            st["ref"] != 0
            or (st["ref_prop"] and st["ref_prop"] != "<noninit>")
            or st["comp"] != "Always"
            or (st["comp_prop"] and st["comp_prop"] != "<noninit>")
            or st["pass"] != "Keep"
            or (st["pass_prop"] and st["pass_prop"] != "<noninit>")
            or st["fail"] != "Keep"
            or st["zfail"] != "Keep"
            or st["read_mask"] != 255
            or st["write_mask"] != 255
            or (st["read_mask_prop"] and st["read_mask_prop"] != "<noninit>")
            or (st["write_mask_prop"] and st["write_mask_prop"] != "<noninit>")
        )
        if has_stencil:
            lines.append("            Stencil")
            lines.append("            {")
            lines.append(f"                Ref [{st['ref_prop']}]" if st["ref_prop"] and st["ref_prop"] != "<noninit>" else f"                Ref {st['ref']}")
            lines.append(f"                ReadMask [{st['read_mask_prop']}]" if st["read_mask_prop"] and st["read_mask_prop"] != "<noninit>" else f"                ReadMask {st['read_mask']}")
            lines.append(f"                WriteMask [{st['write_mask_prop']}]" if st["write_mask_prop"] and st["write_mask_prop"] != "<noninit>" else f"                WriteMask {st['write_mask']}")
            comp_val = "Always" if st["comp"] == "Disabled" else st["comp"]
            lines.append(f"                Comp [{st['comp_prop']}]" if st["comp_prop"] and st["comp_prop"] != "<noninit>" else f"                Comp {comp_val}")
            lines.append(f"                Pass [{st['pass_prop']}]" if st["pass_prop"] and st["pass_prop"] != "<noninit>" else f"                Pass {st['pass']}")
            if st["fail"] != "Keep":
                lines.append(f"                Fail {st['fail']}")
            if st["zfail"] != "Keep":
                lines.append(f"                ZFail {st['zfail']}")
            lines.append("            }")
    return lines


def vv_upper(v: str) -> str:
    return v.upper() if isinstance(v, str) else ""


def generate_pass_hlsl(p: dict, blobs: dict[int, tuple[str, str]]) -> str:
    # Deduplicate variants by exact sorted keyword tuple
    seen_kw = set()
    unique_vars = []
    for v in p["variants"]:
        bi = v["blob_index"]
        if bi not in blobs:
            continue
        kt = tuple(sorted(v["keywords"]))
        if kt in seen_kw:
            continue
        seen_kw.add(kt)
        unique_vars.append({"blob_index": bi, "keywords": list(kt)})

    if not unique_vars:
        return ""

    # Parse every variant's vertex & fragment GLSL
    parsed_vars = []
    all_inputs: dict[str, tuple[str, str]] = {}  # name -> (type, semantic)
    all_varyings: dict[str, tuple[str, bool]] = {}  # name -> (type, is_flat)
    all_samplers: dict[str, str] = {}  # name -> sampler_type
    cb_decls: dict[str, dict[str, tuple[str, str]]] = defaultdict(dict)  # cb -> {name: (type, arr)}
    global_decls: dict[str, tuple[str, str]] = {}
    custom_matrices: set[str] = set()
    needs_vertex_id = False
    needs_instance_id = False
    needs_bitfield = False

    for v in unique_vars:
        vglsl, fglsl = blobs[v["blob_index"]]
        vp = parse_stage(vglsl, "vertex")
        fp = parse_stage(fglsl, "fragment")

        if "gl_VertexID" in vglsl:
            needs_vertex_id = True
        if "gl_InstanceID" in vglsl or "unity_Builtins0Array" in vglsl:
            needs_instance_id = True
        if "int_bitfieldInsert" in vglsl or "int_bitfieldInsert" in fglsl:
            needs_bitfield = True

        for ht, name, _ in vp["inputs"]:
            if name in SEMANTIC_MAP:
                all_inputs[name] = SEMANTIC_MAP[name]
            else:
                all_inputs[name] = (ht, name.replace("in_", ""))

        for ht, name, is_flat in vp["outputs"]:
            if name not in all_varyings or (ht == "float4"):
                all_varyings[name] = (ht, is_flat)
        for ht, name, is_flat in fp["inputs"]:
            if name not in all_varyings or (ht == "float4"):
                all_varyings[name] = (ht, is_flat)

        for st, sname in vp["samplers"] + fp["samplers"]:
            if sname == "hlslcc_zcmp_MainLightShadowmapTexture" or sname in URP_BUILTIN_UNIFORMS:
                continue
            all_samplers[sname] = st

        for cb_name, items in list(vp["cbuffers"].items()) + list(fp["cbuffers"].items()):
            if cb_name in ("UnityPerDraw", "UnityInstancing_PerDraw0"):
                continue
            for ht, uname, arr in items:
                if uname.startswith("hlslcc_mtx4x4"):
                    cname = uname[len("hlslcc_mtx4x4"):]
                    if cname not in URP_BUILTIN_UNIFORMS:
                        custom_matrices.add(cname)
                    continue
                if uname in URP_BUILTIN_UNIFORMS:
                    continue
                cb_decls[cb_name][uname] = (ht, arr)

        for ht, uname, arr in vp["globals"] + fp["globals"]:
            if uname.startswith("hlslcc_mtx4x4"):
                cname = uname[len("hlslcc_mtx4x4"):]
                if cname not in URP_BUILTIN_UNIFORMS:
                    custom_matrices.add(cname)
                continue
            if uname in URP_BUILTIN_UNIFORMS:
                continue
            global_decls[uname] = (ht, arr)

        parsed_vars.append((v, vp, fp))

    # Avoid redeclaring variables that are already in a cbuffer
    in_any_cb = {u for d in cb_decls.values() for u in d} | custom_matrices
    for u in list(global_decls.keys()):
        if u in in_any_cb:
            del global_decls[u]

    global_groups, local_groups = pack_keyword_groups(unique_vars)

    out = []
    out.append("            HLSLPROGRAM")
    out.append("            #pragma target 3.0")
    out.append("            #pragma vertex vert")
    out.append("            #pragma fragment frag")
    if needs_instance_id:
        out.append("            #pragma multi_compile_instancing")
    for grp in global_groups:
        if grp == ["INSTANCING_ON"] and needs_instance_id:
            continue
        out.append("            #pragma multi_compile _ " + " ".join(grp))
    for grp in local_groups:
        out.append("            #pragma shader_feature_local _ " + " ".join(grp))
    out.append("")
    out.append('            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"')
    out.append('            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"')
    out.append("")
    out.append("            inline float4 _col(float4x4 m, int i) { return float4(m[0][i], m[1][i], m[2][i], m[3][i]); }")
    out.append("            inline float2 _texSize(Texture2D t) { uint w, h; t.GetDimensions(w, h); return float2(w, h); }")
    if needs_bitfield:
        out.append("            inline int int_bitfieldInsert(int b, int ins, int off, int bits) { uint m = ((uint)(~(((int)(~0)) << ((uint)(bits)))) << ((uint)(off))); return (int)((((uint)(b)) & ~m) | ((((uint)(ins)) << ((uint)(off))) & m)); }")
    out.append("")

    # Emit UnityPerMaterial CBUFFER for SRP Batcher; emit other custom cbuffers (LDoEBuffer, Props) as globals
    for cb_name in sorted(cb_decls.keys(), key=lambda x: (0 if x == "UnityPerMaterial" else 1, x)):
        items = cb_decls[cb_name]
        if not items:
            continue
        if cb_name == "UnityPerMaterial":
            out.append("            CBUFFER_START(UnityPerMaterial)")
            for uname, (ht, arr) in sorted(items.items()):
                out.append(f"                {ht} {uname}{arr};")
            out.append("            CBUFFER_END")
            out.append("")
        else:
            for uname, (ht, arr) in sorted(items.items()):
                global_decls.setdefault(uname, (ht, arr))

    # Remaining custom matrices and globals
    for cm in sorted(custom_matrices):
        if cm.endswith("Array"):
            out.append(f"            float4x4 {cm}[128];")
        else:
            out.append(f"            float4x4 {cm};")
    for uname, (ht, arr) in sorted(global_decls.items()):
        out.append(f"            {ht} {uname}{arr};")
    if custom_matrices or global_decls:
        out.append("")

    # Samplers / Textures
    for sname, st in sorted(all_samplers.items()):
        if st == "samplerCube":
            out.append(f"            TEXTURECUBE({sname}); SAMPLER(sampler{sname});")
        elif st == "sampler2DShadow":
            out.append(f"            TEXTURE2D_SHADOW({sname});")
        else:
            out.append(f"            TEXTURE2D({sname}); SAMPLER(sampler{sname});")
    if all_samplers:
        out.append("")

    # Attributes struct
    out.append("            struct Attributes")
    out.append("            {")
    if not all_inputs:
        out.append("                float4 in_POSITION0 : POSITION;")
    else:
        for name in sorted(all_inputs.keys()):
            ht, sem = all_inputs[name]
            out.append(f"                {ht} {name} : {sem};")
    if needs_vertex_id:
        out.append("                uint vertexID : SV_VertexID;")
    if needs_instance_id:
        out.append("                UNITY_VERTEX_INPUT_INSTANCE_ID")
    out.append("            };")
    out.append("")

    # Varyings struct
    out.append("            struct Varyings")
    out.append("            {")
    out.append("                float4 positionCS : SV_POSITION;")
    for idx, name in enumerate(sorted(all_varyings.keys())):
        ht, is_flat = all_varyings[name]
        interp = "nointerpolation " if is_flat else ""
        out.append(f"                {interp}{ht} {name} : TEXCOORD{idx};")
    out.append("            };")
    out.append("")

    # Sort variants: most keywords first, default (0 keywords) last
    parsed_vars.sort(key=lambda item: (-len(item[0]["keywords"]), item[0]["keywords"]))

    def emit_variant_branches(stage_name: str):
        # Deduplicate identical translated bodies only if 1 variant; otherwise keep exact #if chain
        for vi, (v, vp, fp) in enumerate(parsed_vars):
            st_data = vp if stage_name == "vertex" else fp
            kws = v["keywords"]
            if len(parsed_vars) > 1:
                if vi == len(parsed_vars) - 1:
                    out.append("            #else")
                else:
                    cond = " && ".join(f"defined({k})" for k in kws) if kws else "1"
                    directive = "#if" if vi == 0 else "#elif"
                    out.append(f"            {directive} {cond}")

            for loc in st_data["locals"]:
                out.append("            " + loc)
            inp_names = {n for _, n, _ in st_data["inputs"]}
            out_names = {n for _, n, _ in st_data["outputs"]}
            local_cm: set[str] = set()
            tbody = translate_body(st_data["body"], stage_name, inp_names, out_names, all_samplers, local_cm)
            for bl in tbody.splitlines():
                if bl.strip():
                    out.append("            " + bl)
        if len(parsed_vars) > 1:
            out.append("            #endif")

    # Vertex shader
    out.append("            Varyings vert(Attributes input)")
    out.append("            {")
    if needs_instance_id:
        out.append("                UNITY_SETUP_INSTANCE_ID(input);")
    out.append("                Varyings output = (Varyings)0;")
    emit_variant_branches("vertex")
    if not out[-1].strip().startswith("return "):
        out.append("                return output;")
    out.append("            }")
    out.append("")

    # Fragment shader
    out.append("            float4 frag(Varyings input) : SV_Target")
    out.append("            {")
    out.append("                float4 svTarget0 = float4(0, 0, 0, 1);")
    emit_variant_branches("fragment")
    if not out[-1].strip().startswith("return "):
        out.append("                return svTarget0;")
    out.append("            }")
    out.append("            ENDHLSL")
    return "\n".join(out)


def convert_shader(meta: dict) -> tuple[bool, str]:
    upath = meta.get("unity_path", "")
    if not upath:
        return False, "no unity_path"
    dst = ROOT / upath
    if not dst.exists():
        return False, f"missing {dst}"

    glsl_path = GLSL_DIR / f"{meta['safe_name']}.glsl"
    if not glsl_path.exists():
        return False, f"missing {glsl_path}"

    props_block = extract_properties_block(dst)
    blobs = parse_glsl_file(glsl_path)

    out = []
    out.append(f"// PORTED_GLSL: decompile/shaders_glsl_all/{meta['safe_name']}.glsl")
    out.append(f'Shader "{meta["name"]}"')
    out.append("{")
    out.append(props_block)

    for ss in meta["subshaders"]:
        ss_tags = dict(ss.get("tags", {}))
        # Ensure URP accepts SubShader if any pass has UniversalForward
        has_urp_pass = any(
            p.get("tags", {}).get("LIGHTMODE", "").lower() in ("universalforward", "universalforwardonly")
            for p in ss["passes"]
        )
        if has_urp_pass and "RenderPipeline" not in ss_tags:
            ss_tags["RenderPipeline"] = "UniversalPipeline"

        pass_lines = []
        for p in ss["passes"]:
            if p.get("type") == 1 and p.get("use_name"):
                pass_lines.append(f'        UsePass "{p["use_name"]}"')
                continue
            if p.get("type") == 2:
                pass_lines.append("        GrabPass { }")
                continue
            hlsl = generate_pass_hlsl(p, blobs)
            if not hlsl:
                continue
            pass_lines.append("        Pass")
            pass_lines.append("        {")
            pass_lines.extend(render_state_lines(p))
            pass_lines.append(hlsl)
            pass_lines.append("        }")

        if not pass_lines:
            continue

        out.append("    SubShader")
        out.append("    {")
        if ss_tags:
            tstr = " ".join(
                f'"{("Queue" if k.upper() == "QUEUE" else k)}" = "{v}"'
                for k, v in ss_tags.items()
            )
            out.append(f"        Tags {{ {tstr} }}")
        out.extend(pass_lines)
        out.append("    }")

    if meta.get("fallback"):
        out.append(f'    Fallback "{meta["fallback"]}"')
    else:
        out.append("    Fallback Off")
    out.append("}")
    out.append("")

    dst.write_text("\n".join(out), encoding="utf-8")
    return True, upath


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--filter", nargs="*", default=[], help="Optional substring filters on shader name")
    ap.add_argument("--all", action="store_true", help="Convert all 151 mapped custom shaders")
    args = ap.parse_args()

    manifest = json.loads((GLSL_DIR / "_manifest.json").read_text())
    targets = [x for x in manifest if x.get("unity_path")]
    if args.filter:
        targets = [x for x in targets if any(f.lower() in x["name"].lower() for f in args.filter)]
    elif not args.all:
        print("Specify --filter <names...> or --all")
        return 1

    ok = 0
    fail = 0
    for meta in targets:
        res, msg = convert_shader(meta)
        if res:
            ok += 1
        else:
            fail += 1
            print(f"[FAIL] {meta['name']}: {msg}")
    print(f"Converted {ok}/{len(targets)} shaders to 1-to-1 URP 6 HLSL (failed={fail})")
    return 0 if fail == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
