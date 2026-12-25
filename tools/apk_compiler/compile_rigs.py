"""Compiles skinned character/enemy/boss/NPC rigs, modular outfits & Humanoid Muscle animations into packs/anims.ldoepak.

Stores:
- rig/<rig_id>              : JSON skeleton (IBM-repaired rest poses, Godot 3x4 IBMs, modular part specs, right-hand bone)
- rig_mesh/<rig_id>/<part>  : Binary LMS1 mesh with LMS_HAS_SKIN (bone indices remapped to unified skeleton, native Unity UV0)
- anim/<rig_id>/<clip_name> : Compact binary LAN1 clip (float32 timestamps + per-bone Godot XYZW quats & optional XYZ pos)
Zero PNG duplication: every part references existing zero-recompression ASTC_6x6 textures in packs/textures.ldoepak!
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

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import unity_mesh
from monoscript_index import resolve_apk_path
from muscle_anim import decode_generic_clip_for_rig, decode_humanoid_clip_for_glb, find_avatar_typetree, find_clip_typetree

APK_PATH = resolve_apk_path()
PACKS_DIR = Path(__file__).resolve().parents[2] / "packs"

LAN_MAGIC = b"LAN1"


def _mirror_vec3(x: float, y: float, z: float) -> list[float]:
    return [-float(x), float(y), float(z)]


def _mirror_quat(x: float, y: float, z: float, w: float) -> list[float]:
    n = math.sqrt(x * x + y * y + z * z + w * w)
    if n < 1e-12:
        return [0.0, 0.0, 0.0, 1.0]
    return [float(x / n), float(-y / n), float(-z / n), float(w / n)]


def _unity_mat4_to_godot_row(m: Any) -> np.ndarray:
    """Unity 4x4 row-major matrix -> Godot 4x4 row-major matrix conjugated by diag(-1, 1, 1, 1)."""
    mat = np.array([
        [m.e00, m.e01, m.e02, m.e03],
        [m.e10, m.e11, m.e12, m.e13],
        [m.e20, m.e21, m.e22, m.e23],
        [m.e30, m.e31, m.e32, m.e33],
    ], dtype=np.float64)
    S = np.diag([-1.0, 1.0, 1.0, 1.0])
    return S @ mat @ S


def _trs_to_mat4(t: list[float], q: list[float], s: list[float]) -> np.ndarray:
    x, y, z, w = q
    n = math.sqrt(x * x + y * y + z * z + w * w) or 1.0
    x, y, z, w = x / n, y / n, z / n, w / n
    m = np.eye(4, dtype=np.float64)
    m[0, 0] = (1 - 2 * (y * y + z * z)) * s[0]
    m[0, 1] = 2 * (x * y - z * w) * s[1]
    m[0, 2] = 2 * (x * z + y * w) * s[2]
    m[1, 0] = 2 * (x * y + z * w) * s[0]
    m[1, 1] = (1 - 2 * (x * x + z * z)) * s[1]
    m[1, 2] = 2 * (y * z - x * w) * s[2]
    m[2, 0] = 2 * (x * z - y * w) * s[0]
    m[2, 1] = 2 * (y * z + x * w) * s[1]
    m[2, 2] = (1 - 2 * (x * x + y * y)) * s[2]
    m[0, 3], m[1, 3], m[2, 3] = t[0], t[1], t[2]
    return m


def _mat4_to_trs(m: np.ndarray) -> tuple[list[float], list[float], list[float]]:
    pos = [float(m[0, 3]), float(m[1, 3]), float(m[2, 3])]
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
    return pos, [qx, qy, qz, qw], [sx, sy, sz]


def _mat4_to_godot_12(m: np.ndarray) -> list[float]:
    """Row-major 4x4 -> Godot Transform3D 12 floats: basis.x, basis.y, basis.z, origin."""
    return [
        round(float(m[0, 0]), 6), round(float(m[1, 0]), 6), round(float(m[2, 0]), 6),
        round(float(m[0, 1]), 6), round(float(m[1, 1]), 6), round(float(m[2, 1]), 6),
        round(float(m[0, 2]), 6), round(float(m[1, 2]), 6), round(float(m[2, 2]), 6),
        round(float(m[0, 3]), 6), round(float(m[1, 3]), 6), round(float(m[2, 3]), 6),
    ]


class BundleIndex:
    def __init__(self, env: Any) -> None:
        self.env = env
        self.gos: dict[int, str] = {}
        self.trs: dict[int, Any] = {}
        self.meshes: dict[int, Any] = {}
        self.smrs: list[Any] = []
        self.tex_keys: dict[str, str] = {}
        for o in env.objects:
            t = o.type.name
            if t == "GameObject":
                self.gos[o.path_id] = o.read().m_Name
            elif t == "Transform":
                self.trs[o.path_id] = o.read()
            elif t == "Mesh":
                self.meshes[o.path_id] = o.read()
            elif t == "SkinnedMeshRenderer":
                self.smrs.append(o.read())
            elif t == "Texture2D":
                d = o.read()
                self.tex_keys[d.m_Name] = f"{o.assets_file.name}:{o.path_id}"


def _pack_skinned_lms1(mesh_obj: Any, bone_remap: np.ndarray | None, max_bones: int) -> bytes:
    from UnityPy.export.MeshExporter import MeshHandler

    mh = MeshHandler(mesh_obj)
    mh.process()
    vcount = len(mh.m_Vertices)
    pos = np.asarray(mh.m_Vertices, dtype=np.float32).reshape(vcount, 3)
    pos[:, 0] = -pos[:, 0]

    if mh.m_Normals and len(mh.m_Normals) == vcount:
        nrm = np.asarray(mh.m_Normals, dtype=np.float32).reshape(vcount, 3)
        nrm[:, 0] = -nrm[:, 0]
    else:
        nrm = np.tile(np.array([0.0, 1.0, 0.0], dtype=np.float32), (vcount, 1))

    if mh.m_UV0 and len(mh.m_UV0) == vcount:
        uv0 = np.asarray(mh.m_UV0, dtype=np.float32).reshape(vcount, -1)[:, :2].copy()
    else:
        uv0 = np.zeros((vcount, 2), dtype=np.float32)

    bi_list = getattr(mh, "m_BoneIndices", None) or []
    bw_list = getattr(mh, "m_BoneWeights", None) or []
    joints = np.zeros((vcount, 4), dtype=np.uint16)
    weights = np.zeros((vcount, 4), dtype=np.float32)
    has_bw = len(bw_list) == vcount
    for i in range(vcount):
        bi = bi_list[i] if i < len(bi_list) else [0]
        bw = bw_list[i] if has_bw else [1.0]
        wsum = 0.0
        for k in range(min(4, len(bi))):
            raw_j = min(max(int(bi[k]), 0), max(0, max_bones - 1))
            joints[i, k] = int(bone_remap[raw_j]) if (bone_remap is not None and raw_j < len(bone_remap)) else raw_j
            w = max(float(bw[k]), 0.0) if k < len(bw) else 0.0
            weights[i, k] = w
            wsum += w
        if wsum > 1e-8:
            weights[i] /= wsum
        else:
            weights[i, 0] = 1.0

    submeshes: list[np.ndarray] = []
    for sub in mh.get_triangles():
        if not sub:
            continue
        arr = np.asarray([t for t in sub if len(t) == 3], dtype=np.uint32)
        if arr.size == 0:
            continue
        # Flip winding matching unity_mesh.py (MeshDecoder swaps back to Godot CW)
        submeshes.append(arr[:, [0, 2, 1]].reshape(-1))

    use_u32 = vcount > 65535
    flags = unity_mesh.LMS_HAS_NORMAL | unity_mesh.LMS_HAS_UV0 | unity_mesh.LMS_HAS_SKIN | (unity_mesh.LMS_IDX_U32 if use_u32 else 0)
    bmin = pos.min(axis=0)
    bmax = pos.max(axis=0)
    parts = [
        struct.pack(
            "<4sIHHI6f",
            unity_mesh.LMS_MAGIC, vcount, len(submeshes), flags, 0,
            float(bmin[0]), float(bmin[1]), float(bmin[2]),
            float(bmax[0]), float(bmax[1]), float(bmax[2]),
        ),
        pos.astype("<f4", copy=False).tobytes(),
        nrm.astype("<f4", copy=False).tobytes(),
        uv0.astype("<f4", copy=False).tobytes(),
        joints.astype("<u2", copy=False).tobytes(),
        weights.astype("<f4", copy=False).tobytes(),
    ]
    for sm in submeshes:
        parts.append(struct.pack("<I", int(sm.size)))
        parts.append(sm.astype("<u4" if use_u32 else "<u2", copy=False).tobytes())
    return b"".join(parts)


def _pack_lan1(times: np.ndarray, rot_tracks: dict[int, np.ndarray], trans_tracks: dict[int, np.ndarray]) -> bytes:
    """Packs animation tracks into compact binary LAN1."""
    n_frames = len(times)
    dur = float(times[-1]) if n_frames > 0 else 0.0
    all_bones = sorted(set(rot_tracks.keys()) | set(trans_tracks.keys()))
    out = [struct.pack("<4sfHH", LAN_MAGIC, dur, n_frames, len(all_bones))]
    out.append(times.astype("<f4", copy=False).tobytes())
    for bi in all_bones:
        has_r = bi in rot_tracks
        has_p = bi in trans_tracks
        flg = (1 if has_r else 0) | (2 if has_p else 0)
        out.append(struct.pack("<HB", bi, flg))
        if has_r:
            out.append(rot_tracks[bi].astype("<f4", copy=False).tobytes())
        if has_p:
            out.append(trans_tracks[bi].astype("<f4", copy=False).tobytes())
    return b"".join(out)


def _build_rig(
    rig_id: str,
    target: dict[str, Any],
    get_bidx: Any,
    get_env: Any,
    tex_by_name: dict[str, str],
    w_anim: lpk.LpkWriter,
) -> dict[str, Any]:
    from UnityPy.export.MeshExporter import MeshHandler

    bones_out: list[dict[str, Any]] = []
    bone_name_to_idx: dict[str, int] = {}
    parts_out: list[dict[str, Any]] = []
    tr_to_bone: dict[int, int] = {}

    # Build skeleton from first part's SMR & IBM, repairing posed rest skeleton!
    for p_idx, part in enumerate(target["parts"]):
        bidx: BundleIndex = get_bidx(part["bundle"])
        mname = part["mesh"]
        pfilter = part.get("parent_go")
        rb_filter = part.get("root_bone_path_id")

        cands = []
        for smr in bidx.smrs:
            m = bidx.meshes.get(smr.m_Mesh.path_id)
            if not m or m.m_Name != mname or len(smr.m_Bones) == 0:
                continue
            if rb_filter is not None and smr.m_RootBone.path_id != rb_filter:
                continue
            if pfilter is not None:
                tr = next((t for t in bidx.trs.values() if t.m_GameObject.path_id == smr.m_GameObject.path_id), None)
                pn = bidx.gos.get(bidx.trs[tr.m_Father.path_id].m_GameObject.path_id, "") if (tr and tr.m_Father.path_id in bidx.trs) else ""
                if pn != pfilter:
                    continue
            mh = MeshHandler(m)
            mh.process()
            if mh.m_Vertices:
                cands.append((len(mh.m_Vertices), m, smr))
        if not cands:
            print(f"  [WARN] {rig_id}: skinned part '{mname}' not found in {part['bundle'][:10]}")
            continue
        cands.sort(key=lambda x: x[0], reverse=True)
        mesh_obj, smr = cands[0][1], cands[0][2]
        bone_tr_ids = [bp.path_id for bp in smr.m_Bones]
        if len(mesh_obj.m_BindPose or []) != len(bone_tr_ids):
            print(f"  [WARN] {rig_id}: bindpose mismatch on '{mname}'")
            continue

        if p_idx == 0:
            # Build unified skeleton tree (ancestors + joints) in topological parent-before-child order
            needed: set[int] = set()
            for tid in bone_tr_ids:
                cur = tid
                while cur and cur in bidx.trs and cur not in needed:
                    needed.add(cur)
                    cur = bidx.trs[cur].m_Father.path_id

            # Topological order so every parent has index < child
            ordered: list[int] = []
            visited: set[int] = set()

            def dfs_add(tid: int) -> None:
                if tid in visited or tid not in needed:
                    return
                f = bidx.trs[tid].m_Father.path_id
                if f in needed:
                    dfs_add(f)
                visited.add(tid)
                ordered.append(tid)

            for tid in sorted(needed):
                dfs_add(tid)

            for tid in ordered:
                tr = bidx.trs[tid]
                nm = bidx.gos.get(tr.m_GameObject.path_id, f"bone_{tid}")
                p, r, s = tr.m_LocalPosition, tr.m_LocalRotation, tr.m_LocalScale
                parent_idx = tr_to_bone.get(tr.m_Father.path_id, -1)
                idx = len(bones_out)
                tr_to_bone[tid] = idx
                bone_name_to_idx[nm] = idx
                bones_out.append({
                    "name": nm,
                    "parent": parent_idx,
                    "pos": _mirror_vec3(p.x, p.y, p.z),
                    "quat": _mirror_quat(r.x, r.y, r.z, r.w),
                    "scale": [float(s.x), float(s.y), float(s.z)],
                    "ibm": _mat4_to_godot_12(np.eye(4)),
                    "is_joint": False,
                })

            # Attach IBMs and repair rest pose if Unity prefab had a posed skeleton
            joint_indices = [tr_to_bone[tid] for tid in bone_tr_ids]
            ibms = [_unity_mat4_to_godot_row(bp) for bp in mesh_obj.m_BindPose]

            def world_m(bi: int) -> np.ndarray:
                b = bones_out[bi]
                m = _trs_to_mat4(b["pos"], b["quat"], b["scale"])
                p = b["parent"]
                while p >= 0:
                    pb = bones_out[p]
                    m = _trs_to_mat4(pb["pos"], pb["quat"], pb["scale"]) @ m
                    p = pb["parent"]
                return m

            max_err = max(float(np.abs(world_m(bi) @ ibms[ji] - np.eye(4)).max()) for ji, bi in enumerate(joint_indices))
            if max_err > 0.01:
                jset = set(joint_indices)
                jworld = {bi: np.linalg.inv(ibms[ji]) for ji, bi in enumerate(joint_indices)}
                # Preserve non-joint ancestor transforms (e.g. Deer/Wolf/Fox CG bone) so Generic
                # clips authored in Unity parent space keep their exact coordinate frame.
                def resolved_world(bi: int) -> np.ndarray:
                    if bi < 0:
                        return np.eye(4, dtype=np.float64)
                    if bi in jworld:
                        return jworld[bi]
                    b = bones_out[bi]
                    return resolved_world(b["parent"]) @ _trs_to_mat4(b["pos"], b["quat"], b["scale"])

                for bi in joint_indices:
                    p = bones_out[bi]["parent"]
                    lm = np.linalg.inv(resolved_world(p)) @ jworld[bi]
                    t, q, s = _mat4_to_trs(lm)
                    bones_out[bi]["pos"] = t
                    bones_out[bi]["quat"] = q
                    bones_out[bi]["scale"] = s

            for ji, bi in enumerate(joint_indices):
                bones_out[bi]["ibm"] = _mat4_to_godot_12(ibms[ji])
                bones_out[bi]["is_joint"] = True

            # Remap local mesh joint slot [0..K-1] -> unified skeleton bone index [0..N-1]
            remap = np.array(joint_indices, dtype=np.uint16)
        else:
            # Map this modular part's bones by name into master skeleton indices!
            src_names = [bidx.gos.get(bidx.trs[tid].m_GameObject.path_id, "") if tid in bidx.trs else "" for tid in bone_tr_ids]
            remap = np.array([bone_name_to_idx.get(nm, 0) for nm in src_names], dtype=np.uint16)

        part_name = str(part.get("node_name", mname))
        mesh_key = f"rig_mesh/{rig_id}/{part_name}"
        lms_blob = _pack_skinned_lms1(mesh_obj, remap, len(bone_tr_ids))
        w_anim.add(mesh_key, lms_blob, lpk.KIND_MESH, compress=True, dedup=True)

        tx_spec = part.get("texture", {})
        tk = ""
        tint = None
        if isinstance(tx_spec, dict):
            tb = tx_spec.get("bundle", "")
            tn = tx_spec.get("name", "")
            if tb and tn:
                tk = get_bidx(tb).tex_keys.get(tn, "")
            if not tk and tn:
                tk = tex_by_name.get(tn, "")
            if "mask_tint" in tx_spec:
                tint = tx_spec["mask_tint"]["color"]

        parts_out.append({
            "name": part_name,
            "mesh_key": mesh_key,
            "tex_key": tk,
            "tint": tint,
            "default_visible": (p_idx < 5) if rig_id == "survivor" else True,
        })

    # Round bone rest transforms for tiny JSON
    for b in bones_out:
        b["pos"] = [round(v, 5) for v in b["pos"]]
        b["quat"] = [round(v, 5) for v in b["quat"]]
        b["scale"] = [round(v, 4) for v in b["scale"]]

    # Decode animations
    clips_out: dict[str, str] = {}
    anim_specs = target.get("animations", [])
    avatar_spec = target.get("avatar")
    if anim_specs and avatar_spec and bones_out:
        av_env = get_env(avatar_spec["bundle"])
        avatar_tt = find_avatar_typetree(
            av_env,
            bone_needle=avatar_spec.get("bone_needle", "M_spine_1_jnt"),
            name_hint=avatar_spec.get("name_hint"),
        )
        for a in anim_specs:
            try:
                clip_env = get_env(a["bundle"])
                clip_tt = find_clip_typetree(clip_env, a["clip"])
                times, rtr, ttr = decode_humanoid_clip_for_glb(
                    clip_tt=clip_tt,
                    avatar_tt=avatar_tt,
                    node_name_to_idx=bone_name_to_idx,
                    fps=float(a.get("fps", 24.0)),
                    strip_root_xz=bool(a.get("strip_root_xz", True)),
                )
                if rtr:
                    ckey = f"anim/{rig_id}/{a['name']}"
                    w_anim.add(ckey, _pack_lan1(times, rtr, ttr), lpk.KIND_ANIM, compress=True, dedup=False)
                    clips_out[a["name"]] = ckey
            except Exception as exc:
                print(f"  [WARN] {rig_id} clip '{a['name']}' ({a['clip']}): {exc}")

    # Identify weapon socket bone (right hand) and backpack socket bone (upper spine)
    hand_bone = ""
    for cand in ("R_arm_3_jnt", "R_hand_1_jnt", "R_weapon_jnt", "R_hand_jnt", "mixamorig:RightHand", "Hand_R"):
        if cand in bone_name_to_idx:
            hand_bone = cand
            break
    back_bone = ""
    for cand in ("M_spine_3_jnt", "M_spine_2_jnt"):
        if cand in bone_name_to_idx:
            back_bone = cand
            break

    rig_spec = {
        "rig_id": rig_id,
        "bones": bones_out,
        "parts": parts_out,
        "clips": clips_out,
        "hand_bone": hand_bone,
        "back_bone": back_bone,
    }
    w_anim.add(f"rig/{rig_id}", json.dumps(rig_spec, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
    print(f"  [RIG] {rig_id:20s}: bones={len(bones_out):2d} parts={len(parts_out):2d} clips={len(clips_out):2d} hand='{hand_bone}'")
    return rig_spec


def _pptr_resolve_cab(sf: Any, pptr: Any) -> tuple[str, int]:
    if pptr is None or int(getattr(pptr, "path_id", 0) or 0) == 0:
        return ("", 0)
    fid = int(getattr(pptr, "file_id", 0) or 0)
    pid = int(getattr(pptr, "path_id", 0) or 0)
    if fid == 0:
        return (sf.name, pid)
    exts = getattr(sf, "externals", [])
    if 0 <= fid - 1 < len(exts):
        return (exts[fid - 1].path.split("/")[-1], pid)
    return ("", 0)


def _build_prefab_rig(
    rig_id: str,
    prefab_bundle: str,
    root_name: str,
    anim_mode: str,  # "generic" or "humanoid"
    anim_specs: list[dict[str, Any]],
    avatar_spec: dict[str, Any] | None,
    get_env: Any,
    cab_to_bundle: dict[str, str],
    w_anim: lpk.LpkWriter,
) -> dict[str, Any]:
    """Builds a full skinned rig directly from an APK prefab (supports cross-bundle meshes & Generic/Humanoid clips)."""
    env = get_env(prefab_bundle)
    objs = {o.path_id: o for o in env.objects}
    gos = {o.path_id: o.read() for o in env.objects if o.type.name == "GameObject"}
    trs = {o.path_id: o.read() for o in env.objects if o.type.name == "Transform"}

    root_pid = None
    for pid, tr in trs.items():
        if tr.m_Father.path_id == 0 and gos[tr.m_GameObject.path_id].m_Name == root_name:
            root_pid = pid
            break
    if root_pid is None:
        print(f"  [WARN] prefab rig '{rig_id}': root '{root_name}' not found in {prefab_bundle[:12]}")
        return {"rig_id": rig_id, "bones": [], "parts": [], "clips": {}}

    # Collect active SkinnedMeshRenderers inside subtree
    smr_objs: list[tuple[str, Any, Any]] = []
    avatar_tt_local: dict[str, Any] | None = None

    def walk_find(pid: int, is_root: bool = False) -> None:
        nonlocal avatar_tt_local
        go = gos[trs[pid].m_GameObject.path_id]
        if not is_root and not getattr(go, "m_IsActive", True):
            return
        for c in go.m_Component:
            co = objs.get(c.component.path_id)
            if not co:
                continue
            if co.type.name == "SkinnedMeshRenderer":
                sd = co.read()
                if len(sd.m_Bones) > 0:
                    smr_objs.append((go.m_Name, co, sd))
            elif co.type.name == "Animator" and avatar_tt_local is None:
                ad = co.read()
                ac, ap = _pptr_resolve_cab(co.assets_file, ad.m_Avatar)
                if ap != 0:
                    ab = cab_to_bundle.get(ac, prefab_bundle)
                    for ao in get_env(ab).objects:
                        if ao.path_id == ap and ao.type.name == "Avatar":
                            try:
                                avatar_tt_local = ao.read_typetree()
                            except Exception:
                                pass
                            break
        for ch in trs[pid].m_Children:
            if ch.path_id in trs:
                walk_find(ch.path_id, False)

    walk_find(root_pid, True)
    if not smr_objs:
        print(f"  [WARN] prefab rig '{rig_id}': no SMRs under '{root_name}'")
        return {"rig_id": rig_id, "bones": [], "parts": [], "clips": {}}

    bones_out: list[dict[str, Any]] = []
    bone_paths: list[str] = []
    bone_name_to_idx: dict[str, int] = {}
    tr_to_bone: dict[int, int] = {}
    parts_out: list[dict[str, Any]] = []

    for p_idx, (go_nm, co, smr) in enumerate(smr_objs):
        mc, mp = _pptr_resolve_cab(co.assets_file, smr.m_Mesh)
        if mp == 0:
            continue
        mb = cab_to_bundle.get(mc, prefab_bundle)
        mesh_obj = None
        for mo in get_env(mb).objects:
            if mo.path_id == mp and mo.type.name == "Mesh":
                mesh_obj = mo.read()
                break
        if mesh_obj is None:
            continue
        bone_tr_ids = [bp.path_id for bp in smr.m_Bones]
        if len(mesh_obj.m_BindPose or []) != len(bone_tr_ids):
            continue

        if p_idx == 0:
            needed: set[int] = set()
            for tid in bone_tr_ids:
                cur = tid
                while cur and cur in trs and cur not in needed:
                    needed.add(cur)
                    cur = trs[cur].m_Father.path_id
            ordered: list[int] = []
            visited: set[int] = set()

            def dfs_add(tid: int) -> None:
                if tid in visited or tid not in needed:
                    return
                f = trs[tid].m_Father.path_id
                if f in needed:
                    dfs_add(f)
                visited.add(tid)
                ordered.append(tid)

            for tid in sorted(needed):
                dfs_add(tid)

            for tid in ordered:
                tr = trs[tid]
                nm = gos[tr.m_GameObject.path_id].m_Name
                p, r, s = tr.m_LocalPosition, tr.m_LocalRotation, tr.m_LocalScale
                parent_idx = tr_to_bone.get(tr.m_Father.path_id, -1)
                idx = len(bones_out)
                tr_to_bone[tid] = idx
                bone_name_to_idx[nm] = idx
                full_p = nm if parent_idx < 0 else (bone_paths[parent_idx] + "/" + nm)
                bone_paths.append(full_p)
                bones_out.append({
                    "name": nm,
                    "parent": parent_idx,
                    "pos": _mirror_vec3(p.x, p.y, p.z),
                    "quat": _mirror_quat(r.x, r.y, r.z, r.w),
                    "scale": [float(s.x), float(s.y), float(s.z)],
                    "ibm": _mat4_to_godot_12(np.eye(4)),
                    "is_joint": False,
                })

            joint_indices = [tr_to_bone[tid] for tid in bone_tr_ids]
            ibms = [_unity_mat4_to_godot_row(bp) for bp in mesh_obj.m_BindPose]

            def world_m(bi: int) -> np.ndarray:
                b = bones_out[bi]
                m = _trs_to_mat4(b["pos"], b["quat"], b["scale"])
                p = b["parent"]
                while p >= 0:
                    pb = bones_out[p]
                    m = _trs_to_mat4(pb["pos"], pb["quat"], pb["scale"]) @ m
                    p = pb["parent"]
                return m

            max_err = max(float(np.abs(world_m(bi) @ ibms[ji] - np.eye(4)).max()) for ji, bi in enumerate(joint_indices))
            if max_err > 0.01:
                jset = set(joint_indices)
                jworld = {bi: np.linalg.inv(ibms[ji]) for ji, bi in enumerate(joint_indices)}
                # Preserve non-joint ancestor transforms (e.g. Deer/Wolf/Fox CG bone) so Generic
                # clips authored in Unity parent space keep their exact coordinate frame.
                def resolved_world(bi: int) -> np.ndarray:
                    if bi < 0:
                        return np.eye(4, dtype=np.float64)
                    if bi in jworld:
                        return jworld[bi]
                    b = bones_out[bi]
                    return resolved_world(b["parent"]) @ _trs_to_mat4(b["pos"], b["quat"], b["scale"])

                for bi in joint_indices:
                    p = bones_out[bi]["parent"]
                    lm = np.linalg.inv(resolved_world(p)) @ jworld[bi]
                    t, q, s = _mat4_to_trs(lm)
                    bones_out[bi]["pos"] = t
                    bones_out[bi]["quat"] = q
                    bones_out[bi]["scale"] = s

            for ji, bi in enumerate(joint_indices):
                bones_out[bi]["ibm"] = _mat4_to_godot_12(ibms[ji])
                bones_out[bi]["is_joint"] = True
            remap = np.array(joint_indices, dtype=np.uint16)
        else:
            src_names = [gos[trs[tid].m_GameObject.path_id].m_Name if tid in trs else "" for tid in bone_tr_ids]
            remap = np.array([bone_name_to_idx.get(nm, 0) for nm in src_names], dtype=np.uint16)

        part_name = f"{go_nm}_{p_idx}" if any(pt["name"] == go_nm for pt in parts_out) else go_nm
        mesh_key = f"rig_mesh/{rig_id}/{part_name}"
        lms_blob = _pack_skinned_lms1(mesh_obj, remap, len(bone_tr_ids))
        w_anim.add(mesh_key, lms_blob, lpk.KIND_MESH, compress=True, dedup=True)

        mat_key = ""
        if smr.m_Materials:
            matc, matp = _pptr_resolve_cab(co.assets_file, smr.m_Materials[0])
            if matp != 0:
                mat_key = f"{matc}:{matp}"
        parts_out.append({
            "name": part_name,
            "mesh_key": mesh_key,
            "mat_key": mat_key,
            "tex_key": "",
            "tint": None,
            "default_visible": True,
        })

    for b in bones_out:
        b["pos"] = [round(v, 5) for v in b["pos"]]
        b["quat"] = [round(v, 5) for v in b["quat"]]
        b["scale"] = [round(v, 4) for v in b["scale"]]

    clips_out: dict[str, str] = {}
    av_tt = avatar_tt_local
    if anim_mode == "humanoid" and avatar_spec:
        av_tt = find_avatar_typetree(
            get_env(avatar_spec["bundle"]),
            bone_needle=avatar_spec.get("bone_needle", "M_spine_1_jnt"),
            name_hint=avatar_spec.get("name_hint"),
        )
    for a in anim_specs:
        try:
            clip_tt = find_clip_typetree(get_env(a["bundle"]), a["clip"])
            if anim_mode == "humanoid" and av_tt is not None:
                times, rtr, ttr = decode_humanoid_clip_for_glb(
                    clip_tt=clip_tt, avatar_tt=av_tt, node_name_to_idx=bone_name_to_idx,
                    fps=float(a.get("fps", 24.0)), strip_root_xz=bool(a.get("strip_root_xz", True)),
                )
            else:
                times, rtr, ttr = decode_generic_clip_for_rig(
                    clip_tt=clip_tt, bone_name_to_idx=bone_name_to_idx, bone_paths=bone_paths,
                    avatar_tt=av_tt, fps=float(a.get("fps", 24.0)), strip_root_xz=bool(a.get("strip_root_xz", True)),
                )
            if rtr:
                ckey = f"anim/{rig_id}/{a['name']}"
                w_anim.add(ckey, _pack_lan1(times, rtr, ttr), lpk.KIND_ANIM, compress=True, dedup=False)
                clips_out[a["name"]] = ckey
        except Exception as exc:
            print(f"  [WARN] {rig_id} clip '{a['name']}' ({a['clip']}): {exc}")

    rig_spec = {
        "rig_id": rig_id,
        "bones": bones_out,
        "parts": parts_out,
        "clips": clips_out,
        "hand_bone": "",
        "back_bone": "",
    }
    w_anim.add(f"rig/{rig_id}", json.dumps(rig_spec, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON, compress=True, dedup=False)
    print(f"  [RIG+] {rig_id:19s}: bones={len(bones_out):2d} parts={len(parts_out):2d} clips={len(clips_out):2d} mode={anim_mode}")
    return rig_spec


def main() -> None:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    tex_by_name: dict[str, str] = index.get("tex_by_name", {})

    raw_manifest = subprocess.check_output(["git", "show", "feat/v1-pine-grove:tools/extractor/manifest.json"]).decode()
    manifest = json.loads(raw_manifest)
    targets = [t for t in manifest["targets"] if t["kind"] == "glb_model" and t.get("skinned", False)]

    # Append authentic APK Chopper / ATV / Boat riding + Shotgun clips + Winter/Rad/CBRN armor sets to survivor rig!
    surv_target = next(t for t in targets if t["id"] == "survivor")
    _head_b = "598e5fae198fd134ef3b86f5dc427893.bundle"
    _torso_b = "9dfdb0bfb0d233854cc6f0bf6151a4db.bundle"
    _legs_b = "f482935ef1d34943f5bcf1e890a09c1a.bundle"
    _feet_b = "5e1e6a11a7d8bb659e43fb69f66af0ca.bundle"
    surv_target["parts"].extend([
        {"node_name": "ManWinter_Head", "mesh": "ManPolar0_Head_1", "bundle": _head_b, "texture": {"name": "polar0_man_head"}},
        {"node_name": "ManWinter_Torso", "mesh": "ManPolar0_Torso_1", "bundle": _torso_b, "texture": {"name": "polar0_man_torso"}},
        {"node_name": "ManWinter_Legs", "mesh": "ManPolar0_Legs_1", "bundle": _legs_b, "texture": {"name": "polar0_man_legs"}},
        {"node_name": "ManWinter_Feet", "mesh": "ManPolar0_Feet_1", "bundle": _feet_b, "texture": {"name": "polar0_man_feet"}},
        {"node_name": "ManRad_Head", "mesh": "ManAntiradSuit0_Head_1", "bundle": _head_b, "texture": {"name": "antiradsuit0_man_head"}},
        {"node_name": "ManRad_Torso", "mesh": "ManAntiradSuit0_Torso_1", "bundle": _torso_b, "texture": {"name": "antiradsuit0_man_torso"}},
        {"node_name": "ManRad_Legs", "mesh": "ManAntiradSuit0_Legs_1", "bundle": _legs_b, "texture": {"name": "antiradsuit0_man_legs"}},
        {"node_name": "ManRad_Feet", "mesh": "ManAntiradSuit0_Feet_1", "bundle": _feet_b, "texture": {"name": "antiradsuit0_man_feet"}},
        {"node_name": "ManCbrn_Head", "mesh": "ManAntiradSuit1_Head_1", "bundle": _head_b, "texture": {"name": "antiradsuit1_man_head"}},
        {"node_name": "ManCbrn_Torso", "mesh": "ManAntiradSuit1_Torso_1", "bundle": _torso_b, "texture": {"name": "antiradsuit1_man_torso"}},
        {"node_name": "ManCbrn_Legs", "mesh": "ManAntiradSuit1_Legs_1", "bundle": _legs_b, "texture": {"name": "antiradsuit1_man_legs"}},
        {"node_name": "ManCbrn_Feet", "mesh": "ManAntiradSuit1_Feet_1", "bundle": _feet_b, "texture": {"name": "antiradsuit1_man_feet"}},
    ])
    _veh_bundle = "b49927c39d5933b4b0a8ec471039ac33.bundle"
    surv_target["animations"].extend([
        {"name": "bike_stand", "bundle": _veh_bundle, "clip": "bike_stand", "strip_root_xz": False},
        {"name": "idle_bike", "bundle": _veh_bundle, "clip": "idle_bike", "strip_root_xz": False},
        {"name": "bike_forward_move", "bundle": _veh_bundle, "clip": "bike_forward_move", "strip_root_xz": False},
        {"name": "bike_reverse_move", "bundle": _veh_bundle, "clip": "bike_reverse_move", "strip_root_xz": False},
        {"name": "bike_in_left_drift", "bundle": _veh_bundle, "clip": "bike_in_left_drift", "strip_root_xz": False},
        {"name": "bike_in_right_drift", "bundle": _veh_bundle, "clip": "bike_in_right_drift", "strip_root_xz": False},
        {"name": "bike_stop", "bundle": _veh_bundle, "clip": "bike_stop", "strip_root_xz": False},
        {"name": "boat_loop", "bundle": _veh_bundle, "clip": "Boat_Loop", "strip_root_xz": False},
        {"name": "shotgun_idle", "bundle": _veh_bundle, "clip": "action_attack_shotgun_idle", "strip_root_xz": True},
        {"name": "shotgun_shoot", "bundle": _veh_bundle, "clip": "action_attack_shotgun_shooting", "strip_root_xz": True},
    ])

    # Append Bunker Alfa heavy enemies: Frenzied Giant & Blind One!
    fat_target = next(t for t in targets if t["id"] == "floater_bloater")
    targets.append({
        "id": "frenzied_giant",
        "skinned": True,
        "avatar": fat_target["avatar"],
        "animations": fat_target["animations"],
        "parts": [{
            "node_name": "ZombieFat_FusedGiant",
            "mesh": "ZombieFat_FusedGiant",
            "bundle": "dfe8d1385aedf291002dcb69d4ea0914.bundle",
            "texture": {"bundle": "dfe8d1385aedf291002dcb69d4ea0914.bundle", "name": "Zombie_Fat_FusedGiant"},
        }],
    })
    targets.append({
        "id": "blind_one",
        "skinned": True,
        "avatar": {
            "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle",
            "bone_needle": "spine",
            "name_hint": "Zombie_Tank@movement_idleAvatar",
        },
        "animations": [
            {"name": "idle", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "movement_idle"},
            {"name": "walk", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "movement_walk"},
            {"name": "run", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "movement_run"},
            {"name": "charge", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "action_tank_charge"},
            {"name": "charge_hit", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "action_tank_charge_hit"},
            {"name": "stun", "bundle": "95f787a67c147eb57ad487b7b5c549d8.bundle", "clip": "action_tank_stun"},
        ],
        "parts": [{
            "node_name": "BlindZombieCut",
            "mesh": "BlindZombieCut",
            "bundle": "dfe8d1385aedf291002dcb69d4ea0914.bundle",
            "texture": {"bundle": "81860b3f63ba84db05a3f76f27b6772c.bundle", "name": "ZombieTank_Blind"},
        }],
    })

    w_anim = lpk.LpkWriter(PACKS_DIR / "anims.ldoepak", zstd_level=6)
    rig_ids: list[str] = []

    with zipfile.ZipFile(APK_PATH, "r") as zf:
        env_cache: dict[str, Any] = {}
        bidx_cache: dict[str, BundleIndex] = {}

        def get_env(bname: str) -> Any:
            if bname not in env_cache:
                env_cache[bname] = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            return env_cache[bname]

        def get_bidx(bname: str) -> BundleIndex:
            if bname not in bidx_cache:
                bidx_cache[bname] = BundleIndex(get_env(bname))
            return bidx_cache[bname]

        for t in targets:
            spec = _build_rig(t["id"], t, get_bidx, get_env, tex_by_name, w_anim)
            if spec["bones"]:
                rig_ids.append(t["id"])

        # Compile real APK Wildlife, Companion Dog, Bear & Specialized Zombie rigs (replacing all BoxMesh proxies!)
        cab2b: dict[str, str] = index.get("cab_to_bundle", {})
        roam_target = next(t for t in targets if t["id"] == "roaming_zombie")
        prefab_rigs: list[tuple[str, str, str, str, list[dict[str, Any]], dict[str, Any] | None]] = [
            (
                "deer", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Deer", "generic",
                [
                    {"name": "idle", "bundle": "ccdb811662fb6df409d840db17cd8a5a.bundle", "clip": "movement_stand"},
                    {"name": "walk", "bundle": "ccdb811662fb6df409d840db17cd8a5a.bundle", "clip": "movement_walk"},
                    {"name": "run", "bundle": "ccdb811662fb6df409d840db17cd8a5a.bundle", "clip": "movement_run"},
                    {"name": "eat", "bundle": "ccdb811662fb6df409d840db17cd8a5a.bundle", "clip": "action_eat"},
                    {"name": "attack", "bundle": "ccdb811662fb6df409d840db17cd8a5a.bundle", "clip": "action_attack"},
                ],
                None,
            ),
            (
                "wolf", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Wolf", "generic",
                [
                    {"name": "idle", "bundle": "86679562f9b35a4759d298bb586ffe39.bundle", "clip": "movement_idle"},
                    {"name": "walk", "bundle": "38c048252fc1cd332b72adeb30edd22e.bundle", "clip": "movement_walk"},
                    {"name": "run", "bundle": "38c048252fc1cd332b72adeb30edd22e.bundle", "clip": "movement_run"},
                    {"name": "attack", "bundle": "e331ee692f28f30ed10845fa3f0aa6e0.bundle", "clip": "attack_claw"},
                    {"name": "eat", "bundle": "157c6a27daef4f92e55918f4137ebcff.bundle", "clip": "wolf_action_eat"},
                ],
                None,
            ),
            (
                "fox", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Fox", "generic",
                [
                    {"name": "idle", "bundle": "86679562f9b35a4759d298bb586ffe39.bundle", "clip": "movement_idle"},
                    {"name": "walk", "bundle": "38c048252fc1cd332b72adeb30edd22e.bundle", "clip": "movement_walk"},
                    {"name": "run", "bundle": "38c048252fc1cd332b72adeb30edd22e.bundle", "clip": "movement_run"},
                ],
                None,
            ),
            (
                "dog", "17f4e3e24b7883adfcbc4d6ce87e0fc2.bundle", "Dog", "generic",
                [
                    {"name": "idle", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "movement_default_idle"},
                    {"name": "walk", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "movement_default_walk"},
                    {"name": "run", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "movement_default_run"},
                    {"name": "attack", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "action_attack_1"},
                    {"name": "sit", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "action_sit_idle"},
                    {"name": "rest", "bundle": "5d91e42c620e9cbaaad753937e3260a9.bundle", "clip": "action_rest_idle"},
                ],
                None,
            ),
            (
                "bear", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Bear", "generic",
                [],
                None,
            ),
            (
                "riot_zombie", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Zombie_Common_Police_Shield", "humanoid",
                roam_target["animations"], roam_target["avatar"],
            ),
            (
                "police_zombie", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Zombie_Common_Police", "humanoid",
                roam_target["animations"], roam_target["avatar"],
            ),
            (
                "liquidator", "dfe8d1385aedf291002dcb69d4ea0914.bundle", "Zombie_Fat_LiquidatorRig", "humanoid",
                fat_target["animations"], fat_target["avatar"],
            ),
        ]
        for rid, pb, rnm, amode, aspecs, avspec in prefab_rigs:
            spec = _build_prefab_rig(rid, pb, rnm, amode, aspecs, avspec, get_env, cab2b, w_anim)
            if spec["bones"]:
                rig_ids.append(rid)

    st = w_anim.close()
    index["stats"]["anims"] = st
    index["rigs"] = rig_ids
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[RIGS DONE] {len(rig_ids)} rigs, {st['entries']} entries -> packs/anims.ldoepak ({st['pack_bytes']/1024/1024:.2f} MB!) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
