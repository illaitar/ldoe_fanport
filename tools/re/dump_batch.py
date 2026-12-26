#!/usr/bin/env python3
"""
Lossless Ghidra C condenser + inline MetadataUsage annotator for 1-to-1 C# porting.
Collapses ONLY IL2CPP interface-vtable lookup loops and GC write-barrier card-table
boilerplate into 1-line equivalents, while keeping every branch, call, constant,
offset write, string, and inline-resolved DAT_0a... symbol intact.
"""
import re
import struct
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import resolve_dat as rd
from resolve_dat import Il2CppResolver

IDESC_SLOTS = {
    0x00: "get_Id",
    0x01: "AsBool",
    0x02: "AsByte",
    0x03: "AsInt",
    0x04: "AsLong",
    0x05: "AsFloat",
    0x06: "AsString",
    0x07: "AsBool(def)",
    0x08: "AsShort(def)",
    0x09: "AsInt(def)",
    0x0A: "AsLong(def)",
    0x0B: "AsFloat(def)",
    0x0C: "AsString(def)",
    0x0D: "AsShortList",
    0x0E: "AsIntList",
    0x0F: "AsLongList",
    0x10: "AsFloatList",
    0x11: "AsStringList",
    0x12: "TryAsIntList",
    0x13: "TryAsLongList",
    0x14: "TryAsFloatList",
    0x15: "TryAsStringList",
    0x16: "AsNodeList",
    0x17: "TryAsNodeList",
    0x18: "GetNode",
    0x19: "TryGetNode",
    0x1A: "TryGetNode(out)",
    0x1B: "AsItem<T>",
    0x1C: "TryAsItem<T>",
    0x1D: "AsCollection<T>",
    0x1E: "TryAsCollection<T>",
    0x1F: "Build<T>",
    0x20: "BuildArray<T>",
    0x21: "BuildDictionary<T>",
    0x22: "Contains",
    0x23: "get_Keys",
    0x24: "get_IsNull",
}

IFACE_LOOKUP_RE = re.compile(
    r"[ \t]*[a-zA-Z0-9_]+ = \*[a-zA-Z0-9_]+;\n"
    r"[ \t]*[a-zA-Z0-9_]+ = \(ulong\)\*\(ushort \*\)\([a-zA-Z0-9_]+ \+ 0x12e\);\n"
    r"[ \t]*if \([a-zA-Z0-9_]+ != 0\) \{\n"
    r"(?:.*\n){1,22}?"
    r"[ \t]*\}\n"
    r"[ \t]*([a-zA-Z0-9_]+) = \(undefined8 \*\)\s*func_0x04450af4\(([^,]+),([^,]+),([^)]+)\)\s*;\n"
    r"(?:[A-Za-z0-9_]+:\n)?",
    re.MULTILINE,
)

GENERIC_IFACE_RE = re.compile(
    r"[ \t]*[a-zA-Z0-9_]+ = \*[a-zA-Z0-9_]+;\n"
    r"[ \t]*[a-zA-Z0-9_]+ = \(ulong\)\*\(ushort \*\)\([a-zA-Z0-9_]+ \+ 0x12e\);\n"
    r"[ \t]*if \([a-zA-Z0-9_]+ != 0\) \{\n"
    r"(?:.*\n){1,22}?"
    r"[ \t]*\}\n"
    r"[ \t]*[a-zA-Z0-9_]+ = func_0x04450af4\(([^)]+)\);\n"
    r"(?:[A-Za-z0-9_]+:\n)?"
    r"[ \t]*([a-zA-Z0-9_]+) = func_0x04417594\(\*\(undefined8 \*\)\([a-zA-Z0-9_]+ \+ 8\),([^)]+)\);\n",
    re.MULTILINE,
)

WRITE_BARRIER_RE = re.compile(
    r"[ \t]*if \(iRam000000000ae88610 != 0\) \{\n"
    r"[ \t]*func_0x04506db0\([^;]+;\n"
    r"[ \t]*\}\n",
    re.MULTILINE,
)

INIT_META_RE = re.compile(
    r"[ \t]*if \(\(bRam[0-9a-fA-F]+ & 1\) == 0\) \{\n"
    r"(?:[ \t]*il2cpp_codegen_initialize_runtime_metadata\([^;]+;\n)+"
    r"[ \t]*bRam[0-9a-fA-F]+ = 1;\n"
    r"[ \t]*\}\n",
    re.MULTILINE,
)


_TYPEDEF_INDEX = None
_SLOT_CACHE = {}


