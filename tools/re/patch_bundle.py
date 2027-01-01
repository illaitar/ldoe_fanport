#!/usr/bin/env python3
"""Binary Unity AssetBundle inspector, auditor, and sub-second hot-patcher using UnityPy.

Lets developers inspect exact byte breakdowns of Unity 6 Addressables `.bundle` files
and hot-patch Texture2D / TextAsset / Shader / Material entries straight into
`builds/LDOE_Playable.app` (or any `.bundle`) in <0.5s without launching Unity Editor.
"""
from __future__ import annotations

import argparse
import collections
import os
import shutil
import sys
import time
from pathlib import Path
from typing import Any

import UnityPy
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
DEFAULT_OSX_AA = ROOT / "unity_client/Library/com.unity.addressables/aa/OSX/StandaloneOSX"
DEFAULT_APP_AA = ROOT / "builds/LDOE_Playable.app/Contents/Resources/Data/StreamingAssets/aa/StandaloneOSX"


def _fmt_mb(n: int) -> str:
    return f"{n / (1024 * 1024):.2f} MB"


def _fmt_kb(n: int) -> str:
    return f"{n / 1024:.1f} KB"


def _resolve_bundle(target: str) -> Path:
    p = Path(target)
    if p.exists():
        return p
    for base in (DEFAULT_APP_AA, DEFAULT_OSX_AA):
        if not base.exists():
            continue
        direct = base / target
        if direct.exists():
            return direct
        matches = sorted(base.glob(f"*{target}*.bundle"), key=lambda x: x.stat().st_mtime, reverse=True)
        if matches:
            return matches[0]
    raise FileNotFoundError(f"Bundle not found: {target}")


def _obj_name(obj: Any) -> str:
    try:
        data = obj.read()
        return getattr(data, "m_Name", "") or getattr(data, "name", "") or f"pathid_{obj.path_id}"
    except Exception:
        return f"pathid_{obj.path_id}"


def cmd_inspect(args: argparse.Namespace) -> int:
    t0 = time.perf_counter()
    bundle_path = _resolve_bundle(args.bundle)
    env = UnityPy.load(str(bundle_path))

    by_type_count: collections.Counter[str] = collections.Counter()
    by_type_bytes: collections.Counter[str] = collections.Counter()
    items: list[tuple[int, str, str, str]] = []
    q = (args.filter or "").lower()

    for obj in env.objects:
        tname = obj.type.name
        size = getattr(obj, "byte_size", 0) or 0
        extra = ""
        name = ""
        need_detail = (
            args.top > 0
            or bool(q)
            or tname in ("Texture2D", "AudioClip", "Mesh", "AnimationClip", "TextAsset", "Shader")
        )
        if need_detail:
            try:
                data = obj.read()
                name = getattr(data, "m_Name", "") or getattr(data, "name", "") or ""
                if tname == "Texture2D":
                    w = getattr(data, "m_Width", 0)
                    h = getattr(data, "m_Height", 0)
                    fmt = getattr(data, "m_TextureFormat", "?")
                    mips = getattr(data, "m_MipCount", 1)
                    stream = getattr(data, "m_StreamData", None)
                    stream_sz = getattr(stream, "size", 0) if stream else 0
                    img_sz = len(getattr(data, "image_data", b"") or b"")
                    size = max(size, stream_sz, img_sz)
                    extra = f"{w}x{h} {fmt} mips={mips}"
                elif tname == "AudioClip":
                    res = getattr(data, "m_Resource", None)
                    res_sz = getattr(res, "m_Size", 0) if res else 0
                    size = max(size, res_sz)
                    freq = getattr(data, "m_Frequency", 0)
                    ch = getattr(data, "m_Channels", 0)
                    dur = getattr(data, "m_Length", 0.0)
                    extra = f"{dur:.1f}s {freq}Hz {ch}ch"
                elif tname == "Mesh":
                    stream = getattr(data, "m_StreamData", None)
                    stream_sz = getattr(stream, "size", 0) if stream else 0
                    size += stream_sz
            except Exception:
                pass

        by_type_count[tname] += 1
        by_type_bytes[tname] += size
        if q and q not in name.lower() and q not in tname.lower():
            continue
        if args.type and args.type.lower() != tname.lower():
            continue
        items.append((size, tname, name or f"#{obj.path_id}", extra))

    dt_ms = (time.perf_counter() - t0) * 1000.0
    disk_sz = bundle_path.stat().st_size
    print(f"Bundle: {bundle_path.name} ({_fmt_mb(disk_sz)} on disk, parsed in {dt_ms:.0f} ms)")
    print("\nBy Object Type (uncompressed stream + serialized size):")
    for tname, total_b in by_type_bytes.most_common(12):
        print(f"  {tname:<20s} {by_type_count[tname]:>6d} objs  {_fmt_mb(total_b):>10s}")

    items.sort(key=lambda x: x[0], reverse=True)
    if args.top > 0:
        print(f"\nTop {min(args.top, len(items))} matching objects:")
        for sz, tname, name, extra in items[: args.top]:
            ext_s = f"  [{extra}]" if extra else ""
            print(f"  {_fmt_kb(sz):>10s}  {tname:<16s} {name}{ext_s}")
    return 0


