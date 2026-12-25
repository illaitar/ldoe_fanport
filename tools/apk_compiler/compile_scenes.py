"""Compiles Unity playable scenes (Bunker Alfa 0..4, GlobalMap, Props/Weapons/Chests) into compact packs/scenes.ldoepak.

Every scene stores lightweight transform/collider/door/elevator/conveyor/trap/room/light descriptors
referencing deduplicated canonical CAB:path_id keys in meshes.ldoepak & materials.ldoepak (zero asset duplication!).
"""
from __future__ import annotations

import json
import math
import struct
import subprocess
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any
import numpy as np

warnings.filterwarnings("ignore")

APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe/packs")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import unity_mesh

SCENE_BUNDLES = {
    "bunker_lobby": "ad4ff17726bd55b36d7c14494aa958b6.bundle",
    "bunker_level0": "1e3efec8d7ffbd782fbfe7c0407783e3.bundle",
    "bunker_level1": "58ff690b949dcbb3952efc71caaea9d5.bundle",
    "bunker_level2": "bffe802e28579e3f5dd7fd4fa511da19.bundle",
}
SURFACE_BUNDLE = "1099a87e50ec36831eac167aeec2204e.bundle"
SURFACE_ANIM_BUNDLE = "de7e9ab89cf65e6db2e6c7515ca5a6c9.bundle"
GLOBAL_MAP_BUNDLE = "9ba2da4d4982cfee5765fa7d36cddb22.bundle"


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


def _quat_to_mat4(q: tuple[float, float, float, float]) -> np.ndarray:
    x, y, z, w = q
    n = math.sqrt(x * x + y * y + z * z + w * w)
    if n > 1e-12:
        x, y, z, w = x / n, y / n, z / n, w / n
    m = np.eye(4, dtype=np.float64)
    m[0, 0] = 1 - 2 * (y * y + z * z)
    m[0, 1] = 2 * (x * y - z * w)
    m[0, 2] = 2 * (x * z + y * w)
    m[1, 0] = 2 * (x * y + z * w)
    m[1, 1] = 1 - 2 * (x * x + z * z)
    m[1, 2] = 2 * (y * z - x * w)
    m[2, 0] = 2 * (x * z - y * w)
    m[2, 1] = 2 * (y * z + x * w)
    m[2, 2] = 1 - 2 * (x * x + y * y)
    return m


def _trs_mat(t: Any, q: Any, s: Any) -> np.ndarray:
    m = _quat_to_mat4((float(q.x), float(q.y), float(q.z), float(q.w)))
    m[:3, 0] *= float(s.x)
    m[:3, 1] *= float(s.y)
    m[:3, 2] *= float(s.z)
    m[0, 3], m[1, 3], m[2, 3] = float(t.x), float(t.y), float(t.z)
    return m


def _mat_to_godot_trs(wm: np.ndarray) -> tuple[list[float], list[float], list[float]]:
    pos = [-float(wm[0, 3]), float(wm[1, 3]), float(wm[2, 3])]
    R = wm[:3, :3].copy()
    sx = float(np.linalg.norm(R[:, 0]))
    sy = float(np.linalg.norm(R[:, 1]))
    sz = float(np.linalg.norm(R[:, 2]))
    if sx < 1e-8 or sy < 1e-8 or sz < 1e-8:
        return pos, [0.0, 0.0, 0.0, 1.0], [sx, sy, sz]
    R[:, 0] /= sx
    R[:, 1] /= sy
    R[:, 2] /= sz
    if np.linalg.det(R) < 0:
        sx = -sx
        R[:, 0] = -R[:, 0]
    Sx = np.diag([-1.0, 1.0, 1.0])
    Rg = Sx @ R @ Sx
    tr = Rg[0, 0] + Rg[1, 1] + Rg[2, 2]
    if tr > 0.0:
        s = math.sqrt(tr + 1.0) * 2.0
        qw = 0.25 * s
        qx = (Rg[2, 1] - Rg[1, 2]) / s
        qy = (Rg[0, 2] - Rg[2, 0]) / s
        qz = (Rg[1, 0] - Rg[0, 1]) / s
    elif Rg[0, 0] > Rg[1, 1] and Rg[0, 0] > Rg[2, 2]:
        s = math.sqrt(1.0 + Rg[0, 0] - Rg[1, 1] - Rg[2, 2]) * 2.0
        qw = (Rg[2, 1] - Rg[1, 2]) / s
        qx = 0.25 * s
        qy = (Rg[0, 1] + Rg[1, 0]) / s
        qz = (Rg[0, 2] + Rg[2, 0]) / s
    elif Rg[1, 1] > Rg[2, 2]:
        s = math.sqrt(1.0 + Rg[1, 1] - Rg[0, 0] - Rg[2, 2]) * 2.0
        qw = (Rg[0, 2] - Rg[2, 0]) / s
        qx = (Rg[0, 1] + Rg[1, 0]) / s
        qy = 0.25 * s
        qz = (Rg[1, 2] + Rg[2, 1]) / s
    else:
        s = math.sqrt(1.0 + Rg[2, 2] - Rg[0, 0] - Rg[1, 1]) * 2.0
        qw = (Rg[1, 0] - Rg[0, 1]) / s
        qx = (Rg[0, 2] + Rg[2, 0]) / s
        qy = (Rg[1, 2] + Rg[2, 1]) / s
        qz = 0.25 * s
    return (
        [round(v, 4) for v in pos],
        [round(v, 5) for v in (qx, qy, qz, qw)],
        [round(v, 4) for v in (sx, sy, sz)],
    )


def _pack_custom_lms1(verts_g: np.ndarray, norms_g: np.ndarray, uvs_u: np.ndarray, tris_flipped: np.ndarray) -> bytes:
    """Packs custom mesh arrays into exact LMS1 format matching unity_mesh.py / MeshDecoder.gd."""
    vcount = int(verts_g.shape[0])
    use_u32 = vcount > 65535
    flags = unity_mesh.LMS_HAS_NORMAL | unity_mesh.LMS_HAS_UV0 | (unity_mesh.LMS_IDX_U32 if use_u32 else 0)
    bmin = verts_g.min(axis=0)
    bmax = verts_g.max(axis=0)
    parts = [
        struct.pack(
            "<4sIHHI6f",
            unity_mesh.LMS_MAGIC, vcount, 1, flags, 0,
            float(bmin[0]), float(bmin[1]), float(bmin[2]),
            float(bmax[0]), float(bmax[1]), float(bmax[2]),
        ),
        verts_g.astype("<f4", copy=False).tobytes(),
        norms_g.astype("<f4", copy=False).tobytes(),
        uvs_u.astype("<f4", copy=False).tobytes(),
        struct.pack("<I", int(tris_flipped.size)),
        tris_flipped.astype("<u4" if use_u32 else "<u2", copy=False).tobytes(),
    ]
    return b"".join(parts)


