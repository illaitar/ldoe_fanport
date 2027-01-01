#!/usr/bin/env python3
"""Builds and queries a unified local SQLite index (`artifacts/ldoe_index.sqlite`) covering:
1. C# types, inheritance, and members across `src/` + `unity_client/Assets/Ldoe*/` (with Unity DLL fileIDs)
2. Unity Prefab / Scene / ScriptableObject -> MonoBehaviour script reverse index (`unity_client/Assets/`)
3. Reverse-engineering tables (`decompile/re_index/rva_symbols.tsv`, `data_strings.tsv`)

Query latency: ~2-5 ms per lookup.
"""
from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor
import os
import re
import sqlite3
import struct
import sys
import time
from pathlib import Path
from typing import Any

ROOT = Path(__file__).resolve().parents[2]
SRC_DIR = ROOT / "src"
ASSETS_DIR = ROOT / "unity_client/Assets"
RE_INDEX_DIR = ROOT / "decompile/re_index"
DEFAULT_DB = ROOT / "artifacts/ldoe_index.sqlite"

# ---------------------------------------------------------------------------
# Pure-Python MD4 for exact Unity DLL MonoBehaviour fileID computation:
# fileID = int32_le(MD4(b"s\x00\x00\x00" + (namespace + typeName).encode("utf-8"))[:4])
# ---------------------------------------------------------------------------

def _lrot32(x: int, n: int) -> int:
    x &= 0xFFFFFFFF
    return ((x << n) | (x >> (32 - n))) & 0xFFFFFFFF


def md4(data: bytes) -> bytes:
    msg = bytearray(data)
    orig_len_bits = (8 * len(msg)) & 0xFFFFFFFFFFFFFFFF
    msg.append(0x80)
    while (len(msg) % 64) != 56:
        msg.append(0)
    msg += struct.pack("<Q", orig_len_bits)

    a0, b0, c0, d0 = 0x67452301, 0xEFCDAB89, 0x98BADCFE, 0x10325476
    for off in range(0, len(msg), 64):
        x = struct.unpack_from("<16I", msg, off)
        a, b, c, d = a0, b0, c0, d0

        for i in (0, 4, 8, 12):
            a = _lrot32(a + ((b & c) | (~b & d)) + x[i], 3)
            d = _lrot32(d + ((a & b) | (~a & c)) + x[i + 1], 7)
            c = _lrot32(c + ((d & a) | (~d & b)) + x[i + 2], 11)
            b = _lrot32(b + ((c & d) | (~c & a)) + x[i + 3], 19)

        for i in (0, 1, 2, 3):
            a = _lrot32(a + ((b & c) | (b & d) | (c & d)) + x[i] + 0x5A827999, 3)
            d = _lrot32(d + ((a & b) | (a & c) | (b & c)) + x[i + 4] + 0x5A827999, 5)
            c = _lrot32(c + ((d & a) | (d & b) | (a & b)) + x[i + 8] + 0x5A827999, 9)
            b = _lrot32(b + ((c & d) | (c & a) | (d & a)) + x[i + 12] + 0x5A827999, 13)

        for i in (0, 2, 1, 3):
            a = _lrot32(a + (b ^ c ^ d) + x[i] + 0x6ED9EBA1, 3)
            d = _lrot32(d + (a ^ b ^ c) + x[i + 8] + 0x6ED9EBA1, 9)
            c = _lrot32(c + (d ^ a ^ b) + x[i + 4] + 0x6ED9EBA1, 11)
            b = _lrot32(b + (c ^ d ^ a) + x[i + 12] + 0x6ED9EBA1, 15)

        a0 = (a0 + a) & 0xFFFFFFFF
        b0 = (b0 + b) & 0xFFFFFFFF
        c0 = (c0 + c) & 0xFFFFFFFF
        d0 = (d0 + d) & 0xFFFFFFFF

    return struct.pack("<4I", a0, b0, c0, d0)


def unity_dll_file_id(namespace: str, type_name: str) -> int:
    key = b"s\x00\x00\x00" + (namespace + type_name).encode("utf-8")
    return struct.unpack("<i", md4(key)[:4])[0]


