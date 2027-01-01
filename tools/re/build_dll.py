#!/usr/bin/env python3
"""Generates (if missing) a clean netstandard2.1 .csproj in src/<Asm>/ referencing exact
Unity 6 managed modules, UPM ScriptAssemblies, and Assets/Plugins dependencies from
decompile/re_index/dll_dep_graph.json, runs `dotnet build -c Release`, installs
<Asm>.dll (+ .pdb) into unity_client/Assets/Plugins/ preserving the original .meta GUID,
and verifies 100% type/field ABI parity against superseded/original_dummy_dlls/<Asm>.dll.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SRC_DIR = ROOT / "src"
PLUGINS_DIR = ROOT / "unity_client/Assets/Plugins"
SCRIPT_ASM_DIR = ROOT / "unity_client/Library/ScriptAssemblies"
PACKAGE_CACHE_DIR = ROOT / "unity_client/Library/PackageCache"
DEP_GRAPH_PATH = ROOT / "decompile/re_index/dll_dep_graph.json"
DEFAULT_UNITY_VERSION = "6000.3.29f1"


def find_unity_editor_app() -> Path:
    env_dir = os.environ.get("UNITY_EDITOR_DIR")
    if env_dir:
        p = Path(env_dir)
        if p.exists():
            return p
    version = os.environ.get("UNITY_VERSION", DEFAULT_UNITY_VERSION)
    candidates = [
        Path.home() / "Applications/Unity/Hub/Editor" / version / "Unity.app",
        Path("/Applications/Unity/Hub/Editor") / version / "Unity.app",
    ]
    for c in candidates:
        if c.exists():
            return c
    for hub in (Path.home() / "Applications/Unity/Hub/Editor", Path("/Applications/Unity/Hub/Editor")):
        if hub.exists():
            versions = sorted(hub.iterdir(), reverse=True)
            for v in versions:
                app = v / "Unity.app"
                if app.exists():
                    return app
    return candidates[0]


UNITY_EDITOR_APP = find_unity_editor_app()
UNITY_MANAGED_DIR = UNITY_EDITOR_APP / "Contents/Resources/Scripting/Managed/UnityEngine"

SKIP_REFS = {
    "mscorlib",
    "netstandard",
    "System",
    "System.Core",
    "System.Xml",
    "System.Xml.Linq",
    "System.Numerics",
    "System.Runtime.Serialization",
    "System.Data",
    "System.Drawing",
    "System.IO.Compression",
    "System.Net.Http",
}


def resolve_ref_path(ref_name: str) -> str | None:
    if ref_name in SKIP_REFS:
        return None
    if ref_name == "Newtonsoft.Json":
        return "$(NewtonsoftJsonDll)"
    if (UNITY_MANAGED_DIR / f"{ref_name}.dll").exists():
        return f"$(UnityManagedDir)/{ref_name}.dll"
    if (SCRIPT_ASM_DIR / f"{ref_name}.dll").exists():
        return f"$(UnityScriptAsmDir)/{ref_name}.dll"
    if (PLUGINS_DIR / f"{ref_name}.dll").exists():
        return f"$(UnityPluginsDir)/{ref_name}.dll"
    if PACKAGE_CACHE_DIR.exists():
        for p in PACKAGE_CACHE_DIR.rglob(f"{ref_name}.dll"):
            rel = p.relative_to(PACKAGE_CACHE_DIR)
            return f"$(UnityPackageCacheDir)/{rel.as_posix()}"
    return None


def ensure_csproj(asm_name: str, extra_refs: list[str], force: bool = False) -> Path:
    asm_dir = SRC_DIR / asm_name
    asm_dir.mkdir(parents=True, exist_ok=True)
    csproj = asm_dir / f"{asm_name}.csproj"
    if csproj.exists() and not force:
        return csproj

    dep_graph = json.loads(DEP_GRAPH_PATH.read_text())
    raw_refs = list(dep_graph["all_refs"].get(asm_name, []))
    for r in extra_refs:
        if r not in raw_refs:
            raw_refs.append(r)

    ref_lines = []
    seen = set()
    for r in raw_refs:
        if r == asm_name or r in seen:
            continue
        hp = resolve_ref_path(r)
        if hp:
            seen.add(r)
            ref_lines.append(f'    <Reference Include="{r}"><HintPath>{hp}</HintPath><Private>false</Private></Reference>')

    refs_xml = ""
    if ref_lines:
        refs_xml = "\n  <ItemGroup>\n" + "\n".join(ref_lines) + "\n  </ItemGroup>\n"

    content = f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <AssemblyName>{asm_name}</AssemblyName>
    <RootNamespace>{asm_name}</RootNamespace>
  </PropertyGroup>{refs_xml}</Project>
"""
    csproj.write_text(content)
    return csproj


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def copy_if_changed(src: Path, dst: Path) -> bool:
    if dst.exists() and dst.stat().st_size == src.stat().st_size and sha256_file(src) == sha256_file(dst):
        return False
    shutil.copy2(src, dst)
    return True


def build_and_install(asm_name: str, extra_refs: list[str], regen: bool, skip_abi: bool, fast: bool = False) -> bool:
    csproj = ensure_csproj(asm_name, extra_refs, force=regen)
    print(f"=== Building {asm_name} ===")
    assets_json = SRC_DIR / asm_name / "obj/project.assets.json"
    cmd = [
        "dotnet",
        "build",
        str(csproj),
        "-c",
        "Release",
        "--nologo",
        "-v",
        "minimal",
        "-m",
        "-p:UseSharedCompilation=true",
    ]
    if assets_json.exists() and not regen:
        cmd.append("--no-restore")
    if fast:
        cmd.append("-p:Optimize=false")

    res = subprocess.run(cmd, cwd=str(ROOT))
    if res.returncode != 0:
        print(f"[BUILD FAILED] {asm_name}")
        return False

    out_dir = SRC_DIR / asm_name / "bin/Release/netstandard2.1"
    built_dll = out_dir / f"{asm_name}.dll"
    built_pdb = out_dir / f"{asm_name}.pdb"
    if not built_dll.exists():
        print(f"[ERROR] Missing output DLL: {built_dll}")
        return False

    target_dir = PLUGINS_DIR / "Harmony" if asm_name == "LdoeHarmony" else PLUGINS_DIR
    target_dir.mkdir(parents=True, exist_ok=True)
    dll_changed = copy_if_changed(built_dll, target_dir / f"{asm_name}.dll")
    if built_pdb.exists():
        copy_if_changed(built_pdb, target_dir / f"{asm_name}.pdb")
    else:
        print(f"[WARN] Missing output PDB: {built_pdb}")
    if not dll_changed:
        print(f"[UP-TO-DATE] {asm_name}.dll unchanged (skipped copy to avoid Unity reimport)")

    if not skip_abi:
        abi = subprocess.run(
            [sys.executable, str(ROOT / "tools/re/verify_dll_abi.py"), "-v", asm_name],
            cwd=str(ROOT),
        )
        if abi.returncode != 0:
            print(f"[ABI FAILED] {asm_name} — check missing types above!")
            return False
    return True


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("assemblies", nargs="+")
    ap.add_argument("--extra-ref", action="append", default=[])
    ap.add_argument("--regen-csproj", action="store_true")
    ap.add_argument("--skip-abi", action="store_true")
    ap.add_argument("--fast", action="store_true", help="Disable Roslyn Optimize for faster dev builds")
    args = ap.parse_args()

    ok = True
    for asm in args.assemblies:
        if not build_and_install(asm, args.extra_ref, args.regen_csproj, args.skip_abi, fast=args.fast):
            ok = False
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
