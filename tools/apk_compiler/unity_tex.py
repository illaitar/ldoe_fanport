"""Zero-recompression Unity Texture2D -> LTX1 GPU-native texture encoder for Godot 4.8 Metal."""
from __future__ import annotations

import struct
from typing import Any

# LTX1 wire-format IDs matching packs/textures.ldoepak and AssetRegistry.gd:114-119 remap
# (Legacy Godot 4.3 enum IDs preserved on disk so AssetRegistry decodes both old and newly packed LTX1 identically.)
GODOT_FORMAT_L8 = 0
GODOT_FORMAT_R8 = 0  # FORMAT_L8 / R8 compatible 1-byte channel
GODOT_FORMAT_RGB8 = 4
GODOT_FORMAT_RGBA8 = 5
GODOT_FORMAT_ETC2_RGB8 = 35
GODOT_FORMAT_ETC2_RGBA8 = 36
GODOT_FORMAT_ETC2_RGB8A1 = 37
GODOT_FORMAT_ASTC_4x4 = 39
GODOT_FORMAT_ASTC_8x8 = 41
GODOT_FORMAT_ASTC_6x6 = 47

# Unity TextureFormat int -> (godot_fmt, block_w, block_h, block_bytes)
PASSTHROUGH_FORMATS: dict[int, tuple[int, int, int, int]] = {
    48: (GODOT_FORMAT_ASTC_4x4, 4, 4, 16),   # ASTC_4x4 / ASTC_RGBA_4x4
    50: (GODOT_FORMAT_ASTC_6x6, 6, 6, 16),   # ASTC_6x6 / ASTC_RGBA_6x6 (95.8% of LDOE!)
    51: (GODOT_FORMAT_ASTC_8x8, 8, 8, 16),   # ASTC_8x8 / ASTC_RGBA_8x8
    54: (GODOT_FORMAT_ASTC_4x4, 4, 4, 16),   # ASTC_RGBA_4x4 legacy id
    56: (GODOT_FORMAT_ASTC_6x6, 6, 6, 16),   # ASTC_RGBA_6x6 legacy id
    57: (GODOT_FORMAT_ASTC_8x8, 8, 8, 16),   # ASTC_RGBA_8x8 legacy id
    34: (GODOT_FORMAT_ETC2_RGB8, 4, 4, 8),   # ETC2_RGB
    45: (GODOT_FORMAT_ETC2_RGB8A1, 4, 4, 8), # ETC2_RGBA1
    47: (GODOT_FORMAT_ETC2_RGBA8, 4, 4, 16), # ETC2_RGBA8
    3:  (GODOT_FORMAT_RGB8, 1, 1, 3),        # RGB24
    4:  (GODOT_FORMAT_RGBA8, 1, 1, 4),       # RGBA32
    1:  (GODOT_FORMAT_L8, 1, 1, 1),          # Alpha8
    63: (GODOT_FORMAT_L8, 1, 1, 1),          # R8
}

LTX_MAGIC = b"LTX1"
LTX_FLAG_UNITY_V_FLIP = 1 << 0
LTX_FLAG_SRGB = 1 << 1


def _mip_level_bytes(w: int, h: int, bw: int, bh: int, bsz: int) -> int:
    return max(1, (w + bw - 1) // bw) * max(1, (h + bh - 1) // bh) * bsz


def _full_mip_chain_bytes(w: int, h: int, bw: int, bh: int, bsz: int) -> tuple[int, int]:
    """Returns (total_bytes, mip_count) for a complete Godot mipmap chain down to 1x1."""
    cw, ch = w, h
    tot = 0
    cnt = 0
    while True:
        tot += _mip_level_bytes(cw, ch, bw, bh, bsz)
        cnt += 1
        if cw == 1 and ch == 1:
            break
        cw = max(1, cw >> 1)
        ch = max(1, ch >> 1)
    return tot, cnt


def encode_unity_texture_ltx1(tex_data: Any) -> tuple[bytes, dict[str, Any]] | None:
    """Encodes a UnityPy Texture2D object into LTX1 (zero-recompression for ASTC/ETC2).

    Returns (ltx1_bytes, metadata_dict) or None if texture has no image bytes.
    """
    w = int(getattr(tex_data, "m_Width", 0) or 0)
    h = int(getattr(tex_data, "m_Height", 0) or 0)
    if w <= 0 or h <= 0:
        return None
    u_fmt = int(getattr(tex_data, "m_TextureFormat", 0) or 0)
    u_mips = max(1, int(getattr(tex_data, "m_MipCount", 1) or 1))
    # Unity m_ColorSpace: 1 == sRGB, 0 == Linear
    is_srgb = int(getattr(tex_data, "m_ColorSpace", 1) or 0) == 1

    spec = PASSTHROUGH_FORMATS.get(u_fmt)
    if spec is not None:
        raw = bytes(tex_data.get_image_data() or b"")
        if raw:
            g_fmt, bw, bh, bsz = spec
            mip0_sz = _mip_level_bytes(w, h, bw, bh, bsz)
            full_sz, full_cnt = _full_mip_chain_bytes(w, h, bw, bh, bsz)
            if u_mips > 1 and len(raw) == full_sz:
                out_mips = full_cnt
                payload = raw
            elif len(raw) >= mip0_sz:
                out_mips = 1
                payload = raw[:mip0_sz]
            else:
                payload = b""
            if payload:
                flags = LTX_FLAG_UNITY_V_FLIP | (LTX_FLAG_SRGB if is_srgb else 0)
                hdr = struct.pack("<4sHHBBBBI", LTX_MAGIC, w, h, out_mips, g_fmt, flags, 0, len(payload))
                return hdr + payload, {
                    "w": w, "h": h, "mips": out_mips, "u_fmt": u_fmt, "g_fmt": g_fmt,
                    "passthrough": True, "v_flip": True, "bytes": len(payload),
                }

    # Fallback: decode exotic Unity format (e.g. ASTC 5x5/10x10, RGBA4444) to RGBA8 top-down
    try:
        pil_img = tex_data.image
        if pil_img is None:
            return None
        rgba = pil_img.convert("RGBA")
        w, h = rgba.size
        payload = rgba.tobytes()
        flags = LTX_FLAG_SRGB if is_srgb else 0  # PIL already flipped top-down!
        hdr = struct.pack("<4sHHBBBBI", LTX_MAGIC, w, h, 1, GODOT_FORMAT_RGBA8, flags, 0, len(payload))
        return hdr + payload, {
            "w": w, "h": h, "mips": 1, "u_fmt": u_fmt, "g_fmt": GODOT_FORMAT_RGBA8,
            "passthrough": False, "v_flip": False, "bytes": len(payload),
        }
    except Exception:
        return None
