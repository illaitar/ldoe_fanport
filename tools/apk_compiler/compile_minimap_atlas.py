"""Extracts authentic APK Minimap_Atlas (512x512 RGBA8), Minimap_Radar (256x256 RGBA8),
and exact UV pixel rects of all Mesh_Minimap_* icons directly from the LDoE APK,
appending textures into packs/textures.ldoepak and minimap_uvs JSON into packs/scenes.ldoepak.
"""
from __future__ import annotations

import json
import struct
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

import numpy as np
from PIL import Image
import zstandard as zstd

warnings.filterwarnings("ignore")

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
DECOMPILE_DIR = ROOT / "decompile"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from monoscript_index import resolve_apk_path

GODOT_FORMAT_RGBA8 = 5


def _encode_ltx1_rgba8(im: Image.Image) -> bytes:
    rgba = im.convert("RGBA")
    w, h = rgba.size
    payload = rgba.tobytes()
    # LTX1 header: magic(4) + w(u16) + h(u16) + mips(u8) + fmt(u8) + flags(u8) + pad(u8) + data_len(u32)
    return struct.pack("<4sHHBBBBI", b"LTX1", w, h, 1, GODOT_FORMAT_RGBA8, 0, 0, len(payload)) + payload


def _read_lpk_entries(pack_path: Path) -> list[tuple[str, bytes, int]]:
    data = pack_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    dctx = zstd.ZstdDecompressor()
    toc_raw = dctx.decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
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
    return entries