def cmd_audit(args: argparse.Namespace) -> int:
    t0 = time.perf_counter()
    aa_dir = Path(args.dir) if args.dir else DEFAULT_OSX_AA
    bundles = sorted(aa_dir.glob("*.bundle"), key=lambda p: p.stat().st_size, reverse=True)
    if not bundles:
        print(f"No .bundle files found in {aa_dir}", file=sys.stderr)
        return 1

    total_disk = sum(b.stat().st_size for b in bundles)
    global_type_bytes: collections.Counter[str] = collections.Counter()
    global_type_counts: collections.Counter[str] = collections.Counter()
    tex_formats: collections.Counter[str] = collections.Counter()
    tex_format_bytes: collections.Counter[str] = collections.Counter()
    tex_sizes: collections.Counter[str] = collections.Counter()
    audio_patterns: collections.Counter[str] = collections.Counter()
    audio_pattern_bytes: collections.Counter[str] = collections.Counter()
    dup_tracker: dict[tuple[str, str], list[str]] = collections.defaultdict(list)
    dup_bytes: dict[tuple[str, str], int] = {}

    print(f"Auditing {len(bundles)} bundles in {aa_dir} (total disk: {_fmt_mb(total_disk)})...\n")
    print(f"{'Bundle':<46s} {'Disk':>8s} {'Tex':>8s} {'Mesh':>8s} {'Anim':>8s} {'Audio':>8s} {'Other':>8s}")
    print("-" * 102)

    for b in bundles:
        disk_b = b.stat().st_size
        if disk_b < args.min_mb * 1024 * 1024 and len(bundles) > 15:
            continue
        env = UnityPy.load(str(b))
        b_type: collections.Counter[str] = collections.Counter()
        for obj in env.objects:
            tname = obj.type.name
            sz = getattr(obj, "byte_size", 0) or 0
            name = ""
            if tname in ("Texture2D", "AudioClip", "Mesh", "AnimationClip"):
                try:
                    data = obj.read()
                    name = getattr(data, "m_Name", "") or ""
                    if tname == "Texture2D":
                        stream = getattr(data, "m_StreamData", None)
                        stream_sz = getattr(stream, "size", 0) if stream else 0
                        img_sz = len(getattr(data, "image_data", b"") or b"")
                        sz = max(sz, stream_sz, img_sz)
                        fmt = str(getattr(data, "m_TextureFormat", "?"))
                        tex_formats[fmt] += 1
                        tex_format_bytes[fmt] += sz
                        w = getattr(data, "m_Width", 0)
                        h = getattr(data, "m_Height", 0)
                        tex_sizes[f"{max(w, h)}"] += 1
                    elif tname == "AudioClip":
                        res = getattr(data, "m_Resource", None)
                        res_sz = getattr(res, "m_Size", 0) if res else 0
                        sz = max(sz, res_sz)
                        low = name.lower()
                        cat = "other"
                        for key in ("sync", "season", "event", "coop", "music", "ambient", "voice", "zombie", "weapon", "ui"):
                            if key in low:
                                cat = key
                                break
                        audio_patterns[cat] += 1
                        audio_pattern_bytes[cat] += sz
                    elif tname == "Mesh":
                        stream = getattr(data, "m_StreamData", None)
                        sz += getattr(stream, "size", 0) if stream else 0
                except Exception:
                    pass
                if name and sz > 4096:
                    key = (tname, name)
                    dup_tracker[key].append(b.name.split("_assets_")[0])
                    dup_bytes[key] = max(dup_bytes.get(key, 0), sz)

            b_type[tname] += sz
            global_type_bytes[tname] += sz
            global_type_counts[tname] += 1

        tex_b = b_type["Texture2D"]
        mesh_b = b_type["Mesh"]
        anim_b = b_type["AnimationClip"]
        aud_b = b_type["AudioClip"]
        other_b = sum(v for k, v in b_type.items() if k not in ("Texture2D", "Mesh", "AnimationClip", "AudioClip"))
        short_name = b.name.split("_assets_")[0][:45]
        print(
            f"{short_name:<46s} {_fmt_mb(disk_b):>8s} {_fmt_mb(tex_b):>8s} "
            f"{_fmt_mb(mesh_b):>8s} {_fmt_mb(anim_b):>8s} {_fmt_mb(aud_b):>8s} {_fmt_mb(other_b):>8s}"
        )

    print("\n=== Global Uncompressed Breakdown ===")
    for tname, tot in global_type_bytes.most_common(10):
        print(f"  {tname:<20s} {global_type_counts[tname]:>6d} objs  {_fmt_mb(tot):>10s}")

    print("\n=== Texture2D Formats ===")
    for fmt, tot in tex_format_bytes.most_common(12):
        print(f"  {fmt:<28s} {tex_formats[fmt]:>5d} tex   {_fmt_mb(tot):>10s}")

    print("\n=== Texture2D Max Dimensions ===")
    for dim, cnt in sorted(tex_sizes.items(), key=lambda x: int(x[0]) if x[0].isdigit() else 0, reverse=True)[:10]:
        print(f"  max_dim={dim:<6s} {cnt:>5d} textures")

    if audio_pattern_bytes:
        print("\n=== AudioClip Categories ===")
        for cat, tot in audio_pattern_bytes.most_common(12):
            print(f"  {cat:<16s} {audio_patterns[cat]:>5d} clips {_fmt_mb(tot):>10s}")

    dups = [(len(set(blist)) - 1, dup_bytes[k] * (len(set(blist)) - 1), k, sorted(set(blist)))
            for k, blist in dup_tracker.items() if len(set(blist)) > 1]
    dups.sort(key=lambda x: x[1], reverse=True)
    total_dup = sum(x[1] for x in dups)
    print(f"\n=== Cross-Bundle Duplicates: {len(dups)} assets wasting {_fmt_mb(total_dup)} uncompressed ===")
    for extra_cnt, wasted, (tname, name), blist in dups[:15]:
        print(f"  {_fmt_kb(wasted):>10s}  {tname:<14s} {name:<36s} x{extra_cnt + 1} ({', '.join(blist[:3])})")

    print(f"\nCompleted audit in {time.perf_counter() - t0:.2f}s")
    return 0


