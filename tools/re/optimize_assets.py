#!/usr/bin/env python3
"""SOTA reversible asset & Addressables build-size optimizer for LDOE Unity 6 port.

Targets:
  1. --audio         : 3D SFX -> mono, 22050 Hz, Vorbis q=0.42, loadInBackground=1,
                       CompressedInMemory (medium) / Streaming (music/ambient/long).
  2. --textures      : 3D textures -> mipmaps=1, aniso=2, Standalone Normal (DXT1/DXT5),
                       iPhone ASTC 4x4 (normals/masks) / 6x6 (chars/UI) / 8x8 (env/props);
                       Splash/Loading -> maxTextureSize=1024. Strictly preserves all 9 SDF atlases & AppIcon.
  3. --meshes        : Assets/Mesh/*.asset -> m_MeshCompression=2 (where 0), m_IsReadable=0
                       (strictly preserving meshes referenced by MeshCollider).
  4. --prune-bundles : Sets m_IncludeInBuild: 0 on offline-disabled Addressables groups
                       (__Sync, Season*, EventCalendar*, VIP_Zone, Anniversary, Sprites_Store).
                       Any shared dependency still used by core locations is auto-pulled by Addressables.
"""
from __future__ import annotations

import argparse
from concurrent.futures import ProcessPoolExecutor
import os
import re
import sys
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
                sr_setting = 0  # Preserve
                sr_override = 44100
                quality = "0.52"
                stats["streaming"] += 1
            else:
                force_mono = 1
                sr_setting = 2  # OverrideSampleRate
                sr_override = 22050
                quality = "0.42"
                # Short SFX (<35 KB ogg ~ <1.2s) stay DecompressOnLoad for 0 CPU decode; medium -> CompressedInMemory
                if size_bytes >= 35 * 1024:
                    load_type = 1
                    stats["comp_in_mem"] += 1
                else:
                    load_type = 0
                stats["sfx_mono"] += 1

            orig = meta_path.read_text(encoding="utf-8", errors="replace")
            updated = orig
            # Patch only inside defaultSettings block (first occurrence before output:)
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
    t0 = time.perf_counter()
    stats = {"total": 0, "changed": 0, "skipped_protected": 0, "mip_enabled": 0, "astc8": 0, "astc6": 0, "astc4": 0}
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

            # Check textureType (8 = Sprite, 1 = NormalMap, 4 = SingleChannel, 2 = GUI)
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
            )
            is_splash = "splash_screen" in low or "loading_screen" in low or "_loading." in low
            is_normal_or_mask = (
                tex_type == 1
                or "_normal" in low
                or "_nrm" in low
                or "_mask" in low
                or "_bump" in low
                or "_ao" in low
            )
            is_hero_or_char = any(
                k in low for k in ("character", "player", "zombie", "weapon", "armor", "vehicle", "chopper", "atv", "boat", "boss", "npc", "dog", "puppy")
            )
            is_atlas_or_map = any(k in low for k in ("atlas", "globalmap", "worldmap", "minimap", "terrain"))

            # Choose iPhone ASTC block size (48=4x4, 50=6x6, 51=8x8)
            # Keep characters, weapons, armor, normals, masks at crisp ASTC 4x4 & full 2048px (no blur / KMBaker safe!)
            if is_normal_or_mask or is_hero_or_char:
                ios_fmt = 48  # ASTC 4x4 (crisp)
                stats["astc4"] += 1
            elif is_ui or is_splash:
                ios_fmt = 50  # ASTC 6x6
                stats["astc6"] += 1
            else:
                ios_fmt = 51  # ASTC 8x8 (env, props, floors, walls, foliage)
                stats["astc8"] += 1

            # Never downscale characters/UI/props — only cap giant 5-8MB splash/loading screens to 1024
            max_sz = 1024 if is_splash else 2048

            # Do NOT enable mipmaps on UI, splashes, or characters/weapons (KMBaker packs char textures at runtime!)
            enable_mip = 0 if (is_ui or is_splash or is_hero_or_char) else 1
            aniso = 4 if enable_mip else 1

            updated = orig
            if enable_mip:
                new_u = re.sub(r"(?m)^    enableMipMap:\s*0", "    enableMipMap: 1", updated, count=1)
                if new_u != updated:
                    stats["mip_enabled"] += 1
                    updated = new_u
                updated = re.sub(r"(?m)^    aniso:\s*\d+", f"    aniso: {aniso}", updated, count=1)
            else:
                updated = re.sub(r"(?m)^    enableMipMap:\s*1", "    enableMipMap: 0", updated, count=1)

            # Standalone: HighQuality BC7 for characters/UI/normals, Normal (DXT1/DXT5) for env/props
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
        f"[textures] {stats['changed']}/{stats['total']} updated "
        f"(protected={stats['skipped_protected']}, mipEnabled={stats['mip_enabled']}, "
        f"ASTC 4x4={stats['astc4']} / 6x6={stats['astc6']} / 8x8={stats['astc8']}, "
        f"{time.perf_counter() - t0:.2f}s{' DRY-RUN' if dry_run else ''})"
    )
    return stats


