class_name WeaponModSystem
extends RefCounted

const CORE_WEAPONS := ["glock", "m16", "ak47", "shotgun", "machete", "crowbar", "spear"]

const SLOT_LABELS := {
	"sight": {"i2": "wpn_mod_range_sight_name", "fallback": "Прицел"},
	"muzzle": {"i2": "wpn_mod_range_barrels_name", "fallback": "Ствол"},
	"magazine": {"i2": "wpn_mod_range_magazines_name", "fallback": "Обойма"},
	"grip": {"i2": "wpn_mod_range_handles_name", "fallback": "Рукоять"},
	"blade": {"i2": "wpn_mod_melee_blades_name", "fallback": "Лезвие"},
}

const WEAPON_SLOTS := {
	"glock": ["sight", "muzzle", "magazine", "grip"],
	"m16": ["sight", "muzzle", "magazine", "grip"],
	"ak47": ["sight", "muzzle", "magazine", "grip"],
	"shotgun": ["sight", "muzzle", "magazine", "grip"],
	"machete": ["blade", "grip"],
	"crowbar": ["blade", "grip"],
	"spear": ["blade", "grip"],
}

const ACTIVE_SKILLS := {
	"leg_shot": {
		"id": "leg_shot",
		"i2": "weapon_slow_perk_name",
		"fallback": "Стрельба по ногам",
		"desc": "Выстрел по ногам: x1.5 урона и замедление цели на 55% на 4 сек.",
		"cooldown": 12.0,
		"damage_mult": 1.5,
		"slow_factor": 0.45,
		"slow_duration": 4.0,
		"durability_cost": 2,
	},
	"grenade_launcher": {
		"id": "grenade_launcher",
		"i2": "weapon_grenade_shot_perk_name",
		"fallback": "Выстрел гранатой",
		"desc": "Подствольная граната: 140 урона по области (радиус 4.0 м).",
		"cooldown": 20.0,
		"aoe_damage": 140,
		"aoe_radius": 4.0,
		"durability_cost": 4,
	},
	"heavy_burst": {
		"id": "heavy_burst",
		"i2": "weapon_multiple_shot_perk_name",
		"fallback": "Двойной выстрел",
		"desc": "Усиленная очередь из 4 выстрелов с повышенным уроном и без отдачи.",
		"cooldown": 14.0,
		"shots": 4,
		"damage_mult": 1.15,
		"durability_cost": 3,
	},
	"spread_shot": {
		"id": "spread_shot",
		"i2": "weapon_aoe_cone_damage_perk_name",
		"fallback": "Выстрел картечью",
		"desc": "Широкий залп 75° по 6 целям (x1.35 урона) с отбрасыванием.",
		"cooldown": 15.0,
		"damage_mult": 1.35,
		"cone_deg": 75.0,
		"max_targets": 6,
		"knockback": 2.2,
		"durability_cost": 3,
	},
	"gut_hook": {
		"id": "gut_hook",
		"i2": "weapon_attack_bleeding_perk_name",
		"fallback": "Рваные раны",
		"desc": "Рассекающий удар (x1.25 урона) и кровотечение 12 ОЗ/с на 5 сек.",
		"cooldown": 10.0,
		"damage_mult": 1.25,
		"bleed_dps": 12.0,
		"bleed_duration": 5.0,
		"durability_cost": 2,
	},
	"piercing_blow": {
		"id": "piercing_blow",
		"i2": "weapon_stab_attack_perk_name",
		"fallback": "Проникающий удар",
		"desc": "Пробивающий удар (x1.4 урона), игнорирующий 75% брони.",
		"cooldown": 10.0,
		"damage_mult": 1.4,
		"armor_pen": 0.75,
		"durability_cost": 2,
	},
}