def _load_bundle_graph(env: Any) -> dict[str, Any]:
    gos, trs, mfs, mrs, smrs, bcs_by_go, lights_by_go, mbs_by_go = {}, {}, {}, {}, {}, {}, {}, {}
    sf_ref = None
    for obj in env.objects:
        t = obj.type.name
        if t == "GameObject":
            sf_ref = obj.assets_file
            gos[obj.path_id] = obj.read()
        elif t == "Transform":
            trs[obj.path_id] = obj.read()
        elif t == "MeshFilter":
            d = obj.read()
            mfs[d.m_GameObject.path_id] = d
        elif t == "MeshRenderer":
            d = obj.read()
            mrs[d.m_GameObject.path_id] = d
        elif t == "SkinnedMeshRenderer":
            d = obj.read()
            smrs[d.m_GameObject.path_id] = d
        elif t == "BoxCollider":
            d = obj.read()
            bcs_by_go.setdefault(d.m_GameObject.path_id, []).append(d)
        elif t == "Light":
            d = obj.read()
            lights_by_go[d.m_GameObject.path_id] = d
        elif t == "MonoBehaviour":
            try:
                raw = obj.get_raw_data()
                if len(raw) >= 16:
                    go_pid = struct.unpack_from("<q", raw, 4)[0]
                    mbs_by_go.setdefault(go_pid, []).append(raw)
            except Exception:
                pass

    world_mats: dict[int, np.ndarray] = {}
    active_world: dict[int, bool] = {}

    def compute_world(tp: int) -> tuple[np.ndarray, bool]:
        if tp in world_mats:
            return world_mats[tp], active_world[tp]
        tr = trs[tp]
        g = gos[tr.m_GameObject.path_id]
        lm = _trs_mat(tr.m_LocalPosition, tr.m_LocalRotation, tr.m_LocalScale)
        fpid = tr.m_Father.path_id
        if fpid and fpid in trs:
            pm, pa = compute_world(fpid)
            wm = pm @ lm
            aw = pa and bool(g.m_IsActive)
        else:
            wm = lm
            aw = bool(g.m_IsActive)
        world_mats[tp] = wm
        active_world[tp] = aw
        return wm, aw

    for tp in trs:
        compute_world(tp)

    return {
        "sf": sf_ref, "gos": gos, "trs": trs, "mfs": mfs, "mrs": mrs, "smrs": smrs,
        "bcs": bcs_by_go, "lights": lights_by_go, "mbs": mbs_by_go,
        "world_mats": world_mats, "active_world": active_world,
    }


