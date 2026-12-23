"""Atomically merges scratch/extra_scenes_compiled.json into packs/scenes.ldoepak.

Idempotent and safe: preserves all existing scenes/prefabs/elev_mesh records in
packs/scenes.ldoepak, adds or updates every scene in extra_scenes_compiled.json,
writes packs/scenes.ldoepak.new, verifies with lpk.verify_lpk(), and swaps atomically.
Optionally extracts and appends any missing non-empty meshes to packs/meshes.ldoepak
via --pack-missing-meshes.

Usage:
  python3 tools/apk_compiler/merge_extra_scenes.py --dry-run
  python3 tools/apk_compiler/merge_extra_scenes.py
  python3 tools/apk_compiler/merge_extra_scenes.py --pack-missing-meshes
"""
from __future__ import annotations

import argparse
import json
import struct
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

import zstandard

warnings.filterwarnings("ignore")

ROOT_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe")
APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = ROOT_DIR / "packs"
EXTRA_JSON = ROOT_DIR / "scratch" / "extra_scenes_compiled.json"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import unity_mesh


def _read_lpk_all(pack_path: Path) -> list[tuple[str, bytes, int]]:
    """Reads all decompressed (key, raw_bytes, kind) records from an LPK1 archive."""
    dctx = zstandard.ZstdDecompressor()
    data = pack_path.read_bytes()
    magic, ver, cnt, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    if magic != lpk.MAGIC or ver != lpk.VERSION:
        raise ValueError(f"Invalid LPK1 header in {pack_path}")
    toc_raw = dctx.decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    pos = 0
    out: list[tuple[str, bytes, int]] = []
    for _ in range(cnt):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        key = toc_raw[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        payload = data[off : off + csz]
        raw = dctx.decompress(payload, max_output_size=rsz) if flags == lpk.FLAG_ZSTD else payload
        out.append((key, raw, kind))
    return out


def _read_lpk_keys(pack_path: Path) -> set[str]:
    dctx = zstandard.ZstdDecompressor()
    with pack_path.open("rb") as f:
        hdr = f.read(28)
        _magic, _ver, cnt, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", hdr)
        f.seek(idx_off)
        toc_raw = dctx.decompress(f.read(idx_zsz), max_output_size=idx_rsz)
    pos = 0
    keys: set[str] = set()
    for _ in range(cnt):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        keys.add(toc_raw[pos : pos + klen].decode("utf-8"))
        pos += klen + 18
    return keys


def _collect_scene_meshes(extra_scenes: dict[str, Any]) -> set[str]:
    needed: set[str] = set()
    for sc in extra_scenes.values():
        for ri in sc.get("render_items", []):
            mk = ri.get("mesh", "")
            if mk:
                needed.add(mk)
        for d in sc.get("doors", []):
            mk = d.get("mesh", "")
            if mk:
                needed.add(mk)
        for r_items in sc.get("rooms", {}).values():
            for ri in r_items:
                mk = ri.get("mesh", "")
                if mk:
                    needed.add(mk)
    return needed


def _pack_missing_meshes(missing_keys: list[str], index: dict[str, Any], dry_run: bool) -> int:
    if not missing_keys:
        return 0
    if dry_run:
        print(f"  [DRY-RUN] Would extract and append {len(missing_keys)} missing meshes to packs/meshes.ldoepak")
        return len(missing_keys)

    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    cab_to_bundle: dict[str, str] = index.get("cab_to_bundle", {})
    by_bundle: dict[str, set[int]] = {}
    for mk in missing_keys:
        if ":" not in mk:
            continue
        cab, pid_s = mk.split(":", 1)
        b = cab_to_bundle.get(cab)
        if b:
            by_bundle.setdefault(b, set()).add(int(pid_s))

    extracted: dict[str, bytes] = {}
    with zipfile.ZipFile(APK_PATH, "r") as zf:
        for bname, pids in by_bundle.items():
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            for obj in env.objects:
                if obj.type.name == "Mesh" and obj.path_id in pids:
                    d = obj.read()
                    enc = unity_mesh.encode_unity_mesh_lms1(d)
                    if enc is not None:
                        canon = f"{obj.assets_file.name}:{obj.path_id}"
                        extracted[canon] = enc[0]

    if not extracted:
        return 0

    mesh_pack = PACKS_DIR / "meshes.ldoepak"
    dctx = zstandard.ZstdDecompressor()
    toc: list[tuple[str, int, int, int, int, int]] = []
    with mesh_pack.open("rb") as f:
        hdr = f.read(28)
        _magic, _ver, cnt, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", hdr)
        f.seek(idx_off)
        toc_raw = dctx.decompress(f.read(idx_zsz), max_output_size=idx_rsz)
        pos = 0
        for _ in range(cnt):
            (klen,) = struct.unpack_from("<H", toc_raw, pos)
            pos += 2
            key = toc_raw[pos : pos + klen].decode("utf-8")
            pos += klen
            off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
            pos += 18
            toc.append((key, off, csz, rsz, flags, kind))

    tmp_pack = PACKS_DIR / "meshes.ldoepak.new"
    cctx = zstandard.ZstdCompressor(level=5)
    new_toc: list[tuple[str, int, int, int, int, int]] = []
    with mesh_pack.open("rb") as src, tmp_pack.open("wb") as dst:
        dst.write(b"\x00" * 28)
        for key, off, csz, rsz, flags, kind in toc:
            src.seek(off)
            raw_c = src.read(csz)
            new_off = dst.tell()
            dst.write(raw_c)
            new_toc.append((key, new_off, csz, rsz, flags, kind))
        for key, blob in sorted(extracted.items()):
            comp = cctx.compress(blob)
            if len(comp) < len(blob):
                payload, flags = comp, lpk.FLAG_ZSTD
            else:
                payload, flags = blob, lpk.FLAG_RAW
            new_off = dst.tell()
            dst.write(payload)
            new_toc.append((key, new_off, len(payload), len(blob), flags, lpk.KIND_MESH))
        idx_off_new = dst.tell()
        toc_buf = bytearray()
        for key, off, csz, rsz, flags, kind in sorted(new_toc):
            kb = key.encode("utf-8")
            toc_buf += struct.pack("<H", len(kb)) + kb + struct.pack("<QIIBB", off, csz, rsz, flags, kind)
        toc_comp = cctx.compress(bytes(toc_buf))
        dst.write(toc_comp)
        dst.seek(0)
        dst.write(struct.pack("<4sIIQII", lpk.MAGIC, lpk.VERSION, len(new_toc), idx_off_new, len(toc_comp), len(toc_buf)))

    lpk.verify_lpk(tmp_pack)
    tmp_pack.replace(mesh_pack)
    lpk.verify_lpk(mesh_pack)
    print(f"  [MESHES] Appended +{len(extracted)} meshes -> packs/meshes.ldoepak ({len(new_toc)} total)")
    return len(extracted)


def main() -> None:
    parser = argparse.ArgumentParser(description="Merge compiled extra outdoor scenes into packs/scenes.ldoepak.")
    parser.add_argument("--dry-run", action="store_true", help="Verify inputs and report stats without modifying packs/")
    parser.add_argument("--pack-missing-meshes", action="store_true", help="Extract and append any missing scene meshes to packs/meshes.ldoepak")
    parser.add_argument("--input", type=Path, default=EXTRA_JSON, help="Path to extra_scenes_compiled.json")
    args = parser.parse_args()

    t0 = time.time()
    scenes_pack = PACKS_DIR / "scenes.ldoepak"
    meshes_pack = PACKS_DIR / "meshes.ldoepak"
    idx_path = PACKS_DIR / "index.json"

    if not args.input.exists():
        raise FileNotFoundError(f"Compiled extra scenes not found: {args.input}")
    if not scenes_pack.exists():
        raise FileNotFoundError(f"Base pack not found: {scenes_pack}")

    extra_scenes: dict[str, Any] = json.loads(args.input.read_text(encoding="utf-8"))
    existing_records = _read_lpk_all(scenes_pack)
    existing_keys = [k for k, _, _ in existing_records]

    mesh_keys = _read_lpk_keys(meshes_pack)
    needed_meshes = _collect_scene_meshes(extra_scenes)
    missing_meshes = sorted(k for k in needed_meshes if k not in mesh_keys)

    print(
        f"[MERGE] Existing packs/scenes.ldoepak: {len(existing_records)} entries ({scenes_pack.stat().st_size / 1024:.1f} KB)\n"
        f"        Existing keys: {existing_keys}\n"
        f"        Incoming scenes: {sorted(extra_scenes.keys())}\n"
        f"        Unique scene meshes referenced: {len(needed_meshes)}, missing in meshes.ldoepak: {len(missing_meshes)}"
    )

    if missing_meshes:
        if args.pack_missing_meshes:
            idx = json.loads(idx_path.read_text(encoding="utf-8"))
            _pack_missing_meshes(missing_meshes, idx, args.dry_run)
        else:
            print(f"  [WARN] {len(missing_meshes)} missing meshes (re-run with --pack-missing-meshes): {missing_meshes[:5]}")

    incoming_ids = set(extra_scenes.keys())
    kept = [(k, raw, kind) for k, raw, kind in existing_records if k not in incoming_ids]
    merged_count = len(kept) + len(extra_scenes)

    if args.dry_run:
        raw_extra = sum(len(json.dumps(v, separators=(",", ":")).encode("utf-8")) for v in extra_scenes.values())
        print(
            f"[DRY-RUN OK] Would merge {len(existing_records)} -> {merged_count} entries "
            f"(+{len(extra_scenes)} extra scenes, {raw_extra / 1024:.1f} KB uncompressed JSON) in {time.time() - t0:.2f}s. "
            f"No files modified."
        )
        return

    tmp_pack = PACKS_DIR / "scenes.ldoepak.new"
    writer = lpk.LpkWriter(tmp_pack, zstd_level=6)
    for k, raw, kind in kept:
        writer.add(k, raw, kind, compress=True, dedup=False)
    for sid, spec in sorted(extra_scenes.items()):
        blob = json.dumps(spec, separators=(",", ":")).encode("utf-8")
        writer.add(sid, blob, lpk.KIND_SCENE_JSON, compress=True, dedup=False)
    st = writer.close()

    cnt_new, sz_new = lpk.verify_lpk(tmp_pack)
    assert cnt_new == merged_count, f"Entry count mismatch: {cnt_new} != {merged_count}"
    tmp_pack.replace(scenes_pack)
    cnt_final, sz_final = lpk.verify_lpk(scenes_pack)

    if idx_path.exists():
        idx = json.loads(idx_path.read_text(encoding="utf-8"))
        idx.setdefault("stats", {})["scenes"] = st
        tmp_idx = PACKS_DIR / "index.json.new"
        tmp_idx.write_text(json.dumps(idx, separators=(",", ":")), encoding="utf-8")
        tmp_idx.replace(idx_path)

    print(
        f"[MERGE DONE] packs/scenes.ldoepak: {len(existing_records)} -> {cnt_final} entries "
        f"({sz_final / 1024:.1f} KB, verified by lpk.verify_lpk) in {time.time() - t0:.2f}s"
    )


if __name__ == "__main__":
    main()
