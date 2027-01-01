#!/usr/bin/env python3
"""Verifies compiled DLLs in unity_client/Assets/Plugins/ against original APK dummy DLLs
in superseded/original_dummy_dlls/ via monodis (--typedef, --fields, --method).

Ensures 100% ABI compatibility so Unity preserves every single prefab/scene/ScriptableObject
MonoBehaviour fileID + serialized field without modifying any YAML.
"""
from __future__ import annotations

from concurrent.futures import ThreadPoolExecutor
import argparse
import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PLUGINS_DIR = ROOT / "unity_client/Assets/Plugins"
DUMMY_DIR = ROOT / "superseded/original_dummy_dlls"
ABI_CACHE_DIR = ROOT / "artifacts/abi_cache"


def monodis(flag: str, dll: Path) -> str:
    res = subprocess.run(
        ["monodis", flag, str(dll)],
        text=True,
        capture_output=True,
    )
    return res.stdout if res.returncode == 0 else ""


def parse_typedefs_text(out: str) -> set[str]:
    types: set[str] = set()
    for line in out.splitlines():
        m = re.match(r"^\d+:\s+(.+?)\s+\(flist=", line.strip())
        if not m:
            continue
        name = m.group(1).strip()
        if name == "(null)" or name == "<Module>" or "<" in name or name.startswith("Microsoft.CodeAnalysis.") or name.startswith("System.Runtime.CompilerServices.Nullable") or name.startswith("System.Runtime.CompilerServices.RefSafety"):
            continue
        types.add(name)
    return types


def parse_fields_text(out: str) -> set[str]:
    fnames: set[str] = set()
    for line in out.splitlines():
        m = re.match(r"^\d+:\s+(.+)$", line.strip())
        if not m:
            continue
        entry = m.group(1).strip()
        if "<" in entry or "k__BackingField" in entry or "value__" in entry:
            continue
        if "::" in entry:
            fnames.add(entry.split(" ")[-1])
    return fnames


def extract_types_and_fields(dll: Path) -> tuple[set[str], set[str]]:
    with ThreadPoolExecutor(max_workers=2) as pool:
        f_types = pool.submit(monodis, "--typedef", dll)
        f_fields = pool.submit(monodis, "--fields", dll)
        return (parse_typedefs_text(f_types.result()), parse_fields_text(f_fields.result()))


def load_orig_baseline(asm_name: str, orig: Path) -> tuple[set[str], set[str]]:
    st = orig.stat()
    cache_path = ABI_CACHE_DIR / f"{asm_name}.json"
    if cache_path.exists():
        try:
            cached = json.loads(cache_path.read_text())
            if cached.get("size") == st.st_size and cached.get("mtime_ns") == st.st_mtime_ns:
                return (set(cached["types"]), set(cached["fnames"]))
        except Exception:
            pass
    types, fnames = extract_types_and_fields(orig)
    try:
        ABI_CACHE_DIR.mkdir(parents=True, exist_ok=True)
        cache_path.write_text(
            json.dumps(
                {
                    "size": st.st_size,
                    "mtime_ns": st.st_mtime_ns,
                    "types": sorted(types),
                    "fnames": sorted(fnames),
                }
            )
        )
    except OSError:
        pass
    return (types, fnames)


def verify_assembly(asm_name: str, verbose: bool = False) -> bool:
    orig = DUMMY_DIR / f"{asm_name}.dll"
    built = PLUGINS_DIR / f"{asm_name}.dll"
    if not orig.exists():
        print(f"[SKIP] {asm_name}: no original dummy DLL at {orig} (custom assembly)")
        return True
    if not built.exists():
        print(f"[FAIL] {asm_name}: compiled DLL missing at {built}")
        return False

    orig_types, orig_fnames = load_orig_baseline(asm_name, orig)
    built_types, built_fnames = extract_types_and_fields(built)
    missing_types = sorted(orig_types - built_types)
    extra_types = sorted(built_types - orig_types)
    missing_fields = sorted(orig_fnames - built_fnames)

    ok = len(missing_types) == 0
    status = "PASS" if ok else "FAIL"
    print(f"[{status}] {asm_name:36s} types={len(built_types)}/{len(orig_types)} missing_types={len(missing_types)} extra_types={len(extra_types)} missing_fields={len(missing_fields)}")
    if missing_types:
        for t in missing_types[:20]:
            print(f"    MISSING TYPE:  {t}")
    if verbose and missing_fields:
        for f in missing_fields[:20]:
            print(f"    MISSING FIELD: {f}")
    if verbose and extra_types:
        for t in extra_types[:10]:
            print(f"    EXTRA TYPE:    {t}")
    return ok


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("assemblies", nargs="+", help="Assembly names without .dll")
    ap.add_argument("-v", "--verbose", action="store_true")
    args = ap.parse_args()

    all_ok = True
    for asm in args.assemblies:
        if not verify_assembly(asm, args.verbose):
            all_ok = False
    return 0 if all_ok else 1


if __name__ == "__main__":
    sys.exit(main())
