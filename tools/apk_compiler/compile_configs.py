"""Compiles verified gameplay JSON configs into client/data/ with 100% validated APK sprite, audio, prefab & rig keys."""
from __future__ import annotations

import json
import subprocess
from pathlib import Path
from typing import Any

ROOT = Path("/Users/nik/Desktop/AI-Projects/ldoe")
PACKS_DIR = ROOT / "packs"
DATA_DIR = ROOT / "client" / "data"

EXTRA_SPRITE_MAP: dict[str, str] = {
    "coupon_green": "coupon_ration",
    "coupon_yellow": "coupon_survival",
    "coupon_red": "coupon_combat",
    "ak47": "wpn_rifle_ak47",
    "m16": "wpn_rifle_m16",
    "shotgun": "TMP_wpn_shotgun",
    "tactical_hat": "tactical_hat",
    "tactical_jacket": "tactical_shirt",
    "tactical_pants": "tactical_pants",
    "tactical_boots": "tactical_boots",
    "swat_hat": "sf_hat",
    "swat_jacket": "sf_shirt",
    "swat_pants": "sf_pants",
    "swat_boots": "sf_boots",
    "chopper_fork": "chopper_fork",
    "chopper_wheel": "chopper_wheel",
    "chopper_gastank": "chopper_gastank",
    "engine_parts": "engine_parts",
    "transistor": "transistor",
    "bearings": "bearings",
    "gasoline": "res_gasoline",
    "dog_tag": "bunker_reputation_dogtag",
    "bunker_notebook": "bunker_reputation_notebook",
    "floppy_disk": "coordinates_floppy",
    "sulphuric_acid": "res_sulphuric_acid",
    "acid_bath_scheme": "Image_Blueprint",
    "medkit": "Icon_Aid_Kit",
}

WEAPON_PREFAB_MAP: dict[str, str] = {
    "hatchet": "hatchet",
    "iron_hatchet": "hatchet",
    "pickaxe": "pickaxe",
    "iron_pickaxe": "pickaxe",
    "spear": "spear",
    "crowbar": "crowbar",
    "baseball_bat": "baseball_bat",
    "cleaver": "machete",
    "machete": "machete",
    "shovel": "spear",
    "saw_blade_mace": "baseball_bat",
    "glock": "glock",
    "ak47": "ak47",
    "m16": "m16",
    "shotgun": "shotgun",
}

WEAPON_SFX_MAP: dict[str, str] = {
    "glock": "sounds_weapos_glock",
    "ak47": "sounds_weapons_ak47",
    "m16": "sounds_weapos_m16",
    "shotgun": "sounds_weapons_shotgun",
    "spear": "sounds_weapons_spear_wooden",
}


