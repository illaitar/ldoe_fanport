"""Merge all authentic non-seasonal LDOE 1.55.2 blueprints from packs/kefir_refs.ldoepak
into client/data/items.json and client/data/recipes.json without breaking any existing IDs.
"""
from __future__ import annotations

import json
import re
import struct
from pathlib import Path
import zstandard

ROOT = Path(__file__).resolve().parents[2]
PACKS = ROOT / "packs"
DATA = ROOT / "client" / "data"

APK_TO_GODOT = {
    "wood": "wood_log", "wood_oak": "oak_log", "wood_ash": "ash_log",
    "stone": "stone", "resource_ore_1": "iron_ore", "resource_ore_2": "copper_ore",
    "resource_plank_1": "pine_plank", "resource_plank_2": "oak_plank", "resource_plank_3": "ash_plank",
    "resource_bar_1": "iron_bar", "resource_bar_2": "copper_bar", "resource_bar_3": "steel_bar",
    "resource_bar_aluminium": "aluminum_bar", "resource_iron_plate": "iron_plate", "resource_steel_plate": "steel_plate",
    "resource_fiber": "plant_fiber", "resource_cloth": "cloth", "resource_thickcloth": "thick_cloth",
    "resource_rope": "rope", "resource_leather": "leather", "resource_pelt": "raw_hide",
    "resource_metalscraps": "scrap_metal", "resource_nails": "nails", "resource_stoneblock": "stone_block",
    "resource_adhesive": "adhesive", "duct_tape": "duct_tape", "screws": "bolts", "rubber_parts": "rubber_parts",
    "wiring": "wiring", "transistor": "transistor", "electronic_circuit": "electronic_circuit",
    "engine_part": "engine_parts", "gasoline": "gasoline", "gunpowder": "gunpowder",
    "empty_bottle": "empty_bottle", "full_bottle": "water_bottle", "empty_can": "empty_can",
    "resource_seed": "carrot_seed", "berries": "berries", "bandage": "bandage", "medkit": "medkit",
    "hatchet": "hatchet", "pickaxe": "pickaxe", "hatchet_iron": "iron_hatchet", "pickaxe_iron": "iron_pickaxe",
    "spear_wooden": "spear", "bat": "baseball_bat", "crowbar": "crowbar", "machete": "machete",
    "saw_blade_mace": "saw_blade_mace", "skull_crusher": "skull_crusher", "katana": "katana",
    "glock_17": "glock", "m16": "m16", "ak47": "ak47", "shotgun": "shotgun",
    "backpack_8": "basic_backpack", "backpack_military": "military_backpack", "backpack_tactical": "tactical_backpack",
    "simple_hat": "rag_cap", "simple_shirt": "rag_shirt", "simple_pants": "rag_pants", "simple_boots": "rag_boots",
    "thick_hat": "thick_hat", "thick_shirt": "thick_jacket", "thick_pants": "thick_pants", "thick_boots": "thick_boots",
    "military_hat": "tactical_cap", "military_shirt": "tactical_body", "military_pants": "tactical_legs", "military_boots": "tactical_boots",
    "swat_hat": "swat_hat", "swat_shirt": "swat_jacket", "swat_pants": "swat_legs", "swat_boots": "swat_boots",
    "winter_hat": "winter_hat", "winter_shirt": "winter_jacket", "winter_pants": "winter_pants", "winter_boots": "winter_boots",
    "workbench_bonfire": "campfire", "workbench_sawmill": "wood_bench", "workbench_smeltery": "furnace",
    "workbench_sewingmachine": "sewing_table", "workbench_watercatcher": "rain_catcher",
    "workbench_gardenbed": "garden_bed", "workbench_gunsmith": "gunsmith_bench", "workbench_recycling": "recycler",
    "workbench_bath": "acid_bath", "buildingsite_acid_bath": "acid_bath",
    "furniture_chest_4": "small_box", "furniture_chest_8": "chest", "furniture_shower": "shower",
    "furniture_spikes": "spike_trap", "buildingsite_radiotable": "radio",
    "buildingsite_dog_enclosure": "dog_enclosure", "buildingsite_bike": "chopper_blueprint",
    "buildingsite_generator": "generator", "resource_peat_briquette": "peat_briquette",
    "resource_glass": "glass", "resource_fiberglass": "fiberglass", "resource_titanium_bar": "titanium_bar",
    "torch": "torch", "gas_mask": "gas_mask", "aid_kit": "medkit",
}


