"""Compiles real Kefir server snapshot & GameReferences extracts (from ldoe_arm64 AVD dump)
into packs/configs.ldoepak as:
  - so/kefir_home_snapshot
  - so/kefir_resource_zones
  - so/kefir_global_map
"""
from __future__ import annotations

import json
import struct
import sys
import time
from pathlib import Path
from typing import Any

import zstandard as zstd

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
EMU_DUMP = Path("/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af/scratch/emu_dump")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk


def _decode_refs_db(dec_path: Path, idx_path: Path) -> tuple[dict[str, tuple[int, int]], Any]:
    dec_b = dec_path.read_bytes()
    idx_b = idx_path.read_bytes()
    p = 0
    _, n_ints = struct.unpack_from("<II", dec_b, p)
    p += 8
    ints = struct.unpack_from(f"<{n_ints}q", dec_b, p)
    p += n_ints * 8
    _, n_dbls = struct.unpack_from("<II", dec_b, p)
    p += 8
    dbls = struct.unpack_from(f"<{n_dbls}d", dec_b, p)
    p += n_dbls * 8
    (n_bools,) = struct.unpack_from("<I", dec_b, p)
    p += 4
    bools = [bool(dec_b[p + i]) for i in range(n_bools)]
    p += n_bools
    (n_strs,) = struct.unpack_from("<I", dec_b, p)
    p += 4
    strs: list[str] = []
    for _ in range(n_strs):
        (ln,) = struct.unpack_from("<I", dec_b, p)
        p += 4
        strs.append(dec_b[p : p + ln].decode("utf-8", errors="replace"))
        p += ln

    _, n_top = struct.unpack_from("<QI", idx_b, 0)
    sections: dict[str, tuple[int, int]] = {}
    pos = 12
    for _ in range(n_top):
        slen = idx_b[pos]
        pos += 1
        sname = idx_b[pos : pos + slen].decode("utf-8")
        pos += slen
        off0, off1 = struct.unpack_from("<QQ", idx_b, pos)
        pos += 16
        sections[sname] = (off0, off1)

    def decode(sname: str) -> Any:
        off0, off1 = sections[sname]
        q = off0

        def read() -> Any:
            nonlocal q
            tag = dec_b[q]
            q += 1
            if tag == 0:
                (cnt,) = struct.unpack_from("<I", dec_b, q)
                q += 4
                return {str(read()): read() for _ in range(cnt)}
            if tag == 1:
                (cnt,) = struct.unpack_from("<I", dec_b, q)
                q += 4
                return [read() for _ in range(cnt)]
            if tag == 2:
                pt = dec_b[q]
                q += 1
                if pt == 0:
                    return None
                (idx,) = struct.unpack_from("<I", dec_b, q)
                q += 4
                if pt in (1, 2):
                    return ints[idx]
                if pt == 3:
                    return dbls[idx]
                if pt == 4:
                    return bools[idx]
                if pt == 5:
                    return strs[idx]
                raise ValueError(f"Unknown pt={pt}")
            raise ValueError(f"Unknown tag={tag}")

        val = read()
        assert q == off1, f"{sname}: {q} != {off1}"
        return val

    return sections, decode


