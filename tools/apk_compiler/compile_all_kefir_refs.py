"""Compiles ALL 328 Kefir server GameReferences tables (refs.dec + refs.idx) AND ALL 127
references_client tables (MessagePack) into an O(1) lazy-loaded packs/kefir_refs.ldoepak archive!

Gives Godot zero-overhead O(1) access to 100% of Kefir's real game database:
  - refs/<table_name>   (all 328 server tables: items, locations, locations_view, global_maps,
                         global_maps_view, builder_furnitures, builder_grades, avatars,
                         resource_objects, loot_objects, quests_new, researches, ...)
  - client/<table_name> (all 127 client tables: procedural_locations, craft_recipes, map_points, ...)
  - _manifest           (complete table catalog with entry counts & byte sizes)
"""
from __future__ import annotations

import gzip
import json
import struct
import sys
import time
from pathlib import Path
from typing import Any

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
EMU_DUMP = Path("/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af/scratch/emu_dump/sdcard_files")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk


def _unpack_msgpack(buf: bytes) -> Any:
    pos = 0

    def read() -> Any:
        nonlocal pos
        b = buf[pos]
        pos += 1
        if b <= 0x7F:
            return b
        if b >= 0xE0:
            return b - 256
        if 0x80 <= b <= 0x8F:
            return {str(read()): read() for _ in range(b & 0x0F)}
        if 0x90 <= b <= 0x9F:
            return [read() for _ in range(b & 0x0F)]
        if 0xA0 <= b <= 0xBF:
            cnt = b & 0x1F
            s = buf[pos : pos + cnt]
            pos += cnt
            return s.decode("utf-8", errors="replace")
        if b == 0xC0:
            return None
        if b == 0xC2:
            return False
        if b == 0xC3:
            return True
        if b == 0xC4:
            cnt = buf[pos]; pos += 1; s = buf[pos : pos + cnt]; pos += cnt; return s.hex()
        if b == 0xC5:
            (cnt,) = struct.unpack_from(">H", buf, pos); pos += 2; s = buf[pos : pos + cnt]; pos += cnt; return s.hex()
        if b == 0xC6:
            (cnt,) = struct.unpack_from(">I", buf, pos); pos += 4; s = buf[pos : pos + cnt]; pos += cnt; return s.hex()
        if b == 0xCA:
            (v,) = struct.unpack_from(">f", buf, pos); pos += 4; return round(v, 5)
        if b == 0xCB:
            (v,) = struct.unpack_from(">d", buf, pos); pos += 8; return v
        if b == 0xCC:
            v = buf[pos]; pos += 1; return v
        if b == 0xCD:
            (v,) = struct.unpack_from(">H", buf, pos); pos += 2; return v
        if b == 0xCE:
            (v,) = struct.unpack_from(">I", buf, pos); pos += 4; return v
        if b == 0xCF:
            (v,) = struct.unpack_from(">Q", buf, pos); pos += 8; return v
        if b == 0xD0:
            (v,) = struct.unpack_from(">b", buf, pos); pos += 1; return v
        if b == 0xD1:
            (v,) = struct.unpack_from(">h", buf, pos); pos += 2; return v
        if b == 0xD2:
            (v,) = struct.unpack_from(">i", buf, pos); pos += 4; return v
        if b == 0xD3:
            (v,) = struct.unpack_from(">q", buf, pos); pos += 8; return v
        if b == 0xD9:
            cnt = buf[pos]; pos += 1; s = buf[pos : pos + cnt]; pos += cnt; return s.decode("utf-8", errors="replace")
        if b == 0xDA:
            (cnt,) = struct.unpack_from(">H", buf, pos); pos += 2; s = buf[pos : pos + cnt]; pos += cnt; return s.decode("utf-8", errors="replace")
        if b == 0xDB:
            (cnt,) = struct.unpack_from(">I", buf, pos); pos += 4; s = buf[pos : pos + cnt]; pos += cnt; return s.decode("utf-8", errors="replace")
        if b == 0xDC:
            (cnt,) = struct.unpack_from(">H", buf, pos); pos += 2; return [read() for _ in range(cnt)]
        if b == 0xDD:
            (cnt,) = struct.unpack_from(">I", buf, pos); pos += 4; return [read() for _ in range(cnt)]
        if b == 0xDE:
            (cnt,) = struct.unpack_from(">H", buf, pos); pos += 2; return {str(read()): read() for _ in range(cnt)}
        if b == 0xDF:
            (cnt,) = struct.unpack_from(">I", buf, pos); pos += 4; return {str(read()): read() for _ in range(cnt)}
        raise ValueError(f"Unknown msgpack byte 0x{b:02x}")

    return read()