def _compile_underground_bunker(zf: zipfile.ZipFile, scene_id: str, bundle_name: str, mat_names: dict[str, str]) -> tuple[dict[str, Any], dict[str, Any]]:
    import UnityPy

    env = UnityPy.load(zf.read(f"assets/aa/Android/{bundle_name}"))
    G = _load_bundle_graph(env)
    sf_ref, gos, trs, mfs, mrs, smrs = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"], G["smrs"]
    bcs_by_go, lights_by_go, mbs_by_go = G["bcs"], G["lights"], G["mbs"]
    world_mats, active_world = G["world_mats"], G["active_world"]

    sections: dict[str, tuple[int, Any]] = {}
    for tp, tr in trs.items():
        if tr.m_Father.path_id == 0:
            gn = gos[tr.m_GameObject.path_id].m_Name
            sections[gn] = (tp, tr)
            if gn == "LocationView":
                for ch in tr.m_Children:
                    ctp = ch.path_id
                    if ctp in trs:
                        cn = gos[trs[ctp].m_GameObject.path_id].m_Name
                        sections[cn] = (ctp, trs[ctp])

    def classify_doorway(go_pid: int, name: str) -> str:
        low = name.lower()
        joined = b"".join(mbs_by_go.get(go_pid, []))
        if b"ui_notify_sealed_door" in joined or "broken" in low or "damaged" in low or "destroyed" in low:
            return "broken" if ("broken" in low or "damaged" in low) else "sealed"
        if b"overseer" in joined or b"bunker_access_card" in joined:
            return "overseer"
        if b"hard_mode" in joined or b"boss" in joined:
            return "boss"
        if b"crowbar" in joined or b"lom" in joined:
            return "crowbar"
        return "normal"

    def get_render_ref(go_pid: int) -> tuple[str, list[str]] | None:
        r = mrs.get(go_pid)
        mf = mfs.get(go_pid)
        mesh_pptr = mf.m_Mesh if mf is not None else None
        if r is None or not getattr(r, "m_Enabled", True) or mesh_pptr is None:
            sr = smrs.get(go_pid)
            if sr is None or not getattr(sr, "m_Enabled", True):
                return None
            r = sr
            mesh_pptr = getattr(sr, "m_Mesh", None)
        mk = _pptr_resolve(sf_ref, mesh_pptr)
        if not mk:
            return None
        mats = [_pptr_resolve(sf_ref, mp) for mp in (getattr(r, "m_Materials", []) or [])]
        if mats and all(("shadow_caster" in mat_names.get(m, "").lower() or "elevator_light" in mat_names.get(m, "").lower()) for m in mats if m):
            return None
        return mk, mats

    render_items: list[dict[str, Any]] = []
    doors: list[dict[str, Any]] = []
    elevators: list[dict[str, Any]] = []
    conveyors: list[dict[str, Any]] = []
    rooms: dict[str, list[dict[str, Any]]] = {}
    colliders: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    lights: list[dict[str, Any]] = []
    zombie_triggers: list[dict[str, Any]] = []
    chests: list[dict[str, Any]] = []
    traps: list[dict[str, Any]] = []
    extra_prefabs: dict[str, Any] = {}
    floor_min, floor_max = [1e9, 1e9], [-1e9, -1e9]
    door_group_seq = 0

    # Grab real conveyor chest prefab specs (Chest0/Chest1/Chest2) from bunker_lobby & locker from bunker_level0
    if scene_id == "bunker_lobby":
        g2t = {tr.m_GameObject.path_id: tp for tp, tr in trs.items()}
        for go_nm, pref_id in (("Chest0", "bunker_chest_green"), ("Chest1", "bunker_chest_yellow"), ("Chest2", "bunker_chest_red")):
            tpid = next((pid for pid, g in gos.items() if g.m_Name == go_nm and pid in mfs), None)
            if tpid is not None:
                tp = g2t[tpid]
                rr = get_render_ref(tpid)
                if rr:
                    parts = [{"name": "Body", "mesh": rr[0], "mats": rr[1], "pos": [0.0, 0.0, 0.0], "quat": [0.0, 0.0, 0.0, 1.0], "scale": [1.0, 1.0, 1.0]}]
                    wm_b = world_mats[tp]
                    for ch in trs[tp].m_Children:
                        if ch.path_id in trs:
                            cg_pid = trs[ch.path_id].m_GameObject.path_id
                            if gos[cg_pid].m_Name == "Lid":
                                lrr = get_render_ref(cg_pid)
                                if lrr:
                                    rel = np.linalg.inv(wm_b) @ world_mats[ch.path_id]
                                    lp, lq, ls = _mat_to_godot_trs(rel)
                                    parts.append({"name": "Lid", "mesh": lrr[0], "mats": lrr[1], "pos": lp, "quat": lq, "scale": ls})
                    extra_prefabs[pref_id] = parts
    elif scene_id == "bunker_level0":
        g2t = {tr.m_GameObject.path_id: tp for tp, tr in trs.items()}
        lpid = next((pid for pid, g in gos.items() if g.m_Name == "Bunker_Locker_0" and pid in mfs), None)
        if lpid is not None:
            rr = get_render_ref(lpid)
            if rr:
                extra_prefabs["bunker_locker"] = [{"name": "Locker", "mesh": rr[0], "mats": rr[1], "pos": [0.0, 0.0, 0.0], "quat": [0.0, 0.0, 0.0, 1.0], "scale": [1.0, 1.0, 1.0]}]

    def walk(tp: int, sec: str, parent_name: str, door_ctx: dict[str, Any] | None = None, conv_e: dict[str, Any] | None = None, elev_e: dict[str, Any] | None = None, room_id: str = "") -> None:
        nonlocal door_group_seq
        if not active_world[tp]:
            return
        tr = trs[tp]
        go_pid = tr.m_GameObject.path_id
        g = gos[go_pid]
        nm = g.m_Name
        low = nm.lower()
        wm = world_mats[tp]
        pos, quat, sc = _mat_to_godot_trs(wm)

        if sec == "Floor" and low.startswith("bunker_floor"):
            floor_min[0] = min(floor_min[0], pos[0] - 1.0)
            floor_min[1] = min(floor_min[1], pos[2] - 1.0)
            floor_max[0] = max(floor_max[0], pos[0] + 1.0)
            floor_max[1] = max(floor_max[1], pos[2] + 1.0)

        cur_room = room_id
        if sec == "Combined" and " roof " in f" {low} " and low.startswith("room"):
            tok = nm.split()[0]
            if tok.lower().startswith("room") and tok[4:].isdigit():
                cur_room = tok
        elif sec in ("Rooms", "Roof") and low.startswith("room") and low[4:].isdigit():
            cur_room = nm

        if elev_e is not None and low in ("targettranform", "targettransform"):
            elev_e["target_pos"] = [round(pos[0], 3), 0.0, round(pos[2], 3)]

        if conv_e is not None:
            if nm == "ChestStartPosition":
                conv_e["start_pos"] = pos
            elif nm == "ChestEndPosition":
                conv_e["end_pos"] = pos
            elif low in ("door_left", "door_right"):
                rr = get_render_ref(go_pid)
                if rr:
                    conv_e["door_l" if low == "door_left" else "door_r"] = {
                        "mesh": rr[0], "mats": rr[1], "pos": pos, "quat": quat, "scale": sc
                    }
                    return

        lt = lights_by_go.get(go_pid)
        if lt is not None and getattr(lt, "m_Enabled", True):
            lc = lt.m_Color
            lights.append({
                "pos": pos,
                "color": [round(float(lc.r), 3), round(float(lc.g), 3), round(float(lc.b), 3)],
                "energy": round(float(getattr(lt, "m_Intensity", 1.0)), 3),
                "range": round(float(getattr(lt, "m_Range", 8.0)), 2),
                "type": int(getattr(lt, "m_Type", 2)),
            })

        if "zombie_activate_trigger" in low:
            zombie_triggers.append({"name": nm, "pos": pos})
        elif "chest_" in low or "bunker_vendingmachine" in low:
            chests.append({"name": nm, "pos": pos, "quat": quat})
        elif any(tk in low for tk in ("trigger_simple_trap", "stateactivatortrap", "electro_trap", "gas_trap", "toxic_gas")):
            for bc in bcs_by_go.get(go_pid, []):
                sz = bc.m_Size
                kind = "boss_stun" if "stateactivatortrap" in low else (
                    "electro" if "electro" in low else (
                        "gas" if ("gas" in low or "toxic" in low) else (
                            "fungus_hands" if (scene_id == "bunker_level0" and abs(pos[0]) < 3.0 and 14.0 < pos[2] < 30.0) else "steam"
                        )
                    )
                )
                traps.append({
                    "name": nm, "kind": kind, "pos": pos,
                    "size": [round(abs(float(sz.x) * sc[0]), 2), round(abs(float(sz.y) * sc[1]), 2), round(abs(float(sz.z) * sc[2]), 2)],
                    "quat": quat,
                })

        skip_col = ("attackcollider", "ceilingcollider", "floorcollider", "minimap", "roof", "resourcechecker", "ragdollcollider")
        if sec in ("Floor", "Walls", "Decorations", "Props") and not any(t in low for t in skip_col):
            for bc in bcs_by_go.get(go_pid, []):
                if not bc.m_Enabled or bc.m_IsTrigger:
                    continue
                c, sz = bc.m_Center, bc.m_Size
                wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
                wsz = [max(0.05, abs(float(sz.x) * sc[0])), max(0.05, abs(float(sz.y) * sc[1])), max(0.05, abs(float(sz.z) * sc[2]))]
                if wsz[1] < 0.25 or wc[1] > 3.5:
                    continue
                centry = {
                    "name": nm,
                    "pos": [round(-float(wc[0]), 3), round(float(wc[1]), 3), round(float(wc[2]), 3)],
                    "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                    "quat": quat,
                }
                if "obstacledoor" in low:
                    door_colliders.append(centry)
                else:
                    colliders.append(centry)

        if door_ctx is not None and low in ("door", "doorleft", "doorright") and ("wall" in parent_name.lower() or "mesh" in parent_name.lower()):
            rr = get_render_ref(go_pid)
            if rr:
                doors.append({
                    "name": nm, "mesh": rr[0], "mats": rr[1],
                    "pos": pos, "quat": quat, "scale": sc,
                    "door_kind": door_ctx["kind"], "group_id": door_ctx["group_id"], "root_pos": door_ctx["root_pos"],
                })
                return

        if elev_e is not None and (low in ("door", "door_left", "door_right") or "mesh_door" in low):
            rr = get_render_ref(go_pid)
            if rr:
                elev_e["door"] = {"mesh": rr[0], "mats": rr[1], "pos": pos, "quat": quat, "scale": sc}
                return

        rr = get_render_ref(go_pid)
        if rr is not None and "minimap" not in low:
            ritem = {"mesh": rr[0], "mats": rr[1], "pos": pos, "quat": quat, "scale": sc}
            if cur_room:
                rooms.setdefault(cur_room, []).append(ritem)
            elif sec == "Combined" or (sec in ("Props", "Decorations", "Furniture", "Resources") and "combined" not in sections):
                render_items.append(ritem)
            elif sec in ("Props", "Decorations") and ("fungus" in low or "hanged" in low or "conveyor" in low or "terminal" in low or "vending" in low):
                render_items.append(ritem)

        for ch in tr.m_Children:
            ch_tp = ch.path_id
            ch_nm = gos[trs[ch_tp].m_GameObject.path_id].m_Name
            ch_low = ch_nm.lower()
            next_dctx = door_ctx
            next_conv = conv_e
            next_elev = elev_e
            if sec == "Walls" and parent_name == "Walls":
                if "elevator" in ch_low:
                    ep, _, _ = _mat_to_godot_trs(world_mats[ch_tp])
                    next_elev = {"kind": "cargo" if "cargo" in ch_low else "entrance", "name": ch_nm, "pos": ep, "target_pos": ep}
                    elevators.append(next_elev)
                elif "door" in ch_low:
                    dp, _, _ = _mat_to_godot_trs(world_mats[ch_tp])
                    next_dctx = {
                        "kind": classify_doorway(trs[ch_tp].m_GameObject.path_id, ch_nm),
                        "group_id": f"dg_{door_group_seq}",
                        "root_pos": dp,
                    }
                    door_group_seq += 1
            elif sec == "Props" and ch_nm == "Bunker_Conveyor_0":
                cp, _, _ = _mat_to_godot_trs(world_mats[ch_tp])
                next_conv = {"idx": len(conveyors), "pos": cp, "start_pos": [cp[0], 0.82, 13.42], "end_pos": [cp[0], 0.82, 8.92]}
                conveyors.append(next_conv)
            walk(ch_tp, sec, nm, next_dctx, next_conv, next_elev, cur_room)

    for sname in ("Combined", "Floor", "Walls", "Props", "Decorations", "Furniture", "Resources", "Roof", "Rooms", "Markers", "Triggers", "Lighting"):
        if sname in sections:
            walk(sections[sname][0], sname, sname)

    openable_dcs = []
    for dc in door_colliders:
        dx, _, dz = dc["pos"]
        match_d = min(doors, key=lambda dm: math.hypot(dm["pos"][0] - dx, dm["pos"][2] - dz)) if doors else None
        if match_d and math.hypot(match_d["pos"][0] - dx, match_d["pos"][2] - dz) < 1.8 and match_d.get("door_kind", "normal") == "normal":
            openable_dcs.append(dc)
    if openable_dcs:
        clean_cols = []
        for sc_box in colliders:
            if sc_box["name"] == "Obstacle":
                scx, scy, scz = sc_box["pos"]
                ssx, ssy, ssz = sc_box["size"]
                Rs = _quat_to_mat4(tuple(sc_box["quat"]))[:3, :3]
                blocked = False
                for dc in openable_dcs:
                    dcx, _, dcz = dc["pos"]
                    if math.hypot(scx - dcx, scz - dcz) > 2.6:
                        continue
                    Rd = _quat_to_mat4(tuple(dc["quat"]))[:3, :3]
                    wdir = Rd @ np.array([0.0, 0.0, 1.0])
                    for step in (-1.0, -0.5, 0.0, 0.5, 1.0):
                        px, pz = dcx + wdir[0] * step, dcz + wdir[2] * step
                        loc = Rs.T @ np.array([px - scx, 1.0 - scy, pz - scz])
                        if abs(loc[1]) <= ssy * 0.5 + 0.4:
                            ex = max(abs(loc[0]) - ssx * 0.5, 0.0)
                            ez = max(abs(loc[2]) - ssz * 0.5, 0.0)
                            if math.hypot(ex, ez) < 0.36:
                                blocked = True
                                break
                    if blocked:
                        break
                if blocked:
                    continue
            clean_cols.append(sc_box)
        colliders = clean_cols

    return {
        "scene_id": scene_id,
        "bounds": {
            "min_x": round(floor_min[0], 2) if floor_min[0] < 1e8 else -40.0,
            "min_z": round(floor_min[1], 2) if floor_min[1] < 1e8 else -40.0,
            "max_x": round(floor_max[0], 2) if floor_max[0] > -1e8 else 40.0,
            "max_z": round(floor_max[1], 2) if floor_max[1] > -1e8 else 40.0,
        },
        "render_items": render_items,
        "doors": doors,
        "elevators": elevators,
        "conveyors": conveyors,
        "rooms": rooms,
        "colliders": colliders,
        "door_colliders": door_colliders,
        "lights": lights,
        "zombie_triggers": zombie_triggers,
        "chests": chests,
        "traps": traps,
    }, extra_prefabs