def _write_lpk_entries(pack_path: Path, entries: list[tuple[str, bytes, int]], zstd_level: int = 5) -> dict[str, Any]:
    tmp = pack_path.with_suffix(".ldoepak.new")
    w = lpk.LpkWriter(tmp, zstd_level=zstd_level)
    for k, raw, kind in entries:
        w.add(k, raw, kind, compress=True, dedup=True)
    st = w.close()
    lpk.verify_lpk(tmp)
    tmp.replace(pack_path)
    return st


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()
    apk_path = resolve_apk_path()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))

    atlas_im: Image.Image | None = None
    radar_im: Image.Image | None = None
    uv_rects: dict[str, list[float]] = {}

    with zipfile.ZipFile(apk_path, "r") as zf:
        # 1. Minimap_Atlas (RGB + Alpha composited)
        atlas_bundle = bc["Assets/Content/Models/Minimap/Minimap_Atlas.png"]
        env_a = UnityPy.load(zf.read(f"assets/aa/Android/{atlas_bundle}"))
        rgb_im, alp_im = None, None
        for o in env_a.objects:
            if o.type.name == "Texture2D":
                t = o.read()
                im = t.image.convert("RGBA")
                if "alpha" in t.m_Name.lower():
                    alp_im = im
                else:
                    rgb_im = im
        assert rgb_im is not None, "Minimap_Atlas RGB not found"
        if alp_im is not None:
            if alp_im.size != rgb_im.size:
                alp_im = alp_im.resize(rgb_im.size, Image.BILINEAR)
            r, g, b, _ = rgb_im.split()
            a = alp_im.split()[0]
            atlas_im = Image.merge("RGBA", (r, g, b, a))
        else:
            atlas_im = rgb_im

        # 2. Minimap_Radar (luminance-to-alpha crisp white rings/ticks + translucent radial radar disc)
        radar_bundle = bc["Assets/Content/Models/Minimap/Minimap_Radar.png"]
        env_r = UnityPy.load(zf.read(f"assets/aa/Android/{radar_bundle}"))
        for o in env_r.objects:
            if o.type.name == "Texture2D":
                raw_r = o.read().image.convert("RGB")
                arr = np.array(raw_r, dtype=np.float32)
                lum = arr[:, :, 0]
                h, w = lum.shape
                yy, xx = np.mgrid[0:h, 0:w]
                rr = np.sqrt((xx - (w - 1) * 0.5) ** 2 + (yy - (h - 1) * 0.5) ** 2) / (w * 0.5)
                # Extract ONLY the crisp white rings, radial crosshairs & outer rim (interior grey <= 112 stays transparent!)
                alpha = np.clip((lum - 112.0) * 2.15, 0.0, 240.0)
                alpha[rr > 1.0] = 0.0
                out_arr = np.zeros((h, w, 4), dtype=np.uint8)
                out_arr[:, :, 0] = 248
                out_arr[:, :, 1] = 250
                out_arr[:, :, 2] = 246
                out_arr[:, :, 3] = alpha.astype(np.uint8)
                radar_im = Image.fromarray(out_arr, mode="RGBA")
                break
        assert radar_im is not None, "Minimap_Radar not found"

        # 3. Extract exact UV pixel rects (in 512x512 top-down image coords) for all Mesh_Minimap_* icons
        mesh_bundles = {
            Path(k).stem: v
            for k, v in bc.items()
            if "Mesh_Minimap_" in k and k.endswith(".asset")
        }
        want_meshes = [
            "Mesh_Minimap_Pine",
            "Mesh_Minimap_Berry",
            "Mesh_Minimap_Fiber",
            "Mesh_Minimap_Bush",
            "Mesh_Minimap_Stone",
            "Mesh_Minimap_Iron",
            "Mesh_Minimap_Builder_Floor",
            "Mesh_Minimap_Builder_Wall",
            "Mesh_Minimap_Builder_Door",
            "Mesh_Minimap_Builder_Workbench",
            "Mesh_Minimap_Builder_Furniture_Back2x2",
            "Mesh_Minimap_Builder_Decor",
            "Mesh_Minimap_Container",
            "Mesh_Minimap_Container_Opened",
            "Mesh_Minimap_Event_Airdrop",
            "Mesh_Minimap_Player",
            "Mesh_Minimap_Enemy",
            "Mesh_Minimap_Enemy_Corpse",
            "Mesh_Minimap_Neutral",
            "Mesh_Minimap_Bike",
            "Mesh_Minimap_Firepit",
            "Mesh_Minimap_Bunker_Floor",
            "Mesh_Minimap_Bunker_Wall",
            "Mesh_Minimap_Bunker_Door",
            "Mesh_Minimap_Bunker_Locker",
            "Mesh_Minimap_Bunker_Terminal",
            "Mesh_Minimap_Vault_Elevator",
            "Mesh_Minimap_Boat",
            "Mesh_Minimap_ATV",
            "Mesh_Minimap_Usable_Item",
            "Mesh_Minimap_Player_Corpse",
            "Mesh_Minimap_Event_Trader",
        ]
        aw, ah = atlas_im.size
        bcache: dict[str, Any] = {}
        for mname in want_meshes:
            b = mesh_bundles.get(mname)
            if not b:
                continue
            if b not in bcache:
                bcache[b] = UnityPy.load(zf.read(f"assets/aa/Android/{b}"))
            menv = bcache[b]
            for o in menv.objects:
                if o.type.name == "Mesh":
                    m = o.read()
                    if m.m_Name == mname or len(menv.objects) < 15:
                        us, vs = [], []
                        for line in m.export().splitlines():
                            if line.startswith("vt "):
                                pts = line.split()
                                us.append(float(pts[1]))
                                vs.append(float(pts[2]))
                        if us:
                            u0, u1 = min(us), max(us)
                            v0, v1 = 1.0 - max(vs), 1.0 - min(vs)
                            short_k = mname.replace("Mesh_Minimap_", "").lower()
                            uv_rects[short_k] = [
                                round(u0 * aw, 2),
                                round(v0 * ah, 2),
                                round((u1 - u0) * aw, 2),
                                round((v1 - v0) * ah, 2),
                            ]
                        break

    # 4. Append Minimap_Atlas and Minimap_Radar cleanly into packs/textures.ldoepak
    tex_path = PACKS_DIR / "textures.ldoepak"
    tex_entries = [(k, raw, kind) for k, raw, kind in _read_lpk_entries(tex_path) if k not in ("Minimap_Atlas", "Minimap_Radar")]
    tex_entries.append(("Minimap_Atlas", _encode_ltx1_rgba8(atlas_im), lpk.KIND_TEX))
    tex_entries.append(("Minimap_Radar", _encode_ltx1_rgba8(radar_im), lpk.KIND_TEX))
    st_tex = _write_lpk_entries(tex_path, tex_entries, zstd_level=5)

    # 5. Append minimap_uvs JSON into packs/scenes.ldoepak
    scn_path = PACKS_DIR / "scenes.ldoepak"
    scn_entries = [(k, raw, kind) for k, raw, kind in _read_lpk_entries(scn_path) if k != "minimap_uvs"]
    scn_entries.append(("minimap_uvs", json.dumps(uv_rects, separators=(",", ":")).encode("utf-8"), lpk.KIND_SCENE_JSON))
    st_scn = _write_lpk_entries(scn_path, scn_entries, zstd_level=6)

    print(
        f"[MINIMAP PACK DONE in {time.time() - t0:.1f}s] icons={len(uv_rects)}, "
        f"textures.ldoepak={st_tex['pack_bytes']/1e6:.2f} MB, scenes.ldoepak={st_scn['pack_bytes']/1e6:.2f} MB"
    )


if __name__ == "__main__":
    main()
