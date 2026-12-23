"""Compiles real APK 3D endgame locations into SceneAssembler-compatible JSON.

Discovered APK bundles & Unity prefabs:
  - port             : 58255caf7189ba8fa7b25c2c7b02320e.bundle :: Location_Port
                       (+ LocationPort_LaboratoryDoor, Structure_Boat_Collection,
                          b05fbf072de4f0e289c621627641863b.bundle :: LocationObject_Delivery_Terminal, LocationObject_Location_Port_Crane,
                          46a18289471352b528008cacb7f95bc5.bundle :: LocationObject_Boat_Genesis)
  - sewers           : 6b2b52c20622d7f68723f7774164f5c0.bundle :: Location_Port_Sewers
                       (+ 4a57fdceb93aacccb840b450673d8c05.bundle :: sewerage_door_02)
  - genesis_lab      : 32911d434560a1c6a73c2f4e2eba1dc2.bundle :: Location_Port_Lab_level1_SOBuild
                       (+ LocationObject_Laboratory_doubledoor, LocationObject_BioGenerator,
                          3622aca33d289f7c2502bb63d8f6e386.bundle :: LocationObject_Terminal_Laboratory)
  - watchtower_north : 1099a87e50ec36831eac167aeec2204e.bundle :: WatchTower
                       (+ Watchtower_Gate)
  - watchtower_east  : 1099a87e50ec36831eac167aeec2204e.bundle :: Location_WatchTower_Police
                       (+ c04a765a2425e90585c34d743ea5f24c.bundle :: WatchtowerPoliceComputers, WatchtowerPoliceEngine)

Output: /Users/nik/Desktop/AI-Projects/ldoe/scratch/endgame_scenes_compiled.json
"""
from __future__ import annotations

import json
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

import numpy as np

warnings.filterwarnings("ignore")

ROOT_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe")
APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = ROOT_DIR / "packs"
OUT_PATH = ROOT_DIR / "scratch" / "endgame_scenes_compiled.json"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import compile_extra_scenes as ces
import compile_scenes as cs

PORT_BUNDLE = "58255caf7189ba8fa7b25c2c7b02320e.bundle"
PORT_PROPS_BUNDLE = "b05fbf072de4f0e289c621627641863b.bundle"
BOAT_PROP_BUNDLE = "46a18289471352b528008cacb7f95bc5.bundle"
SEWERS_BUNDLE = "6b2b52c20622d7f68723f7774164f5c0.bundle"
SEWERS_DOOR_BUNDLE = "4a57fdceb93aacccb840b450673d8c05.bundle"
LAB_S14_BUNDLE = "32911d434560a1c6a73c2f4e2eba1dc2.bundle"
LAB_B_BUNDLE = "3622aca33d289f7c2502bb63d8f6e386.bundle"
LAB_SO_PARTS: tuple[tuple[str, str], ...] = (
    ("32911d434560a1c6a73c2f4e2eba1dc2.bundle", "Lab_Level01_Lobby"),
    ("1997cd823d4b79f45bcefa072d1fbaf4.bundle", "Lab_Level01_SectorA1_Part1"),
    ("5ae79f71ffd9bd852764fffa2b7d23b6.bundle", "Lab_Level01_SectorA1_Part2"),
    ("4fdbcad87c96a5ec4227919c6ec4c795.bundle", "Lab_Level01_SectorA1_Part3"),
    ("87bcbc74962c2c94a82b5c385d46531e.bundle", "Lab_Level01_SectorA1_Part4"),
    ("392177a541dfbe2eea7ad5425c25ada3.bundle", "Lab_Level01_SectorA1_Part5"),
    ("a27a57ae6bed16d05299eb2a225fdcf5.bundle", "Lab_Level01_SectorA2_Part1"),
    ("d023b06d9006b0ca36040f1d2c99f87d.bundle", "Lab_Level01_SectorA2_Part2"),
    ("e3eaa015ccd43a792facbc86faa6cf5e.bundle", "Lab_Level01_SectorA2_Part3"),
    ("7b821cc55a344381ac978f783546bda0.bundle", "Lab_Level01_SectorA2_Part4"),
    ("c333f108c32c659bceca2511134c4a0d.bundle", "Lab_Level01_SectorA2_Part5"),
)
WATCHTOWER_BUNDLE = "1099a87e50ec36831eac167aeec2204e.bundle"
POLICE_WT_PROPS_BUNDLE = "c04a765a2425e90585c34d743ea5f24c.bundle"


