#!/usr/bin/env python3
"""
Headless Ghidra IL2CPP Class & Subsystem Decompiler for LDOE (1.55.2).

Usage examples:
  python3 tools/re/decompile_classes.py --subsystem wave1_lighting \
      --match 'SunLightSystem$' 'SunLightSystemData$' 'FixedSunLightSystemData$' 'SunLightSystemDayTime'

  python3 tools/re/decompile_classes.py --subsystem wave1_camera \
      --path-prefix 'Client/Assets/Core/Game/Battle/Location/SunLight'

  python3 tools/re/decompile_classes.py --list-only --path-prefix 'Client/Assets/Core/Game/GlobalMap'
"""

import argparse
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path("/Users/nik/Desktop/AI-Projects/ldoe")
CLASSES_INDEX = ROOT / "decompile/re_index/classes_index.json"
DATA_STRINGS = ROOT / "decompile/re_index/data_strings.tsv"
GHIDRA_PROJ_DIR = ROOT / "decompile/ghidra_proj"
GHIDRA_PROJ_NAME = "ldoe_il2cpp"
GHIDRA_SCRIPTS = ROOT / "tools/re/ghidra_scripts"
OUT_ROOT = ROOT / "decompile/ghidra_out"
SEG02_VMA_DELTA = 0x4000


def find_analyze_headless() -> str:
    candidates = [
        "/opt/homebrew/opt/ghidra/libexec/support/analyzeHeadless",
        "/opt/homebrew/Cellar/ghidra/12.2/libexec/support/analyzeHeadless",
        str(ROOT / "decompile/tools/ghidra/support/analyzeHeadless"),
    ]
    for c in candidates:
        if os.path.isfile(c) and os.access(c, os.X_OK):
            return c
    # Fallback search in /opt/homebrew
    for p in Path("/opt/homebrew").rglob("analyzeHeadless"):
        if p.is_file() and os.access(p, os.X_OK):
            return str(p)
    raise FileNotFoundError("analyzeHeadless not found. Ensure ghidra is installed.")


def load_string_map():
    label_to_raw = {}
    if DATA_STRINGS.exists():
        with open(DATA_STRINGS, "r", encoding="utf-8") as f:
            for line in f:
                p = line.rstrip("\n").split("\t", 3)
                if len(p) == 4:
                    label_to_raw[p[2]] = p[3]
                    label_to_raw["GOT_" + p[2]] = p[3]
    return label_to_raw


def parse_class_fields_from_cs(cs_rel_path: str):
    """Read exact C# file in DiffableCs to get clean per-class field offsets (excluding nested struct collisions) and base class."""
    cs_path = ROOT / "decompile/cs_rva/DiffableCs" / cs_rel_path
    if not cs_path.exists():
        return "", {}, {}
    text = cs_path.read_text(encoding="utf-8", errors="ignore")
    base_cls = ""
    m_cls = re.search(r'\b(?:class|struct)\s+([A-Za-z0-9_<>`]+)\s*:\s*([A-Za-z0-9_.,<> ]+)', text)
    if m_cls:
        base_cls = m_cls.group(2).strip()

    # Parse top-level class depth (depth == 1 inside class braces)
    inst_fields = {}
    static_fields = {}
    depth = 0
    in_type = False
    pending_field_offset = None
    for line in text.splitlines():
        s = line.strip()
        if not in_type:
            if re.search(r'\b(class|struct)\b', s):
                in_type = True
                depth += s.count("{") - s.count("}")
            continue
        if depth == 1:
            m_fo = re.search(r'\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]', s)
            if m_fo:
                pending_field_offset = int(m_fo.group(1), 16)
            elif " //Field offset: " in s and ";" in s:
                m_c = re.search(r'//Field offset:\s*(0x[0-9A-Fa-f]+)', s)
                decl = s.split("//Field offset:")[0].strip()
                off = int(m_c.group(1), 16) if m_c else pending_field_offset
                if off is not None:
                    if " static " in (" " + decl + " ") or " const " in (" " + decl + " "):
                        static_fields[off] = decl
                    else:
                        inst_fields[off] = decl
                pending_field_offset = None
        depth += s.count("{") - s.count("}")
        if depth <= 0:
            break
    return base_cls, inst_fields, static_fields