def _decode_surface_elevator_anim(zf: zipfile.ZipFile) -> dict[str, Any]:
    import UnityPy

    env = UnityPy.load(zf.read(f"assets/aa/Android/{SURFACE_ANIM_BUNDLE}"))
    clip = next((o.read() for o in env.objects if o.type.name == "AnimationClip" and o.read().m_Name == "outdoor_bunker_elevator_open"), None)
    if clip is None:
        return {}
    dur = float(clip.m_MuscleClip.m_StopTime)
    crc_map = {
        3875857651: "Elev_Cabin",
        1181770747: "Elev_Roof",
        4108432565: "Elev_Ring",
        1960290438: "Elev_DoorL",
        1303386589: "Elev_DoorR",
    }
    attr_map = {1: ("pos", 3), 2: ("rot", 4), 3: ("scale", 3)}
    channels: list[tuple[str, str, int]] = []
    for b in clip.m_ClipBindingConstant.genericBindings:
        bname = crc_map.get(b.path, "")
        aname, cnt = attr_map.get(b.attribute, ("", 1))
        for c in range(cnt):
            channels.append((bname, aname, c))
    sc = clip.m_MuscleClip.m_Clip.data.m_StreamedClip
    raw = struct.pack(f"<{len(sc.data)}I", *sc.data)
    segs: dict[int, list[tuple[float, float, float, float, float]]] = {}
    pos = 0
    while pos + 8 <= len(raw):
        t_val = struct.unpack_from("<f", raw, pos)[0]
        cnt = struct.unpack_from("<I", raw, pos + 4)[0]
        pos += 8
        if cnt > 200 or pos + cnt * 20 > len(raw):
            break
        for _ in range(cnt):
            cidx = struct.unpack_from("<I", raw, pos)[0]
            c0, c1, c2, c3 = struct.unpack_from("<4f", raw, pos + 4)
            pos += 20
            segs.setdefault(cidx, []).append((t_val, c0, c1, c2, c3))

    def eval_curve(cidx: int, t: float) -> float:
        kfs = segs.get(cidx)
        if not kfs:
            return 0.0
        chosen = kfs[0]
        for kf in kfs:
            if kf[0] <= t + 1e-5:
                chosen = kf
            else:
                break
        dt = max(0.0, t - chosen[0])
        return ((chosen[1] * dt + chosen[2]) * dt + chosen[3]) * dt + chosen[4]

    rest_pos_u = {
        "Elev_Cabin": [0.0, -0.788, 0.0],
        "Elev_Roof": [0.0, 0.436, 0.0],
        "Elev_Ring": [0.0, 0.220, 0.0],
        "Elev_DoorL": [-0.311, -0.517, 0.743],
        "Elev_DoorR": [0.308, -0.517, 0.742],
    }
    ch_lookup: dict[tuple[str, str, int], int] = {}
    for i, (bn, an, c) in enumerate(channels):
        if bn and i < sc.curveCount:
            ch_lookup[(bn, an, c)] = i
    times = [round(min(dur, i * 0.1), 3) for i in range(int(math.ceil(dur / 0.1)) + 1)]
    tracks: dict[str, dict[str, list[list[float]]]] = {}
    for bn, rp in rest_pos_u.items():
        pos_list, rot_list = [], []
        for t in times:
            px = eval_curve(ch_lookup[(bn, "pos", 0)], t) if (bn, "pos", 0) in ch_lookup else rp[0]
            py = eval_curve(ch_lookup[(bn, "pos", 1)], t) if (bn, "pos", 1) in ch_lookup else rp[1]
            pz = eval_curve(ch_lookup[(bn, "pos", 2)], t) if (bn, "pos", 2) in ch_lookup else rp[2]
            qx = eval_curve(ch_lookup[(bn, "rot", 0)], t) if (bn, "rot", 0) in ch_lookup else 0.0
            qy = eval_curve(ch_lookup[(bn, "rot", 1)], t) if (bn, "rot", 1) in ch_lookup else 0.0
            qz = eval_curve(ch_lookup[(bn, "rot", 2)], t) if (bn, "rot", 2) in ch_lookup else 0.0
            qw = eval_curve(ch_lookup[(bn, "rot", 3)], t) if (bn, "rot", 3) in ch_lookup else 1.0
            qn = math.sqrt(qx * qx + qy * qy + qz * qz + qw * qw) or 1.0
            pos_list.append([round(-px, 4), round(py, 4), round(pz, 4)])
            rot_list.append([round(qx / qn, 5), round(-qy / qn, 5), round(-qz / qn, 5), round(qw / qn, 5)])
        tracks[bn] = {"pos": pos_list, "rot": rot_list}
    return {"duration": round(dur, 3), "dt": 0.1, "times": times, "tracks": tracks}