class _Vec3Proxy:
    __slots__ = ("x", "y", "z")

    def __init__(self, d: dict[str, Any]) -> None:
        self.x = float(d.get("x", 0.0))
        self.y = float(d.get("y", 0.0))
        self.z = float(d.get("z", 0.0))


class _QuatProxy:
    __slots__ = ("x", "y", "z", "w")

    def __init__(self, d: dict[str, Any]) -> None:
        self.x = float(d.get("x", 0.0))
        self.y = float(d.get("y", 0.0))
        self.z = float(d.get("z", 0.0))
        self.w = float(d.get("w", 1.0))


def _resolve_dict_pptr(sf: Any, d: Any) -> str:
    if not isinstance(d, dict):
        return ""
    pid = int(d.get("m_PathID", 0))
    fid = int(d.get("m_FileID", 0))
    if pid == 0:
        return ""
    if fid == 0:
        return f"{sf.name}:{pid}"
    exts = getattr(sf, "externals", [])
    if 1 <= fid <= len(exts):
        ext_name = exts[fid - 1].path.split("/")[-1]
        return f"{ext_name}:{pid}"
    return ""


def _extract_lab_so_items(
    zf: zipfile.ZipFile,
    env_cache: dict[str, Any],
    mat_names: dict[str, str],
) -> list[dict[str, Any]]:
    import UnityPy

    items: list[dict[str, Any]] = []
    for bname, asset_name in LAB_SO_PARTS:
        if bname not in env_cache:
            env_cache[bname] = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
        env = env_cache[bname]
        for obj in env.objects:
            if obj.type.name != "MonoBehaviour":
                continue
            try:
                tree = obj.read_typetree()
            except Exception:
                continue
            if tree.get("m_Name") != asset_name:
                continue
            sf = obj.assets_file
            for ob in tree.get("Objects", []):
                mk = _resolve_dict_pptr(sf, ob.get("Mesh"))
                if not mk or mk.startswith("unity default resources:"):
                    continue
                mats = [_resolve_dict_pptr(sf, mp) for mp in (ob.get("Materials") or [])]
                if mats and all(
                    any(skm in mat_names.get(m, "").lower() for skm in ("shadow_caster", "walls_minimap", "floor_minimap", "minimap_fence"))
                    for m in mats if m
                ):
                    continue
                wm = cs._trs_mat(_Vec3Proxy(ob["Position"]), _QuatProxy(ob["Rotation"]), _Vec3Proxy(ob["Scale"]))
                pos, quat, sc = cs._mat_to_godot_trs(wm)
                items.append({
                    "name": f"{asset_name}_{ob.get('Name', 'mesh')}",
                    "mesh": mk,
                    "mats": mats,
                    "pos": pos,
                    "quat": quat,
                    "scale": sc,
                })
            break
    return items


def _mount_static_prefab(
    render_items: list[dict[str, Any]],
    parts: list[dict[str, Any]],
    prefix: str,
    world_pos: list[float],
    yaw_deg: float = 0.0,
) -> None:
    for part in parts:
        wp, wq, ws = ces._compose_trs(world_pos, yaw_deg, part)
        render_items.append({
            "name": f"{prefix}_{part['name']}",
            "mesh": part["mesh"],
            "mats": part["mats"],
            "pos": wp,
            "quat": wq,
            "scale": ws,
        })


