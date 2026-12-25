"""Unified 1-to-1 LDoE 1.55.2 APK -> Godot Pack Compiler & Coverage Gate.

Runs the full reproducible extraction pipeline (or `--verify-only` to audit existing packs):
  1. Core asset packs (textures, sprites, meshes, materials, ui, audio, anims)
  2. Playable 3D scenes + authentic Assets/Scenes/GlobalMap.unity (`compile_global_map_v3.py`)
  3. Curated gameplay prefabs & bounds (`compile_full_prefabs.py`) + Minimap atlas (`compile_minimap_atlas.py`)
  4. Full APK 3D Prefab Library (`compile_prefab_library.py` -> packs/prefabs.ldoepak: 4,654 prefabs!)
  5. Full Kefir GameReferences DB (`compile_all_kefir_refs.py` -> packs/kefir_refs.ldoepak: 455 tables!)
  6. Compact runtime Kefir configs (`compile_kefir_refs.py` -> packs/configs.ldoepak)
  7. Quantitative coverage verification (`audit_extraction_coverage.py`)
"""
from __future__ import annotations

import argparse
import json
import struct
import subprocess
import sys
import time
from pathlib import Path

import zstandard as zstd

ROOT = Path(__file__).resolve().parents[2]
TOOLS = Path(__file__).resolve().parent
PACKS = ROOT / "packs"
PY = sys.executable


def _pack_stats(p: Path) -> tuple[int, float]:
    if not p.exists():
        return 0, 0.0
    data = p.read_bytes()
    _, _, count, _, _, _ = struct.unpack("<4sIIQII", data[:28])
    return count, len(data) / 1e6


def _run(script: str) -> None:
    print(f"\n>>> Running {script} ...")
    t0 = time.time()
    r = subprocess.run([PY, str(TOOLS / script)], cwd=str(ROOT))
    if r.returncode != 0:
        raise SystemExit(f"Stage failed ({r.returncode}): {script}")
    print(f"<<< {script} finished in {time.time() - t0:.1f}s")


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--verify-only", action="store_true", help="Only verify existing packs and run coverage audit")
    ap.add_argument("--full-rebuild", action="store_true", help="Also rebuild core textures/meshes/materials/ui/audio packs from scratch")
    args = ap.parse_args()

    t_all = time.time()
    if not args.verify_only:
        if args.full_rebuild:
            for core_script in [
                "compile_all.py",
                "compile_scenes.py",
                "compile_extra_scenes.py",
                "merge_extra_scenes.py",
                "compile_bravo_scenes.py",
                "compile_endgame_scenes.py",
                "compile_rigs.py",
                "compile_so.py",
                "compile_ui.py",
            ]:
                if (TOOLS / core_script).exists():
                    _run(core_script)
        for stage in [
            "compile_global_map_v3.py",
            "compile_full_prefabs.py",
            "compile_minimap_atlas.py",
            "compile_prefab_library.py",
            "compile_all_kefir_refs.py",
            "compile_kefir_refs.py",
        ]:
            if (TOOLS / stage).exists():
                _run(stage)

    _run("audit_extraction_coverage.py")

    print("\n================ 1-TO-1 PACK INVENTORY SUMMARY ================")
    total_mb = 0.0
    for name in [
        "textures", "sprites", "meshes", "materials", "ui", "audio",
        "scenes", "prefabs", "kefir_refs", "anims", "configs", "hd",
    ]:
        cnt, mb = _pack_stats(PACKS / f"{name}.ldoepak")
        total_mb += mb
        print(f"  {name + '.ldoepak':22s}  entries={cnt:6d}   size={mb:7.2f} MB")
    print(f"  TOTAL PACKS SIZE: {total_mb:.2f} MB (elapsed {time.time() - t_all:.1f}s)")


if __name__ == "__main__":
    main()