def _compile_bunker_surface(zf: zipfile.ZipFile, mat_names: dict[str, str], cab_to_bundle: dict[str, str]) -> tuple[dict[str, Any], dict[str, bytes]]:
    import UnityPy
    from UnityPy.export.MeshExporter import MeshHandler

    env = UnityPy.load(zf.read(f"assets/aa/Android/{SURFACE_BUNDLE}"))
    G = _load_bundle_graph(env)
    sf_ref, gos, trs, mfs, mrs, smrs, bcs_by_go = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"], G["smrs"], G["bcs"]
    world_mats, active_world = G["world_mats"], G["active_world"]

    # Find Decor_Bunker_A subtree
    root_tp = next((tp for tp, tr in trs.items() if tr.m_Father.path_id == 0 and gos[tr.m_GameObject.path_id].m_Name == "Decor_Bunker_A"), None)
    if root_tp is None:
        root_tp = next((tp for tp, tr in trs.items() if gos[tr.m_GameObject.path_id].m_Name == "Decor_Bunker_A"), None)
    assert root_tp is not None, "Decor_Bunker_A not found"

    # Recompute transforms relative to Decor_Bunker_A root
    rel_mats: dict[int, np.ndarray] = {}
    rel_active: dict[int, bool] = {}

    def walk_rel(tp: int, pm: np.ndarray, pa: bool) -> None:
        tr = trs[tp]
        g = gos[tr.m_GameObject.path_id]
        wm = pm @ _trs_mat(tr.m_LocalPosition, tr.m_LocalRotation, tr.m_LocalScale)
        aw = pa and bool(g.m_IsActive)
        rel_mats[tp], rel_active[tp] = wm, aw
        for ch in tr.m_Children:
            if ch.path_id in trs:
                walk_rel(ch.path_id, wm, aw)

    walk_rel(root_tp, np.eye(4, dtype=np.float64), True)

    render_items: list[dict[str, Any]] = []
    colliders: list[dict[str, Any]] = []
    elev_pos = [1.0, 0.0, 4.0]
    elev_parts: list[dict[str, Any]] = []
    elev_blobs: dict[str, bytes] = {}
    elev_smr_pid: int | None = None

    for tp, wm in rel_mats.items():
        if not rel_active[tp]:
            continue
        tr = trs[tp]
        go_pid = tr.m_GameObject.path_id
        nm = gos[go_pid].m_Name
        low = nm.lower()
        pos, quat, sc = _mat_to_godot_trs(wm)

        if "elevator" in low and "mesh" not in low:
            elev_pos = [round(v, 3) for v in pos]
        if low in ("ceil_bunker", "shader_mesh") or "roof_bunker" in low or "bag_sand" in low or "ventilation" in low or "minimap" in low:
            continue
        if low == "elevator_mesh":
            elev_smr_pid = go_pid
            continue

        r = mrs.get(go_pid)
        mf = mfs.get(go_pid)
        if r is not None and getattr(r, "m_Enabled", True) and mf is not None and mf.m_Mesh is not None:
            mk = _pptr_resolve(sf_ref, mf.m_Mesh)
            mats = [_pptr_resolve(sf_ref, mp) for mp in (getattr(r, "m_Materials", []) or [])]
            if mk and not (mats and all(("shadow_caster" in mat_names.get(m, "").lower() or "elevator_light" in mat_names.get(m, "").lower()) for m in mats if m)):
                render_items.append({"name": nm, "mesh": mk, "mats": mats, "pos": pos, "quat": quat, "scale": sc})

        if not any(t in low for t in ("attackcollider", "ceilingcollider", "floorcollider", "minimap", "trigger")):
            for bc in bcs_by_go.get(go_pid, []):
                if not bc.m_Enabled or bc.m_IsTrigger:
                    continue
                c, sz = bc.m_Center, bc.m_Size
                wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
                wsz = [max(0.05, abs(float(sz.x) * sc[0])), max(0.05, abs(float(sz.y) * sc[1])), max(0.05, abs(float(sz.z) * sc[2]))]
                if wsz[1] < 0.25:
                    continue
                colliders.append({
                    "name": nm,
                    "pos": [round(-float(wc[0]), 3), round(float(wc[1]), 3), round(float(wc[2]), 3)],
                    "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                    "quat": quat,
                })

    # Split 5 rigid elevator bones into LMS1 blobs
    if elev_smr_pid is not None and elev_smr_pid in smrs:
        smr = smrs[elev_smr_pid]
        mk_full = _pptr_resolve(sf_ref, smr.m_Mesh)
        mat_key = _pptr_resolve(sf_ref, smr.m_Materials[0]) if smr.m_Materials else ""
        # Load the mesh object (could be external bundle!)
        mesh_obj = None
        if smr.m_Mesh.file_id == 0:
            for o in env.objects:
                if o.path_id == smr.m_Mesh.path_id and o.type.name == "Mesh":
                    mesh_obj = o.read()
                    break
        else:
            cab, pid_s = mk_full.split(":")
            eb = cab_to_bundle.get(cab)
            if eb:
                e2 = UnityPy.load(zf.read(f"assets/aa/Android/{eb}"))
                for o in e2.objects:
                    if o.path_id == int(pid_s) and o.type.name == "Mesh":
                        mesh_obj = o.read()
                        break

        if mesh_obj is not None:
            mh = MeshHandler(mesh_obj)
            mh.process()
            verts_u = np.asarray(mh.m_Vertices, dtype=np.float64).reshape(-1, 3)
            norms_u = np.asarray(mh.m_Normals, dtype=np.float64).reshape(-1, 3) if mh.m_Normals else np.tile([0.0, 1.0, 0.0], (len(verts_u), 1))
            uvs_u = np.asarray(mh.m_UV0, dtype=np.float32).reshape(-1, 2) if mh.m_UV0 else np.zeros((len(verts_u), 2), dtype=np.float32)
            b_indices = [int(bi[0]) for bi in mh.m_BoneIndices] if getattr(mh, "m_BoneIndices", None) else [0] * len(verts_u)
            all_tris = [t for sub in mh.get_triangles() for t in sub if len(t) == 3]

            bone_names = {1: "Elev_Cabin", 2: "Elev_Roof", 3: "Elev_Ring", 4: "Elev_DoorL", 5: "Elev_DoorR"}
            for b_id, b_name in bone_names.items():
                b_tris = [t for t in all_tris if b_indices[t[0]] == b_id]
                if not b_tris or b_id >= len(mesh_obj.m_BindPose):
                    continue
                bp = mesh_obj.m_BindPose[b_id]
                bp_m = np.array([
                    [bp.e00, bp.e01, bp.e02, bp.e03],
                    [bp.e10, bp.e11, bp.e12, bp.e13],
                    [bp.e20, bp.e21, bp.e22, bp.e23],
                    [bp.e30, bp.e31, bp.e32, bp.e33],
                ], dtype=np.float64)
                vh = np.hstack([verts_u, np.ones((len(verts_u), 1))])
                vl_u = (bp_m @ vh.T).T[:, :3]
                nl_u = (bp_m[:3, :3] @ norms_u.T).T
                vl_g = np.column_stack([-vl_u[:, 0], vl_u[:, 1], vl_u[:, 2]]).astype(np.float32)
                nl_g = np.column_stack([-nl_u[:, 0], nl_u[:, 1], nl_u[:, 2]]).astype(np.float32)
                nlen = np.linalg.norm(nl_g, axis=1, keepdims=True)
                nl_g = np.where(nlen > 1e-6, nl_g / np.maximum(nlen, 1e-6), np.array([0.0, 1.0, 0.0], dtype=np.float32))
                # Compact vertices used by b_tris
                t_arr = np.asarray(b_tris, dtype=np.uint32)
                uniq, inv = np.unique(t_arr.reshape(-1), return_inverse=True)
                sub_v = vl_g[uniq]
                sub_n = nl_g[uniq]
                sub_uv = uvs_u[uniq]
                # Flip winding matching unity_mesh.py (MeshDecoder swaps back to Godot CW)
                sub_t = inv.reshape(-1, 3)[:, [0, 2, 1]].reshape(-1).astype(np.uint32)
                blob_key = f"elev_mesh/{b_name}"
                elev_blobs[blob_key] = _pack_custom_lms1(sub_v, sub_n, sub_uv, sub_t)
                bp_inv = np.linalg.inv(bp_m)
                rest_g = [round(-float(bp_inv[0, 3]), 4), round(float(bp_inv[1, 3]), 4), round(float(bp_inv[2, 3]), 4)]
                elev_parts.append({"name": b_name, "mesh_local": blob_key, "mats": [mat_key], "rest_pos": rest_g})

    elev_anim = _decode_surface_elevator_anim(zf)
    return {
        "scene_id": "bunker_surface",
        "render_items": render_items,
        "colliders": colliders,
        "elevator_pos": elev_pos,
        "elevator_parts": elev_parts,
        "elevator_anim": elev_anim,
    }, elev_blobs