const MOD_CATALOG := {
	"glock_night_sight": {
		"weapon": "glock", "slot": "sight", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_glock_sight_bead_name", "fallback": "Светящаяся мушка", "icon": "glock17_sight_bead",
		"cost": [{"item_id": "iron_bar", "count": 4}, {"item_id": "bolts", "count": 4}, {"item_id": "duct_tape", "count": 3}],
		"stats": {"damage_add": 1.0, "crit_chance_add": 0.04, "range_add": 0.5, "stability_add": 0.12},
	},
	"glock_red_dot": {
		"weapon": "glock", "slot": "sight", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_glock_sight_collimator_name", "fallback": "Коллиматор", "icon": "glock17_sight_collimator",
		"cost": [{"item_id": "spring", "count": 4}, {"item_id": "factory_parts", "count": 2}, {"item_id": "bolts", "count": 6}],
		"stats": {"damage_add": 2.0, "crit_chance_add": 0.08, "crit_mult_add": 0.15, "range_add": 1.0, "stability_add": 0.25},
	},
	"glock_muzzle_brake": {
		"weapon": "glock", "slot": "muzzle", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_glock_barrel_compensator_long_name", "fallback": "Длинный компенсатор", "icon": "glock17_barrel_compensator_long",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "spring", "count": 3}, {"item_id": "bolts", "count": 5}],
		"stats": {"damage_add": 3.0, "range_add": 0.8, "stability_add": 0.22, "durability_pct": 0.10},
	},
	"glock_silencer": {
		"weapon": "glock", "slot": "muzzle", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_glock_barrel_silencer_name", "fallback": "Глушитель", "icon": "glock17_sight_barrel_silencer",
		"cost": [{"item_id": "steel_bar", "count": 3}, {"item_id": "factory_parts", "count": 3}, {"item_id": "carbon_fiber", "count": 2}],
		"stats": {"damage_add": 2.0, "crit_chance_add": 0.05, "stability_add": 0.20, "silenced": 1.0},
	},
	"glock_ext_mag": {
		"weapon": "glock", "slot": "magazine", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_glock_magazine_big_name", "fallback": "Большой магазин", "icon": "glock17_magazine_big",
		"cost": [{"item_id": "iron_bar", "count": 4}, {"item_id": "spring", "count": 4}, {"item_id": "rubber_parts", "count": 3}],
		"stats": {"speed_pct": 0.12, "durability_pct": 0.25, "stability_add": 0.10},
	},
	"glock_light_mag": {
		"weapon": "glock", "slot": "magazine", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_glock_magazine_comfortable_name", "fallback": "Удобный магазин", "icon": "glock17_magazine_comfortable",
		"cost": [{"item_id": "iron_bar", "count": 3}, {"item_id": "spring", "count": 2}, {"item_id": "duct_tape", "count": 4}],
		"stats": {"speed_pct": 0.18, "durability_pct": 0.10},
	},
	"glock_elite_shutter": {
		"weapon": "glock", "slot": "grip", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_glock_shutter_elite_name", "fallback": "Элитный затвор", "icon": "glock17_shutter_elite",
		"cost": [{"item_id": "factory_parts", "count": 4}, {"item_id": "carbon_fiber", "count": 3}, {"item_id": "spring", "count": 6}],
		"stats": {"damage_add": 3.0, "crit_chance_add": 0.10, "crit_mult_add": 0.25, "durability_pct": 0.15},
		"active_skill": "leg_shot",
	},
	"glock_red_laser": {
		"weapon": "glock", "slot": "grip", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_glock_accessory_laser_red_name", "fallback": "Красный лазер", "icon": "glock17_extra_laser_red",
		"cost": [{"item_id": "transistor", "count": 5}, {"item_id": "bolts", "count": 6}, {"item_id": "duct_tape", "count": 4}],
		"stats": {"crit_chance_add": 0.08, "stability_add": 0.30, "range_add": 0.6},
	},

	"m16_red_dot": {
		"weapon": "m16", "slot": "sight", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_sight_red_dot_name", "fallback": "Коллиматор", "icon": "m16_sight_red_dot",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "bolts", "count": 5}, {"item_id": "transistor", "count": 4}],
		"stats": {"damage_add": 1.0, "crit_chance_add": 0.07, "range_add": 0.8, "stability_add": 0.25},
	},
	"m16_sight_x4": {
		"weapon": "m16", "slot": "sight", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_m16_sight_x4_name", "fallback": "Прицел х4", "icon": "m16_sight_x4",
		"cost": [{"item_id": "factory_parts", "count": 3}, {"item_id": "aluminium_bar", "count": 4}, {"item_id": "bolts", "count": 8}],
		"stats": {"damage_add": 2.0, "crit_chance_add": 0.10, "crit_mult_add": 0.20, "range_add": 1.5, "stability_add": 0.20},
	},
	"m16_muzzle_brake": {
		"weapon": "m16", "slot": "muzzle", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_barrel_muzzle_brake_name", "fallback": "Компенсатор", "icon": "m16_barrel_compensator",
		"cost": [{"item_id": "iron_bar", "count": 6}, {"item_id": "spring", "count": 4}, {"item_id": "bolts", "count": 6}],
		"stats": {"damage_add": 2.0, "stability_add": 0.35, "durability_pct": 0.10},
	},
	"m16_silencer": {
		"weapon": "m16", "slot": "muzzle", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_m16_barrel_silencer_name", "fallback": "Глушитель", "icon": "m16_barrel_silencer",
		"cost": [{"item_id": "steel_bar", "count": 3}, {"item_id": "factory_parts", "count": 4}, {"item_id": "carbon_fiber", "count": 3}],
		"stats": {"damage_add": 1.0, "stability_add": 0.25, "durability_pct": 0.15, "silenced": 1.0},
	},
	"m16_grip_mag": {
		"weapon": "m16", "slot": "magazine", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_magazine_handle_name", "fallback": "Ручка", "icon": "m16_magazine_handle",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "rubber_parts", "count": 4}, {"item_id": "spring", "count": 4}],
		"stats": {"speed_pct": 0.10, "stability_add": 0.30, "durability_pct": 0.15},
	},
	"m16_drum_mag": {
		"weapon": "m16", "slot": "magazine", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_m16_magazine_barrel_name", "fallback": "Барабанный магазин", "icon": "m16_magazine_barrel",
		"cost": [{"item_id": "factory_parts", "count": 4}, {"item_id": "steel_bar", "count": 4}, {"item_id": "spring", "count": 8}],
		"stats": {"speed_pct": 0.16, "durability_pct": 0.30, "damage_add": 1.0},
	},
	"m16_green_laser": {
		"weapon": "m16", "slot": "grip", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_accessory_laser_green_name", "fallback": "Зелёный лазер", "icon": "m16_accessory_laser_green",
		"cost": [{"item_id": "transistor", "count": 6}, {"item_id": "factory_parts", "count": 2}, {"item_id": "duct_tape", "count": 5}],
		"stats": {"crit_chance_add": 0.08, "crit_mult_add": 0.15, "stability_add": 0.35},
	},
	"m16_red_laser": {
		"weapon": "m16", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_accessory_laser_red_name", "fallback": "Красный лазер", "icon": "m16_accessory_laser_red",
		"cost": [{"item_id": "transistor", "count": 4}, {"item_id": "bolts", "count": 5}, {"item_id": "duct_tape", "count": 4}],
		"stats": {"crit_chance_add": 0.05, "stability_add": 0.25},
	},

	"ak47_red_dot": {
		"weapon": "ak47", "slot": "sight", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_ak47_sight_red_dot_name", "fallback": "Коллиматор", "icon": "ak47_sight_red_dot",
		"cost": [{"item_id": "iron_bar", "count": 6}, {"item_id": "bolts", "count": 6}, {"item_id": "transistor", "count": 4}],
		"stats": {"damage_add": 1.0, "crit_chance_add": 0.07, "range_add": 0.8, "stability_add": 0.25},
	},
	"ak47_sight_x2": {
		"weapon": "ak47", "slot": "sight", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_ak47_sight_x2_name", "fallback": "Закрытый коллиматор", "icon": "ak47_sight_x2",
		"cost": [{"item_id": "factory_parts", "count": 3}, {"item_id": "steel_bar", "count": 3}, {"item_id": "bolts", "count": 8}],
		"stats": {"damage_add": 2.0, "crit_chance_add": 0.10, "crit_mult_add": 0.20, "range_add": 1.2, "stability_add": 0.30},
	},
	"ak47_muzzle_brake_mod": {
		"weapon": "ak47", "slot": "muzzle", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_rifle_ak47_barrel_compensator_mod_name", "fallback": "Улучшенный компенсатор", "icon": "ak47_barrel_compensator_modified",
		"cost": [{"item_id": "steel_bar", "count": 3}, {"item_id": "spring", "count": 5}, {"item_id": "bolts", "count": 8}],
		"stats": {"damage_add": 3.0, "stability_add": 0.40, "durability_pct": 0.15},
	},
	"ak47_silencer": {
		"weapon": "ak47", "slot": "muzzle", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_m16_barrel_silencer_name", "fallback": "Глушитель", "icon": "ak47_barrel_silencer",
		"cost": [{"item_id": "steel_bar", "count": 4}, {"item_id": "factory_parts", "count": 4}, {"item_id": "carbon_fiber", "count": 3}],
		"stats": {"damage_add": 2.0, "stability_add": 0.25, "durability_pct": 0.15, "silenced": 1.0},
	},
	"ak47_large_mag": {
		"weapon": "ak47", "slot": "magazine", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_rifle_ak47_magazine_large_name", "fallback": "Барабанный магазин", "icon": "ak47_magazine_large",
		"cost": [{"item_id": "steel_bar", "count": 3}, {"item_id": "spring", "count": 6}, {"item_id": "factory_parts", "count": 2}],
		"stats": {"speed_pct": 0.12, "durability_pct": 0.25, "stability_add": 0.15},
		"active_skill": "heavy_burst",
	},
	"ak47_double_mag": {
		"weapon": "ak47", "slot": "magazine", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_m16_magazine_double_name", "fallback": "Двойной магазин", "icon": "ak47_magazine_double",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "duct_tape", "count": 4}, {"item_id": "spring", "count": 3}],
		"stats": {"speed_pct": 0.15, "durability_pct": 0.15},
	},
	"ak47_grenade_launcher": {
		"weapon": "ak47", "slot": "grip", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_rifle_ak47_accessory_grenade_launcher_name", "fallback": "Подствольный гранатомёт", "icon": "ak47_accessory_grenade_launcher",
		"cost": [{"item_id": "factory_parts", "count": 5}, {"item_id": "carbon_fiber", "count": 4}, {"item_id": "steel_plate", "count": 3}],
		"stats": {"damage_add": 2.0, "crit_mult_add": 0.20, "stability_add": 0.20},
		"active_skill": "grenade_launcher",
	},
	"ak47_tactical_stock": {
		"weapon": "ak47", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_rifle_ak47_stock_tactical_name", "fallback": "Тактический приклад", "icon": "ak47_stock_tactical",
		"cost": [{"item_id": "pine_plank", "count": 6}, {"item_id": "rubber_parts", "count": 4}, {"item_id": "bolts", "count": 6}],
		"stats": {"stability_add": 0.35, "durability_pct": 0.15, "speed_pct": 0.08},
	},

	"shotgun_red_dot": {
		"weapon": "shotgun", "slot": "sight", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_shotgun_sight_red_dot_name", "fallback": "Коллиматор", "icon": "shotgun_sight_red_dot",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "bolts", "count": 5}, {"item_id": "transistor", "count": 3}],
		"stats": {"damage_add": 5.0, "crit_chance_add": 0.08, "range_add": 0.8, "stability_add": 0.20},
	},
	"shotgun_aperture": {
		"weapon": "shotgun", "slot": "sight", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_shotgun_sight_aperture_name", "fallback": "Апертурный прицел", "icon": "shotgun_sight_aperture",
		"cost": [{"item_id": "factory_parts", "count": 3}, {"item_id": "bolts", "count": 6}, {"item_id": "spring", "count": 4}],
		"stats": {"damage_add": 8.0, "crit_chance_add": 0.12, "crit_mult_add": 0.20, "range_add": 1.2},
	},
	"shotgun_heavy_barrel": {
		"weapon": "shotgun", "slot": "muzzle", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_shotgun_barrel_heavy_name", "fallback": "Тяжёлый ствол", "icon": "shotgun_barrel_heavy",
		"cost": [{"item_id": "steel_bar", "count": 5}, {"item_id": "factory_parts", "count": 4}, {"item_id": "carbon_fiber", "count": 3}],
		"stats": {"damage_add": 12.0, "range_add": 1.0, "durability_pct": 0.20},
		"active_skill": "spread_shot",
	},
	"shotgun_silencer": {
		"weapon": "shotgun", "slot": "muzzle", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_shotgun_barrel_silencer_name", "fallback": "Глушитель", "icon": "shotgun_barrel_silencer",
		"cost": [{"item_id": "iron_bar", "count": 6}, {"item_id": "spring", "count": 4}, {"item_id": "bolts", "count": 6}],
		"stats": {"damage_add": 5.0, "stability_add": 0.25, "silenced": 1.0},
	},
	"shotgun_big_ammo": {
		"weapon": "shotgun", "slot": "magazine", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_shotgun_magazine_ammo_big_name", "fallback": "Дополнительные патроны", "icon": "shotgun_magazine_ammo_big",
		"cost": [{"item_id": "leather", "count": 5}, {"item_id": "spring", "count": 4}, {"item_id": "iron_bar", "count": 4}],
		"stats": {"speed_pct": 0.15, "durability_pct": 0.25},
	},
	"shotgun_small_ammo": {
		"weapon": "shotgun", "slot": "magazine", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_shotgun_magazine_ammo_small_name", "fallback": "Запасные патроны", "icon": "shotgun_magazine_ammo_small",
		"cost": [{"item_id": "leather", "count": 3}, {"item_id": "duct_tape", "count": 3}],
		"stats": {"speed_pct": 0.08, "durability_pct": 0.12},
	},
	"shotgun_tactical_reloader": {
		"weapon": "shotgun", "slot": "grip", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_shotgun_reloader_tactical_name", "fallback": "Тактическое цевьё", "icon": "shotgun_reloader_tactical",
		"cost": [{"item_id": "rubber_parts", "count": 4}, {"item_id": "bolts", "count": 6}, {"item_id": "spring", "count": 4}],
		"stats": {"speed_pct": 0.18, "stability_add": 0.25, "crit_chance_add": 0.05},
	},
	"shotgun_handled_guard": {
		"weapon": "shotgun", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_shotgun_reloader_handled_name", "fallback": "Цевьё с рукояткой", "icon": "shotgun_reloader_handled",
		"cost": [{"item_id": "pine_plank", "count": 5}, {"item_id": "duct_tape", "count": 4}, {"item_id": "bolts", "count": 4}],
		"stats": {"stability_add": 0.20, "durability_pct": 0.15},
	},

	"machete_gut_hook": {
		"weapon": "machete", "slot": "blade", "rarity": "extra_rare", "starter_bp": false,
		"i2": "wpn_mod_machete_blade_guthook_name", "fallback": "Потрошитель", "icon": "machete_blade_guthook",
		"cost": [{"item_id": "steel_bar", "count": 4}, {"item_id": "iron_plate", "count": 4}, {"item_id": "carbon_fiber", "count": 2}],
		"stats": {"damage_add": 6.0, "crit_chance_add": 0.10, "crit_mult_add": 0.25, "durability_pct": 0.20},
		"active_skill": "gut_hook",
	},
	"machete_ripper": {
		"weapon": "machete", "slot": "blade", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_machete_blade_ripper_name", "fallback": "Ломтерезка", "icon": "machete_blade_ripper",
		"cost": [{"item_id": "iron_bar", "count": 6}, {"item_id": "nails", "count": 5}, {"item_id": "duct_tape", "count": 3}],
		"stats": {"damage_add": 4.0, "crit_chance_add": 0.06, "range_add": 0.15},
	},
	"machete_bone_handle": {
		"weapon": "machete", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_machete_handle_bone_name", "fallback": "Костяная рукоять", "icon": "machete_handle_bone",
		"cost": [{"item_id": "leather", "count": 5}, {"item_id": "duct_tape", "count": 4}, {"item_id": "nails", "count": 4}],
		"stats": {"speed_pct": 0.15, "crit_chance_add": 0.05, "durability_pct": 0.15},
	},
	"machete_carbon_handle": {
		"weapon": "machete", "slot": "grip", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_machete_handle_carbon_name", "fallback": "Карбоновая рукоять", "icon": "machete_handle_carbon",
		"cost": [{"item_id": "carbon_fiber", "count": 3}, {"item_id": "rubber_parts", "count": 4}, {"item_id": "bolts", "count": 6}],
		"stats": {"speed_pct": 0.22, "damage_add": 2.0, "durability_pct": 0.25},
	},

	"crowbar_reinforced_tip": {
		"weapon": "crowbar", "slot": "blade", "rarity": "common", "starter_bp": true,
		"i2": "", "fallback": "Усиленный наконечник", "icon": "wpn_crowbar",
		"cost": [{"item_id": "iron_bar", "count": 5}, {"item_id": "nails", "count": 4}],
		"stats": {"damage_add": 3.0, "crit_chance_add": 0.06, "durability_pct": 0.18},
	},
	"crowbar_hooked_tip": {
		"weapon": "crowbar", "slot": "blade", "rarity": "rare", "starter_bp": false,
		"i2": "", "fallback": "Крюк-гвоздодёр", "icon": "wpn_crowbar",
		"cost": [{"item_id": "steel_bar", "count": 3}, {"item_id": "bolts", "count": 6}, {"item_id": "iron_plate", "count": 3}],
		"stats": {"damage_add": 5.0, "crit_chance_add": 0.08, "crit_mult_add": 0.20, "range_add": 0.15},
		"active_skill": "piercing_blow",
	},
	"crowbar_taped_grip": {
		"weapon": "crowbar", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_spear_wooden_handle_duct_tape_name", "fallback": "Древко с изолентой", "icon": "spear_handle_duct_tape",
		"cost": [{"item_id": "duct_tape", "count": 4}, {"item_id": "cloth", "count": 4}],
		"stats": {"speed_pct": 0.12, "durability_pct": 0.15},
	},
	"crowbar_rubber_grip": {
		"weapon": "crowbar", "slot": "grip", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_spear_wooden_handle_rubber_name", "fallback": "Древко с резиной", "icon": "spear_handle_rubber",
		"cost": [{"item_id": "rubber_parts", "count": 4}, {"item_id": "leather", "count": 3}],
		"stats": {"speed_pct": 0.18, "crit_chance_add": 0.05, "durability_pct": 0.20},
	},

	"spear_spiked_pointer": {
		"weapon": "spear", "slot": "blade", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_spear_wooden_pointer_spiked_name", "fallback": "Шипастый наконечник", "icon": "spear_pointer_spiked",
		"cost": [{"item_id": "nails", "count": 4}, {"item_id": "duct_tape", "count": 2}],
		"stats": {"damage_add": 3.0, "crit_chance_add": 0.05, "range_add": 0.20},
	},
	"spear_bloodspiller": {
		"weapon": "spear", "slot": "blade", "rarity": "rare", "starter_bp": false,
		"i2": "wpn_mod_spear_wooden_pointer_knife_name", "fallback": "Нож", "icon": "spear_pointer_knife",
		"cost": [{"item_id": "iron_bar", "count": 4}, {"item_id": "duct_tape", "count": 4}, {"item_id": "leather", "count": 3}],
		"stats": {"damage_add": 6.0, "crit_chance_add": 0.10, "crit_mult_add": 0.20, "range_add": 0.25},
	},
	"spear_rope_handle": {
		"weapon": "spear", "slot": "grip", "rarity": "common", "starter_bp": true,
		"i2": "wpn_mod_spear_wooden_handle_rope_name", "fallback": "Удобное древко", "icon": "spear_handle_rope",
		"cost": [{"item_id": "rope", "count": 4}, {"item_id": "pine_plank", "count": 3}],
		"stats": {"speed_pct": 0.15, "durability_pct": 0.25},
	},
	"spear_sidearm_wire": {
		"weapon": "spear", "slot": "grip", "rarity": "rare", "starter_bp": true,
		"i2": "wpn_mod_spear_wooden_sidearm_barbed_wire_name", "fallback": "Шипастая боковина", "icon": "spear_sidearm_barbedwire",
		"cost": [{"item_id": "iron_bar", "count": 3}, {"item_id": "nails", "count": 5}, {"item_id": "rope", "count": 3}],
		"stats": {"damage_add": 2.0, "speed_pct": 0.10, "durability_pct": 0.20},
	},
}

