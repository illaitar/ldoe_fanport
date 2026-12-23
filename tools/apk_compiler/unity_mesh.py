"""Fast binary Unity Mesh -> LMS1 packer for Godot 4.8 ArrayMesh (Unity V kept native for ASTC passthrough)."""
from __future__ import annotations

import struct
from typing import Any
import numpy as np

LMS_MAGIC = b"LMS1"
LMS_HAS_NORMAL = 1 << 0
LMS_HAS_TANGENT = 1 << 1
LMS_HAS_UV0 = 1 << 2
LMS_HAS_UV1 = 1 << 3
LMS_HAS_COLOR = 1 << 4
LMS_HAS_SKIN = 1 << 5
LMS_IDX_U32 = 1 << 6


def _extract_vertex_streams(mesh_obj: Any) -> dict[str, np.ndarray] | None:
    """Uses UnityPy MeshHandler to unpack all vertex channels cleanly across Unity 6000.3 formats."""
    try:
        from UnityPy.export.MeshExporter import MeshHandler
    except Exception:
        return None
    try:
        mh = MeshHandler(mesh_obj)
        mh.process()
    except Exception:
        return None

    if not mh.m_Vertices:
        return None
    vcount = len(mh.m_Vertices)
    if vcount <= 0:
        return None

    # Unity left-handed (+X, +Y, +Z) -> Godot right-handed (-X, +Y, +Z)
    pos_raw = np.asarray(mh.m_Vertices, dtype=np.float32)
    if pos_raw.size < vcount * 3 or pos_raw.size % vcount != 0:
        return None
    pos = pos_raw.reshape(vcount, -1)[:, :3].copy()
    pos[:, 0] = -pos[:, 0]
    streams: dict[str, np.ndarray] = {"pos": pos}

    if mh.m_Normals and len(mh.m_Normals) == vcount:
        nrm_raw = np.asarray(mh.m_Normals, dtype=np.float32)
        if nrm_raw.size >= vcount * 3 and nrm_raw.size % vcount == 0:
            # Unity 6 often stores normals as half4/snorm8x4 -> (vcount, 4); keep xyz!
            nrm = nrm_raw.reshape(vcount, -1)[:, :3].copy()
            nrm[:, 0] = -nrm[:, 0]
            streams["normal"] = nrm

    if mh.m_Tangents and len(mh.m_Tangents) == vcount:
        tan_raw = np.asarray(mh.m_Tangents, dtype=np.float32)
        if tan_raw.size >= vcount * 4 and tan_raw.size % vcount == 0:
            tan = tan_raw.reshape(vcount, -1)[:, :4].copy()
            tan[:, 0] = -tan[:, 0]
            tan[:, 3] = -tan[:, 3]
            streams["tangent"] = tan

    # Keep Unity UV.y NATIVE (bottom-up) so zero-recompression ASTC_6x6 LTX1 textures sample identically!
    if mh.m_UV0 and len(mh.m_UV0) == vcount:
        uv0 = np.asarray(mh.m_UV0, dtype=np.float32).reshape(vcount, -1)[:, :2].copy()
        streams["uv0"] = uv0

    if mh.m_UV1 and len(mh.m_UV1) == vcount:
        uv1 = np.asarray(mh.m_UV1, dtype=np.float32).reshape(vcount, -1)[:, :2].copy()
        streams["uv1"] = uv1

    if mh.m_Colors and len(mh.m_Colors) == vcount:
        col = np.asarray(mh.m_Colors, dtype=np.float32).reshape(vcount, -1)
        if col.shape[1] == 3:
            col = np.concatenate([col, np.ones((vcount, 1), dtype=np.float32)], axis=1)
        elif col.shape[1] > 4:
            col = col[:, :4]
        streams["color"] = np.clip(col * 255.0, 0, 255).astype(np.uint8)

    # Skinning (4 bone weights + 4 bone indices per vertex)
    skin = getattr(mesh_obj, "m_Skin", None)
    if skin and len(skin) == vcount:
        bi = np.zeros((vcount, 4), dtype=np.uint16)
        bw = np.zeros((vcount, 4), dtype=np.float32)
        for vi, inf in enumerate(skin):
            idx_a = getattr(inf, "boneIndex", None)
            wgt_a = getattr(inf, "weight", None)
            if idx_a is not None and wgt_a is not None:
                for k in range(min(4, len(idx_a))):
                    bi[vi, k] = int(idx_a[k]) & 0xFFFF
                    bw[vi, k] = float(wgt_a[k])
        streams["bone_idx"] = bi
        streams["bone_wgt"] = bw

    # Triangles per submesh (flip winding i0, i2, i1 for X-negation!)
    submeshes: list[np.ndarray] = []
    try:
        tris_all = mh.get_triangles()
        for sub_tris in tris_all:
            if not sub_tris:
                submeshes.append(np.zeros((0,), dtype=np.uint32))
                continue
            arr = np.asarray(sub_tris, dtype=np.uint32).reshape(-1, 3)
            # Flip winding to preserve outward face orientation after X negation
            arr = arr[:, [0, 2, 1]].reshape(-1)
            submeshes.append(arr)
    except Exception:
        return None

    if not submeshes or sum(len(s) for s in submeshes) == 0:
        return None
    streams["submeshes"] = submeshes  # type: ignore[assignment]
    return streams


