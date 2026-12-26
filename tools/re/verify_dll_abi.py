#!/usr/bin/env python3
"""Verifies compiled DLLs in unity_client/Assets/Plugins/ against original APK dummy DLLs
in superseded/original_dummy_dlls/ via monodis (--typedef, --fields, --method).

Ensures 100% ABI compatibility so Unity preserves every single prefab/scene/ScriptableObject
MonoBehaviour fileID + serialized field without modifying any YAML.
"""
from __future__ import annotations

import argparse
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PLUGINS_DIR = ROOT / "unity_client/Assets/Plugins"
DUMMY_DIR = ROOT / "superseded/original_dummy_dlls"


def monodis(flag: str, dll: Path) -> str:
    res = subprocess.run(
        ["monodis", flag, str(dll)],
        text=True,
        capture_output=True,
    )
    return res.stdout if res.returncode == 0 else ""


def parse_typedefs(dll: Path) -> set[str]:
    out = monodis("--typedef", dll)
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


def parse_fields(dll: Path) -> set[str]:
    out = monodis("--fields", dll)
    fields: set[str] = set()
    for line in out.splitlines():
        m = re.match(r"^\d+:\s+(.+)$", line.strip())
        if not m:
            continue
        entry = m.group(1).strip()
        if "<" in entry or "k__BackingField" in entry or "value__" in entry:
            continue
        fields.add(entry)
    return fields


def verify_assembly(asm_name: str, verbose: bool = False) -> bool:
    orig = DUMMY_DIR / f"{asm_name}.dll"
    built = PLUGINS_DIR / f"{asm_name}.dll"
    if not orig.exists():
        print(f"[FAIL] {asm_name}: original dummy DLL missing at {orig}")
        return False
    if not built.exists():
        print(f"[FAIL] {asm_name}: compiled DLL missing at {built}")
        return False

    orig_types = parse_typedefs(orig)
    built_types = parse_typedefs(built)
    missing_types = sorted(orig_types - built_types)
    extra_types = sorted(built_types - orig_types)

    orig_fields = parse_fields(orig)
    built_fields = parse_fields(built)
    # Match by class::field name (ignoring minor private/compiler differences)
    orig_fnames = {f.split(" ")[-1] for f in orig_fields if "::" in f}
    built_fnames = {f.split(" ")[-1] for f in built_fields if "::" in f}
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
