#!/usr/bin/env python3
"""Disassembles exact ARM64 IL2CPP methods from decompile/raw/libil2cpp.so using
Cpp2IL AddressAttribute Offsets in decompile/cs_rva/DiffableCs/ and capstone ARM64,
with automatic symbol resolution for BL calls and literal float/double extraction."""
from __future__ import annotations

import pathlib
import re
import struct
import sys
from capstone import Cs, CS_ARCH_ARM64, CS_MODE_ARM

REPO = pathlib.Path(__file__).resolve().parents[2]
SO_PATH = REPO / "decompile" / "raw" / "libil2cpp.so"
CS_ROOT = REPO / "decompile" / "cs_rva" / "DiffableCs"

ATTR_RE = re.compile(
    r'\[Address\(RVA\s*=\s*"0x([0-9A-Fa-f]+)",\s*Offset\s*=\s*"0x([0-9A-Fa-f]+)",\s*Length\s*=\s*"0x([0-9A-Fa-f]+)"\)\]'
)


class ElfImage:
    def __init__(self, path: pathlib.Path) -> None:
        self.data = path.read_bytes()
        e_phoff = struct.unpack_from("<Q", self.data, 32)[0]
        e_phentsize, e_phnum = struct.unpack_from("<HH", self.data, 54)
        self.segs: list[tuple[int, int, int, int]] = []
        for i in range(e_phnum):
            off = e_phoff + i * e_phentsize
            p_type, _pf, p_offset, p_vaddr, _pp, p_filesz, p_memsz = struct.unpack_from("<IIQQQQQ", self.data, off)
            if p_type == 1:
                self.segs.append((p_vaddr, p_memsz, p_offset, p_filesz))

    def file_off_to_va(self, foff: int) -> int:
        for va, _msz, off, fsz in self.segs:
            if off <= foff < off + fsz:
                return va + (foff - off)
        return foff

    def va_to_file_off(self, vaddr: int) -> int | None:
        for va, _msz, off, fsz in self.segs:
            if va <= vaddr < va + fsz:
                return off + (vaddr - va)
        return None

    def read_va(self, vaddr: int, size: int) -> bytes:
        fo = self.va_to_file_off(vaddr)
        if fo is None:
            return b""
        return self.data[fo : fo + size]

    def read_f32_va(self, vaddr: int) -> float | None:
        b = self.read_va(vaddr, 4)
        return struct.unpack("<f", b)[0] if len(b) == 4 else None

    def read_f64_va(self, vaddr: int) -> float | None:
        b = self.read_va(vaddr, 8)
        return struct.unpack("<d", b)[0] if len(b) == 8 else None


def parse_methods_in_cs(cs_file: pathlib.Path) -> list[dict]:
    lines = cs_file.read_text(errors="replace").splitlines()
    out = []
    cur_attr = None
    for i, line in enumerate(lines):
        m = ATTR_RE.search(line)
        if m:
            cur_attr = (int(m.group(1), 16), int(m.group(2), 16), int(m.group(3), 16))
            continue
        if cur_attr is not None:
            s = line.strip()
            if s.startswith("[") or not s:
                continue
            out.append({
                "file": str(cs_file.relative_to(CS_ROOT)),
                "line": i + 1,
                "sig": s,
                "rva": cur_attr[0],
                "offset": cur_attr[1],
                "length": cur_attr[2],
            })
            cur_attr = None
    return out


def build_symbol_map(elf: ElfImage, subdirs: list[str]) -> dict[int, str]:
    sym: dict[int, str] = {}
    for sd in subdirs:
        root = CS_ROOT / sd
        if not root.exists():
            continue
        for f in root.rglob("*.cs"):
            cls = f.stem
            txt = f.read_text(errors="replace")
            if "[Address(" not in txt:
                continue
            lines = txt.splitlines()
            cur_off = None
            for ln in lines:
                m = ATTR_RE.search(ln)
                if m:
                    cur_off = int(m.group(2), 16)
                    continue
                if cur_off is not None:
                    s = ln.strip()
                    if not s or s.startswith("["):
                        continue
                    va = elf.file_off_to_va(cur_off)
                    sym[va] = f"{cls}::{s.split('{')[0].strip()}"
                    cur_off = None
    return sym


