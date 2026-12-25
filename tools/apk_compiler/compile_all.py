"""Full 5,080-bundle LDOE APK -> Zero-Recompression LPK1 Binary Pack Compiler.

Streams every bundle in the APK across worker processes into deduplicated LPK1 archives:
  - packs/textures.ldoepak   (raw GPU ASTC_6x6 / ASTC_8x8 / ETC2 LTX1 blocks, zero recompression)
  - packs/sprites.ldoepak    (Sprite atlas UV rects, 9-slice borders, pivots)
  - packs/meshes.ldoepak     (binary LMS1 vertex/index/skinning buffers)
  - packs/materials.ldoepak  (resolved material textures, UV scale/offset, colors, alpha modes)
  - packs/ui.ldoepak         (1-to-1 Unity RectTransform + Image/Text/Button/Layout trees + fonts)
  - packs/audio.ldoepak      (FSB5 -> compact OGG Vorbis audio streams)
  - packs/configs.ldoepak    (all TextAssets + game balance/localization data)
  - packs/index.json         (master O(1) name -> canonical CAB:path_id index + stats)
"""
from __future__ import annotations

import argparse
import concurrent.futures
import json
import os
import subprocess
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

warnings.filterwarnings("ignore")

_REPO_APK = Path(__file__).resolve().parents[2] / "last-day-on-earth-survival-1.55.2-mod-menu-5play.apk"
APK_DEFAULT = _REPO_APK if _REPO_APK.exists() else Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
OUT_DEFAULT = Path(__file__).resolve().parents[2] / "packs"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from unity_mesh import encode_unity_mesh_lms1
from unity_tex import encode_unity_texture_ltx1
from unity_ui import extract_ui_trees_from_env

_WORKER_ZF: zipfile.ZipFile | None = None
_WORKER_APK: str = ""


def _init_worker(apk_path: str) -> None:
    global _WORKER_ZF, _WORKER_APK
    import warnings as _w
    _w.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    _WORKER_APK = apk_path
    _WORKER_ZF = zipfile.ZipFile(apk_path, "r")


def _pptr_resolve(sf: Any, pptr: Any) -> str:
    if pptr is None:
        return ""
    fid = int(getattr(pptr, "file_id", 0) or 0)
    pid = int(getattr(pptr, "path_id", 0) or 0)
    if pid == 0:
        return ""
    if fid == 0:
        return f"{sf.name}:{pid}"
    exts = getattr(sf, "externals", [])
    if fid - 1 < len(exts):
        ext_sf = exts[fid - 1].path.split("/")[-1]
        return f"{ext_sf}:{pid}"
    return ""


def _wav_to_ogg(wav_bytes: bytes) -> bytes | None:
    try:
        proc = subprocess.run(
            [
                "/opt/homebrew/bin/ffmpeg",
                "-hide_banner", "-loglevel", "error",
                "-f", "wav", "-i", "pipe:0",
                "-c:a", "libvorbis", "-q:a", "3",
                "-f", "ogg", "pipe:1",
            ],
            input=wav_bytes,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            timeout=20,
        )
        if proc.returncode == 0 and len(proc.stdout) > 32:
            return proc.stdout
    except Exception:
        pass
    return None


def _extract_material_keywords(d: Any) -> list[str]:
    raw_vkw = getattr(d, "m_ValidKeywords", None)
    raw_skw = getattr(d, "m_ShaderKeywords", None)
    kws: list[str] = []
    if isinstance(raw_vkw, (list, tuple)):
        kws.extend(str(k) for k in raw_vkw if k)
    if isinstance(raw_skw, str):
        kws.extend(k for k in raw_skw.split() if k)
    elif isinstance(raw_skw, (list, tuple)):
        kws.extend(str(k) for k in raw_skw if k)
    return list(dict.fromkeys(kws))


