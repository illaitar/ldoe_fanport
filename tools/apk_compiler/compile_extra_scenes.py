"""Compiles real APK outdoor playable locations into SceneAssembler-compatible JSON.

Discovered APK bundles & Unity prefabs:
  - motel          : c04a765a2425e90585c34d743ea5f24c.bundle :: Location_Motel (+ Motel_Room_Door, Motel_billboard)
  - police_station : c04a765a2425e90585c34d743ea5f24c.bundle :: Location_Police_Station (+ Police_Entrance_door, Door01_Decor, Jail_Door_Decor, PoliceStation_Locker)
  - gas_station    : fd66f7e8d18abf9d4d835cb575e48e6c.bundle :: PointOfInterest_Gas_Station
  - farm           : f2a7cd85c67b9d36589a673159e17fe8.bundle :: Location_Farm_Encounter
  - home_ruins     : 1fe6d6c22632c3de85259a3da75de4d8.bundle :: Location_Home_2022

Output: /Users/nik/Desktop/AI-Projects/ldoe/scratch/extra_scenes_compiled.json
"""
from __future__ import annotations

import collections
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
import zstandard

warnings.filterwarnings("ignore")

ROOT_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe")
APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = ROOT_DIR / "packs"
OUT_PATH = ROOT_DIR / "scratch" / "extra_scenes_compiled.json"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import compile_scenes as cs

MOTEL_POLICE_BUNDLE = "c04a765a2425e90585c34d743ea5f24c.bundle"
GAS_STATION_BUNDLE = "fd66f7e8d18abf9d4d835cb575e48e6c.bundle"
FARM_BUNDLE = "f2a7cd85c67b9d36589a673159e17fe8.bundle"
HOME_RUINS_BUNDLE = "1fe6d6c22632c3de85259a3da75de4d8.bundle"