var unlocked_blueprints: Dictionary = {}
var assembled_mods: Dictionary = {}
var equipped_mods: Dictionary = {}
var skill_cooldowns: Dictionary = {}


func _init() -> void:
	_ensure_defaults()


func _ensure_defaults() -> void:
	for mid in MOD_CATALOG.keys():
		var cfg := MOD_CATALOG[mid] as Dictionary
		if bool(cfg.get("starter_bp", false)) and not unlocked_blueprints.has(mid):
			unlocked_blueprints[mid] = true
	for wid in CORE_WEAPONS:
		if not equipped_mods.has(wid):
			equipped_mods[wid] = {}


static func get_slot_display_name(slot_id: String) -> String:
	var cfg := SLOT_LABELS.get(slot_id, {}) as Dictionary
	if cfg.is_empty():
		return slot_id
	return AssetRegistry.tr_i2(str(cfg["i2"]), str(cfg["fallback"]))


static func get_mod_display_name(mod_id: String) -> String:
	var cfg := MOD_CATALOG.get(mod_id, {}) as Dictionary
	if cfg.is_empty():
		return mod_id
	var i2k := str(cfg.get("i2", ""))
	var fb := str(cfg.get("fallback", mod_id))
	return AssetRegistry.tr_i2(i2k, fb) if not i2k.is_empty() else fb


