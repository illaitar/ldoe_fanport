"""Compiles all 5 real APK Bunker Bravo 3D scenes into SceneAssembler-compatible JSON.

Discovered APK bundles & Unity prefabs:
  - bravo_surface : 1099a87e50ec36831eac167aeec2204e.bundle :: Decor_Bunker_B
                    + 599bf9b797a2f8002be4e5bc21bfd97b.bundle :: BunkerBravoElevator, BunkerBravoGeneratorPlacer
  - bravo_lobby   : 1099a87e50ec36831eac167aeec2204e.bundle :: Bunker_Bravo_Lobby
                    + real APK lobby terminal prefabs & Bunker_bravo_single_door / Bunker_bravo_doubledoor
  - bravo_floor2  : 1099a87e50ec36831eac167aeec2204e.bundle :: Bunker_Bravo_Level_0 (Laboratory, Boss: Liquidator)
  - bravo_floor3  : 1099a87e50ec36831eac167aeec2204e.bundle :: Bunker_Bravo_Level_1 (Reactor Zone, Boss: Dr. Dread)
  - bravo_floor4  : 1099a87e50ec36831eac167aeec2204e.bundle :: Bunker_Bravo_Level_2 (Cooling System, Boss: Cocoon)

Output: /Users/nik/Desktop/AI-Projects/ldoe/scratch/bravo_scenes_compiled.json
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
OUT_PATH = ROOT_DIR / "scratch" / "bravo_scenes_compiled.json"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import compile_extra_scenes as ces
import compile_scenes as cs

BRAVO_MAIN_BUNDLE = "1099a87e50ec36831eac167aeec2204e.bundle"
BRAVO_PROPS_BUNDLE = "599bf9b797a2f8002be4e5bc21bfd97b.bundle"


def _extract_bravo_geometry(
    G: dict[str, Any],
    root_name: str,
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
    skip_tokens: tuple[str, ...],
) -> dict[str, Any]:
    sf, gos, trs, mfs, mrs, smrs = G["sf"], G["gos"], G["trs"], G["mfs"], G["mrs"], G["smrs"]
    bcs, ccs, lights_by_go = G["bcs"], G["ccs"], G["lights"]

    rtp = ces._find_root_tp(G, root_name)
    render_items: list[dict[str, Any]] = []
    colliders: list[dict[str, Any]] = []
    lights: list[dict[str, Any]] = []
    minimap_rooms: list[dict[str, Any]] = []

    wmin = np.array([1e9, 1e9, 1e9], dtype=np.float64)
    wmax = np.array([-1e9, -1e9, -1e9], dtype=np.float64)

    for tp, wm, aw, cur in ces._walk_subtree(G, rtp):
        if not aw:
            continue
        gp = trs[tp].m_GameObject.path_id
        nm = gos[gp].m_Name
        low = cur.lower()
        nlow = nm.lower()

        pos, quat, sc = cs._mat_to_godot_trs(wm)

        if "minimap_room" in nlow:
            minimap_rooms.append({"name": nm, "pos": [round(pos[0], 2), 0.0, round(pos[2], 2)]})

        if any(sk in low for sk in skip_tokens):
            continue

        lt = lights_by_go.get(gp)
        if lt is not None and getattr(lt, "m_Enabled", True):
            lc = lt.m_Color
            lights.append({
                "pos": [round(pos[0], 3), round(pos[1], 3), round(pos[2], 3)],
                "color": [round(float(lc.r), 3), round(float(lc.g), 3), round(float(lc.b), 3)],
                "energy": round(float(getattr(lt, "m_Intensity", 1.0)), 3),
                "range": round(float(getattr(lt, "m_Range", 8.0)), 2),
                "type": int(getattr(lt, "m_Type", 2)),
            })

        skip_col = any(
            t in low
            for t in (
                "attackcollider",
                "resourcechecker",
                "minimap",
                "groundcollider",
                "floorcollider",
                "ceiling",
                "ragdoll",
            )
        )
        if not skip_col and "obstacles" in low:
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
                cy = float(wc[1])
                y_bot = cy - wsz[1] * 0.5
                y_top = cy + wsz[1] * 0.5
                if y_top <= 0.15 or y_bot >= 2.2:
                    continue
                colliders.append({
                    "name": nm,
                    "pos": [round(-float(wc[0]), 3), round(cy, 3), round(float(wc[2]), 3)],
                    "size": [round(wsz[0], 3), round(wsz[1], 3), round(wsz[2], 3)],
                    "quat": quat,
                })
            for cc in ccs.get(gp, []):
                if not cc.m_Enabled or cc.m_IsTrigger:
                    continue
                c = cc.m_Center
                wc = wm @ np.array([float(c.x), float(c.y), float(c.z), 1.0], dtype=np.float64)
                rad = max(0.15, abs(float(cc.m_Radius) * max(abs(sc[0]), abs(sc[2]))))
                h = max(rad * 2.0, abs(float(cc.m_Height) * abs(sc[1])))
                cy = float(wc[1])
                if cy + h * 0.5 <= 0.15 or cy - h * 0.5 >= 2.2:
                    continue
                colliders.append({
                    "name": f"{nm}_cap",
                    "pos": [round(-float(wc[0]), 3), round(cy, 3), round(float(wc[2]), 3)],
                    "size": [round(rad * 2.0, 3), round(h, 3), round(rad * 2.0, 3)],
                    "quat": [0.0, 0.0, 0.0, 1.0],
                })

        if "minimap" in low or "shadowcaster" in low or "shadow_caster" in low or "shadows" in nlow:
            continue
        r = mrs.get(gp)
        mf = mfs.get(gp)
        mesh_pptr = mf.m_Mesh if mf is not None else None
        if r is None or not getattr(r, "m_Enabled", True) or mesh_pptr is None:
            sr = smrs.get(gp)
            if sr is None or not getattr(sr, "m_Enabled", True):
                continue
            r = sr
            mesh_pptr = getattr(sr, "m_Mesh", None)
        mk = cs._pptr_resolve(sf, mesh_pptr)
        if not mk or mk.startswith("unity default resources:"):
            continue
        mats = [cs._pptr_resolve(sf, mp) for mp in (getattr(r, "m_Materials", []) or [])]
        if mats and all(
            any(skm in mat_names.get(m, "").lower() for skm in ("shadow_caster", "walls_minimap", "floor_minimap", "minimap_fence", "elevator_light"))
            for m in mats
            if m
        ):
            continue

        render_items.append({
            "name": nm,
            "mesh": mk,
            "mats": mats,
            "pos": pos,
            "quat": quat,
            "scale": sc,
        })
        ab = aabb_cache.get(mk)
        if ab is not None:
            _vc, b0, b1 = ab
            R = cs._quat_to_mat4(tuple(quat))[:3, :3] @ np.diag(sc)
            pts = np.array([[cx, cy, cz] for cx in (b0[0], b1[0]) for cy in (b0[1], b1[1]) for cz in (b0[2], b1[2])])
            wpts = (R @ pts.T).T + np.array(pos, dtype=np.float64)
            wmin = np.minimum(wmin, wpts.min(axis=0))
            wmax = np.maximum(wmax, wpts.max(axis=0))

    if wmin[0] > 1e8:
        wmin = np.array([-30.0, 0.0, -30.0])
        wmax = np.array([30.0, 3.0, 30.0])

    return {
        "bounds": {
            "min_x": round(float(wmin[0]), 2),
            "min_z": round(float(wmin[2]), 2),
            "max_x": round(float(wmax[0]), 2),
            "max_z": round(float(wmax[2]), 2),
        },
        "render_items": render_items,
        "rooms": {},
        "colliders": colliders,
        "lights": lights,
        "minimap_rooms": minimap_rooms,
    }


def _place_prefab_static(
    render_items: list[dict[str, Any]],
    parts: list[dict[str, Any]],
    prefix: str,
    world_pos: list[float],
    yaw_deg: float,
    only_tokens: tuple[str, ...] = (),
) -> None:
    for p in parts:
        if only_tokens and not any(tok in p["name"].lower() for tok in only_tokens):
            continue
        wp, wq, ws = ces._compose_trs(world_pos, yaw_deg, p)
        render_items.append({
            "name": f"{prefix}_{p['name']}",
            "mesh": p["mesh"],
            "mats": p["mats"],
            "pos": wp,
            "quat": wq,
            "scale": ws,
        })


def _mount_bravo_doors(
    doors_out: list[dict[str, Any]],
    door_cols_out: list[dict[str, Any]],
    single_parts: list[dict[str, Any]],
    double_parts: list[dict[str, Any]],
    specs: list[tuple[str, float, float, float, str, bool]],
) -> None:
    for gid, x, z, yaw_deg, dkind, is_double in specs:
        parts = double_parts if is_double else single_parts
        width_m = 2.6 if is_double else 1.4
        style = "double_slide" if is_double else "slide"
        ces._mount_door_group(
            doors_out,
            door_cols_out,
            parts,
            group_id=gid,
            world_pos=[x, 0.0, z],
            yaw_deg=yaw_deg,
            door_kind=dkind,
            width_m=width_m,
            swing_style=style,
        )


def _validate_bravo_scene(
    scene: dict[str, Any],
    mesh_toc: dict[str, Any],
    mat_toc: dict[str, Any],
) -> dict[str, Any]:
    stats = ces._validate_and_snap_markers(scene)
    gv = ces.GridValidator(scene["bounds"], scene["colliders"])
    reach = gv.bfs_from(scene["spawn"][0], scene["spawn"][2])

    for hz in scene.get("hazards", []):
        pt, _ = gv.snap_to_reachable(reach, hz["pos"], max_r=6.0)
        gx, gz = gv.w2c(pt[0], pt[2])
        if reach[gz, gx] == 0:
            stats["unreachable"] += 1
        hz["pos"] = pt

    for el in scene.get("elevators", []):
        pt, _ = gv.snap_to_reachable(reach, el["target_pos"], max_r=6.0)
        gx, gz = gv.w2c(pt[0], pt[2])
        if reach[gz, gx] == 0:
            stats["unreachable"] += 1
        el["target_pos"] = pt

    if scene.get("boss_spawn"):
        bs = scene["boss_spawn"]
        pt, _ = gv.snap_to_reachable(reach, bs["pos"], max_r=6.0)
        gx, gz = gv.w2c(pt[0], pt[2])
        if reach[gz, gx] == 0:
            stats["unreachable"] += 1
        bs["pos"] = pt

    missing_meshes: list[str] = []
    missing_mats: list[str] = []
    mesh_refs = 0
    for bucket in (scene.get("render_items", []), scene.get("doors", [])):
        for it in bucket:
            mk = str(it.get("mesh", ""))
            if mk:
                mesh_refs += 1
                if mk not in mesh_toc:
                    missing_meshes.append(mk)
            for matk in it.get("mats", []):
                if matk and matk not in mat_toc:
                    missing_mats.append(matk)

    stats["mesh_refs"] = mesh_refs
    stats["missing_meshes"] = len(set(missing_meshes))
    stats["missing_mats"] = len(set(missing_mats))
    stats["colliders"] = len(scene.get("colliders", []))
    stats["doors"] = len(scene.get("door_colliders", []))
    stats["lights"] = len(scene.get("lights", []))
    return stats


def _compile_surface(
    G_main: dict[str, Any],
    G_props: dict[str, Any],
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    base = _extract_bravo_geometry(
        G_main,
        "Decor_Bunker_B",
        mat_names,
        aabb_cache,
        skip_tokens=("minimap", "shadow_caster", "ceil_bunker", "/roof", "resourcechecker"),
    )

    elev_parts = ces._extract_prefab_parts(G_props, "BunkerBravoElevator", mat_names)
    gen_parts = ces._extract_prefab_parts(G_props, "BunkerBravoGeneratorPlacer", mat_names)
    table_parts = ces._extract_prefab_parts(G_main, "BunkerBravo_table_indicator_panel", mat_names)

    _place_prefab_static(base["render_items"], elev_parts, "BravoSurfaceElev", [0.0, 0.0, 4.5], 0.0)
    _place_prefab_static(base["render_items"], gen_parts, "BravoSurfaceGen", [-3.4, 0.0, 2.4], 90.0)
    _place_prefab_static(base["render_items"], table_parts, "BravoSurfaceConsole", [3.4, 0.0, 2.4], -90.0)

    play_bounds = {"min_x": -22.0, "min_z": -22.0, "max_x": 22.0, "max_z": 22.0}
    return {
        "scene_id": "bravo_surface",
        "floor_idx": 0,
        "source_bundle": BRAVO_MAIN_BUNDLE,
        "source_prefab": "Decor_Bunker_B",
        "bounds": play_bounds,
        "exit_border": [23.8, 23.8],
        "spawn": [0.0, 0.0, -14.0],
        "chopper_pos": [5.5, 0.0, -15.5, 25.0],
        "has_builtin_ground": False,
        "ground_y": -0.05,
        "render_items": base["render_items"],
        "doors": [],
        "door_colliders": [],
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "elevators": [
            {"kind": "entrance", "name": "BravoSurfaceLift", "pos": [0.0, 0.0, 4.5], "target_pos": [0.0, 0.0, 2.5]},
        ],
        "terminals": [
            {"id": "bravo_surface_generator", "kind": "generator", "name": "Генератор бункера «Браво»", "pos": [-3.0, 0.0, 2.2]},
            {"id": "bravo_surface_terminal", "kind": "access_card", "name": "Терминал входа «Браво»", "pos": [3.0, 0.0, 2.2]},
        ],
        "chests": [
            {"id": "bravo_surf_locker", "name": "Армейский шкафчик «Браво»", "pos": [6.5, 0.0, -10.5], "loot_table": "bravo_lobby_crate", "prefab": "bunker_locker"},
        ],
        "enemy_spawns": [
            {"type": "roaming_zombie", "pos": [-7.5, 0.0, -14.0], "yaw": 45.0, "is_patrol": False},
            {"type": "fast_biter", "pos": [8.5, 0.0, -12.0], "yaw": -60.0, "is_patrol": False},
            {"type": "toxic_spitter", "pos": [-6.0, 0.0, -6.0], "yaw": 20.0, "is_patrol": False},
        ],
        "hazards": [],
        "boss_spawn": {},
    }


def _compile_lobby(
    G_main: dict[str, Any],
    G_props: dict[str, Any],
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    base = _extract_bravo_geometry(
        G_main,
        "Bunker_Bravo_Lobby",
        mat_names,
        aabb_cache,
        skip_tokens=("minimap", "shadow_caster", "attackcollider", "resourcechecker"),
    )

    single_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_single_door", mat_names)
    double_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_doubledoor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_bravo_doors(
        doors,
        door_colliders,
        single_door,
        double_door,
        [
            ("bravo_lobby_d0", -12.0, 11.5, 90.0, "normal", False),
            ("bravo_lobby_d1", -19.25, 13.5, 90.0, "normal", False),
            ("bravo_lobby_d2", -22.0, 3.5, 90.0, "normal", False),
            ("bravo_lobby_d3", -19.25, 9.5, 90.0, "normal", False),
        ],
    )

    # Mount real APK Bravo terminal station props in Lobby rooms
    term_props = [
        ("BunkerBravo_table_indicator_panel", "MainConsole", [-11.0, 0.0, 15.0], 0.0, ()),
        ("BunkerBravo_turret_control_panel", "TurretTerm", [-4.0, 0.0, 13.0], -90.0, ("repaired", "indicator")),
        ("BunkerBravo_alarm_system_panel", "PatrolTerm", [-4.0, 0.0, 18.0], -90.0, ("repaired", "indicator")),
        ("BunkerBravo_storage52_switch", "LocksTerm", [-17.0, 0.0, 11.0], 90.0, ("repaired", "indicator")),
        ("BunkerBravo_ventilation_machine", "VentTerm", [-15.0, 0.0, 0.5], 0.0, ("repaired", "indicator")),
        ("BunkerBravo_red_water_valve", "WaterTerm", [-24.0, 0.0, 11.0], 90.0, ("repaired", "indicator")),
    ]
    for pname, pref, ppos, pyaw, tokens in term_props:
        parts = ces._extract_prefab_parts(G_main, pname, mat_names)
        _place_prefab_static(base["render_items"], parts, pref, ppos, pyaw, tokens)

    return {
        "scene_id": "bravo_lobby",
        "floor_idx": 1,
        "source_bundle": BRAVO_MAIN_BUNDLE,
        "source_prefab": "Bunker_Bravo_Lobby",
        "bounds": base["bounds"],
        "spawn": [3.5, 0.0, 2.0],
        "has_builtin_ground": True,
        "ground_y": 0.0,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "elevators": [
            {"kind": "entrance", "name": "BravoLobbySurfaceElev", "pos": [5.89, 0.0, 2.08], "target_pos": [3.5, 0.0, 2.0]},
            {"kind": "cargo", "name": "BravoLobbyFloorLift", "pos": [-15.01, 0.0, 19.96], "target_pos": [-15.0, 0.0, 17.5]},
        ],
        "terminals": [
            {"id": "bravo_main_terminal", "kind": "bravo_console", "buff_id": "", "name": "Главный терминал бункера «Браво»", "pos": [-9.5, 0.0, 15.0]},
            {"id": "bravo_term_turrets", "kind": "bravo_buff", "buff_id": "turret_deactivation", "name": "Терминал: Отключение турелей", "pos": [-4.0, 0.0, 13.0]},
            {"id": "bravo_term_patrol", "kind": "bravo_buff", "buff_id": "patrol_cancel", "name": "Терминал: Отмена патруля", "pos": [-4.0, 0.0, 18.0]},
            {"id": "bravo_term_locks", "kind": "bravo_buff", "buff_id": "opening_locks", "name": "Терминал: Открытие замков", "pos": [-17.0, 0.0, 11.0]},
            {"id": "bravo_term_vent", "kind": "bravo_buff", "buff_id": "ventilation_clearance", "name": "Терминал: Очистка вентиляции", "pos": [-15.0, 0.0, 1.0]},
            {"id": "bravo_term_water", "kind": "bravo_buff", "buff_id": "water_pumps", "name": "Терминал: Водяные насосы", "pos": [-24.0, 0.0, 11.0]},
        ],
        "chests": [
            {"id": "bravo_lobby_locker_1", "name": "Шкафчик снабжения «Браво»", "pos": [-3.0, 0.0, 2.0], "loot_table": "bravo_lobby_crate", "prefab": "bunker_locker"},
            {"id": "bravo_lobby_locker_2", "name": "Аптечка радиационной защиты", "pos": [-15.0, 0.0, 5.0], "loot_table": "bravo_antirad_locker", "prefab": "bunker_locker"},
        ],
        "enemy_spawns": [],
        "hazards": [],
        "boss_spawn": {},
    }


def _compile_floor2(
    G_main: dict[str, Any],
    G_props: dict[str, Any],
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    base = _extract_bravo_geometry(
        G_main,
        "Bunker_Bravo_Level_0",
        mat_names,
        aabb_cache,
        skip_tokens=("minimap", "shadow_caster", "attackcollider", "resourcechecker"),
    )
    single_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_single_door", mat_names)
    double_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_doubledoor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_bravo_doors(
        doors,
        door_colliders,
        single_door,
        double_door,
        [
            ("bravo_f2_d0", -5.98, 1.97, 90.0, "normal", False),
            ("bravo_f2_d1", -1.98, 5.97, 0.0, "normal", False),
            ("bravo_f2_d2", -23.03, 14.32, 0.0, "normal", False),
            ("bravo_f2_d3", -20.48, 27.23, 90.0, "bravo_lock", False),
            ("bravo_f2_d4", -1.03, 29.63, 0.0, "normal", False),
            ("bravo_f2_d5", -33.23, 37.73, 0.0, "bravo_lock", False),
        ],
    )
    puddle_parts = ces._extract_prefab_parts(G_props, "bunker_bravo_puddle_radiation", mat_names)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F2_A", [-20.0, 0.02, 0.0], 0.0)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F2_B", [-23.0, 0.02, 12.0], 45.0)

    return {
        "scene_id": "bravo_floor2",
        "floor_idx": 2,
        "floor_title": "Этаж 2 — Лаборатория",
        "source_bundle": BRAVO_MAIN_BUNDLE,
        "source_prefab": "Bunker_Bravo_Level_0",
        "bounds": base["bounds"],
        "spawn": [-2.0, 0.0, 2.0],
        "has_builtin_ground": True,
        "ground_y": 0.0,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "elevators": [
            {"kind": "cargo", "name": "BravoFloor2Lift", "pos": [1.98, 0.0, 1.91], "target_pos": [-2.0, 0.0, 2.0]},
        ],
        "terminals": [],
        "chests": [
            {"id": "bravo_f2_chest_locked", "name": "Закрытый склад лаборатории (Карбон)", "pos": [-32.0, 0.0, 5.0], "loot_table": "bravo_floor2_elite", "prefab": "crate", "locked_by": "opening_locks"},
            {"id": "bravo_f2_chest_boss", "name": "Сейф Ликвидатора", "pos": [-14.8, 0.0, 40.0], "loot_table": "bravo_floor2_elite", "prefab": "crate"},
            {"id": "bravo_f2_chest_mid", "name": "Контейнер лаборатории", "pos": [3.0, 0.0, 22.0], "loot_table": "bravo_floor2_chest", "prefab": "crate"},
        ],
        "enemy_spawns": [
            {"type": "fast_biter", "pos": [-10.0, 0.0, 2.0], "yaw": 90.0, "is_patrol": False},
            {"type": "toxic_spitter", "pos": [-2.0, 0.0, 12.0], "yaw": 180.0, "is_patrol": False},
            {"type": "bunker_turret", "pos": [-20.0, 0.0, 0.0], "yaw": 90.0, "is_patrol": False, "is_turret": True},
            {"type": "bunker_turret", "pos": [-2.0, 0.0, 28.0], "yaw": 180.0, "is_patrol": False, "is_turret": True},
            {"type": "riot_zombie", "pos": [-23.0, 0.0, 12.0], "yaw": 0.0, "is_patrol": True},
            {"type": "toxic_abomination", "pos": [-28.0, 0.0, 0.0], "yaw": 90.0, "is_patrol": True},
            {"type": "floater_bloater", "pos": [-21.0, 0.0, 32.0], "yaw": 180.0, "is_patrol": True},
            {"type": "toxic_spitter", "pos": [-2.0, 0.0, 31.0], "yaw": 180.0, "is_patrol": False},
        ],
        "hazards": [
            {"id": "f2_vent_1", "kind": "vent_spores", "pos": [-2.0, 0.0, 12.0], "radius": 3.4, "cleared_by": "ventilation_clearance"},
            {"id": "f2_vent_2", "kind": "vent_spores", "pos": [-32.0, 0.0, 5.0], "radius": 3.2, "cleared_by": "ventilation_clearance"},
            {"id": "f2_water_1", "kind": "rad_water", "pos": [-20.0, 0.0, 0.0], "radius": 3.5, "cleared_by": "water_pumps"},
            {"id": "f2_puddle_1", "kind": "rad_puddle", "pos": [-23.0, 0.0, 12.0], "radius": 2.6, "cleared_by": ""},
        ],
        "boss_spawn": {
            "type": "liquidator",
            "name": "Ликвидатор",
            "pos": [-2.0, 0.0, 39.0],
            "yaw": 180.0,
        },
    }


def _compile_floor3(
    G_main: dict[str, Any],
    G_props: dict[str, Any],
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    base = _extract_bravo_geometry(
        G_main,
        "Bunker_Bravo_Level_1",
        mat_names,
        aabb_cache,
        skip_tokens=("minimap", "shadow_caster", "attackcollider", "resourcechecker"),
    )
    single_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_single_door", mat_names)
    double_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_doubledoor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_bravo_doors(
        doors,
        door_colliders,
        single_door,
        double_door,
        [
            ("bravo_f3_d0", -15.96, 31.0, 90.0, "normal", False),
            ("bravo_f3_d1", -29.96, 31.0, 90.0, "bravo_lock", False),
            ("bravo_f3_d2", 7.79, 28.25, 0.0, "normal", False),
            ("bravo_f3_d3", -3.21, 14.0, 0.0, "normal", False),
            ("bravo_f3_d4", -9.96, 13.0, 90.0, "normal", False),
            ("bravo_f3_d5", -7.96, 1.0, 90.0, "normal", False),
            ("bravo_f3_d6", -25.21, -2.25, 0.0, "bravo_lock", False),
            ("bravo_f3_d7", 3.42, -5.5, 0.0, "normal", False),
        ],
    )
    puddle_parts = ces._extract_prefab_parts(G_props, "bunker_bravo_puddle_radiation", mat_names)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F3_A", [-23.0, 0.02, 30.0], 0.0)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F3_B", [-22.0, 0.02, 14.0], 90.0)

    return {
        "scene_id": "bravo_floor3",
        "floor_idx": 3,
        "floor_title": "Этаж 3 — Зона реактора",
        "source_bundle": BRAVO_MAIN_BUNDLE,
        "source_prefab": "Bunker_Bravo_Level_1",
        "bounds": base["bounds"],
        "spawn": [-22.0, 0.0, 50.0],
        "has_builtin_ground": True,
        "ground_y": 0.0,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "elevators": [
            {"kind": "cargo", "name": "BravoFloor3Lift", "pos": [-25.96, 0.0, 49.0], "target_pos": [-22.0, 0.0, 50.0]},
        ],
        "terminals": [],
        "chests": [
            {"id": "bravo_f3_chest_locked", "name": "Закрытый склад реактора (Аккумуляторы)", "pos": [-32.0, 0.0, 28.0], "loot_table": "bravo_floor3_elite", "prefab": "crate", "locked_by": "opening_locks"},
            {"id": "bravo_f3_chest_boss", "name": "Сейф Доктора Дредда", "pos": [-4.0, 0.0, -14.0], "loot_table": "bravo_floor3_elite", "prefab": "crate"},
            {"id": "bravo_f3_chest_mid", "name": "Ящик электроники", "pos": [8.0, 0.0, 30.0], "loot_table": "bravo_floor3_chest", "prefab": "crate"},
        ],
        "enemy_spawns": [
            {"type": "riot_zombie", "pos": [-23.0, 0.0, 40.0], "yaw": 0.0, "is_patrol": False},
            {"type": "toxic_spitter", "pos": [-9.0, 0.0, 49.0], "yaw": -90.0, "is_patrol": False},
            {"type": "bunker_turret", "pos": [-14.0, 0.0, 32.0], "yaw": 180.0, "is_patrol": False, "is_turret": True},
            {"type": "bunker_heavy_turret", "pos": [-1.0, 0.0, 1.0], "yaw": 0.0, "is_patrol": False, "is_turret": True},
            {"type": "riot_zombie", "pos": [-22.0, 0.0, 14.0], "yaw": 0.0, "is_patrol": True},
            {"type": "frenzied_giant", "pos": [-22.0, 0.0, -3.0], "yaw": 0.0, "is_patrol": True},
            {"type": "toxic_abomination", "pos": [3.0, 0.0, -4.8], "yaw": -90.0, "is_patrol": True},
            {"type": "toxic_spitter", "pos": [-18.0, 0.0, -10.0], "yaw": 90.0, "is_patrol": False},
        ],
        "hazards": [
            {"id": "f3_vent_1", "kind": "vent_spores", "pos": [-14.0, 0.0, 28.0], "radius": 3.5, "cleared_by": "ventilation_clearance"},
            {"id": "f3_water_1", "kind": "rad_water", "pos": [-23.0, 0.0, 30.0], "radius": 3.8, "cleared_by": "water_pumps"},
            {"id": "f3_water_2", "kind": "rad_water", "pos": [-22.0, 0.0, 14.0], "radius": 3.6, "cleared_by": "water_pumps"},
            {"id": "f3_puddle_1", "kind": "rad_puddle", "pos": [-18.0, 0.0, -10.0], "radius": 2.8, "cleared_by": ""},
        ],
        "boss_spawn": {
            "type": "dr_dread",
            "name": "Доктор Дредд",
            "pos": [-3.0, 0.0, -10.0],
            "yaw": 0.0,
        },
    }


def _compile_floor4(
    G_main: dict[str, Any],
    G_props: dict[str, Any],
    mat_names: dict[str, str],
    aabb_cache: ces.MeshAabbCache,
) -> dict[str, Any]:
    base = _extract_bravo_geometry(
        G_main,
        "Bunker_Bravo_Level_2",
        mat_names,
        aabb_cache,
        skip_tokens=("minimap", "shadow_caster", "attackcollider", "resourcechecker"),
    )
    single_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_single_door", mat_names)
    double_door = ces._extract_prefab_parts(G_props, "Bunker_bravo_doubledoor", mat_names)
    doors: list[dict[str, Any]] = []
    door_colliders: list[dict[str, Any]] = []
    _mount_bravo_doors(
        doors,
        door_colliders,
        single_door,
        double_door,
        [
            ("bravo_f4_d0", -12.5, -20.27, 90.0, "normal", False),
            ("bravo_f4_d1", -1.0, -16.02, 0.0, "normal", False),
            ("bravo_f4_d2", 7.0, -16.02, 0.0, "normal", False),
            ("bravo_f4_d3", 12.88, -19.02, 90.0, "normal", False),
            ("bravo_f4_d4", 23.0, -21.27, 0.0, "normal", False),
            ("bravo_f4_d5", -15.0, -8.02, 0.0, "bravo_lock", False),
            ("bravo_f4_d6", 23.0, -10.94, 0.0, "bravo_lock", False),
        ],
    )
    puddle_parts = ces._extract_prefab_parts(G_props, "bunker_bravo_puddle_radiation", mat_names)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F4_A", [3.0, 0.02, -20.0], 0.0)
    _place_prefab_static(base["render_items"], puddle_parts, "RadPuddle_F4_B", [6.0, 0.02, 1.0], 30.0)

    return {
        "scene_id": "bravo_floor4",
        "floor_idx": 4,
        "floor_title": "Этаж 4 — Система охлаждения",
        "source_bundle": BRAVO_MAIN_BUNDLE,
        "source_prefab": "Bunker_Bravo_Level_2",
        "bounds": base["bounds"],
        "spawn": [-13.9, 0.0, -12.0],
        "has_builtin_ground": True,
        "ground_y": 0.0,
        "render_items": base["render_items"],
        "doors": doors,
        "door_colliders": door_colliders,
        "rooms": base["rooms"],
        "colliders": base["colliders"],
        "lights": base["lights"],
        "elevators": [
            {"kind": "cargo", "name": "BravoFloor4Lift", "pos": [-19.96, 0.0, -12.0], "target_pos": [-13.9, 0.0, -12.0]},
        ],
        "terminals": [],
        "chests": [
            {"id": "bravo_f4_chest_locked", "name": "Закрытый склад охлаждения (Газ + ATV)", "pos": [-22.0, 0.0, 14.0], "loot_table": "bravo_floor4_elite", "prefab": "crate", "locked_by": "opening_locks"},
            {"id": "bravo_f4_chest_boss", "name": "Хранилище Кокона (ATV / Газ)", "pos": [22.0, 0.0, -26.0], "loot_table": "bravo_floor4_elite", "prefab": "crate"},
            {"id": "bravo_f4_chest_mid", "name": "Секретный контейнер Браво", "pos": [-8.0, 0.0, 17.8], "loot_table": "bravo_floor4_chest", "prefab": "crate"},
        ],
        "enemy_spawns": [
            {"type": "riot_zombie", "pos": [-13.0, 0.0, -20.0], "yaw": 0.0, "is_patrol": False},
            {"type": "toxic_spitter", "pos": [-1.0, 0.0, -20.0], "yaw": -90.0, "is_patrol": False},
            {"type": "bunker_heavy_turret", "pos": [7.0, 0.0, -20.0], "yaw": -90.0, "is_patrol": False, "is_turret": True},
            {"type": "bunker_heavy_turret", "pos": [-4.0, 0.0, 0.0], "yaw": 180.0, "is_patrol": False, "is_turret": True},
            {"type": "frenzied_giant", "pos": [14.2, 0.0, -20.0], "yaw": -90.0, "is_patrol": True},
            {"type": "riot_zombie", "pos": [-8.0, 0.0, 7.0], "yaw": 180.0, "is_patrol": True},
            {"type": "toxic_abomination", "pos": [6.0, 0.0, 1.0], "yaw": 180.0, "is_patrol": True},
            {"type": "toxic_spitter", "pos": [-15.0, 0.0, 12.0], "yaw": 180.0, "is_patrol": False},
        ],
        "hazards": [
            {"id": "f4_vent_1", "kind": "vent_spores", "pos": [-1.0, 0.0, -20.0], "radius": 3.5, "cleared_by": "ventilation_clearance"},
            {"id": "f4_vent_2", "kind": "vent_spores", "pos": [6.0, 0.0, 1.0], "radius": 3.5, "cleared_by": "ventilation_clearance"},
            {"id": "f4_water_1", "kind": "rad_water", "pos": [3.0, 0.0, -20.0], "radius": 3.6, "cleared_by": "water_pumps"},
            {"id": "f4_water_2", "kind": "rad_water", "pos": [-16.0, 0.0, -2.0], "radius": 3.4, "cleared_by": "water_pumps"},
            {"id": "f4_puddle_1", "kind": "rad_puddle", "pos": [22.0, 0.0, -16.0], "radius": 2.8, "cleared_by": ""},
        ],
        "boss_spawn": {
            "type": "cocoon",
            "name": "Заражённая плоть (Кокон)",
            "pos": [22.0, 0.0, -16.0],
            "yaw": 180.0,
        },
    }


def main() -> None:
    import UnityPy

    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()
    idx = json.loads((PACKS_DIR / "index.json").read_text())
    mat_names = {v: k for k, v in idx.get("mat_by_name", {}).items()}
    mesh_toc = ces._read_lpk_toc(PACKS_DIR / "meshes.ldoepak")
    mat_toc = ces._read_lpk_toc(PACKS_DIR / "materials.ldoepak")
    aabb_cache = ces.MeshAabbCache(PACKS_DIR / "meshes.ldoepak", mesh_toc)

    with zipfile.ZipFile(APK_PATH, "r") as zf:
        env_main = UnityPy.load(zf.read(f"assets/aa/Android/{BRAVO_MAIN_BUNDLE}"))
        env_props = UnityPy.load(zf.read(f"assets/aa/Android/{BRAVO_PROPS_BUNDLE}"))
        G_main = ces._load_bundle_extended(env_main)
        G_props = ces._load_bundle_extended(env_props)

        scenes = {
            "bravo_surface": _compile_surface(G_main, G_props, mat_names, aabb_cache),
            "bravo_lobby": _compile_lobby(G_main, G_props, mat_names, aabb_cache),
            "bravo_floor2": _compile_floor2(G_main, G_props, mat_names, aabb_cache),
            "bravo_floor3": _compile_floor3(G_main, G_props, mat_names, aabb_cache),
            "bravo_floor4": _compile_floor4(G_main, G_props, mat_names, aabb_cache),
        }

    aabb_cache.close()

    total_miss_mesh = 0
    total_miss_mat = 0
    total_unreach = 0
    total_bad_doors = 0
    summary: dict[str, Any] = {}
    for sid, sc in scenes.items():
        st = _validate_bravo_scene(sc, mesh_toc, mat_toc)
        summary[sid] = st
        total_miss_mesh += st["missing_meshes"]
        total_miss_mat += st["missing_mats"]
        total_unreach += st["unreachable"]
        total_bad_doors += st["doors_bad"]
        print(
            f"  {sid:14s}: meshes={st['mesh_refs']:3d} miss_mesh={st['missing_meshes']} miss_mat={st['missing_mats']} "
            f"cols={st['colliders']:3d} doors={st['doors']} (ok={st['doors_ok']}, bad={st['doors_bad']}) "
            f"lights={st['lights']:2d} reach={st['reachable_cells']:4d} snapped={st['snapped']} unreach={st['unreachable']} "
            f"spawn={sc['spawn']}"
        )

    assert total_miss_mesh == 0, f"Missing meshes detected: {total_miss_mesh}"
    assert total_miss_mat == 0, f"Missing materials detected: {total_miss_mat}"
    assert total_unreach == 0, f"Unreachable markers detected: {total_unreach}"
    assert total_bad_doors == 0, f"Door probe failures detected: {total_bad_doors}"

    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps({"scenes": scenes, "summary": summary}, ensure_ascii=False, separators=(",", ":")))
    print(f"Wrote {OUT_PATH} ({OUT_PATH.stat().st_size:,} bytes) in {time.time() - t0:.2f}s — ALL 5 BRAVO SCENES VERIFIED!")


if __name__ == "__main__":
    main()