def annotate_c_code(c_code: str, inst_fields: dict, str_map: dict) -> str:
    if not c_code:
        return c_code

    # 1. Annotate STR_* and GOT_STR_* references with full string literals
    def repl_str(m):
        tok = m.group(0)
        raw = str_map.get(tok)
        if raw is not None:
            short = raw if len(raw) <= 80 else raw[:77] + "..."
            return f'{tok} /* "{short}" */'
        return tok

    c_code = re.sub(r'\b(?:GOT_)?STR_\d+_[A-Za-z0-9_]+\b', repl_str, c_code)

    # 2. Annotate param_1 + 0xNN field accesses when offset is in inst_fields
    if inst_fields:
        def repl_field(m):
            prefix = m.group(1)
            hex_off = m.group(2)
            off = int(hex_off, 16)
            decl = inst_fields.get(off)
            if decl:
                # Extract short name from decl (last token before ;)
                fname = decl.rstrip(";").split()[-1]
                return f"{prefix}{hex_off} /* this->{fname} */"
            return m.group(0)

        c_code = re.sub(r'(\bparam_1\s*\+\s*)(0x[0-9a-fA-F]+)\b', repl_field, c_code)

    return c_code


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--subsystem", required=True, help="Output folder under decompile/ghidra_out/")
    ap.add_argument("--match", nargs="*", default=[], help="Regex patterns matched against full class name (cls)")
    ap.add_argument("--path-prefix", nargs="*", default=[], help="Prefix matched against DiffableCs file path")
    ap.add_argument("--class-list", default=None, help="File with one exact cls name per line")
    ap.add_argument("--assembly", default="Client", help="Assembly filter (default: Client, use '*' for all)")
    ap.add_argument("--max-methods", type=int, default=600, help="Safety cap on methods per invocation")
    ap.add_argument("--timeout", type=int, default=30, help="Per-method Ghidra decompile timeout (s)")
    ap.add_argument("--list-only", action="store_true", help="Only list matched classes and method counts")
    args = ap.parse_args()

    idx = json.loads(CLASSES_INDEX.read_text(encoding="utf-8"))
    regexes = [re.compile(p) for p in args.match]
    cls_set = set(line.strip() for line in Path(args.class_list).read_text(encoding="utf-8").splitlines() if line.strip()) if args.class_list else None

    matched = []
    for key, info in idx.items():
        if args.assembly != "*" and info.get("asm") != args.assembly:
            continue
        cls_name = info.get("cls", "")
        fpath = info.get("file", "")
        ok = False
        if cls_set is not None and cls_name in cls_set:
            ok = True
        if regexes and any(r.search(cls_name) for r in regexes):
            ok = True
        if args.path_prefix and any(fpath.startswith(pref) for pref in args.path_prefix):
            ok = True
        if ok:
            methods = info.get("methods", [])
            if methods:
                matched.append((cls_name, info))

    matched.sort(key=lambda x: x[0])
    total_methods = sum(len(info["methods"]) for _, info in matched)
    print(f"Matched {len(matched)} classes, {total_methods} methods (subsystem={args.subsystem})")
    for cls_name, info in matched:
        print(f"  {cls_name:70s}  methods={len(info['methods']):3d}  file={info['file']}")

    if args.list_only or not matched:
        return

    if total_methods > args.max_methods:
        print(f"ERROR: {total_methods} methods exceeds --max-methods {args.max_methods}. Narrow filter or raise cap.", file=sys.stderr)
        sys.exit(2)

    analyze_headless = find_analyze_headless()
    out_dir = OUT_ROOT / args.subsystem
    out_dir.mkdir(parents=True, exist_ok=True)

    # Build manifest TSV for Ghidra (deduplicate property getter/setter duplicate RVAs within a class, keeping explicit names!)
    GENERIC_NAMES = {"get", "set", "add", "remove"}
    with tempfile.TemporaryDirectory(prefix="ldoe_ghidra_") as tmp:
        manifest = Path(tmp) / "targets.tsv"
        raw_jsonl = Path(tmp) / "decompiled.jsonl"
        with open(manifest, "w", encoding="utf-8") as mf:
            for cls_name, info in matched:
                by_vma = {}
                for m in info["methods"]:
                    foff, mlen, mname, msig = m[0], m[1], m[2], m[3]
                    vma = foff + SEG02_VMA_DELTA
                    sc = (1000 if mname not in GENERIC_NAMES else 0) + len(msig)
                    prev = by_vma.get(vma)
                    if prev is None or sc > prev[0]:
                        by_vma[vma] = (sc, vma, mlen, mname, msig)
                for _, vma, mlen, mname, msig in sorted(by_vma.values(), key=lambda x: x[1]):
                    mf.write(f"0x{vma:x}\t0x{mlen:x}\t{cls_name}\t{mname}\t{msig}\n")

        cmd = [
            analyze_headless,
            str(GHIDRA_PROJ_DIR),
            GHIDRA_PROJ_NAME,
            "-process", "libil2cpp.so",
            "-noanalysis",
            "-readOnly",
            "-scriptPath", str(GHIDRA_SCRIPTS),
            "-postScript", "DecompileIl2CppBatch.java",
            str(manifest),
            str(raw_jsonl),
            str(args.timeout),
        ]
        print("Running Ghidra headless batch decompiler...")
        env = os.environ.copy()
        jdk25 = "/opt/homebrew/opt/openjdk@25/libexec/openjdk.jdk/Contents/Home"
        if os.path.isdir(jdk25):
            env["JAVA_HOME"] = jdk25
        env["MAXMEM"] = "8G"
        res = subprocess.run(cmd, capture_output=True, text=True, env=env)
        for line in res.stdout.splitlines():
            if any(k in line for k in ("Decompiled ", "Batch complete", "ERROR", "WARN", "INFO  DecompileIl2CppBatch")):
                print(" ", line)
        if res.returncode != 0:
            print("GHIDRA STDERR:\n" + res.stderr[-2000:], file=sys.stderr)
            sys.exit(res.returncode)

        # Group results by class and write annotated .c files
        str_map = load_string_map()
        cls_to_info = {cls_name: info for cls_name, info in matched}
        grouped = {cls_name: [] for cls_name, _ in matched}
        with open(raw_jsonl, "r", encoding="utf-8") as jf:
            for line in jf:
                rec = json.loads(line)
                grouped.setdefault(rec["class"], []).append(rec)

        written = 0
        for cls_name, records in grouped.items():
            info = cls_to_info.get(cls_name, {})
            fpath = info.get("file", "")
            base_cls, inst_fields, static_fields = parse_class_fields_from_cs(fpath)

            short_name = cls_name.split(".")[-1]
            safe_fname = re.sub(r'[^A-Za-z0-9_.-]+', '_', cls_name) + ".c"
            out_file = out_dir / safe_fname

            lines = [
                f"// ============================================================================",
                f"// Decompiled from LDOE 1.55.2 libil2cpp.so (ARM64) via Ghidra 12.2",
                f"// Class: {cls_name}" + (f" : {base_cls}" if base_cls else ""),
                f"// DiffableCs: {fpath}",
                f"// Methods: {len(records)}",
                f"// ============================================================================",
                "",
            ]
            if inst_fields:
                lines.append("// --- Instance Field Offsets ---")
                for off in sorted(inst_fields):
                    lines.append(f"// +0x{off:03X}: {inst_fields[off]}")
                lines.append("")
            if static_fields:
                lines.append("// --- Static Field Offsets ---")
                for off in sorted(static_fields):
                    lines.append(f"// static +0x{off:03X}: {static_fields[off]}")
                lines.append("")

            for rec in records:
                lines.append(f"// ----------------------------------------------------------------------------")
                lines.append(f"// {rec['signature']}  [VMA={rec['vma']} len={rec['len']}]")
                lines.append(f"// ----------------------------------------------------------------------------")
                if rec["error"]:
                    lines.append(f"// DECOMPILE ERROR: {rec['error']}")
                else:
                    lines.append(annotate_c_code(rec["code"], inst_fields, str_map))
                lines.append("")

            out_file.write_text("\n".join(lines), encoding="utf-8")
            written += 1

        print(f"Wrote {written} annotated .c files into {out_dir}")


if __name__ == "__main__":
    main()