static func get_skill_display_name(skill_id: String) -> String:
	var cfg := ACTIVE_SKILLS.get(skill_id, {}) as Dictionary
	if cfg.is_empty():
		return skill_id
	return AssetRegistry.tr_i2(str(cfg["i2"]), str(cfg["fallback"]))


static func get_mods_for_weapon_slot(weapon_id: String, slot_id: String) -> Array[String]:
	var out: Array[String] = []
	for mid in MOD_CATALOG.keys():
		var cfg := MOD_CATALOG[mid] as Dictionary
		if str(cfg["weapon"]) == weapon_id and str(cfg["slot"]) == slot_id:
			out.append(str(mid))
	return out


static func get_slots_for_weapon(weapon_id: String) -> Array:
	return (WEAPON_SLOTS.get(weapon_id, []) as Array).duplicate()


func is_blueprint_unlocked(mod_id: String) -> bool:
	return bool(unlocked_blueprints.get(mod_id, false))


func unlock_blueprint(mod_id: String) -> bool:
	if not MOD_CATALOG.has(mod_id):
		return false
	if is_blueprint_unlocked(mod_id):
		return true
	unlocked_blueprints[mod_id] = true
	return true


func is_mod_assembled(mod_id: String) -> bool:
	return bool(assembled_mods.get(mod_id, false))