def _extract_sewer_wall_colliders(G: dict[str, Any], root_name: str, origin_shift: tuple[float, float, float]) -> list[dict[str, Any]]:
    gos, trs, bcs = G["gos"], G["trs"], G["bcs"]
    ox, oy, oz = origin_shift
    rtp = ces._find_root_tp(G, root_name)
    cols: list[dict[str, Any]] = []
    for tp, wm, aw, cur in ces._walk_subtree(G, rtp):
        if not aw:
            continue
        low = cur.lower()
        if "walls_and_floor" not in low or "floorcollider" in low or "attackcollider" in low:
            continue
        gp = trs[tp].m_GameObject.path_id
        nm = gos[gp].m_Name
        _, quat, sc = cs._mat_to_godot_trs(wm)
        for bc in bcs.get(gp, []):
            if not bc.m_Enabled or bc.m_IsTrigger:
                continue
            c, sz = bc.m_Center, bc.m_Size
            wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
            wsz = [
                max(0.08, abs(float(sz.x) * sc[0])),
                max(0.08, abs(float(sz.y) * sc[1])),
                max(0.08, abs(float(sz.z) * sc[2])),
            ]
            cpos = [round(-float(wc[0]) + ox, 3), round(float(wc[1]) + oy, 3), round(float(wc[2]) + oz, 3)]
            if cpos[1] + wsz[1] * 0.5 <= 0.25 or cpos[1] > 4.0:
                continue
            cols.append({
                "name": nm,
                "pos": cpos,
                "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                "quat": quat,
            })
    return cols


def _compile_port(
    zf: zipfile.ZipFile,
    G_port: dict[str, Any],
    G_props: dict[str, Any],
    G_boat: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    shift = (0.0, 0.0, 0.0)
    base = ces._extract_scene_base(
        zf, G_port, "Location_Port", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadow", "attackcollider", "resourcechecker", "glow_ground"),
    )

    for col in base["colliders"]:
        if "watercollider" in col["name"].lower():
            col["pos"][1] = 1.0
            col["size"][1] = 2.4

    delivery_parts = ces._extract_prefab_parts(G_props, "LocationObject_Delivery_Terminal", mat_names)
    crane_parts = ces._extract_prefab_parts(G_props, "LocationObject_Location_Port_Crane", mat_names)
    boat_parts = ces._extract_prefab_parts(G_boat, "LocationObject_Boat_Genesis", mat_names)
    lab_door_parts = ces._extract_prefab_parts(G_port, "LocationPort_LaboratoryDoor", mat_names)

    _mount_static_prefab(base["render_items"], delivery_parts, "PortDeliveryTerminal", [11.2, 0.0, 8.8], 180.0)
    _mount_static_prefab(base["render_items"], crane_parts, "PortCrane", [10.4, 0.0, -7.8], -90.0)
    _mount_static_prefab(base["render_items"], boat_parts, "PortMotorboat", [4.8, -0.35, 3.2], 90.0)

    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    ces._mount_door_group(
        doors, door_colliders, lab_door_parts,
        group_id="port_lab_airlock",
        world_pos=[-11.6, 0.0, -9.8],
        yaw_deg=0.0,
        door_kind="normal",
        width_m=1.75,
        swing_style="double_slide",
    )

    play_bounds = {"min_x": -30.0, "min_z": -28.0, "max_x": 28.0, "max_z": 32.0}
    return {
        "scene_id": "port",
        "source_bundle": PORT_BUNDLE,
        "source_prefab": "Location_Port",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [28.5, 32.5],
        "spawn": [-2.0, 0.0, 26.0],
        "chopper_pos": [3.5, 0.0, 27.5, -120.0],
        "has_builtin_ground": True,
        "ground_y": -0.08,
        "is_underground": False,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [
            {
                "id": "port_delivery_station",
                "kind": "port_delivery",
                "name": "Станция доставки порта (контракты и репутация)",
                "pos": [10.0, 0.0, 8.8],
                "yaw": 180.0,
            },
            {
                "id": "port_crane",
                "kind": "port_crane",
                "name": "Портовый кран (поднять затонувший ящик)",
                "pos": [9.4, 0.0, -6.5],
                "yaw": -90.0,
            },
            {
                "id": "port_sewer_manhole",
                "kind": "port_sewers_entry",
                "name": "Люк в Канализацию порта",
                "pos": [-3.8, 0.0, 2.5],
                "yaw": 0.0,
            },
            {
                "id": "port_lab_entrance",
                "kind": "port_lab_entry",
                "name": "Вход в Лабораторию «Генезис»",
                "pos": [-11.5, 0.0, -11.5],
                "yaw": 0.0,
            },
            {
                "id": "port_motorboat_dock",
                "kind": "port_dock_boat",
                "name": "Причал (Моторная лодка)",
                "pos": [3.0, 0.0, 6.2],
                "yaw": 90.0,
            },
        ],
        "chests": [
            {"id": "port_dock_crate_1", "name": "Портовый контейнер", "pos": [-7.0, 0.0, 7.5], "quat": [0, 0, 0, 1], "loot_table": "port_dock_crate", "fallback_loot_table": "yellow_crate", "prefab": "crate"},
            {"id": "port_pier_crate", "name": "Ящик на пирсе", "pos": [9.8, 0.0, -1.5], "quat": [0, 0, 0, 1], "loot_table": "port_dock_crate", "fallback_loot_table": "yellow_crate", "prefab": "crate"},
        ],
        "npcs": [
            {"id": "port_jake", "kind": "port_delivery", "name": "Джейк (диспетчер доставки)", "pos": [8.2, 0.0, 9.8], "yaw": 160.0, "rig": "trader_npc"},
        ],
        "enemy_spawns": [
            {"type": "roaming_zombie", "pos": [-5.0, 0.0, 14.0], "yaw": 170.0},
            {"type": "fast_biter", "pos": [2.5, 0.0, 10.5], "yaw": 195.0},
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [-11.0, 0.0, -2.5], "yaw": 80.0},
            {"type": "fetid_corpse", "fallback": "floater_bloater", "pos": [8.8, 0.0, -3.5], "yaw": 180.0},
        ],
    }