def _process_bundle(entry_name: str, skip_audio: bool = False, materials_only: bool = False) -> dict[str, Any]:
    import UnityPy

    assert _WORKER_ZF is not None
    bname = entry_name.split("/")[-1]
    res: dict[str, Any] = {
        "bundle": bname,
        "cabs": [],
        "textures": [],   # (canon_key, name, ltx1_bytes, meta)
        "sprites": [],    # (canon_key, name, sprite_json_bytes)
        "meshes": [],     # (canon_key, name, lms1_bytes, meta)
        "materials": [],  # (canon_key, name, mat_json_bytes)
        "ui": [],         # (ui_key, root_name, ui_json_bytes)
        "fonts": [],      # (canon_key, name, font_bytes)
        "audio": [],      # (canon_key, name, ogg_bytes)
        "configs": [],    # (canon_key, name, raw_bytes)
        "errors": 0,
    }
    try:
        raw = _WORKER_ZF.read(entry_name)
        env = UnityPy.load(raw)
    except Exception:
        res["errors"] += 1
        return res

    # Record CAB serialized file names in this bundle
    for sf in env.files.values():
        if hasattr(sf, "files"):
            for k in sf.files.keys():
                if k.startswith("CAB-") and not k.endswith((".resS", ".resource")):
                    res["cabs"].append(k)
        elif hasattr(sf, "name"):
            nm = sf.name
            if nm.startswith("CAB-"):
                res["cabs"].append(nm)

    has_rt = False
    pending_audio: list[tuple[str, str, bytes]] = []
    for obj in env.objects:
        t = obj.type.name
        sfn = obj.assets_file.name
        canon = f"{sfn}:{obj.path_id}"

        if materials_only and t != "Material":
            continue

        if t == "RectTransform":
            has_rt = True
            continue

        if t == "Texture2D":
            try:
                d = obj.read()
                enc = encode_unity_texture_ltx1(d)
                if enc is not None:
                    blob, meta = enc
                    res["textures"].append((canon, d.m_Name or "", blob, meta))
            except Exception:
                res["errors"] += 1

        elif t == "Sprite":
            try:
                d = obj.read()
                rd = d.m_RD
                tex_key = _pptr_resolve(obj.assets_file, rd.texture)
                alpha_key = _pptr_resolve(obj.assets_file, getattr(rd, "alphaTexture", None))
                rect = getattr(rd, "textureRect", None) or d.m_Rect
                border = getattr(d, "m_Border", None)
                pivot = getattr(d, "m_Pivot", None)
                sp_dict = {
                    "name": d.m_Name or "",
                    "tex": tex_key,
                    "alpha_tex": alpha_key,
                    "rect": [
                        round(float(rect.x), 2),
                        round(float(rect.y), 2),
                        round(float(rect.width), 2),
                        round(float(rect.height), 2),
                    ],
                    "border": [
                        round(float(border.x), 2) if border else 0.0,
                        round(float(border.y), 2) if border else 0.0,
                        round(float(border.z), 2) if border else 0.0,
                        round(float(border.w), 2) if border else 0.0,
                    ],
                    "pivot": [
                        round(float(pivot.x), 4) if pivot else 0.5,
                        round(float(pivot.y), 4) if pivot else 0.5,
                    ],
                    "ppu": round(float(getattr(d, "m_PixelsToUnits", 100.0) or 100.0), 2),
                }
                res["sprites"].append((canon, d.m_Name or "", json.dumps(sp_dict, separators=(",", ":")).encode("utf-8")))
            except Exception:
                res["errors"] += 1

        elif t == "Mesh":
            try:
                d = obj.read()
                enc = encode_unity_mesh_lms1(d)
                if enc is not None:
                    blob, meta = enc
                    res["meshes"].append((canon, d.m_Name or "", blob, meta))
            except Exception:
                res["errors"] += 1

        elif t == "Material":
            try:
                d = obj.read()
                tex_map: dict[str, Any] = {}
                for tname, tenv in d.m_SavedProperties.m_TexEnvs:
                    tk = _pptr_resolve(obj.assets_file, tenv.m_Texture)
                    if tk:
                        sc, off = tenv.m_Scale, tenv.m_Offset
                        tex_map[tname] = {
                            "tex": tk,
                            "scale": [round(float(sc.x), 4), round(float(sc.y), 4)],
                            "offset": [round(float(off.x), 4), round(float(off.y), 4)],
                        }
                cols: dict[str, list[float]] = {}
                for cname, cval in d.m_SavedProperties.m_Colors:
                    cols[cname] = [round(float(cval.r), 4), round(float(cval.g), 4), round(float(cval.b), 4), round(float(cval.a), 4)]
                floats: dict[str, float] = {}
                for fname, fval in d.m_SavedProperties.m_Floats:
                    floats[fname] = round(float(fval), 4)
                md = {
                    "name": d.m_Name or "",
                    "shader": _pptr_resolve(obj.assets_file, getattr(d, "m_Shader", None)),
                    "rq": int(getattr(d, "m_CustomRenderQueue", -1)),
                    "kw": _extract_material_keywords(d),
                    "texs": tex_map,
                    "colors": cols,
                    "floats": floats,
                }
                res["materials"].append((canon, d.m_Name or "", json.dumps(md, separators=(",", ":")).encode("utf-8")))
            except Exception:
                res["errors"] += 1

        elif t == "Font":
            try:
                d = obj.read()
                fdata = bytes(getattr(d, "m_FontData", b"") or b"")
                if len(fdata) > 100:
                    res["fonts"].append((canon, d.m_Name or "", fdata))
            except Exception:
                res["errors"] += 1

        elif t == "TextAsset":
            try:
                d = obj.read()
                sc = d.m_Script
                raw_t = sc.encode("utf-8", "ignore") if isinstance(sc, str) else bytes(sc)
                if raw_t:
                    res["configs"].append((canon, d.m_Name or "", raw_t))
            except Exception:
                res["errors"] += 1

        elif t == "AudioClip" and not skip_audio:
            try:
                d = obj.read()
                samples = d.samples
                if samples:
                    for sname, wav_bytes in samples.items():
                        pending_audio.append((canon, d.m_Name or sname, wav_bytes))
                        break
            except Exception:
                res["errors"] += 1

    if pending_audio:
        if len(pending_audio) >= 8:
            with concurrent.futures.ThreadPoolExecutor(max_workers=8) as tp:
                fmap = [(canon, nm, tp.submit(_wav_to_ogg, wb)) for canon, nm, wb in pending_audio]
                for canon, nm, fut in fmap:
                    ogg = fut.result()
                    if ogg is not None:
                        res["audio"].append((canon, nm, ogg))
        else:
            for canon, nm, wb in pending_audio:
                ogg = _wav_to_ogg(wb)
                if ogg is not None:
                    res["audio"].append((canon, nm, ogg))

    if has_rt:
        try:
            trees = extract_ui_trees_from_env(env, bname, {})
            for ui_key, tree in trees:
                res["ui"].append((ui_key, tree["name"], json.dumps(tree, separators=(",", ":")).encode("utf-8")))
        except Exception:
            res["errors"] += 1

    return res