func can_assemble_mod(mod_id: String, inv: InventoryComp) -> Dictionary:
	if not MOD_CATALOG.has(mod_id):
		return {"ok": false, "reason": "Неизвестная модификация"}
	if not is_blueprint_unlocked(mod_id):
		return {"ok": false, "reason": "Сначала изучите чертёж модификации"}
	if is_mod_assembled(mod_id):
		return {"ok": false, "reason": "Модификация уже собрана"}
	if inv == null:
		return {"ok": false, "reason": "Инвентарь недоступен"}
	var cfg := MOD_CATALOG[mod_id] as Dictionary
	for ing_v in (cfg.get("cost", []) as Array):
		var ing := ing_v as Dictionary
		var iid := str(ing["item_id"])
		var need := int(ing["count"])
		if inv.count_item(iid) < need:
			var nm := str(ConfigDB.get_item(iid).get("name", iid))
			return {"ok": false, "reason": "Недостаточно: %s (%d/%d)" % [nm, inv.count_item(iid), need]}
	return {"ok": true, "reason": ""}


func assemble_mod(mod_id: String, inv: InventoryComp) -> bool:
	var chk := can_assemble_mod(mod_id, inv)
	if not bool(chk["ok"]):
		EventBus.toast_requested.emit(str(chk["reason"]))
		return false
	var cfg := MOD_CATALOG[mod_id] as Dictionary
	for ing_v in (cfg.get("cost", []) as Array):
		var ing := ing_v as Dictionary
		inv.remove_item(str(ing["item_id"]), int(ing["count"]))
	assembled_mods[mod_id] = true
	WorldState.notify_progression_event("unlock_weapon_mod", mod_id, 1)
	AudioHub.play_sfx("sounds_character_craft_success", -2.0)
	EventBus.toast_requested.emit("Модификация «%s» собрана!" % get_mod_display_name(mod_id))
	return true