def _compile_sewers(
    zf: zipfile.ZipFile,
    G_sewers: dict[str, Any],
    G_sdoor: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    shift = (0.0, 0.0, 0.0)
    base = ces._extract_scene_base(
        zf, G_sewers, "Location_Port_Sewers", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadow", "attackcollider", "floorcollider"),
    )
    sewer_cols = _extract_sewer_wall_colliders(G_sewers, "Location_Port_Sewers", shift)

    sdoor_parts = ces._extract_prefab_parts(G_sdoor, "sewerage_door_02", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    sewer_door_specs = [
        (-7.5, -12.0, 0.0, "normal", 1.35),
        (8.0, -9.0, 90.0, "normal", 1.35),
        (8.0, 3.0, 90.0, "normal", 1.35),
        (0.5, 6.0, 0.0, "normal", 1.35),
    ]
    for di, (dx, dz, yaw, dkind, dw) in enumerate(sewer_door_specs):
        ces._mount_door_group(
            doors, door_colliders, sdoor_parts,
            group_id=f"sewer_d{di}",
            world_pos=[dx, 0.0, dz],
            yaw_deg=yaw,
            door_kind=dkind,
            width_m=dw,
            swing_style="hinge",
        )

    play_bounds = {"min_x": -25.0, "min_z": -23.0, "max_x": 20.0, "max_z": 17.0}
    return {
        "scene_id": "sewers",
        "source_bundle": SEWERS_BUNDLE,
        "source_prefab": "Location_Port_Sewers",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [27.0, 25.0],
        "spawn": [-7.0, 0.0, -14.0],
        "has_builtin_ground": True,
        "ground_y": -0.18,
        "is_underground": True,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": sewer_cols,
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [
            {
                "id": "sewer_exit_ladder",
                "kind": "sewer_exit_to_port",
                "name": "Лестница наверх (в Порт)",
                "pos": [-7.5, 0.0, -15.5],
                "yaw": 0.0,
            },
            {
                "id": "sewer_risk_ladder_east",
                "kind": "sewer_risk_ladder",
                "name": "Аварийная лестница на верхний ярус (РИСК: обвал!)",
                "pos": [6.0, 0.0, -15.0],
                "yaw": 90.0,
                "wing": "east_cellar",
            },
            {
                "id": "sewer_risk_ladder_west",
                "kind": "sewer_risk_ladder",
                "name": "Аварийная лестница в отсек насосов (РИСК: обвал!)",
                "pos": [-17.5, 0.0, 6.0],
                "yaw": -90.0,
                "wing": "west_pumps",
            },
        ],
        "chests": [
            {"id": "sewer_boat_chest_1", "name": "Ящик канализации (детали катера)", "pos": [5.5, 0.0, -14.0], "quat": [0, 0, 0, 1], "loot_table": "sewer_boat_parts", "fallback_loot_table": "yellow_crate", "prefab": "crate", "guaranteed_items": ["propeller", "rubber_hose"]},
            {"id": "sewer_boat_chest_2", "name": "Ящик насосной станции", "pos": [-14.0, 0.0, 12.5], "quat": [0, 0, 0, 1], "loot_table": "sewer_boat_parts", "fallback_loot_table": "yellow_crate", "prefab": "crate", "guaranteed_items": ["water_pump", "glass"]},
            {"id": "sewer_vault_chest", "name": "Хранилище канализации", "pos": [-12.0, 0.0, -19.0], "quat": [0, 0, 0, 1], "loot_table": "sewer_boat_parts", "fallback_loot_table": "red_crate", "prefab": "crate", "guaranteed_items": ["glass", "rubber_hose"]},
        ],
        "npcs": [],
        "enemy_spawns": [
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [-6.5, 0.0, -9.5], "yaw": 180.0},
            {"type": "fetid_corpse", "fallback": "floater_bloater", "pos": [5.0, 0.0, -11.0], "yaw": 210.0},
            {"type": "berserker", "fallback": "frenzied_giant", "pos": [5.5, 0.0, -7.5], "yaw": 140.0},
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [0.5, 0.0, 8.0], "yaw": 90.0},
            {"type": "fetid_corpse", "fallback": "floater_bloater", "pos": [-16.0, 0.0, 8.0], "yaw": 45.0},
            {"type": "berserker", "fallback": "frenzied_giant", "pos": [-13.0, 0.0, 12.0], "yaw": 0.0},
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [-11.5, 0.0, -18.5], "yaw": 160.0},
        ],
    }


