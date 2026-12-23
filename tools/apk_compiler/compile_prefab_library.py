"""Compiles ALL non-UI 3D Unity .prefab assets across the entire LDoE 1.55.2 APK (~5,523 prefabs)
into an O(1)-indexed lazy-loaded packs/prefabs.ldoepak archive!

For EVERY prefab, preserves 1-to-1 Unity fidelity:
  - Visual hierarchy (`parts`: name, role=resource|remains|broken|decor|mesh, active, mesh, mats, Godot pos/quat/scale)
  - Exact Unity colliders (`obstacle`, `distance`, `clearance`, `interact_radius`, `interact_offset`, `placement_size`)
  - Exact minimap icon tag (`Prefab_Minimap_*` / `Mesh_Minimap_*`)
  - Verified Godot-space AABB `bounds` (`min`, `max`) computed directly from LMS1 headers in packs/meshes.ldoepak
  - O(1) lookup index (`_index`) by short prefab name, full addressable path, and category.
"""
from __future__ import annotations

import json
import math
import struct
import sys
import time
import warnings
import zipfile
from collections import Counter, defaultdict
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

SKIP_VIS_SUBSTRS = (
    "minimap", "collider", "obstacle", "checker", "trigger",
    "sfx", "shadow", "fracture", "outlineblocker", "fogofwar",
)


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
    _, _, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    toc = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
    out: dict[str, tuple[list[float], list[float]]] = {}
    pos = 0
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc, pos)
        pos += 2
        key = toc[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, _ = struct.unpack_from("<QIIBB", toc, pos)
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


def _categorize(cpath: str) -> str:
    low = cpath.lower()
    if "resourcesprefabs/" in low:
        return "resources"
    if "builder_home/" in low:
        return "builder_home"
    if "chestsprefabs/" in low or "chests/" in low:
        return "chests"
    if "characters/" in low or "avatars/" in low or "zombies/" in low or "animals/" in low or "npc/" in low:
        return "characters"
    if "weapons/" in low or "weapon/" in low:
        return "weapons"
    if "vehicles/" in low or "transport" in low or "bike" in low or "boat" in low or "atv" in low:
        return "vehicles"
    if "globalmap" in low:
        return "global_map"
    if "location" in low or "bunker" in low or "terrain" in low or "chunk" in low or "decor" in low:
        return "locations"
    if "sfx/" in low or "vfx/" in low or "effect" in low or "particle" in low:
        return "vfx"
    return "other"


def _compute_bounds(
    parts: list[dict[str, Any]],
    mesh_aabbs: dict[str, tuple[list[float], list[float]]],
) -> dict[str, list[float]]:
    mn = np.array([1e9, 1e9, 1e9], dtype=np.float64)
    mx = np.array([-1e9, -1e9, -1e9], dtype=np.float64)
    found = False
    for pt in parts:
        if not pt.get("active", True) or pt.get("role") == "broken":
            continue
        mk = pt.get("mesh", "")
        if mk not in mesh_aabbs:
            continue
        bmin, bmax = mesh_aabbs[mk]
        M = _godot_trs_mat(pt["pos"], pt["quat"], pt["scale"])
        corners = np.array(
            [[x, y, z, 1.0] for x in (bmin[0], bmax[0]) for y in (bmin[1], bmax[1]) for z in (bmin[2], bmax[2])],
            dtype=np.float64,
        )
        tc = (M @ corners.T).T[:, :3]
        mn = np.minimum(mn, tc.min(axis=0))
        mx = np.maximum(mx, tc.max(axis=0))
        found = True
    if not found:
        return {"min": [0.0, 0.0, 0.0], "max": [0.0, 0.0, 0.0]}
    return {"min": [round(float(v), 4) for v in mn], "max": [round(float(v), 4) for v in mx]}


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    apk_path = resolve_apk_path()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))
    mesh_aabbs = _read_mesh_aabbs(PACKS_DIR / "meshes.ldoepak")
    mesh_keys = set(mesh_aabbs.keys())
    mat_keys = _read_pack_keys(PACKS_DIR / "materials.ldoepak")

    # Group ALL non-UI .prefab assets by bundle so each bundle is opened exactly once!
    by_bundle: dict[str, list[str]] = defaultdict(list)
    for cpath, bname in bc.items():
        low = cpath.lower()
        if not low.endswith(".prefab") or "/ui/" in low:
            continue
        by_bundle[bname].append(cpath)

    total_targets = sum(len(v) for v in by_bundle.values())
    print(f"[PREFAB LIBRARY] Scanning {total_targets} non-UI prefabs across {len(by_bundle)} bundles...")

    out_path = PACKS_DIR / "prefabs.ldoepak"
    tmp_path = PACKS_DIR / "prefabs.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=5)

    by_name: dict[str, str] = {}
    by_cat: dict[str, list[str]] = defaultdict(list)
    stats = Counter()
    S = np.diag([-1.0, 1.0, 1.0, 1.0])

    with zipfile.ZipFile(apk_path, "r") as zf:
        for bi, (bname, cpaths) in enumerate(sorted(by_bundle.items()), 1):
            zkey = f"assets/aa/Android/{bname}"
            try:
                env = UnityPy.load(zf.read(zkey))
            except Exception:
                stats["bundle_err"] += 1
                continue

            objs = {o.path_id: o for o in env.objects}
            gos: dict[int, Any] = {}
            tfs: dict[int, Any] = {}
            roots_by_name: dict[str, list[int]] = defaultdict(list)
            for o in env.objects:
                tn = o.type.name
                if tn == "GameObject":
                    gos[o.path_id] = o.read()
                elif tn == "Transform":
                    tfs[o.path_id] = o.read()

            for pid, t in tfs.items():
                if t.m_Father.path_id == 0:
                    g = gos.get(t.m_GameObject.path_id)
                    if g is not None:
                        roots_by_name[g.m_Name].append(pid)

            for cpath in cpaths:
                stem = Path(cpath).stem
                rpids = roots_by_name.get(stem)
                if not rpids:
                    stats["root_not_found"] += 1
                    continue
                root_pid = rpids[0]
                cat = _categorize(cpath)

                parts: list[dict[str, Any]] = []
                meta: dict[str, Any] = {
                    "name": stem,
                    "path": cpath,
                    "category": cat,
                    "obstacle": None,
                    "distance": None,
                    "clearance": None,
                    "interact_radius": 0.0,
                    "interact_offset": [0.0, 0.0, 0.0],
                    "minimap_icon": "",
                    "has_skinned": False,
                }

                def _to_g_pt(u_mat: np.ndarray, lc: tuple[float, float, float]) -> list[float]:
                    gp = S @ (u_mat @ np.array([lc[0], lc[1], lc[2], 1.0], dtype=np.float64))
                    return [round(float(gp[0]), 4), round(float(gp[1]), 4), round(float(gp[2]), 4)]

                def walk(pid: int, parent_m: np.ndarray, is_root: bool, anc_active: bool, anc_skip: bool) -> None:
                    t = tfs[pid]
                    go = gos.get(t.m_GameObject.path_id)
                    if go is None:
                        return
                    nm = go.m_Name
                    ln = nm.lower()
                    cur_active = True if is_root else (anc_active and bool(getattr(go, "m_IsActive", True)))
                    loc = np.eye(4, dtype=np.float64) if is_root else _trs_mat(t.m_LocalPosition, t.m_LocalRotation, t.m_LocalScale)
                    cur_m = parent_m @ loc

                    if "minimap" in ln and not meta["minimap_icon"]:
                        meta["minimap_icon"] = nm
                    if ln == "usetransform":
                        meta["interact_offset"] = _to_g_pt(cur_m, (0.0, 0.0, 0.0))

                    sx = float(np.linalg.norm(cur_m[:3, 0])) or 1.0
                    sy = float(np.linalg.norm(cur_m[:3, 1])) or 1.0
                    sz = float(np.linalg.norm(cur_m[:3, 2])) or 1.0
                    s_xz = max(sx, sz)

                    mf_ref, mr_mats, mr_enabled = "", [], True
                    for c in go.m_Component:
                        co = objs.get(c.component.path_id)
                        if not co:
                            continue
                        tn = co.type.name
                        if tn == "MeshFilter":
                            mf_ref = _pptr_ref(co.assets_file, co.read().m_Mesh)
                        elif tn == "MeshRenderer":
                            rd = co.read()
                            mr_enabled = bool(getattr(rd, "m_Enabled", True))
                            mr_mats = [_pptr_ref(co.assets_file, m) for m in rd.m_Materials]
                        elif tn == "SkinnedMeshRenderer":
                            meta["has_skinned"] = True
                            rd = co.read()
                            if not mf_ref:
                                mf_ref = _pptr_ref(co.assets_file, rd.m_Mesh)
                                mr_enabled = bool(getattr(rd, "m_Enabled", True))
                                mr_mats = [_pptr_ref(co.assets_file, m) for m in rd.m_Materials]
                        elif tn in ("BoxCollider", "CapsuleCollider", "SphereCollider"):
                            cd = co.read()
                            cp = _to_g_pt(cur_m, (float(cd.m_Center.x), float(cd.m_Center.y), float(cd.m_Center.z)))
                            is_trig = bool(getattr(cd, "m_IsTrigger", False))
                            if tn == "BoxCollider":
                                col_d = {"type": "box", "center": cp, "size": [round(float(cd.m_Size.x) * sx, 4), round(float(cd.m_Size.y) * sy, 4), round(float(cd.m_Size.z) * sz, 4)]}
                            elif tn == "CapsuleCollider":
                                col_d = {"type": "capsule", "center": cp, "radius": round(float(cd.m_Radius) * s_xz, 4), "height": round(float(cd.m_Height) * sy, 4)}
                            else:
                                col_d = {"type": "sphere", "center": cp, "radius": round(float(cd.m_Radius) * s_xz, 4)}
                            if is_root and is_trig and tn == "SphereCollider":
                                meta["interact_radius"] = col_d["radius"]
                                if meta["interact_offset"] == [0.0, 0.0, 0.0]:
                                    meta["interact_offset"] = cp
                            elif ln == "obstacle" and not is_trig:
                                meta["obstacle"] = col_d
                            elif ln == "distance":
                                meta["distance"] = col_d
                            elif ln in ("resourcechecker", "selectorcollider"):
                                meta["clearance"] = col_d

                    skip_vis = anc_skip or (not is_root and any(s in ln for s in SKIP_VIS_SUBSTRS))
                    if not skip_vis and mr_enabled and mf_ref and mf_ref in mesh_keys:
                        pos, quat, sc = _mat_to_godot_trs(cur_m)
                        role = "broken" if "broken" in ln else ("remains" if ln == "remains" else ("resource" if ln == "resource" else ("scheme" if "scheme" in ln else "mesh")))
                        valid_mats = [m for m in mr_mats if m in mat_keys]
                        parts.append({
                            "name": nm,
                            "role": role,
                            "active": cur_active,
                            "mesh": mf_ref,
                            "mats": valid_mats if len(valid_mats) == len(mr_mats) else mr_mats,
                            "pos": pos,
                            "quat": quat,
                            "scale": sc,
                        })

                    for ch in t.m_Children:
                        if ch.path_id in tfs:
                            walk(ch.path_id, cur_m, False, cur_active, skip_vis)

                walk(root_pid, np.eye(4, dtype=np.float64), True, True, False)

                if not parts and meta["obstacle"] is None and not meta["minimap_icon"]:
                    stats["empty_no_mesh"] += 1
                    continue

                bounds = _compute_bounds(parts, mesh_aabbs)
                meta["bounds"] = bounds
                src_col = meta["clearance"] or meta["distance"] or meta["obstacle"]
                if isinstance(src_col, dict):
                    if src_col["type"] == "box":
                        fw, fd = float(src_col["size"][0]), float(src_col["size"][2])
                    else:
                        r = float(src_col["radius"])
                        fw, fd = r * 2.0, r * 2.0
                else:
                    fw = max(0.6, bounds["max"][0] - bounds["min"][0])
                    fd = max(0.6, bounds["max"][2] - bounds["min"][2])
                meta["placement_size"] = [round(fw, 4), round(fd, 4)]
                meta["placement_radius"] = round(max(fw, fd) * 0.5, 4)

                key = f"p/{cpath}"
                rec = {"meta": meta, "parts": parts}
                w.add(key, json.dumps(rec, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
                if stem not in by_name:
                    by_name[stem] = key
                by_cat[cat].append(key)
                stats["packed"] += 1
                stats[f"cat:{cat}"] += 1

            if bi % 250 == 0:
                print(f"  ... processed {bi}/{len(by_bundle)} bundles ({stats['packed']} prefabs packed)")

    index_payload = {
        "total_packed": stats["packed"],
        "by_name": by_name,
        "by_category": {k: sorted(v) for k, v in sorted(by_cat.items())},
    }
    w.add("_index", json.dumps(index_payload, separators=(",", ":")).encode("utf-8"), lpk.KIND_CONFIG_JSON, compress=True, dedup=False)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(out_path)

    print(f"[PREFAB LIBRARY DONE in {time.time() - t0:.1f}s] packed={stats['packed']}/{total_targets}, empty_vfx_or_logic={stats['empty_no_mesh']}, not_found={stats['root_not_found']}, pack={st['pack_bytes']/1e6:.2f} MB")
    for k, v in sorted(by_cat.items(), key=lambda x: -len(x[1])):
        print(f"  {k:16s}: {len(v)}")


if __name__ == "__main__":
    main()