def encode_unity_mesh_lms1(mesh_obj: Any) -> tuple[bytes, dict[str, Any]] | None:
    """Packs a UnityPy Mesh into compact binary LMS1 ready for Godot 4.8 ArrayMesh."""
    streams = _extract_vertex_streams(mesh_obj)
    if streams is None:
        return None

    pos: np.ndarray = streams["pos"]
    vcount = int(pos.shape[0])
    submeshes: list[np.ndarray] = streams["submeshes"]  # type: ignore[assignment]
    use_u32 = vcount > 65535

    flags = 0
    if "normal" in streams:
        flags |= LMS_HAS_NORMAL
    if "tangent" in streams:
        flags |= LMS_HAS_TANGENT
    if "uv0" in streams:
        flags |= LMS_HAS_UV0
    if "uv1" in streams:
        flags |= LMS_HAS_UV1
    if "color" in streams:
        flags |= LMS_HAS_COLOR
    if "bone_idx" in streams and "bone_wgt" in streams:
        flags |= LMS_HAS_SKIN
    if use_u32:
        flags |= LMS_IDX_U32

    bmin = pos.min(axis=0)
    bmax = pos.max(axis=0)

    parts: list[bytes] = [
        struct.pack(
            "<4sIHHI6f",
            LMS_MAGIC,
            vcount,
            len(submeshes),
            flags,
            0,
            float(bmin[0]), float(bmin[1]), float(bmin[2]),
            float(bmax[0]), float(bmax[1]), float(bmax[2]),
        )
    ]
    parts.append(pos.astype("<f4", copy=False).tobytes())
    if flags & LMS_HAS_NORMAL:
        parts.append(streams["normal"].astype("<f4", copy=False).tobytes())
    if flags & LMS_HAS_TANGENT:
        parts.append(streams["tangent"].astype("<f4", copy=False).tobytes())
    if flags & LMS_HAS_UV0:
        parts.append(streams["uv0"].astype("<f4", copy=False).tobytes())
    if flags & LMS_HAS_UV1:
        parts.append(streams["uv1"].astype("<f4", copy=False).tobytes())
    if flags & LMS_HAS_COLOR:
        parts.append(streams["color"].astype(np.uint8, copy=False).tobytes())
    if flags & LMS_HAS_SKIN:
        parts.append(streams["bone_idx"].astype("<u2", copy=False).tobytes())
        parts.append(streams["bone_wgt"].astype("<f4", copy=False).tobytes())

    total_tris = 0
    for sm in submeshes:
        icnt = int(sm.size)
        total_tris += icnt // 3
        parts.append(struct.pack("<I", icnt))
        if icnt > 0:
            if use_u32:
                parts.append(sm.astype("<u4", copy=False).tobytes())
            else:
                parts.append(sm.astype("<u2", copy=False).tobytes())

    blob = b"".join(parts)
    return blob, {
        "verts": vcount,
        "tris": total_tris,
        "submeshes": len(submeshes),
        "skinned": bool(flags & LMS_HAS_SKIN),
        "bytes": len(blob),
    }