func equip_mod(weapon_id: String, mod_id: String) -> bool:
	if not MOD_CATALOG.has(mod_id) or not is_mod_assembled(mod_id):
		return false
	var cfg := MOD_CATALOG[mod_id] as Dictionary
	if str(cfg["weapon"]) != weapon_id:
		return false
	var slot_id := str(cfg["slot"])
	var wmap := (equipped_mods.get(weapon_id, {}) as Dictionary).duplicate(true)
	wmap[slot_id] = mod_id
	equipped_mods[weapon_id] = wmap
	return true


func unequip_slot(weapon_id: String, slot_id: String) -> bool:
	if not equipped_mods.has(weapon_id):
		return false
	var wmap := (equipped_mods[weapon_id] as Dictionary).duplicate(true)
	if not wmap.has(slot_id):
		return false
	wmap.erase(slot_id)
	equipped_mods[weapon_id] = wmap
	return true


func toggle_mod(weapon_id: String, mod_id: String) -> bool:
	if not MOD_CATALOG.has(mod_id):
		return false
	var cfg := MOD_CATALOG[mod_id] as Dictionary
	if str(cfg["weapon"]) != weapon_id:
		return false
	var slot_id := str(cfg["slot"])
	var cur := str((equipped_mods.get(weapon_id, {}) as Dictionary).get(slot_id, ""))
	if cur == mod_id:
		return unequip_slot(weapon_id, slot_id)
	return equip_mod(weapon_id, mod_id)


