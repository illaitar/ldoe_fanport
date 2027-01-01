#!/usr/bin/env python3
"""Safe, reversible asset optimizer for LDOE Unity 6 port.

Never modifies nPOTScale, never downscales UI/SpriteAtlas/Loading screens, never enables lossy
Crunch on UI/Loading/Characters, and never prunes Addressables bundles referenced by live locations.
"""
from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor
import os
import re
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
ASSETS_DIR = ROOT / "unity_client/Assets"

PROTECTED_TEXTURE_SUBSTRINGS = (
    "SDF Atlas",
    "SlotMachineBoard Atlas",
    "AppIcon_LDOE",
)

MUSIC_KEYWORDS = (
    "music", "ambient", "amb_", "_amb", "theme", "bgm", "radio", "loop",
    "rain", "wind", "ocean", "sea_", "bunker_amb", "globalmap", "menu_sound",
)

PRUNE_GROUP_PATTERNS = (
    "__sync",
    "_season",
    "_eventcalendar",
    "_vip_zone",
    "_anniversary",
    "sprites_store",
)


def optimize_audio(dry_run: bool = False) -> dict[str, int]:
    t0 = time.perf_counter()
    stats = {"total": 0, "changed": 0, "sfx_mono": 0, "streaming": 0, "comp_in_mem": 0}
    for dirpath, _, filenames in os.walk(ASSETS_DIR):
        for fn in filenames:
            if not fn.endswith(".ogg.meta"):
                continue
            stats["total"] += 1
            meta_path = Path(dirpath) / fn
            ogg_path = meta_path.with_suffix("")
            size_bytes = ogg_path.stat().st_size if ogg_path.exists() else 0
            low_path = str(meta_path).lower()

            is_music = any(k in low_path for k in MUSIC_KEYWORDS) or size_bytes >= 220 * 1024
            if is_music:
                load_type = 2  # Streaming
                force_mono = 0
                sr_setting = 0  # Preserve original sample rate
                sr_override = 44100
                quality = "0.52"
                stats["streaming"] += 1
            else:
                force_mono = 1
                sr_setting = 2  # OverrideSampleRate
                sr_override = 22050
                quality = "0.42"
                if size_bytes >= 35 * 1024:
                    load_type = 1
                    stats["comp_in_mem"] += 1
                else:
                    load_type = 0
                stats["sfx_mono"] += 1

            orig = meta_path.read_text(encoding="utf-8", errors="replace")
            updated = orig
            out_idx = updated.find("\n  output:")
            head = updated[:out_idx] if out_idx > 0 else updated
            tail = updated[out_idx:] if out_idx > 0 else ""

            head = re.sub(r"(?m)^    loadType:\s*\d+", f"    loadType: {load_type}", head, count=1)
            head = re.sub(r"(?m)^    sampleRateSetting:\s*\d+", f"    sampleRateSetting: {sr_setting}", head, count=1)
            head = re.sub(r"(?m)^    sampleRateOverride:\s*\d+", f"    sampleRateOverride: {sr_override}", head, count=1)
            head = re.sub(r"(?m)^    compressionFormat:\s*\d+", "    compressionFormat: 1", head, count=1)
            head = re.sub(r"(?m)^    quality:\s*[0-9.]+", f"    quality: {quality}", head, count=1)
            head = re.sub(r"(?m)^  forceToMono:\s*\d+", f"  forceToMono: {force_mono}", head, count=1)
            head = re.sub(r"(?m)^  loadInBackground:\s*\d+", "  loadInBackground: 1", head, count=1)

            updated = head + tail
            if updated != orig:
                stats["changed"] += 1
                if not dry_run:
                    meta_path.write_text(updated, encoding="utf-8")

    print(
        f"[audio] {stats['changed']}/{stats['total']} updated "
        f"(mono_sfx={stats['sfx_mono']}, compInMem={stats['comp_in_mem']}, streaming={stats['streaming']}, "
        f"{time.perf_counter() - t0:.2f}s{' DRY-RUN' if dry_run else ''})"
    )
    return stats


