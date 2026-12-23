from __future__ import annotations

import math
import struct
from typing import Any

import numpy as np

# Exact Unity HumanTrait 55 body muscles (attribute = 42 + muscle_idx) mapped to
# (HumanBodyBone index in m_HumanBoneIndex, local muscle axis 0=X, 1=Y, 2=Z).
# Order matches Unity's HumanTrait.MuscleName[0..54].
BODY_MUSCLE_MAP: list[tuple[int, int]] = [
    # BodyDoF (0..8): Spine(7), Chest(8), UpperChest(9)
    (7, 2), (7, 1), (7, 0),
    (8, 2), (8, 1), (8, 0),
    (9, 2), (9, 1), (9, 0),
    # HeadDoF (9..20): Neck(10), Head(11), LeftEye(22), RightEye(23), Jaw(24)
    (10, 2), (10, 1), (10, 0),
    (11, 2), (11, 1), (11, 0),
    (22, 2), (22, 1),
    (23, 2), (23, 1),
    (24, 2), (24, 1),
    # LeftLegDoF (21..28): LUpperLeg(1), LLowerLeg(3), LFoot(5), LToes(20)
    (1, 2), (1, 1), (1, 0),
    (3, 2), (3, 0),
    (5, 2), (5, 1),
    (20, 2),
    # RightLegDoF (29..36): RUpperLeg(2), RLowerLeg(4), RFoot(6), RToes(21)
    (2, 2), (2, 1), (2, 0),
    (4, 2), (4, 0),
    (6, 2), (6, 1),
    (21, 2),
    # LeftArmDoF (37..45): LShoulder(12), LUpperArm(14), LLowerArm(16), LHand(18)
    (12, 2), (12, 1),
    (14, 2), (14, 1), (14, 0),
    (16, 2), (16, 0),
    (18, 2), (18, 1),
    # RightArmDoF (46..54): RShoulder(13), RUpperArm(15), RLowerArm(17), RHand(19)
    (13, 2), (13, 1),
    (15, 2), (15, 1), (15, 0),
    (17, 2), (17, 0),
    (19, 2), (19, 1),
]

BONE_ALIAS_FALLBACKS: dict[str, str] = {
    "L_foot_1_jnt": "L_leg_4_jnt",
    "R_foot_1_jnt": "R_leg_4_jnt",
}


def qmul(a: np.ndarray, b: np.ndarray) -> np.ndarray:
    ax, ay, az, aw = a
    bx, by, bz, bw = b
    return np.array(
        [
            aw * bx + ax * bw + ay * bz - az * by,
            aw * by - ax * bz + ay * bw + az * bx,
            aw * bz + ax * by - ay * bx + az * bw,
            aw * bw - ax * bx - ay * by - az * bz,
        ],
        dtype=np.float64,
    )


def qinv(q: np.ndarray) -> np.ndarray:
    n2 = float(np.dot(q, q))
    if n2 < 1e-12:
        return np.array([0.0, 0.0, 0.0, 1.0], dtype=np.float64)
    return np.array([-q[0], -q[1], -q[2], q[3]], dtype=np.float64) / n2


def qnorm(q: np.ndarray) -> np.ndarray:
    n = float(np.linalg.norm(q))
    if n < 1e-12:
        return np.array([0.0, 0.0, 0.0, 1.0], dtype=np.float64)
    return q / n


def qrot_vec(q: np.ndarray, v: np.ndarray) -> np.ndarray:
    qv = np.array([v[0], v[1], v[2], 0.0], dtype=np.float64)
    res = qmul(qmul(q, qv), qinv(q))
    return res[:3]


def qaxis(axis: tuple[float, float, float], rad: float) -> np.ndarray:
    h = 0.5 * rad
    s = math.sin(h)
    return np.array([axis[0] * s, axis[1] * s, axis[2] * s, math.cos(h)], dtype=np.float64)


def qslerp_identity(q: np.ndarray, t: float) -> np.ndarray:
    qn = qnorm(q)
    if qn[3] < 0.0:
        qn = -qn
    w = max(-1.0, min(1.0, float(qn[3])))
    half_ang = math.acos(w)
    if half_ang < 1e-6:
        return np.array([0.0, 0.0, 0.0, 1.0], dtype=np.float64)
    s = math.sin(half_ang)
    axis = qn[:3] / s
    new_h = half_ang * t
    ns = math.sin(new_h)
    return np.array([axis[0] * ns, axis[1] * ns, axis[2] * ns, math.cos(new_h)], dtype=np.float64)


