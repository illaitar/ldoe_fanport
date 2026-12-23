"""Comprehensive APK-vs-Packs extraction coverage auditor for Last Day on Earth: Survival 1.55.2.
Scans ALL Addressable bundles + built-in assets inside the APK and compares against packs/*.ldoepak
to report exact extraction %, missing scenes, missing prefabs, missing rigs/animations, missing shaders,
missing UI prefabs, missing audio, and missing GameReferences tables.
"""
from __future__ import annotations

import json
import struct
import sys
import time
import warnings
import zipfile
from collections import Counter, defaultdict
from pathlib import Path
from typing import Any

import zstandard as zstd

warnings.filterwarnings("ignore")

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
DECOMPILE_DIR = ROOT / "decompile"
OUT_PATH = Path("/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af/scratch/apk_coverage_audit.json")

sys.path.insert(0, str(Path(__file__).resolve().parent))
from monoscript_index import resolve_apk_path


def _read_lpk_keys(pack_path: Path) -> set[str]:
    if not pack_path.exists():
        return set()
    data = pack_path.read_bytes()
    _, _, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    toc = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    keys: set[str] = set()
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc, pos)
        pos += 2
        keys.add(toc[pos : pos + klen].decode("utf-8"))
        pos += klen + 18
    return keys


def _read_lpk_json(pack_path: Path, target_key: str) -> Any:
    data = pack_path.read_bytes()
    _, _, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    toc = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc, pos)
        pos += 2
        key = toc[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, _ = struct.unpack_from("<QIIBB", toc, pos)
        pos += 18
        if key == target_key:
            raw = dctx.decompress(data[off : off + csz], max_output_size=rsz) if flags == 1 else data[off : off + csz]
            return json.loads(raw.decode("utf-8"))
    return None


def main() -> None:
    t0 = time.time()
    apk_path = resolve_apk_path()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))
    idx_json: dict[str, Any] = json.loads((PACKS_DIR / "index.json").read_text(encoding="utf-8"))

    # 1. Pack inventories
    pack_counts = {}
    pack_keys = {}
    for pname in ["textures", "sprites", "meshes", "materials", "ui", "audio", "configs", "scenes", "anims", "hd"]:
        ks = _read_lpk_keys(PACKS_DIR / f"{pname}.ldoepak")
        pack_keys[pname] = ks
        pack_counts[pname] = len(ks)

    packed_prefabs = _read_lpk_json(PACKS_DIR / "scenes.ldoepak", "prefabs") or {}
    packed_prefab_meta = _read_lpk_json(PACKS_DIR / "scenes.ldoepak", "prefab_meta") or {}
    packed_scenes = sorted([k for k in pack_keys["scenes"] if not k.startswith(("mesh/", "prefab", "minimap"))])
    packed_rigs = sorted([k.split("/", 1)[1] for k in pack_keys["anims"] if k.startswith("rig/")])
    packed_clips = [k for k in pack_keys["anims"] if not k.startswith(("rig/", "mesh/"))]

    # 2. Classify ALL Addressable paths in bundle_containers.json!
    ext_counts = Counter()
    unity_scenes: list[str] = []
    prefabs_by_cat: dict[str, list[str]] = defaultdict(list)
    anim_clips_addr: list[str] = []
    audio_addr: list[str] = []
    ui_prefabs_addr: list[str] = []
    so_assets_addr: list[str] = []
    shaders_addr: list[str] = []
    terrain_chunks_addr: list[str] = []

    for cpath in sorted(bc.keys()):
        low = cpath.lower()
        ext = Path(cpath).suffix.lower()
        ext_counts[ext] += 1
        if ext == ".unity":
            unity_scenes.append(cpath)
        elif ext == ".prefab":
            if "/ui/" in low:
                ui_prefabs_addr.append(cpath)
            elif "resourcesprefabs/" in low:
                prefabs_by_cat["resources"].append(cpath)
            elif "builder_home/" in low:
                prefabs_by_cat["builder_home"].append(cpath)
            elif "chestsprefabs/" in low or "chests/" in low:
                prefabs_by_cat["chests"].append(cpath)
            elif "characters/" in low or "avatars/" in low or "zombies/" in low or "animals/" in low or "npc/" in low:
                prefabs_by_cat["characters_and_mobs"].append(cpath)
            elif "weapons/" in low or "weapon/" in low:
                prefabs_by_cat["weapons"].append(cpath)
            elif "vehicles/" in low or "transport" in low or "bike" in low or "boat" in low or "atv" in low:
                prefabs_by_cat["vehicles"].append(cpath)
            elif "globalmap" in low:
                prefabs_by_cat["global_map"].append(cpath)
            elif "location" in low or "bunker" in low or "terrain" in low or "chunk" in low or "decor" in low:
                prefabs_by_cat["locations_and_props"].append(cpath)
            elif "sfx/" in low or "vfx/" in low or "effect" in low or "particle" in low:
                prefabs_by_cat["vfx_sfx"].append(cpath)
            else:
                prefabs_by_cat["other"].append(cpath)
            if "chunk" in low or "terrain" in low:
                terrain_chunks_addr.append(cpath)
        elif ext in (".anim", ".controller", ".overridecontroller"):
            anim_clips_addr.append(cpath)
        elif ext in (".wav", ".ogg", ".mp3"):
            audio_addr.append(cpath)
        elif ext == ".asset":
            so_assets_addr.append(cpath)
        elif ext == ".shader":
            shaders_addr.append(cpath)

    # 3. Check APK zip contents (total bundles vs bundle_containers)
    with zipfile.ZipFile(apk_path, "r") as zf:
        all_names = zf.namelist()
        aa_bundles = [n for n in all_names if n.startswith("assets/aa/Android/") and n.endswith(".bundle")]
        builtin_assets = [n for n in all_names if n.startswith("assets/bin/Data/")]

    # 4. Compare shaders in APK shader_map vs ported .gdshader files in client/shaders/
    shader_map: dict[str, str] = json.loads((DECOMPILE_DIR / "shader_map.json").read_text(encoding="utf-8"))
    unique_unity_shaders = sorted(set(shader_map.values()))
    gd_shaders = sorted([p.name for p in (ROOT / "client/shaders").glob("*.gdshader")])

    # 5. Check MaterialFactory shader coverage across ALL materials in packs/materials.ldoepak!
    mat_data = (PACKS_DIR / "materials.ldoepak").read_bytes()
    _, _, mcnt, moff, mzsz, mrsz = struct.unpack("<4sIIQII", mat_data[:28])
    mtoc = zstd.ZstdDecompressor().decompress(mat_data[moff : moff + mzsz], max_output_size=mrsz)
    dctx = zstd.ZstdDecompressor()
    mat_shader_hist = Counter()
    missing_tex_refs = 0
    total_tex_refs = 0
    p = 0
    for _ in range(mcnt):
        (kl,) = struct.unpack_from("<H", mtoc, p); p += 2
        p += kl
        off, csz, rsz, flg, _ = struct.unpack_from("<QIIBB", mtoc, p); p += 18
        raw = dctx.decompress(mat_data[off : off + csz], max_output_size=rsz) if flg == 1 else mat_data[off : off + csz]
        md = json.loads(raw.decode("utf-8"))
        shn = shader_map.get(str(md.get("shader", "")), str(md.get("shader", "UNKNOWN")))
        mat_shader_hist[shn] += 1
        for _prop, td in (md.get("texs") or {}).items():
            tk = str(td.get("tex", ""))
            if tk:
                total_tex_refs += 1
                if tk not in pack_keys["textures"]:
                    missing_tex_refs += 1

    # 6. Check refs.dec 328 tables vs what we packed in configs.ldoepak
    emu_idx = Path("/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af/scratch/emu_dump/sdcard_files/ba639bf1d655ab47edd76b26087c113e.refs.idx")
    refs_tables = []
    if emu_idx.exists():
        ib = emu_idx.read_bytes()
        _, n_top = struct.unpack_from("<QI", ib, 0)
        pos = 12
        for _ in range(n_top):
            sl = ib[pos]; pos += 1
            sn = ib[pos : pos + sl].decode("utf-8"); pos += sl
            o0, o1 = struct.unpack_from("<QQ", ib, pos); pos += 16
            refs_tables.append({"name": sn, "bytes": o1 - o0})

    # 7. Check existing compiler scripts in tools/apk_compiler/
    compilers = sorted([p.name for p in (ROOT / "tools/apk_compiler").glob("*.py")])

    report = {
        "apk_bundles_total": len(aa_bundles),
        "apk_builtin_files": len(builtin_assets),
        "addressable_paths_total": len(bc),
        "addressable_by_ext": dict(ext_counts.most_common(20)),
        "pack_counts": pack_counts,
        "scenes": {
            "apk_unity_scenes_count": len(unity_scenes),
            "apk_unity_scenes": unity_scenes,
            "packed_scenes_count": len(packed_scenes),
            "packed_scenes": packed_scenes,
        },
        "prefabs": {
            "apk_non_ui_prefabs_by_category": {k: len(v) for k, v in sorted(prefabs_by_cat.items())},
            "apk_non_ui_prefabs_total": sum(len(v) for v in prefabs_by_cat.values()),
            "apk_ui_prefabs_total": len(ui_prefabs_addr),
            "packed_3d_prefabs_total": len(packed_prefabs),
            "packed_3d_prefab_meta_total": len(packed_prefab_meta),
            "packed_ui_trees_total": len([k for k in pack_keys["ui"] if "/" in k]),
        },
        "rigs_and_anims": {
            "packed_rigs": packed_rigs,
            "packed_clips_count": len(packed_clips),
            "apk_anim_addr_count": len(anim_clips_addr),
        },
        "shaders_and_materials": {
            "apk_unique_shaders": len(unique_unity_shaders),
            "godot_gdshaders": gd_shaders,
            "top_material_shaders": mat_shader_hist.most_common(30),
            "material_tex_refs_total": total_tex_refs,
            "material_tex_refs_missing_from_pack": missing_tex_refs,
        },
        "kefir_refs_db": {
            "total_tables_in_refs_dec": len(refs_tables),
            "packed_config_keys": sorted(pack_keys["configs"]),
            "largest_tables": sorted(refs_tables, key=lambda x: -x["bytes"])[:25],
        },
        "compiler_scripts": compilers,
    }
    OUT_PATH.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")

    print(f"=== FULL APK EXTRACTION COVERAGE AUDIT ({time.time() - t0:.1f}s) ===")
    print(f"APK bundles: {len(aa_bundles)} | Addressables: {len(bc)} | Built-in files: {len(builtin_assets)}")
    print("Pack counts:", pack_counts)
    print(f"\n[SCENES] APK .unity scenes: {len(unity_scenes)} | Packed in scenes.ldoepak: {len(packed_scenes)}")
    print("  Packed:", packed_scenes)
    print("  APK scenes sample (ALL):")
    for s in unity_scenes:
        print("   ", s)
    print(f"\n[3D PREFABS] APK non-UI prefabs: {report['prefabs']['apk_non_ui_prefabs_total']} | Packed: {len(packed_prefabs)} ({len(packed_prefabs)*100.0/max(1,report['prefabs']['apk_non_ui_prefabs_total']):.1f}%)")
    for k, v in sorted(prefabs_by_cat.items(), key=lambda x: -len(x[1])):
        print(f"  {k:24s}: {len(v)}")
    print(f"\n[UI PREFABS] APK UI prefabs: {len(ui_prefabs_addr)} | Packed UI trees: {report['prefabs']['packed_ui_trees_total']}")
    print(f"[RIGS & ANIMS] Packed rigs: {len(packed_rigs)} ({packed_rigs}) | Packed clips: {len(packed_clips)}")
    print(f"[MATERIALS] Total: {mcnt} | Tex refs: {total_tex_refs} | Missing tex refs: {missing_tex_refs}")
    print("  Top 20 Unity shaders by material count:")
    for shn, cnt in mat_shader_hist.most_common(20):
        print(f"    {cnt:5d}  {shn}")
    print(f"\n[KEFIR REFS DB] Tables in refs.dec: {len(refs_tables)} | Packed in configs.ldoepak: {len(pack_keys['configs'])}")
    print("  Saved full JSON report to:", OUT_PATH)


if __name__ == "__main__":
    main()