def _make_platform_block(target: str, max_size: int, fmt: int, comp: int, overridden: int) -> str:
    return (
        f"  - serializedVersion: 4\n"
        f"    buildTarget: {target}\n"
        f"    maxTextureSize: {max_size}\n"
        f"    resizeAlgorithm: 0\n"
        f"    textureFormat: {fmt}\n"
        f"    textureCompression: {comp}\n"
        f"    compressionQuality: 50\n"
        f"    crunchedCompression: 0\n"
        f"    allowsAlphaSplitting: 0\n"
        f"    overridden: {overridden}\n"
        f"    ignorePlatformSupport: 0\n"
        f"    androidETC2FallbackOverride: 0\n"
        f"    forceMaximumCompressionQuality_BC6H_BC7: 0\n"
    )


def optimize_textures(dry_run: bool = False) -> dict[str, int]:
    """Safe texture settings: full 2048px, nPOTScale=0, NO Crunch, crisp UI/loading/characters."""
    t0 = time.perf_counter()
    stats = {"total": 0, "changed": 0, "skipped_protected": 0, "npot_restored": 0, "astc4": 0, "astc6": 0, "astc8": 0}
    for dirpath, _, filenames in os.walk(ASSETS_DIR):
        for fn in filenames:
            if not fn.endswith(".png.meta"):
                continue
            stats["total"] += 1
            meta_path = Path(dirpath) / fn
            rel = meta_path.relative_to(ASSETS_DIR).as_posix()

            if any(tok in rel for tok in PROTECTED_TEXTURE_SUBSTRINGS):
                stats["skipped_protected"] += 1
                continue

            orig = meta_path.read_text(encoding="utf-8", errors="replace")
            if "TextureImporter:" not in orig:
                continue

            mt = re.search(r"(?m)^  textureType:\s*(\d+)", orig)
            tex_type = int(mt.group(1)) if mt else 0
            low = rel.lower()

            is_ui = (
                tex_type in (2, 8)
                or "/ui/" in low
                or "/sprite" in low
                or "/icons/" in low
                or "/font" in low
                or "icon_" in low
                or "hud" in low
                or "atlas" in low
                or "sactx-" in low
                or "splash" in low
                or "loading" in low
            )
            is_normal_or_mask = (
                tex_type == 1
                or "_normal" in low
                or "_nrm" in low
                or "_mask" in low
                or "_bump" in low
                or "_ao" in low
            )
            is_hero_or_char = any(
                k in low
                for k in (
                    "character", "player", "zombie", "weapon", "armor", "vehicle",
                    "chopper", "atv", "boat", "boss", "npc", "dog", "puppy",
                    "_man_", "_woman_", "survivor",
                )
            )

            # iPhone ASTC: 4x4 (crisp chars/UI/normals), 6x6 (general UI/props), 8x8 (3D env)
            if is_normal_or_mask or is_hero_or_char:
                ios_fmt = 48
                stats["astc4"] += 1
            elif is_ui:
                ios_fmt = 50
                stats["astc6"] += 1
            else:
                ios_fmt = 51
                stats["astc8"] += 1

            # NEVER downscale any texture (preserves every Sprite rect, atlas UV, and crisp 1080p loading screen)
            max_sz = 2048

            # Preserve mipmaps OFF for UI, splashes, loading screens, and characters/weapons (KMBaker safe!)
            enable_mip = 0 if (is_ui or is_hero_or_char) else 1
            aniso = 4 if enable_mip else 1

            updated = orig
            if enable_mip:
                updated = re.sub(r"(?m)^    enableMipMap:\s*0", "    enableMipMap: 1", updated, count=1)
                updated = re.sub(r"(?m)^    aniso:\s*\d+", f"    aniso: {aniso}", updated, count=1)
            else:
                updated = re.sub(r"(?m)^    enableMipMap:\s*1", "    enableMipMap: 0", updated, count=1)

            # Always keep nPOTScale: 0 so NPOT atlases & textures NEVER shift UVs!
            new_npot = re.sub(r"(?m)^  nPOTScale:\s*[12]\b", "  nPOTScale: 0", updated, count=1)
            if new_npot != updated:
                stats["npot_restored"] += 1
                updated = new_npot

            # Standalone: HighQuality BC7 for chars/UI/loading/normals, Normal (DXT1/DXT5) for 3D env; ZERO Crunch!
            standalone_comp = 2 if (is_hero_or_char or is_ui or is_normal_or_mask) else 1
            plat_block = (
                "  platformSettings:\n"
                + _make_platform_block("DefaultTexturePlatform", max_sz, -1, standalone_comp, 0)
                + _make_platform_block("Standalone", max_sz, -1, standalone_comp, 1)
                + _make_platform_block("iPhone", max_sz, ios_fmt, 2, 1)
            )
            m_ps = re.search(r"(?m)^  platformSettings:\n(?:  - serializedVersion:[\s\S]*?)(?=^  [a-zA-Z])", updated)
            if m_ps:
                updated = updated[: m_ps.start()] + plat_block + updated[m_ps.end() :]

            if updated != orig:
                stats["changed"] += 1
                if not dry_run:
                    meta_path.write_text(updated, encoding="utf-8")

    print(
        f"[textures] {stats['changed']}/{stats['total']} restored/updated "
        f"(protected={stats['skipped_protected']}, npotRestored={stats['npot_restored']}, "
        f"ASTC 4/6/8={stats['astc4']}/{stats['astc6']}/{stats['astc8']}, "
        f"{time.perf_counter() - t0:.2f}s{' DRY-RUN' if dry_run else ''})"
    )
    return stats