func get_equipped_mods(weapon_id: String) -> Dictionary:
	return (equipped_mods.get(weapon_id, {}) as Dictionary).duplicate(true)


func get_equipped_mod_ids(weapon_id: String) -> Array[String]:
	var out: Array[String] = []
	var wmap := equipped_mods.get(weapon_id, {}) as Dictionary
	for sid in wmap.keys():
		var mid := str(wmap[sid])
		if not mid.is_empty() and MOD_CATALOG.has(mid):
			out.append(mid)
	return out


func compute_modified_stats(weapon_id: String, base_stats: Dictionary) -> Dictionary:
	var out := base_stats.duplicate(true)
	var base_dmg := float(base_stats.get("damage", 10))
	var base_crit_ch := float(base_stats.get("crit_chance", 0.05))
	var base_crit_m := float(base_stats.get("crit_mult", 1.5))
	var base_cd := float(base_stats.get("cooldown", 0.5))
	var base_spd := float(base_stats.get("attack_speed", (1.0 / maxf(0.05, base_cd))))
	var base_range := float(base_stats.get("range", 1.8))
	var base_dur := float(base_stats.get("durability", 100))
	var base_stab := float(base_stats.get("spread_stability", 0.55 if base_range > 3.0 else 0.80))

	var dmg_add := 0.0
	var dmg_pct := 0.0
	var crit_ch_add := 0.0
	var crit_m_add := 0.0
	var spd_pct := 0.0
	var spd_add := 0.0
	var range_add := 0.0
	var dur_pct := 0.0
	var dur_add := 0.0
	var stab_add := 0.0
	var silenced := false
	var active_skill := ""

	var mod_ids := get_equipped_mod_ids(weapon_id)
	for mid in mod_ids:
		var cfg := MOD_CATALOG[mid] as Dictionary
		var st := cfg.get("stats", {}) as Dictionary
		dmg_add += float(st.get("damage_add", 0.0))
		dmg_pct += float(st.get("damage_pct", 0.0))
		crit_ch_add += float(st.get("crit_chance_add", 0.0))
		crit_m_add += float(st.get("crit_mult_add", 0.0))
		spd_pct += float(st.get("speed_pct", 0.0))
		spd_add += float(st.get("speed_add", 0.0))
		range_add += float(st.get("range_add", 0.0))
		dur_pct += float(st.get("durability_pct", 0.0))
		dur_add += float(st.get("durability_add", 0.0))
		stab_add += float(st.get("stability_add", 0.0))
		if float(st.get("silenced", 0.0)) >= 0.5:
			silenced = true
		var sk := str(cfg.get("active_skill", ""))
		if not sk.is_empty():
			active_skill = sk

	var final_dmg := maxi(1, int(round((base_dmg + dmg_add) * (1.0 + dmg_pct))))
	var final_crit_ch := clampf(base_crit_ch + crit_ch_add, 0.0, 0.95)
	var final_crit_m := maxf(1.1, base_crit_m + crit_m_add)
	var final_spd := maxf(0.25, base_spd * (1.0 + spd_pct) + spd_add)
	var final_range := maxf(1.0, base_range + range_add)
	var final_dur := maxi(10, int(round(base_dur * (1.0 + dur_pct) + dur_add)))
	var final_stab := clampf(base_stab + stab_add, 0.0, 1.0)

	out["damage"] = final_dmg
	out["crit_chance"] = final_crit_ch
	out["crit_mult"] = final_crit_m
	out["attack_speed"] = final_spd
	out["cooldown"] = 1.0 / final_spd
	out["range"] = final_range
	out["durability"] = final_dur
	out["spread_stability"] = final_stab
	out["silenced"] = silenced
	out["active_skill"] = active_skill
	out["applied_mods"] = mod_ids
	return out


