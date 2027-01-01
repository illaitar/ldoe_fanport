#!/usr/bin/env python3
"""Post-build Addressables -> Apple Metal HEIC (`ldoetex.pack`) texture packer.

Never touches `unity_client/Assets/` or any Sprite/UI/Font/SDF/Loading/KMBaker/Character texture!
Operates purely on built Addressables `.bundle` directories (macOS StandaloneOSX or iOS):
  1. Scans all `.bundle` files to identify safe 3D Material-only Texture2Ds (>=256px, non-Sprite,
     non-UI, non-Readable, non-Character, non-NormalMap).
  2. Deduplicates by texture name and extracts unique PNGs to a temporary staging folder.
  3. Batch-encodes all unique textures with Apple Hardware HEIC (`artifacts/metal_tex/ldoetex_packer`)
     into `StreamingAssets/ldoetex.pack`.
  4. Replaces those Texture2Ds inside `.bundle` files with tiny 4x4 RGBA32 stubs (64 bytes),
     compacts `.resS` streams so dead texture bytes are 100% reclaimed, and repacks with
     fixed UnityPy LZ4HC (or LZMA) compression.
"""
from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor
import os
import shutil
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

EXCL_SUBS = (
    "sdf atlas", "slotmachineboard", "appicon", "sactx-", "font",
    "ui_", "_ui", "splash", "loading", "icon_", "hud",
    "survivor", "_man_", "_woman_", "kmbaker", "normal", "_nrm", "_bump",
    "lut", "ramp", "lightmap", "shadow", "cubemap", "reflection",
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
                if st and st.get("size", 0) > 0 and (st.get("path") or "").endswith(rkey):
                    refs.append((obj, tree, int(st["offset"]), int(st["size"])))
            except Exception:
                unsafe = True
                break

        if unsafe:
            continue

        new_buf = bytearray()
        for obj, tree, old_off, sz in refs:
            if old_off + sz > len(orig_bytes):
                unsafe = True
                break
            rem = len(new_buf) % 16
            if rem:
                new_buf.extend(b"\x00" * (16 - rem))
            new_off = len(new_buf)
            new_buf.extend(orig_bytes[old_off : old_off + sz])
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


def _extract_and_patch_bundle(args: tuple[str, set[str], str, bool, str]) -> tuple[str, int, int, int, int, list[tuple[str, str, int]]]:
    patch_unitypy_lz4hc_bug()
    bpath_str, allowed_names, stage_dir_str, do_extract, compression = args
    bpath = Path(bpath_str)
    stage_dir = Path(stage_dir_str)
    orig_sz = bpath.stat().st_size

    env = UnityPy.load(bpath_str)
    patched = 0
    stubbed_pids: set[int] = set()
    extracted: list[tuple[str, str, int]] = []

    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        try:
            d = obj.read()
            name = getattr(d, "m_Name", "") or ""
            if name not in allowed_names:
                continue
            w, h = int(getattr(d, "m_Width", 0)), int(getattr(d, "m_Height", 0))
            if w <= 4 and h <= 4:
                continue

            if do_extract:
                safe_fn = f"{abs(hash(name))}_{w}x{h}.png"
                out_png = stage_dir / safe_fn
                if not out_png.exists():
                    img = d.image
                    if img is not None:
                        img.convert("RGBA").save(out_png)
                        mips = int(getattr(d, "m_MipCount", 1))
                        extracted.append((name, str(out_png), 2 if mips > 1 else 0))

            # Replace Texture2D payload with tiny 4x4 RGBA32 stub (64 bytes, clears m_StreamData via typetree!)
            tree = obj.read_typetree()
            tree["m_Width"] = 4
            tree["m_Height"] = 4
            tree["m_MipCount"] = 1
            tree["m_CompleteImageSize"] = 64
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
    if patched > 0:
        reclaimed = _compact_ress_files(env, stubbed_pids)
        packer = "lzma" if compression == "lzma" else "lz4"
        tmp = bpath.with_suffix(bpath.suffix + ".tmp")
        with open(tmp, "wb") as f:
            f.write(env.file.save(packer=packer))
        os.replace(tmp, bpath)

    new_sz = bpath.stat().st_size
    return (bpath.name, patched, orig_sz, new_sz, reclaimed, extracted)


def main() -> int:
    ap = argparse.ArgumentParser(description="Pack safe 3D Addressables textures into Apple HW HEIC ldoetex.pack")
    ap.add_argument("aa_platform_dir", help="Path to StreamingAssets/aa/StandaloneOSX or StreamingAssets/aa/iOS")
    ap.add_argument("out_pack", help="Output path for StreamingAssets/ldoetex.pack")
    ap.add_argument("--quality", type=float, default=0.72)
    ap.add_argument("--min-dim", type=int, default=256)
    ap.add_argument("--compression", choices=["lz4", "lzma"], default="lz4")
    ap.add_argument("--workers", type=int, default=6)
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

    orig_total = sum(b.stat().st_size for b in bundles)
    print(f"[ldoetex] Scanning {len(bundles)} bundles in {aa_dir} ({orig_total / 1048576:.1f} MB)...")

    global_sprite_names: set[str] = set()
    bundle_cands: dict[str, list[tuple[str, int, int, int]]] = {}
    with ProcessPoolExecutor(max_workers=args.workers) as pool:
        for bpath, cands, sp_names in pool.map(_scan_bundle, [(str(b), args.min_dim) for b in bundles]):
            global_sprite_names |= sp_names
            if cands:
                bundle_cands[bpath] = cands

    target_names: set[str] = set()
    for bpath, cands in bundle_cands.items():
        for name, w, h, fl in cands:
            if name not in global_sprite_names:
                target_names.add(name)

    print(f"[ldoetex] Safe 3D textures to HEIC-stream: {len(target_names)} unique names (protected {len(global_sprite_names)} Sprite textures)")

    stage_dir = Path(tempfile.mkdtemp(prefix="ldoetex_stage_"))
    try:
        tasks = [(str(b), target_names, str(stage_dir), True, args.compression) for b in bundles if str(b) in bundle_cands]
        manifest_entries: dict[str, tuple[str, int]] = {}
        total_patched = 0
        total_reclaimed = 0
        with ProcessPoolExecutor(max_workers=args.workers) as pool:
            for bname, pcnt, osz, nsz, recl, extr in pool.map(_extract_and_patch_bundle, tasks):
                total_patched += pcnt
                total_reclaimed += recl
                for name, png_p, flags in extr:
                    if name not in manifest_entries:
                        manifest_entries[name] = (png_p, flags)

        manifest_path = stage_dir / "manifest.tsv"
        with open(manifest_path, "w", encoding="utf-8") as mf:
            for name, (png_p, flags) in sorted(manifest_entries.items()):
                mf.write(f"{name}\t{png_p}\t{flags}\n")

        out_pack.parent.mkdir(parents=True, exist_ok=True)
        subprocess.check_call([str(PACKER_BIN), "--encode-pack", str(manifest_path), str(out_pack), f"{args.quality:.2f}"])
    finally:
        shutil.rmtree(stage_dir, ignore_errors=True)

    new_bundles_total = sum(b.stat().st_size for b in bundles)
    pack_sz = out_pack.stat().st_size if out_pack.exists() else 0
    combined = new_bundles_total + pack_sz
    saved = orig_total - combined
    print(
        f"[ldoetex] DONE in {time.perf_counter() - t0:.1f}s!\n"
        f"  Patched Texture2D slots : {total_patched} (.resS reclaimed: {total_reclaimed / 1048576:.1f} MB)\n"
        f"  Original bundles        : {orig_total / 1048576:.1f} MB\n"
        f"  Stripped bundles ({args.compression}) : {new_bundles_total / 1048576:.1f} MB\n"
        f"  HEIC ldoetex.pack       : {pack_sz / 1048576:.1f} MB\n"
        f"  Combined total          : {combined / 1048576:.1f} MB (saved {saved / 1048576:.1f} MB / {100.0 * saved / max(1, orig_total):.1f}%)"
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