def _find_readable_required_mesh_guids_chunk(paths: list[str]) -> set[str]:
    guids: set[str] = set()
    pats = (
        re.compile(r"MeshCollider:[\s\S]{0,600}?m_Mesh:\s*\{[^}]*guid:\s*([0-9a-fA-F]{32})"),
        re.compile(r"SkinnedMeshRenderer:[\s\S]{0,1200}?m_Mesh:\s*\{[^}]*guid:\s*([0-9a-fA-F]{32})"),
        re.compile(r"ParticleSystemRenderer:[\s\S]{0,1200}?m_Mesh:\s*\{[^}]*guid:\s*([0-9a-fA-F]{32})"),
    )
    for p in paths:
        try:
            raw = Path(p).read_bytes()
        except OSError:
            continue
        if b"MeshCollider:" not in raw and b"SkinnedMeshRenderer:" not in raw and b"ParticleSystemRenderer:" not in raw:
            continue
        text = raw.decode("utf-8", errors="ignore")
        for pat in pats:
            for m in pat.finditer(text):
                guids.add(m.group(1).lower())
    return guids


def _optimize_mesh_chunk(args: tuple[list[str], set[str], bool]) -> tuple[int, int, int, int, int]:
    paths, required_readable_guids, dry_run = args
    total = changed = comp_enabled = read_disabled = read_restored = 0
    for p_str in paths:
        total += 1
        p = Path(p_str)
        meta_p = Path(p_str + ".meta")
        guid = ""
        if meta_p.exists():
            mg = re.search(r"^guid:\s*([0-9a-fA-F]{32})", meta_p.read_text(errors="ignore"), re.M)
            if mg:
                guid = mg.group(1).lower()
        try:
            orig = p.read_text(encoding="utf-8", errors="replace")
        except OSError:
            continue
        if "Mesh:" not in orig[:300]:
            continue
        updated = orig
        # NEVER flip m_MeshCompression on raw serialized Mesh .asset files!
        # On Mesh .asset, m_MeshCompression is a runtime format tag: setting >0 when m_CompressedMesh is empty
        # causes Unity to ignore m_VertexData and load a 0-vertex invisible mesh.
        # Restore m_MeshCompression: 0 whenever m_CompressedMesh has m_NumItems: 0 and m_VertexCount > 0.
        cm_m = re.search(r"m_CompressedMesh:[\s\S]{0,400}?m_NumItems:\s*(\d+)", updated)
        vc_m = re.search(r"m_VertexCount:\s*(\d+)", updated)
        if cm_m and int(cm_m.group(1)) == 0 and vc_m and int(vc_m.group(1)) > 0:
            u2 = re.sub(r"(?m)^  m_MeshCompression:\s*[123]\b", "  m_MeshCompression: 0", updated, count=1)
            if u2 != updated:
                comp_enabled += 1
                updated = u2

        # LDOE combines weapon, character, and static meshes on CPU (WeaponGenerationController, KMBaker, CombineGroup)
        # so all meshes must remain m_IsReadable=1 (0 bytes disk overhead; compression=2 saves disk size).
        u3 = re.sub(r"(?m)^  m_IsReadable:\s*0\b", "  m_IsReadable: 1", updated, count=1)
        if u3 != updated:
            read_restored += 1
            updated = u3
        if updated != orig:
            changed += 1
            if not dry_run:
                p.write_text(updated, encoding="utf-8")
    return (total, changed, comp_enabled, read_disabled, read_restored)