# ---------------------------------------------------------------------------
# Fast C# file parser (types, base types, methods)
# ---------------------------------------------------------------------------

NS_RE = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.]+)")
TYPE_RE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*(?:static|abstract|sealed|partial|readonly)?\s*"
    r"(?:static|abstract|sealed|partial|readonly)?\s*"
    r"(class|struct|interface|enum)\s+([A-Za-z_][A-Za-z0-9_`<>]*)\s*(?::\s*([^{;]+))?"
)
METHOD_RE = re.compile(
    r"^\s*(?:public|internal|private|protected)\s+"
    r"(?:(?:static|virtual|override|abstract|sealed|async|extern|new|unsafe)\s+)*"
    r"([A-Za-z0-9_.<>?,\[\]\s]+?)\s+([A-Za-z_][A-Za-z0-9_]*)\s*\(([^)]*)\)"
)
SCRIPT_REF_RE = re.compile(
    r"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]{32}),\s*type:\s*\d+\}"
)
META_GUID_RE = re.compile(r"^guid:\s*([0-9a-fA-F]{32})", re.MULTILINE)


def _parse_cs_chunk(items: list[tuple[str, str]]) -> tuple[list[tuple], list[tuple]]:
    types_out: list[tuple] = []
    members_out: list[tuple] = []
    for asm, abs_path in items:
        try:
            text = Path(abs_path).read_text(encoding="utf-8", errors="replace")
        except OSError:
            continue
        rel = os.path.relpath(abs_path, ROOT)
        ns = ""
        cur_full = ""
        for lineno, line in enumerate(text.splitlines(), 1):
            if not line or line[0] == "/":
                continue
            m_ns = NS_RE.match(line)
            if m_ns:
                ns = m_ns.group(1)
                continue
            m_t = TYPE_RE.match(line)
            if m_t:
                kind = m_t.group(1)
                tname = m_t.group(2).split("<", 1)[0]
                bases = (m_t.group(3) or "").strip()
                if bases:
                    bases = re.sub(r"\s+", " ", bases.split("where ", 1)[0].strip())
                full = f"{ns}.{tname}" if ns else tname
                fid = unity_dll_file_id(ns, tname)
                cur_full = full
                types_out.append((asm, ns, tname, full, kind, bases, rel, lineno, fid))
                continue
            if cur_full and "(" in line and not line.lstrip().startswith(("if ", "for ", "while ", "switch ", "catch ", "return ")):
                m_m = METHOD_RE.match(line)
                if m_m:
                    ret = m_m.group(1).strip()
                    mname = m_m.group(2)
                    if mname not in ("if", "for", "while", "switch", "catch", "lock", "using"):
                        sig = f"{ret} {mname}({m_m.group(3).strip()})"
                        if len(sig) > 160:
                            sig = sig[:157] + "..."
                        members_out.append((cur_full, mname, "method", sig, rel, lineno))
    return (types_out, members_out)


def _scan_asset_chunk(paths: list[str]) -> list[tuple[str, str, str, int]]:
    rows: list[tuple[str, str, str, int]] = []
    for abs_path in paths:
        try:
            raw = Path(abs_path).read_bytes()
        except OSError:
            continue
        if b"m_Script:" not in raw:
            continue
        text = raw.decode("utf-8", errors="ignore")
        rel = os.path.relpath(abs_path, ROOT)
        ext = os.path.splitext(abs_path)[1].lstrip(".")
        seen: set[tuple[str, int]] = set()
        for m in SCRIPT_REF_RE.finditer(text):
            fid = int(m.group(1))
            guid = m.group(2).lower()
            key = (guid, fid)
            if key not in seen:
                seen.add(key)
                rows.append((rel, ext, guid, fid))
    return rows