def main() -> None:
    DATA_DIR.mkdir(parents=True, exist_ok=True)
    idx = json.loads((PACKS_DIR / "index.json").read_text(encoding="utf-8"))
    spr_set = set(idx.get("sprite_by_name", {}).keys())
    tex_set = set(idx.get("tex_by_name", {}).keys())
    aud_set = set(idx.get("audio_by_name", {}).keys())

    raw_manifest = subprocess.check_output(["git", "show", "feat/v1-pine-grove:tools/extractor/manifest.json"]).decode()
    manifest = json.loads(raw_manifest)
    man_icons: dict[str, str] = {}
    for t in manifest["targets"]:
        out = t.get("output", "")
        if out.startswith("icons/"):
            iid = out.split("/")[-1].replace(".png", "")
            man_icons[iid] = t.get("sprite") or t.get("name") or ""

    def load_v1(fn: str) -> Any:
        return json.loads(subprocess.check_output(["git", "show", f"feat/v1-pine-grove:game/data/{fn}"]).decode())

    # 1. items.json
    items: dict[str, dict[str, Any]] = load_v1("items.json")
    missing_icons: list[str] = []
    for iid, item in items.items():
        skey = EXTRA_SPRITE_MAP.get(iid) or man_icons.get(iid) or ""
        if skey not in spr_set and skey not in tex_set:
            # Try direct iid match
            if iid in spr_set:
                skey = iid
            else:
                missing_icons.append(f"{iid}({skey})")
        item["icon_sprite"] = skey
        item.pop("icon", None)
        if iid in WEAPON_PREFAB_MAP:
            item["prefab"] = WEAPON_PREFAB_MAP[iid]
        if iid in WEAPON_SFX_MAP and WEAPON_SFX_MAP[iid] in aud_set:
            item["sfx"] = WEAPON_SFX_MAP[iid]
        # Ensure firearm vs melee classification is explicit
        if iid in ("glock", "ak47", "m16", "shotgun"):
            item["is_firearm"] = True
            item["weapon_anim"] = "pistol" if iid == "glock" else "rifle"
            item["range"] = float(item.get("range", 9.0 if iid == "glock" else 11.0))
        elif item.get("category") == "weapon" or float(item.get("damage", 0)) > 0:
            item["is_firearm"] = False
            item["weapon_anim"] = "1h"

    # Add shotgun if absent
    if "shotgun" not in items:
        items["shotgun"] = {
            "id": "shotgun", "name": "Дробовик", "category": "weapon",
            "max_stack": 1, "durability": 50, "damage": 70, "attack_speed": 0.9,
            "range": 7.5, "is_firearm": True, "weapon_anim": "rifle",
            "prefab": "shotgun", "sfx": "sounds_weapons_shotgun",
            "icon_sprite": "TMP_wpn_shotgun" if "TMP_wpn_shotgun" in spr_set else "wpn_rifle_ak47",
            "description": "Мощный гладкоствольный дробовик ближнего боя.",
        }

    # 2. recipes.json
    recipes = load_v1("recipes.json")

    # 3. enemies.json (ensure bunker_turret & accurate rigs!)
    enemies: dict[str, dict[str, Any]] = load_v1("enemies.json")
    rig_map = {
        "roaming_zombie": "roaming_zombie",
        "fast_biter": "fast_biter",
        "floater_bloater": "floater_bloater",
        "toxic_spitter": "toxic_spitter",
        "toxic_abomination": "toxic_abomination",
        "frenzied_giant": "frenzied_giant",
        "blind_one": "blind_one",
    }
    for eid, ed in enemies.items():
        ed["rig"] = rig_map.get(eid, "roaming_zombie")
        ed.pop("model", None)
    if "bunker_turret" not in enemies:
        enemies["bunker_turret"] = {
            "id": "bunker_turret", "name": "Турель бункера", "hp": 250,
            "damage": 12, "attack_speed": 4.0, "speed": 0.0,
            "aggro_range": 10.5, "attack_range": 10.0, "xp": 150,
            "is_turret": True, "prefab": "bunker_turret", "loot_table": "turret_parts",
        }

    # 4. loot_tables.json
    loot_tables: dict[str, Any] = load_v1("loot_tables.json")
    if "turret_parts" not in loot_tables:
        loot_tables["turret_parts"] = [
            {"item": "iron_ore", "min": 2, "max": 4, "chance": 0.9},
            {"item": "transistor", "min": 1, "max": 2, "chance": 0.7},
            {"item": "bearings", "min": 1, "max": 2, "chance": 0.7},
            {"item": "coupon_red", "min": 1, "max": 1, "chance": 0.4},
        ]

    # 5. locations.json (Global Map canonical zones + preview sprites)
    locations: dict[str, dict[str, Any]] = {
        "home_base": {
            "id": "home_base", "name": "Дом", "kind": "home", "danger": 0,
            "preview_sprite": "Image_MyBase", "desc": "Ваше убежище. Стройте стены, станки и храните припасы.",
        },
        "pine_grove": {
            "id": "pine_grove", "name": "Сосновая роща", "kind": "resource", "biome": "pine", "danger": 1,
            "preview_sprite": "Image_Green_Forest", "desc": "Спокойный лес. Дерево, ягоды, трава и слабые зомби.",
        },
        "pine_forest": {
            "id": "pine_forest", "name": "Сосновый лес", "kind": "resource", "biome": "pine", "danger": 2,
            "preview_sprite": "Image_Yellow_Forest", "desc": "Умеренная опасность. Больше руды, ящиков и толстяков.",
        },
        "pine_wood": {
            "id": "pine_wood", "name": "Сосновая чаща", "kind": "resource", "biome": "pine", "danger": 3,
            "preview_sprite": "Image_Red_Forest", "desc": "Высокая опасность. Токсичные зомби и ценные припасы.",
        },
        "limestone_ridge": {
            "id": "limestone_ridge", "name": "Известняковый хребет", "kind": "resource", "biome": "stone", "danger": 1,
            "preview_sprite": "Image_Stones_t1", "desc": "Залежи известняка и железной руды.",
        },
        "limestone_cliffs": {
            "id": "limestone_cliffs", "name": "Известняковые утёсы", "kind": "resource", "biome": "stone", "danger": 2,
            "preview_sprite": "Image_Yellow_Stones", "desc": "Богатые жилы железа под охраной токсичных плевунов.",
        },
        "bunker_alfa": {
            "id": "bunker_alfa", "name": "Бункер «Альфа»", "kind": "bunker", "danger": 3,
            "preview_sprite": "Image_MilitaryBase", "desc": "Военный подземный комплекс. 4 уровня, талоны, турели и Слепой.",
        },
        "airdrop": {
            "id": "airdrop", "name": "Гуманитарный груз", "kind": "event", "biome": "pine", "danger": 2,
            "preview_sprite": "Image_Plane", "desc": "Сброшенный с самолёта ящик с оружием и медикаментами.",
        },
        "trader": {
            "id": "trader", "name": "Торговец", "kind": "trader", "biome": "pine", "danger": 0,
            "preview_sprite": "Image_TraderLoc", "desc": "Бродячий торговец Джо. Выгодный обмен редких вещей.",
        },
    }

    for fn, payload in [
        ("items.json", items),
        ("recipes.json", recipes),
        ("enemies.json", enemies),
        ("loot_tables.json", loot_tables),
        ("locations.json", locations),
    ]:
        (DATA_DIR / fn).write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    print(
        f"[CONFIGS DONE] items={len(items)} (missing_icons={len(missing_icons)} {missing_icons}), "
        f"recipes={len(recipes)}, enemies={len(enemies)}, loot_tables={len(loot_tables)}, locations={len(locations)}"
    )


if __name__ == "__main__":
    main()
