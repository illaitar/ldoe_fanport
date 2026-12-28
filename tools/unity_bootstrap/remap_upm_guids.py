"""Transitions an AssetRipper Unity 6 ExportedProject from dummy Unity UPM DLLs
to official Unity 6 UPM packages while deterministically remapping EVERY m_Script
GUID (fileID + dummy_dll_guid -> fileID: 11500000 + real UPM .cs.meta GUID)
across all .unity, .prefab, .asset, .controller, and .mat files.

Usage:
  Phase 1 (before first Unity resolve):
    python3 tools/unity_bootstrap/remap_upm_guids.py --phase 1
  Phase 2 (after Unity resolves Library/PackageCache, or pointing at Unity.app):
    python3 tools/unity_bootstrap/remap_upm_guids.py --phase 2 \
      --unity-app /Users/nik/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app
"""
from __future__ import annotations

import argparse
import concurrent.futures
import json
import os
import re
import shutil
import struct
from pathlib import Path

PROJECT_DIR = Path("unity_client")
ASSETS_DIR = PROJECT_DIR / "Assets"
PLUGINS_DIR = ASSETS_DIR / "Plugins"
BACKUP_DLL_DIR = Path("superseded/unity_upm_dummy_dlls")
DUMMY_MAP_JSON = Path("tools/unity_bootstrap/dummy_dll_guids.json")

# Official Unity 6 (6000.3.x) UPM packages to enable in Packages/manifest.json
UPM_PACKAGES = {
    "com.unity.render-pipelines.universal": "17.3.0",
    "com.unity.ugui": "2.0.0",
    "com.unity.inputsystem": "1.14.0",
    "com.unity.ai.navigation": "2.0.9",
    "com.unity.splines": "2.8.1",
    "com.unity.probuilder": "6.0.6",
    "com.unity.addressables": "2.7.2",
    "com.unity.nuget.newtonsoft-json": "3.2.1",
    "com.unity.test-framework": "1.5.1",
}

# Dummy DLLs in Assets/Plugins/ that belong to Unity UPM packages (must be moved out
# so they don't collide with official UPM packages)
CONFLICTING_UPM_DLLS = [
    "UnityEngine.UI.dll",
    "Unity.TextMeshPro.dll",
    "Unity.RenderPipelines.Universal.Runtime.dll",
    "Unity.RenderPipelines.Core.Runtime.dll",
    "Unity.RenderPipelines.Core.Runtime.Shared.dll",
    "Unity.RenderPipelines.GPUDriven.Runtime.dll",
    "Unity.RenderPipeline.Universal.ShaderLibrary.dll",
    "Unity.UnifiedRayTracing.Runtime.dll",
    "Unity.InputSystem.dll",
    "Unity.InputSystem.ForUI.dll",
    "Unity.AI.Navigation.dll",
    "Unity.Splines.dll",
    "Unity.ProBuilder.dll",
    "Unity.Addressables.dll",
    "Unity.ResourceManager.dll",
    "Unity.Collections.dll",
    "Unity.Burst.dll",
    "Unity.Burst.Unsafe.dll",
    "Unity.Mathematics.dll",
    "Newtonsoft.Json.dll",
    "Unity.InternalAPIEngineBridge.004.dll",
    "Unity.MemoryProfiler.dll",
    "UnityEngine.AdaptivePerformanceModule.dll",
    "UnityEngine.UnityConsentModule.dll",
    "__Generated.dll",
]