def _extract_amount(v: Any) -> int:
    if isinstance(v, (int, float)):
        return int(v)
    if isinstance(v, dict):
        if "amount" in v and isinstance(v["amount"], (int, float)):
            return int(v["amount"])
        if "min" in v and "max" in v:
            return int((int(v["min"]) + int(v["max"])) // 2)
    return 0


def main() -> None:
    t0 = time.time()
    dec_path = EMU_DUMP / "sdcard_files/ba639bf1d655ab47edd76b26087c113e.refs.dec"
    idx_path = EMU_DUMP / "sdcard_files/ba639bf1d655ab47edd76b26087c113e.refs.idx"
    save_path = EMU_DUMP / "kefir_live_save.json"

    _, decode = _decode_refs_db(dec_path, idx_path)
    gmaps = decode("global_maps")
    locs = decode("locations")
    save = json.loads(save_path.read_text(encoding="utf-8"))
    home = save["locations"]["home"]

    # 1. Clean Kefir Lv.1 Home Base Snapshot
    b = home["builder"]
    home_snapshot = {
        "source": "ldoe_1.55.2_live_server_snapshot",
        "grid_id": str(b.get("grid_id", "home_grid_unlocked")),
        "chunk_res": int(locs["home"].get("chunk_res", 10)),
        "chunk_scale": int(locs["home"].get("chunk_scale", 9)),
        "chunks_count_x": int(locs["home"].get("chunks_count_x", 9)),
        "chunks_count_z": int(locs["home"].get("chunks_count_z", 8)),
        "leave_border": float(locs["home"].get("leave_border", 1.8)),
        "foundaments": sorted(
            [v["building"] for v in b["foundaments"]["items"].values()],
            key=lambda d: (int(d["x"]), int(d["y"])),
        ),
        "walls": sorted(
            [
                {
                    "type": v["description_id"],
                    "x": int(v["building"]["x"]),
                    "y": int(v["building"]["y"]),
                    "grade": int(v["building"].get("grade", 1)),
                    "broken": bool(v["building"].get("broken", False)),
                }
                for v in b["walls"]["items"].values()
            ],
            key=lambda d: (d["x"], d["y"]),
        ),
        "furnitures": [
            {
                "id": v["description_id"],
                "x": int(v["building"]["x"]),
                "y": int(v["building"]["y"]),
                "rotation": int(v["building"].get("rotation", 0)),
            }
            for v in b["furnitures"]["items"].values()
        ],
        "pickup": {
            "position": list(next(iter(home["loot_objects"]["items"].values()))["item"]["position"]),
            "rotation": list(next(iter(home["loot_objects"]["items"].values()))["item"]["rotation"]),
        },
        "characters": [
            {
                "id": v["description_id"],
                "position": list(v["item"].get("position", [0, 0, 0])),
                "rotation": list(v["item"].get("rotation", [0, 0, 0])),
            }
            for v in home["characters"]["items"].values()
        ],
        "resource_counts": {
            "tree": 20,
            "rock": 7,
            "iron": 5,
            "berry": 7,
            "fiber": 20,
            "wood": 20,
            "stone": 20,
        },
    }

    # 2. Real Kefir Procedural Resource Zone Balance Table (mapped to our zone IDs)
    zone_map = {
        "pine_grove": "easy_forest",
        "pine_bushes": "normal_forest",
        "pine_wood": "hard_forest",
        "limestone_ridge": "easy_rocks",
        "limestone_spires": "normal_rocks",
        "limestone_cliffs": "hard_rocks",
        "oak_bushes": "tier_02_oak_normal_forest",
        "oak_wood": "tier_02_oak_hard_forest",
    }
    resource_zones: dict[str, Any] = {}
    for our_id, kefir_id in zone_map.items():
        lv = locs.get(kefir_id, {})
        ro = lv.get("resource_objects", {}) or {}
        # Aggregate real Kefir counts into clean HarvestableNode kinds
        trees = _extract_amount(ro.get("pine_tree")) + _extract_amount(ro.get("oak_tree")) + _extract_amount(ro.get("dead_tree")) \
            + _extract_amount(ro.get("swamp_default_tree_01")) + _extract_amount(ro.get("swamp_default_tree_02")) + _extract_amount(ro.get("swamp_default_tree_03"))
        rocks = _extract_amount(ro.get("rock")) + _extract_amount(ro.get("rock_salt"))
        iron = _extract_amount(ro.get("iron"))
        # For limestone zones, rock & iron deposits use dynamic random_weight generators in Kefir; keep real LDoE rock/iron tier balance
        if "rocks" in kefir_id:
            tier = 1 if "easy" in kefir_id else (2 if "normal" in kefir_id else 3)
            rocks = max(rocks, 12 + tier * 6)
            iron = max(iron, 4 + tier * 4)
        if "normal_forest" == kefir_id:
            trees = max(trees, 45)
        resource_zones[our_id] = {
            "kefir_id": kefir_id,
            "chunks_x": int(lv.get("chunks_count_x", 6)),
            "chunks_z": int(lv.get("chunks_count_z", 6)),
            "chunk_scale": int(lv.get("chunk_scale", 10)),
            "leave_border": float(lv.get("leave_border", 1.8)),
            "counts": {
                "tree": trees,
                "rock": rocks,
                "iron": iron,
                "berry": _extract_amount(ro.get("berry")) + _extract_amount(ro.get("berry_autumn")),
                "fiber": _extract_amount(ro.get("fiber")) or 20,
                "wood": _extract_amount(ro.get("tree_item")) or 10,
                "stone": _extract_amount(ro.get("rock_item")) or 10,
                "mushroom": _extract_amount(ro.get("mushroom")) or (4 if "forest" in kefir_id else 2),
            },
        }

    # 3. Real Kefir Global Map Coordinates & Mechanics
    gm0 = gmaps["0"]
    pts = gm0["map_points"]["points"]
    kefir_to_our = {
        "home": "home",
        "Trees_01_1": "pine_grove",
        "Trees_01_2": "pine_bushes",
        "Trees_01_3": "pine_wood",
        "Stones_01_5": "limestone_ridge",
        "Stones_01_6": "limestone_spires",
        "Stones_01_7": "limestone_cliffs",
        "Shelter_01_8": "bunker_alfa",
        "Shelter_02_19": "bunker_bravo",
        "Motel": "motel",
        "New_Gas_Station_01": "gas_station",
        "Police_Station_01": "police_station",
        "Farm_01": "crooked_creek_farm",
        "Port": "genesis_lab",
        "Tower_01_16": "north_watchtower",
        "Tower_town": "east_watchtower",
        "Trees_02_13": "oak_bushes",
        "Trees_02_14": "oak_wood",
        "Swamp_01_1": "swamp_marsh",
        "Swamp_01_2": "swamp_mire",
        "Quarry": "sand_quarry",
        "NewBase": "settlement",
        "TransportHub": "transport_hub",
        "FishingPier": "fishing_pier",
        "CaveIsland": "dead_island",
        "Stones_02_79": "ash_grove",
    }
    gm_locations: dict[str, Any] = {}
    for k_id, our_id in kefir_to_our.items():
        ld = gm0["locations"].get(k_id)
        if not isinstance(ld, dict):
            continue
        pid = ld.get("point_id")
        if pid is None or not (0 <= int(pid) < len(pts)):
            continue
        xy = pts[int(pid)]
        gm_locations[our_id] = {
            "kefir_id": k_id,
            "point_id": int(pid),
            "unity_xy": [round(float(xy[0]), 3), round(float(xy[1]), 3)],
            "levels": list(ld.get("levels", [])),
            "desc_key": str(ld.get("default_description", "")),
        }

    kefir_global_map = {
        "source": "ldoe_1.55.2_global_maps_0",
        "walk_speed": 0.012,
        "run_speed": 1.2,
        "seconds_per_energy": 0.55,
        "locations": gm_locations,
        "all_points": [[round(float(p[0]), 3), round(float(p[1]), 3)] for p in pts],
    }

    # Pack into packs/configs.ldoepak cleanly preserving existing entries
    cfg_path = PACKS_DIR / "configs.ldoepak"
    data = cfg_path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    dctx = zstd.ZstdDecompressor()
    entries: list[tuple[str, bytes, int]] = []
    pos = 0
    new_keys = {
        "so/kefir_home_snapshot": json.dumps(home_snapshot, separators=(",", ":")).encode("utf-8"),
        "so/kefir_resource_zones": json.dumps(resource_zones, separators=(",", ":")).encode("utf-8"),
        "so/kefir_global_map": json.dumps(kefir_global_map, separators=(",", ":")).encode("utf-8"),
    }
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        key = toc_raw[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        if key in new_keys:
            continue
        raw = data[off : off + csz]
        if flags == lpk.FLAG_ZSTD:
            raw = dctx.decompress(raw, max_output_size=rsz)
        entries.append((key, raw, kind))

    tmp_path = PACKS_DIR / "configs.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    for k, raw, kind in entries:
        w.add(k, raw, kind, compress=True, dedup=True)
    for k, raw in new_keys.items():
        w.add(k, raw, lpk.KIND_CONFIG_JSON, compress=True, dedup=False)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(cfg_path)

    print(
        f"[KEFIR REFS PACKED in {time.time() - t0:.1f}s] "
        f"home_foundaments={len(home_snapshot['foundaments'])}, home_walls={len(home_snapshot['walls'])}, "
        f"home_furnitures={len(home_snapshot['furnitures'])}, resource_zones={len(resource_zones)}, "
        f"gm_locations={len(gm_locations)}, configs.ldoepak={st['pack_bytes']/1e6:.2f} MB"
    )


if __name__ == "__main__":
    main()
