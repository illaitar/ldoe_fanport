"""Compiles all Nano Banana HD upscaled textures & 3D normal maps from feat/v1-pine-grove into packs/hd.ldoepak.

Zero loose PNG bloat in client/: every HD albedo & normal map is stored in LTX1 format inside Zstd-compressed LPK1.
"""
from __future__ import annotations

import io
import json
import struct
import subprocess
import sys
import time
from pathlib import Path
from PIL import Image

ROOT = Path("/Users/nik/Desktop/AI-Projects/ldoe")
PACKS_DIR = ROOT / "packs"
sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import unity_tex


def main() -> None:
    t0 = time.time()
    files = subprocess.check_output(
        ["git", "ls-tree", "-r", "--name-only", "feat/v1-pine-grove", "game/assets/textures/"]
    ).decode().splitlines()

    wanted = [
        f for f in files
        if f.endswith(".png") and ("_hd" in f or "_n." in f or "gm_" in f or "home_structures" in f)
    ]

    w_hd = lpk.LpkWriter(PACKS_DIR / "hd.ldoepak", zstd_level=6)
    keys: list[str] = []

    for fpath in sorted(wanted):
        stem = Path(fpath).stem
        raw_png = subprocess.check_output(["git", "show", f"feat/v1-pine-grove:{fpath}"])
        im = Image.open(io.BytesIO(raw_png))
        # Normal maps & opaque terrain use RGB8 (25% smaller than RGBA8!); clouds/foam keep RGBA8
        has_alpha = im.mode in ("RGBA", "LA") and ("cloud" in stem or "foam" in stem or "water" in stem)
        if has_alpha:
            conv = im.convert("RGBA")
            # Cap giant 2K+ at 1024 to keep GPU memory & load instant
            if max(conv.size) > 1024:
                conv.thumbnail((1024, 1024), Image.Resampling.LANCZOS)
            g_fmt = unity_tex.GODOT_FORMAT_RGBA8
        else:
            conv = im.convert("RGB")
            if max(conv.size) > 1024:
                conv.thumbnail((1024, 1024), Image.Resampling.LANCZOS)
            g_fmt = unity_tex.GODOT_FORMAT_RGB8
        w, h = conv.size
        payload = conv.tobytes()
        # Top-down PIL pixels -> flags = 0 (NO Unity V-flip!)
        hdr = struct.pack("<4sHHBBBBI", unity_tex.LTX_MAGIC, w, h, 1, g_fmt, 0, 0, len(payload))
        w_hd.add(stem, hdr + payload, lpk.KIND_TEX, compress=True, dedup=True)
        keys.append(stem)

    st = w_hd.close()
    idx_path = PACKS_DIR / "index.json"
    idx = json.loads(idx_path.read_text(encoding="utf-8"))
    idx["stats"]["hd"] = st
    idx["hd_keys"] = keys
    idx_path.write_text(json.dumps(idx, separators=(",", ":")), encoding="utf-8")
    print(f"[HD DONE] {len(keys)} HD textures & normal maps -> packs/hd.ldoepak ({st['pack_bytes']/1024/1024:.2f} MB!) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