def _compile_genesis_lab(
    zf: zipfile.ZipFile,
    G_lab: dict[str, Any],
    G_lab_b: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    shift = (0.0, 0.0, 0.0)
    base = ces._extract_scene_base(
        zf, G_lab, "Location_Port_Lab_level1_SOBuild", mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadow", "attackcollider", "groundcollider", "extendedcollider", "miasm"),
    )

    clean_cols = [
        c for c in base["colliders"]
        if (c["pos"][1] + c["size"][1] * 0.5 > 0.25)
        and not (c["size"][0] > 12.0 and c["size"][2] > 12.0)
        and c["pos"][2] <= 8.0
    ]

    bio_parts = ces._extract_prefab_parts(G_lab, "LocationObject_BioGenerator", mat_names)
    term_parts = ces._extract_prefab_parts(G_lab_b, "LocationObject_Terminal_Laboratory", mat_names)
    ddoor_parts = ces._extract_prefab_parts(G_lab, "LocationObject_Laboratory_doubledoor", mat_names)

    so_items = _extract_lab_so_items(zf, env_cache, mat_names)
    base["render_items"] = so_items + base["render_items"]

    _mount_static_prefab(base["render_items"], bio_parts, "LabBioreactor", [1.5, 0.0, -10.2], 0.0)
    _mount_static_prefab(base["render_items"], term_parts, "LabTerminal", [9.2, 0.0, -10.5], 180.0)

    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    lab_door_specs = [
        ("lab_sector_a1_gate", -3.0, -12.0, 90.0, "bioreactor_a1", 1.75),
        ("lab_sector_a2_gate", 14.5, -12.0, 90.0, "bioreactor_a2", 1.75),
        ("lab_a1_containment", -24.0, -18.0, 0.0, "normal", 1.65),
        ("lab_a2_boss_gate", 24.0, -38.0, 0.0, "normal", 1.65),
    ]
    for gid, dx, dz, yaw, dkind, dw in lab_door_specs:
        ces._mount_door_group(
            doors, door_colliders, ddoor_parts,
            group_id=gid,
            world_pos=[dx, 0.0, dz],
            yaw_deg=yaw,
            door_kind=dkind,
            width_m=dw,
            swing_style="double_slide",
        )

    play_bounds = {"min_x": -40.0, "min_z": -64.0, "max_x": 48.0, "max_z": 6.0}
    return {
        "scene_id": "genesis_lab",
        "source_bundle": LAB_S14_BUNDLE,
        "source_prefab": "Location_Port_Lab_level1_SOBuild",
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [52.0, 68.0],
        "spawn": [6.0, 0.0, -12.0],
        "has_builtin_ground": True,
        "ground_y": -0.18,
        "is_underground": True,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": clean_cols,
        "lights": [lt for lt in base["lights"] if lt["pos"][2] <= 8.0][:32],
        "triggers": base["triggers"],
        "terminals": [
            {
                "id": "lab_exit_port",
                "kind": "lab_exit_to_port",
                "name": "Лифт наверх (в Порт)",
                "pos": [6.0, 0.0, -9.2],
                "yaw": 0.0,
            },
            {
                "id": "lab_bioreactor",
                "kind": "lab_terminal",
                "name": "Биореактор «Генезис» (топливо и питание секторов)",
                "pos": [2.0, 0.0, -12.0],
                "yaw": 0.0,
            },
            {
                "id": "lab_perk_terminal",
                "kind": "lab_terminal",
                "name": "Терминал Лаборатории (перки, угрозы, Сектор A1/A2)",
                "pos": [9.0, 0.0, -12.0],
                "yaw": 180.0,
            },
        ],
        "chests": [
            {"id": "lab_a1_locker", "name": "Шкафчик Сектора A1 (карты А)", "pos": [-26.0, 0.0, -24.0], "quat": [0, 0, 0, 1], "loot_table": "lab_sector_a_crate", "fallback_loot_table": "red_crate", "prefab": "crate", "guaranteed_items": ["lab_card_a"]},
            {"id": "lab_a1_boss_chest", "name": "Контейнер босса A1 (Некро-Гибрид)", "pos": [-11.0, 0.0, -54.0], "quat": [0, 0, 0, 1], "loot_table": "lab_boss_chest", "fallback_loot_table": "red_crate", "prefab": "crate", "guaranteed_items": ["lab_card_a", "titanium_bar"]},
            {"id": "lab_a2_locker", "name": "Шкафчик Сектора A2", "pos": [24.0, 0.0, -24.0], "quat": [0, 0, 0, 1], "loot_table": "lab_sector_a_crate", "fallback_loot_table": "red_crate", "prefab": "crate", "guaranteed_items": ["lab_card_a"]},
            {"id": "lab_a2_boss_chest", "name": "Контейнер босса A2 (Каррион Mk VII)", "pos": [24.0, 0.0, -52.5], "quat": [0, 0, 0, 1], "loot_table": "lab_boss_chest", "fallback_loot_table": "red_crate", "prefab": "crate", "guaranteed_items": ["lab_card_a", "carbon_fiber"]},
        ],
        "npcs": [],
        "enemy_spawns": [
            {"type": "lab_screamer", "fallback": "fast_biter", "pos": [-9.5, 0.0, -12.0], "yaw": 90.0, "sector": "A1"},
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [-25.0, 0.0, -22.0], "yaw": 180.0, "sector": "A1"},
            {"type": "lab_juggernaut", "fallback": "toxic_abomination", "pos": [-26.0, 0.0, -39.0], "yaw": 135.0, "sector": "A1"},
            {"type": "necrotic_hybrid", "fallback": "blind_one", "pos": [-11.0, 0.0, -52.0], "yaw": 0.0, "sector": "A1", "is_boss": True},
            {"type": "lab_screamer", "fallback": "fast_biter", "pos": [18.5, 0.0, -12.0], "yaw": -90.0, "sector": "A2"},
            {"type": "toxic_spewer", "fallback": "toxic_spitter", "pos": [24.0, 0.0, -22.5], "yaw": 180.0, "sector": "A2"},
            {"type": "lab_juggernaut", "fallback": "frenzied_giant", "pos": [37.0, 0.0, -32.0], "yaw": -90.0, "sector": "A2"},
            {"type": "carrion_mk7", "fallback": "blind_one", "pos": [24.0, 0.0, -50.0], "yaw": 0.0, "sector": "A2", "is_boss": True},
        ],
    }