def _compile_global_map(zf: zipfile.ZipFile, mat_names: dict[str, str]) -> dict[str, Any]:
    import UnityPy

    env = UnityPy.load(zf.read(f"assets/aa/Android/{GLOBAL_MAP_BUNDLE}"))
    G = _load_bundle_graph(env)
    sf_ref, gos, trs, mfs, mrs = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"]
    world_mats, active_world = G["world_mats"], G["active_world"]

    # Top-level named locations (exact APK coordinates!)
    loc_map = {
        "home_base": "NewBase",
        "pine_grove": "Trees_01_easy",
        "pine_forest": "Trees_01_normal",
        "pine_wood": "Trees_01_hard",
        "limestone_ridge": "Stones_01_easy",
        "limestone_cliffs": "Stones_01_normal",
        "bunker_alfa": "Shelter_01",
        "motel": "Motel",
        "gas_station": "Gas_Station",
        "police_station": "PoliceStation",
        "bunker_bravo": "Shelter_02",
        "oak_woods": "Trees_02",
        "farm": "Farm",
        "watchtower": "Watchtower",
    }
    rev_loc = {v: k for k, v in loc_map.items()}
    locations: dict[str, dict[str, Any]] = {}
    for tp, tr in trs.items():
        if tr.m_Father.path_id == 0:
            nm = gos[tr.m_GameObject.path_id].m_Name
            if nm in rev_loc:
                pos, quat, sc = _mat_to_godot_trs(world_mats[tp])
                locations[rev_loc[nm]] = {"name": nm, "pos": pos, "quat": quat, "scale": sc}

    # Collect all active GlobalMap terrain, road, river, mountain, tree, rock & landmark meshes in playable region
    skip_kw = ("outline", "blocker", "christmas", "newyear", "halloween", "birthday", "commune", "chinese", "brazil", "fair_", "firework", "zombie_caravan", "event", "boss_island", "deadisland")
    render_items: list[dict[str, Any]] = []
    for tp, wm in world_mats.items():
        if not active_world[tp]:
            continue
        go_pid = trs[tp].m_GameObject.path_id
        nm = gos[go_pid].m_Name
        low = nm.lower()
        if any(sk in low for sk in skip_kw):
            continue
        r = mrs.get(go_pid)
        mf = mfs.get(go_pid)
        if r is None or not getattr(r, "m_Enabled", True) or mf is None or mf.m_Mesh is None:
            continue
        pos, quat, sc = _mat_to_godot_trs(wm)
        # Keep core playable region + surrounding mountains/terrain (large meshes like Terrain always kept!)
        mk = _pptr_resolve(sf_ref, mf.m_Mesh)
        if not mk:
            continue
        mats = [_pptr_resolve(sf_ref, mp) for mp in (getattr(r, "m_Materials", []) or [])]
        mlow = " ".join(mat_names.get(m, "").lower() for m in mats)
        if any(sk in mlow for sk in ("outline", "blocker", "shadow_caster", "newyear", "christmas", "halloween")):
            continue
        is_terrain = ("terrain" in low or "ground" in low or "water" in low or "river" in low or "paper" in low or "globalmap" in mlow)
        if not is_terrain and (abs(pos[0]) > 72.0 or abs(pos[2]) > 72.0):
            continue
        render_items.append({"name": nm, "mesh": mk, "mats": mats, "pos": pos, "quat": quat, "scale": sc})

    return {
        "scene_id": "global_map",
        "locations": locations,
        "render_items": render_items,
    }


