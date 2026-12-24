"""Compiles the REAL Assets/Scenes/GlobalMap.unity (5629894bce37aef2955b694fc6deaa43.bundle)
into packs/scenes.ldoepak -> 'global_map', replacing the broken 9ba2da4d 171-prefab dump that
piled 240+ unpositioned seasonal/event meshes onto (0,0,0)!
"""
from __future__ import annotations

import json
import math
import struct
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

import numpy as np
import zstandard as zstd

warnings.filterwarnings("ignore")

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
DECOMPILE_DIR = ROOT / "decompile"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from monoscript_index import resolve_apk_path

GLOBAL_MAP_SCENE_BUNDLE = "5629894bce37aef2955b694fc6deaa43.bundle"


def _pptr_ref(sf: Any, p: Any) -> str:
    if p is None or int(getattr(p, "path_id", 0) or 0) == 0:
        return ""
    fid = int(getattr(p, "file_id", 0) or 0)
    pid = int(getattr(p, "path_id", 0) or 0)
    if fid == 0:
        return f"{sf.name}:{pid}"
    exts = getattr(sf, "externals", [])
    if 0 <= fid - 1 < len(exts):
        return f"{exts[fid - 1].path.split('/')[-1]}:{pid}"
    return ""


def _trs_mat(p: Any, q: Any, s: Any) -> np.ndarray:
    x, y, z, w = float(q.x), float(q.y), float(q.z), float(q.w)
    n = math.sqrt(x * x + y * y + z * z + w * w) or 1.0
    x, y, z, w = x / n, y / n, z / n, w / n
    sx, sy, sz = float(s.x), float(s.y), float(s.z)
    m = np.eye(4, dtype=np.float64)
    m[0, 0] = (1 - 2 * (y * y + z * z)) * sx
    m[0, 1] = 2 * (x * y - z * w) * sy
    m[0, 2] = 2 * (x * z + y * w) * sz
    m[1, 0] = 2 * (x * y + z * w) * sx
    m[1, 1] = (1 - 2 * (x * x + z * z)) * sy
    m[1, 2] = 2 * (y * z - x * w) * sz
    m[2, 0] = 2 * (x * z - y * w) * sx
    m[2, 1] = 2 * (y * z + x * w) * sy
    m[2, 2] = (1 - 2 * (x * x + y * y)) * sz
    m[0, 3], m[1, 3], m[2, 3] = float(p.x), float(p.y), float(p.z)
    return m


def _mat_to_godot_trs(u_mat: np.ndarray) -> tuple[list[float], list[float], list[float]]:
    S = np.diag([-1.0, 1.0, 1.0, 1.0])
    m = S @ u_mat @ S
    pos = [round(float(m[0, 3]), 4), round(float(m[1, 3]), 4), round(float(m[2, 3]), 4)]
    R = m[:3, :3].copy()
    sx = float(np.linalg.norm(R[:, 0])) or 1.0
    sy = float(np.linalg.norm(R[:, 1])) or 1.0
    sz = float(np.linalg.norm(R[:, 2])) or 1.0
    R[:, 0] /= sx
    R[:, 1] /= sy
    R[:, 2] /= sz
    if np.linalg.det(R) < 0:
        sx = -sx
        R[:, 0] = -R[:, 0]
    tr = R[0, 0] + R[1, 1] + R[2, 2]
    if tr > 0.0:
        s = math.sqrt(tr + 1.0) * 2.0
        qw = 0.25 * s
        qx = (R[2, 1] - R[1, 2]) / s
        qy = (R[0, 2] - R[2, 0]) / s
        qz = (R[1, 0] - R[0, 1]) / s
    elif R[0, 0] > R[1, 1] and R[0, 0] > R[2, 2]:
        s = math.sqrt(1.0 + R[0, 0] - R[1, 1] - R[2, 2]) * 2.0
        qw = (R[2, 1] - R[1, 2]) / s
        qx = 0.25 * s
        qy = (R[0, 1] + R[1, 0]) / s
        qz = (R[0, 2] + R[2, 0]) / s
    elif R[1, 1] > R[2, 2]:
        s = math.sqrt(1.0 + R[1, 1] - R[0, 0] - R[2, 2]) * 2.0
        qw = (R[0, 2] - R[2, 0]) / s
        qx = (R[0, 1] + R[1, 0]) / s
        qy = 0.25 * s
        qz = (R[1, 2] + R[2, 1]) / s
    else:
        s = math.sqrt(1.0 + R[2, 2] - R[0, 0] - R[1, 1]) * 2.0
        qw = (R[1, 0] - R[0, 1]) / s
        qx = (R[0, 2] + R[2, 0]) / s
        qy = (R[1, 2] + R[2, 1]) / s
        qz = 0.25 * s
    return pos, [round(qx, 5), round(qy, 5), round(qz, 5), round(qw, 5)], [round(sx, 4), round(sy, 4), round(sz, 4)]