def open_pack(path: Path):
    f = open(path, "rb")
    hdr = f.read(28)
    ver, cnt = struct.unpack_from("<II", hdr, 4)
    idx_off = struct.unpack_from("<Q", hdr, 12)[0]
    idx_z, _ = struct.unpack_from("<II", hdr, 20)
    f.seek(idx_off)
    toc = zstandard.ZstdDecompressor().decompress(f.read(idx_z))
    pos = 0
    entries = {}
    for _ in range(cnt):
        klen = struct.unpack_from("<H", toc, pos)[0]; pos += 2
        k = toc[pos:pos + klen].decode("utf-8"); pos += klen
        off, csz, rsz, flg, kind = struct.unpack_from("<QIIBB", toc, pos); pos += 18
        entries[k] = (off, csz, rsz, flg, kind)

    def read_json(k: str):
        off, csz, _, flg, _ = entries[k]
        f.seek(off)
        b = f.read(csz)
        raw = zstandard.ZstdDecompressor().decompress(b) if (flg & 1) else b
        return json.loads(raw)

    return entries, read_json


def find_level(req) -> int:
    if not isinstance(req, dict):
        return 1
    if req.get("type") == "level":
        return int(req.get("level", 1))
    best = 1
    for sub in req.get("requirements", []):
        best = max(best, find_level(sub))
    return best


def clean_i2(s: str) -> str:
    if not s:
        return ""
    s = re.sub(r"<[^>]+>", "", s)
    return s.replace("\\n", " ").strip()


def infer_damage(wdef: dict) -> float:
    if not isinstance(wdef, dict):
        return 15.0
    for k in ("damage", "base_damage"):
        if k in wdef and isinstance(wdef[k], (int, float)):
            return float(wdef[k])
    # Search nested damage dicts
    txt = json.dumps(wdef)
    m = re.search(r'"damage"\s*:\s*([0-9]+(?:\.[0-9]+)?)', txt)
    if m:
        return float(m.group(1))
    return 18.0


