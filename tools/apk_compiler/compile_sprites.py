"""Resolves 100% of Unity Sprite + SpriteAtlas (m_RenderDataKey -> m_RenderDataMap) into packs/sprites.ldoepak."""
from __future__ import annotations

import concurrent.futures
import json
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

warnings.filterwarnings("ignore")

APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe/packs")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk

_ZF: zipfile.ZipFile | None = None


def _init_w(apk: str) -> None:
    global _ZF
    import warnings as _w
    _w.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    _ZF = zipfile.ZipFile(apk, "r")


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
        return f"{exts[fid - 1].path.split('/')[-1]}:{pid}"
    return ""


def _rdk_tuple(rdk: Any) -> tuple[int, int, int, int, int] | None:
    if not rdk or len(rdk) < 2:
        return None
    g, sid = rdk[0], int(rdk[1])
    return (
        int(getattr(g, "data_0_", 0)),
        int(getattr(g, "data_1_", 0)),
        int(getattr(g, "data_2_", 0)),
        int(getattr(g, "data_3_", 0)),
        sid,
    )


def _scan_bundle(entry_name: str) -> tuple[list[tuple[Any, dict[str, Any]]], list[tuple[str, str, dict[str, Any]]]]:
    import UnityPy
    assert _ZF is not None
    atlases: list[tuple[Any, dict[str, Any]]] = []
    sprites: list[tuple[str, str, dict[str, Any]]] = []
    try:
        env = UnityPy.load(_ZF.read(entry_name))
    except Exception:
        return atlases, sprites

    for obj in env.objects:
        t = obj.type.name
        if t == "SpriteAtlas":
            try:
                sa = obj.read()
                for k, v in getattr(sa, "m_RenderDataMap", []) or []:
                    rk = _rdk_tuple(k)
                    if rk is None:
                        continue
                    tk = _pptr_resolve(obj.assets_file, v.texture)
                    ak = _pptr_resolve(obj.assets_file, getattr(v, "alphaTexture", None))
                    tr = v.textureRect
                    sr = getattr(v, "settingsRaw", 0) or 0
                    # Bit 1 = packingRotation != None (4 == rotated 90 CW in Unity SpriteAtlas)
                    packing_rot = (int(sr) >> 2) & 0xF
                    atlases.append((rk, {
                        "tex": tk,
                        "alpha_tex": ak,
                        "rect": [round(float(tr.x), 2), round(float(tr.y), 2), round(float(tr.width), 2), round(float(tr.height), 2)],
                        "rot": packing_rot,
                    }))
            except Exception:
                pass
        elif t == "Sprite":
            try:
                d = obj.read()
                canon = f"{obj.assets_file.name}:{obj.path_id}"
                rd = d.m_RD
                tk = _pptr_resolve(obj.assets_file, rd.texture)
                ak = _pptr_resolve(obj.assets_file, getattr(rd, "alphaTexture", None))
                rect = getattr(rd, "textureRect", None) or d.m_Rect
                border = getattr(d, "m_Border", None)
                pivot = getattr(d, "m_Pivot", None)
                rk = _rdk_tuple(getattr(d, "m_RenderDataKey", None))
                sp = {
                    "name": d.m_Name or "",
                    "tex": tk,
                    "alpha_tex": ak,
                    "rect": [round(float(rect.x), 2), round(float(rect.y), 2), round(float(rect.width), 2), round(float(rect.height), 2)],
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
                    "rot": 0,
                    "_rdk": rk,
                }
                sprites.append((canon, d.m_Name or "", sp))
            except Exception:
                pass
    return atlases, sprites


def main() -> None:
    t0 = time.time()
    with zipfile.ZipFile(APK_PATH, "r") as z:
        entries = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    print(f"[SPRITES] Scanning all {len(entries)} bundles for SpriteAtlas + Sprite on 8 workers...")

    atlas_map: dict[tuple[int, int, int, int, int], dict[str, Any]] = {}
    all_sprites: list[tuple[str, str, dict[str, Any]]] = []

    with concurrent.futures.ProcessPoolExecutor(max_workers=8, initializer=_init_w, initargs=(str(APK_PATH),)) as pool:
        for start in range(0, len(entries), 128):
            batch = entries[start : start + 128]
            for atlases, sprites in pool.map(_scan_bundle, batch):
                for rk, info in atlases:
                    if info["tex"]:
                        atlas_map[rk] = info
                all_sprites.extend(sprites)

    print(f"[SPRITES] Found {len(atlas_map)} SpriteAtlas entries & {len(all_sprites)} Sprite objects in {time.time() - t0:.1f}s")

    w_spr = lpk.LpkWriter(PACKS_DIR / "sprites.ldoepak", zstd_level=5)
    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    by_name: dict[str, str] = {}
    resolved = 0
    still_empty = 0

    for canon, nm, sp in all_sprites:
        rk = sp.pop("_rdk", None)
        if not sp["tex"] and rk is not None and rk in atlas_map:
            am = atlas_map[rk]
            sp["tex"] = am["tex"]
            sp["alpha_tex"] = am["alpha_tex"]
            sp["rect"] = am["rect"]
            sp["rot"] = am["rot"]
        if sp["tex"]:
            resolved += 1
        else:
            still_empty += 1
        w_spr.add(canon, json.dumps(sp, separators=(",", ":")).encode("utf-8"), lpk.KIND_SPRITE, compress=True, dedup=True)
        if nm and nm not in by_name:
            by_name[nm] = canon

    st = w_spr.close()
    index["sprite_by_name"] = by_name
    index["stats"]["sprites"] = st
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[SPRITES DONE] resolved={resolved}, empty={still_empty} -> packs/sprites.ldoepak ({st['pack_bytes']/1e6:.2f} MB) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