def _ensure_backup(bundle_path: Path) -> Path:
    bak = bundle_path.with_suffix(bundle_path.suffix + ".orig")
    if not bak.exists():
        shutil.copy2(bundle_path, bak)
    return bak


def cmd_replace_tex(args: argparse.Namespace) -> int:
    t0 = time.perf_counter()
    bundle_path = _resolve_bundle(args.bundle)
    img_path = Path(args.image)
    if not img_path.exists():
        print(f"Image not found: {img_path}", file=sys.stderr)
        return 1

    if not args.no_backup:
        _ensure_backup(bundle_path)

    env = UnityPy.load(str(bundle_path))
    target_low = args.name.lower()
    matched = 0
    new_img = Image.open(img_path).convert("RGBA")

    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        data = obj.read()
        name = getattr(data, "m_Name", "") or ""
        if name.lower() == target_low or (args.contains and target_low in name.lower()):
            w = getattr(data, "m_Width", new_img.width)
            h = getattr(data, "m_Height", new_img.height)
            patch_img = new_img if args.keep_size else new_img.resize((w, h), Image.Resampling.LANCZOS)
            data.image = patch_img
            data.save()
            matched += 1
            print(f"  Patched Texture2D '{name}' ({w}x{h} -> {patch_img.width}x{patch_img.height})")

    if matched == 0:
        print(f"[FAIL] No Texture2D matching '{args.name}' found in {bundle_path.name}", file=sys.stderr)
        return 1

    out_path = Path(args.out) if args.out else bundle_path
    tmp_path = out_path.with_suffix(out_path.suffix + ".tmp")
    packer = "lz4" if args.compression == "lz4" else ("lzma" if args.compression == "lzma" else "original")
    with open(tmp_path, "wb") as f:
        f.write(env.file.save(packer=packer))
    os.replace(tmp_path, out_path)
    dt_ms = (time.perf_counter() - t0) * 1000.0
    print(f"[bundle-patch] Patched {matched} texture(s) in {out_path.name} ({_fmt_mb(out_path.stat().st_size)}) in {dt_ms:.0f} ms")
    return 0