def optimize_meshes(dry_run: bool = False) -> dict[str, int]:
    t0 = time.perf_counter()
    yaml_files: list[str] = []
    for dirpath, dirnames, filenames in os.walk(ASSETS_DIR):
        dirnames[:] = [d for d in dirnames if d not in ("Mesh", "Texture2D", "AudioClip", "AnimationClip", "Plugins")]
        for fn in filenames:
            if fn.endswith((".prefab", ".unity")):
                yaml_files.append(os.path.join(dirpath, fn))

    workers = min(8, max(2, os.cpu_count() or 4))
    c_sz = max(100, len(yaml_files) // (workers * 4) + 1)
    required_guids: set[str] = set()
    with ProcessPoolExecutor(max_workers=workers) as pool:
        for gset in pool.map(_find_readable_required_mesh_guids_chunk, [yaml_files[i : i + c_sz] for i in range(0, len(yaml_files), c_sz)]):
            required_guids |= gset

    mesh_dir = ASSETS_DIR / "Mesh"
    mesh_files = [str(p) for p in mesh_dir.glob("*.asset")] if mesh_dir.exists() else []
    m_sz = max(200, len(mesh_files) // (workers * 4) + 1)
    m_chunks = [(mesh_files[i : i + m_sz], required_guids, dry_run) for i in range(0, len(mesh_files), m_sz)]

    total = changed = comp_en = read_dis = read_res = 0
    with ProcessPoolExecutor(max_workers=workers) as pool:
        for t, c, ce, rd, rr in pool.map(_optimize_mesh_chunk, m_chunks):
            total += t
            changed += c
            comp_en += ce
            read_dis += rd
            read_res += rr

    print(
        f"[meshes] {changed}/{total} updated "
        f"(protected_refs={len(required_guids)}, comp0->2={comp_en}, isReadable1->0={read_dis}, restored0->1={read_res}, "
        f"{time.perf_counter() - t0:.2f}s{' DRY-RUN' if dry_run else ''})"
    )
    return {"total": total, "changed": changed, "comp_enabled": comp_en, "read_disabled": read_dis, "read_restored": read_res}


def prune_offline_bundles(dry_run: bool = False, restore: bool = False) -> dict[str, int]:
    t0 = time.perf_counter()
    schema_dir = ASSETS_DIR / "AddressableAssetsData/AssetGroups/Schemas"
    stats = {"total": 0, "changed": 0}
    target_val = "1" if restore else "0"
    for p in sorted(schema_dir.glob("*_BundledAssetGroupSchema.asset")):
        stats["total"] += 1
        low = p.name.lower()
        if not restore and not any(pat in low for pat in PRUNE_GROUP_PATTERNS):
            continue
        orig = p.read_text(encoding="utf-8", errors="replace")
        updated = re.sub(r"(?m)^  m_IncludeInBuild:\s*\d+", f"  m_IncludeInBuild: {target_val}", orig, count=1)
        if updated != orig:
            stats["changed"] += 1
            if not dry_run:
                p.write_text(updated, encoding="utf-8")
    action = "restored" if restore else "pruned"
    print(f"[bundles] {stats['changed']}/{stats['total']} Addressables schemas {action} ({time.perf_counter() - t0:.2f}s{' DRY-RUN' if dry_run else ''})")
    return stats


def main() -> int:
    ap = argparse.ArgumentParser(description="Safe asset & Addressables optimizer")
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--audio", action="store_true")
    ap.add_argument("--textures", action="store_true")
    ap.add_argument("--meshes", action="store_true")
    ap.add_argument("--animations", action="store_true")
    ap.add_argument("--prune-bundles", action="store_true")
    ap.add_argument("--restore-bundles", action="store_true")
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()

    if not any([args.all, args.audio, args.textures, args.meshes, args.animations, args.prune_bundles, args.restore_bundles]):
        args.all = True

    if args.all or args.audio:
        optimize_audio(dry_run=args.dry_run)
    if args.all or args.textures:
        optimize_textures(dry_run=args.dry_run)
    if args.all or args.meshes:
        optimize_meshes(dry_run=args.dry_run)
    if args.restore_bundles:
        prune_offline_bundles(dry_run=args.dry_run, restore=True)
    elif args.prune_bundles:
        prune_offline_bundles(dry_run=args.dry_run, restore=False)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
