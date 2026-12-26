#!/usr/bin/env python3
"""
Resolve Ghidra _DAT_0a... / DAT_0a... IL2CPP v39 MetadataUsage addresses from
decompile/raw/libil2cpp.so + decompile/raw/global-metadata.dat.

Usage:
  python3 tools/re/resolve_dat.py 0a8cc0b8 0a8cbfe8 ...
  python3 tools/re/resolve_dat.py --file path/to/file.c
"""
import bisect
import re
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SO_PATH = ROOT / "decompile/raw/libil2cpp.so"
META_PATH = ROOT / "decompile/raw/global-metadata.dat"

# ELF section mappings for libil2cpp.so (Unity 6000.3.29f1 ARM64)
# Ghidra ImageBase = 0x100000
GHIDRA_BASE = 0x100000
RODATA_VMA, RODATA_END, RODATA_OFF = 0x1C62AC0, 0x2661394, 0x1C62AC0
RELRO_VMA, RELRO_END, RELRO_OFF = 0x9E9B180, 0xA3E4E50, 0x9E93180
DATA_VMA, DATA_END, DATA_OFF = 0xA518210, 0xAB4A9D0, 0xA50C210
RELA_OFF, RELA_SIZE = 0x31460, 0x1A451F0

# Il2CppMetadataRegistration (VMA 0xa216810)
GENERIC_CLASSES_PTR = 0x9F79650
GENERIC_INSTS_PTR = 0xA029C50
TYPES_PTR = 0xA2B3E80
METHOD_SPECS_PTR = 0x1E83D70

# global-metadata.dat v39 tables
STR_LITERAL_OFF = 0x17C
STR_LITERAL_DATA_OFF = 0x286C0
STR_TABLE_OFF = 0x1430B0
METHODS_OFF, METHODS_STRIDE = 0x71E508, 32
FIELDS_OFF, FIELDS_STRIDE = 0xFDD61C, 12
TYPEDEFS_OFF, TYPEDEFS_STRIDE, TYPEDEFS_COUNT = 0x16A59C8, 82, 38528

PRIM_TYPES = {
    0x01: "void",
    0x02: "bool",
    0x03: "char",
    0x04: "sbyte",
    0x05: "byte",
    0x06: "short",
    0x07: "ushort",
    0x08: "int",
    0x09: "uint",
    0x0A: "long",
    0x0B: "ulong",
    0x0C: "float",
    0x0D: "double",
    0x0E: "string",
    0x16: "TypedReference",
    0x18: "IntPtr",
    0x19: "UIntPtr",
    0x1C: "object",
}