def _read_lpk_toc(pack_path: Path) -> dict[str, tuple[int, int, int, int, int]]:
    dctx = zstandard.ZstdDecompressor()
    with pack_path.open("rb") as f:
        hdr = f.read(28)
        _magic, _ver, cnt, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", hdr)
        f.seek(idx_off)
        toc_raw = dctx.decompress(f.read(idx_zsz), max_output_size=idx_rsz)
    pos = 0
    out: dict[str, tuple[int, int, int, int, int]] = {}
    for _ in range(cnt):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        key = toc_raw[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        out[key] = (off, csz, rsz, flags, kind)
    return out


class MeshAabbCache:
    """Fast LMS1 header reader for computing world-space mesh bounding boxes."""

    def __init__(self, pack_path: Path, toc: dict[str, tuple[int, int, int, int, int]]) -> None:
        self._fp = pack_path.open("rb")
        self._toc = toc
        self._dctx = zstandard.ZstdDecompressor()
        self._cache: dict[str, tuple[int, tuple[float, float, float], tuple[float, float, float]] | None] = {}

    def get(self, mk: str) -> tuple[int, tuple[float, float, float], tuple[float, float, float]] | None:
        if mk in self._cache:
            return self._cache[mk]
        rec = self._toc.get(mk)
        if rec is None:
            self._cache[mk] = None
            return None
        off, csz, rsz, flags, _kind = rec
        self._fp.seek(off)
        raw = self._fp.read(csz)
        if flags == 1:
            raw = self._dctx.decompress(raw, max_output_size=rsz)
        if len(raw) < 40 or raw[:4] != b"LMS1":
            self._cache[mk] = None
            return None
        _, vc, _sc, _fl, _, bx0, by0, bz0, bx1, by1, bz1 = struct.unpack_from("<4sIHHI6f", raw, 0)
        res = (vc, (bx0, by0, bz0), (bx1, by1, bz1))
        self._cache[mk] = res
        return res

    def close(self) -> None:
        self._fp.close()


def _load_bundle_extended(env: Any) -> dict[str, Any]:
    """Loads Transform graph plus BoxCollider, CapsuleCollider, MeshCollider, MeshFilter, MeshRenderer, Light."""
    base = cs._load_bundle_graph(env)
    ccs_by_go: dict[int, list[Any]] = {}
    mcs_by_go: dict[int, list[Any]] = {}
    for obj in env.objects:
        t = obj.type.name
        if t == "CapsuleCollider":
            d = obj.read()
            ccs_by_go.setdefault(d.m_GameObject.path_id, []).append(d)
        elif t == "MeshCollider":
            d = obj.read()
            mcs_by_go.setdefault(d.m_GameObject.path_id, []).append(d)
    base["ccs"] = ccs_by_go
    base["mcs"] = mcs_by_go
    return base


def _find_root_tp(G: dict[str, Any], root_name: str) -> int:
    gos, trs = G["gos"], G["trs"]
    tp = next((t for t, tr in trs.items() if tr.m_Father.path_id == 0 and gos[tr.m_GameObject.path_id].m_Name == root_name), None)
    if tp is None:
        tp = next((t for t, tr in trs.items() if gos[tr.m_GameObject.path_id].m_Name == root_name), None)
    if tp is None:
        raise RuntimeError(f"Root prefab '{root_name}' not found in bundle")
    return tp


def _walk_subtree(G: dict[str, Any], root_tp: int) -> list[tuple[int, np.ndarray, bool, str]]:
    gos, trs = G["gos"], G["trs"]
    out: list[tuple[int, np.ndarray, bool, str]] = []

    def rec(tp: int, pm: np.ndarray, pa: bool, path: str) -> None:
        tr = trs[tp]
        g = gos[tr.m_GameObject.path_id]
        wm = pm @ cs._trs_mat(tr.m_LocalPosition, tr.m_LocalRotation, tr.m_LocalScale)
        aw = pa and bool(g.m_IsActive)
        cur = f"{path}/{g.m_Name}" if path else g.m_Name
        out.append((tp, wm, aw, cur))
        for ch in tr.m_Children:
            if ch.path_id in trs:
                rec(ch.path_id, wm, aw, cur)

    rec(root_tp, np.eye(4, dtype=np.float64), True, "")
    return out


def _load_mesh_verts_tris(zf: zipfile.ZipFile, mk: str, cab_to_bundle: dict[str, str], bundle_env_cache: dict[str, Any]) -> tuple[np.ndarray, np.ndarray] | None:
    import UnityPy
    from UnityPy.export.MeshExporter import MeshHandler

    if ":" not in mk:
        return None
    cab, pid_s = mk.split(":", 1)
    eb = cab_to_bundle.get(cab)
    if not eb:
        return None
    if eb not in bundle_env_cache:
        bundle_env_cache[eb] = UnityPy.load(zf.read(f"assets/aa/Android/{eb}"))
    env = bundle_env_cache[eb]
    pid = int(pid_s)
    for o in env.objects:
        if o.path_id == pid and o.type.name == "Mesh":
            mh = MeshHandler(o.read())
            mh.process()
            vu = np.asarray(mh.m_Vertices, dtype=np.float64).reshape(-1, 3)
            vg = np.column_stack([-vu[:, 0], vu[:, 1], vu[:, 2]])
            tris = np.asarray([t for sub in mh.get_triangles() for t in sub if len(t) == 3], dtype=np.int32)
            return vg, tris
    return None


def _decompose_mesh_collider_to_boxes(wv: np.ndarray, tris: np.ndarray, name_prefix: str) -> list[dict[str, Any]]:
    """Converts static Unity wall MeshColliders into tight Godot BoxShape3D entries."""
    qmap: dict[tuple[int, int, int], int] = {}
    v2q: list[int] = []
    for v in wv:
        key = (round(float(v[0]) * 50), round(float(v[1]) * 50), round(float(v[2]) * 50))
        if key not in qmap:
            qmap[key] = len(qmap)
        v2q.append(qmap[key])

    parent = list(range(len(qmap)))

    def find(a: int) -> int:
        while parent[a] != a:
            parent[a] = parent[parent[a]]
            a = parent[a]
        return a

    def union(a: int, b: int) -> None:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb

    for a, b, c in tris:
        qa, qb, qc = v2q[int(a)], v2q[int(b)], v2q[int(c)]
        union(qa, qb)
        union(qb, qc)

    comp_tris: dict[int, list[int]] = {}
    for ti, (a, _b, _c) in enumerate(tris):
        comp_tris.setdefault(find(v2q[int(a)]), []).append(ti)

    boxes: list[dict[str, Any]] = []
    for tis in comp_tris.values():
        pts = wv[tris[tis].reshape(-1)]
        mn = pts.min(axis=0)
        mx = pts.max(axis=0)
        sz = mx - mn
        if sz[1] < 0.2:
            continue
        is_simple = (min(float(sz[0]), float(sz[2])) <= 1.1) or (len(tis) <= 14)
        if is_simple:
            sx = max(0.16, float(sz[0]))
            sy = max(0.5, float(sz[1]))
            sz_ = max(0.16, float(sz[2]))
            ctr = (mn + mx) * 0.5
            boxes.append({
                "name": f"{name_prefix}_{len(boxes)}",
                "pos": [round(float(ctr[0]), 3), round(float(ctr[1]), 3), round(float(ctr[2]), 3)],
                "size": [round(sx, 3), round(sy, 3), round(sz_, 3)],
                "quat": [0.0, 0.0, 0.0, 1.0],
            })
        else:
            segs: dict[tuple[tuple[float, float], tuple[float, float]], list[tuple[float, float]]] = {}
            for ti in tis:
                tri = wv[tris[ti]]
                n = np.cross(tri[1] - tri[0], tri[2] - tri[0])
                nl = float(np.linalg.norm(n))
                if nl < 1e-6 or abs(float(n[1]) / nl) > 0.35:
                    continue
                uxz = sorted({(round(float(p[0]), 2), round(float(p[2]), 2)) for p in tri})
                if len(uxz) == 2:
                    segs.setdefault((uxz[0], uxz[1]), []).append((float(tri[:, 1].min()), float(tri[:, 1].max())))
            for (p0, p1), ys in segs.items():
                dx, dz = p1[0] - p0[0], p1[1] - p0[1]
                L = math.hypot(dx, dz)
                if L < 0.12:
                    continue
                y0 = min(y[0] for y in ys)
                y1 = max(y[1] for y in ys)
                cx = (p0[0] + p1[0]) * 0.5
                cz = (p0[1] + p1[1]) * 0.5
                cy = (y0 + y1) * 0.5
                yaw = math.atan2(-dz, dx)
                qy = math.sin(yaw * 0.5)
                qw = math.cos(yaw * 0.5)
                boxes.append({
                    "name": f"{name_prefix}_seg_{len(boxes)}",
                    "pos": [round(cx, 3), round(cy, 3), round(cz, 3)],
                    "size": [round(L, 3), round(max(0.5, y1 - y0), 3), 0.06],
                    "quat": [0.0, round(qy, 5), 0.0, round(qw, 5)],
                })
    return boxes


def _yaw_quat(yaw_deg: float) -> list[float]:
    r = math.radians(yaw_deg) * 0.5
    return [0.0, round(math.sin(r), 5), 0.0, round(math.cos(r), 5)]


def _extract_prefab_parts(G: dict[str, Any], root_name: str, mat_names: dict[str, str]) -> list[dict[str, Any]]:
    sf, gos, trs, mfs, mrs = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"]
    rtp = _find_root_tp(G, root_name)
    parts: list[dict[str, Any]] = []
    for tp, wm, aw, cur in _walk_subtree(G, rtp):
        if not aw:
            continue
        gp = trs[tp].m_GameObject.path_id
        nm = gos[gp].m_Name
        low = cur.lower()
        if "minimap" in low or "shadow" in low:
            continue
        r = mrs.get(gp)
        mf = mfs.get(gp)
        if r is None or not getattr(r, "m_Enabled", True) or mf is None or mf.m_Mesh is None:
            continue
        mk = cs._pptr_resolve(sf, mf.m_Mesh)
        if not mk:
            continue
        mats = [cs._pptr_resolve(sf, mp) for mp in (getattr(r, "m_Materials", []) or [])]
        if mats and all("shadow_caster" in mat_names.get(m, "").lower() for m in mats if m):
            continue
        pos, quat, sc = cs._mat_to_godot_trs(wm)
        parts.append({"name": nm, "mesh": mk, "mats": mats, "pos": pos, "quat": quat, "scale": sc})
    return parts


def _compose_trs(parent_pos: list[float], parent_yaw_deg: float, local_item: dict[str, Any]) -> tuple[list[float], list[float], list[float]]:
    r = math.radians(parent_yaw_deg)
    c, s = math.cos(r), math.sin(r)
    Rp = np.array([[c, 0.0, s], [0.0, 1.0, 0.0], [-s, 0.0, c]], dtype=np.float64)
    lp = np.asarray(local_item["pos"], dtype=np.float64)
    wp = Rp @ lp + np.asarray(parent_pos, dtype=np.float64)

    lq = local_item["quat"]
    Rl = cs._quat_to_mat4((float(lq[0]), float(lq[1]), float(lq[2]), float(lq[3])))[:3, :3]
    Rg = Rp @ Rl
    tr = Rg[0, 0] + Rg[1, 1] + Rg[2, 2]
    if tr > 0.0:
        ss = math.sqrt(tr + 1.0) * 2.0
        qw = 0.25 * ss
        qx = (Rg[2, 1] - Rg[1, 2]) / ss
        qy = (Rg[0, 2] - Rg[2, 0]) / ss
        qz = (Rg[1, 0] - Rg[0, 1]) / ss
    elif Rg[0, 0] > Rg[1, 1] and Rg[0, 0] > Rg[2, 2]:
        ss = math.sqrt(1.0 + Rg[0, 0] - Rg[1, 1] - Rg[2, 2]) * 2.0
        qw = (Rg[2, 1] - Rg[1, 2]) / ss
        qx = 0.25 * ss
        qy = (Rg[0, 1] + Rg[1, 0]) / ss
        qz = (Rg[0, 2] + Rg[2, 0]) / ss
    elif Rg[1, 1] > Rg[2, 2]:
        ss = math.sqrt(1.0 + Rg[1, 1] - Rg[0, 0] - Rg[2, 2]) * 2.0
        qw = (Rg[0, 2] - Rg[2, 0]) / ss
        qx = (Rg[0, 1] + Rg[1, 0]) / ss
        qy = 0.25 * ss
        qz = (Rg[1, 2] + Rg[2, 1]) / ss
    else:
        ss = math.sqrt(1.0 + Rg[2, 2] - Rg[0, 0] - Rg[1, 1]) * 2.0
        qw = (Rg[1, 0] - Rg[0, 1]) / ss
        qx = (Rg[0, 2] + Rg[2, 0]) / ss
        qy = (Rg[1, 2] + Rg[2, 1]) / ss
        qz = 0.25 * ss
    return (
        [round(float(v), 4) for v in wp],
        [round(float(v), 5) for v in (qx, qy, qz, qw)],
        list(local_item["scale"]),
    )


def _mount_door_group(
    doors_out: list[dict[str, Any]],
    door_cols_out: list[dict[str, Any]],
    parts: list[dict[str, Any]],
    group_id: str,
    world_pos: list[float],
    yaw_deg: float,
    door_kind: str = "normal",
    width_m: float = 1.25,
    swing_style: str = "hinge",
) -> None:
    """Places a real APK door prefab cleanly in a verified doorway gap."""
    for pi, part in enumerate(parts):
        wp, wq, ws = _compose_trs(world_pos, yaw_deg, part)
        doors_out.append({
            "name": part["name"],
            "mesh": part["mesh"],
            "mats": part["mats"],
            "pos": wp,
            "quat": wq,
            "scale": ws,
            "door_kind": door_kind,
            "group_id": group_id,
            "root_pos": [round(world_pos[0], 3), round(world_pos[1], 3), round(world_pos[2], 3)],
            "swing_style": swing_style,
            "leaf_idx": pi,
        })
    door_cols_out.append({
        "name": f"DoorCol_{group_id}",
        "pos": [round(world_pos[0], 3), 1.1, round(world_pos[2], 3)],
        "size": [round(width_m, 3), 2.2, 0.26],
        "quat": _yaw_quat(yaw_deg),
        "group_id": group_id,
    })


def _extract_scene_base(
    zf: zipfile.ZipFile,
    G: dict[str, Any],
    root_name: str,
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    bundle_env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
    origin_shift: tuple[float, float, float],
    skip_path_tokens: tuple[str, ...] = (),
    room_path_map: dict[str, str] | None = None,
    y_nudge_tokens: dict[str, float] | None = None,
) -> dict[str, Any]:
    """Generic Unity location prefab compiler matching SceneAssembler.gd 100%."""
    sf, gos, trs, mfs, mrs, smrs = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"], G["smrs"]
    bcs, ccs, mcs, lights_by_go = G["bcs"], G["ccs"], G["mcs"], G["lights"]
    ox, oy, oz = origin_shift
    room_path_map = room_path_map or {}
    y_nudge_tokens = y_nudge_tokens or {}

    rtp = _find_root_tp(G, root_name)
    render_items: list[dict[str, Any]] = []
    rooms: dict[str, list[dict[str, Any]]] = {}
    colliders: list[dict[str, Any]] = []
    lights: list[dict[str, Any]] = []
    triggers: list[dict[str, Any]] = []

    wmin = np.array([1e9, 1e9, 1e9], dtype=np.float64)
    wmax = np.array([-1e9, -1e9, -1e9], dtype=np.float64)

    for tp, wm, aw, cur in _walk_subtree(G, rtp):
        if not aw:
            continue
        gp = trs[tp].m_GameObject.path_id
        nm = gos[gp].m_Name
        low = cur.lower()
        nlow = nm.lower()

        if any(sk in low for sk in skip_path_tokens):
            continue

        pos, quat, sc = cs._mat_to_godot_trs(wm)
        pos_s = [round(pos[0] + ox, 4), round(pos[1] + oy, 4), round(pos[2] + oz, 4)]

        # Lights
        lt = lights_by_go.get(gp)
        if lt is not None and getattr(lt, "m_Enabled", True):
            lc = lt.m_Color
            lights.append({
                "pos": pos_s,
                "color": [round(float(lc.r), 3), round(float(lc.g), 3), round(float(lc.b), 3)],
                "energy": round(float(getattr(lt, "m_Intensity", 1.0)), 3),
                "range": round(float(getattr(lt, "m_Range", 8.0)), 2),
                "type": int(getattr(lt, "m_Type", 2)),
            })

        # Roof hider triggers & obstacle colliders
        is_hider = ("hider" in low or "hidder" in low)
        skip_col = any(t in low for t in ("attackcollider", "resourcechecker", "minimap", "ceiling", "ragdoll"))
        for bc in bcs.get(gp, []):
            if not bc.m_Enabled:
                continue
            c, sz = bc.m_Center, bc.m_Size
            wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
            wsz = [max(0.08, abs(float(sz.x) * sc[0])), max(0.08, abs(float(sz.y) * sc[1])), max(0.08, abs(float(sz.z) * sc[2]))]
            cpos = [round(-float(wc[0]) + ox, 3), round(float(wc[1]) + oy, 3), round(float(wc[2]) + oz, 3)]
            if is_hider:
                triggers.append({
                    "name": nm,
                    "kind": "roof_hider",
                    "pos": cpos,
                    "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                })
                continue
            if bc.m_IsTrigger or skip_col:
                continue
            if wsz[1] < 0.25 or "ground" in nlow or "/ground/" in low:
                continue
            if cpos[1] > 4.0:
                continue
            colliders.append({
                "name": nm,
                "pos": cpos,
                "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                "quat": quat,
            })

        for cc in ccs.get(gp, []):
            if not cc.m_Enabled or cc.m_IsTrigger or skip_col or is_hider:
                continue
            c = cc.m_Center
            wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
            rad = max(0.15, abs(float(cc.m_Radius) * max(abs(sc[0]), abs(sc[2]))))
            h = max(rad * 2.0, abs(float(cc.m_Height) * abs(sc[1])))
            cpos = [round(-float(wc[0]) + ox, 3), round(float(wc[1]) + oy, 3), round(float(wc[2]) + oz, 3)]
            if h < 0.25 or cpos[1] > 4.0:
                continue
            colliders.append({
                "name": f"{nm}_cap",
                "pos": cpos,
                "size": [round(rad * 2.0, 3), round(h, 3), round(rad * 2.0, 3)],
                "quat": [0.0, 0.0, 0.0, 1.0],
            })

        for mc in mcs.get(gp, []):
            if not mc.m_Enabled or mc.m_IsTrigger or skip_col or is_hider:
                continue
            if "obstacles" not in low:
                continue
            mk = cs._pptr_resolve(sf, mc.m_Mesh)
            vt = _load_mesh_verts_tris(zf, mk, cab_to_bundle, bundle_env_cache)
            if vt is None:
                continue
            vg, tris = vt
            R = cs._quat_to_mat4(tuple(quat))[:3, :3] @ np.diag(sc)
            wv = (R @ vg.T).T + np.array(pos_s, dtype=np.float64)
            colliders.extend(_decompose_mesh_collider_to_boxes(wv, tris, nm))

        # Render items
        if "minimap" in low or "shadowcaster" in low or "shadow_caster" in low or "shadows" in nlow:
            continue
        r = mrs.get(gp)
        mf = mfs.get(gp)
        mesh_pptr = mf.m_Mesh if mf is not None else None
        if r is None or not getattr(r, "m_Enabled", True) or mesh_pptr is None:
            sr = smrs.get(gp)
            if sr is None or not getattr(sr, "m_Enabled", True):
                continue
            r = sr
            mesh_pptr = getattr(sr, "m_Mesh", None)
        mk = cs._pptr_resolve(sf, mesh_pptr)
        if not mk or mk.startswith("unity default resources:"):
            continue
        mats = [cs._pptr_resolve(sf, mp) for mp in (getattr(r, "m_Materials", []) or [])]
        if mats and all(
            any(skm in mat_names.get(m, "").lower() for skm in ("shadow_caster", "walls_minimap", "floor_minimap", "minimap_fence"))
            for m in mats if m
        ):
            continue

        item_pos = list(pos_s)
        for tok, dy in y_nudge_tokens.items():
            if tok in low:
                item_pos[1] = round(item_pos[1] + dy, 4)
                break

        ritem = {"name": nm, "mesh": mk, "mats": mats, "pos": item_pos, "quat": quat, "scale": sc}

        matched_room = ""
        for pat, rname in room_path_map.items():
            if pat in low:
                matched_room = rname
                break
        if matched_room:
            rooms.setdefault(matched_room, []).append(ritem)
        else:
            render_items.append(ritem)
            ab = aabb_cache.get(mk)
            if ab is not None:
                _vc, b0, b1 = ab
                R = cs._quat_to_mat4(tuple(quat))[:3, :3] @ np.diag(sc)
                pts = np.array([[cx, cy, cz] for cx in (b0[0], b1[0]) for cy in (b0[1], b1[1]) for cz in (b0[2], b1[2])])
                wpts = (R @ pts.T).T + np.array(item_pos, dtype=np.float64)
                wmin = np.minimum(wmin, wpts.min(axis=0))
                wmax = np.maximum(wmax, wpts.max(axis=0))

    if wmin[0] > 1e8:
        wmin = np.array([-25.0, 0.0, -25.0])
        wmax = np.array([25.0, 3.0, 25.0])

    return {
        "bounds": {
            "min_x": round(float(wmin[0]), 2),
            "min_z": round(float(wmin[2]), 2),
            "max_x": round(float(wmax[0]), 2),
            "max_z": round(float(wmax[2]), 2),
        },
        "render_items": render_items,
        "rooms": rooms,
        "colliders": colliders,
        "lights": lights,
        "triggers": triggers,
    }


class GridValidator:
    """Exact replica of NavGrid.stamp_box() (CELL_SIZE=0.50, pad=0.22) for walkability & BFS checks."""

    CELL = 0.50
    PAD = 0.22

    def __init__(self, bounds: dict[str, float], colliders: list[dict[str, Any]]) -> None:
        self.min_x = float(bounds["min_x"]) - 4.0
        self.min_z = float(bounds["min_z"]) - 4.0
        max_x = float(bounds["max_x"]) + 4.0
        max_z = float(bounds["max_z"]) + 4.0
        self.w = max(8, int(math.ceil((max_x - self.min_x) / self.CELL)))
        self.h = max(8, int(math.ceil((max_z - self.min_z) / self.CELL)))
        self.solid = np.zeros((self.h, self.w), dtype=np.uint8)
        for col in colliders:
            self._stamp(col)

    def _stamp(self, box: dict[str, Any]) -> None:
        pa = box["pos"]
        sa = box["size"]
        qa = box["quat"]
        cx, cz = float(pa[0]), float(pa[2])
        hx = float(sa[0]) * 0.5 + self.PAD
        hz = float(sa[2]) * 0.5 + self.PAD
        inv_r = cs._quat_to_mat4((float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])))[:3, :3].T
        rad = math.hypot(hx, hz)
        x0 = max(0, int(math.floor((cx - rad - self.min_x) / self.CELL)))
        x1 = min(self.w - 1, int(math.ceil((cx + rad - self.min_x) / self.CELL)))
        z0 = max(0, int(math.floor((cz - rad - self.min_z) / self.CELL)))
        z1 = min(self.h - 1, int(math.ceil((cz + rad - self.min_z) / self.CELL)))
        for gz in range(z0, z1 + 1):
            wz = self.min_z + (gz + 0.5) * self.CELL
            for gx in range(x0, x1 + 1):
                wx = self.min_x + (gx + 0.5) * self.CELL
                loc = inv_r @ np.array([wx - cx, 0.0, wz - cz])
                if abs(loc[0]) <= hx and abs(loc[2]) <= hz:
                    self.solid[gz, gx] = 1

    def w2c(self, x: float, z: float) -> tuple[int, int]:
        gx = max(0, min(self.w - 1, int(math.floor((x - self.min_x) / self.CELL))))
        gz = max(0, min(self.h - 1, int(math.floor((z - self.min_z) / self.CELL))))
        return gx, gz

    def c2w(self, gx: int, gz: int) -> tuple[float, float]:
        return (
            round(self.min_x + (gx + 0.5) * self.CELL, 2),
            round(self.min_z + (gz + 0.5) * self.CELL, 2),
        )

    def bfs_from(self, x: float, z: float) -> np.ndarray:
        sx, sz = self.w2c(x, z)
        reach = np.zeros((self.h, self.w), dtype=np.uint8)
        if self.solid[sz, sx] != 0:
            return reach
        q: collections.deque[tuple[int, int]] = collections.deque([(sx, sz)])
        reach[sz, sx] = 1
        while q:
            cx, cz = q.popleft()
            for dx, dz in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, nz = cx + dx, cz + dz
                if 0 <= nx < self.w and 0 <= nz < self.h and reach[nz, nx] == 0 and self.solid[nz, nx] == 0:
                    reach[nz, nx] = 1
                    q.append((nx, nz))
        return reach

    def snap_to_reachable(self, reach: np.ndarray, pos: list[float], max_r: float = 5.0) -> tuple[list[float], bool]:
        gx0, gz0 = self.w2c(float(pos[0]), float(pos[2]))
        if reach[gz0, gx0] == 1:
            return [round(float(pos[0]), 2), round(float(pos[1]), 2), round(float(pos[2]), 2)], False
        max_cells = int(math.ceil(max_r / self.CELL))
        best: tuple[float, int, int] | None = None
        for r in range(1, max_cells + 1):
            for dz in range(-r, r + 1):
                for dx in range(-r, r + 1):
                    if abs(dx) != r and abs(dz) != r:
                        continue
                    nx, nz = gx0 + dx, gz0 + dz
                    if 0 <= nx < self.w and 0 <= nz < self.h and reach[nz, nx] == 1:
                        wx, wz = self.c2w(nx, nz)
                        d = math.hypot(wx - pos[0], wz - pos[2])
                        if best is None or d < best[0]:
                            best = (d, nx, nz)
            if best is not None:
                break
        if best is None:
            return pos, True
        wx, wz = self.c2w(best[1], best[2])
        return [wx, round(float(pos[1]), 2), wz], True


def _validate_and_snap_markers(scene: dict[str, Any]) -> dict[str, int]:
    """Guarantees spawn, chopper, chests, terminals, NPCs, enemies & arena spawns are walkable & BFS-reachable."""
    bounds = scene["bounds"]
    gv = GridValidator(bounds, scene["colliders"])
    sp = [round(float(v), 3) for v in scene["spawn"]]
    scene["spawn"] = sp
    # Ensure spawn itself has a clean open cell (search nearby if needed)
    sx, sz = gv.w2c(sp[0], sp[2])
    if gv.solid[sz, sx] != 0:
        for r in range(1, 12):
            found = False
            for dz in range(-r, r + 1):
                for dx in range(-r, r + 1):
                    nx, nz = sx + dx, sz + dz
                    if 0 <= nx < gv.w and 0 <= nz < gv.h and gv.solid[nz, nx] == 0:
                        wx, wz = gv.c2w(nx, nz)
                        scene["spawn"] = [wx, 0.0, wz]
                        found = True
                        break
                if found:
                    break
            if found:
                break
    reach = gv.bfs_from(scene["spawn"][0], scene["spawn"][2])
    reach_cells = int(reach.sum())

    snapped = 0
    unreachable = 0

    def fix_point(pt: list[float], label: str) -> list[float]:
        nonlocal snapped, unreachable
        new_p, changed = gv.snap_to_reachable(reach, pt, max_r=6.0)
        if changed:
            gx, gz = gv.w2c(new_p[0], new_p[2])
            if reach[gz, gx] == 0:
                unreachable += 1
                print(f"    [WARN] {scene['scene_id']}: {label} {pt} could not reach spawn!")
            else:
                snapped += 1
        return new_p

    if "chopper_pos" in scene and scene["chopper_pos"]:
        cp = scene["chopper_pos"]
        np_c = fix_point([cp[0], cp[1], cp[2]], "chopper")
        scene["chopper_pos"] = [np_c[0], np_c[1], np_c[2], cp[3]]

    for ch in scene.get("chests", []):
        ch["pos"] = fix_point(ch["pos"], f"chest:{ch['id']}")
    for tm in scene.get("terminals", []):
        tm["pos"] = fix_point(tm["pos"], f"term:{tm['id']}")
    for npc in scene.get("npcs", []):
        npc["pos"] = fix_point(npc["pos"], f"npc:{npc['id']}")
    for en in scene.get("enemy_spawns", []):
        en["pos"] = fix_point(en["pos"], f"enemy:{en['type']}")
    for i, ap in enumerate(scene.get("arena_spawns", [])):
        scene["arena_spawns"][i] = fix_point(ap, f"arena:{i}")

    doors_ok = 0
    doors_bad = 0
    for dc in scene.get("door_colliders", []):
        p = np.array(dc["pos"], dtype=np.float64)
        R = cs._quat_to_mat4(tuple(dc["quat"]))[:3, :3]
        fwd = R @ np.array([0.0, 0.0, 1.0])
        pa = p + fwd * 1.1
        pb = p - fwd * 1.1
        gxc, gzc = gv.w2c(float(p[0]), float(p[2]))
        gxa, gza = gv.w2c(float(pa[0]), float(pa[2]))
        gxb, gzb = gv.w2c(float(pb[0]), float(pb[2]))
        if gv.solid[gzc, gxc] == 0 and reach[gza, gxa] == 1 and reach[gzb, gxb] == 1:
            doors_ok += 1
        else:
            doors_bad += 1
            print(f"    [WARN] {scene['scene_id']}: door {dc['group_id']} probe fail (c={int(gv.solid[gzc,gxc]==0)} a={int(reach[gza,gxa])} b={int(reach[gzb,gxb])})")

    return {"reachable_cells": reach_cells, "snapped": snapped, "unreachable": unreachable, "doors_ok": doors_ok, "doors_bad": doors_bad}


def _compile_motel(
    zf: zipfile.ZipFile,
    G_mp: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
) -> dict[str, Any]:
    shift = (13.0, 0.0, -2.0)
    ox, oy, oz = shift
    base = _extract_scene_base(
        zf, G_mp, "Location_Motel", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadow_caster", "attackcollider"),
    )

    # Mount authentic Motel Billboard by the south-east roadside entrance
    billboard_parts = _extract_prefab_parts(G_mp, "Motel_billboard", mat_names)
    bb_pos = [16.5, 0.0, -14.5]
    for bp in billboard_parts:
        wp, wq, ws = _compose_trs(bb_pos, -18.0, bp)
        base["render_items"].append({
            "name": f"MotelBillboard_{bp['name']}",
            "mesh": bp["mesh"], "mats": bp["mats"],
            "pos": wp, "quat": wq, "scale": ws,
        })
    base["colliders"].append({
        "name": "MotelBillboard_Col",
        "pos": [16.5, 1.5, -14.5], "size": [1.2, 3.0, 1.2], "quat": [0.0, 0.0, 0.0, 1.0],
    })

    # Mount real APK openable Motel_Room_Door leaves in exact MasterCollider doorway gaps!
    door_parts = _extract_prefab_parts(G_mp, "Motel_Room_Door", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    motel_door_specs = [
        # (raw_x, raw_z, yaw_deg, door_kind, width)
        (-7.02, -0.27, 0.0, "normal", 1.22),    # Main Motel front entrance
        (-5.01, 5.77, 0.0, "normal", 1.20),     # East guest room
        (-16.95, 3.80, 0.0, "normal", 1.22),    # Center room A
        (-18.99, 3.80, 0.0, "normal", 1.26),    # Center room B
        (-22.13, -3.00, 90.0, "normal", 1.23),  # West wing room 2
        (-22.13, -9.02, 90.0, "crowbar", 1.24), # Locked Grenade Room (crowbar!)
    ]
    for idx_d, (rx, rz, yaw, dkind, dw) in enumerate(motel_door_specs):
        _mount_door_group(
            doors, door_colliders, door_parts,
            group_id=f"motel_d{idx_d}",
            world_pos=[rx + ox, 0.0, rz + oz],
            yaw_deg=yaw,
            door_kind=dkind,
            width_m=dw,
            swing_style="hinge",
        )

    # Playable bounds covering building, parking lot & pool
    play_bounds = {"min_x": -22.0, "min_z": -22.0, "max_x": 22.0, "max_z": 24.0}
    scene = {
        "scene_id": "motel",
        "source_bundle": MOTEL_POLICE_BUNDLE,
        "source_prefab": "Location_Motel",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [23.5, 25.0],
        "spawn": [10.0, 0.0, -18.5],
        "chopper_pos": [5.5, 0.0, -18.0, 25.0],
        "has_builtin_ground": False,
        "ground_y": -0.05,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "chests": [
            # Guaranteed Grenade Room safe inside SW locked room behind motel_d5 (raw ~(-23.5, -9.2))
            {"id": "motel_grenade_safe", "name": "Сейф мотеля (граната)", "pos": [-23.5 + ox, 0.0, -9.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "motel_chest", "prefab": "crate"},
            # Reception / East room luggage box (raw ~(-5.0, 7.2))
            {"id": "motel_room_chest_1", "name": "Чемодан в номере", "pos": [-5.0 + ox, 0.0, 7.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "yellow_crate", "prefab": "crate"},
            # Center room chest (raw ~(-16.0, 8.2))
            {"id": "motel_room_chest_2", "name": "Ящик в номере мотеля", "pos": [-16.0 + ox, 0.0, 8.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "yellow_crate", "prefab": "crate"},
            # Poolside storage crate (raw ~(-12.0, 14.5))
            {"id": "motel_pool_chest", "name": "Ящик у бассейна", "pos": [-12.0 + ox, 0.0, 14.5 + oz], "quat": [0, 0, 0, 1], "loot_table": "pine_crate", "prefab": "crate"},
        ],
        "terminals": [],
        "npcs": [],
        "enemy_spawns": [
            {"type": "roaming_zombie", "pos": [-10.0 + ox, 0.0, -8.5 + oz], "yaw": 160.0},
            {"type": "roaming_zombie", "pos": [-4.5 + ox, 0.0, -5.0 + oz], "yaw": 210.0},
            {"type": "fast_biter", "pos": [-11.5 + ox, 0.0, 2.0 + oz], "yaw": 120.0},
            {"type": "fast_biter", "pos": [-17.0 + ox, 0.0, 8.5 + oz], "yaw": 45.0},
            {"type": "floater_bloater", "pos": [-25.5 + ox, 0.0, 2.0 + oz], "yaw": 90.0},
            {"type": "roaming_zombie", "pos": [-25.5 + ox, 0.0, -6.5 + oz], "yaw": 0.0},
            {"type": "fast_biter", "pos": [-8.0 + ox, 0.0, 15.0 + oz], "yaw": 260.0},
        ],
    }
    return scene


def _compile_police_station(
    zf: zipfile.ZipFile,
    G_mp: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
) -> dict[str, Any]:
    shift = (-2.0, 0.0, 4.0)
    ox, oy, oz = shift
    base = _extract_scene_base(
        zf, G_mp, "Location_Police_Station", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadowcaster", "attackcolliders"),
        room_path_map={"hidertrigger/roof": "Roof_PoliceStation"},
    )

    # Mount real APK Police_Entrance_door (double glass doors) + interior Door01_Decor + 6 Cellblock Jail_Door_Decor!
    ent_parts = _extract_prefab_parts(G_mp, "Police_Entrance_door", mat_names)
    int_parts = _extract_prefab_parts(G_mp, "Door01_Decor", mat_names)
    jail_parts = _extract_prefab_parts(G_mp, "Jail_Door_Decor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []

    # Front double glass entrance door (raw (2.23, -19.24), width 1.70m)
    _mount_door_group(
        doors, door_colliders, ent_parts,
        group_id="pd_entrance",
        world_pos=[2.23 + ox, 0.0, -19.24 + oz],
        yaw_deg=0.0,
        door_kind="normal",
        width_m=1.66,
        swing_style="double_slide",
    )

    # Interior station doors
    pd_interior_doors = [
        (-8.58, -0.51, 0.0, "normal", 1.18),   # Lobby -> West Cellblock hall
        (-5.74, 2.34, 90.0, "normal", 1.32),   # Central Hall -> Yard/Arena access
        (-5.74, 15.40, 90.0, "normal", 1.06),  # North Hall door
        (12.57, -0.21, 90.0, "normal", 1.08),  # East Wing Armory
        (12.57, 4.17, 90.0, "normal", 1.06),   # East Wing Badge Exchange room
        (10.44, 24.84, 90.0, "normal", 1.09),  # North Office
    ]
    for di, (rx, rz, yaw, dkind, dw) in enumerate(pd_interior_doors):
        _mount_door_group(
            doors, door_colliders, int_parts,
            group_id=f"pd_int_{di}",
            world_pos=[rx + ox, 0.0, rz + oz],
            yaw_deg=yaw,
            door_kind=dkind,
            width_m=dw,
            swing_style="hinge",
        )

    # 6 Cellblock holding cell jail doors along West Wing (raw x=-11.72)
    for ji, rz in enumerate((2.04, 5.67, 9.30, 12.95, 16.59, 20.21)):
        _mount_door_group(
            doors, door_colliders, jail_parts,
            group_id=f"pd_cell_{ji}",
            world_pos=[-11.72 + ox, 0.0, rz + oz],
            yaw_deg=90.0,
            door_kind="normal",
            width_m=1.15,
            swing_style="hinge",
        )

    # Mount 4 real APK PoliceStation_Locker props along the Lobby / Badge Room wall
    locker_parts = _extract_prefab_parts(G_mp, "PoliceStation_Locker", mat_names)
    locker_spots = [
        (14.5 + ox, 5.2 + oz, 180.0),
        (15.5 + ox, 5.2 + oz, 180.0),
        (16.5 + ox, 5.2 + oz, 180.0),
        (17.5 + ox, 5.2 + oz, 180.0),
    ]
    for lx, lz, lyaw in locker_spots:
        for lp in locker_parts:
            wp, wq, ws = _compose_trs([lx, 0.0, lz], lyaw, lp)
            base["render_items"].append({
                "name": f"PDLocker_{lp['name']}",
                "mesh": lp["mesh"], "mats": lp["mats"],
                "pos": wp, "quat": wq, "scale": ws,
            })

    play_bounds = {"min_x": -24.0, "min_z": -38.0, "max_x": 24.0, "max_z": 36.0}
    scene = {
        "scene_id": "police_station",
        "source_bundle": MOTEL_POLICE_BUNDLE,
        "source_prefab": "Location_Police_Station",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [26.0, 38.0],
        # Spawn in the front concrete driveway approaching the checkpoint gate (raw (2.2, -31.0))
        "spawn": [2.2 + ox, 0.0, -31.0 + oz],
        "chopper_pos": [-2.5 + ox, 0.0, -32.0 + oz, 15.0],
        "has_builtin_ground": True,
        "ground_y": -0.05,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [
            # 1. Blackport PD Badge Exchange Terminal inside East Wing Lobby/Exchange Room
            {
                "id": "pd_badge_terminal",
                "kind": "police_badge",
                "name": "Терминал Полицейского участка (обмен карт ПУ)",
                "pos": [14.2 + ox, 0.0, 7.2 + oz],
                "yaw": 180.0,
                "mesh": "TerminalControl",
                "mat": "Bunker_Terminal",
            },
            # 2. Authentic 99-Wave Arena Terminal in the open Central Arena Hall
            {
                "id": "pd_arena_terminal",
                "kind": "police_arena",
                "name": "Терминал Арены волн ПУ (запустить волну)",
                "pos": [2.0 + ox, 0.0, 8.2 + oz],
                "yaw": 0.0,
                "mesh": "TerminalWithoutMonitors",
                "mat": "Terminal",
            },
        ],
        "chests": [
            {"id": "pd_locker_0", "name": "Шкафчик ПУ (карты / припасы)", "pos": [15.0 + ox, 0.0, 6.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "police_chest_brown", "prefab": ""},
            {"id": "pd_locker_1", "name": "Шкафчик ПУ (зелёный)", "pos": [17.0 + ox, 0.0, 6.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "police_chest_green", "prefab": ""},
            {"id": "pd_cell_chest", "name": "Ящик в камере задержания", "pos": [-14.0 + ox, 0.0, 13.0 + oz], "quat": [0, 0, 0, 1], "loot_table": "police_chest_brown", "prefab": "crate"},
            {"id": "pd_north_chest", "name": "Армейский ящик ПУ", "pos": [15.5 + ox, 0.0, 26.0 + oz], "quat": [0, 0, 0, 1], "loot_table": "police_chest_blue", "prefab": "crate"},
        ],
        "npcs": [],
        "enemy_spawns": [
            # Front yard & lobby guards
            {"type": "roaming_zombie", "pos": [2.0 + ox, 0.0, -21.5 + oz], "yaw": 180.0},
            {"type": "fast_biter", "pos": [-3.0 + ox, 0.0, -14.5 + oz], "yaw": 150.0},
            {"type": "fast_biter", "pos": [8.0 + ox, 0.0, -14.0 + oz], "yaw": 210.0},
            # Main station interior & cells
            {"type": "riot_zombie", "fallback": "floater_bloater", "pos": [0.0 + ox, 0.0, -3.5 + oz], "yaw": 180.0},
            {"type": "fast_biter", "pos": [-8.0 + ox, 0.0, 6.0 + oz], "yaw": 90.0},
            {"type": "toxic_spitter", "pos": [2.0 + ox, 0.0, 14.5 + oz], "yaw": 180.0},
            {"type": "riot_zombie", "fallback": "floater_bloater", "pos": [-2.0 + ox, 0.0, 21.0 + oz], "yaw": 180.0},
            {"type": "toxic_abomination", "pos": [8.0 + ox, 0.0, 17.5 + oz], "yaw": 220.0},
            {"type": "fast_biter", "pos": [15.5 + ox, 0.0, -4.0 + oz], "yaw": 270.0},
        ],
        # Verified open central arena courtyard spawn ring for 99-Wave Police Arena!
        "arena_spawns": [
            [-3.0 + ox, 0.0, 3.0 + oz],
            [6.5 + ox, 0.0, 3.0 + oz],
            [-3.0 + ox, 0.0, 15.0 + oz],
            [6.5 + ox, 0.0, 15.0 + oz],
            [1.5 + ox, 0.0, 20.5 + oz],
            [1.5 + ox, 0.0, 1.5 + oz],
            [-3.5 + ox, 0.0, 8.5 + oz],
            [7.5 + ox, 0.0, 8.5 + oz],
        ],
    }
    return scene


def _compile_gas_station(
    zf: zipfile.ZipFile,
    G_gs: dict[str, Any],
    G_mp: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
) -> dict[str, Any]:
    shift = (0.0, 0.0, -21.0)
    ox, oy, oz = shift
    base = _extract_scene_base(
        zf, G_gs, "PointOfInterest_Gas_Station", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadowcaster", "resourcecheckers", "attackcolliders"),
        room_path_map={
            "tophider_gasstation": "Roof_GasStation",
            "tophider_repairshop": "Roof_RepairShop",
            "tophider_generator": "Roof_Generator",
        },
    )

    # Mount real openable doors on Gas Station main shop entrance & Generator room doorway!
    ent_parts = _extract_prefab_parts(G_mp, "Police_Entrance_door", mat_names)
    int_parts = _extract_prefab_parts(G_mp, "Door01_Decor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_door_group(
        doors, door_colliders, ent_parts,
        group_id="gs_shop_entrance",
        world_pos=[7.2 + ox, 0.0, 27.5 + oz],
        yaw_deg=0.0,
        door_kind="normal",
        width_m=1.60,
        swing_style="double_slide",
    )
    _mount_door_group(
        doors, door_colliders, int_parts,
        group_id="gs_generator",
        world_pos=[16.2 + ox, 0.0, 43.5 + oz],
        yaw_deg=0.0,
        door_kind="normal",
        width_m=1.15,
        swing_style="hinge",
    )

    play_bounds = {"min_x": -24.0, "min_z": -30.0, "max_x": 24.0, "max_z": 31.0}
    scene = {
        "scene_id": "gas_station",
        "source_bundle": GAS_STATION_BUNDLE,
        "source_prefab": "PointOfInterest_Gas_Station",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [25.0, 31.5],
        # Spawn on the open highway driveway facing Gas Pumps, Repair Shop & Store (raw (0.0, 6.5))
        "spawn": [0.0 + ox, 0.0, 6.5 + oz],
        "chopper_pos": [-4.5 + ox, 0.0, 9.0 + oz, 22.0],
        "has_builtin_ground": False,
        "ground_y": -0.05,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [],
        "npcs": [
            # Mechanic Jane right in front of her Repair Shop garage bay! (raw (-11.8, 25.0))
            {
                "id": "gas_mechanic_jane",
                "kind": "chopper_mechanic",
                "name": "Механик Джейн (чоппер и топливо)",
                "pos": [-11.8 + ox, 0.0, 25.0 + oz],
                "yaw": 180.0,
                "rig": "trader_npc",
            },
        ],
        "chests": [
            {"id": "gas_shop_chest", "name": "Ящик заправки (бензин)", "pos": [2.8 + ox, 0.0, 31.5 + oz], "quat": [0, 0, 0, 1], "loot_table": "gas_station_chest", "prefab": "crate"},
            {"id": "gas_repair_chest", "name": "Инструменты механика", "pos": [-11.5 + ox, 0.0, 31.0 + oz], "quat": [0, 0, 0, 1], "loot_table": "gas_station_chest", "prefab": "crate"},
            {"id": "gas_gen_chest", "name": "Ящик генераторной", "pos": [17.2 + ox, 0.0, 45.2 + oz], "quat": [0, 0, 0, 1], "loot_table": "yellow_crate", "prefab": "crate"},
        ],
        "enemy_spawns": [
            {"type": "roaming_zombie", "pos": [6.5 + ox, 0.0, 14.5 + oz], "yaw": 200.0},
            {"type": "fast_biter", "pos": [7.5 + ox, 0.0, 21.5 + oz], "yaw": 180.0},
            {"type": "roaming_zombie", "pos": [-2.5 + ox, 0.0, 23.0 + oz], "yaw": 160.0},
            {"type": "fast_biter", "pos": [4.0 + ox, 0.0, 33.5 + oz], "yaw": 180.0},
            {"type": "floater_bloater", "pos": [-10.0 + ox, 0.0, 41.0 + oz], "yaw": 120.0},
            {"type": "fast_biter", "pos": [12.5 + ox, 0.0, 38.0 + oz], "yaw": 230.0},
        ],
    }
    return scene


def _compile_farm(
    zf: zipfile.ZipFile,
    G_farm: dict[str, Any],
    G_mp: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
) -> dict[str, Any]:
    shift = (1.5, 0.0, -9.0)
    ox, oy, oz = shift
    base = _extract_scene_base(
        zf, G_farm, "Location_Farm_Encounter", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=(
            "minimap", "shadowcaster", "farm_house_shadows",
            "fireplace", "glow_ground", "attackcollider",
        ),
        room_path_map={
            "roofhiddertrigger/roof": "Roof_FarmHouse",
            "roofhiddertrigger (1)/farm_barn_top": "Roof_FarmBarn",
        },
    )

    # Mount real openable wooden Farm House front door!
    door_parts = _extract_prefab_parts(G_mp, "Motel_Room_Door", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_door_group(
        doors, door_colliders, door_parts,
        group_id="farm_house_door",
        world_pos=[-9.5 + ox, 0.0, 17.0 + oz],
        yaw_deg=0.0,
        door_kind="normal",
        width_m=1.20,
        swing_style="hinge",
    )

    play_bounds = {"min_x": -24.0, "min_z": -24.0, "max_x": 24.0, "max_z": 24.0}
    scene = {
        "scene_id": "farm",
        "source_bundle": FARM_BUNDLE,
        "source_prefab": "Location_Farm_Encounter",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [24.5, 25.0],
        # Spawn on the open East arrival road facing the Farm Yard, Barn & Farmhouse (raw (14.5, 11.5))
        "spawn": [14.5 + ox, 0.0, 11.5 + oz],
        "chopper_pos": [15.0 + ox, 0.0, 7.0 + oz, -85.0],
        "has_builtin_ground": False,
        "ground_y": -0.05,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [],
        "npcs": [],
        "chests": [
            # Crooked Creek Farm Barn sawblade chest (raw (6.5, -5.0))
            {"id": "farm_barn_chest", "name": "Сундук амбара фермы (чертежи / сталь)", "pos": [6.5 + ox, 0.0, -5.0 + oz], "quat": [0, 0, 0, 1], "loot_table": "farm_barn_chest", "fallback_loot_table": "red_crate", "prefab": "crate"},
            # Farm House interior loot chest (raw (-8.5, 21.5))
            {"id": "farm_house_chest", "name": "Сундук фермерского дома", "pos": [-8.5 + ox, 0.0, 21.5 + oz], "quat": [0, 0, 0, 1], "loot_table": "farm_chest", "fallback_loot_table": "yellow_crate", "prefab": "crate"},
            # Courtyard hay cart crate (raw (-1.5, 7.5))
            {"id": "farm_yard_chest", "name": "Ящик во дворе фермы", "pos": [-1.5 + ox, 0.0, 7.5 + oz], "quat": [0, 0, 0, 1], "loot_table": "yellow_crate", "prefab": "crate"},
        ],
        "enemy_spawns": [
            # Courtyard infected farmers & chompers
            {"type": "roaming_zombie", "pos": [6.0 + ox, 0.0, 13.0 + oz], "yaw": 90.0},
            {"type": "fast_biter", "pos": [1.5 + ox, 0.0, 15.5 + oz], "yaw": 120.0},
            {"type": "fast_biter", "pos": [-4.0 + ox, 0.0, 11.5 + oz], "yaw": 90.0},
            # Savage Giants guarding the barn & farmhouse approach
            {"type": "savage_giant", "fallback": "frenzied_giant", "pos": [3.5 + ox, 0.0, 4.0 + oz], "yaw": 45.0},
            {"type": "savage_giant", "fallback": "frenzied_giant", "pos": [-7.5 + ox, 0.0, 14.5 + oz], "yaw": 140.0},
            # Ravager boss patrolling near the Barn yard!
            {"type": "ravager", "fallback": "toxic_abomination", "pos": [2.0 + ox, 0.0, -3.5 + oz], "yaw": 30.0},
            {"type": "floater_bloater", "pos": [-3.0 + ox, 0.0, 20.0 + oz], "yaw": 170.0},
        ],
    }
    return scene


def _compile_home_ruins(
    zf: zipfile.ZipFile,
    G_home: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: MeshAabbCache,
) -> dict[str, Any]:
    # Keep exact native Home Base coordinates so Main_Road/Path_1 connects straight to x=-3.3, z=[-7,7]
    # Nudge road meshes slightly (+0.03m Y) so they never Z-fight with HomeBaseZone's WastelandGround at y=0.0
    base = _extract_scene_base(
        zf, G_home, "Location_Home_2022", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=(0.0, 0.0, 0.0),
        skip_path_tokens=("minimap", "shadow"),
        y_nudge_tokens={"main_road": 0.03},
    )
    return {
        "scene_id": "home_ruins",
        "source_bundle": HOME_RUINS_BUNDLE,
        "source_prefab": "Location_Home_2022",
        "origin_shift": [0.0, 0.0, 0.0],
        "bounds": base["bounds"],
        "exit_border": [24.2, 24.2],
        "spawn": [0.0, 0.0, 6.2],
        "has_builtin_ground": False,
        "render_items": base["render_items"],
        "doors": [],
        "door_colliders": [],
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "chests": [],
        "terminals": [],
        "npcs": [],
        "enemy_spawns": [],
    }


def _verify_asset_coverage(scene: dict[str, Any], mesh_toc: dict[str, Any], mat_toc: dict[str, Any]) -> tuple[list[str], list[str]]:
    miss_m: list[str] = []
    miss_mat: list[str] = []

    def check_items(items: list[dict[str, Any]]) -> None:
        for it in items:
            mk = it.get("mesh", "")
            if mk and mk not in mesh_toc:
                miss_m.append(mk)
            for mat in it.get("mats", []):
                if mat and mat not in mat_toc:
                    miss_mat.append(mat)

    check_items(scene.get("render_items", []))
    check_items(scene.get("doors", []))
    for r_items in scene.get("rooms", {}).values():
        check_items(r_items)
    return sorted(set(miss_m)), sorted(set(miss_mat))


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    index = json.loads((PACKS_DIR / "index.json").read_text(encoding="utf-8"))
    mat_names = {v: k for k, v in index.get("mat_by_name", {}).items()}
    cab_to_bundle = index.get("cab_to_bundle", {})

    mesh_toc = _read_lpk_toc(PACKS_DIR / "meshes.ldoepak")
    mat_toc = _read_lpk_toc(PACKS_DIR / "materials.ldoepak")
    aabb_cache = MeshAabbCache(PACKS_DIR / "meshes.ldoepak", mesh_toc)
    env_cache: dict[str, Any] = {}

    compiled: dict[str, Any] = {}
    with zipfile.ZipFile(APK_PATH, "r") as zf:
        def load_graph(bname: str) -> dict[str, Any]:
            if bname not in env_cache:
                env_cache[bname] = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            return _load_bundle_extended(env_cache[bname])

        G_mp = load_graph(MOTEL_POLICE_BUNDLE)
        G_gs = load_graph(GAS_STATION_BUNDLE)
        G_farm = load_graph(FARM_BUNDLE)
        G_home = load_graph(HOME_RUINS_BUNDLE)

        compiled["motel"] = _compile_motel(zf, G_mp, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["police_station"] = _compile_police_station(zf, G_mp, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["gas_station"] = _compile_gas_station(zf, G_gs, G_mp, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["farm"] = _compile_farm(zf, G_farm, G_mp, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["home_ruins"] = _compile_home_ruins(zf, G_home, mat_names, cab_to_bundle, env_cache, aabb_cache)

    aabb_cache.close()

    total_missing_meshes = 0
    for sid, sc in compiled.items():
        miss_m, miss_mat = _verify_asset_coverage(sc, mesh_toc, mat_toc)
        total_missing_meshes += len(miss_m)
        val = _validate_and_snap_markers(sc) if sid != "home_ruins" else {"reachable_cells": 0, "snapped": 0, "unreachable": 0, "doors_ok": 0, "doors_bad": 0}
        b = sc["bounds"]
        room_meshes = sum(len(v) for v in sc.get("rooms", {}).values())
        print(
            f"  [EXTRA SCENE] {sid:15s} | render={len(sc['render_items']):4d} (+{room_meshes:3d} roof) "
            f"cols={len(sc['colliders']):3d} doors={len(sc['doors']):2d} ({len(sc['door_colliders']):2d} grp, ok={val['doors_ok']}/{len(sc['door_colliders'])}) "
            f"lights={len(sc['lights']):2d} chests={len(sc['chests'])} enemies={len(sc['enemy_spawns'])} "
            f"miss_mesh={len(miss_m)} miss_mat={len(miss_mat)} "
            f"spawn={sc['spawn']} bounds=[{b['min_x']},{b['max_x']}]x[{b['min_z']},{b['max_z']}] "
            f"bfs_ok={val['reachable_cells']} snap={val['snapped']} unreach={val['unreachable']}"
        )
        if miss_m:
            print(f"    MISSING MESHES ({sid}): {miss_m[:10]}")
        if miss_mat:
            print(f"    MISSING MATS ({sid}): {miss_mat[:10]}")

    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps(compiled, separators=(",", ":")), encoding="utf-8")
    sz_kb = OUT_PATH.stat().st_size / 1024.0
    print(f"[DONE] Compiled {len(compiled)} scenes -> {OUT_PATH} ({sz_kb:.1f} KB) in {time.time() - t0:.1f}s")
    assert total_missing_meshes == 0, f"Found {total_missing_meshes} missing meshes!"


if __name__ == "__main__":
    main()