def md4_hash(msg: bytes) -> bytes:
    def lrot(x: int, n: int) -> int:
        return ((x << n) | (x >> (32 - n))) & 0xFFFFFFFF

    ml = len(msg) * 8
    msg += b"\x80"
    while (len(msg) % 64) != 56:
        msg += b"\x00"
    msg += struct.pack("<Q", ml)
    A, B, C, D = 0x67452301, 0xEFCDAB89, 0x98BADCFE, 0x10325476
    for i in range(0, len(msg), 64):
        X = struct.unpack("<16I", msg[i : i + 64])
        a, b, c, d = A, B, C, D
        for k in range(16):
            s = [3, 7, 11, 19][k % 4]
            if k % 4 == 0:
                a = lrot((a + ((b & c) | (~b & d)) + X[k]) & 0xFFFFFFFF, s)
            elif k % 4 == 1:
                d = lrot((d + ((a & b) | (~a & c)) + X[k]) & 0xFFFFFFFF, s)
            elif k % 4 == 2:
                c = lrot((c + ((d & a) | (~d & b)) + X[k]) & 0xFFFFFFFF, s)
            else:
                b = lrot((b + ((c & d) | (~c & a)) + X[k]) & 0xFFFFFFFF, s)
        for k in range(16):
            idx = (k % 4) * 4 + (k // 4)
            s = [3, 5, 9, 13][k % 4]
            if k % 4 == 0:
                a = lrot((a + ((b & c) | (b & d) | (c & d)) + X[idx] + 0x5A827999) & 0xFFFFFFFF, s)
            elif k % 4 == 1:
                d = lrot((d + ((a & b) | (a & c) | (b & c)) + X[idx] + 0x5A827999) & 0xFFFFFFFF, s)
            elif k % 4 == 2:
                c = lrot((c + ((d & a) | (d & b) | (a & b)) + X[idx] + 0x5A827999) & 0xFFFFFFFF, s)
            else:
                b = lrot((b + ((c & d) | (c & a) | (d & a)) + X[idx] + 0x5A827999) & 0xFFFFFFFF, s)
        order = [0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15]
        for k in range(16):
            idx = order[k]
            s = [3, 9, 11, 15][k % 4]
            if k % 4 == 0:
                a = lrot((a + (b ^ c ^ d) + X[idx] + 0x6ED9EBA1) & 0xFFFFFFFF, s)
            elif k % 4 == 1:
                d = lrot((d + (a ^ b ^ c) + X[idx] + 0x6ED9EBA1) & 0xFFFFFFFF, s)
            elif k % 4 == 2:
                c = lrot((c + (d ^ a ^ b) + X[idx] + 0x6ED9EBA1) & 0xFFFFFFFF, s)
            else:
                b = lrot((b + (c ^ d ^ a) + X[idx] + 0x6ED9EBA1) & 0xFFFFFFFF, s)
        A = (A + a) & 0xFFFFFFFF
        B = (B + b) & 0xFFFFFFFF
        C = (C + c) & 0xFFFFFFFF
        D = (D + d) & 0xFFFFFFFF
    return struct.pack("<4I", A, B, C, D)


def unity_dll_fileid(namespace: str, type_name: str) -> int:
    digest = md4_hash(b"s\x00\x00\x00" + namespace.encode("utf-8") + type_name.encode("utf-8"))
    return struct.unpack("<i", digest[:4])[0]


def run_phase1(unity_app: Path | None) -> None:
    """Record dummy DLL GUIDs, move conflicting Unity UPM DLLs to superseded/, update manifest.json."""
    BACKUP_DLL_DIR.mkdir(parents=True, exist_ok=True)
    recorded: dict[str, str] = {}
    if DUMMY_MAP_JSON.exists():
        recorded = json.loads(DUMMY_MAP_JSON.read_text(encoding="utf-8"))

    moved = 0
    for dll in CONFLICTING_UPM_DLLS:
        src = PLUGINS_DIR / dll
        src_meta = PLUGINS_DIR / (dll + ".meta")
        if src_meta.exists():
            m = re.search(r"guid:\s*([0-9a-f]{32})", src_meta.read_text(errors="ignore"))
            if m:
                recorded[dll] = m.group(1)
        if src.exists():
            shutil.move(str(src), str(BACKUP_DLL_DIR / dll))
            moved += 1
        if src_meta.exists():
            shutil.move(str(src_meta), str(BACKUP_DLL_DIR / (dll + ".meta")))

    DUMMY_MAP_JSON.parent.mkdir(parents=True, exist_ok=True)
    DUMMY_MAP_JSON.write_text(json.dumps(recorded, indent=2, sort_keys=True), encoding="utf-8")

    # Update Packages/manifest.json (discover exact bundled UPM versions if Unity.app is available)
    pkg_versions = dict(UPM_PACKAGES)
    if unity_app and unity_app.exists():
        # Check built-in package manifest versions inside Unity.app
        pm_dir = unity_app / "Contents/Resources/PackageManager/Editor/manifest.json"
        if pm_dir.exists():
            try:
                builtin = json.loads(pm_dir.read_text(encoding="utf-8")).get("packages", {})
                for pkg_name in list(pkg_versions.keys()):
                    if pkg_name in builtin and isinstance(builtin[pkg_name], dict) and "version" in builtin[pkg_name]:
                        pkg_versions[pkg_name] = builtin[pkg_name]["version"]
            except Exception as e:
                print(f"[WARN] could not read Unity built-in manifest: {e}")

    mf_path = PROJECT_DIR / "Packages/manifest.json"
    mf = json.loads(mf_path.read_text(encoding="utf-8"))
    deps = mf.setdefault("dependencies", {})
    for k, v in pkg_versions.items():
        deps[k] = v
    mf_path.write_text(json.dumps(mf, indent=2) + "\n", encoding="utf-8")
    print(f"Phase 1 DONE: moved {moved} conflicting UPM dummy DLLs -> {BACKUP_DLL_DIR}")
    print(f"Recorded {len(recorded)} dummy DLL GUIDs -> {DUMMY_MAP_JSON}")
    print(f"Updated {mf_path} with {len(pkg_versions)} Unity 6 UPM packages.")


def index_upm_scripts(search_roots: list[Path]) -> tuple[dict[tuple[str, str], str], dict[str, str]]:
    """Scans official UPM package folders for .cs + .cs.meta and .shader + .shader.meta.
    Returns:
      - script_map: (namespace, type_name) -> .cs.meta guid
      - shader_map: shader_name -> .shader.meta guid
    """
    script_map: dict[tuple[str, str], str] = {}
    shader_map: dict[str, str] = {}

    ns_re = re.compile(r"\bnamespace\s+([A-Za-z0-9_.]+)")
    type_re = re.compile(r"\b(?:public|internal)\s+(?:abstract\s+|sealed\s+|partial\s+)*(?:class|struct)\s+([A-Za-z0-9_]+)")
    guid_re = re.compile(r"guid:\s*([0-9a-f]{32})")
    sh_re = re.compile(r'Shader\s+"([^"]+)"')

    for root in search_roots:
        if not root.exists():
            continue
        for meta in root.rglob("*.cs.meta"):
            cs = meta.with_suffix("")
            if not cs.exists():
                continue
            gm = guid_re.search(meta.read_text(errors="ignore")[:300])
            if not gm:
                continue
            guid = gm.group(1)
            code = cs.read_text(errors="ignore")
            ns_m = ns_re.search(code)
            ns = ns_m.group(1) if ns_m else ""
            # Match filename class first, plus all top-level classes in file
            stem = cs.stem
            script_map.setdefault((ns, stem), guid)
            for tm in type_re.finditer(code):
                script_map.setdefault((ns, tm.group(1)), guid)

        for meta in root.rglob("*.shader.meta"):
            sf = meta.with_suffix("")
            if not sf.exists():
                continue
            gm = guid_re.search(meta.read_text(errors="ignore")[:300])
            if not gm:
                continue
            sm = sh_re.search(sf.read_text(errors="ignore")[:400])
            if sm:
                shader_map[sm.group(1)] = gm.group(1)

    return script_map, shader_map


def _remap_worker(args: tuple[list[str], dict[tuple[str, str], str], dict[str, str]]) -> tuple[int, int]:
    paths, pair_map, shader_guid_map = args
    rx_script = re.compile(r"\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32}),\s*type:\s*3\}")
    rx_shader = re.compile(r"\{fileID:\s*4800000,\s*guid:\s*([0-9a-f]{32}),\s*type:\s*3\}")
    files_changed = 0
    refs_changed = 0

    for ps in paths:
        p = Path(ps)
        try:
            txt = p.read_text(encoding="utf-8", errors="ignore")
        except Exception:
            continue
        changed = 0

        def repl_script(m: re.Match[str]) -> str:
            nonlocal changed
            key = (m.group(1), m.group(2))
            new_guid = pair_map.get(key)
            if new_guid is not None:
                changed += 1
                return f"{{fileID: 11500000, guid: {new_guid}, type: 3}}"
            return m.group(0)

        new_txt = rx_script.sub(repl_script, txt)
        if shader_guid_map and p.suffix == ".mat":
            def repl_shader(m: re.Match[str]) -> str:
                nonlocal changed
                ng = shader_guid_map.get(m.group(1))
                if ng is not None:
                    changed += 1
                    return f"{{fileID: 4800000, guid: {ng}, type: 3}}"
                return m.group(0)
            new_txt = rx_shader.sub(repl_shader, new_txt)

        if changed > 0:
            p.write_text(new_txt, encoding="utf-8")
            files_changed += 1
            refs_changed += changed
    return files_changed, refs_changed


def run_phase2(unity_app: Path | None, extra_pkg_cache: Path | None = None) -> None:
    if not DUMMY_MAP_JSON.exists():
        raise SystemExit("Run --phase 1 first!")
    dummy_guids: dict[str, str] = json.loads(DUMMY_MAP_JSON.read_text(encoding="utf-8"))

    search_roots = [PROJECT_DIR / "Library/PackageCache"]
    if extra_pkg_cache and extra_pkg_cache.exists():
        search_roots.append(extra_pkg_cache)
    if unity_app and unity_app.exists():
        search_roots.append(unity_app / "Contents/Resources/PackageManager/BuiltInPackages")
        search_roots.append(unity_app / "Contents/Resources/PackageManager/ProjectTemplates")

    script_map, upm_shaders = index_upm_scripts(search_roots)
    print(f"Indexed {len(script_map)} official UPM C# types and {len(upm_shaders)} UPM shaders.")

    # Build (str(fileID), dummy_dll_guid) -> real_upm_cs_guid lookup table!
    pair_map: dict[tuple[str, str], str] = {}
    all_dummy_guid_set = set(dummy_guids.values())
    for (ns, tname), real_guid in script_map.items():
        fid = str(unity_dll_fileid(ns, tname))
        for dguid in all_dummy_guid_set:
            pair_map[(fid, dguid)] = real_guid

    # Map dummy TMP shaders in Assets/ -> official com.unity.ugui TMP shaders!
    shader_guid_map: dict[str, str] = {}
    for smeta in ASSETS_DIR.rglob("*.shader.meta"):
        sf = smeta.with_suffix("")
        if not sf.exists():
            continue
        m_sh = re.search(r'Shader\s+"([^"]+)"', sf.read_text(errors="ignore")[:400])
        m_g = re.search(r"guid:\s*([0-9a-f]{32})", smeta.read_text(errors="ignore")[:300])
        if m_sh and m_g:
            sname = m_sh.group(1)
            if sname in upm_shaders:
                shader_guid_map[m_g.group(1)] = upm_shaders[sname]

    print(f"Built {len(pair_map)} (fileID, dummy_guid) script pairs + {len(shader_guid_map)} TMP/UPM shader remaps.")

    # Collect all YAML Unity asset files
    exts = {".unity", ".prefab", ".asset", ".controller", ".overrideController", ".mat"}
    targets = [str(p) for p in ASSETS_DIR.rglob("*") if p.is_file() and p.suffix in exts]
    print(f"Scanning {len(targets)} Unity YAML files across {os.cpu_count() or 4} cores...")

    workers = max(2, min(10, os.cpu_count() or 4))
    chunk = (len(targets) + workers - 1) // workers
    batches = [(targets[i : i + chunk], pair_map, shader_guid_map) for i in range(0, len(targets), chunk)]

    tot_files = 0
    tot_refs = 0
    with concurrent.futures.ProcessPoolExecutor(max_workers=workers) as ex:
        for fc, rc in ex.map(_remap_worker, batches):
            tot_files += fc
            tot_refs += rc

    print(f"Phase 2 DONE: remapped {tot_refs} UPM script/shader references across {tot_files} files!")


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--phase", type=int, choices=[1, 2], required=True)
    ap.add_argument("--unity-app", type=Path, default=None)
    ap.add_argument("--pkg-cache", type=Path, default=None)
    args = ap.parse_args()
    if args.phase == 1:
        run_phase1(args.unity_app)
    else:
        run_phase2(args.unity_app, args.pkg_cache)


if __name__ == "__main__":
    main()