def q_swing_twist(rx: float, ry: float, rz: float) -> np.ndarray:
    # Unity Mecanim DoFToQuaternion: Swing(0, ry, rz) * Twist(rx, 0, 0)
    ang = math.hypot(ry, rz)
    if ang > 1e-8:
        qs = qaxis((0.0, ry / ang, rz / ang), ang)
    else:
        qs = np.array([0.0, 0.0, 0.0, 1.0], dtype=np.float64)
    qt = qaxis((1.0, 0.0, 0.0), rx)
    return qnorm(qmul(qs, qt))


def mirror_vec3_unity_to_gltf(v: np.ndarray) -> np.ndarray:
    return np.array([-v[0], v[1], v[2]], dtype=np.float32)


def mirror_quat_unity_to_gltf(q: np.ndarray) -> np.ndarray:
    mq = np.array([q[0], -q[1], -q[2], q[3]], dtype=np.float64)
    mq = qnorm(mq)
    return mq.astype(np.float32)


def parse_streamed_clip(raw_u32: list[int]) -> list[tuple[float, list[tuple[int, tuple[float, float, float, float]]]]]:
    frames: list[tuple[float, list[tuple[int, tuple[float, float, float, float]]]]] = []
    i = 0
    n = len(raw_u32)
    while i + 2 <= n:
        ft = struct.unpack("<f", struct.pack("<I", raw_u32[i]))[0]
        cnt = int(raw_u32[i + 1])
        i += 2
        keys: list[tuple[int, tuple[float, float, float, float]]] = []
        for _ in range(cnt):
            if i + 5 > n:
                break
            idx = int(raw_u32[i])
            c = struct.unpack("<4f", struct.pack("<4I", raw_u32[i + 1], raw_u32[i + 2], raw_u32[i + 3], raw_u32[i + 4]))
            i += 5
            keys.append((idx, c))
        frames.append((ft, keys))
    return frames


def sample_muscle_clip(clip_tt: dict[str, Any], fps: float = 24.0) -> tuple[np.ndarray, list[dict[int, float]]]:
    mc = clip_tt["m_MuscleClip"]
    start_t = float(mc.get("m_StartTime", 0.0))
    stop_t = float(mc.get("m_StopTime", 0.0))
    dur = max(stop_t - start_t, 1.0 / fps)

    n_frames = max(2, int(round(dur * fps)) + 1)
    times = np.linspace(0.0, dur, n_frames, dtype=np.float32)

    cd = mc["m_Clip"]["data"]
    sc = cd["m_StreamedClip"]
    dc = cd["m_DenseClip"]
    cc = cd["m_ConstantClip"]

    n_s = int(sc.get("curveCount", 0))
    n_d = int(dc.get("m_CurveCount", 0))
    c_data = cc.get("data", [])
    n_c = len(c_data)
    total_curves = n_s + n_d + n_c

    streamed_frames = parse_streamed_clip(sc.get("data", []))
    gb = clip_tt["m_ClipBindingConstant"]["genericBindings"]
    dense_fc = int(dc.get("m_FrameCount", 0))
    dense_sr = float(dc.get("m_SampleRate", 30.0))
    dense_bt = float(dc.get("m_BeginTime", 0.0))
    dense_arr = dc.get("m_SampleArray", [])

    active: dict[int, tuple[float, tuple[float, float, float, float]]] = {}
    sf_cursor = 0
    n_sf = len(streamed_frames)

    samples: list[dict[int, float]] = []
    for t_rel in times:
        t = start_t + float(t_rel)
        while sf_cursor < n_sf:
            ft, keys = streamed_frames[sf_cursor]
            if ft <= t or not active:
                for idx, c in keys:
                    active[idx] = (ft, c)
                sf_cursor += 1
            else:
                break

        vals = np.zeros(total_curves, dtype=np.float64)
        for idx, (ft, c) in active.items():
            if idx < n_s:
                dt = max(0.0, t - ft) if ft > -1e30 else 0.0
                vals[idx] = ((c[0] * dt + c[1]) * dt + c[2]) * dt + c[3]

        if n_d > 0 and dense_fc > 0:
            f_pos = max(0.0, (t - dense_bt) * dense_sr)
            f0 = min(int(math.floor(f_pos)), dense_fc - 1)
            f1 = min(f0 + 1, dense_fc - 1)
            alpha = (f_pos - f0) if f1 > f0 else 0.0
            base0 = f0 * n_d
            base1 = f1 * n_d
            for k in range(n_d):
                vals[n_s + k] = dense_arr[base0 + k] * (1.0 - alpha) + dense_arr[base1 + k] * alpha

        for k in range(n_c):
            vals[n_s + n_d + k] = float(c_data[k])

        frame_attrs: dict[int, float] = {}
        for ci, b in enumerate(gb):
            if ci < total_curves and int(b.get("typeID", 0)) == 95:
                frame_attrs[int(b["attribute"])] = float(vals[ci])
        samples.append(frame_attrs)

    return times, samples