def main() -> None:
    t0 = time.time()
    dec_path = EMU_DUMP / "ba639bf1d655ab47edd76b26087c113e.refs.dec"
    idx_path = EMU_DUMP / "ba639bf1d655ab47edd76b26087c113e.refs.idx"
    cli_path = EMU_DUMP / "f879ece59a14fb148ba68fd84ff6b6d8.bytes"

    dec_b = dec_path.read_bytes()
    idx_b = idx_path.read_bytes()

    p = 0
    _, n_ints = struct.unpack_from("<II", dec_b, p); p += 8
    ints = struct.unpack_from(f"<{n_ints}q", dec_b, p); p += n_ints * 8
    _, n_dbls = struct.unpack_from("<II", dec_b, p); p += 8
    dbls = struct.unpack_from(f"<{n_dbls}d", dec_b, p); p += n_dbls * 8
    (n_bools,) = struct.unpack_from("<I", dec_b, p); p += 4
    bools = [bool(dec_b[p + i]) for i in range(n_bools)]; p += n_bools
    (n_strs,) = struct.unpack_from("<I", dec_b, p); p += 4
    strs: list[str] = []
    for _ in range(n_strs):
        (ln,) = struct.unpack_from("<I", dec_b, p); p += 4
        strs.append(dec_b[p : p + ln].decode("utf-8", errors="replace")); p += ln

    _, n_top = struct.unpack_from("<QI", idx_b, 0)
    sections: list[tuple[str, int, int]] = []
    pos = 12
    for _ in range(n_top):
        sl = idx_b[pos]; pos += 1
        sn = idx_b[pos : pos + sl].decode("utf-8"); pos += sl
        o0, o1 = struct.unpack_from("<QQ", idx_b, pos); pos += 16
        sections.append((sn, o0, o1))

    out_path = PACKS_DIR / "kefir_refs.ldoepak"
    tmp_path = PACKS_DIR / "kefir_refs.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)

    manifest: dict[str, Any] = {"server_tables": {}, "client_tables": {}}
    srv_ok = 0
    for sn, off0, off1 in sections:
        q = off0

        def read() -> Any:
            nonlocal q
            tag = dec_b[q]; q += 1
            if tag == 0:
                (cnt,) = struct.unpack_from("<I", dec_b, q); q += 4
                return {str(read()): read() for _ in range(cnt)}
            if tag == 1:
                (cnt,) = struct.unpack_from("<I", dec_b, q); q += 4
                return [read() for _ in range(cnt)]
            if tag == 2:
                pt = dec_b[q]; q += 1
                if pt == 0:
                    return None
                (idx,) = struct.unpack_from("<I", dec_b, q); q += 4
                if pt in (1, 2):
                    return ints[idx]
                if pt == 3:
                    return dbls[idx]
                if pt == 4:
                    return bools[idx]
                if pt == 5:
                    return strs[idx]
                raise ValueError(f"pt={pt}")
            raise ValueError(f"tag={tag}")

        obj = read()
        assert q == off1, f"{sn}: {q} != {off1}"
        blob = json.dumps(obj, separators=(",", ":"), ensure_ascii=False).encode("utf-8")
        w.add(f"refs/{sn}", blob, lpk.KIND_CONFIG_JSON, compress=True, dedup=False)
        manifest["server_tables"][sn] = {"entries": len(obj) if hasattr(obj, "__len__") else 1, "json_bytes": len(blob)}
        srv_ok += 1

    # All 127 client references tables
    cli_ok = 0
    if cli_path.exists():
        cli_root = _unpack_msgpack(gzip.decompress(cli_path.read_bytes()))
        crefs = cli_root.get("references", {}) if isinstance(cli_root, dict) else {}
        for cn, cobj in crefs.items():
            blob = json.dumps(cobj, separators=(",", ":"), ensure_ascii=False).encode("utf-8")
            w.add(f"client/{cn}", blob, lpk.KIND_CONFIG_JSON, compress=True, dedup=False)
            manifest["client_tables"][cn] = {"entries": len(cobj) if hasattr(cobj, "__len__") else 1, "json_bytes": len(blob)}
            cli_ok += 1

    w.add("_manifest", json.dumps(manifest, separators=(",", ":")).encode("utf-8"), lpk.KIND_CONFIG_JSON, compress=True, dedup=False)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(out_path)
    print(f"[KEFIR REFS FULL DB DONE in {time.time() - t0:.1f}s] server_tables={srv_ok}/{len(sections)}, client_tables={cli_ok}, kefir_refs.ldoepak={st['pack_bytes']/1e6:.2f} MB")


if __name__ == "__main__":
    main()