def compile_apk(apk_path: Path, out_dir: Path, workers: int = 8, limit: int = 0, skip_audio: bool = False) -> None:
    t0 = time.time()
    out_dir.mkdir(parents=True, exist_ok=True)

    with zipfile.ZipFile(apk_path, "r") as z:
        bundle_entries = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    if limit > 0:
        bundle_entries = bundle_entries[:limit]
    total = len(bundle_entries)
    print(f"[COMPILE] Starting full APK compile: {total} bundles using {workers} workers -> {out_dir}")

    w_tex = lpk.LpkWriter(out_dir / "textures.ldoepak", zstd_level=4)
    w_spr = lpk.LpkWriter(out_dir / "sprites.ldoepak", zstd_level=5)
    w_mesh = lpk.LpkWriter(out_dir / "meshes.ldoepak", zstd_level=5)
    w_mat = lpk.LpkWriter(out_dir / "materials.ldoepak", zstd_level=5)
    w_ui = lpk.LpkWriter(out_dir / "ui.ldoepak", zstd_level=6)
    w_aud = lpk.LpkWriter(out_dir / "audio.ldoepak", zstd_level=3)
    w_cfg = lpk.LpkWriter(out_dir / "configs.ldoepak", zstd_level=6)

    index: dict[str, Any] = {
        "cab_to_bundle": {},
        "tex_by_name": {},
        "sprite_by_name": {},
        "mesh_by_name": {},
        "mat_by_name": {},
        "ui_by_name": {},
        "font_by_name": {},
        "audio_by_name": {},
        "config_by_name": {},
        "tex_stats": {"passthrough": 0, "decoded": 0},
        "errors": 0,
    }

    batch_size = 64
    done = 0
    with concurrent.futures.ProcessPoolExecutor(max_workers=workers, initializer=_init_worker, initargs=(str(apk_path),)) as pool:
        for start in range(0, total, batch_size):
            batch = bundle_entries[start : start + batch_size]
            futs = [pool.submit(_process_bundle, e, skip_audio) for e in batch]
            for fut in concurrent.futures.as_completed(futs):
                r = fut.result()
                done += 1
                bname = r["bundle"]
                index["errors"] += r["errors"]
                for cab in r["cabs"]:
                    index["cab_to_bundle"][cab] = bname
                for canon, nm, blob, meta in r["textures"]:
                    w_tex.add(canon, blob, lpk.KIND_TEX, compress=True, dedup=True)
                    if nm and nm not in index["tex_by_name"]:
                        index["tex_by_name"][nm] = canon
                    if meta.get("passthrough"):
                        index["tex_stats"]["passthrough"] += 1
                    else:
                        index["tex_stats"]["decoded"] += 1
                for canon, nm, blob in r["sprites"]:
                    w_spr.add(canon, blob, lpk.KIND_SPRITE, compress=True, dedup=True)
                    if nm and nm not in index["sprite_by_name"]:
                        index["sprite_by_name"][nm] = canon
                for canon, nm, blob, _meta in r["meshes"]:
                    w_mesh.add(canon, blob, lpk.KIND_MESH, compress=True, dedup=True)
                    if nm and nm not in index["mesh_by_name"]:
                        index["mesh_by_name"][nm] = canon
                for canon, nm, blob in r["materials"]:
                    w_mat.add(canon, blob, lpk.KIND_MATERIAL, compress=True, dedup=True)
                    if nm and nm not in index["mat_by_name"]:
                        index["mat_by_name"][nm] = canon
                for ui_key, root_nm, blob in r["ui"]:
                    w_ui.add(ui_key, blob, lpk.KIND_UI_JSON, compress=True, dedup=True)
                    index["ui_by_name"].setdefault(root_nm, []).append(ui_key)
                for canon, nm, blob in r["fonts"]:
                    w_ui.add("font/" + canon, blob, lpk.KIND_FONT, compress=True, dedup=True)
                    if nm and nm not in index["font_by_name"]:
                        index["font_by_name"][nm] = "font/" + canon
                for canon, nm, blob in r["audio"]:
                    # OGG is already compressed; store raw so decompression cost is zero
                    w_aud.add(canon, blob, lpk.KIND_AUDIO_OGG, compress=False, dedup=True)
                    if nm and nm not in index["audio_by_name"]:
                        index["audio_by_name"][nm] = canon
                for canon, nm, blob in r["configs"]:
                    w_cfg.add(canon, blob, lpk.KIND_CONFIG_JSON, compress=True, dedup=True)
                    if nm and nm not in index["config_by_name"]:
                        index["config_by_name"][nm] = canon

            if done % 256 == 0 or done == total:
                elapsed = time.time() - t0
                rate = done / max(elapsed, 0.01)
                eta = (total - done) / max(rate, 0.01)
                print(
                    f"  [{done:4d}/{total}] {elapsed:5.1f}s (ETA {eta:4.0f}s) | "
                    f"tex={len(w_tex._entries)} spr={len(w_spr._entries)} mesh={len(w_mesh._entries)} "
                    f"mat={len(w_mat._entries)} ui={len(w_ui._entries)} aud={len(w_aud._entries)} cfg={len(w_cfg._entries)}",
                    flush=True,
                )

    stats = {
        "textures": w_tex.close(),
        "sprites": w_spr.close(),
        "meshes": w_mesh.close(),
        "materials": w_mat.close(),
        "ui": w_ui.close(),
        "audio": w_aud.close(),
        "configs": w_cfg.close(),
    }
    index["stats"] = stats
    (out_dir / "index.json").write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")

    total_mb = sum(s["pack_bytes"] for s in stats.values()) / 1e6
    raw_mb = sum(s["raw_bytes"] for s in stats.values()) / 1e6
    print(f"\n[DONE] Compiled {total} bundles in {time.time() - t0:.1f}s:")
    for pname, st in stats.items():
        print(
            f"  {pname:12s}: {st['entries']:6d} entries ({st['unique_blobs']:6d} unique, dedup={st['dedup_hits']:5d}) | "
            f"raw={st['raw_bytes']/1e6:6.1f} MB -> pack={st['pack_bytes']/1e6:6.1f} MB"
        )
    print(f"  TOTAL       : raw={raw_mb:.1f} MB -> packs={total_mb:.1f} MB | passthrough_tex={index['tex_stats']} | errors={index['errors']}")