func get_active_skill_for_weapon(weapon_id: String) -> Dictionary:
	for mid in get_equipped_mod_ids(weapon_id):
		var sk := str((MOD_CATALOG[mid] as Dictionary).get("active_skill", ""))
		if not sk.is_empty() and ACTIVE_SKILLS.has(sk):
			return (ACTIVE_SKILLS[sk] as Dictionary).duplicate(true)
	return {}


func tick_cooldowns(delta: float) -> void:
	if delta <= 0.0:
		return
	for sk in skill_cooldowns.keys().duplicate():
		var rem := float(skill_cooldowns[sk]) - delta
		if rem <= 0.0:
			skill_cooldowns.erase(sk)
		else:
			skill_cooldowns[sk] = rem


func get_skill_cooldown_remaining(skill_id: String) -> float:
	return maxf(0.0, float(skill_cooldowns.get(skill_id, 0.0)))


func can_use_active_skill(weapon_id: String) -> bool:
	var sk := get_active_skill_for_weapon(weapon_id)
	if sk.is_empty():
		return false
	return get_skill_cooldown_remaining(str(sk["id"])) <= 0.0


func trigger_active_skill(weapon_id: String, base_stats: Dictionary = {}) -> Dictionary:
	var sk := get_active_skill_for_weapon(weapon_id)
	if sk.is_empty():
		return {"ok": false, "reason": "У оружия нет активного навыка"}
	var sid := str(sk["id"])
	var rem := get_skill_cooldown_remaining(sid)
	if rem > 0.0:
		return {"ok": false, "reason": "Перезарядка: %.1f с" % rem, "cooldown_remaining": rem}

	var src_base := base_stats if not base_stats.is_empty() else ConfigDB.get_item(weapon_id)
	var mod_stats := compute_modified_stats(weapon_id, src_base)
	var dmg := int(sk.get("aoe_damage", int(round(float(mod_stats.get("damage", 20)) * float(sk.get("damage_mult", 1.0))))))
	var cd := float(sk.get("cooldown", 12.0))
	skill_cooldowns[sid] = cd

	return {
		"ok": true,
		"skill_id": sid,
		"name": get_skill_display_name(sid),
		"damage": dmg,
		"shots": int(sk.get("shots", 1)),
		"aoe_radius": float(sk.get("aoe_radius", 0.0)),
		"cone_deg": float(sk.get("cone_deg", 0.0)),
		"max_targets": int(sk.get("max_targets", 1)),
		"slow_factor": float(sk.get("slow_factor", 1.0)),
		"slow_duration": float(sk.get("slow_duration", 0.0)),
		"bleed_dps": float(sk.get("bleed_dps", 0.0)),
		"bleed_duration": float(sk.get("bleed_duration", 0.0)),
		"armor_pen": float(sk.get("armor_pen", 0.0)),
		"knockback": float(sk.get("knockback", 0.0)),
		"durability_cost": int(sk.get("durability_cost", 2)),
		"cooldown": cd,
	}


func to_save_dict() -> Dictionary:
	return {
		"unlocked_blueprints": unlocked_blueprints.duplicate(true),
		"assembled_mods": assembled_mods.duplicate(true),
		"equipped_mods": equipped_mods.duplicate(true),
		"skill_cooldowns": skill_cooldowns.duplicate(true),
	}


func from_save_dict(data: Dictionary) -> void:
	unlocked_blueprints = (data.get("unlocked_blueprints", {}) as Dictionary).duplicate(true)
	assembled_mods = (data.get("assembled_mods", {}) as Dictionary).duplicate(true)
	equipped_mods = (data.get("equipped_mods", {}) as Dictionary).duplicate(true)
	skill_cooldowns = (data.get("skill_cooldowns", {}) as Dictionary).duplicate(true)
	_ensure_defaults()