def find_avatar_typetree(env: Any, bone_needle: str = "M_spine_1_jnt", name_hint: str | None = None) -> dict[str, Any]:
    fallback: dict[str, Any] | None = None
    for obj in env.objects:
        if obj.type.name != "Avatar":
            continue
        tt = obj.read_typetree()
        tos = dict(tt.get("m_TOS", []))
        if not any(bone_needle in v for v in tos.values()):
            continue
        if name_hint and name_hint in tt.get("m_Name", ""):
            return tt
        if fallback is None:
            fallback = tt
    if fallback is None:
        raise RuntimeError(f"No matching Avatar containing '{bone_needle}' found")
    return fallback


def find_clip_typetree(env: Any, clip_name: str) -> dict[str, Any]:
    for obj in env.objects:
        if obj.type.name != "AnimationClip":
            continue
        tt = obj.read_typetree()
        if tt.get("m_Name") == clip_name:
            return tt
    raise RuntimeError(f"AnimationClip '{clip_name}' not found")


def decode_humanoid_clip_for_glb(
    clip_tt: dict[str, Any],
    avatar_tt: dict[str, Any],
    node_name_to_idx: dict[str, int],
    fps: float = 24.0,
    strip_root_xz: bool = True,
) -> tuple[np.ndarray, dict[int, np.ndarray], dict[int, np.ndarray]]:
    """Decode a Unity Humanoid MuscleClip using an Avatar into glTF node rotation/translation tracks.

    Returns:
        times: (N,) float32 timestamps
        rot_tracks: dict[node_idx, (N, 4) float32 glTF XYZW quaternions]
        trans_tracks: dict[node_idx, (N, 3) float32 glTF XYZ translations]
    """
    hum = avatar_tt["m_Avatar"]["m_Human"]["data"]
    skel = hum["m_Skeleton"]["data"]
    pose_x = hum["m_SkeletonPose"]["data"]["m_X"]
    hb_indices = hum["m_HumanBoneIndex"]
    axes_arr = skel["m_AxesArray"]
    nodes = skel["m_Node"]
    skel_ids = skel["m_ID"]
    tos = dict(avatar_tt["m_TOS"])

    scale = float(hum.get("m_Scale", 1.0))
    root_x = hum["m_RootX"]
    root_t = np.array([root_x["t"]["x"], root_x["t"]["y"], root_x["t"]["z"]], dtype=np.float64)
    root_q = qnorm(np.array([root_x["q"]["x"], root_x["q"]["y"], root_x["q"]["z"], root_x["q"]["w"]], dtype=np.float64))

    # Map HumanBone index -> (glb_node_idx, axes_dict, rest_t, rest_q)
    hb_info: dict[int, tuple[int, dict[str, Any], np.ndarray, np.ndarray]] = {}
    for hb_i, sk_i in enumerate(hb_indices):
        if sk_i < 0 or sk_i >= len(nodes):
            continue
        short_name = tos.get(skel_ids[sk_i], "").split("/")[-1]
        glb_idx = node_name_to_idx.get(short_name)
        if glb_idx is None and short_name in BONE_ALIAS_FALLBACKS:
            glb_idx = node_name_to_idx.get(BONE_ALIAS_FALLBACKS[short_name])
        if glb_idx is None:
            continue
        ax_i = int(nodes[sk_i]["m_AxesId"])
        ax = axes_arr[ax_i] if 0 <= ax_i < len(axes_arr) else None
        px = pose_x[sk_i]
        rt = np.array([px["t"]["x"], px["t"]["y"], px["t"]["z"]], dtype=np.float64)
        rq = qnorm(np.array([px["q"]["x"], px["q"]["y"], px["q"]["z"], px["q"]["w"]], dtype=np.float64))
        hb_info[hb_i] = (glb_idx, ax, rt, rq)

    times, samples = sample_muscle_clip(clip_tt, fps=fps)
    n_frames = len(times)

    rot_tracks_raw: dict[int, list[np.ndarray]] = {}
    trans_tracks_raw: dict[int, list[np.ndarray]] = {}

    # Compute frame-0 root XZ anchor if stripping root drift for in-place locomotion/actions
    anchor_xz = np.array([0.0, 0.0], dtype=np.float64)
    if strip_root_xz and samples:
        anchor_xz[0] = samples[0].get(7, 0.0) * scale
        anchor_xz[1] = samples[0].get(9, 0.0) * scale

    for frame in samples:
        # 1. Gather muscle values per human bone (hb >= 1) first so Hips can compensate
        #    for Unity's BodyQ being the center-of-mass torso orientation (Hips + Spine + Chest).
        bone_muscles: dict[int, list[float]] = {}
        for m_idx, (hb_i, axis_i) in enumerate(BODY_MUSCLE_MAP):
            if hb_i not in hb_info:
                continue
            val = frame.get(42 + m_idx)
            if val is None:
                continue
            vec = bone_muscles.setdefault(hb_i, [0.0, 0.0, 0.0])
            vec[axis_i] = val

        local_bone_quats: dict[int, np.ndarray] = {}
        for hb_i, m_vec in bone_muscles.items():
            glb_idx, ax, _, _ = hb_info[hb_i]
            if ax is None:
                continue
            pre = qnorm(np.array([ax["m_PreQ"]["x"], ax["m_PreQ"]["y"], ax["m_PreQ"]["z"], ax["m_PreQ"]["w"]], dtype=np.float64))
            post = qnorm(np.array([ax["m_PostQ"]["x"], ax["m_PostQ"]["y"], ax["m_PostQ"]["z"], ax["m_PostQ"]["w"]], dtype=np.float64))
            sgn = [float(ax["m_Sgn"]["x"]), float(ax["m_Sgn"]["y"]), float(ax["m_Sgn"]["z"])]
            lim_min = [float(ax["m_Limit"]["m_Min"]["x"]), float(ax["m_Limit"]["m_Min"]["y"]), float(ax["m_Limit"]["m_Min"]["z"])]
            lim_max = [float(ax["m_Limit"]["m_Max"]["x"]), float(ax["m_Limit"]["m_Max"]["y"]), float(ax["m_Limit"]["m_Max"]["z"])]

            angles = [0.0, 0.0, 0.0]
            for c in range(3):
                mv = m_vec[c]
                limit = lim_max[c] if mv >= 0.0 else -lim_min[c]
                angles[c] = mv * limit * sgn[c]

            q_m = q_swing_twist(angles[0], angles[1], angles[2])
            q_local_unity = qnorm(qmul(qmul(pre, q_m), qinv(post)))
            local_bone_quats[hb_i] = q_local_unity
            rot_tracks_raw.setdefault(glb_idx, []).append(mirror_quat_unity_to_gltf(q_local_unity))

        # 2. Hips (hb = 0) from BodyT (7..9) & BodyQ (10..13), removing upper-torso mass-average delta
        if 0 in hb_info:
            hips_glb, _, hips_rest_t, hips_rest_q = hb_info[0]
            bx = frame.get(7, root_t[0] / scale) * scale
            by = frame.get(8, root_t[1] / scale) * scale
            bz = frame.get(9, root_t[2] / scale) * scale
            if strip_root_xz:
                bx -= anchor_xz[0]
                bz -= anchor_xz[1]
            body_t = np.array([bx, by, bz], dtype=np.float64)
            body_q = qnorm(
                np.array(
                    [
                        frame.get(10, root_q[0]),
                        frame.get(11, root_q[1]),
                        frame.get(12, root_q[2]),
                        frame.get(13, root_q[3]),
                    ],
                    dtype=np.float64,
                )
            )
            q_torso_local = np.array([0.0, 0.0, 0.0, 1.0], dtype=np.float64)
            for spine_hb in (7, 8, 9):
                if spine_hb in local_bone_quats and spine_hb in hb_info:
                    _, _, _, s_rest_q = hb_info[spine_hb]
                    q_s_delta = qnorm(qmul(local_bone_quats[spine_hb], qinv(s_rest_q)))
                    q_torso_local = qnorm(qmul(q_torso_local, q_s_delta))
            q_torso_world = qnorm(qmul(qmul(hips_rest_q, q_torso_local), qinv(hips_rest_q)))
            q_torso_comp = qslerp_identity(q_torso_world, 0.50)

            q_delta = qnorm(qmul(qmul(body_q, qinv(root_q)), qinv(q_torso_comp)))
            q_hips_unity = qnorm(qmul(q_delta, hips_rest_q))
            t_hips_unity = body_t + qrot_vec(q_delta, hips_rest_t - root_t)

            rot_tracks_raw.setdefault(hips_glb, []).append(mirror_quat_unity_to_gltf(q_hips_unity))
            trans_tracks_raw.setdefault(hips_glb, []).append(mirror_vec3_unity_to_gltf(t_hips_unity))

    # Enforce quaternion sign continuity across frames (prevents slerp long-path flips)
    rot_tracks: dict[int, np.ndarray] = {}
    for node_idx, q_list in rot_tracks_raw.items():
        if len(q_list) != n_frames:
            continue
        arr = np.stack(q_list, axis=0).astype(np.float32)
        for k in range(1, n_frames):
            if float(np.dot(arr[k - 1], arr[k])) < 0.0:
                arr[k] = -arr[k]
        rot_tracks[node_idx] = arr

    trans_tracks: dict[int, np.ndarray] = {}
    for node_idx, t_list in trans_tracks_raw.items():
        if len(t_list) != n_frames:
            continue
        trans_tracks[node_idx] = np.stack(t_list, axis=0).astype(np.float32)

    return times, rot_tracks, trans_tracks