def cmd_replace_text(args: argparse.Namespace) -> int:
    t0 = time.perf_counter()
    bundle_path = _resolve_bundle(args.bundle)
    src_path = Path(args.file)
    if not src_path.exists():
        print(f"Input file not found: {src_path}", file=sys.stderr)
        return 1

    if not args.no_backup:
        _ensure_backup(bundle_path)

    payload = src_path.read_bytes()
    env = UnityPy.load(str(bundle_path))
    target_low = args.name.lower()
    matched = 0

    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        data = obj.read()
        name = getattr(data, "m_Name", "") or ""
        if name.lower() == target_low or (args.contains and target_low in name.lower()):
            data.m_Script = payload.decode("utf-8", errors="surrogateescape")
            data.save()
            matched += 1
            print(f"  Patched TextAsset '{name}' ({len(payload)} bytes)")

    if matched == 0:
        print(f"[FAIL] No TextAsset matching '{args.name}' found in {bundle_path.name}", file=sys.stderr)
        return 1

    out_path = Path(args.out) if args.out else bundle_path
    tmp_path = out_path.with_suffix(out_path.suffix + ".tmp")
    with open(tmp_path, "wb") as f:
        f.write(env.file.save(packer="lz4"))
    os.replace(tmp_path, out_path)
    dt_ms = (time.perf_counter() - t0) * 1000.0
    print(f"[bundle-patch] Patched {matched} TextAsset(s) in {out_path.name} in {dt_ms:.0f} ms")
    return 0


def cmd_restore(args: argparse.Namespace) -> int:
    bundle_path = _resolve_bundle(args.bundle)
    bak = bundle_path.with_suffix(bundle_path.suffix + ".orig")
    if not bak.exists():
        print(f"No backup found at {bak}", file=sys.stderr)
        return 1
    shutil.copy2(bak, bundle_path)
    print(f"[bundle-patch] Restored {bundle_path.name} from {bak.name}")
    return 0


def main() -> int:
    ap = argparse.ArgumentParser(prog="patch_bundle", description="Unity 6 AssetBundle inspector & sub-second binary patcher")
    sub = ap.add_subparsers(dest="cmd", required=True)

    p_ins = sub.add_parser("inspect", help="Inspect contents and sizes of a single .bundle")
    p_ins.add_argument("bundle", help="Path or substring of bundle name")
    p_ins.add_argument("--filter", default=None)
    p_ins.add_argument("--type", default=None)
    p_ins.add_argument("--top", type=int, default=25)
    p_ins.set_defaults(func=cmd_inspect)

    p_aud = sub.add_parser("audit", help="Audit all Addressables .bundle files for exact size/format/duplicate breakdown")
    p_aud.add_argument("--dir", default=None)
    p_aud.add_argument("--min-mb", type=float, default=1.0)
    p_aud.set_defaults(func=cmd_audit)

    p_tex = sub.add_parser("replace-tex", help="Hot-patch a Texture2D inside a .bundle in <0.5s")
    p_tex.add_argument("bundle")
    p_tex.add_argument("name", help="Exact Texture2D m_Name (or substring with --contains)")
    p_tex.add_argument("image", help="PNG/JPG image path")
    p_tex.add_argument("--contains", action="store_true")
    p_tex.add_argument("--keep-size", action="store_true")
    p_tex.add_argument("--compression", choices=["lz4", "lzma", "original"], default="lz4")
    p_tex.add_argument("--out", default=None)
    p_tex.add_argument("--no-backup", action="store_true")
    p_tex.set_defaults(func=cmd_replace_tex)

    p_txt = sub.add_parser("replace-text", help="Hot-patch a TextAsset inside a .bundle in <0.5s")
    p_txt.add_argument("bundle")
    p_txt.add_argument("name")
    p_txt.add_argument("file")
    p_txt.add_argument("--contains", action="store_true")
    p_txt.add_argument("--out", default=None)
    p_txt.add_argument("--no-backup", action="store_true")
    p_txt.set_defaults(func=cmd_replace_text)

    p_res = sub.add_parser("restore", help="Restore a patched .bundle from its .orig backup")
    p_res.add_argument("bundle")
    p_res.set_defaults(func=cmd_restore)

    args = ap.parse_args()
    return args.func(args)


if __name__ == "__main__":
    raise SystemExit(main())
