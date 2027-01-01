#!/usr/bin/env python3
"""Post-build Addressables -> Apple Metal HEIC (`ldoetex.pack`) texture packer with SHA-256 cache.

Never touches `unity_client/Assets/` or any Sprite/UI/Font/SDF/Loading/KMBaker/Character texture!
Operates purely on built Addressables `.bundle` directories (macOS StandaloneOSX or iOS):
  1. Computes fast parallel SHA-256 for every `.bundle` file (~0.3s for 843 MB on M1 Pro).
  2. Cache HIT bundles (matching sha256 + compression + min_dim): APFS copy-on-write clone
     the cached stripped `.bundle` in ~0.1ms (ZERO UnityPy parse, ZERO PNG decode, ZERO LZ4!).
  3. Cache MISS bundles: scans & patches via UnityPy, caches stripped `.bundle` + metadata,
     extracts PNGs only for textures whose content SHA-256 is not yet in the HEIC cache.
  4. Batch-encodes ONLY uncached textures via Apple Hardware HEIC (`ldoetex_packer`), splits
     their encoded HEIC blobs into `artifacts/ldoetex_cache/heic/<tex_sha>_q<q>.heic`.
  5. Assembles `StreamingAssets/ldoetex.pack` directly in Python in ~0.15s using the exact
     16-byte aligned `"LDTX"` binary pack format consumed by `LdoeMetalTexStreamer.cs`.
"""
from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor
import hashlib
import json
import os
import shutil
import struct
import subprocess
import sys
import tempfile
import time
from pathlib import Path

import UnityPy
from UnityPy.helpers import CompressionHelper
from UnityPy.helpers.CompressionHelper import BlockInfo
from UnityPy.streams import EndianBinaryReader

ROOT = Path(__file__).resolve().parents[2]
PACKER_BIN = ROOT / "artifacts/metal_tex/ldoetex_packer"
DEFAULT_CACHE_DIR = ROOT / "artifacts/ldoetex_cache"
CACHE_SCHEMA_VERSION = 4

EXCL_SUBS = (
    "sdf atlas", "slotmachineboard", "appicon", "sactx-", "font",
    "ui_", "_ui", "splash", "loading", "icon_", "hud",
    "survivor", "_man_", "_woman_", "kmbaker", "normal", "_nrm", "_bump",
    "lut", "ramp", "lightmap", "shadow", "cubemap", "reflection",
    # Never HEIC-compress linear masks, alpha maps, splatmaps, terrain layers, VFX, AO, or GlobalMap data!
    "mask", "alpha", "blend", "coverage", "colorsmap", "noise", "splat",
    "globalmap", "global_map", "emiss", "emmision", "specular", "decal",
    "fog", "wet", "terrain", "ground", "floor", "road", "home_structures",
    "cloud", "distort", "vfx", "particle", "_ao", "ao_", "bikeao",
    "gradient", "glow", "water", "creep", "paper", "smoke",
    "snowbase", "snowdetail", "snow2", "snow4", "snow5",
)


def patch_unitypy_lz4hc_bug() -> None:
    """Fix UnityPy 1.26.3 bug where `len(compressed_data) >= chunk_size` aborted LZ4HC after chunk 1."""
    def _fixed_chunk_based_compress(data, block_info_flag: int, version: int):
        switch = block_info_flag & 0x3F
        if switch == 0:
            return data, [BlockInfo(len(data), len(data), block_info_flag, None if version < 9 else 0)]
        compress_func = CompressionHelper.COMPRESSION_MAP[switch]
        chunk_size = CompressionHelper.COMPRESSION_CHUNK_SIZE_MAP[switch]
        block_info = []
        compressed_data = bytearray()
        for off in range(0, len(data), chunk_size):
            chunk_flag = block_info_flag
            uncomp = data[off : off + chunk_size]
            comp = compress_func(uncomp)
            if len(comp) >= len(uncomp):
                comp = uncomp
                chunk_flag = block_info_flag ^ switch
            block_info.append(
                BlockInfo(
                    len(uncomp),
                    len(comp),
                    chunk_flag,
                    len(compressed_data) if version >= 9 else None,
                )
            )
            compressed_data.extend(comp)
            if version >= 9:
                rem = len(compressed_data) % 16
                if rem:
                    compressed_data.extend(b"\x00" * (16 - rem))
        return compressed_data, block_info

    CompressionHelper.chunk_based_compress = _fixed_chunk_based_compress