def _compile_prefabs(zf: zipfile.ZipFile, index: dict[str, Any], extra_prefabs: dict[str, Any]) -> dict[str, Any]:
    import UnityPy

    mesh_by_name: dict[str, str] = index.get("mesh_by_name", {})
    tex_by_name: dict[str, str] = index.get("tex_by_name", {})
    mat_by_name: dict[str, str] = index.get("mat_by_name", {})

    prefabs: dict[str, Any] = dict(extra_prefabs)

    # Load all static prop targets directly from verified manifest.json + extra rifles/shell
    raw_manifest = subprocess.check_output(["git", "show", "feat/v1-pine-grove:tools/extractor/manifest.json"]).decode()
    manifest = json.loads(raw_manifest)

    bundle_cache: dict[str, Any] = {}

    def get_env(bname: str) -> Any:
        if bname not in bundle_cache:
            bundle_cache[bname] = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
        return bundle_cache[bname]

    def find_mesh_key_in_bundle(bname: str, mesh_name: str) -> str:
        env = get_env(bname)
        best_k = ""
        best_v = -1
        for o in env.objects:
            if o.type.name == "Mesh":
                d = o.read()
                if d.m_Name == mesh_name:
                    vc = int(getattr(d.m_VertexData, "m_VertexCount", 0) or 0)
                    if vc > best_v:
                        best_v = vc
                        best_k = f"{o.assets_file.name}:{o.path_id}"
        return best_k or mesh_by_name.get(mesh_name, "")

    def find_tex_key_in_bundle(bname: str, tex_name: str) -> str:
        if not tex_name:
            return ""
        if bname:
            env = get_env(bname)
            for o in env.objects:
                if o.type.name == "Texture2D":
                    d = o.read()
                    if d.m_Name == tex_name:
                        return f"{o.assets_file.name}:{o.path_id}"
        return tex_by_name.get(tex_name, "")

    for t in manifest["targets"]:
        if t["kind"] != "glb_model" or t.get("skinned", False):
            continue
        tid = t["id"]
        parts_out: list[dict[str, Any]] = []
        for p in t.get("parts", []):
            mk = find_mesh_key_in_bundle(p["bundle"], p["mesh"])
            if not mk:
                continue
            tx = p.get("texture", {})
            tk = find_tex_key_in_bundle(tx.get("bundle", ""), tx.get("name", "")) if isinstance(tx, dict) else ""
            ak = find_tex_key_in_bundle(tx.get("alpha_bundle", ""), tx.get("alpha_name", "")) if isinstance(tx, dict) and tx.get("alpha_name") else ""
            parts_out.append({
                "name": p.get("node_name", p["mesh"]),
                "mesh": mk,
                "tex": tk,
                "alpha_tex": ak,
                "pos": [0.0, 0.0, 0.0],
                "quat": [0.0, 0.0, 0.0, 1.0],
                "scale": [1.0, 1.0, 1.0],
            })
        if parts_out:
            prefabs[tid] = parts_out

    # Add AK-47, M16, Shotgun, BulletShell & Bunker Turret static fallback
    weap_b = "87fe7d2e1a3b64f81faae4cb5815cfac.bundle"
    weap_tex = find_tex_key_in_bundle("1006f5eaab6e82d550ea493b967e97fb.bundle", "Weapons")
    for wid, mnames in [
        ("ak47", ["AK47_Main", "AK47_Magazine_default", "AK47_Stock_default", "AK47_Sight_mechanical"]),
        ("shotgun", ["Shotgun_main", "Shotgun_Sight_bead"]),
        ("m16", ["M16_Main", "M16_main", "Rifle_M16", "AK47_Main"]),
    ]:
        pts = []
        for mn in mnames:
            mk = find_mesh_key_in_bundle(weap_b, mn)
            if mk:
                pts.append({"name": mn, "mesh": mk, "tex": weap_tex, "pos": [0, 0, 0], "quat": [0, 0, 0, 1], "scale": [1, 1, 1]})
                if wid == "m16":
                    break
        if pts:
            prefabs[wid] = pts

    # Bullet shell (exact APK mesh!)
    sh_env = get_env("ce25e81f5f63d402676835233644f6ab.bundle")
    for o in sh_env.objects:
        if o.type.name == "Mesh":
            prefabs["bullet_shell"] = [{
                "name": "BulletShell",
                "mesh": f"{o.assets_file.name}:{o.path_id}",
                "color": [0.87, 0.70, 0.32, 1.0],
                "metallic": 0.78,
                "roughness": 0.28,
                "pos": [0, 0, 0], "quat": [0, 0, 0, 1], "scale": [1, 1, 1],
            }]
            break

    # Turret Gatling prefab
    tur_mk = find_mesh_key_in_bundle("190b1edc149d66ecc0f9f4b547745a1b.bundle", "Bunker_turret_Gatling_mesh")
    if tur_mk:
        prefabs["bunker_turret"] = [{
            "name": "BunkerTurret",
            "mesh": tur_mk,
            "mats": [mat_by_name.get("Turret_Gatling", "")],
            "pos": [0, 0, 0], "quat": [0, 0, 0, 1], "scale": [1, 1, 1],
        }]

    return prefabs