def _read_pack_keys(pack_path: Path) -> set[str]:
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


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    apk_path = resolve_apk_path()
    mkeys = _read_pack_keys(PACKS_DIR / "meshes.ldoepak")
    matkeys = _read_pack_keys(PACKS_DIR / "materials.ldoepak")

    # Exact Unity GlobalMapLocations child name -> playable Godot location_id (1-to-1 LDoE 1.55.2!)
    LOC_NAME_MAP = {
        "MainBase": "home_base",
        "Trees_01_1": "pine_grove",
        "Trees_01_2": "pine_forest",
        "Trees_01_3": "factory",
        "Boss_12": "pine_wood",
        "Stones_01_5": "limestone_ridge",
        "Stones_01_6": "limestone_spires",
        "Stones_01_7": "limestone_cliffs",
        "Shelter_01_8": "bunker_alfa",
        "Shelter_01_60": "bunker_bravo",
        "Motel": "motel",
        "New_Gas_Station_01": "gas_station",
        "PoliceStation": "police_station",
        "Farm_01": "farm",
        "Port": "port",
        "Tower_1": "watchtower_north",
        "Tower_town": "watchtower_east",
        "Trees_02_14": "oak_woods",
        "Winter_Forest_normal": "winter_pine_forest",
        "GlobalMap_Sunk_Forest": "swamp_marsh",
        "GlobalMap_Wild_Mire": "swamp_mire",
        "Winter_Forest_Hard": "ash_grove",
        "GlobalMap_Quarry": "sand_quarry",
        "GlobalMap_DeadIsland": "dead_island",
        "NewBase": "settlement",
    }

    SKIP_NAMES = {
        "ZombieAttackPanel", "Tutorial", "Zone", "PaperRoot",
        "FishingPier", "Global_Map_Swamp_Decal",
        "GlobalMap_Winter_BikeEvent", "GlobalMap_Fall_BikeEvent", "GlobalMap_Summer_BikeEvent",
        "GlobalMap_Boss_Alligator", "GlobalMap_Frozen_Boss", "GlobalMap_BossIsland",
        "WastelandWall_lines_blocker", "OutlineBlocker",
    }

    idx_json = json.loads((PACKS_DIR / "index.json").read_text())
    spr_name_by_key: dict[str, str] = {}
    for sn, sv in idx_json.get("sprite_by_name", {}).items():
        if isinstance(sv, list):
            for k in sv:
                spr_name_by_key[k] = sn
        else:
            spr_name_by_key[sv] = sn

    with zipfile.ZipFile(apk_path, "r") as zf:
        env = UnityPy.load(zf.read(f"assets/aa/Android/{GLOBAL_MAP_SCENE_BUNDLE}"))
        gos = {o.path_id: o.read() for o in env.objects if o.type.name == "GameObject"}
        tfs = {o.path_id: o.read() for o in env.objects if o.type.name == "Transform"}
        mfs: dict[int, str] = {}
        mrs: dict[int, list[str]] = {}
        srs: dict[int, dict[str, Any]] = {}
        for o in env.objects:
            if o.type.name == "MeshFilter":
                d = o.read()
                mfs[d.m_GameObject.path_id] = _pptr_ref(o.assets_file, d.m_Mesh)
            elif o.type.name == "MeshRenderer":
                d = o.read()
                if getattr(d, "m_Enabled", True):
                    mrs[d.m_GameObject.path_id] = [_pptr_ref(o.assets_file, m) for m in d.m_Materials]
            elif o.type.name == "SpriteRenderer":
                d = o.read()
                sref = _pptr_ref(o.assets_file, d.m_Sprite)
                c = d.m_Color
                srs[d.m_GameObject.path_id] = {
                    "sprite": spr_name_by_key.get(sref, sref),
                    "color": [round(float(c.r), 3), round(float(c.g), 3), round(float(c.b), 3), round(float(c.a), 3)],
                }

        render_items: list[dict[str, Any]] = []
        locations: dict[str, Any] = {}

        def walk(pid: int, parent_m: np.ndarray, allow_tiers: bool, group_tag: str, cur_loc_id: str = "") -> None:
            t = tfs[pid]
            gpid = t.m_GameObject.path_id
            g = gos[gpid]
            nm = g.m_Name
            ln = nm.lower()
            act = getattr(g, "m_IsActive", True)
            if not act and not (allow_tiers and nm.endswith("_Points")):
                return
            if nm in SKIP_NAMES or "fogofwar" in ln or "outlineblocker" in ln:
                return

            cur_m = parent_m @ _trs_mat(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale)

            if ln == "marker":
                if cur_loc_id and cur_loc_id in locations:
                    mpos, _mq, _ms = _mat_to_godot_trs(cur_m)
                    sr = srs.get(gpid, {})
                    locations[cur_loc_id]["marker_pos"] = mpos
                    if sr:
                        locations[cur_loc_id]["marker_sprite"] = sr.get("sprite", "Map_Point")
                        locations[cur_loc_id]["marker_color"] = sr.get("color", [1.0, 1.0, 1.0, 1.0])
                return

            next_loc = cur_loc_id
            if allow_tiers and nm in LOC_NAME_MAP and LOC_NAME_MAP[nm] not in locations:
                gpos, _gq, _gs = _mat_to_godot_trs(cur_m)
                next_loc = LOC_NAME_MAP[nm]
                locations[next_loc] = {"pos": gpos, "unity_name": nm}

            if gpid in mfs and gpid in mrs:
                mref = mfs[gpid]
                if mref and not mref.startswith("unity default resources") and mref in mkeys:
                    mats = [m for m in mrs[gpid] if m in matkeys]
                    pos, quat, sc = _mat_to_godot_trs(cur_m)
                    render_items.append({
                        "name": nm,
                        "group": group_tag,
                        "mesh": mref,
                        "mats": mats if mats else mrs[gpid],
                        "pos": pos,
                        "quat": quat,
                        "scale": sc,
                    })

            for ch in t.m_Children:
                if ch.path_id in tfs:
                    walk(ch.path_id, cur_m, allow_tiers, group_tag, next_loc)

        for pid, t in tfs.items():
            if t.m_Father.path_id == 0:
                nm = gos[t.m_GameObject.path_id].m_Name
                if nm in ("GlobalMap", "GlobalMapLocations", "Road", "globalMapTown"):
                    walk(pid, np.eye(4, dtype=np.float64), nm == "GlobalMapLocations", nm)

    scene_obj = {
        "scene_id": "global_map",
        "source": "Assets/Scenes/GlobalMap.unity",
        "locations": locations,
        "render_items": render_items,
    }

    # Replace 'global_map' in packs/scenes.ldoepak cleanly preserving all other scenes & prefabs
    scn_path = PACKS_DIR / "scenes.ldoepak"
    data = scn_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
    entries: list[tuple[str, bytes, int]] = []
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        key = toc_raw[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        raw = data[off : off + csz]
        if flags == lpk.FLAG_ZSTD:
            raw = dctx.decompress(raw, max_output_size=rsz)
        entries.append((key, raw, kind))

    tmp_path = PACKS_DIR / "scenes.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    for k, raw, kind in entries:
        if k == "global_map":
            w.add("global_map", json.dumps(scene_obj, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        else:
            w.add(k, raw, kind, compress=True, dedup=True)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(scn_path)

    near0 = [r for r in render_items if abs(r["pos"][0]) < 3.0 and abs(r["pos"][2]) < 3.0]
    print(f"[GLOBAL MAP v3 DONE in {time.time() - t0:.1f}s] render_items={len(render_items)}, locations={len(locations)}, near0={len(near0)}, pack={st['pack_bytes']/1e6:.2f} MB")
    print("Near (0,0,0) items (should ONLY be terrain planes + MainBase!):")
    for r in near0:
        print(f"  {r['group']:18s} {r['name']:28s} pos={r['pos']}")
    print("Extracted locations:")
    for k, v in sorted(locations.items()):
        print(f"  {k:22s}: {v['pos']}")


if __name__ == "__main__":
    main()