def disasm_method(elf: ElfImage, offset: int, length: int, sym_map: dict[int, str] | None = None) -> list[str]:
    md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    va = elf.file_off_to_va(offset)
    code = elf.data[offset : offset + min(length, 2400)]
    out = []
    adrp_pages: dict[str, int] = {}
    for insn in md.disasm(code, va):
        ann = ""
        mnem = insn.mnemonic
        ops = insn.op_str
        if mnem == "adrp":
            parts = [p.strip() for p in ops.split(",")]
            if len(parts) == 2 and parts[1].startswith("#0x"):
                adrp_pages[parts[0]] = int(parts[1][1:], 16)
        elif mnem == "ldr":
            m_ldr = re.match(r"([sdwx]\d+),\s*\[([x]\d+),\s*#(0x[0-9a-fA-F]+|\d+)\]", ops)
            if m_ldr:
                dreg, base, imm_s = m_ldr.group(1), m_ldr.group(2), m_ldr.group(3)
                if base in adrp_pages:
                    addr = adrp_pages[base] + int(imm_s, 0)
                    if dreg.startswith("s"):
                        v = elf.read_f32_va(addr)
                        if v is not None:
                            ann = f" ; f32={v:g} @0x{addr:x}"
                    elif dreg.startswith("d"):
                        v = elf.read_f64_va(addr)
                        if v is not None:
                            ann = f" ; f64={v:g} @0x{addr:x}"
                    else:
                        ann = f" ; @0x{addr:x}"
            m_lit = re.match(r"([sdwx]\d+),\s*#(0x[0-9a-fA-F]+)", ops)
            if m_lit:
                dreg, addr = m_lit.group(1), int(m_lit.group(2), 16)
                if dreg.startswith("s"):
                    v = elf.read_f32_va(addr)
                    if v is not None:
                        ann = f" ; f32={v:g}"
                elif dreg.startswith("d"):
                    v = elf.read_f64_va(addr)
                    if v is not None:
                        ann = f" ; f64={v:g}"
        elif mnem in ("bl", "b") and ops.startswith("#0x"):
            tgt = int(ops[1:], 16)
            if sym_map and tgt in sym_map:
                ann = f" ; -> {sym_map[tgt]}"
        out.append(f"  0x{insn.address:08x}: {mnem:8s} {ops}{ann}")
    return out


def main() -> None:
    if len(sys.argv) < 2:
        print("Usage: disasm_il2cpp.py <cs_stem_substr> [method_substr]")
        sys.exit(1)
    pat = sys.argv[1]
    msub = sys.argv[2].lower() if len(sys.argv) > 2 else ""
    files = sorted(CS_ROOT.rglob(f"*{pat}*.cs"))
    if not files:
        print(f"No .cs matching {pat}")
        sys.exit(1)
    elf = ElfImage(SO_PATH)
    sym = build_symbol_map(elf, ["Client", "Kefir.Ldoe.Common.Models", "Kefir.Ldoe.Common.LdoeClient", "Core", "mscorlib", "UnityEngine.CoreModule"])
    for f in files[:4]:
        methods = parse_methods_in_cs(f)
        matched = [m for m in methods if not msub or msub in m["sig"].lower()]
        if not matched:
            continue
        print(f"=== {f.relative_to(CS_ROOT)} ({len(matched)}/{len(methods)} methods) ===")
        for ent in matched[:12]:
            print(f"\n[off=0x{ent['offset']:x} len=0x{ent['length']:x}] {ent['sig']}")
            for ln in disasm_method(elf, ent["offset"], ent["length"], sym_map=sym):
                print(ln)


if __name__ == "__main__":
    main()