def main() -> None:
    idx = json.load(open(PACKS / "index.json"))
    spr_names = set(idx.get("sprite_by_name", {}).keys())
    i2_ru = json.load(open(ROOT / "decompile" / "i2_ru.json"))
    i2_en = json.load(open(ROOT / "decompile" / "i2_en.json"))

    items: dict[str, dict] = json.load(open(DATA / "items.json"))
    recipes: dict[str, dict] = json.load(open(DATA / "recipes.json"))

    _, r_read = open_pack(PACKS / "kefir_refs.ldoepak")
    apk_recs = r_read("refs/recipes")
    apk_rview = r_read("refs/recipes_view")
    apk_res = r_read("refs/researches")
    apk_sv = r_read("refs/inventory_stack_view")
    apk_st = r_read("refs/inventory_stacks")
    apk_items = r_read("refs/items")
    apk_weaps = r_read("refs/weapons")

    by_sprite = {}
    for gid, gdef in items.items():
        sp = gdef.get("icon_sprite", "")
        if sp and sp not in by_sprite:
            by_sprite[sp] = gid

    def resolve_sprite(apk_id: str) -> str:
        sv = apk_sv.get(apk_id, {}) or {}
        sp = str(sv.get("sprite", "") or "").replace("UI/", "")
        if sp in spr_names:
            return sp
        for c in (apk_id, apk_id.replace("resource_", "res_"), "wpn_" + apk_id):
            if c in spr_names:
                return c
        return ""

    def resolve_i2(apk_id: str, field: str, fallback: str) -> str:
        sv = apk_sv.get(apk_id, {}) or {}
        key = str(sv.get(field, "") or "")
        for k in (key, f"inventory_stack_view_{apk_id}_{field}", f"{apk_id}_{field}"):
            if k and k in i2_ru and i2_ru[k]:
                return clean_i2(i2_ru[k])
        for k in (key, f"inventory_stack_view_{apk_id}_{field}"):
            if k and k in i2_en and i2_en[k]:
                return clean_i2(i2_en[k])
        return fallback

    def map_id(apk_id: str) -> str:
        if apk_id in APK_TO_GODOT and APK_TO_GODOT[apk_id] in items:
            return APK_TO_GODOT[apk_id]
        if apk_id in items:
            return apk_id
        sp = resolve_sprite(apk_id)
        if sp and sp in by_sprite:
            return by_sprite[sp]
        return apk_id

    def ensure_item(apk_id: str, rv_cats: list[str] | None = None) -> str | None:
        gid = map_id(apk_id)
        if gid in items:
            return gid
        sp = resolve_sprite(apk_id)
        if not sp:
            return None
        st = apk_st.get(apk_id, {}) or {}
        it = apk_items.get(apk_id, {}) or {}
        tags = set(st.get("tags", []) or [])
        rv_cats = rv_cats or []

        cat = "resource"
        slot = ""
        dmg = 0.0
        cd = 0.0
        rng = 0.0
        armor = 0.0
        dur = float(st.get("max_durability", 0) or 0)
        max_stack = float(st.get("max_amount", 1 if dur > 0 or st.get("type") in ("weapon", "durability", "single") else 20) or 1)
        heal = 0.0
        bonus_slots = 0.0
        w_anim = ""
        cold_res = 0.0
        rad_res = 0.0
        spore_res = 0.0

        eq_mods = ((it.get("equip_behaviour") or {}).get("add_modifiers") or {}) if isinstance(it, dict) else {}
        if "armor" in tags or "armor" in rv_cats or eq_mods:
            cat = "armor"
            armor = float(eq_mods.get("armor", 0) or 0)
            cold_res = float(eq_mods.get("cold_resist", 0) or 0)
            rad_res = float(eq_mods.get("radiation_resist", 0) or 0)
            spore_res = float(eq_mods.get("spore_resist", 0) or 0)
            if "backpack" in apk_id or "bag" in tags:
                cat = "backpack"
                slot = "backpack"
                bonus_slots = 10.0 if "military" in apk_id else (15.0 if "tactical" in apk_id else 5.0)
            elif any(w in tags or w in apk_id for w in ("hat", "helmet", "mask", "cap", "head")):
                slot = "head"
            elif any(w in tags or w in apk_id for w in ("shirt", "jacket", "body", "vest", "armor_chest", "suit")):
                slot = "torso"
            elif any(w in tags or w in apk_id for w in ("pants", "trousers", "legs")):
                slot = "legs"
            elif any(w in tags or w in apk_id for w in ("boots", "shoes", "feet")):
                slot = "feet"
            else:
                slot = "torso"
            if dur <= 0:
                dur = 120.0
            max_stack = 1.0
        elif st.get("type") == "weapon" or "weapon" in tags or "weapons" in rv_cats or apk_id in apk_weaps:
            cat = "weapon"
            slot = "weapon"
            wdef = apk_weaps.get(apk_id, {}) or {}
            dmg = infer_damage(wdef)
            atk_t = float(wdef.get("attack_damage_time", 0.35) or 0.35) + float(wdef.get("attack_ending_time", 0.45) or 0.45)
            cd = round(max(0.14, atk_t), 3)
            is_ranged = "range" in tags or any(w in apk_id for w in ("bow", "crossbow", "pistol", "rifle", "shotgun", "deagle", "glock", "uz", "vss", "scar", "flare", "flame", "minigun", "dragunov", "winchester", "revolver", "grenade"))
            rng = 9.5 if is_ranged else 1.75
            w_anim = "rifle" if is_ranged else "1h"
            if dur <= 0:
                dur = 80.0
            max_stack = 1.0
        elif "workbenches" in rv_cats or "workbench" in apk_id:
            cat = "workbench"
            max_stack = 1.0
        elif "buildings" in rv_cats or "furniture" in tags or "furniture" in apk_id or "buildingsite" in apk_id or "special" in rv_cats:
            cat = "furniture"
            max_stack = 1.0
        elif "usable" in tags or "food" in apk_id or "aid_kit" in apk_id or "med" in apk_id or "tincture" in apk_id or "tea" in apk_id:
            cat = "consumable"
            heal = 40.0 if ("aid" in apk_id or "med" in apk_id) else 15.0
            max_stack = 20.0
        elif "tools" in rv_cats:
            cat = "tool"
            max_stack = 1.0 if dur > 0 else 20.0

        name = resolve_i2(apk_id, "name", apk_id.replace("_", " ").title())
        desc = resolve_i2(apk_id, "description", f"Чертёж предмета «{name}».")
        entry = {
            "id": gid,
            "name": name,
            "description": desc,
            "category": cat,
            "max_stack": max_stack,
            "durability": dur,
            "damage": dmg,
            "cooldown": cd,
            "range": rng,
            "armor": armor,
            "heal_amount": heal,
            "bonus_slots": bonus_slots,
            "tool_tag": "",
            "slot": slot,
            "icon_sprite": sp,
        }
        if w_anim:
            entry["weapon_anim"] = w_anim
        if cold_res > 0:
            entry["cold_resist"] = cold_res
        if rad_res > 0:
            entry["radiation_resist"] = rad_res
        if spore_res > 0:
            entry["spore_resist"] = spore_res
        items[gid] = entry
        by_sprite[sp] = gid
        return gid

    # Tag existing recipes with their authentic APK order_id if matched
    out_to_rec_key = {r["output_item_id"]: rk for rk, r in recipes.items()}
    added_items = 0
    added_recipes = 0
    skipped = []

    for apk_rk, rv in sorted(apk_rview.items(), key=lambda kv: kv[1].get("order_id", 9999)):
        r = apk_recs.get(apk_rk)
        if not r:
            continue
        rsh = apk_res.get(r.get("research", ""), {})
        if isinstance(rsh, dict) and rsh.get("end_show_ts"):
            continue
        aid = rv["item_id"]
        order_id = int(rv.get("order_id", 5000))
        cats = list(rv.get("categories", []) or [])
        lvl = find_level(rsh.get("requirement", {})) if isinstance(rsh, dict) else 1
        bp = int((rsh.get("price") or {}).get("amount", 1) or 0) if isinstance(rsh, dict) else 1

        before_items = len(items)
        out_gid = ensure_item(aid, cats)
        if not out_gid:
            skipped.append((apk_rk, aid, "no_output_sprite"))
            continue

        # Already exists in our 52 recipes -> enrich order_id/apk_category only (never overwrite tested ingredients!)
        if out_gid in out_to_rec_key:
            rk_ex = out_to_rec_key[out_gid]
            recipes[rk_ex]["order_id"] = order_id
            recipes[rk_ex]["apk_categories"] = cats
            continue

        price_stacks = (r.get("price") or {}).get("stacks", {}) or {}
        if not price_stacks:
            skipped.append((apk_rk, aid, "empty_price"))
            continue

        ings = []
        ok_ings = True
        for ing_apk_id, ing_cnt in price_stacks.items():
            igid = ensure_item(ing_apk_id)
            if not igid:
                ok_ings = False
                skipped.append((apk_rk, aid, f"missing_ing_sprite:{ing_apk_id}"))
                break
            ings.append({"item_id": igid, "count": float(ing_cnt)})
        if not ok_ings:
            continue

        added_items += len(items) - before_items
        # Determine output count
        rew_stacks = (r.get("reward") or {}).get("stacks", {}) or {}
        out_cnt = float(next(iter(rew_stacks.values()), 1)) if isinstance(rew_stacks, dict) and rew_stacks else 1.0

        rec_id = out_gid if out_gid not in recipes else f"{out_gid}_{apk_rk}"
        odef = items[out_gid]
        recipes[rec_id] = {
            "id": rec_id,
            "name": odef["name"],
            "description": odef["description"],
            "output_item_id": out_gid,
            "output_count": out_cnt,
            "required_level": lvl,
            "bp_cost": max(1, bp) if lvl > 1 or order_id >= 30 else 0,
            "order_id": order_id,
            "apk_categories": cats,
            "ingredients": ings,
        }
        out_to_rec_key[out_gid] = rec_id
        added_recipes += 1

    # Give any remaining legacy recipes without order_id a clean mid-tier order
    for rk, r in recipes.items():
        if "order_id" not in r:
            r["order_id"] = 2500

    # Verify 100% of items resolve to a real APK sprite!
    broken = [iid for iid, d in items.items() if d.get("icon_sprite", "") not in spr_names]
    print(f"Items total: {len(items)} (+{added_items} new), Recipes total: {len(recipes)} (+{added_recipes} new)")
    print(f"Skipped: {len(skipped)} {skipped[:10]}")
    print(f"Broken sprites check: {len(broken)} {broken[:10]}")
    assert len(broken) == 0, f"Broken sprites found: {broken}"

    with open(DATA / "items.json", "w", encoding="utf-8") as f:
        json.dump(items, f, ensure_ascii=False, indent="\t")
        f.write("\n")
    with open(DATA / "recipes.json", "w", encoding="utf-8") as f:
        json.dump(recipes, f, ensure_ascii=False, indent="\t")
        f.write("\n")
    print("Wrote client/data/items.json and client/data/recipes.json cleanly!")


if __name__ == "__main__":
    main()