def _compile_watchtower(
    zf: zipfile.ZipFile,
    scene_id: str,
    prefab_name: str,
    G_wt: dict[str, Any],
    G_pwt: dict[str, Any],
    mat_names: dict[str, str],
    cab_to_bundle: dict[str, str],
    env_cache: dict[str, Any],
    aabb_cache: ces.MeshAabbCache,
    mount_gate: bool,
    mount_police_props: bool,
) -> dict[str, Any]:
    shift = (0.0, 0.0, 5.0)
    base = ces._extract_scene_base(
        zf, G_wt, prefab_name, mat_names, cab_to_bundle, env_cache, aabb_cache,
        origin_shift=shift,
        skip_path_tokens=("minimap", "shadow", "attack_collider", "resourcechecker"),
    )

    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    if mount_gate:
        gate_parts = ces._extract_prefab_parts(G_wt, "Watchtower_Gate", mat_names)
        ces._mount_door_group(
            doors, door_colliders, gate_parts,
            group_id=f"{scene_id}_gate",
            world_pos=[0.0, 0.0, -2.9],
            yaw_deg=0.0,
            door_kind="normal",
            width_m=2.2,
            swing_style="double_slide",
        )

    if mount_police_props:
        comp_parts = ces._extract_prefab_parts(G_pwt, "WatchtowerPoliceComputers", mat_names)
        eng_parts = ces._extract_prefab_parts(G_pwt, "WatchtowerPoliceEngine", mat_names)
        _mount_static_prefab(base["render_items"], comp_parts, "WTPoliceComputers", [-4.6, 0.0, 6.2], 45.0)
        _mount_static_prefab(base["render_items"], eng_parts, "WTPoliceEngine", [4.6, 0.0, 6.2], -45.0)

    is_north = (scene_id == "watchtower_north")
    region_label = "Дубовая роща и Зимние зоны" if is_north else "Блэкпорт ПУ и Болота"
    play_bounds = {"min_x": -22.0, "min_z": -22.0, "max_x": 22.0, "max_z": 22.0}
    return {
        "scene_id": scene_id,
        "source_bundle": WATCHTOWER_BUNDLE,
        "source_prefab": prefab_name,
        "origin_shift": list(shift),
        "bounds": play_bounds,
        "exit_border": [23.5, 23.5],
        "spawn": [0.0, 0.0, -14.0],
        "chopper_pos": [-5.2, 0.0, -14.5, 20.0],
        "has_builtin_ground": False,
        "ground_y": -0.05,
        "is_underground": False,
        "watchtower_region": "north" if is_north else "east",
        "unlocks_label": region_label,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "triggers": base["triggers"],
        "terminals": [
            {
                "id": f"{scene_id}_generator_pad",
                "kind": "watchtower_generator",
                "name": f"Площадка генератора вышки (откроет: {region_label})",
                "pos": [0.0, 0.0, 2.2],
                "yaw": 0.0,
            },
        ],
        "chests": [
            {
                "id": f"{scene_id}_supply_crate",
                "name": "Ящик сторожевой вышки",
                "pos": [4.5, 0.0, 4.5],
                "quat": [0, 0, 0, 1],
                "loot_table": "watchtower_crate",
                "fallback_loot_table": "yellow_crate",
                "prefab": "crate",
            },
        ],
        "npcs": [],
        "enemy_spawns": [
            {"type": "fast_biter", "pos": [-3.5, 0.0, -5.0], "yaw": 160.0},
            {"type": "fast_biter", "pos": [4.0, 0.0, -4.5], "yaw": 200.0},
            {"type": "floater_bloater", "pos": [4.2, 0.0, 2.5], "yaw": 180.0},
            {"type": "toxic_abomination", "pos": [-4.5, 0.0, 5.5], "yaw": 140.0},
        ],
        "arena_spawns": [
            [-11.5, 0.0, -9.0],
            [11.5, 0.0, -9.0],
            [-11.5, 0.0, 6.0],
            [11.5, 0.0, 6.0],
            [0.0, 0.0, -13.0],
            [0.0, 0.0, 13.5],
        ],
    }


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    index = json.loads((PACKS_DIR / "index.json").read_text(encoding="utf-8"))
    mat_names = {v: k for k, v in index.get("mat_by_name", {}).items()}
    cab_to_bundle = index.get("cab_to_bundle", {})

    mesh_toc = ces._read_lpk_toc(PACKS_DIR / "meshes.ldoepak")
    mat_toc = ces._read_lpk_toc(PACKS_DIR / "materials.ldoepak")
    aabb_cache = ces.MeshAabbCache(PACKS_DIR / "meshes.ldoepak", mesh_toc)
    env_cache: dict[str, Any] = {}

    compiled: dict[str, Any] = {}
    with zipfile.ZipFile(APK_PATH, "r") as zf:
        def load_graph(bname: str) -> dict[str, Any]:
            if bname not in env_cache:
                env_cache[bname] = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            return ces._load_bundle_extended(env_cache[bname])

        G_port = load_graph(PORT_BUNDLE)
        G_pprops = load_graph(PORT_PROPS_BUNDLE)
        G_boat = load_graph(BOAT_PROP_BUNDLE)
        G_sewers = load_graph(SEWERS_BUNDLE)
        G_sdoor = load_graph(SEWERS_DOOR_BUNDLE)
        G_lab = load_graph(LAB_S14_BUNDLE)
        G_lab_b = load_graph(LAB_B_BUNDLE)
        G_wt = load_graph(WATCHTOWER_BUNDLE)
        G_pwt = load_graph(POLICE_WT_PROPS_BUNDLE)

        compiled["port"] = _compile_port(zf, G_port, G_pprops, G_boat, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["sewers"] = _compile_sewers(zf, G_sewers, G_sdoor, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["genesis_lab"] = _compile_genesis_lab(zf, G_lab, G_lab_b, mat_names, cab_to_bundle, env_cache, aabb_cache)
        compiled["watchtower_north"] = _compile_watchtower(
            zf, "watchtower_north", "WatchTower", G_wt, G_pwt, mat_names, cab_to_bundle, env_cache, aabb_cache,
            mount_gate=True, mount_police_props=False,
        )
        compiled["watchtower_east"] = _compile_watchtower(
            zf, "watchtower_east", "Location_WatchTower_Police", G_wt, G_pwt, mat_names, cab_to_bundle, env_cache, aabb_cache,
            mount_gate=False, mount_police_props=True,
        )

    aabb_cache.close()

    total_missing_meshes = 0
    total_missing_mats = 0
    total_unreach = 0
    total_doors_bad = 0
    for sid, sc in compiled.items():
        miss_m, miss_mat = ces._verify_asset_coverage(sc, mesh_toc, mat_toc)
        total_missing_meshes += len(miss_m)
        total_missing_mats += len(miss_mat)
        val = ces._validate_and_snap_markers(sc)
        total_unreach += val["unreachable"]
        total_doors_bad += val["doors_bad"]
        b = sc["bounds"]
        print(
            f"  [ENDGAME SCENE] {sid:16s} | render={len(sc['render_items']):4d} "
            f"cols={len(sc['colliders']):3d} doors={len(sc['doors']):2d} ({len(sc['door_colliders']):2d} grp, ok={val['doors_ok']}/{len(sc['door_colliders'])}) "
            f"lights={len(sc['lights']):2d} terms={len(sc['terminals'])} chests={len(sc['chests'])} enemies={len(sc['enemy_spawns'])} "
            f"miss_mesh={len(miss_m)} miss_mat={len(miss_mat)} "
            f"spawn={sc['spawn']} bounds=[{b['min_x']},{b['max_x']}]x[{b['min_z']},{b['max_z']}] "
            f"bfs_ok={val['reachable_cells']} snap={val['snapped']} unreach={val['unreachable']}"
        )

    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps(compiled, separators=(",", ":")), encoding="utf-8")
    sz_kb = OUT_PATH.stat().st_size / 1024.0
    print(f"[DONE] Compiled {len(compiled)} endgame scenes -> {OUT_PATH} ({sz_kb:.1f} KB) in {time.time() - t0:.1f}s")
    assert total_missing_meshes == 0, f"Found {total_missing_meshes} missing meshes!"
    assert total_missing_mats == 0, f"Found {total_missing_mats} missing mats!"
    assert total_unreach == 0, f"Found {total_unreach} unreachable markers!"
    assert total_doors_bad == 0, f"Found {total_doors_bad} bad doors!"


if __name__ == "__main__":
    main()