def compile_materials_only(apk_path: Path, out_dir: Path, workers: int = 8, limit: int = 0) -> None:
    from collections import Counter

    t0 = time.time()
    out_dir.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(apk_path, "r") as z:
        bundle_entries = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    if limit > 0:
        bundle_entries = bundle_entries[:limit]
    total = len(bundle_entries)
    print(f"[MAT-ONLY] Repacking materials with Unity 6 m_ValidKeywords across {total} bundles ({workers} workers)...")

    tmp_mat = out_dir / "materials.ldoepak.new"
    w_mat = lpk.LpkWriter(tmp_mat, zstd_level=5)
    mat_by_name: dict[str, str] = {}
    kw_hist: Counter[str] = Counter()
    mats_with_kw = 0
    errors = 0
    done = 0
    batch_size = 128

    with concurrent.futures.ProcessPoolExecutor(max_workers=workers, initializer=_init_worker, initargs=(str(apk_path),)) as pool:
        for start in range(0, total, batch_size):
            batch = bundle_entries[start : start + batch_size]
            futs = [pool.submit(_process_bundle, e, True, True) for e in batch]
            for fut in concurrent.futures.as_completed(futs):
                r = fut.result()
                done += 1
                errors += r["errors"]
                for canon, nm, blob in r["materials"]:
                    w_mat.add(canon, blob, lpk.KIND_MATERIAL, compress=True, dedup=True)
                    if nm and nm not in mat_by_name:
                        mat_by_name[nm] = canon
                    md = json.loads(blob)
                    kws = md.get("kw") or []
                    if kws:
                        mats_with_kw += 1
                        for k in kws:
                            kw_hist[k] += 1
            if done % 1024 == 0 or done == total:
                print(f"  [{done:4d}/{total}] {time.time() - t0:5.1f}s | mats={len(w_mat._entries)} with_kw={mats_with_kw}", flush=True)

    st = w_mat.close()
    lpk.verify_lpk(tmp_mat)
    tmp_mat.replace(out_dir / "materials.ldoepak")

    idx_path = out_dir / "index.json"
    if idx_path.exists():
        idx = json.loads(idx_path.read_text(encoding="utf-8"))
        idx["mat_by_name"] = mat_by_name
        idx.setdefault("stats", {})["materials"] = st
        idx_path.write_text(json.dumps(idx, separators=(",", ":")), encoding="utf-8")

    print(f"[MAT-ONLY DONE in {time.time() - t0:.1f}s] entries={st['entries']} unique={st['unique_blobs']} with_kw={mats_with_kw} errors={errors} size={st['pack_bytes']/1e6:.2f} MB")
    print("  Top 40 keywords:", kw_hist.most_common(40))


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--apk", type=Path, default=APK_DEFAULT)
    ap.add_argument("--out", type=Path, default=OUT_DEFAULT)
    ap.add_argument("--workers", type=int, default=min(8, os.cpu_count() or 4))
    ap.add_argument("--limit", type=int, default=0)
    ap.add_argument("--skip-audio", action="store_true")
    ap.add_argument("--materials-only", action="store_true")
    args = ap.parse_args()
    if args.materials_only:
        compile_materials_only(args.apk, args.out, workers=args.workers, limit=args.limit)
    else:
        compile_apk(args.apk, args.out, workers=args.workers, limit=args.limit, skip_audio=args.skip_audio)


if __name__ == "__main__":
    main()
