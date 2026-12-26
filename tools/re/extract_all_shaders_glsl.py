#!/usr/bin/env python3
"""Extracts ALL real GLES3 (platform 9) GLSL programs + exact Pass/RenderState/Keyword/Property
metadata for every custom shader in the LDOE 1.55.2 APK into decompile/shaders_glsl_all/.
Uses UnityPy from tools/apk_compiler/.venv.
"""
from __future__ import annotations

import json
import lz4.block
import re
import struct
from pathlib import Path

import UnityPy

ROOT = Path(__file__).resolve().parents[2]
APK_ASSETS = ROOT / "tools/assetripper/temp/4559/82005aa3/assets"
SHADER_BUNDLE = APK_ASSETS / "aa/Android/6e9ac99363ee7498756b422c02c153fa.bundle"
BIN_DATA = APK_ASSETS / "bin/Data"
OUT_DIR = ROOT / "decompile/shaders_glsl_all"
UNITY_SHADERS_ROOT = ROOT / "unity_client/Assets"

UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"

BLEND_MAP = {
    0: "Zero", 1: "One", 2: "DstColor", 3: "SrcColor",
    4: "OneMinusDstColor", 5: "SrcAlpha", 6: "OneMinusSrcColor",
    7: "DstAlpha", 8: "OneMinusDstAlpha", 9: "SrcAlphaSaturate",
    10: "OneMinusSrcAlpha",
}
BLEND_OP_MAP = {0: "Add", 1: "Sub", 2: "RevSub", 3: "Min", 4: "Max"}
STENCIL_COMP_MAP = {0: "Disabled", 1: "Never", 2: "Less", 3: "Equal", 4: "LEqual", 5: "Greater", 6: "NotEqual", 7: "GEqual", 8: "Always"}
STENCIL_OP_MAP = {0: "Keep", 1: "Zero", 2: "Replace", 3: "IncrSat", 4: "DecrSat", 5: "Invert", 6: "IncrWrap", 7: "DecrWrap"}
CULL_MAP = {0: "Off", 1: "Front", 2: "Back"}
ZTEST_MAP = {0: "Disabled", 1: "Never", 2: "Less", 3: "Equal", 4: "LEqual", 5: "Greater", 6: "NotEqual", 7: "GEqual", 8: "Always"}
SKIP_PREFIXES = (
    "Universal Render Pipeline/",
    "Hidden/Universal",
    "Hidden/Core",
    "Hidden/ProBuilder",
    "Hidden/TerrainEngine",
    "Hidden/Shader Graph",
    "Hidden/Blit",
    "Hidden/Internal",
    "Hidden/Video",
    "TextMeshPro/",
    "Sprites/",
    "UI/Default",
    "Legacy Shaders/",
    "Mobile/",
    "Standard",
    "Unlit/",
    "Particles/",
    "Skybox/",
    "Nature/",
    "GUI/",
    "FX/",
    "Autodesk",
)


def is_custom_shader(name: str) -> bool:
    if name.startswith(("LDoE/", "Kefir/", "UI Extensions/", "Custom/", "Preview/")):
        return True
    if "Pixelate" in name or "CombineSpite" in name:
        return True
    if name in ("Hidden/Drunk", "Hidden/MobileAO", "Hidden/ShadowGlobalBlur", "Hidden/CreateWaterDataTexture", "Hidden/SimpleBlitShader", "Hidden/CharacterGenerator"):
        return True
    for p in SKIP_PREFIXES:
        if name.startswith(p):
            return False
    return True


def safe_name(shader_name: str) -> str:
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", shader_name.replace("/", "__")).strip("_")


def parse_platform9_entries(sh) -> dict[int, bytes]:
    plats = list(sh.platforms)
    if 9 not in plats:
        return {}
    idx = plats.index(9)
    blob = bytes(sh.compressedBlob)
    offs = sh.offsets[idx]
    clens = sh.compressedLengths[idx]
    dlens = sh.decompressedLengths[idx]
    if not isinstance(offs, (list, tuple)):
        offs, clens, dlens = [offs], [clens], [dlens]
    segs = [lz4.block.decompress(blob[o:o + c], uncompressed_size=d) for o, c, d in zip(offs, clens, dlens)]
    if not segs or len(segs[0]) < 4:
        return {}
    # Each segment has its own blob table OR segment 0 has (off, len, segIdx) for Unity 6000
    raw0 = segs[0]
    cnt = struct.unpack_from("<I", raw0, 0)[0]
    entries: dict[int, bytes] = {}
    if 4 + cnt * 12 <= len(raw0):
        # Verify 12-byte stride (off, len, segIdx)
        valid12 = True
        for i in range(cnt):
            off, ln, seg_i = struct.unpack_from("<III", raw0, 4 + i * 12)
            if seg_i >= len(segs) or off + ln > len(segs[seg_i]):
                valid12 = False
                break
        if valid12:
            for i in range(cnt):
                off, ln, seg_i = struct.unpack_from("<III", raw0, 4 + i * 12)
                entries[i] = segs[seg_i][off:off + ln]
            return entries
    # Fallback 8-byte stride (off, len)
    if 4 + cnt * 8 <= len(raw0):
        for i in range(cnt):
            off, ln = struct.unpack_from("<II", raw0, 4 + i * 8)
            if off + ln <= len(raw0):
                entries[i] = raw0[off:off + ln]
    return entries