def main() -> None:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    mat_names = {v: k for k, v in index.get("mat_by_name", {}).items()}
    cab_to_bundle = index.get("cab_to_bundle", {})

    w_scn = lpk.LpkWriter(PACKS_DIR / "scenes.ldoepak", zstd_level=6)
    extra_prefabs: dict[str, Any] = {}

    with zipfile.ZipFile(APK_PATH, "r") as zf:
        for sid, bname in SCENE_BUNDLES.items():
            sc, ep = _compile_underground_bunker(zf, sid, bname, mat_names)
            extra_prefabs.update(ep)
            blob = json.dumps(sc, separators=(",", ":")).encode("utf-8")
            w_scn.add(sid, blob, lpk.KIND_SCENE_JSON, compress=True, dedup=False)
            print(
                f"  [SCENE] {sid:15s}: meshes={len(sc['render_items']):4d} doors={len(sc['doors']):2d} "
                f"elevs={len(sc['elevators'])} convs={len(sc['conveyors'])} rooms={len(sc['rooms']):2d} "
                f"cols={len(sc['colliders']):3d} traps={len(sc['traps'])} ({len(blob)/1024:.1f} KB raw)"
            )

        # Surface Bunker Alfa + 5-part SurfaceElevator
        surf_sc, elev_blobs = _compile_bunker_surface(zf, mat_names, cab_to_bundle)
        for ek, eb in elev_blobs.items():
            w_scn.add(ek, eb, lpk.KIND_MESH, compress=True, dedup=False)
        s_blob = json.dumps(surf_sc, separators=(",", ":")).encode("utf-8")
        w_scn.add("bunker_surface", s_blob, lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        print(
            f"  [SCENE] {'bunker_surface':15s}: meshes={len(surf_sc['render_items']):4d} cols={len(surf_sc['colliders']):3d} "
            f"elev_parts={len(surf_sc['elevator_parts'])} anim_t={surf_sc['elevator_anim'].get('duration', 0)}s ({len(s_blob)/1024:.1f} KB raw)"
        )

        # Global Map 3D world
        gm_sc = _compile_global_map(zf, mat_names)
        g_blob = json.dumps(gm_sc, separators=(",", ":")).encode("utf-8")
        w_scn.add("global_map", g_blob, lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        print(
            f"  [SCENE] {'global_map':15s}: meshes={len(gm_sc['render_items']):4d} locations={len(gm_sc['locations']):2d} ({len(g_blob)/1024:.1f} KB raw)"
        )

        # World Props, Weapons, Conveyor Chests & Shell Prefabs
        prefabs = _compile_prefabs(zf, index, extra_prefabs)
        p_blob = json.dumps(prefabs, separators=(",", ":")).encode("utf-8")
        w_scn.add("prefabs", p_blob, lpk.KIND_SCENE_JSON, compress=True, dedup=False)
        print(f"  [PREFABS] {len(prefabs)} world/weapon/chest prefabs ({len(p_blob)/1024:.1f} KB raw)")

    st = w_scn.close()
    index["stats"]["scenes"] = st
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[SCENES DONE] {st['entries']} entries -> packs/scenes.ldoepak ({st['pack_bytes']/1024:.1f} KB!) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
