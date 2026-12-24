"""Aligns container positions in packs/scenes.ldoepak with exact physical APK prefab/Obstacle centers.

Fixes Bug 5 ("container marker/position does not match physical prefab"):
- Bunker Alfa (bunker_lobby, bunker_level0, bunker_level1, bunker_level2):
  Re-extracts every active container anchored by Prefab_Minimap_Container / Prefab_Minimap_Bunker_Locker
  directly from the APK, placing each container at its physical Obstacle BoxCollider world center
  (or exact minimap/mesh center when no Obstacle exists) and preserving the true parent container name
  (Bunker_Laundry_Machine, Bunker_Kitchen_Fridge, Bunker_Cupboard0, Bunker_Kitchen_DistributingTable,
  Bunker_VendingMachine, Bunker_Locker_0, Bunker_Container_Toolbox, Bunker_Container_Bin, Chest_Army, etc.).
- Police Station (police_station):
  Aligns PD locker interactables (pd_locker_0, pd_locker_1) to exact PDLocker_Locker physical mesh coords.
"""
from __future__ import annotations

import json
import math
import struct
import sys
import warnings
import zipfile
from pathlib import Path
from typing import Any

import numpy as np
import zstandard as zstd

warnings.filterwarnings("ignore")

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from compile_scenes import SCENE_BUNDLES, _load_bundle_graph, _mat_to_godot_trs
from monoscript_index import resolve_apk_path


def _extract_aligned_bunker_chests(zf: zipfile.ZipFile, sc_id: str, bundle_name: str) -> list[dict[str, Any]]:
    import UnityPy

    env = UnityPy.load(zf.read(f"assets/aa/Android/{bundle_name}"))
    G = _load_bundle_graph(env)
    gos, trs, bcs, wm, aw = G["gos"], G["trs"], G["bcs"], G["world_mats"], G["active_world"]

    chests: list[dict[str, Any]] = []
    seen_xy: list[tuple[float, float]] = []

    for tp, tr in trs.items():
        if not aw[tp]:
            continue
        g = gos[tr.m_GameObject.path_id]
        if g.m_Name not in ("Prefab_Minimap_Container", "Prefab_Minimap_Bunker_Locker"):
            continue
        fpid = tr.m_Father.path_id
        if fpid not in trs:
            continue
        fg_pid = trs[fpid].m_GameObject.path_id
        fg_name = gos[fg_pid].m_Name
        if fg_name == "ChestParent":
            # Lobby conveyor crates are spawned dynamically by BunkerConveyors
            continue

        mm_pos, _, _ = _mat_to_godot_trs(wm[tp])
        parent_pos, parent_quat, _ = _mat_to_godot_trs(wm[fpid])

        # Default to minimap marker position (handles cases where parent is a doorway 3m away!)
        best_x, best_z = float(mm_pos[0]), float(mm_pos[2])

        # Prefer sibling Obstacle BoxCollider world center if it is close (<1.5m) to the minimap marker
        # (fixes Bunker_Laundry_Machine 0.40m, Bunker_Kitchen_DistributingTable 0.40m,
        #  Bunker_VendingMachine 0.45m, Bunker_Kitchen_Fridge 0.50m, Bunker_Cupboard0 0.60m!)
        for ch in trs[fpid].m_Children:
            if ch.path_id not in trs:
                continue
            cg_pid = trs[ch.path_id].m_GameObject.path_id
            if gos[cg_pid].m_Name == "Obstacle":
                bl = bcs.get(cg_pid, [])
                if bl:
                    bc = bl[0]
                    wc = wm[ch.path_id] @ np.array([float(bc.m_Center.x), float(bc.m_Center.y), float(bc.m_Center.z), 1.0])
                    ox, oz = -float(wc[0]), float(wc[2])
                    if math.hypot(ox - mm_pos[0], oz - mm_pos[2]) < 1.25:
                        best_x, best_z = ox, oz
                        break

        # Filter Unity off-map prefab staging objects
        if best_x < -64.0 or best_x > 64.0 or best_z < -24.0 or best_z > 74.0:
            continue
        if sc_id == "bunker_lobby" and best_z > 18.0:
            # Staging container behind conveyor wall
            continue

        if any(math.hypot(best_x - sx, best_z - sz) < 0.55 for sx, sz in seen_xy):
            continue
        seen_xy.append((best_x, best_z))

        cname = fg_name.strip()
        if not cname or "doorway" in cname.lower():
            cname = "Chest_Small" if g.m_Name == "Prefab_Minimap_Container" else "Bunker_Locker_0"
        chests.append({
            "name": cname,
            "pos": [round(best_x, 3), 0.0, round(best_z, 3)],
            "quat": parent_quat,
            "is_locker": g.m_Name == "Prefab_Minimap_Bunker_Locker",
        })

    chests.sort(key=lambda c: (round(c["pos"][2], 2), round(c["pos"][0], 2)))
    return chests


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    apk_path = resolve_apk_path()

    scn_path = PACKS_DIR / "scenes.ldoepak"
    data = scn_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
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

    aligned_bunker: dict[str, list[dict[str, Any]]] = {}
    with zipfile.ZipFile(apk_path, "r") as zf:
        for sc_id, bname in SCENE_BUNDLES.items():
            aligned_bunker[sc_id] = _extract_aligned_bunker_chests(zf, sc_id, bname)
            print(f"  [{sc_id}] aligned containers: {len(aligned_bunker[sc_id])}")
            for c in aligned_bunker[sc_id]:
                print(f"    {c['name']:32s} @ {c['pos']} (locker={c['is_locker']})")

    tmp_path = PACKS_DIR / "scenes.ldoepak.aligned"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    for k, raw, kind in entries:
        if k in aligned_bunker:
            sc = json.loads(raw.decode("utf-8"))
            sc["chests"] = aligned_bunker[k]
            w.add(k, json.dumps(sc, separators=(",", ":")).encode("utf-8"), kind, compress=True, dedup=False)
        elif k == "police_station":
            sc = json.loads(raw.decode("utf-8"))
            for ch in sc.get("chests", []):
                if ch.get("id") == "pd_locker_0":
                    ch["pos"] = [12.5, 0.0, 9.2]
                elif ch.get("id") == "pd_locker_1":
                    ch["pos"] = [14.5, 0.0, 9.2]
            print("  [police_station] aligned PD lockers to [12.5, 0.0, 9.2] & [14.5, 0.0, 9.2]")
            w.add(k, json.dumps(sc, separators=(",", ":")).encode("utf-8"), kind, compress=True, dedup=False)
        else:
            w.add(k, raw, kind, compress=True, dedup=True)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(scn_path)
    print(f"[ALIGN CONTAINERS DONE] pack={st['pack_bytes']/1e6:.2f} MB")


if __name__ == "__main__":
    main()