def extract_glsl_from_entry(chunk: bytes) -> str:
    p0 = chunk.find(b"#ifdef VERTEX")
    if p0 < 0:
        p0 = chunk.find(b"#version ")
    if p0 < 0:
        return ""
    # Trim trailing NULs / binary trailer after last #endif
    txt = chunk[p0:].decode("utf-8", errors="ignore")
    last_end = txt.rfind("#endif")
    if last_end >= 0:
        txt = txt[:last_end + len("#endif")]
    return txt.strip()


def build_unity_shader_path_map() -> dict[str, str]:
    m: dict[str, str] = {}
    for p in UNITY_SHADERS_ROOT.rglob("*.shader"):
        head = p.read_text(errors="ignore")[:300]
        mm = re.search(r'Shader\s+"([^"]+)"', head)
        if mm:
            m[mm.group(1)] = str(p.relative_to(ROOT))
    return m


def dump_shader(sh, unity_paths: dict[str, str], out_dir: Path) -> dict | None:
    pf = sh.m_ParsedForm
    name = pf.m_Name
    if not is_custom_shader(name):
        return None
    entries = parse_platform9_entries(sh)
    if not entries:
        return None

    sname = safe_name(name)
    kw_names = list(getattr(pf, "m_KeywordNames", []) or [])
    props = []
    for pr in pf.m_PropInfo.m_Props:
        def_vals = [float(getattr(pr, f"m_DefValue_{i}_", 0.0)) for i in range(4)]
        props.append({
            "name": pr.m_Name,
            "desc": pr.m_Description,
            "type": int(pr.m_Type),
            "def": def_vals,
            "tex": pr.m_DefTexture.m_DefaultName if pr.m_Type == 4 else "",
        })

    subshaders_meta = []
    glsl_blocks = []
    seen_blobs = set()

    for ssi, ss in enumerate(pf.m_SubShaders):
        ss_tags = dict(ss.m_Tags.tags)
        passes_meta = []
        for pi, p in enumerate(ss.m_Passes):
            st = p.m_State
            b0 = st.rtBlend0
            p_tags = dict(st.m_Tags.tags)
            p_info = {
                "index": pi,
                "name": p.m_Name or "",
                "type": int(p.m_Type),
                "use_name": getattr(p, "m_UseName", "") or "",
                "tags": p_tags,
                "cull": CULL_MAP.get(int(st.culling.val), str(st.culling.val)),
                "cull_prop": st.culling.name or "",
                "zwrite": "On" if st.zWrite.val != 0 else "Off",
                "zwrite_prop": st.zWrite.name or "",
                "ztest": ZTEST_MAP.get(int(st.zTest.val), str(st.zTest.val)),
                "ztest_prop": st.zTest.name or "",
                "blend": [
                    BLEND_MAP.get(int(b0.srcBlend.val), str(b0.srcBlend.val)),
                    BLEND_MAP.get(int(b0.destBlend.val), str(b0.destBlend.val)),
                    BLEND_MAP.get(int(b0.srcBlendAlpha.val), str(b0.srcBlendAlpha.val)),
                    BLEND_MAP.get(int(b0.destBlendAlpha.val), str(b0.destBlendAlpha.val)),
                ],
                "blend_props": [b0.srcBlend.name or "", b0.destBlend.name or ""],
                "blend_op": [
                    BLEND_OP_MAP.get(int(b0.blendOp.val), "Add"),
                    BLEND_OP_MAP.get(int(b0.blendOpAlpha.val), "Add"),
                ],
                "color_mask": int(b0.colMask.val),
                "color_mask_prop": b0.colMask.name or "",
                "alpha_to_mask": bool(st.alphaToMask.val != 0),
                "offset": [float(st.offsetFactor.val), float(st.offsetUnits.val)],
                "stencil": {
                    "ref": int(st.stencilRef.val),
                    "ref_prop": st.stencilRef.name or "",
                    "read_mask": int(st.stencilReadMask.val),
                    "read_mask_prop": st.stencilReadMask.name or "",
                    "write_mask": int(st.stencilWriteMask.val),
                    "write_mask_prop": st.stencilWriteMask.name or "",
                    "comp": STENCIL_COMP_MAP.get(int(st.stencilOp.comp.val), "Always"),
                    "comp_prop": st.stencilOp.comp.name or "",
                    "pass": STENCIL_OP_MAP.get(int(st.stencilOp.pass_.val), "Keep"),
                    "pass_prop": st.stencilOp.pass_.name or "",
                    "fail": STENCIL_OP_MAP.get(int(st.stencilOp.fail.val), "Keep"),
                    "zfail": STENCIL_OP_MAP.get(int(st.stencilOp.zFail.val), "Keep"),
                },
                "variants": [],
            }
            # Extract platform-9 (GLES3: m_GpuProgramType == 4) player subprograms
            psp_tiers = getattr(p.progVertex, "m_PlayerSubPrograms", []) or []
            all_psp = []
            for tier in psp_tiers:
                for sp in tier:
                    if int(sp.m_GpuProgramType) == 4:
                        all_psp.append(sp)
            # Deduplicate by blob_index
            for sp in all_psp:
                bi = int(sp.m_BlobIndex)
                kws = [kw_names[k] if k < len(kw_names) else f"KW_{k}" for k in sp.m_KeywordIndices]
                p_info["variants"].append({"blob_index": bi, "keywords": kws})
                if bi in entries and bi not in seen_blobs:
                    glsl = extract_glsl_from_entry(entries[bi])
                    if glsl:
                        seen_blobs.add(bi)
                        glsl_blocks.append((ssi, pi, p.m_Name or f"Pass{pi}", p_tags.get("LIGHTMODE", ""), bi, kws, glsl))
            passes_meta.append(p_info)
        subshaders_meta.append({"index": ssi, "tags": ss_tags, "passes": passes_meta})

    # Fallback: if m_PlayerSubPrograms didn't match, dump all GLSL chunks in entries
    if not glsl_blocks:
        for bi, chunk in sorted(entries.items()):
            glsl = extract_glsl_from_entry(chunk)
            if glsl:
                glsl_blocks.append((0, 0, "Raw", "", bi, [], glsl))

    if not glsl_blocks:
        return None

    meta = {
        "name": name,
        "safe_name": sname,
        "unity_path": unity_paths.get(name, ""),
        "custom_editor": pf.m_CustomEditorName or "",
        "fallback": pf.m_FallbackName or "",
        "properties": props,
        "subshaders": subshaders_meta,
        "variant_count": len(glsl_blocks),
    }
    (out_dir / f"{sname}.json").write_text(json.dumps(meta, indent=2), encoding="utf-8")

    # Write combined GLSL file with clear pass + keyword headers
    out_glsl = []
    for ssi, pi, pname, lm, bi, kws, glsl in glsl_blocks:
        out_glsl.append(f"// ============================================================================")
        out_glsl.append(f"// Shader: {name} | SubShader {ssi} | Pass {pi} ({pname}) | LightMode={lm} | Blob={bi}")
        out_glsl.append(f"// Keywords: {', '.join(kws) if kws else '(default)'}")
        out_glsl.append(f"// ============================================================================")
        out_glsl.append(glsl)
        out_glsl.append("")
    (out_dir / f"{sname}.glsl").write_text("\n".join(out_glsl), encoding="utf-8")
    return meta


def main() -> int:
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    unity_paths = build_unity_shader_path_map()
    dumped: dict[str, dict] = {}

    sources = [SHADER_BUNDLE, BIN_DATA]
    # Also scan any extra bundle listed in bundle_containers.json or shader_map.json if needed
    for src in sources:
        if not src.exists():
            continue
        env = UnityPy.load(str(src))
        for obj in env.objects:
            if obj.type.name != "Shader":
                continue
            try:
                sh = obj.read()
                name = sh.m_ParsedForm.m_Name
                if name in dumped:
                    continue
                res = dump_shader(sh, unity_paths, OUT_DIR)
                if res:
                    dumped[name] = res
            except Exception as e:
                print(f"[WARN] Failed shader in {src.name}: {e}")

    manifest = sorted(dumped.values(), key=lambda x: x["name"])
    (OUT_DIR / "_manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    with_path = sum(1 for x in manifest if x["unity_path"])
    print(f"Extracted {len(manifest)} custom shaders ({with_path} mapped to unity_client/Assets/*.shader) into {OUT_DIR}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
