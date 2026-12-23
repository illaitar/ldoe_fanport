"""Incremental repacker: scans all APK bundles for any Mesh missing from packs/meshes.ldoepak
(e.g. Unity 6 meshes with 4-component normals) and appends them without rebuilding textures/audio."""
from __future__ import annotations

import concurrent.futures
import json
import struct
import sys
import time
import zipfile
from pathlib import Path

import UnityPy
import zstandard

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import unity_mesh

_ZF: zipfile.ZipFile | None = None
_HAVE: set[str] = set()


def _init_worker(apk_str: str, have_keys: set[str]) -> None:
    global _ZF, _HAVE
    _ZF = zipfile.ZipFile(apk_str, "r")
    _HAVE = have_keys
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"


def _scan_bundle(entry: str) -> list[tuple[str, str, bytes]]:
    assert _ZF is not None
    out: list[tuple[str, str, bytes]] = []
    try:
        env = UnityPy.load(_ZF.read(entry))
    except Exception:
        return out
    for obj in env.objects:
        if obj.type.name != "Mesh":
            continue
        cab = obj.assets_file.name if obj.assets_file else "unknown"
        canon = f"{cab}:{obj.path_id}"
        if canon in _HAVE:
            continue
        try:
            d = obj.read()
            enc = unity_mesh.encode_unity_mesh_lms1(d)
            if enc is not None:
                blob, _meta = enc
                out.append((canon, d.m_Name or "", blob))
        except Exception:
            pass
    return out


def main() -> None:
    t0 = time.time()
    apk_path = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
    packs_dir = Path("packs")
    mesh_pack = packs_dir / "meshes.ldoepak"
    idx_path = packs_dir / "index.json"

    dctx = zstandard.ZstdDecompressor()
    toc: list[tuple[str, int, int, int, int, int]] = []
    with open(mesh_pack, "rb") as f:
        hdr = f.read(28)
        _magic, _ver, cnt, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", hdr)
        f.seek(idx_off)
        toc_raw = dctx.decompress(f.read(idx_zsz), max_output_size=idx_rsz)
        pos = 0
        for _ in range(cnt):
            (klen,) = struct.unpack_from("<H", toc_raw, pos)
            pos += 2
            key = toc_raw[pos : pos + klen].decode()
            pos += klen
            off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
            pos += 18
            toc.append((key, off, csz, rsz, flags, kind))

    existing_keys = {t[0] for t in toc}
    print(f"[REPACK] Existing meshes: {len(existing_keys)}", flush=True)

    with zipfile.ZipFile(apk_path, "r") as z:
        bundles = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    print(f"[REPACK] Scanning {len(bundles)} bundles across 8 workers...", flush=True)

    new_meshes: dict[str, bytes] = {}
    new_names: dict[str, list[str]] = {}
    with concurrent.futures.ProcessPoolExecutor(
        max_workers=8, initializer=_init_worker, initargs=(str(apk_path), existing_keys)
    ) as pool:
        for res in pool.map(_scan_bundle, bundles, chunksize=32):
            for canon, name, blob in res:
                new_meshes[canon] = blob
                if name:
                    new_names.setdefault(name, []).append(canon)

    print(f"[REPACK] Recovered {len(new_meshes)} missing meshes in {time.time() - t0:.1f}s!", flush=True)
    if not new_meshes:
        return

    tmp_pack = packs_dir / "meshes.ldoepak.new"
    cctx = zstandard.ZstdCompressor(level=5)
    new_toc: list[tuple[str, int, int, int, int, int]] = []
    with open(mesh_pack, "rb") as src, open(tmp_pack, "wb") as dst:
        dst.write(b"\x00" * 28)
        for key, off, csz, rsz, flags, kind in toc:
            src.seek(off)
            raw_c = src.read(csz)
            new_off = dst.tell()
            dst.write(raw_c)
            new_toc.append((key, new_off, csz, rsz, flags, kind))
        for key, blob in new_meshes.items():
            comp = cctx.compress(blob)
            if len(comp) < len(blob):
                payload, flags = comp, 1
            else:
                payload, flags = blob, 0
            new_off = dst.tell()
            dst.write(payload)
            new_toc.append((key, new_off, len(payload), len(blob), flags, lpk.KIND_MESH))
        idx_off = dst.tell()
        toc_buf = bytearray()
        for key, off, csz, rsz, flags, kind in new_toc:
            kb = key.encode("utf-8")
            toc_buf += struct.pack("<H", len(kb)) + kb + struct.pack("<QIIBB", off, csz, rsz, flags, kind)
        toc_comp = cctx.compress(bytes(toc_buf))
        dst.write(toc_comp)
        dst.seek(0)
        dst.write(struct.pack("<4sIIQII", b"LPK1", 1, len(new_toc), idx_off, len(toc_comp), len(toc_buf)))
    tmp_pack.replace(mesh_pack)

    idx = json.loads(idx_path.read_text())
    mbn = idx.get("mesh_by_name", {})
    for nm, keys in new_names.items():
        cur = mbn.get(nm, [])
        if isinstance(cur, str):
            cur = [cur]
        for k in keys:
            if k not in cur:
                cur.append(k)
        mbn[nm] = cur
    idx["mesh_by_name"] = mbn
    idx_path.write_text(json.dumps(idx, separators=(",", ":")))
    print(f"[REPACK] Done! packs/meshes.ldoepak: {len(existing_keys)} -> {len(new_toc)} (+{len(new_meshes)}) in {time.time() - t0:.1f}s", flush=True)


if __name__ == "__main__":
    main()
