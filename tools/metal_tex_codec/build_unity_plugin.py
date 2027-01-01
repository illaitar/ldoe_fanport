#!/usr/bin/env python3
"""Builds BOTH:
  1. unity_client/Assets/Plugins/macOS/libLdoeMetalTex.dylib (macOS ARM64 native Metal plugin)
  2. unity_client/Assets/Plugins/iOS/LdoeMetalTex.mm (static iOS Objective-C++ plugin compiled into Xcode)
  3. artifacts/metal_tex/ldoetex_packer (standalone Apple HW HEIC batch pack encoder CLI)
All embed LdoeGpuTexTranscode.metal directly as a C++ raw string (zero external runtime files).
"""
from __future__ import annotations

import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CODEC_DIR = ROOT / "tools/metal_tex_codec"
METAL_SRC = (CODEC_DIR / "LdoeGpuTexTranscode.metal").read_text(encoding="utf-8")
MM_SRC = (CODEC_DIR / "LdoeMetalTex.mm").read_text(encoding="utf-8")

EMBED_BLOCK = f"""#define LDOE_HAS_EMBEDDED_MSL 1
static const char* kEmbeddedMetalShaderSource = R"LDOE_MSL(
{METAL_SRC}
)LDOE_MSL";"""

embedded_mm = MM_SRC.replace("// EMBEDDED_MSL_PLACEHOLDER", EMBED_BLOCK, 1)

# 1. Write static iOS Objective-C++ plugin (compiled directly by Xcode into UnityFramework!)
ios_dir = ROOT / "unity_client/Assets/Plugins/iOS"
ios_dir.mkdir(parents=True, exist_ok=True)
ios_mm = ios_dir / "LdoeMetalTex.mm"
ios_mm.write_text(embedded_mm, encoding="utf-8")
print(f"[OK] Wrote iOS static plugin: {ios_mm} ({ios_mm.stat().st_size / 1024:.1f} KB)")

# Write explicit platform-gated .meta for iOS .mm (iPhone=1, Editor/Standalone=0)
ios_meta = ios_dir / "LdoeMetalTex.mm.meta"
if not ios_meta.exists():
    ios_meta.write_text("""fileFormatVersion: 2
guid: 4a7e91d3b52c48f19d0e6a1f3b8c2e51
PluginImporter:
  externalObjects: {}
  serializedVersion: 2
  iconMap: {}
  executionOrder: {}
  defineConstraints: []
  isPreloaded: 0
  isOverridable: 0
  isExplicitlyReferenced: 0
  validateReferences: 0
  platformData:
  - first:
      Any: 
    second:
      enabled: 0
      settings: {}
  - first:
      iPhone: iOS
    second:
      enabled: 1
      settings:
        CompileFlags: -fobjc-arc -std=c++17
        FrameworkDependencies: Metal;ImageIO;CoreGraphics;UniformTypeIdentifiers
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""", encoding="utf-8")

# 2. Build macOS ARM64 .dylib plugin
gen_mm = ROOT / "artifacts/metal_tex/LdoeMetalTexPlugin_gen.mm"
gen_mm.parent.mkdir(parents=True, exist_ok=True)
gen_mm.write_text(embedded_mm, encoding="utf-8")

mac_dir = ROOT / "unity_client/Assets/Plugins/macOS"
mac_dir.mkdir(parents=True, exist_ok=True)
out_dylib = mac_dir / "libLdoeMetalTex.dylib"

base_flags = [
    "/usr/bin/clang++",
    "-std=c++17",
    "-O3",
    "-arch", "arm64",
    "-ObjC++",
    "-fobjc-arc",
    "-framework", "Metal",
    "-framework", "ImageIO",
    "-framework", "CoreGraphics",
    "-framework", "Foundation",
    "-framework", "UniformTypeIdentifiers",
]

subprocess.check_call([
    *base_flags,
    "-shared",
    "-fvisibility=default",
    "-install_name", "@loader_path/libLdoeMetalTex.dylib",
    str(gen_mm),
    "-o", str(out_dylib),
])
print(f"[OK] Built macOS plugin: {out_dylib} ({out_dylib.stat().st_size / 1024:.1f} KB)")

# 3. Build standalone CLI packer binary
out_cli = ROOT / "artifacts/metal_tex/ldoetex_packer"
subprocess.check_call([
    *base_flags,
    "-DLDOE_METAL_TEX_CLI",
    str(gen_mm),
    "-o", str(out_cli),
])
print(f"[OK] Built CLI packer: {out_cli} ({out_cli.stat().st_size / 1024:.1f} KB)")