def _copy_cow(src: Path, dst: Path) -> None:
    """Copy using APFS copy-on-write clonefile (`cp -c`) on macOS, falling back to shutil.copy2."""
    dst.parent.mkdir(parents=True, exist_ok=True)
    tmp = dst.with_suffix(dst.suffix + ".cowtmp")
    if tmp.exists():
        tmp.unlink()
    rc = subprocess.run(["cp", "-c", str(src), str(tmp)], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode
    if rc == 0 and tmp.exists():
        os.replace(tmp, dst)
        return
    if tmp.exists():
        tmp.unlink()
    shutil.copy2(src, tmp)
    os.replace(tmp, dst)


def _sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while True:
            chunk = f.read(1024 * 1024)
            if not chunk:
                break
            h.update(chunk)
    return h.hexdigest()


def _is_safe_3d_tex(name: str, w: int, h: int, sz: int, is_readable: bool, min_dim: int) -> bool:
    if is_readable or not name:
        return False
    if w < min_dim or h < min_dim or sz < 32 * 1024:
        return False
    low = name.lower()
    return not any(s in low for s in EXCL_SUBS)


def _scan_bundle(args: tuple[str, int]) -> tuple[str, list[tuple[str, int, int, int]], set[str]]:
    bpath, min_dim = args
    env = UnityPy.load(bpath)
    sprite_tex_pids = set()
    sprite_tex_names = set()
    for obj in env.objects:
        if obj.type.name == "Sprite":
            try:
                d = obj.read()
                rd = getattr(d, "m_RD", None)
                tex = getattr(rd, "texture", None) if rd else None
                if tex and getattr(tex, "path_id", 0):
                    sprite_tex_pids.add(tex.path_id)
            except Exception:
                pass

    candidates: list[tuple[str, int, int, int]] = []
    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        try:
            d = obj.read()
            name = getattr(d, "m_Name", "") or ""
            if obj.path_id in sprite_tex_pids:
                if name:
                    sprite_tex_names.add(name)
                continue
            w, h = int(getattr(d, "m_Width", 0)), int(getattr(d, "m_Height", 0))
            st = getattr(d, "m_StreamData", None)
            sz = max(
                getattr(obj, "byte_size", 0) or 0,
                getattr(st, "size", 0) if st else 0,
                len(getattr(d, "image_data", b"") or b""),
            )
            is_read = bool(getattr(d, "m_IsReadable", False))
            if _is_safe_3d_tex(name, w, h, sz, is_read, min_dim):
                mips = int(getattr(d, "m_MipCount", 1))
                flags = 2 if mips > 1 else 0
                candidates.append((name, w, h, flags))
        except Exception:
            pass
    return (bpath, candidates, sprite_tex_names)


def _compact_ress_files(env, stubbed_pids: set[int]) -> int:
    """Rebuilds .resS resource files in a bundle keeping ONLY live m_StreamData slices (16-byte aligned)."""
    ress_keys = [k for k in env.file.files.keys() if k.endswith(".resS")]
    if not ress_keys:
        return 0

    reclaimed = 0
    for rkey in ress_keys:
        rf = env.file.files[rkey]
        orig_bytes = bytes(rf.bytes) if hasattr(rf, "bytes") else b""
        if not orig_bytes:
            continue

        refs = []
        unsafe = False
        for obj in env.objects:
            if obj.path_id in stubbed_pids:
                continue
            tname = obj.type.name
            if tname not in ("Texture2D", "Mesh"):
                if tname in ("AudioClip", "VideoClip", "AnimationClip", "Texture3D", "Cubemap", "Texture2DArray"):
                    try:
                        tree = obj.read_typetree()
                        st = tree.get("m_StreamData")
                        if st and st.get("size", 0) > 0 and (st.get("path") or "").endswith(rkey):
                            unsafe = True
                            break
                    except Exception:
                        pass
                continue
            try:
                tree = obj.read_typetree()
                st = tree.get("m_StreamData")
                if not st or not isinstance(st, dict):
                    continue
                size = int(st.get("size", 0) or 0)
                offset = int(st.get("offset", 0) or 0)
                path = st.get("path") or ""
                if size > 0 and path.endswith(rkey):
                    refs.append((offset, size, obj, tree))
            except Exception:
                unsafe = True
                break

        if unsafe:
            continue

        refs.sort(key=lambda x: x[0])
        new_buf = bytearray()
        for offset, size, obj, tree in refs:
            if offset + size > len(orig_bytes):
                unsafe = True
                break
            rem = len(new_buf) % 16
            if rem:
                new_buf.extend(b"\x00" * (16 - rem))
            new_off = len(new_buf)
            new_buf.extend(orig_bytes[offset : offset + size])
            tree["m_StreamData"]["offset"] = new_off
            obj.save_typetree(tree)

        if unsafe:
            continue

        new_bytes = bytes(new_buf)
        if len(new_bytes) < len(orig_bytes):
            reclaimed += len(orig_bytes) - len(new_bytes)
            new_reader = EndianBinaryReader(new_bytes)
            new_reader.flags = getattr(rf, "flags", 0)
            env.file.files[rkey] = new_reader
    return reclaimed


def _extract_and_patch_bundle(
    args: tuple[str, set[str], str, str, str, int]
) -> tuple[str, int, int, int, int, list[tuple[str, str, str, int]], str]:
    bpath_str, target_names, stage_dir_str, compression, cache_bundle_path_str, min_dim = args
    patch_unitypy_lz4hc_bug()
    bpath = Path(bpath_str)
    stage_dir = Path(stage_dir_str)
    orig_sz = bpath.stat().st_size

    env = UnityPy.load(str(bpath))
    patched = 0
    stubbed_pids: set[int] = set()
    extracted: list[tuple[str, str, str, int]] = []  # (name, tex_sha256, png_path, flags)

    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        try:
            d = obj.read()
            name = getattr(d, "m_Name", "") or ""
            if name not in target_names:
                continue
            w, h = int(getattr(d, "m_Width", 0)), int(getattr(d, "m_Height", 0))
            if w < min_dim or h < min_dim or bool(getattr(d, "m_IsReadable", False)):
                continue

            mips = int(getattr(d, "m_MipCount", 1))
            flags = 2 if mips > 1 else 0

            img = d.image
            # Hard alpha gate: NEVER HEIC-pack any texture with meaningful alpha (<254),
            # because HEIC premultiplies RGB by alpha (destroying smoothness/height/mask channels!).
            if img.mode in ("RGBA", "LA", "PA"):
                rgba_img = img if img.mode == "RGBA" else img.convert("RGBA")
                a_min, _a_max = rgba_img.getchannel("A").getextrema()
                if a_min < 254:
                    continue
                img = rgba_img.convert("RGB")
            elif img.mode != "RGB":
                img = img.convert("RGB")
            png_path = stage_dir / f"{bpath.stem}_{obj.path_id}.png"
            img.save(png_path, format="PNG", compress_level=1)
            tex_sha = _sha256_file(png_path)
            extracted.append((name, tex_sha, str(png_path), flags))

            tree = obj.read_typetree()
            tree["m_Width"] = 4
            tree["m_Height"] = 4
            tree["m_CompleteImageSize"] = 64
            tree["m_MipCount"] = 1
            tree["m_TextureFormat"] = 4  # RGBA32
            if "m_StreamData" in tree and isinstance(tree["m_StreamData"], dict):
                tree["m_StreamData"]["offset"] = 0
                tree["m_StreamData"]["size"] = 0
                tree["m_StreamData"]["path"] = ""
            tree["image data"] = b"\x80\x80\x80\xff" * 16
            obj.save_typetree(tree)
            stubbed_pids.add(obj.path_id)
            patched += 1
        except Exception as e:
            print(f"[WARN] Failed patching tex in {bpath.name}: {e}", file=sys.stderr)

    reclaimed = 0
    is_uncompressed = (getattr(env.file, "flags", 0) & 0x3F) == 0
    if patched > 0 or is_uncompressed:
        if patched > 0:
            reclaimed = _compact_ress_files(env, stubbed_pids)
        packer = "lzma" if compression == "lzma" else "lz4"
        tmp = bpath.with_suffix(bpath.suffix + ".tmp")
        with open(tmp, "wb") as f:
            f.write(env.file.save(packer=packer))
        os.replace(tmp, bpath)

    # Save stripped bundle into SHA-256 cache via CoW copy.
    if cache_bundle_path_str:
        _copy_cow(bpath, Path(cache_bundle_path_str))

    new_sz = bpath.stat().st_size
    return (bpath.name, patched, orig_sz, new_sz, reclaimed, extracted, bpath_str)


def _unpack_ldtx_to_heic_cache(
    mini_pack: Path,
    name_to_sha: dict[str, str],
    heic_dir: Path,
    q_tag: str,
) -> dict[str, tuple[int, int, int]]:
    """Reads LdoeMetalTex.mm's LDTX pack and splits each entry into individual cached .heic + .meta files."""
    heic_dir.mkdir(parents=True, exist_ok=True)
    meta_map: dict[str, tuple[int, int, int]] = {}
    data = mini_pack.read_bytes()
    if len(data) < 16 or data[:4] != b"LDTX":
        raise RuntimeError(f"Invalid LDTX pack produced at {mini_pack}")
    ver, cnt, _res = struct.unpack_from("<III", data, 4)
    if ver != 1:
        raise RuntimeError(f"Unsupported LDTX version {ver}")
    off = 16
    for _ in range(cnt):
        nlen, flags, w, h, blob_off, blob_len = struct.unpack_from("<HHIIQI", data, off)
        off += 24
        name = data[off : off + nlen].decode("utf-8")
        off += nlen
        sha = name_to_sha.get(name)
        if not sha:
            continue
        heic_path = heic_dir / f"{sha}_{q_tag}.heic"
        meta_path = heic_dir / f"{sha}_{q_tag}.json"
        blob = data[blob_off : blob_off + blob_len]
        tmp_h = heic_path.with_suffix(".heic.tmp")
        tmp_h.write_bytes(blob)
        os.replace(tmp_h, heic_path)
        meta_path.write_text(json.dumps({"flags": flags, "w": w, "h": h}), encoding="utf-8")
        meta_map[sha] = (flags, w, h)
    return meta_map


def _assemble_ldtx_pack(
    entries: list[tuple[str, int, int, int, Path]],
    out_pack: Path,
) -> int:
    """Assembles the exact binary LDTX v1 pack directly from cached .heic files (16-byte aligned)."""
    entries_sorted = sorted(entries, key=lambda x: x[0])
    header_size = 16
    encoded_names = []
    blobs = []
    for name, flags, w, h, heic_path in entries_sorted:
        nb = name.encode("utf-8")
        blob = heic_path.read_bytes()
        encoded_names.append(nb)
        blobs.append(blob)
        header_size += 24 + len(nb)

    data_offset = (header_size + 15) & ~15
    out_pack.parent.mkdir(parents=True, exist_ok=True)
    tmp = out_pack.with_suffix(".pack.tmp")
    cur_off = data_offset
    with open(tmp, "wb") as f:
        f.write(b"LDTX")
        f.write(struct.pack("<III", 1, len(entries_sorted), 0))
        for (name, flags, w, h, _hp), nb, blob in zip(entries_sorted, encoded_names, blobs):
            f.write(struct.pack("<HHIIQI", len(nb), flags, w, h, cur_off, len(blob)))
            f.write(nb)
            cur_off += len(blob)
        pad = data_offset - header_size
        if pad:
            f.write(b"\x00" * pad)
        for blob in blobs:
            f.write(blob)
    os.replace(tmp, out_pack)
    return cur_off


def main() -> int:
    ap = argparse.ArgumentParser(description="Pack safe 3D Addressables textures into Apple HW HEIC ldoetex.pack (with SHA-256 cache)")
    ap.add_argument("aa_platform_dir", help="Path to StreamingAssets/aa/StandaloneOSX or StreamingAssets/aa/iOS")
    ap.add_argument("out_pack", help="Output path for StreamingAssets/ldoetex.pack")
    ap.add_argument("--quality", type=float, default=0.72)
    ap.add_argument("--min-dim", type=int, default=256)
    ap.add_argument("--compression", choices=["lz4", "lzma"], default="lz4")
    ap.add_argument("--workers", type=int, default=6)
    ap.add_argument("--cache-dir", default=str(DEFAULT_CACHE_DIR))
    ap.add_argument("--no-cache", action="store_true")
    args = ap.parse_args()

    t0 = time.perf_counter()
    aa_dir = Path(args.aa_platform_dir).resolve()
    out_pack = Path(args.out_pack).resolve()
    if not PACKER_BIN.exists():
        print(f"[FAIL] Missing native HEIC packer binary {PACKER_BIN}. Run python3 tools/metal_tex_codec/build_unity_plugin.py", file=sys.stderr)
        return 1

    bundles = sorted(aa_dir.glob("*.bundle"))
    if not bundles:
        print(f"[FAIL] No .bundle files found in {aa_dir}", file=sys.stderr)
        return 1

    use_cache = not args.no_cache and os.environ.get("LDOE_HEIC_NO_CACHE", "0") != "1"
    cache_root = Path(args.cache_dir)
    bundle_cache_dir = cache_root / "bundles"
    heic_cache_dir = cache_root / "heic"
    q_tag = f"q{int(round(args.quality * 100)):03d}"
    if use_cache:
        bundle_cache_dir.mkdir(parents=True, exist_ok=True)
        heic_cache_dir.mkdir(parents=True, exist_ok=True)

    orig_total = sum(b.stat().st_size for b in bundles)
    print(f"[ldoetex] Hashing {len(bundles)} bundles in {aa_dir} ({orig_total / 1048576:.1f} MB)...")

    with ThreadPoolExecutor(max_workers=min(8, args.workers + 2)) as pool:
        bundle_hashes = dict(zip(bundles, pool.map(_sha256_file, bundles)))

    # Fast idempotent check: if aa_dir was already packed (e.g., --export-only --scripts-only)
    # and no bundle changed since packing, skip everything in ~0.3s!
    stamp_path = aa_dir / ".ldoetex_packed.json"
    if use_cache and stamp_path.exists() and out_pack.exists():
        try:
            stamp = json.loads(stamp_path.read_text(encoding="utf-8"))
            if (
                stamp.get("version") == CACHE_SCHEMA_VERSION
                and stamp.get("q_tag") == q_tag
                and stamp.get("compression") == args.compression
                and stamp.get("min_dim") == args.min_dim
                and stamp.get("bundles") == {b.name: bundle_hashes[b] for b in bundles}
            ):
                print(
                    f"[ldoetex] UP-TO-DATE in {time.perf_counter() - t0:.2f}s! "
                    f"(all {len(bundles)} bundles already stripped & {out_pack.name} = {out_pack.stat().st_size / 1048576:.1f} MB)"
                )
                return 0
        except Exception:
            pass

    # Partition bundles into cache HIT (by raw sha OR already-stripped sha) vs cache MISS.
    cached_hits: dict[Path, dict] = {}
    miss_bundles: list[Path] = []
    global_sprite_names: set[str] = set()

    for b in bundles:
        bsha = bundle_hashes[b]
        key = f"{bsha}_{args.compression}_d{args.min_dim}_v{CACHE_SCHEMA_VERSION}"
        meta_p = bundle_cache_dir / f"{key}.json"
        stripped_p = bundle_cache_dir / f"{key}.bundle"
        already_stripped_meta_p = bundle_cache_dir / f"stripped_{bsha}_{args.compression}_d{args.min_dim}_v{CACHE_SCHEMA_VERSION}.json"
        hit_meta_p = None
        need_copy = True
        if use_cache and meta_p.exists() and stripped_p.exists():
            hit_meta_p = meta_p
            need_copy = True
        elif use_cache and already_stripped_meta_p.exists():
            hit_meta_p = already_stripped_meta_p
            need_copy = False
        if hit_meta_p is not None:
            try:
                meta = json.loads(hit_meta_p.read_text(encoding="utf-8"))
                all_heic_ok = True
                for tex_rec in meta.get("textures", []):
                    tsha = tex_rec["sha"]
                    if not (heic_cache_dir / f"{tsha}_{q_tag}.heic").exists() or not (heic_cache_dir / f"{tsha}_{q_tag}.json").exists():
                        all_heic_ok = False
                        break
                if all_heic_ok:
                    cached_hits[b] = {"meta": meta, "stripped": stripped_p, "need_copy": need_copy}
                    global_sprite_names.update(meta.get("sprite_names", []))
                    continue
            except Exception:
                pass
        miss_bundles.append(b)

    # Scan ONLY cache-miss bundles.
    bundle_cands: dict[str, list[tuple[str, int, int, int]]] = {}
    miss_sprite_map: dict[str, list[str]] = {}
    if miss_bundles:
        with ProcessPoolExecutor(max_workers=args.workers) as pool:
            for bpath_s, cands, sp_names in pool.map(_scan_bundle, [(str(b), args.min_dim) for b in miss_bundles]):
                global_sprite_names |= sp_names
                miss_sprite_map[bpath_s] = sorted(sp_names)
                if cands:
                    bundle_cands[bpath_s] = cands

    # Safety check: if a newly scanned bundle protected a sprite name that a cached bundle previously patched,
    # invalidate that cached bundle so it gets re-processed cleanly.
    invalidated = []
    for b, info in list(cached_hits.items()):
        if not info.get("need_copy", True):
            continue
        patched_names = {t["name"] for t in info["meta"].get("textures", [])}
        if patched_names & global_sprite_names:
            invalidated.append(b)
            del cached_hits[b]
            miss_bundles.append(b)
    if invalidated:
        with ProcessPoolExecutor(max_workers=args.workers) as pool:
            for bpath_s, cands, sp_names in pool.map(_scan_bundle, [(str(b), args.min_dim) for b in invalidated]):
                global_sprite_names |= sp_names
                miss_sprite_map[bpath_s] = sorted(sp_names)
                if cands:
                    bundle_cands[bpath_s] = cands

    print(
        f"[ldoetex] Bundle cache: {len(cached_hits)} HIT / {len(miss_bundles)} MISS "
        f"(protected {len(global_sprite_names)} Sprite textures)"
    )

    # Apply cache HIT bundles instantly via APFS copy-on-write clone.
    total_patched = 0
    total_reclaimed = 0
    tex_registry: dict[str, tuple[str, int, int, int]] = {}  # tex_name -> (sha, flags, w, h)

    for b, info in cached_hits.items():
        meta = info["meta"]
        if info.get("need_copy", True) and (meta.get("patched", 0) > 0 or info["stripped"].stat().st_size != b.stat().st_size):
            _copy_cow(info["stripped"], b)
        total_patched += int(meta.get("patched", 0))
        total_reclaimed += int(meta.get("reclaimed", 0))
        for t in meta.get("textures", []):
            name = t["name"]
            if name not in tex_registry:
                hm = json.loads((heic_cache_dir / f"{t['sha']}_{q_tag}.json").read_text(encoding="utf-8"))
                tex_registry[name] = (t["sha"], int(hm["flags"]), int(hm["w"]), int(hm["h"]))

    # Process ONLY cache MISS bundles.
    target_names: set[str] = set()
    for bpath_s, cands in bundle_cands.items():
        for name, w, h, fl in cands:
            if name not in global_sprite_names:
                target_names.add(name)

    encoded_new_count = 0
    if miss_bundles:
        stage_dir = Path(tempfile.mkdtemp(prefix="ldoetex_stage_"))
        try:
            tasks = []
            for b in miss_bundles:
                bsha = bundle_hashes[b]
                key = f"{bsha}_{args.compression}_d{args.min_dim}_v{CACHE_SCHEMA_VERSION}"
                c_bundle = str(bundle_cache_dir / f"{key}.bundle") if use_cache else ""
                tasks.append((str(b), target_names, str(stage_dir), args.compression, c_bundle, args.min_dim))

            # Run extract & patch in parallel across miss bundles.
            pending_encode: dict[str, tuple[str, str, int]] = {}  # name -> (sha, png_path, flags)
            bundle_extracted: dict[str, tuple[int, int, list[tuple[str, str, str, int]]]] = {}
            with ProcessPoolExecutor(max_workers=args.workers) as pool:
                for bname, pcnt, osz, nsz, recl, extr, bpath_s in pool.map(_extract_and_patch_bundle, tasks):
                    total_patched += pcnt
                    total_reclaimed += recl
                    bundle_extracted[bpath_s] = (pcnt, recl, extr)
                    for name, tsha, png_p, flags in extr:
                        heic_p = heic_cache_dir / f"{tsha}_{q_tag}.heic"
                        meta_p = heic_cache_dir / f"{tsha}_{q_tag}.json"
                        if use_cache and heic_p.exists() and meta_p.exists():
                            if name not in tex_registry:
                                hm = json.loads(meta_p.read_text(encoding="utf-8"))
                                tex_registry[name] = (tsha, int(hm["flags"]), int(hm["w"]), int(hm["h"]))
                        elif name not in pending_encode and name not in tex_registry:
                            pending_encode[name] = (tsha, png_p, flags)

            # Hardware-encode ONLY uncached textures via ldoetex_packer!
            if pending_encode:
                manifest_path = stage_dir / "manifest.tsv"
                mini_pack = stage_dir / "mini.pack"
                name_to_sha = {}
                with open(manifest_path, "w", encoding="utf-8") as mf:
                    for name, (tsha, png_p, flags) in sorted(pending_encode.items()):
                        mf.write(f"{name}\t{png_p}\t{flags}\n")
                        name_to_sha[name] = tsha
                subprocess.check_call(
                    [str(PACKER_BIN), "--encode-pack", str(manifest_path), str(mini_pack), f"{args.quality:.2f}"]
                )
                encoded_meta = _unpack_ldtx_to_heic_cache(mini_pack, name_to_sha, heic_cache_dir, q_tag)
                encoded_new_count = len(encoded_meta)
                for name, (tsha, _png_p, _flags) in pending_encode.items():
                    if tsha in encoded_meta and name not in tex_registry:
                        fl, w, h = encoded_meta[tsha]
                        tex_registry[name] = (tsha, fl, w, h)

            # Write bundle cache metadata JSON (by raw sha AND reverse-index by stripped sha).
            if use_cache:
                for b in miss_bundles:
                    bpath_s = str(b)
                    pcnt, recl, extr = bundle_extracted.get(bpath_s, (0, 0, []))
                    bsha = bundle_hashes[b]
                    key = f"{bsha}_{args.compression}_d{args.min_dim}_v{CACHE_SCHEMA_VERSION}"
                    meta_p = bundle_cache_dir / f"{key}.json"
                    meta_obj = {
                        "version": CACHE_SCHEMA_VERSION,
                        "patched": pcnt,
                        "reclaimed": recl,
                        "sprite_names": miss_sprite_map.get(bpath_s, []),
                        "textures": [
                            {"name": n, "sha": tex_registry[n][0]}
                            for (n, _s, _p, _f) in extr
                            if n in tex_registry
                        ],
                    }
                    stripped_p = bundle_cache_dir / f"{key}.bundle"
                    if not stripped_p.exists():
                        _copy_cow(b, stripped_p)
                    meta_txt = json.dumps(meta_obj)
                    tmp_m = meta_p.with_suffix(".json.tmp")
                    tmp_m.write_text(meta_txt, encoding="utf-8")
                    os.replace(tmp_m, meta_p)
                    # Also index by post-patch stripped SHA so re-runs on already-stripped dirs stay 100% safe!
                    post_sha = _sha256_file(b)
                    smeta_p = bundle_cache_dir / f"stripped_{post_sha}_{args.compression}_d{args.min_dim}_v{CACHE_SCHEMA_VERSION}.json"
                    tmp_sm = smeta_p.with_suffix(".json.tmp")
                    tmp_sm.write_text(meta_txt, encoding="utf-8")
                    os.replace(tmp_sm, smeta_p)
        finally:
            shutil.rmtree(stage_dir, ignore_errors=True)

    # Assemble final ldoetex.pack directly from cached .heic blobs (~0.15s!).
    pack_entries = [
        (name, fl, w, h, heic_cache_dir / f"{tsha}_{q_tag}.heic")
        for name, (tsha, fl, w, h) in tex_registry.items()
    ]
    _assemble_ldtx_pack(pack_entries, out_pack)

    # Write idempotent stamp for future --export-only / --scripts-only runs.
    if use_cache:
        with ThreadPoolExecutor(max_workers=min(8, args.workers + 2)) as pool:
            post_hashes = dict(zip([b.name for b in bundles], pool.map(_sha256_file, bundles)))
        stamp_obj = {
            "version": CACHE_SCHEMA_VERSION,
            "q_tag": q_tag,
            "compression": args.compression,
            "min_dim": args.min_dim,
            "bundles": post_hashes,
        }
        tmp_st = stamp_path.with_suffix(".json.tmp")
        tmp_st.write_text(json.dumps(stamp_obj), encoding="utf-8")
        os.replace(tmp_st, stamp_path)

    new_bundles_total = sum(b.stat().st_size for b in bundles)
    pack_sz = out_pack.stat().st_size if out_pack.exists() else 0
    combined = new_bundles_total + pack_sz
    saved = orig_total - combined
    print(
        f"[ldoetex] DONE in {time.perf_counter() - t0:.2f}s! "
        f"(cache hits={len(cached_hits)}/{len(bundles)}, newly HEIC-encoded={encoded_new_count}, total={len(pack_entries)})\n"
        f"  Patched Texture2D slots : {total_patched} (.resS reclaimed: {total_reclaimed / 1048576:.1f} MB)\n"
        f"  Original bundles        : {orig_total / 1048576:.1f} MB\n"
        f"  Stripped bundles ({args.compression}) : {new_bundles_total / 1048576:.1f} MB\n"
        f"  HEIC ldoetex.pack       : {pack_sz / 1048576:.1f} MB\n"
        f"  Combined total          : {combined / 1048576:.1f} MB (saved {saved / 1048576:.1f} MB / {100.0 * saved / max(1, orig_total):.1f}%)"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