def build_index(db_path: Path, with_assets: bool = True, with_re: bool = True) -> None:
    t0 = time.time()
    db_path.parent.mkdir(parents=True, exist_ok=True)
    tmp_db = db_path.with_suffix(".sqlite.tmp")
    if tmp_db.exists():
        tmp_db.unlink()

    conn = sqlite3.connect(str(tmp_db))
    conn.execute("PRAGMA journal_mode = OFF")
    conn.execute("PRAGMA synchronous = OFF")
    conn.execute("PRAGMA temp_store = MEMORY")

    conn.executescript(
        """
        CREATE TABLE meta_info (key TEXT PRIMARY KEY, value TEXT);
        CREATE TABLE cs_types (
            asm TEXT,
            namespace TEXT,
            name TEXT,
            full_name TEXT,
            kind TEXT,
            bases TEXT,
            file_path TEXT,
            line_no INTEGER,
            file_id INTEGER
        );
        CREATE TABLE cs_members (
            type_full TEXT,
            name TEXT,
            kind TEXT,
            signature TEXT,
            file_path TEXT,
            line_no INTEGER
        );
        CREATE TABLE guid_map (
            guid TEXT PRIMARY KEY,
            target_kind TEXT,
            target_name TEXT,
            asset_path TEXT
        );
        CREATE TABLE asset_scripts (
            asset_path TEXT,
            asset_kind TEXT,
            script_guid TEXT,
            file_id INTEGER,
            resolved_type TEXT
        );
        CREATE TABLE re_symbols (
            rva TEXT,
            size TEXT,
            symbol TEXT,
            asm TEXT,
            signature TEXT
        );
        CREATE TABLE re_strings (
            addr TEXT,
            idx INTEGER,
            label TEXT,
            text TEXT
        );
        """
    )

    # 1. Index C# sources (src/* + unity_client/Assets/Ldoe*)
    cs_inputs: list[tuple[str, str]] = []
    if SRC_DIR.exists():
        for dirpath, dirnames, filenames in os.walk(SRC_DIR):
            dirnames[:] = [d for d in dirnames if d not in ("bin", "obj", ".git")]
            rel_parts = Path(dirpath).relative_to(SRC_DIR).parts
            asm = rel_parts[0] if rel_parts else "src"
            for fn in filenames:
                if fn.endswith(".cs"):
                    cs_inputs.append((asm, os.path.join(dirpath, fn)))
    for sub in ("LdoeRuntime", "LdoeDev", "LdoeTests"):
        d = ASSETS_DIR / sub
        if d.exists():
            for dirpath, _, filenames in os.walk(d):
                for fn in filenames:
                    if fn.endswith(".cs"):
                        cs_inputs.append((sub, os.path.join(dirpath, fn)))

    workers = min(8, max(2, os.cpu_count() or 4))
    chunk_size = max(200, len(cs_inputs) // (workers * 4) + 1)
    chunks = [cs_inputs[i : i + chunk_size] for i in range(0, len(cs_inputs), chunk_size)]

    t_cs = time.time()
    all_types: list[tuple] = []
    all_members: list[tuple] = []
    with ProcessPoolExecutor(max_workers=workers) as pool:
        for t_rows, m_rows in pool.map(_parse_cs_chunk, chunks):
            all_types.extend(t_rows)
            all_members.extend(m_rows)

    conn.executemany("INSERT INTO cs_types VALUES (?,?,?,?,?,?,?,?,?)", all_types)
    conn.executemany("INSERT INTO cs_members VALUES (?,?,?,?,?,?)", all_members)
    print(f"[index] C#: {len(cs_inputs)} files -> {len(all_types)} types, {len(all_members)} methods ({time.time() - t_cs:.2f}s)")

    # Build lookup maps for resolving Unity prefab m_Script references
    guid_to_asm: dict[str, str] = {}
    guid_to_cs: dict[str, str] = {}
    guid_rows: list[tuple[str, str, str, str]] = []

    plugins_dir = ASSETS_DIR / "Plugins"
    if plugins_dir.exists():
        for meta in plugins_dir.glob("*.dll.meta"):
            m = META_GUID_RE.search(meta.read_text(errors="ignore"))
            if m:
                g = m.group(1).lower()
                asm_name = meta.name[:-9]  # strip .dll.meta
                guid_to_asm[g] = asm_name
                guid_rows.append((g, "dll", asm_name, os.path.relpath(meta, ROOT)))

    for sub in ("LdoeRuntime", "LdoeDev", "LdoeTests", "Scripts"):
        d = ASSETS_DIR / sub
        if not d.exists():
            continue
        for dirpath, _, filenames in os.walk(d):
            for fn in filenames:
                if fn.endswith(".cs.meta"):
                    p = os.path.join(dirpath, fn)
                    try:
                        m = META_GUID_RE.search(Path(p).read_text(errors="ignore"))
                    except OSError:
                        continue
                    if m:
                        g = m.group(1).lower()
                        cls = fn[:-8]
                        guid_to_cs[g] = cls
                        guid_rows.append((g, "cs", cls, os.path.relpath(p, ROOT)))

    conn.executemany("INSERT OR REPLACE INTO guid_map VALUES (?,?,?,?)", guid_rows)

    # (asm, file_id) -> full_name and fallback file_id -> full_name
    asm_fid_map: dict[tuple[str, int], str] = {}
    fid_map: dict[int, str] = {}
    for asm, _ns, _name, full, _kind, _bases, _fp, _ln, fid in all_types:
        asm_fid_map[(asm, fid)] = full
        if fid not in fid_map:
            fid_map[fid] = full

    # 2. Index Unity Prefabs / Scenes / Assets -> Script refs
    asset_count = 0
    if with_assets and ASSETS_DIR.exists():
        t_as = time.time()
        asset_files: list[str] = []
        for dirpath, dirnames, filenames in os.walk(ASSETS_DIR):
            dirnames[:] = [d for d in dirnames if d not in ("Plugins", "Texture2D", "AudioClip", "AnimationClip", "Mesh", "Shader")]
            for fn in filenames:
                if fn.endswith((".prefab", ".unity", ".asset")):
                    asset_files.append(os.path.join(dirpath, fn))

        a_chunk_size = max(100, len(asset_files) // (workers * 4) + 1)
        a_chunks = [asset_files[i : i + a_chunk_size] for i in range(0, len(asset_files), a_chunk_size)]
        resolved_rows: list[tuple[str, str, str, int, str]] = []
        with ProcessPoolExecutor(max_workers=workers) as pool:
            for chunk_rows in pool.map(_scan_asset_chunk, a_chunks):
                for rel, ext, guid, fid in chunk_rows:
                    resolved = ""
                    if guid in guid_to_cs:
                        resolved = guid_to_cs[guid]
                    elif guid in guid_to_asm:
                        asm = guid_to_asm[guid]
                        resolved = asm_fid_map.get((asm, fid)) or fid_map.get(fid) or f"{asm}:fileID={fid}"
                    elif fid in fid_map:
                        resolved = fid_map[fid]
                    resolved_rows.append((rel, ext, guid, fid, resolved))

        conn.executemany("INSERT INTO asset_scripts VALUES (?,?,?,?,?)", resolved_rows)
        asset_count = len(resolved_rows)
        print(f"[index] Assets: {len(asset_files)} YAML files -> {asset_count} script links ({time.time() - t_as:.2f}s)")

    # 3. Index RE tables (rva_symbols.tsv + data_strings.tsv)
    re_sym_count = 0
    re_str_count = 0
    if with_re and RE_INDEX_DIR.exists():
        t_re = time.time()
        rva_path = RE_INDEX_DIR / "rva_symbols.tsv"
        if rva_path.exists():
            batch = []
            with open(rva_path, "r", encoding="utf-8", errors="replace") as f:
                for line in f:
                    parts = line.rstrip("\n").split("\t")
                    if len(parts) >= 5:
                        batch.append((parts[0], parts[1], parts[2], parts[3], parts[4]))
                        if len(batch) >= 20000:
                            conn.executemany("INSERT INTO re_symbols VALUES (?,?,?,?,?)", batch)
                            re_sym_count += len(batch)
                            batch.clear()
            if batch:
                conn.executemany("INSERT INTO re_symbols VALUES (?,?,?,?,?)", batch)
                re_sym_count += len(batch)

        str_path = RE_INDEX_DIR / "data_strings.tsv"
        if str_path.exists():
            batch = []
            with open(str_path, "r", encoding="utf-8", errors="replace") as f:
                for line in f:
                    parts = line.rstrip("\n").split("\t", 3)
                    if len(parts) >= 4:
                        idx_i = int(parts[1]) if parts[1].isdigit() else -1
                        batch.append((parts[0], idx_i, parts[2], parts[3]))
                        if len(batch) >= 20000:
                            conn.executemany("INSERT INTO re_strings VALUES (?,?,?,?)", batch)
                            re_str_count += len(batch)
                            batch.clear()
            if batch:
                conn.executemany("INSERT INTO re_strings VALUES (?,?,?,?)", batch)
                re_str_count += len(batch)
        print(f"[index] RE: {re_sym_count} symbols, {re_str_count} strings ({time.time() - t_re:.2f}s)")

    # 4. Build B-tree indexes
    t_idx = time.time()
    conn.executescript(
        """
        CREATE INDEX idx_cs_types_name ON cs_types(name COLLATE NOCASE);
        CREATE INDEX idx_cs_types_full ON cs_types(full_name COLLATE NOCASE);
        CREATE INDEX idx_cs_types_bases ON cs_types(bases COLLATE NOCASE);
        CREATE INDEX idx_cs_types_fid ON cs_types(file_id);
        CREATE INDEX idx_cs_members_name ON cs_members(name COLLATE NOCASE);
        CREATE INDEX idx_cs_members_type ON cs_members(type_full COLLATE NOCASE);
        CREATE INDEX idx_asset_scripts_type ON asset_scripts(resolved_type COLLATE NOCASE);
        CREATE INDEX idx_asset_scripts_path ON asset_scripts(asset_path COLLATE NOCASE);
        CREATE INDEX idx_asset_scripts_fid ON asset_scripts(file_id);
        CREATE INDEX idx_re_symbols_sym ON re_symbols(symbol COLLATE NOCASE);
        CREATE INDEX idx_re_symbols_rva ON re_symbols(rva);
        CREATE INDEX idx_re_strings_text ON re_strings(text COLLATE NOCASE);
        """
    )
    conn.executemany(
        "INSERT OR REPLACE INTO meta_info VALUES (?,?)",
        [
            ("built_at", str(int(time.time()))),
            ("cs_types", str(len(all_types))),
            ("cs_members", str(len(all_members))),
            ("asset_scripts", str(asset_count)),
            ("re_symbols", str(re_sym_count)),
            ("re_strings", str(re_str_count)),
        ],
    )
    conn.commit()
    conn.close()
    tmp_db.replace(db_path)
    size_mb = db_path.stat().st_size / (1024 * 1024)
    print(f"[index] Done -> {db_path} ({size_mb:.1f} MB, total {time.time() - t0:.2f}s, indexes {time.time() - t_idx:.2f}s)")


def query_index(db_path: Path, kind: str, query: str, limit: int = 30) -> int:
    if not db_path.exists():
        print(f"Index not built yet at {db_path}. Run `./scripts/ldoe index` first.", file=sys.stderr)
        return 1

    t0 = time.perf_counter()
    conn = sqlite3.connect(f"file:{db_path}?mode=ro", uri=True)
    cur = conn.cursor()
    like = f"%{query}%"
    printed = 0

    if kind in ("sym", "type", "any"):
        rows = cur.execute(
            "SELECT kind, full_name, bases, file_path, line_no, file_id FROM cs_types "
            "WHERE name LIKE ? OR full_name LIKE ? ORDER BY (CASE WHEN lower(name)=lower(?) THEN 0 ELSE 1 END), length(full_name) LIMIT ?",
            (like, like, query, limit),
        ).fetchall()
        if rows:
            print(f"=== C# Types ({len(rows)}) ===")
            for k, full, bases, fp, ln, fid in rows:
                b = f" : {bases}" if bases else ""
                print(f"  [{k:9s}] {full}{b}  ({fp}:{ln}) [fileID={fid}]")
                printed += 1

    if kind in ("method", "member", "any"):
        rem = max(5, limit - printed) if kind == "any" else limit
        rows = cur.execute(
            "SELECT type_full, signature, file_path, line_no FROM cs_members "
            "WHERE name LIKE ? OR (type_full || '.' || name) LIKE ? "
            "ORDER BY (CASE WHEN lower(name)=lower(?) THEN 0 ELSE 1 END), length(type_full) LIMIT ?",
            (like, like, query, rem),
        ).fetchall()
        if rows:
            print(f"=== C# Methods ({len(rows)}) ===")
            for tf, sig, fp, ln in rows:
                print(f"  {tf} :: {sig}  ({fp}:{ln})")
                printed += 1

    if kind == "inherits":
        rows = cur.execute(
            "SELECT kind, full_name, bases, file_path, line_no FROM cs_types "
            "WHERE bases LIKE ? ORDER BY full_name LIMIT ?",
            (like, limit),
        ).fetchall()
        print(f"=== Subtypes of '{query}' ({len(rows)}) ===")
        for k, full, bases, fp, ln in rows:
            print(f"  [{k:9s}] {full} : {bases}  ({fp}:{ln})")
            printed += 1

    if kind in ("prefab", "asset", "uses", "any"):
        rem = max(10, limit) if kind != "any" else min(15, limit)
        if query.lstrip("-").isdigit():
            rows = cur.execute(
                "SELECT asset_path, asset_kind, resolved_type, file_id FROM asset_scripts "
                "WHERE file_id = ? LIMIT ?",
                (int(query), rem),
            ).fetchall()
        else:
            rows = cur.execute(
                "SELECT asset_path, asset_kind, resolved_type, file_id FROM asset_scripts "
                "WHERE resolved_type LIKE ? OR asset_path LIKE ? LIMIT ?",
                (like, like, rem),
            ).fetchall()
        if rows:
            print(f"=== Unity Assets <-> Scripts ({len(rows)}) ===")
            for ap, ak, rt, fid in rows:
                print(f"  [{ak:6s}] {ap}  ->  {rt or f'fileID={fid}'}")
                printed += 1

    if kind == "re":
        if query.lower().startswith("0x"):
            rows = cur.execute(
                "SELECT rva, size, asm, symbol, signature FROM re_symbols WHERE rva = ? LIMIT ?",
                (query.lower(), limit),
            ).fetchall()
        else:
            rows = cur.execute(
                "SELECT rva, size, asm, symbol, signature FROM re_symbols WHERE symbol LIKE ? LIMIT ?",
                (like, limit),
            ).fetchall()
        print(f"=== RE Symbols ({len(rows)}) ===")
        for rva, sz, asm, sym, sig in rows:
            print(f"  {rva} ({sz}) [{asm}] {sym}  | {sig}")
            printed += 1

    if kind == "str":
        rows = cur.execute(
            "SELECT addr, label, text FROM re_strings WHERE text LIKE ? OR label LIKE ? LIMIT ?",
            (like, like, limit),
        ).fetchall()
        print(f"=== RE Strings ({len(rows)}) ===")
        for addr, lbl, txt in rows:
            print(f"  {addr} [{lbl}] {txt[:120]}")
            printed += 1

    dt_ms = (time.perf_counter() - t0) * 1000.0
    if printed == 0:
        print(f"(no matches for {kind} '{query}', {dt_ms:.1f} ms)")
    else:
        print(f"({printed} results in {dt_ms:.1f} ms)")
    conn.close()
    return 0


def main() -> int:
    ap = argparse.ArgumentParser(description="Build or query unified LDOE SQLite index")
    ap.add_argument("--db", default=str(DEFAULT_DB))
    sub = ap.add_subparsers(dest="cmd", required=True)

    pb = sub.add_parser("build")
    pb.add_argument("--no-assets", action="store_true")
    pb.add_argument("--no-re", action="store_true")

    pq = sub.add_parser("query")
    pq.add_argument("kind", choices=["any", "sym", "type", "method", "member", "inherits", "prefab", "asset", "uses", "re", "str"])
    pq.add_argument("q")
    pq.add_argument("--limit", type=int, default=30)

    args = ap.parse_args()
    db_path = Path(args.db)
    if args.cmd == "build":
        build_index(db_path, with_assets=not args.no_assets, with_re=not args.no_re)
        return 0
    return query_index(db_path, args.kind, args.q, limit=args.limit)


if __name__ == "__main__":
    raise SystemExit(main())