def resolve_iface_slot(resolver: Il2CppResolver, iname: str, slot_i: int, slot_s: str) -> str:
    global _TYPEDEF_INDEX
    if slot_i < 0:
        return f"slot_{slot_s}"
    m = re.match(r"TypeInfo\(([^<)]+)", iname)
    if not m:
        return f"slot_{slot_s}"
    outer = m.group(1)
    if outer == "Framework.Legacy.Core.DescriptionReader.IDescriptionReader":
        return IDESC_SLOTS.get(slot_i, f"slot_{slot_s}")
    if _TYPEDEF_INDEX is None:
        _TYPEDEF_INDEX = {resolver.get_typedef_name(i): i for i in range(rd.TYPEDEFS_COUNT)}
    if outer not in _SLOT_CACHE:
        td_idx = _TYPEDEF_INDEX.get(outer)
        if td_idx is None:
            _SLOT_CACHE[outer] = {}
        else:
            off = rd.TYPEDEFS_OFF + td_idx * rd.TYPEDEFS_STRIDE
            ms = struct.unpack_from("<I", resolver.meta, off + 30)[0]
            mc = struct.unpack_from("<H", resolver.meta, off + 58)[0]
            _SLOT_CACHE[outer] = {
                s: resolver.resolve_method_def(ms + s).split(".")[-1]
                for s in range(mc)
            }
    return _SLOT_CACHE[outer].get(slot_i, f"slot_{slot_s}")


def condense(c_text: str, resolver: Il2CppResolver) -> str:
    # First annotate all DAT_0a... references
    cache = {}

    def lookup(dat_str: str) -> str:
        if dat_str not in cache:
            addr = int(dat_str.replace("_DAT_", "").replace("DAT_", ""), 16)
            val = resolver.resolve_ghidra_dat(addr)
            cache[dat_str] = val
        return cache[dat_str]

    def repl_iface(m):
        var, obj, iface, slot_s = (
            m.group(1),
            m.group(2).strip(),
            m.group(3).strip(),
            m.group(4).strip(),
        )
        iname = lookup(iface) if "DAT_" in iface else iface
        try:
            slot_i = int(slot_s, 0)
        except ValueError:
            slot_i = -1
        sname = resolve_iface_slot(resolver, iname, slot_i, slot_s)
        return f"    {var} = IFACE({obj}, {iname}::{sname});\n"

    def repl_giface(m):
        obj, var, mspec = m.group(1).strip(), m.group(2), m.group(3).strip()
        return f"    {var} = GIFACE({obj}, {mspec});\n"

    out = INIT_META_RE.sub("", c_text)
    out = IFACE_LOOKUP_RE.sub(repl_iface, out)
    out = GENERIC_IFACE_RE.sub(repl_giface, out)
    out = WRITE_BARRIER_RE.sub("", out)
    # Strip il2cpp_codegen_write_barrier lines
    out = re.sub(r"^[ \t]*il2cpp_codegen_write_barrier\([^;]+;\n", "", out, flags=re.M)

    # Inline-annotate remaining _DAT_0a... / DAT_0a... tokens
    def repl_dat(m):
        tok = m.group(0)
        val = lookup(tok)
        if val.startswith("<"):
            return tok
        return f"{tok}/*{val}*/"

    out = re.sub(r"_?DAT_[0-9a-fA-F]{8}", repl_dat, out)

    # Annotate _STR_<idx>_<sanitized> when exact string literal differs
    def repl_str(m):
        full, idx_s, san = m.group(0), m.group(1), m.group(2)
        try:
            lit = resolver.get_string_literal(int(idx_s))
        except Exception:
            return full
        if lit != san:
            return f"{full}/*{lit!r}*/"
        return full

    out = re.sub(r"_?STR_(\d+)_([A-Za-z0-9_]*)", repl_str, out)
    # Remove noisy file banner comments
    out = re.sub(r"^// ={10,}\n(?:// .*\n)*?// ={10,}\n", "", out, flags=re.M)
    out = re.sub(r"^/\* WARNING: Globals starting with '_' .*?\*/\n", "", out, flags=re.M)
    return out.strip()


if __name__ == "__main__":
    # Usage: dump_batch.py <ghidra_dir> <out_path> <cs_path1> <cs_path2> ...
    res = Il2CppResolver()
    gh_dir = Path(sys.argv[1])
    out_path = Path(sys.argv[2])
    cs_paths = [Path(p) for p in sys.argv[3:]]
    gh_map = {c.stem: c for c in gh_dir.glob("*.c")}
    parts = []
    for idx, cs in enumerate(cs_paths):
        # Find relative class name under src/<asm>/
        rel_parts = cs.parts
        # strip src/<Asm>/
        src_idx = rel_parts.index("src")
        rel = Path(*rel_parts[src_idx + 2 :]).with_suffix("")
        key = str(rel).replace("/", ".")
        cf = gh_map.get(key) or gh_map.get(key.replace(".", "_"))
        parts.append(f"=== [{idx}] {cs} ===")
        # Compact scaffold (strip header comments)
        scaf = "\n".join(
            l for l in cs.read_text().splitlines()
            if not l.startswith("// <auto-generated") and not l.startswith("#pragma warning")
        ).strip()
        parts.append("--- SCAFFOLD ---")
        parts.append(scaf)
        parts.append("--- GHIDRA ---")
        if cf:
            parts.append(condense(cf.read_text(), res))
        else:
            parts.append("<MISSING GHIDRA>")
    text = "\n".join(parts)
    out_path.write_text(text)
    print(f"Wrote {out_path} ({len(cs_paths)} files, {len(text)} bytes, {text.count(chr(10))+1} lines)")
