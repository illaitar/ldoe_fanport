"""Appends verified APK 3D prefabs (Battle.unity EnemyTarget/UseTarget, ATV, Boat, Dog Enclosure)
into packs/scenes.ldoepak -> prefabs cleanly without touching existing scenes.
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


def _extract_prefab_parts(
    env: Any,
    root_name: str,
    skip_substrs: tuple[str, ...] = ("minimap", "broken", "collider", "obstacle", "checker", "trigger", "sfx", "shadow"),
    include_inactive: bool = False,
) -> list[dict[str, Any]]:
    objs = {o.path_id: o for o in env.objects}
    gos = {o.path_id: o.read() for o in env.objects if o.type.name == "GameObject"}
    tfs = {o.path_id: o.read() for o in env.objects if o.type.name == "Transform"}

    root_pid = None
    for pid, t in tfs.items():
        if t.m_Father.path_id == 0 and gos[t.m_GameObject.path_id].m_Name == root_name:
            root_pid = pid
            break
    if root_pid is None:
        return []

    parts: list[dict[str, Any]] = []

    def walk(pid: int, parent_m: np.ndarray, is_root: bool = False) -> None:
        t = tfs[pid]
        go = gos[t.m_GameObject.path_id]
        nm = go.m_Name
        if not is_root and not include_inactive and not getattr(go, "m_IsActive", True):
            return
        if not is_root and any(s in nm.lower() for s in skip_substrs):
            return
        loc = np.eye(4, dtype=np.float64) if is_root else _trs_mat(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale)
        cur_m = parent_m @ loc

        mf_ref, mr_mats = "", []
        for c in go.m_Component:
            co = objs.get(c.component.path_id)
            if not co:
                continue
            if co.type.name == "MeshFilter":
                mf_ref = _pptr_ref(co.assets_file, co.read().m_Mesh)
            elif co.type.name == "MeshRenderer":
                mr_mats = [_pptr_ref(co.assets_file, m) for m in co.read().m_Materials]
        if mf_ref and not mf_ref.startswith("unity default resources"):
            pos, quat, sc = _mat_to_godot_trs(cur_m)
            parts.append({"name": nm, "mesh": mf_ref, "mats": mr_mats, "pos": pos, "quat": quat, "scale": sc})

        for ch in t.m_Children:
            if ch.path_id in tfs:
                walk(ch.path_id, cur_m, False)

    walk(root_pid, np.eye(4, dtype=np.float64), True)
    return parts


def main() -> None:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    apk_path = resolve_apk_path()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))

    # Read existing scenes.ldoepak
    scn_path = PACKS_DIR / "scenes.ldoepak"
    data = scn_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    entries: list[tuple[str, bytes, int]] = []
    pos = 0
    dctx = zstd.ZstdDecompressor()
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

    prefabs: dict[str, Any] = {}
    for k, raw, _kind in entries:
        if k == "prefabs":
            prefabs = json.loads(raw.decode("utf-8"))
            break

    added: dict[str, int] = {}
    with zipfile.ZipFile(apk_path, "r") as zf:
        # 1. Battle.unity EnemyTarget arrows + UseTarget material ref
        benv = UnityPy.load(zf.read(f"assets/aa/Android/{bc['Assets/Scenes/Battle.unity']}"))
        arrows = _extract_prefab_parts(benv, "EnemyTarget", skip_substrs=("circle",), include_inactive=True)
        if arrows:
            prefabs["enemy_target_arrows"] = arrows
            added["enemy_target_arrows"] = len(arrows)

        # 2. Boat, ATV, Dog Enclosure + Authentic 1-to-1 Home Base APK prefabs!
        prefab_specs = [
            ("boat_full", "Assets/ContentAddressable/Content/Vehicles/Boat/Prefabs/Boat.prefab", "Boat", ("minimap", "collider", "obstacle", "sfx")),
            ("atv_full", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_ATV.prefab", "Builder_Collection_ATV", ("minimap", "broken", "collider", "obstacle", "sfx")),
            ("dog_enclosure", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_Dog_Enclosure.prefab", "Builder_Collection_Dog_Enclosure", ("minimap", "broken", "collider", "obstacle", "sfx")),
            ("old_pickup_car", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ChestsPrefabs/Pickup_Car.prefab", "Pickup_Car", ("minimap", "broken", "collider", "obstacle", "checker", "sfx")),
            ("home_sofa", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Builder_Decor/Builder_Decor_Sofa.prefab", "Builder_Decor_Sofa", ("minimap", "broken", "collider", "obstacle", "sfx")),
            ("home_dining_table", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Builder_Decor/Builder_Decor_Table.prefab", "Builder_Decor_Table", ("minimap", "broken", "collider", "obstacle", "sfx")),
            ("home_floor_01", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Floor_01.prefab", "Home_Structures_Floor_01", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_floor_02", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Floor_02.prefab", "Home_Structures_Floor_02", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_floor_03", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Floor_03.prefab", "Home_Structures_Floor_03", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_floor_04", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Floor_04.prefab", "Home_Structures_Floor_04", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_wall_01", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_01.prefab", "Home_Structures_Wall_01", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_wall_02", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_02.prefab", "Home_Structures_Wall_02", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_wall_03", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_03.prefab", "Home_Structures_Wall_03", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_wall_04", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_04.prefab", "Home_Structures_Wall_04", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_window_01", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_Windows_01.prefab", "Home_Structures_Wall_Windows_01", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_window_02", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_Windows_02.prefab", "Home_Structures_Wall_Windows_02", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
            ("home_window_03", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_Windows_03.prefab", "Home_Structures_Wall_Windows_03", ("minimap", "broken", "scheme", "collider", "obstacle", "sfx")),
        ]
        for pid, cpath, rname, skips in prefab_specs:
            if cpath not in bc:
                continue
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bc[cpath]}"))
            pts = _extract_prefab_parts(env, rname, skip_substrs=skips, include_inactive=False)
            if pts:
                prefabs[pid] = pts
                added[pid] = len(pts)

        # 3. Broken walls (MeshBroken only) for authentic ruined starter house & concrete garage
        for lv in range(1, 5):
            cpath = f"Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_0{lv}.prefab"
            if cpath not in bc:
                continue
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bc[cpath]}"))
            pts = _extract_prefab_parts(env, f"Home_Structures_Wall_0{lv}", skip_substrs=("minimap", "scheme", "collider", "obstacle", "sfx"), include_inactive=False)
            bpts = [p for p in pts if p["name"] == "MeshBroken"]
            if bpts:
                prefabs[f"home_wall_0{lv}_broken"] = bpts
                added[f"home_wall_0{lv}_broken"] = len(bpts)

        # 4. Doorway frames & hinged Door leaves split cleanly for proximity swing animation
        for lv in (1, 2):
            cpath = f"Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Base/Home_Structures_Wall_Doorway_0{lv}.prefab"
            if cpath not in bc:
                continue
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bc[cpath]}"))
            pts = _extract_prefab_parts(env, f"Home_Structures_Wall_Doorway_0{lv}", skip_substrs=("minimap", "broken", "scheme", "collider", "obstacle", "sfx"), include_inactive=False)
            frame_pts = [p for p in pts if p["name"] == "Mesh"]
            door_pts = [dict(p, pos=[0.0, 0.0, 0.0]) for p in pts if p["name"] == "Door"]
            if frame_pts:
                prefabs[f"home_doorway_0{lv}"] = frame_pts
                added[f"home_doorway_0{lv}"] = len(frame_pts)
            if door_pts:
                prefabs[f"home_door_0{lv}"] = door_pts
                added[f"home_door_0{lv}"] = len(door_pts)

        # 5. Unbuilt Chopper Garage Workbench (Workbench submesh only, centered on 2x2 pad)
        bike_cp = "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_Bike.prefab"
        if bike_cp in bc:
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bc[bike_cp]}"))
            pts = _extract_prefab_parts(env, "Builder_Collection_Bike", skip_substrs=("minimap", "broken", "collider", "obstacle", "sfx"), include_inactive=False)
            wb_pts = [dict(p, pos=[0.0, 0.0, 0.0]) for p in pts if p["name"] == "Workbench"]
            if wb_pts:
                prefabs["home_bike_workbench"] = wb_pts
                added["home_bike_workbench"] = len(wb_pts)

    tmp_path = PACKS_DIR / "scenes.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    for k, raw, kind in entries:
        if k == "prefabs":
            w.add("prefabs", json.dumps(prefabs, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        else:
            w.add(k, raw, kind, compress=True, dedup=True)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(scn_path)

    print(f"[PREFABS v3 DONE in {time.time() - t0:.1f}s] total_prefabs={len(prefabs)}, added={added}, scenes.ldoepak={st['pack_bytes']/1e6:.2f} MB")


if __name__ == "__main__":
    main()