def _find_readable_required_mesh_guids_chunk(paths: list[str]) -> set[str]:
    guids: set[str] = set()
    # Meshes referenced by MeshCollider, SkinnedMeshRenderer (KMBaker runtime combine), or ParticleSystemRenderer must stay readable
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
        low_name = p.name.lower()
        is_nav_or_spline = any(k in low_name for k in ("spline", "obstacle", "dontbake", "navmesh"))
        # Enable Medium compression where disabled (0 -> 2), skipping procedural Spline/Obstacle meshes read by RuntimeNavMeshBuilder
        if not is_nav_or_spline:
            u2 = re.sub(r"(?m)^  m_MeshCompression:\s*0\b", "  m_MeshCompression: 2", updated, count=1)
            if u2 != updated:
                comp_enabled += 1
                updated = u2

        # Skinned meshes (non-empty m_BindPose) and MeshCollider/SkinnedMeshRenderer/Particle meshes MUST remain readable
        head_chunk = orig[:1500]
        has_bindpose = ("m_BindPose:" in head_chunk) and ("m_BindPose: []" not in head_chunk)
        must_be_readable = has_bindpose or (guid and guid in required_readable_guids)
        if must_be_readable:
            u3 = re.sub(r"(?m)^  m_IsReadable:\s*0\b", "  m_IsReadable: 1", updated, count=1)
            if u3 != updated:
                read_restored += 1
                updated = u3
        else:
            u3 = re.sub(r"(?m)^  m_IsReadable:\s*1\b", "  m_IsReadable: 0", updated, count=1)
            if u3 != updated:
                read_disabled += 1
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
        if not any(pat in low for pat in PRUNE_GROUP_PATTERNS):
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
    ap = argparse.ArgumentParser(description="SOTA asset & Addressables build-size optimizer")
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--audio", action="store_true")
    ap.add_argument("--textures", action="store_true")
    ap.add_argument("--meshes", action="store_true")
    ap.add_argument("--prune-bundles", action="store_true")
    ap.add_argument("--restore-bundles", action="store_true")
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()

    if not any([args.all, args.audio, args.textures, args.meshes, args.prune_bundles, args.restore_bundles]):
        args.all = True

    if args.all or args.audio:
        optimize_audio(dry_run=args.dry_run)
    if args.all or args.textures:
        optimize_textures(dry_run=args.dry_run)
    if args.all or args.meshes:
        optimize_meshes(dry_run=args.dry_run)
    if args.all or args.prune_bundles:
        prune_offline_bundles(dry_run=args.dry_run, restore=False)
    elif args.restore_bundles:
        prune_offline_bundles(dry_run=args.dry_run, restore=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