class Il2CppResolver:
    def __init__(self):
        self.meta = META_PATH.read_bytes()
        self.so = open(SO_PATH, "rb")
        self.rel = {}
        self.so.seek(RELA_OFF)
        rela = self.so.read(RELA_SIZE)
        for off in range(0, len(rela), 24):
            r_off, _, r_add = struct.unpack_from("<QQq", rela, off)
            self.rel[r_off] = r_add

        # Build sorted (methodStart -> typeDefIdx) and (fieldStart -> typeDefIdx)
        self.method_starts = []
        self.method_tds = []
        self.field_starts = []
        self.field_tds = []
        for td in range(TYPEDEFS_COUNT):
            base = TYPEDEFS_OFF + td * TYPEDEFS_STRIDE
            f_start, m_start = struct.unpack_from("<II", self.meta, base + 26)
            m_cnt, _, f_cnt = struct.unpack_from("<HHH", self.meta, base + 58)
            if m_cnt > 0 and m_start != 0xFFFFFFFF:
                self.method_starts.append((m_start, m_start + m_cnt, td))
            if f_cnt > 0 and f_start != 0xFFFFFFFF:
                self.field_starts.append((f_start, f_start + f_cnt, td))
        self.method_starts.sort()
        self.method_keys = [x[0] for x in self.method_starts]
        self.field_starts.sort()
        self.field_keys = [x[0] for x in self.field_starts]

    def vma_to_off(self, vma: int) -> int:
        if RODATA_VMA <= vma < RODATA_END:
            return vma - RODATA_VMA + RODATA_OFF
        if RELRO_VMA <= vma < RELRO_END:
            return vma - RELRO_VMA + RELRO_OFF
        if DATA_VMA <= vma < DATA_END:
            return vma - DATA_VMA + DATA_OFF
        raise ValueError(f"VMA {vma:#x} out of known sections")

    def read_u64(self, vma: int) -> int:
        if vma in self.rel:
            return self.rel[vma]
        self.so.seek(self.vma_to_off(vma))
        return struct.unpack("<Q", self.so.read(8))[0]

    def get_str(self, idx: int) -> str:
        pos = STR_TABLE_OFF + idx
        end = self.meta.find(b"\x00", pos)
        return self.meta[pos:end].decode("utf-8", "replace")

    def get_string_literal(self, idx: int) -> str:
        # v39 stringLiteral entries are 4-byte offsets into stringLiteralData; len = next - cur
        cur, nxt = struct.unpack_from("<II", self.meta, STR_LITERAL_OFF + idx * 4)
        raw = self.meta[STR_LITERAL_DATA_OFF + cur : STR_LITERAL_DATA_OFF + nxt]
        return raw.decode("utf-8", "replace")

    def get_typedef_name(self, td: int) -> str:
        if td < 0 or td >= TYPEDEFS_COUNT:
            return f"<td:{td}>"
        n_idx, ns_idx = struct.unpack_from("<II", self.meta, TYPEDEFS_OFF + td * TYPEDEFS_STRIDE)
        name = self.get_str(n_idx)
        ns = self.get_str(ns_idx)
        return f"{ns}.{name}" if ns else name

    def get_method_owner_td(self, md: int) -> int:
        i = bisect.bisect_right(self.method_keys, md) - 1
        if i >= 0:
            s, e, td = self.method_starts[i]
            if s <= md < e:
                return td
        return -1

    def get_field_owner_td(self, fi: int) -> int:
        i = bisect.bisect_right(self.field_keys, fi) - 1
        if i >= 0:
            s, e, td = self.field_starts[i]
            if s <= fi < e:
                return td
        return -1

    def format_generic_inst(self, gi_idx: int) -> str:
        if gi_idx < 0:
            return ""
        gi_ptr = self.read_u64(GENERIC_INSTS_PTR + gi_idx * 8)
        self.so.seek(self.vma_to_off(gi_ptr))
        argc = struct.unpack("<I", self.so.read(4))[0]
        argv_ptr = self.read_u64(gi_ptr + 8)
        args = [self.format_il2cpp_type(self.read_u64(argv_ptr + a * 8)) for a in range(argc)]
        return "<" + ", ".join(args) + ">"

    def format_il2cpp_type(self, tptr: int) -> str:
        self.so.seek(self.vma_to_off(tptr))
        data, bits = struct.unpack("<QQ", self.so.read(16))
        if tptr in self.rel:
            data = self.rel[tptr]
        te = (bits >> 16) & 0xFF
        if te in PRIM_TYPES:
            return PRIM_TYPES[te]
        if te in (0x11, 0x12):  # VALUETYPE / CLASS
            return self.get_typedef_name(data)
        if te == 0x15:  # GENERICINST -> data is Il2CppGenericClass*
            # Il2CppGenericClass: { Il2CppType* type; Il2CppGenericContext context { class_inst, method_inst }; ... }
            base_tptr = self.read_u64(data)
            cls_inst_ptr = self.read_u64(data + 8)
            base_name = self.format_il2cpp_type(base_tptr)
            if cls_inst_ptr:
                self.so.seek(self.vma_to_off(cls_inst_ptr))
                argc = struct.unpack("<I", self.so.read(4))[0]
                argv_ptr = self.read_u64(cls_inst_ptr + 8)
                args = [self.format_il2cpp_type(self.read_u64(argv_ptr + a * 8)) for a in range(argc)]
                return f"{base_name}<{', '.join(args)}>"
            return base_name
        if te == 0x1D:  # SZARRAY -> data is Il2CppType*
            return self.format_il2cpp_type(data) + "[]"
        if te == 0x14:  # ARRAY -> data is Il2CppArrayType* { Il2CppType* etype; uint8 rank; }
            etptr = self.read_u64(data)
            self.so.seek(self.vma_to_off(data + 8))
            rank = struct.unpack("<B", self.so.read(1))[0]
            return self.format_il2cpp_type(etptr) + "[" + ("," * max(0, rank - 1)) + "]"
        if te == 0x0F:  # PTR
            return self.format_il2cpp_type(data) + "*"
        if te in (0x13, 0x1E):  # VAR / MVAR
            return f"T{data}"
        return f"<type:{te:#x}:{data:#x}>"

    def resolve_method_def(self, md: int) -> str:
        n_idx = struct.unpack_from("<I", self.meta, METHODS_OFF + md * METHODS_STRIDE)[0]
        mname = self.get_str(n_idx)
        td = self.get_method_owner_td(md)
        return f"{self.get_typedef_name(td)}.{mname}"

    def resolve_ghidra_dat(self, gvma: int) -> str:
        vma = gvma - GHIDRA_BASE if gvma >= DATA_VMA + GHIDRA_BASE else gvma
        if not (DATA_VMA <= vma < DATA_END):
            return f"<non-data {gvma:#x}>"
        self.so.seek(self.vma_to_off(vma))
        q = struct.unpack("<Q", self.so.read(8))[0]
        usage = (q >> 29) & 7
        idx = (q & 0x1FFFFFFF) >> 1
        if usage == 1:
            tptr = self.read_u64(TYPES_PTR + idx * 8)
            return f"TypeInfo({self.format_il2cpp_type(tptr)})"
        if usage == 2:
            tptr = self.read_u64(TYPES_PTR + idx * 8)
            return f"Il2CppType({self.format_il2cpp_type(tptr)})"
        if usage == 3:
            return f"MethodDef({self.resolve_method_def(idx)})"
        if usage == 4:
            # FieldRef: in v27+, idx is index into fieldRefs table! Let's read fieldRefs or report idx
            return f"FieldRef(idx={idx})"
        if usage == 5:
            return f"StringLiteral({self.get_string_literal(idx)!r})"
        if usage == 6:
            self.so.seek(self.vma_to_off(METHOD_SPECS_PTR + idx * 12))
            md, ci, mi = struct.unpack("<iii", self.so.read(12))
            n_idx = struct.unpack_from("<I", self.meta, METHODS_OFF + md * METHODS_STRIDE)[0]
            mname = self.get_str(n_idx)
            td = self.get_method_owner_td(md)
            tname = self.get_typedef_name(td)
            cargs = self.format_generic_inst(ci)
            margs = self.format_generic_inst(mi)
            return f"MethodSpec({tname}{cargs}.{mname}{margs})"
        return f"<raw {q:#x}>"


def main():
    r = Il2CppResolver()
    if len(sys.argv) >= 3 and sys.argv[1] == "--file":
        txt = Path(sys.argv[2]).read_text()
        addrs = sorted(set(int(m, 16) for m in re.findall(r"DAT_([0-9a-fA-F]{8})", txt)))
        for a in addrs:
            print(f"DAT_{a:08x} => {r.resolve_ghidra_dat(a)}")
    else:
        for arg in sys.argv[1:]:
            a = int(arg.replace("DAT_", "").replace("_DAT_", ""), 16)
            print(f"DAT_{a:08x} => {r.resolve_ghidra_dat(a)}")


if __name__ == "__main__":
    main()