def _unity_path_crc32(path_str: str) -> int:
    import zlib
    return zlib.crc32(path_str.encode("utf-8")) & 0xFFFFFFFF


def decode_generic_clip_for_rig(
    clip_tt: dict[str, Any],
    bone_name_to_idx: dict[str, int],
    bone_paths: list[str] | None = None,
    avatar_tt: dict[str, Any] | None = None,
    fps: float = 24.0,
    strip_root_xz: bool = True,
) -> tuple[np.ndarray, dict[int, np.ndarray], dict[int, np.ndarray]]:
    """Decode a Unity Generic AnimationClip (typeID=4 Transform curves) into Godot bone tracks."""
    mc = clip_tt["m_MuscleClip"]
    start_t = float(mc.get("m_StartTime", 0.0))
    stop_t = float(mc.get("m_StopTime", 0.0))
    dur = max(stop_t - start_t, 1.0 / fps)

    n_frames = max(2, int(round(dur * fps)) + 1)
    times = np.linspace(0.0, dur, n_frames, dtype=np.float32)

    cd = mc["m_Clip"]["data"]
    sc = cd["m_StreamedClip"]
    dc = cd["m_DenseClip"]
    cc = cd["m_ConstantClip"]

    n_s = int(sc.get("curveCount", 0))
    n_d = int(dc.get("m_CurveCount", 0))
    c_data = cc.get("data", [])
    n_c = len(c_data)
    total_curves = n_s + n_d + n_c

    streamed_frames = parse_streamed_clip(sc.get("data", []))
    gb = clip_tt["m_ClipBindingConstant"]["genericBindings"]
    dense_fc = int(dc.get("m_FrameCount", 0))
    dense_sr = float(dc.get("m_SampleRate", 30.0))
    dense_bt = float(dc.get("m_BeginTime", 0.0))
    dense_arr = dc.get("m_SampleArray", [])

    # Build CRC32 path_hash -> bone_idx table from Avatar.m_TOS + all skeleton paths & suffixes
    hash_to_bone: dict[int, int] = {}
    if avatar_tt is not None:
        for h, pstr in avatar_tt.get("m_TOS", []):
            short = str(pstr).split("/")[-1]
            if short in bone_name_to_idx:
                hash_to_bone[int(h) & 0xFFFFFFFF] = bone_name_to_idx[short]
    if bone_paths:
        for bi, full_p in enumerate(bone_paths):
            parts = full_p.split("/")
            for start_i in range(len(parts)):
                sub = "/".join(parts[start_i:])
                hash_to_bone.setdefault(_unity_path_crc32(sub), bi)
    for bname, bi in bone_name_to_idx.items():
        hash_to_bone.setdefault(_unity_path_crc32(bname), bi)

    # Map curve indices -> (bone_idx, attr) respecting Unity Transform curve widths (pos=3, rot=4, scale=3)
    bindings_plan: list[tuple[int, int, int]] = []  # (curve_start, bone_idx, attr)
    ci = 0
    for b in gb:
        tid = int(b.get("typeID", 0))
        attr = int(b.get("attribute", 0))
        if tid == 4:
            width = 4 if attr == 2 else (3 if attr in (1, 3, 4) else 1)
            ph = int(b.get("path", 0)) & 0xFFFFFFFF
            bi = hash_to_bone.get(ph, -1)
            if bi >= 0 and attr in (1, 2) and ci + width <= total_curves:
                bindings_plan.append((ci, bi, attr))
            ci += width
        else:
            ci += 1

    if not bindings_plan:
        return times, {}, {}

    active: dict[int, tuple[float, tuple[float, float, float, float]]] = {}
    sf_cursor = 0
    n_sf = len(streamed_frames)

    rot_raw: dict[int, list[np.ndarray]] = {}
    pos_raw: dict[int, list[np.ndarray]] = {}

    for t_rel in times:
        t = start_t + float(t_rel)
        while sf_cursor < n_sf:
            ft, keys = streamed_frames[sf_cursor]
            if ft <= t or not active:
                for idx, c in keys:
                    active[idx] = (ft, c)
                sf_cursor += 1
            else:
                break

        vals = np.zeros(total_curves, dtype=np.float64)
        for idx, (ft, c) in active.items():
            if idx < n_s:
                dt = max(0.0, t - ft) if ft > -1e30 else 0.0
                vals[idx] = ((c[0] * dt + c[1]) * dt + c[2]) * dt + c[3]

        if n_d > 0 and dense_fc > 0:
            f_pos = max(0.0, (t - dense_bt) * dense_sr)
            f0 = min(int(math.floor(f_pos)), dense_fc - 1)
            f1 = min(f0 + 1, dense_fc - 1)
            alpha = (f_pos - f0) if f1 > f0 else 0.0
            base0 = f0 * n_d
            base1 = f1 * n_d
            for k in range(n_d):
                vals[n_s + k] = dense_arr[base0 + k] * (1.0 - alpha) + dense_arr[base1 + k] * alpha

        for k in range(n_c):
            vals[n_s + n_d + k] = float(c_data[k])

        for cstart, bi, attr in bindings_plan:
            if attr == 2:
                q = np.array([vals[cstart], vals[cstart + 1], vals[cstart + 2], vals[cstart + 3]], dtype=np.float64)
                rot_raw.setdefault(bi, []).append(mirror_quat_unity_to_gltf(q))
            elif attr == 1:
                v = np.array([vals[cstart], vals[cstart + 1], vals[cstart + 2]], dtype=np.float64)
                pos_raw.setdefault(bi, []).append(mirror_vec3_unity_to_gltf(v))

    rot_tracks: dict[int, np.ndarray] = {}
    for bi, ql in rot_raw.items():
        if len(ql) != n_frames:
            continue
        arr = np.stack(ql, axis=0).astype(np.float32)
        for k in range(1, n_frames):
            if float(np.dot(arr[k - 1], arr[k])) < 0.0:
                arr[k] = -arr[k]
        rot_tracks[bi] = arr

    trans_tracks: dict[int, np.ndarray] = {}
    for bi, tl in pos_raw.items():
        if len(tl) != n_frames:
            continue
        arr = np.stack(tl, axis=0).astype(np.float32)
        if strip_root_xz and bi <= 2:
            arr[:, 0] -= arr[0, 0]
            arr[:, 2] -= arr[0, 2]
        trans_tracks[bi] = arr

    return times, rot_tracks, trans_tracks
