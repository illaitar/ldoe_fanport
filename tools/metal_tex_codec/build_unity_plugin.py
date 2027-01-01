#!/usr/bin/env python3
"""Builds the self-contained native Apple Silicon Metal plugin libLdoeMetalTex.dylib
with embedded LdoeGpuTexTranscode.metal shader source (zero external runtime files).
"""
from __future__ import annotations

import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CODEC_DIR = ROOT / "tools/metal_tex_codec"
METAL_SRC = (CODEC_DIR / "LdoeGpuTexTranscode.metal").read_text(encoding="utf-8")
MM_SRC = (CODEC_DIR / "LdoeMetalTex.mm").read_text(encoding="utf-8")

# Inject embedded shader fallback when metalSourcePath is null or empty
EMBED_HEADER = f"""
static const char* kEmbeddedMetalShaderSource = R"LDOE_MSL(
{METAL_SRC}
)LDOE_MSL";
"""

patched = MM_SRC.replace(
    "static MetalTexContext g_ctx;",
    EMBED_HEADER + "\nstatic MetalTexContext g_ctx;",
    1,
).replace(
    """    NSError* err = nil;
    NSString* src = [NSString stringWithContentsOfFile:[NSString stringWithUTF8String:metalSourcePath]
                                              encoding:NSUTF8StringEncoding
                                                 error:&err];""",
    """    NSError* err = nil;
    NSString* src = nil;
    if (metalSourcePath && metalSourcePath[0] != '\\0') {
        src = [NSString stringWithContentsOfFile:[NSString stringWithUTF8String:metalSourcePath]
                                        encoding:NSUTF8StringEncoding
                                           error:&err];
    }
    if (!src) {
        src = [NSString stringWithUTF8String:kEmbeddedMetalShaderSource];
    }""",
    1,
)

gen_mm = ROOT / "artifacts/metal_tex/LdoeMetalTexPlugin_gen.mm"
gen_mm.parent.mkdir(parents=True, exist_ok=True)
gen_mm.write_text(patched, encoding="utf-8")

out_dir = ROOT / "unity_client/Assets/Plugins/macOS"
out_dir.mkdir(parents=True, exist_ok=True)
out_dylib = out_dir / "libLdoeMetalTex.dylib"

cmd = [
    "/usr/bin/clang++",
    "-std=c++17",
    "-O3",
    "-arch", "arm64",
    "-ObjC++",
    "-fobjc-arc",
    "-shared",
    "-fvisibility=default",
    "-install_name", "@loader_path/libLdoeMetalTex.dylib",
    str(gen_mm),
    "-o", str(out_dylib),
    "-framework", "Metal",
    "-framework", "ImageIO",
    "-framework", "CoreGraphics",
    "-framework", "Foundation",
    "-framework", "UniformTypeIdentifiers",
]
subprocess.check_call(cmd)
print(f"[OK] Built {out_dylib} ({out_dylib.stat().st_size / 1024:.1f} KB)")
