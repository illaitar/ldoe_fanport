"""Compiles full Unity .prefab hierarchies from the LDoE 1.55.2 APK into packs/scenes.ldoepak:
- Visual parts (Resource, Remains, decor) with exact Godot TRS transforms & semantic `role` tags
- `prefab_meta`: exact Unity Obstacle / Distance / ResourceChecker / Interact colliders,
  UseTransform offset, Prefab_Minimap_* icon tag, and verified Godot-space AABB bounds.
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


def _godot_trs_mat(pos: list[float], quat: list[float], sc: list[float]) -> np.ndarray:
    x, y, z, w = quat
    n = math.sqrt(x * x + y * y + z * z + w * w) or 1.0
    x, y, z, w = x / n, y / n, z / n, w / n
    sx, sy, sz = sc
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
    m[0, 3], m[1, 3], m[2, 3] = pos
    return m


def _read_mesh_aabbs(pack_path: Path) -> dict[str, tuple[list[float], list[float]]]:
    data = pack_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
    out: dict[str, tuple[list[float], list[float]]] = {}
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc, pos)
        pos += 2
        key = toc[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, _kind = struct.unpack_from("<QIIBB", toc, pos)
        pos += 18
        raw = data[off : off + csz]
        if flags == lpk.FLAG_ZSTD:
            raw = dctx.decompress(raw, max_output_size=rsz)
        if len(raw) >= 40 and raw[:4] == b"LMS1":
            mnx, mny, mnz, mxx, mxy, mxz = struct.unpack_from("<6f", raw, 16)
            out[key] = ([mnx, mny, mnz], [mxx, mxy, mxz])
    return out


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


def _compute_parts_bounds(
    parts: list[dict[str, Any]],
    mesh_aabbs: dict[str, tuple[list[float], list[float]]],
    mesh_by_name: dict[str, str],
) -> dict[str, list[float]]:
    mn = np.array([1e9, 1e9, 1e9], dtype=np.float64)
    mx = np.array([-1e9, -1e9, -1e9], dtype=np.float64)
    found = False
    for pt in parts:
        mk = str(pt.get("mesh", ""))
        if mk not in mesh_aabbs:
            mk = mesh_by_name.get(mk, "")
        if mk not in mesh_aabbs:
            continue
        bmin, bmax = mesh_aabbs[mk]
        M = _godot_trs_mat(pt.get("pos", [0, 0, 0]), pt.get("quat", [0, 0, 0, 1]), pt.get("scale", [1, 1, 1]))
        corners = np.array([
            [x, y, z, 1.0]
            for x in (bmin[0], bmax[0])
            for y in (bmin[1], bmax[1])
            for z in (bmin[2], bmax[2])
        ], dtype=np.float64)
        tc = (M @ corners.T).T[:, :3]
        mn = np.minimum(mn, tc.min(axis=0))
        mx = np.maximum(mx, tc.max(axis=0))
        found = True
    if not found:
        return {"min": [0.0, 0.0, 0.0], "max": [0.0, 0.0, 0.0]}
    return {
        "min": [round(float(v), 4) for v in mn],
        "max": [round(float(v), 4) for v in mx],
    }


def _compile_unity_prefab(
    env: Any,
    root_name: str,
    mesh_keys: set[str],
    mat_keys: set[str],
    skip_visual_substrs: tuple[str, ...] = ("minimap", "broken", "scheme", "collider", "obstacle", "checker", "trigger", "sfx", "shadow", "fracture"),
) -> tuple[list[dict[str, Any]], dict[str, Any]]:
    objs = {o.path_id: o for o in env.objects}
    gos = {o.path_id: o.read() for o in env.objects if o.type.name == "GameObject"}
    tfs = {o.path_id: o.read() for o in env.objects if o.type.name == "Transform"}

    root_pid = None
    for pid, t in tfs.items():
        if t.m_Father.path_id == 0 and gos[t.m_GameObject.path_id].m_Name == root_name:
            root_pid = pid
            break
    if root_pid is None:
        return [], {}

    parts: list[dict[str, Any]] = []
    meta: dict[str, Any] = {
        "source_prefab": root_name,
        "obstacle": None,
        "distance": None,
        "clearance": None,
        "interact_radius": 0.0,
        "interact_offset": [0.0, 0.0, 0.0],
        "minimap_icon": "",
    }
    S = np.diag([-1.0, 1.0, 1.0, 1.0])

    def _to_godot_pt(u_mat: np.ndarray, local_c: tuple[float, float, float]) -> list[float]:
        u_pt = u_mat @ np.array([local_c[0], local_c[1], local_c[2], 1.0], dtype=np.float64)
        g_pt = S @ u_pt
        return [round(float(g_pt[0]), 4), round(float(g_pt[1]), 4), round(float(g_pt[2]), 4)]

    def _to_godot_scale(u_mat: np.ndarray) -> tuple[float, float, float]:
        sx = float(np.linalg.norm(u_mat[:3, 0])) or 1.0
        sy = float(np.linalg.norm(u_mat[:3, 1])) or 1.0
        sz = float(np.linalg.norm(u_mat[:3, 2])) or 1.0
        return sx, sy, sz

    def walk(pid: int, parent_m: np.ndarray, is_root: bool = False, ancestor_skip_vis: bool = False) -> None:
        t = tfs[pid]
        go = gos[t.m_GameObject.path_id]
        nm = go.m_Name
        ln = nm.lower()
        active = getattr(go, "m_IsActive", True)
        if not is_root and not active:
            return

        loc = np.eye(4, dtype=np.float64) if is_root else _trs_mat(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale)
        cur_m = parent_m @ loc

        if "minimap" in ln and not meta["minimap_icon"]:
            meta["minimap_icon"] = nm
        if ln == "usetransform":
            meta["interact_offset"] = _to_godot_pt(cur_m, (0.0, 0.0, 0.0))

        # Inspect colliders across root, Obstacle, Distance, ResourceChecker
        sx, sy, sz = _to_godot_scale(cur_m)
        s_xz = max(sx, sz)
        mf_ref, mr_mats = "", []
        for c in go.m_Component:
            co = objs.get(c.component.path_id)
            if not co:
                continue
            tn = co.type.name
            if tn == "MeshFilter":
                mf_ref = _pptr_ref(co.assets_file, co.read().m_Mesh)
            elif tn == "MeshRenderer":
                mr_mats = [_pptr_ref(co.assets_file, m) for m in co.read().m_Materials]
            elif tn in ("BoxCollider", "CapsuleCollider", "SphereCollider"):
                cd = co.read()
                c_pos = _to_godot_pt(cur_m, (float(cd.m_Center.x), float(cd.m_Center.y), float(cd.m_Center.z)))
                is_trig = bool(getattr(cd, "m_IsTrigger", False))
                col_dict: dict[str, Any]
                if tn == "BoxCollider":
                    col_dict = {
                        "type": "box",
                        "center": c_pos,
                        "size": [
                            round(float(cd.m_Size.x) * sx, 4),
                            round(float(cd.m_Size.y) * sy, 4),
                            round(float(cd.m_Size.z) * sz, 4),
                        ],
                    }
                elif tn == "CapsuleCollider":
                    col_dict = {
                        "type": "capsule",
                        "center": c_pos,
                        "radius": round(float(cd.m_Radius) * s_xz, 4),
                        "height": round(float(cd.m_Height) * sy, 4),
                    }
                else:
                    col_dict = {
                        "type": "sphere",
                        "center": c_pos,
                        "radius": round(float(cd.m_Radius) * s_xz, 4),
                    }

                if is_root and is_trig and tn == "SphereCollider":
                    meta["interact_radius"] = col_dict["radius"]
                    if meta["interact_offset"] == [0.0, 0.0, 0.0]:
                        meta["interact_offset"] = c_pos
                elif ln == "obstacle" and not is_trig:
                    meta["obstacle"] = col_dict
                elif ln == "distance":
                    meta["distance"] = col_dict
                elif ln in ("resourcechecker", "selectorcollider"):
                    meta["clearance"] = col_dict

        skip_vis = ancestor_skip_vis or (not is_root and any(s in ln for s in skip_visual_substrs))
        if not skip_vis and mf_ref and not mf_ref.startswith("unity default resources") and mf_ref in mesh_keys:
            valid_mats = [m for m in mr_mats if m in mat_keys]
            pos, quat, sc = _mat_to_godot_trs(cur_m)
            role = "remains" if ln == "remains" else ("resource" if ln == "resource" else "decor")
            parts.append({
                "name": nm,
                "role": role,
                "mesh": mf_ref,
                "mats": valid_mats if len(valid_mats) == len(mr_mats) else mr_mats,
                "pos": pos,
                "quat": quat,
                "scale": sc,
            })

        for ch in t.m_Children:
            if ch.path_id in tfs:
                walk(ch.path_id, cur_m, False, skip_vis)

    walk(root_pid, np.eye(4, dtype=np.float64), True, False)

    # Compute placement footprint radius & size (matches LocationControllerGeneratorResources.CalculatePrefabColliderBounds)
    foot_w, foot_d = 0.8, 0.8
    src_col = meta["clearance"] or meta["distance"] or meta["obstacle"]
    if isinstance(src_col, dict):
        ct = src_col.get("type")
        if ct == "box":
            sz = src_col["size"]
            foot_w, foot_d = float(sz[0]), float(sz[2])
        elif ct in ("capsule", "sphere"):
            r = float(src_col["radius"])
            foot_w, foot_d = r * 2.0, r * 2.0
    meta["placement_size"] = [round(foot_w, 4), round(foot_d, 4)]
    meta["placement_radius"] = round(max(foot_w, foot_d) * 0.5, 4)

    return parts, meta


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    apk_path = resolve_apk_path()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))
    idx_json: dict[str, Any] = json.loads((PACKS_DIR / "index.json").read_text(encoding="utf-8"))
    mesh_by_name: dict[str, str] = idx_json.get("mesh_by_name", {})

    mesh_aabbs = _read_mesh_aabbs(PACKS_DIR / "meshes.ldoepak")
    mesh_keys = set(mesh_aabbs.keys())
    mat_keys = _read_pack_keys(PACKS_DIR / "materials.ldoepak")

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
    prefab_meta: dict[str, Any] = {}
    for k, raw, _kind in entries:
        if k == "prefabs":
            prefabs = json.loads(raw.decode("utf-8"))
        elif k == "prefab_meta":
            prefab_meta = json.loads(raw.decode("utf-8"))

    # Preserve legacy giant cliff mesh under limestone_cliff before replacing limestone_rock with real rock0.prefab!
    if "limestone_cliff" not in prefabs and "limestone_rock" in prefabs:
        old_lr = prefabs["limestone_rock"]
        if isinstance(old_lr, list) and any("Limestone_Heap_Big" in str(p.get("name", "")) for p in old_lr):
            prefabs["limestone_cliff"] = old_lr

    # 1. Full Unity Resource Prefabs (overwrite visual parts + write full collider/bounds meta)
    resource_specs: list[tuple[str, str, str]] = [
        ("pine_tree", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Trees/tree0.prefab", "tree0"),
        ("pine_tree_1", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Trees/tree1.prefab", "tree1"),
        ("pine_tree_3a", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Trees/tree3a.prefab", "tree3a"),
        ("maple_tree", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Trees/tree2.prefab", "tree2"),
        ("oak_tree", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Trees/tree_oak1.prefab", "tree_oak1"),
        ("limestone_rock", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Rocks/rock0.prefab", "rock0"),
        ("iron_ore", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Rocks/iron0.prefab", "iron0"),
        ("copper_ore", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Rocks/copper_ore.prefab", "copper_ore"),
        ("stone_pickup", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Basic/rock_item0.prefab", "rock_item0"),
        ("wood_pickup", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Basic/tree_item0.prefab", "tree_item0"),
        ("mushroom", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Basic/mushroom0.prefab", "mushroom0"),
        ("berry_bush", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Bushes/berries0.prefab", "berries0"),
        ("fiber_plant", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ResourcesPrefabs/Bushes/fiber0.prefab", "fiber0"),
    ]

    # 2. Metadata-only extraction for existing home/world prefabs (keeps custom split parts like home_bike_workbench intact)
    meta_specs: list[tuple[str, str, str]] = [
        ("old_pickup_car", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ChestsPrefabs/Pickup_Car.prefab", "Pickup_Car"),
        ("home_sofa", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Builder_Decor/Builder_Decor_Sofa.prefab", "Builder_Decor_Sofa"),
        ("home_dining_table", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Builder_Decor/Builder_Decor_Table.prefab", "Builder_Decor_Table"),
        ("home_bike_workbench", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_Bike.prefab", "Builder_Collection_Bike"),
        ("crate", "Assets/ContentAddressable/Locations/Prefabs/LocationScreen/Terrain/ChestsPrefabs/Chest_Medium.prefab", "Chest_Medium"),
        ("radio_station", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_Radio.prefab", "Builder_Collection_Radio"),
        ("atv_full", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_ATV.prefab", "Builder_Collection_ATV"),
        ("boat_full", "Assets/ContentAddressable/Content/Vehicles/Boat/Prefabs/Boat.prefab", "Boat"),
        ("dog_enclosure", "Assets/ContentAddressable/Locations/Prefabs/Builder_Home/Structures/Collection/Builder_Collection_Dog_Enclosure.prefab", "Builder_Collection_Dog_Enclosure"),
    ]

    # Group bundles for single-pass decompression
    bundle_jobs: dict[str, list[tuple[str, str, str, bool]]] = {}
    for pid, cpath, rname in resource_specs:
        if cpath in bc:
            bundle_jobs.setdefault(bc[cpath], []).append((pid, cpath, rname, True))
    for pid, cpath, rname in meta_specs:
        if cpath in bc:
            bundle_jobs.setdefault(bc[cpath], []).append((pid, cpath, rname, False))

    compiled_res: list[str] = []
    with zipfile.ZipFile(apk_path, "r") as zf:
        for bname, jobs in bundle_jobs.items():
            env = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            for pid, _cpath, rname, replace_parts in jobs:
                parts, meta = _compile_unity_prefab(env, rname, mesh_keys, mat_keys)
                if replace_parts and parts:
                    prefabs[pid] = parts
                    compiled_res.append(pid)
                    # Keep remains-only aliases up to date for backward compatibility
                    rem_parts = [p for p in parts if p.get("role") == "remains"]
                    if pid == "pine_tree" and rem_parts:
                        prefabs["pine_stump"] = rem_parts
                    elif pid == "berry_bush" and rem_parts:
                        prefabs["berry_bush_empty"] = rem_parts
                use_parts = prefabs.get(pid, parts)
                if isinstance(use_parts, list):
                    meta["bounds"] = _compute_parts_bounds(use_parts, mesh_aabbs, mesh_by_name)
                prefab_meta[pid] = meta

    # Also compute exact AABB bounds for every other prefab in scenes.ldoepak
    for pid, parts in prefabs.items():
        if pid not in prefab_meta and isinstance(parts, list):
            b = _compute_parts_bounds(parts, mesh_aabbs, mesh_by_name)
            w = max(0.4, b["max"][0] - b["min"][0])
            d = max(0.4, b["max"][2] - b["min"][2])
            prefab_meta[pid] = {
                "source_prefab": pid,
                "obstacle": None,
                "distance": None,
                "clearance": None,
                "interact_radius": 0.0,
                "interact_offset": [0.0, 0.0, 0.0],
                "minimap_icon": "",
                "placement_size": [round(w, 4), round(d, 4)],
                "placement_radius": round(max(w, d) * 0.5, 4),
                "bounds": b,
            }

    # Write updated scenes.ldoepak
    tmp_path = PACKS_DIR / "scenes.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    wrote_meta = False
    for k, raw, kind in entries:
        if k == "prefabs":
            w.add("prefabs", json.dumps(prefabs, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        elif k == "prefab_meta":
            w.add("prefab_meta", json.dumps(prefab_meta, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
            wrote_meta = True
        else:
            w.add(k, raw, kind, compress=True, dedup=True)
    if not wrote_meta:
        w.add("prefab_meta", json.dumps(prefab_meta, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(scn_path)

    print(f"[FULL PREFABS DONE in {time.time() - t0:.1f}s] prefabs={len(prefabs)}, meta={len(prefab_meta)}, compiled={len(compiled_res)}, pack={st['pack_bytes']/1e6:.2f} MB")
    print("\n=== RESOURCE & PROP AUDIT (Godot bounds + APK colliders) ===")
    floating = []
    for pid in [s[0] for s in resource_specs] + [s[0] for s in meta_specs]:
        m = prefab_meta.get(pid, {})
        b = m.get("bounds", {"min": [0, 0, 0], "max": [0, 0, 0]})
        obs = m.get("obstacle")
        obs_str = f"{obs['type']}(r={obs.get('radius', obs.get('size'))})" if obs else "none"
        pts = prefabs.get(pid, [])
        roles = [p.get("role", "?") for p in pts] if isinstance(pts, list) else []
        min_y = b["min"][1]
        if min_y > 0.05:
            floating.append((pid, min_y))
        print(f"  {pid:20s} parts={roles} min_y={min_y:+.3f} max_y={b['max'][1]:.2f} obs={obs_str} place={m.get('placement_size')} mm={m.get('minimap_icon')}")
    if floating:
        print("WARNING floating prefabs:", floating)
    else:
        print("OK: 0 floating prefabs (all min_y <= 0.05m)!")


if __name__ == "__main__":
    main()
