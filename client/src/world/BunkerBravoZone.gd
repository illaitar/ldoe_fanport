class_name BunkerBravoZone
extends Node3D
## Bunker Bravo orchestrator (Floor 0 Surface, Floor 1 Lobby, Floors 2-4 Underground)
## with IL2CPP-faithful radiation max-HP capping, 5 Lobby Terminal buffs (max 2 active),
## and 3 floor bosses (Liquidator, Dr. Dread, Cocoon).

signal request_floor_change(target_floor: int)
signal request_open_terminal(cur_floor: int)
signal request_open_lift(from_floor: int)
signal request_exit_to_map()
signal radiation_changed(rad_level: float, effective_max_hp: int, base_max_hp: int, rad_rate: float)
signal terminal_state_changed(active_buffs: Array[String], repaired: Dictionary)
signal boss_phase_changed(boss_id: String, phase_name: String, hp: int, max_hp: int)

const FLOOR_SCENES := {
	0: "bravo_surface",
	1: "bravo_lobby",
	2: "bravo_floor4", # APK Bunker_Bravo_Level_2 carries "FLOOR 02" wall stencil
	3: "bravo_floor3", # APK Bunker_Bravo_Level_1 carries "FLOOR 03" wall stencil
	4: "bravo_floor2", # APK Bunker_Bravo_Level_0 carries "FLOOR 04" wall stencil
}

const FLOOR_TITLES := {
	0: "Бункер «Браво» — Поверхность",
	1: "Бункер «Браво» — Лобби",
	2: "Бункер «Браво» — Этаж 2 (Лаборатория)",
	3: "Бункер «Браво» — Этаж 3 (Реактор)",
	4: "Бункер «Браво» — Этаж 4 (Охлаждение)",
}

# Exact BravoTerminalDialog::CanEnableTrigger (RVA 0x4DD033C) energy budget cap
const MAX_ACTIVE_BUFFS: int = 2
# Exact LDoE radiation floor: LimitedResource.DecreaseAmount caps Max HP down to 10 HP
const MIN_RADIATION_MAX_HP: int = 10
const EXIT_BORDER_M: float = 23.8

# Ambient radiation accumulation rates (points/sec) on Floors 2-4 before mitigation
const FLOOR_RAD_RATES := {
	2: 1.65,
	3: 2.35,
	4: 3.20,
}

const TERMINAL_BUFF_IDS: Array[String] = [
	"turret_deactivation",
	"patrol_cancel",
	"opening_locks",
	"ventilation_clearance",
	"water_pumps",
]

const TERMINAL_BUFF_SPECS := {
	"turret_deactivation": {
		"id": "turret_deactivation",
		"name": "Отключение турелей",
		"desc": "Отключает все автоматические и тяжёлые турели на этажах 2–4.",
		"icon_sprite": "Icon_Turret",
		"default_repaired": true,
		"repair_cost": {"iron_bar": 10, "transistor": 10, "wiring": 8},
	},
	"patrol_cancel": {
		"id": "patrol_cancel",
		"name": "Отмена патруля",
		"desc": "Блокирует патрульные двери и убирает патрулирующих элитных зомби.",
		"icon_sprite": "Icon_Alarm",
		"default_repaired": true,
		"repair_cost": {"iron_bar": 10, "rubber_parts": 10, "duct_tape": 8},
	},
	"opening_locks": {
		"id": "opening_locks",
		"name": "Открытие замков",
		"desc": "Открывает запертые комнаты складов с дополнительным элитным лутом.",
		"icon_sprite": "Icon_Unlock",
		"default_repaired": false,
		"repair_cost": {"iron_bar": 12, "bearings": 8, "rubber_parts": 8},
	},
	"ventilation_clearance": {
		"id": "ventilation_clearance",
		"name": "Очистка вентиляции",
		"desc": "Очищает вентиляционные шахты от спор и снижает радиационный фон на 20%.",
		"icon_sprite": "Icon_Ventilation",
		"default_repaired": false,
		"repair_cost": {"iron_bar": 12, "rubber_parts": 10, "aluminum_bar": 6},
	},
	"water_pumps": {
		"id": "water_pumps",
		"name": "Водяные насосы",
		"desc": "Откачивает радиоактивную воду из затопленных коридоров (убирает замедление и фон).",
		"icon_sprite": "Icon_WaterPipe",
		"default_repaired": false,
		"repair_cost": {"iron_bar": 14, "rubber_parts": 12, "engine_parts": 4},
	},
}

# Coordinator merge snippet: client/data/items.json (100% verified APK sprites in packs/index.json)
const NEW_ITEMS_SNIPPET := {
	"carbon_composite": {
		"id": "carbon_composite",
		"name": "Карбон",
		"description": "Чрезвычайно прочный композитный материал из лабораторий Бункера «Браво».",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_carbon_fiber",
	},
	"factory_parts": {
		"id": "factory_parts",
		"name": "Заводские детали",
		"description": "Точные оружейные компоненты для модификаций и ремонта систем бункера.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_weaponparts",
	},
	"atv_transmission": {
		"id": "atv_transmission",
		"name": "Трансмиссия вездехода",
		"description": "Редкий силовой агрегат для сборки вездехода (ATV).",
		"category": "resource",
		"max_stack": 5,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "atv_transmission",
	},
	"lead_plate": {
		"id": "lead_plate",
		"name": "Свинцовый лист",
		"description": "Плотная свинцовая пластина для защиты от радиации и крафта вездехода.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "res_lead_sheet",
	},
	"car_battery": {
		"id": "car_battery",
		"name": "Аккумулятор",
		"description": "Тяжёлая батарея из реакторного сектора «Браво» для питания техники.",
		"category": "resource",
		"max_stack": 5,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "car_battery",
	},
	"gas_cylinder": {
		"id": "gas_cylinder",
		"name": "Газовый баллон",
		"description": "Баллон со сжатым газом с 4-го этажа Бункера «Браво».",
		"category": "resource",
		"max_stack": 5,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "gas_bottle",
	},
	"antirad_pills": {
		"id": "antirad_pills",
		"name": "Таблетки от радиации",
		"description": "Снижают накопленную радиацию на 45%, восстанавливая максимум HP, и дают +35% защиты на 30 сек.",
		"category": "consumable",
		"max_stack": 20,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 15,
		"rad_cure": 45.0,
		"rad_buff_resist": 0.35,
		"rad_buff_sec": 30.0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "quick_heal",
		"icon_sprite": "radiation_pills",
	},
	"antirad_ampoule": {
		"id": "antirad_ampoule",
		"name": "Антирадин (ампула)",
		"description": "Полностью снимает радиационное поражение (восстанавливает 100% Max HP) и даёт +60% защиты на 60 сек.",
		"category": "consumable",
		"max_stack": 10,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 35,
		"rad_cure": 100.0,
		"rad_buff_resist": 0.60,
		"rad_buff_sec": 60.0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "quick_heal",
		"icon_sprite": "antirad_blocker_buff",
	},
	"rad_suit": {
		"id": "rad_suit",
		"name": "Антирад-костюм",
		"description": "Герметичный защитный костюм. Снижает скорость накопления радиации на 55%.",
		"category": "armor",
		"max_stack": 1,
		"durability": 140,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 14,
		"rad_resist": 0.55,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "torso",
		"icon_sprite": "antiradiation_shirt",
	},
	"cbrn_suit": {
		"id": "cbrn_suit",
		"name": "Боевой костюм РХБЗ (CBRN)",
		"description": "Усиленный боевой антирад-костюм со свинцовой прослойкой. Снижает радиацию на 75%.",
		"category": "armor",
		"max_stack": 1,
		"durability": 220,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 28,
		"rad_resist": 0.75,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "torso",
		"icon_sprite": "antiradiation_armor_shirt",
	},
	"cbrn_helmet": {
		"id": "cbrn_helmet",
		"name": "Боевой антирад-шлем (CBRN)",
		"description": "Шлем РХБЗ со встроенным противогазом (+20% защиты от радиации).",
		"category": "armor",
		"max_stack": 1,
		"durability": 200,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 10,
		"gas_resist": true,
		"rad_resist": 0.20,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "head",
		"icon_sprite": "antiradiation_armor_hat",
	},
	"cbrn_jacket": {
		"id": "cbrn_jacket",
		"name": "Боевая антирад-куртка (CBRN)",
		"description": "Бронированная куртка РХБЗ (+20% защиты от радиации).",
		"category": "armor",
		"max_stack": 1,
		"durability": 200,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 14,
		"rad_resist": 0.20,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "torso",
		"icon_sprite": "antiradiation_armor_shirt",
	},
	"cbrn_pants": {
		"id": "cbrn_pants",
		"name": "Боевые антирад-штаны (CBRN)",
		"description": "Штаны РХБЗ со свинцовой прослойкой (+20% защиты от радиации).",
		"category": "armor",
		"max_stack": 1,
		"durability": 200,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 12,
		"rad_resist": 0.20,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "legs",
		"icon_sprite": "antiradiation_armor_pants",
	},
	"cbrn_boots": {
		"id": "cbrn_boots",
		"name": "Боевая антирад-обувь (CBRN)",
		"description": "Герметичные ботинки РХБЗ (+20% защиты от радиации, +0.4 скорости).",
		"category": "armor",
		"max_stack": 1,
		"durability": 200,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 8,
		"rad_resist": 0.20,
		"speed_bonus": 0.4,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "feet",
		"icon_sprite": "antiradiation_armor_boots",
	},
	"bunker_bravo_card": {
		"id": "bunker_bravo_card",
		"name": "Карта доступа «B»",
		"description": "Ключ-карта для активации наземного терминала Бункера «Браво».",
		"category": "resource",
		"max_stack": 5,
		"durability": 0,
		"damage": 0,
		"cooldown": 0.0,
		"range": 0.0,
		"armor": 0,
		"heal_amount": 0,
		"bonus_slots": 0,
		"tool_tag": "",
		"slot": "",
		"icon_sprite": "pass_card_b",
	},
}

# Coordinator merge snippet: client/data/enemies.json
const NEW_ENEMIES_SNIPPET := {
	"liquidator": {
		"id": "liquidator",
		"name": "Ликвидатор",
		"max_hp": 1000,
		"damage": 38,
		"armor": 18,
		"attack_cooldown": 1.45,
		"attack_range": 2.2,
		"move_speed": 2.75,
		"aggro_radius": 12.0,
		"sneak_aggro_mult": 0.9,
		"scale_mult": 1.28,
		"boss": true,
		"bravo_boss": true,
		"xp": 600,
		"loot_table": "bravo_boss_liquidator",
		"rig": "frenzied_giant",
	},
	"dr_dread": {
		"id": "dr_dread",
		"name": "Доктор Дредд",
		"max_hp": 1500,
		"damage": 42,
		"armor": 10,
		"attack_cooldown": 1.35,
		"attack_range": 2.2,
		"move_speed": 2.9,
		"aggro_radius": 13.0,
		"sneak_aggro_mult": 0.9,
		"scale_mult": 1.24,
		"boss": true,
		"bravo_boss": true,
		"xp": 900,
		"loot_table": "bravo_boss_dr_dread",
		"rig": "toxic_abomination",
	},
	"cocoon": {
		"id": "cocoon",
		"name": "Заражённая плоть (Кокон)",
		"max_hp": 2000,
		"damage": 48,
		"armor": 12,
		"attack_cooldown": 1.6,
		"attack_range": 2.6,
		"move_speed": 1.35,
		"aggro_radius": 14.0,
		"sneak_aggro_mult": 1.0,
		"scale_mult": 1.34,
		"boss": true,
		"bravo_boss": true,
		"xp": 1400,
		"loot_table": "bravo_boss_cocoon",
		"rig": "blind_one",
	},
	"cocoon_baby": {
		"id": "cocoon_baby",
		"name": "Ошмёток плоти",
		"max_hp": 60,
		"damage": 24,
		"attack_cooldown": 0.9,
		"attack_range": 1.4,
		"move_speed": 4.1,
		"aggro_radius": 14.0,
		"sneak_aggro_mult": 1.0,
		"xp": 45,
		"loot_table": "zombie_toxic",
		"rig": "fast_biter",
	},
}

# Coordinator merge snippet: client/data/loot_tables.json
const NEW_LOOT_SNIPPET := {
	"bravo_lobby_crate": {
		"id": "bravo_lobby_crate",
		"min_drops": 3,
		"entries": [
			{"item_id": "antirad_pills", "chance": 0.9, "min_count": 2, "max_count": 4},
			{"item_id": "factory_parts", "chance": 0.75, "min_count": 1, "max_count": 3},
			{"item_id": "carbon_composite", "chance": 0.6, "min_count": 1, "max_count": 2},
			{"item_id": "medkit", "chance": 0.8, "min_count": 1, "max_count": 3},
		],
	},
	"bravo_antirad_locker": {
		"id": "bravo_antirad_locker",
		"min_drops": 3,
		"entries": [
			{"item_id": "antirad_pills", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "antirad_ampoule", "chance": 0.9, "min_count": 1, "max_count": 2},
			{"item_id": "rad_suit", "chance": 0.5, "min_count": 1, "max_count": 1},
			{"item_id": "lead_plate", "chance": 0.7, "min_count": 1, "max_count": 3},
		],
	},
	"bravo_floor2_chest": {
		"id": "bravo_floor2_chest",
		"min_drops": 3,
		"entries": [
			{"item_id": "carbon_composite", "chance": 0.95, "min_count": 2, "max_count": 4},
			{"item_id": "factory_parts", "chance": 0.9, "min_count": 2, "max_count": 4},
			{"item_id": "lead_plate", "chance": 0.75, "min_count": 1, "max_count": 3},
			{"item_id": "antirad_pills", "chance": 0.7, "min_count": 1, "max_count": 3},
		],
	},
	"bravo_floor2_elite": {
		"id": "bravo_floor2_elite",
		"min_drops": 4,
		"entries": [
			{"item_id": "carbon_composite", "chance": 1.0, "min_count": 3, "max_count": 6},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "lead_plate", "chance": 0.9, "min_count": 2, "max_count": 4},
			{"item_id": "atv_transmission", "chance": 0.45, "min_count": 1, "max_count": 1},
			{"item_id": "antirad_ampoule", "chance": 0.75, "min_count": 1, "max_count": 2},
		],
	},
	"bravo_floor3_chest": {
		"id": "bravo_floor3_chest",
		"min_drops": 3,
		"entries": [
			{"item_id": "car_battery", "chance": 0.9, "min_count": 1, "max_count": 2},
			{"item_id": "factory_parts", "chance": 0.9, "min_count": 2, "max_count": 4},
			{"item_id": "carbon_composite", "chance": 0.85, "min_count": 2, "max_count": 4},
			{"item_id": "lead_plate", "chance": 0.8, "min_count": 2, "max_count": 3},
		],
	},
	"bravo_floor3_elite": {
		"id": "bravo_floor3_elite",
		"min_drops": 4,
		"entries": [
			{"item_id": "car_battery", "chance": 1.0, "min_count": 2, "max_count": 3},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 3, "max_count": 6},
			{"item_id": "carbon_composite", "chance": 0.95, "min_count": 2, "max_count": 5},
			{"item_id": "atv_transmission", "chance": 0.65, "min_count": 1, "max_count": 1},
			{"item_id": "lead_plate", "chance": 0.9, "min_count": 2, "max_count": 4},
		],
	},
	"bravo_floor4_chest": {
		"id": "bravo_floor4_chest",
		"min_drops": 4,
		"entries": [
			{"item_id": "gas_cylinder", "chance": 0.95, "min_count": 1, "max_count": 2},
			{"item_id": "car_battery", "chance": 0.85, "min_count": 1, "max_count": 2},
			{"item_id": "lead_plate", "chance": 0.9, "min_count": 2, "max_count": 4},
			{"item_id": "carbon_composite", "chance": 0.9, "min_count": 2, "max_count": 4},
		],
	},
	"bravo_floor4_elite": {
		"id": "bravo_floor4_elite",
		"min_drops": 5,
		"entries": [
			{"item_id": "gas_cylinder", "chance": 1.0, "min_count": 2, "max_count": 3},
			{"item_id": "atv_transmission", "chance": 0.9, "min_count": 1, "max_count": 2},
			{"item_id": "car_battery", "chance": 0.95, "min_count": 1, "max_count": 3},
			{"item_id": "carbon_composite", "chance": 1.0, "min_count": 3, "max_count": 6},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 3, "max_count": 6},
			{"item_id": "lead_plate", "chance": 0.95, "min_count": 2, "max_count": 5},
		],
	},
	"bravo_boss_liquidator": {
		"id": "bravo_boss_liquidator",
		"min_drops": 4,
		"entries": [
			{"item_id": "carbon_composite", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "lead_plate", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "antirad_ampoule", "chance": 0.85, "min_count": 1, "max_count": 2},
			{"item_id": "atv_transmission", "chance": 0.5, "min_count": 1, "max_count": 1},
		],
	},
	"bravo_boss_dr_dread": {
		"id": "bravo_boss_dr_dread",
		"min_drops": 4,
		"entries": [
			{"item_id": "car_battery", "chance": 1.0, "min_count": 2, "max_count": 3},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 4, "max_count": 6},
			{"item_id": "carbon_composite", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "atv_transmission", "chance": 0.75, "min_count": 1, "max_count": 1},
			{"item_id": "cbrn_helmet", "chance": 0.45, "min_count": 1, "max_count": 1},
		],
	},
	"bravo_boss_cocoon": {
		"id": "bravo_boss_cocoon",
		"min_drops": 5,
		"entries": [
			{"item_id": "gas_cylinder", "chance": 1.0, "min_count": 2, "max_count": 4},
			{"item_id": "atv_transmission", "chance": 1.0, "min_count": 1, "max_count": 2},
			{"item_id": "car_battery", "chance": 1.0, "min_count": 2, "max_count": 3},
			{"item_id": "carbon_composite", "chance": 1.0, "min_count": 4, "max_count": 6},
			{"item_id": "factory_parts", "chance": 1.0, "min_count": 4, "max_count": 6},
			{"item_id": "lead_plate", "chance": 1.0, "min_count": 3, "max_count": 5},
			{"item_id": "cbrn_suit", "chance": 0.65, "min_count": 1, "max_count": 1},
		],
	},
}

# Coordinator merge snippet: client/data/locations.json
const NEW_LOCATION_SNIPPET := {
	"bunker_bravo": {
		"id": "bunker_bravo",
		"name": "Бункер «Браво»",
		"kind": "bunker_bravo",
		"danger": 3,
		"preview_sprite": "Image_MilitaryBase",
		"desc": "Радиоактивный подземный комплекс. 5 терминалов усилений, Ликвидатор, Доктор Дредд, Кокон и детали ATV.",
	},
}

# Shared Bravo run state across floor transitions (0..4)
static var bravo_generator_installed: bool = false
static var repaired_terminals: Dictionary = {
	"turret_deactivation": true,
	"patrol_cancel": true,
	"opening_locks": false,
	"ventilation_clearance": false,
	"water_pumps": false,
}
static var active_terminal_buffs: Array[String] = []
static var radiation_level: float = 0.0
static var antirad_buff_timer: float = 0.0
static var antirad_buff_resist: float = 0.0
static var floor_elapsed_sec: float = 0.0
static var _compiled_cache: Dictionary = {}

var floor_idx: int = 0
var nav_grid: NavGrid = null
var spawn_pos: Vector3 = Vector3.ZERO
var active_boss: BravoBossController = null
var spawned_turrets: Array[EnemyController] = []
var spawned_patrols: Array[EnemyController] = []
var spawned_regulars: Array[EnemyController] = []
var spawned_chests: Array[LootContainer] = []
var locked_room_doors: Array[String] = []
var active_hazards: Array[Dictionary] = []

var _player: PlayerController = null
var _vfx: VfxPool = null
var _spec: Dictionary = {}
var _persist_enabled: bool = true
var _door_groups: Dictionary = {}
var _exiting_to_map: bool = false
var _rad_emit_accum: float = 0.0
var _hazard_tick_accum: float = 0.0
var _last_rad_rate: float = 0.0


func _ready() -> void:
	process_physics_priority = 50


func _exit_tree() -> void:
	if is_instance_valid(_player) and _player.health != null:
		_player.health.max_hp_cap = -1


class BravoBossController extends EnemyController:
	## Dedicated Bunker Bravo floor boss controller extending EnemyController:
	## Liquidator (1000 HP: Acid Puddles + <50% Rush), Dr. Dread (1500 HP: Adds + Healing Pod),
	## Cocoon (2000 HP: Toxic Burst + 70%/35% Shielded Phases + Cocoon Babies).
	var owner_zone: Node3D = null
	var boss_phase: String = "phase_1"
	var shield_active: bool = false
	var shield_timer: float = 0.0
	var shield_phases_triggered: int = 0
	var rush_active: bool = false
	var rush_timer: float = 0.0
	var rush_dir: Vector3 = Vector3.FORWARD
	var healing_pod_active: bool = false
	var healing_pod_hp: int = 0
	var healing_pod_pos: Vector3 = Vector3.ZERO
	var healing_pod_node: Node3D = null
	var healing_pods_triggered: int = 0
	var active_acid_puddles: Array[Dictionary] = []
	var summoned_adds: Array[EnemyController] = []
	var toxic_burst_count: int = 0
	var rush_count: int = 0

	var _ability_cd: float = 3.0
	var _secondary_cd: float = 6.0
	var _heal_tick_accum: float = 0.0
	var _puddle_tick_accum: float = 0.0
	var _phase_emit_lock: String = ""

	func setup_boss(p_boss_id: String, p_uid: String, p_floor: int, p_player: PlayerController, p_nav: NavGrid, p_vfx: VfxPool, p_zone: Node3D, p_bdef: Dictionary = {}) -> void:
		owner_zone = p_zone
		setup(p_boss_id, p_uid, p_floor, p_player, p_nav, p_vfx, false)
		if not p_bdef.is_empty():
			def = p_bdef.duplicate(true)
			display_name = str(def.get("name", p_boss_id))
			var target_hp := int(def.get("max_hp", 1000))
			if health != null:
				health.max_hp = target_hp
				health.hp = target_hp
		var sc := float(def.get("scale_mult", 1.25))
		if not rig.is_empty() and rig.has("root"):
			(rig["root"] as Node3D).scale = Vector3(sc, sc, sc)
		_attach_boss_marker()
		boss_phase = "phase_1"
		_ability_cd = 2.5
		_secondary_cd = 5.0

	func _attach_boss_marker() -> void:
		var ring := MeshInstance3D.new()
		ring.name = "BossAuraRing"
		var cm := CylinderMesh.new()
		cm.top_radius = 1.25
		cm.bottom_radius = 1.25
		cm.height = 0.05
		ring.mesh = cm
		var mat := StandardMaterial3D.new()
		mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		match enemy_id:
			"liquidator":
				mat.albedo_color = Color(0.28, 0.92, 0.24, 0.42)
			"dr_dread":
				mat.albedo_color = Color(0.74, 0.22, 0.92, 0.42)
			_:
				mat.albedo_color = Color(0.95, 0.56, 0.14, 0.48)
		ring.material_override = mat
		ring.position.y = 0.04
		add_child(ring)

	func receive_damage(
		raw_dmg: int,
		is_crit: bool,
		attacker: Node,
		armor_pen: float = 0.0,
		damage_modifier: float = 1.0,
		crit_multiplier: float = 1.0
	) -> int:
		if not is_alive_enemy():
			return 0
		_aggroed = true
		var armor := float(def.get("armor", 12.0))
		if enemy_id == "cocoon" and shield_active:
			armor = 95.0
		var dealt := health.apply_damage(raw_dmg, armor, is_crit, attacker, false, armor_pen, damage_modifier, crit_multiplier, false)
		if ai_state == AiState.IDLE:
			ai_state = AiState.CHASE
		_evaluate_hp_phase_triggers()
		return dealt

	func _evaluate_hp_phase_triggers() -> void:
		if not is_alive_enemy() or health == null:
			return
		var hp_frac := float(health.hp) / float(maxi(1, health.max_hp))
		if enemy_id == "liquidator":
			if hp_frac <= 0.50 and boss_phase != "enrage_rush":
				boss_phase = "enrage_rush"
				_emit_phase("enrage_rush")
				EventBus.toast_requested.emit("Ликвидатор в ярости! Уклоняйтесь от рывков и кислотных луж!")
		elif enemy_id == "dr_dread":
			if (healing_pods_triggered == 0 and hp_frac <= 0.65) or (healing_pods_triggered == 1 and hp_frac <= 0.30):
				healing_pods_triggered += 1
				_activate_healing_pod()
		elif enemy_id == "cocoon":
			if (shield_phases_triggered == 0 and hp_frac <= 0.70) or (shield_phases_triggered == 1 and hp_frac <= 0.35):
				shield_phases_triggered += 1
				_activate_cocoon_shield()

	func _emit_phase(pname: String) -> void:
		if pname == _phase_emit_lock:
			return
		_phase_emit_lock = pname
		if is_instance_valid(owner_zone) and health != null:
			owner_zone.emit_signal("boss_phase_changed", enemy_id, pname, health.hp, health.max_hp)

	func _physics_process(delta: float) -> void:
		if ai_state == AiState.DEAD or not is_alive_enemy():
			return
		tick_boss_mechanics(delta)
		if rush_active:
			_tick_liquidator_rush(delta)
			return
		super._physics_process(delta)

	func tick_boss_mechanics(delta: float) -> void:
		if not is_alive_enemy():
			return
		_evaluate_hp_phase_triggers()
		_tick_acid_puddles(delta)
		if not is_instance_valid(player_ref) or player_ref.state == PlayerController.State.DEAD:
			return
		_ability_cd = maxf(0.0, _ability_cd - delta)
		_secondary_cd = maxf(0.0, _secondary_cd - delta)

		match enemy_id:
			"liquidator":
				_tick_liquidator_ai()
			"dr_dread":
				_tick_dr_dread_ai(delta)
			"cocoon":
				_tick_cocoon_ai(delta)

	func _tick_liquidator_ai() -> void:
		if _ability_cd <= 0.0:
			_ability_cd = 3.0 if boss_phase == "enrage_rush" else 4.2
			spawn_acid_puddle(player_ref.global_position)
		if boss_phase == "enrage_rush" and _secondary_cd <= 0.0 and not rush_active:
			_secondary_cd = 5.5
			trigger_liquidator_rush()

	func spawn_acid_puddle(target_pos: Vector3) -> Dictionary:
		# Exact SpawnCircleTraceLocationAction (RVA 0x45A4278) persistent toxic circle
		var ppos := Vector3(target_pos.x, 0.0, target_pos.z)
		var vis := MeshInstance3D.new()
		var cm := CylinderMesh.new()
		cm.top_radius = 2.6
		cm.bottom_radius = 2.6
		cm.height = 0.05
		vis.mesh = cm
		var mat := StandardMaterial3D.new()
		mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
		mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
		mat.albedo_color = Color(0.24, 0.88, 0.18, 0.45)
		vis.material_override = mat
		vis.position = ppos + Vector3(0.0, 0.04, 0.0)
		if is_instance_valid(owner_zone):
			owner_zone.add_child(vis)
		var entry := {"pos": ppos, "radius": 2.6, "remaining": 10.0, "node": vis}
		active_acid_puddles.append(entry)
		AudioHub.play_sfx("sounds_bravo_zombie_pod_boss_spit", -4.0)
		if vfx_pool != null:
			vfx_pool.spawn_aoe_ring(ppos, 2.6, 0.85, Color(0.28, 0.92, 0.18, 0.55))
		return entry

	func trigger_liquidator_rush() -> void:
		if not is_instance_valid(player_ref):
			return
		var d := player_ref.global_position - global_position
		d.y = 0.0
		rush_dir = d.normalized() if d.length_squared() > 0.01 else Vector3.FORWARD
		rush_active = true
		rush_timer = 1.25
		rush_count += 1
		if vfx_pool != null:
			vfx_pool.spawn_aoe_ring(global_position + rush_dir * 3.2, 1.6, 0.7, Color(0.95, 0.24, 0.14, 0.5))

	func _tick_liquidator_rush(delta: float) -> void:
		rush_timer -= delta
		velocity = rush_dir * 9.5
		move_and_slide()
		global_position.y = 0.0
		rotation.y = atan2(rush_dir.x, rush_dir.z)
		if is_instance_valid(player_ref) and global_position.distance_to(player_ref.global_position) <= 1.55:
			player_ref.receive_enemy_hit(42, false, self)
			rush_active = false
			return
		if get_slide_collision_count() > 0 or rush_timer <= 0.0:
			rush_active = false

	func _tick_acid_puddles(delta: float) -> void:
		if active_acid_puddles.is_empty():
			return
		_puddle_tick_accum += delta
		var do_dmg := _puddle_tick_accum >= 0.85
		if do_dmg:
			_puddle_tick_accum = 0.0
		var keep: Array[Dictionary] = []
		for pd in active_acid_puddles:
			pd["remaining"] = float(pd["remaining"]) - delta
			if float(pd["remaining"]) <= 0.0:
				var nd := pd.get("node", null) as Node3D
				if is_instance_valid(nd):
					nd.queue_free()
				continue
			if do_dmg and is_instance_valid(player_ref) and player_ref.state != PlayerController.State.DEAD:
				var pp := pd["pos"] as Vector3
				var dist := Vector2(player_ref.global_position.x - pp.x, player_ref.global_position.z - pp.z).length()
				if dist <= float(pd["radius"]):
					player_ref.receive_enemy_hit(8, false, self)
			keep.append(pd)
		active_acid_puddles = keep

	func _tick_dr_dread_ai(delta: float) -> void:
		if _ability_cd <= 0.0:
			_ability_cd = 7.5
			summon_dread_adds(2)
		if healing_pod_active:
			_heal_tick_accum += delta
			if _heal_tick_accum >= 1.2:
				_heal_tick_accum = 0.0
				if health != null and health.is_alive():
					health.heal(25)
					EventBus.damage_dealt.emit(self, -25, false, global_position)

	func summon_dread_adds(count: int = 2) -> int:
		if not is_instance_valid(owner_zone):
			return 0
		var alive_adds: Array[EnemyController] = []
		for a in summoned_adds:
			if is_instance_valid(a) and a.is_alive_enemy():
				alive_adds.append(a)
		summoned_adds = alive_adds
		var to_spawn := mini(count, maxi(0, 4 - summoned_adds.size()))
		var spawned := 0
		for i in range(to_spawn):
			var etype := "riot_zombie" if (i % 2 == 0) else "toxic_spitter"
			var add_en := EnemyController.new()
			add_en.setup(etype, "dread_add_%d_%d" % [Time.get_ticks_msec(), i], floor_idx, player_ref, nav_grid, vfx_pool, false)
			var ang := float(i) * PI + 0.6
			add_en.position = global_position + Vector3(cos(ang) * 2.5, 0.0, sin(ang) * 2.5)
			owner_zone.add_child(add_en)
			add_en.alert_from_noise(player_ref.global_position if is_instance_valid(player_ref) else global_position)
			summoned_adds.append(add_en)
			spawned += 1
		if spawned > 0:
			EventBus.toast_requested.emit("Доктор Дредд призвал подкрепление (%d)!" % spawned)
		return spawned

	func _activate_healing_pod() -> void:
		if healing_pod_active:
			return
		boss_phase = "healing_pod"
		healing_pod_active = true
		healing_pod_hp = 200
		_heal_tick_accum = 0.0
		healing_pod_pos = global_position + Vector3(2.8, 0.0, 1.5)
		_emit_phase("healing_pod")
		if is_instance_valid(owner_zone):
			var pod := Node3D.new()
			pod.name = "DrDreadHealingPod"
			pod.position = healing_pod_pos
			var mi := MeshInstance3D.new()
			var cap := CapsuleMesh.new()
			cap.radius = 0.55
			cap.height = 1.8
			mi.mesh = cap
			mi.position.y = 0.9
			var mat := StandardMaterial3D.new()
			mat.albedo_color = Color(0.22, 0.95, 0.56, 0.85)
			mat.emission_enabled = true
			mat.emission = Color(0.18, 0.92, 0.48)
			mi.material_override = mat
			pod.add_child(mi)
			var ic := InteractableComp.new()
			ic.interact_id = "dr_dread_healing_pod"
			ic.interact_kind = "terminal"
			ic.display_name = "Отключить капсулу лечения Доктора Дредда"
			ic.radius = 2.6
			ic.ring_radius = 0.9
			ic.add_to_group("interactables")
			pod.add_child(ic)
			ic.interacted.connect(func(_actor: Node3D) -> void: damage_healing_pod(healing_pod_hp))
			owner_zone.add_child(pod)
			healing_pod_node = pod
		EventBus.toast_requested.emit("Доктор Дредд активировал лечебную капсулу! Отключите или уничтожьте её!")

	func damage_healing_pod(dmg: int) -> bool:
		if not healing_pod_active:
			return false
		healing_pod_hp = maxi(0, healing_pod_hp - dmg)
		if healing_pod_hp <= 0:
			healing_pod_active = false
			boss_phase = "phase_1"
			if is_instance_valid(healing_pod_node):
				healing_pod_node.queue_free()
			healing_pod_node = null
			_emit_phase("pod_destroyed")
			EventBus.toast_requested.emit("Лечебная капсула Доктора Дредда уничтожена!")
			return true
		return false

	func _tick_cocoon_ai(delta: float) -> void:
		if shield_active:
			shield_timer -= delta
			var live_babies := 0
			for b in summoned_adds:
				if is_instance_valid(b) and b.is_alive_enemy():
					live_babies += 1
			if shield_timer <= 0.0 or (live_babies == 0 and shield_timer < 6.5):
				shield_active = false
				boss_phase = "phase_1"
				_emit_phase("shield_down")
				EventBus.toast_requested.emit("Панцирь Кокона раскрылся! Наносите полный урон!")
		if _ability_cd <= 0.0:
			_ability_cd = 4.0
			trigger_cocoon_toxic_burst()

	func _activate_cocoon_shield() -> void:
		boss_phase = "shielded_phase"
		shield_active = true
		shield_timer = 8.0
		_emit_phase("shielded_phase")
		AudioHub.play_sfx("sounds_bravo_cocoon_baby_detonate", -2.0)
		if is_instance_valid(owner_zone):
			for i in range(2):
				var baby := EnemyController.new()
				baby.setup("cocoon_baby", "cocoon_baby_%d_%d" % [shield_phases_triggered, i], floor_idx, player_ref, nav_grid, vfx_pool, false)
				baby.position = global_position + Vector3(cos(float(i) * PI) * 2.2, 0.0, sin(float(i) * PI) * 2.2)
				owner_zone.add_child(baby)
				if is_instance_valid(player_ref):
					baby.alert_from_noise(player_ref.global_position)
				summoned_adds.append(baby)
		EventBus.toast_requested.emit("Кокон закрылся панцирем (броня 95) и выпустил паразитов!")

	func trigger_cocoon_toxic_burst() -> void:
		# Exact CocoonAttackLocationAction (RVA 0x453CCD0 / 0x453CF30)
		toxic_burst_count += 1
		AudioHub.play_sfx("sounds_bravo_zombie_pod_boss_spit", -2.0)
		if vfx_pool != null:
			vfx_pool.spawn_aoe_ring(global_position, 4.5, 0.9, Color(0.88, 0.42, 0.12, 0.55))
		if is_instance_valid(player_ref) and player_ref.state != PlayerController.State.DEAD:
			var dist := Vector2(player_ref.global_position.x - global_position.x, player_ref.global_position.z - global_position.z).length()
			if dist <= 4.5:
				player_ref.receive_enemy_hit(28, false, self)
				if is_instance_valid(owner_zone):
					owner_zone.call("add_radiation", 8.0)

	func _on_died(killer: Node) -> void:
		shield_active = false
		rush_active = false
		if healing_pod_active:
			damage_healing_pod(9999)
		for pd in active_acid_puddles:
			var nd := pd.get("node", null) as Node3D
			if is_instance_valid(nd):
				nd.queue_free()
		active_acid_puddles.clear()
		super._on_died(killer)
		if enemy_id == "cocoon":
			AudioHub.play_sfx("sounds_bravo_zombie_pod_boss_death", -1.0)
		if _corpse_loot.is_empty():
			_corpse_loot = ConfigDB.roll_loot(str(def.get("loot_table", "bravo_boss_liquidator")))
		if _corpse_loot.is_empty():
			_corpse_loot.append({"item_id": "carbon_composite", "count": 3, "durability": 0})
			_corpse_loot.append({"item_id": "factory_parts", "count": 3, "durability": 0})
		_emit_phase("defeated")
		EventBus.toast_requested.emit("Босс «%s» побеждён! Обыщите тело и сейф этажа." % display_name)


static func register_runtime_configs() -> void:
	if ConfigDB == null:
		return
	for iid in NEW_ITEMS_SNIPPET.keys():
		if not ConfigDB.items.has(iid):
			ConfigDB.items[iid] = (NEW_ITEMS_SNIPPET[iid] as Dictionary).duplicate(true)
	for eid in NEW_ENEMIES_SNIPPET.keys():
		if not ConfigDB.enemies.has(eid):
			ConfigDB.enemies[eid] = (NEW_ENEMIES_SNIPPET[eid] as Dictionary).duplicate(true)
	for lid in NEW_LOOT_SNIPPET.keys():
		if not ConfigDB.loot_tables.has(lid):
			ConfigDB.loot_tables[lid] = (NEW_LOOT_SNIPPET[lid] as Dictionary).duplicate(true)
	for loc_id in NEW_LOCATION_SNIPPET.keys():
		if not ConfigDB.locations.has(loc_id):
			ConfigDB.locations[loc_id] = (NEW_LOCATION_SNIPPET[loc_id] as Dictionary).duplicate(true)


static func reset_bravo_state() -> void:
	bravo_generator_installed = false
	repaired_terminals = {
		"turret_deactivation": true,
		"patrol_cancel": true,
		"opening_locks": false,
		"ventilation_clearance": false,
		"water_pumps": false,
	}
	active_terminal_buffs.clear()
	radiation_level = 0.0
	antirad_buff_timer = 0.0
	antirad_buff_resist = 0.0
	floor_elapsed_sec = 0.0
	if WorldState != null:
		WorldState.clear_zone_persistence("bunker_bravo")


static func is_terminal_repaired(buff_id: String) -> bool:
	return bool(repaired_terminals.get(buff_id, false))


static func is_buff_active(buff_id: String) -> bool:
	return active_terminal_buffs.has(buff_id)


static func get_active_buff_count() -> int:
	return active_terminal_buffs.size()


static func can_enable_terminal_buff() -> bool:
	# Exact BravoTerminalDialog::CanEnableTrigger (RVA 0x4DD033C)
	return active_terminal_buffs.size() < MAX_ACTIVE_BUFFS


static func repair_terminal(buff_id: String, inv: InventoryComp = null, free_override: bool = false) -> bool:
	if not TERMINAL_BUFF_SPECS.has(buff_id):
		return false
	if is_terminal_repaired(buff_id):
		return true
	if not free_override and inv != null:
		var spec: Dictionary = TERMINAL_BUFF_SPECS[buff_id] as Dictionary
		var cost: Dictionary = spec.get("repair_cost", {}) as Dictionary
		for item_id in cost.keys():
			if inv.count_item(str(item_id)) < int(cost[item_id]):
				EventBus.toast_requested.emit("Недостаточно деталей для ремонта терминала!")
				return false
		for item_id in cost.keys():
			inv.remove_item(str(item_id), int(cost[item_id]))
	repaired_terminals[buff_id] = true
	AudioHub.play_sfx("sounds_bravo_generator", -4.0)
	EventBus.toast_requested.emit("Терминал «%s» отремонтирован!" % str((TERMINAL_BUFF_SPECS[buff_id] as Dictionary).get("name", buff_id)))
	return true


static func toggle_terminal_buff(buff_id: String) -> bool:
	# Exact BravoTerminalDialog::OnTrapActivateButtonClick (RVA 0x4DD020C)
	if not TERMINAL_BUFF_SPECS.has(buff_id):
		return false
	if not is_terminal_repaired(buff_id):
		EventBus.toast_requested.emit("Терминал неисправен — сначала отремонтируйте его!")
		return false
	if active_terminal_buffs.has(buff_id):
		active_terminal_buffs.erase(buff_id)
		AudioHub.play_sfx("sounds_bravo_tumbler_switch", -4.0)
		return true
	if not can_enable_terminal_buff():
		EventBus.toast_requested.emit("Недостаточно энергии терминала! Максимум %d системы." % MAX_ACTIVE_BUFFS)
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false
	active_terminal_buffs.append(buff_id)
	AudioHub.play_sfx("sounds_bravo_tumbler_switch", -3.0)
	return true


static func compute_effective_max_hp(base_max_hp: int, rad_lvl: float) -> int:
	# Exact LimitedResource::GetMaxResourceValue (RVA 0x5C12CD0): Maximum - DecreaseAmount
	var clamped_rad := clampf(rad_lvl, 0.0, 100.0)
	var max_reducible := maxi(0, base_max_hp - MIN_RADIATION_MAX_HP)
	var decrease := int(floor(clamped_rad * float(max_reducible) / 100.0))
	return maxi(MIN_RADIATION_MAX_HP, base_max_hp - decrease)


static func compute_player_rad_resist(player: PlayerController) -> float:
	var resist := 0.0
	if is_instance_valid(player) and player.equipment != null:
		for slot_k in ["head", "torso", "legs", "feet"]:
			var sl := player.equipment.get_slot(slot_k)
			if InventoryComp.is_slot_empty(sl):
				continue
			var iid := str(sl["item_id"])
			var idef := ConfigDB.get_item(iid)
			if idef.is_empty() and NEW_ITEMS_SNIPPET.has(iid):
				idef = NEW_ITEMS_SNIPPET[iid] as Dictionary
			var piece_res := float(idef.get("rad_resist", 0.0))
			if piece_res <= 0.0:
				if iid == "cbrn_suit":
					piece_res = 0.75
				elif iid.begins_with("cbrn_"):
					piece_res = 0.20
				elif iid == "rad_suit":
					piece_res = 0.55
				elif iid.begins_with("rad_suit_") or iid.begins_with("antirad_"):
					piece_res = 0.15
			resist += piece_res
	if antirad_buff_timer > 0.0:
		resist += antirad_buff_resist
	return clampf(resist, 0.0, 0.90)


static func get_player_base_max_hp() -> int:
	return 100 + (WorldState.perks.get_bonus_max_hp() if WorldState != null and WorldState.perks != null else 0)


func build_floor(p_floor: int, player: PlayerController, vfx: VfxPool, p_nav: NavGrid, spec_override: Dictionary = {}) -> Vector3:
	register_runtime_configs()
	floor_idx = clampi(p_floor, 0, 4)
	_player = player
	_vfx = vfx
	nav_grid = p_nav
	_exiting_to_map = false
	_door_groups.clear()
	spawned_turrets.clear()
	spawned_patrols.clear()
	spawned_regulars.clear()
	spawned_chests.clear()
	locked_room_doors.clear()
	active_hazards.clear()
	active_boss = null
	name = "BunkerBravoFloor_%d" % floor_idx

	if floor_idx <= 1:
		floor_elapsed_sec = 0.0
	else:
		floor_elapsed_sec = 0.0

	var sid := str(FLOOR_SCENES[floor_idx])
	_spec = _resolve_scene_spec(sid, spec_override)
	var assembled := _assemble_from_spec(_spec)

	var b: Dictionary = _spec.get("bounds", {"min_x": -30.0, "min_z": -30.0, "max_x": 30.0, "max_z": 30.0}) as Dictionary
	nav_grid.setup(
		Vector2(float(b.get("min_x", -30.0)) - 4.0, float(b.get("min_z", -30.0)) - 4.0),
		Vector2(float(b.get("max_x", 30.0)) + 4.0, float(b.get("max_z", 30.0)) + 4.0),
		0.5
	)

	if floor_idx == 0:
		var gnd := BunkerZone._make_wasteland_ground(64.0)
		gnd.position.y = float(_spec.get("ground_y", -0.05))
		add_child(gnd)

	for c_v in (_spec.get("colliders", []) as Array):
		if c_v is Dictionary:
			var cd := c_v as Dictionary
			var pa: Array = cd.get("pos", [0.0, 1.0, 0.0]) as Array
			var sa: Array = cd.get("size", [1.0, 2.0, 1.0]) as Array
			var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
			nav_grid.stamp_box(
				Vector3(float(pa[0]), float(pa[1]), float(pa[2])),
				Vector3(float(sa[0]), float(sa[1]), float(sa[2])),
				Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized(),
				true
			)

	var sp_a: Array = _spec.get("spawn", [0.0, 0.0, 0.0]) as Array
	spawn_pos = Vector3(float(sp_a[0]), 0.0, float(sp_a[2])) if sp_a.size() >= 3 else Vector3.ZERO
	if floor_idx == 2 and str(_spec.get("scene_id", "")) == "bravo_floor4":
		spawn_pos = Vector3(-15.5, 0.0, -14.0)
	_persist_enabled = spec_override.is_empty()

	_setup_doors(assembled.get("doors", []) as Array)
	_setup_elevators()
	_setup_terminals()
	_setup_hazards()
	_setup_chests()
	_setup_enemies()
	_setup_boss()

	if floor_idx >= 2:
		_apply_radiation_hp_cap()
		EventBus.toast_requested.emit("%s — Внимание: радиационный фон!" % str(FLOOR_TITLES[floor_idx]))
	else:
		_restore_base_max_hp_if_clear()

	return spawn_pos


func _resolve_scene_spec(sid: String, spec_override: Dictionary) -> Dictionary:
	if not spec_override.is_empty():
		return spec_override
	if AssetRegistry != null:
		var reg_spec := AssetRegistry.get_scene_spec(sid)
		if not reg_spec.is_empty():
			return reg_spec
	if _compiled_cache.is_empty():
		var dev_path := ProjectSettings.globalize_path("res://../scratch/bravo_scenes_compiled.json")
		if FileAccess.file_exists(dev_path):
			var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(dev_path))
			if parsed is Dictionary and (parsed as Dictionary).has("scenes"):
				_compiled_cache = (parsed as Dictionary)["scenes"] as Dictionary
	if _compiled_cache.has(sid):
		return _compiled_cache[sid] as Dictionary
	return _make_procedural_fallback_spec(sid)


func _make_procedural_fallback_spec(sid: String) -> Dictionary:
	return {
		"scene_id": sid,
		"floor_idx": floor_idx,
		"bounds": {"min_x": -22.0, "min_z": -22.0, "max_x": 22.0, "max_z": 22.0},
		"spawn": [0.0, 0.0, 0.0],
		"has_builtin_ground": false,
		"ground_y": -0.05,
		"render_items": [],
		"doors": [],
		"door_colliders": [],
		"rooms": {},
		"colliders": [],
		"lights": [],
		"elevators": [{"kind": "cargo", "name": "FallbackLift", "pos": [0.0, 0.0, -4.0], "target_pos": [0.0, 0.0, -2.0]}],
		"terminals": [],
		"chests": [],
		"enemy_spawns": [],
		"hazards": [],
		"boss_spawn": {},
	}


func _assemble_from_spec(spec: Dictionary) -> Dictionary:
	var static_root := Node3D.new()
	static_root.name = "StaticWorld"
	add_child(static_root)
	var mesh_cnt := 0
	for ri_v in (spec.get("render_items", []) as Array):
		if ri_v is Dictionary and SceneAssembler.build_render_item(ri_v as Dictionary, static_root, true) != null:
			mesh_cnt += 1

	var doors_root := Node3D.new()
	doors_root.name = "Doors"
	add_child(doors_root)
	var door_nodes: Array[Dictionary] = []
	var d_arr: Array = spec.get("doors", []) as Array
	for di in range(d_arr.size()):
		var dd: Dictionary = d_arr[di] as Dictionary
		var d_mi := SceneAssembler.build_render_item(dd, doors_root, true)
		if d_mi != null:
			d_mi.name = "BravoDoor_%d" % di
			door_nodes.append({"spec": dd, "node": d_mi})

	var col_body := StaticBody3D.new()
	col_body.name = "StaticColliders"
	col_body.collision_layer = 1
	col_body.collision_mask = 1
	add_child(col_body)
	for c_v in (spec.get("colliders", []) as Array):
		if not (c_v is Dictionary):
			continue
		var cd := c_v as Dictionary
		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		var sa: Array = cd.get("size", [1.0, 2.0, 1.0]) as Array
		bs.size = Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		cs.shape = bs
		var pa: Array = cd.get("pos", [0.0, 1.0, 0.0]) as Array
		var qa: Array = cd.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		cs.transform = Transform3D(Basis(q), Vector3(float(pa[0]), float(pa[1]), float(pa[2])))
		col_body.add_child(cs)

	var lights_root := Node3D.new()
	lights_root.name = "SceneLights"
	add_child(lights_root)
	var light_budget := 0
	for l_v in (spec.get("lights", []) as Array):
		if not (l_v is Dictionary) or light_budget >= 28:
			continue
		var ld := l_v as Dictionary
		if int(ld.get("type", 2)) == 2:
			var pl := OmniLight3D.new()
			var pa: Array = ld.get("pos", [0.0, 2.5, 0.0]) as Array
			var ca: Array = ld.get("color", [0.9, 0.95, 0.85]) as Array
			pl.position = Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
			pl.light_color = Color(float(ca[0]), float(ca[1]), float(ca[2]))
			pl.light_energy = clampf(float(ld.get("energy", 1.0)) * 0.85, 0.3, 2.2)
			pl.omni_range = clampf(float(ld.get("range", 8.0)), 4.0, 14.0)
			pl.shadow_enabled = false
			lights_root.add_child(pl)
			light_budget += 1

	return {"mesh_count": mesh_cnt, "doors": door_nodes}


func _setup_doors(assembled_doors: Array) -> void:
	for entry_v in assembled_doors:
		if not (entry_v is Dictionary):
			continue
		var entry := entry_v as Dictionary
		var ds: Dictionary = entry.get("spec", {}) as Dictionary
		var leaf := entry.get("node", null) as MeshInstance3D
		if leaf == null:
			continue
		var gid := str(ds.get("group_id", ""))
		if gid.is_empty():
			continue
		if not _door_groups.has(gid):
			var rp: Array = ds.get("root_pos", ds.get("pos", [0.0, 0.0, 0.0])) as Array
			_door_groups[gid] = {
				"group_id": gid,
				"kind": str(ds.get("door_kind", "normal")),
				"root_pos": Vector3(float(rp[0]), float(rp[1]), float(rp[2])),
				"leaves": [],
				"colliders": [],
				"col_specs": [],
				"open": false,
				"interact": null,
			}
		var g: Dictionary = _door_groups[gid] as Dictionary
		(g["leaves"] as Array).append({"node": leaf, "closed_pos": leaf.position})

	var door_body := StaticBody3D.new()
	door_body.name = "BravoDoorColliders"
	door_body.collision_layer = 2
	door_body.collision_mask = 0
	add_child(door_body)

	for dc_v in (_spec.get("door_colliders", []) as Array):
		if not (dc_v is Dictionary):
			continue
		var dc := dc_v as Dictionary
		var pa: Array = dc.get("pos", [0.0, 1.1, 0.0]) as Array
		var sa: Array = dc.get("size", [1.4, 2.2, 0.26]) as Array
		var qa: Array = dc.get("quat", [0.0, 0.0, 0.0, 1.0]) as Array
		var dpos := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		var dsz := Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		var dq := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()

		var cs := CollisionShape3D.new()
		var bs := BoxShape3D.new()
		bs.size = dsz
		cs.shape = bs
		cs.transform = Transform3D(Basis(dq), dpos)
		door_body.add_child(cs)

		var target_gid := str(dc.get("group_id", ""))
		if not target_gid.is_empty() and _door_groups.has(target_gid):
			var g: Dictionary = _door_groups[target_gid] as Dictionary
			(g["colliders"] as Array).append(cs)
			(g["col_specs"] as Array).append({"pos": dpos, "size": dsz, "quat": dq})
			if nav_grid != null:
				nav_grid.stamp_box(dpos, dsz, dq, true)

	var locks_unlocked := is_buff_active("opening_locks")
	for gid in _door_groups.keys():
		var g: Dictionary = _door_groups[gid] as Dictionary
		var kind := str(g["kind"])
		var rp := g["root_pos"] as Vector3
		var ic := InteractableComp.new()
		ic.interact_id = "bravo_door_%s" % str(gid)
		ic.interact_kind = "door"
		ic.display_name = "Запертый склад (терминал «Открытие замков»)" if (kind == "bravo_lock" and not locks_unlocked) else "Открыть дверь"
		ic.radius = 2.3
		ic.ring_radius = 0.85
		ic.position = Vector3(rp.x, 0.0, rp.z)
		ic.add_to_group("interactables")
		add_child(ic)
		g["interact"] = ic
		var gid_s := str(gid)
		ic.interacted.connect(func(actor: Node3D) -> void: try_open_door(gid_s, actor))
		if kind == "bravo_lock":
			locked_room_doors.append(gid_s)
			if locks_unlocked:
				_open_door_group(g, true)


func try_open_door(group_id: String, _actor: Node3D) -> bool:
	if not _door_groups.has(group_id):
		return false
	var g: Dictionary = _door_groups[group_id] as Dictionary
	if bool(g["open"]):
		return true
	if str(g["kind"]) == "bravo_lock" and not is_buff_active("opening_locks"):
		EventBus.toast_requested.emit("Дверь склада заблокирована! Активируйте терминал «Открытие замков» в лобби.")
		AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
		return false
	_open_door_group(g, false)
	AudioHub.play_sfx("sounds_hydraulic_door", -3.0)
	return true


func is_door_open(group_id: String) -> bool:
	return _door_groups.has(group_id) and bool((_door_groups[group_id] as Dictionary).get("open", false))


func _open_door_group(g: Dictionary, instant: bool) -> void:
	g["open"] = true
	var ic := g.get("interact", null) as InteractableComp
	if ic != null:
		ic.enabled = false
	for cs_v in (g["colliders"] as Array):
		(cs_v as CollisionShape3D).disabled = true
	if nav_grid != null:
		for cspec_v in (g["col_specs"] as Array):
			var cspec := cspec_v as Dictionary
			nav_grid.stamp_box(
				cspec["pos"] as Vector3,
				(cspec["size"] as Vector3) + Vector3(0.45, 0.0, 0.45),
				cspec["quat"] as Quaternion,
				false
			)
	for lv in (g["leaves"] as Array):
		var ld := lv as Dictionary
		var leaf := ld["node"] as MeshInstance3D
		if not is_instance_valid(leaf):
			continue
		var base_p := ld["closed_pos"] as Vector3
		var slide_dir := leaf.global_transform.basis.x.normalized() * 1.25
		if instant:
			leaf.position = base_p + slide_dir
		else:
			var tw := leaf.create_tween()
			tw.tween_property(leaf, "position", base_p + slide_dir, 0.38).set_trans(Tween.TRANS_SINE)


func _setup_elevators() -> void:
	for el_v in (_spec.get("elevators", []) as Array):
		if not (el_v is Dictionary):
			continue
		var el := el_v as Dictionary
		var kind := str(el.get("kind", "cargo"))
		var tp: Array = el.get("target_pos", el.get("pos", [0.0, 0.0, 0.0])) as Array
		var pos := Vector3(float(tp[0]), 0.0, float(tp[2]))
		if floor_idx == 2 and str(_spec.get("scene_id", "")) == "bravo_floor4":
			pos = Vector3(-18.8, 0.0, -12.0)

		var ic := InteractableComp.new()
		ic.interact_id = "bravo_elev_%d_%s" % [floor_idx, kind]
		ic.interact_kind = "elevator"
		if floor_idx == 0:
			ic.display_name = "Спуститься в Бункер «Браво» (Лобби)"
		elif floor_idx == 1 and kind == "entrance":
			ic.display_name = "Подняться на поверхность «Браво»"
		else:
			ic.display_name = "Лифт Бункера «Браво» (Этажи 2–4)"
		ic.radius = 2.8
		ic.ring_radius = 0.72 if floor_idx >= 2 else 1.15
		ic.position = pos
		ic.add_to_group("interactables")
		add_child(ic)
		ic.interacted.connect(func(_actor: Node3D) -> void:
			if floor_idx == 0 and not bravo_generator_installed:
				AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -3.0)
				EventBus.toast_requested.emit("Сначала установите Электрогенератор на терминале «Браво»!")
				return
			AudioHub.play_sfx("sounds_bunker_bravo_elevator", -2.0)
			if floor_idx == 0:
				request_floor_change.emit(1)
			elif floor_idx == 1 and kind == "entrance":
				request_floor_change.emit(0)
			else:
				request_open_lift.emit(floor_idx)
		)


func _setup_terminals() -> void:
	for tm_v in (_spec.get("terminals", []) as Array):
		if not (tm_v is Dictionary):
			continue
		var tm := tm_v as Dictionary
		var pa: Array = tm.get("pos", [0.0, 0.0, 0.0]) as Array
		var tpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var kind := str(tm.get("kind", "bravo_console"))
		var buff_id := str(tm.get("buff_id", ""))

		var ic := InteractableComp.new()
		ic.interact_id = str(tm.get("id", "bravo_term"))
		ic.interact_kind = "terminal"
		ic.display_name = str(tm.get("name", "Терминал Бункера «Браво»"))
		ic.radius = 2.6
		ic.ring_radius = 0.95
		ic.position = tpos
		ic.add_to_group("interactables")
		add_child(ic)
		ic.interacted.connect(func(actor: Node3D) -> void:
			if kind == "generator":
				if bravo_generator_installed:
					EventBus.toast_requested.emit("Генератор «Браво» уже запущен — лифт активен.")
					return
				var consumed := false
				if actor is PlayerController:
					var pc := actor as PlayerController
					var db := pc.get_node_or_null("DragBoxCarrier") as DragBoxCarrier
					if db != null and db.get_carried_cargo() == "generator":
						db.consume_carried_cargo()
						consumed = true
					elif pc.inventory.count_item("generator") > 0:
						pc.inventory.remove_item("generator", 1)
						consumed = true
				if not consumed:
					AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -3.0)
					EventBus.toast_requested.emit("Нужен Электрогенератор (в руках или в инвентаре) для запуска Бункера «Браво»!")
					return
				bravo_generator_installed = true
				AudioHub.play_sfx("sounds_bravo_generator", -2.0)
				EventBus.toast_requested.emit("Генератор «Браво» запущен! Доступ к лифту открыт.")
			elif kind == "access_card":
				if not bravo_generator_installed and actor is PlayerController:
					var pc2 := actor as PlayerController
					if pc2.inventory.count_item("bunker_bravo_card") > 0:
						pc2.inventory.remove_item("bunker_bravo_card", 1)
						bravo_generator_installed = true
						AudioHub.play_sfx("sounds_bravo_tumbler_switch", -3.0)
						EventBus.toast_requested.emit("Карта доступа «Браво» принята! Лифт разблокирован.")
						return
					AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -3.0)
					EventBus.toast_requested.emit("Требуется карта доступа «Браво» или запущенный генератор.")
					return
				AudioHub.play_sfx("sounds_bravo_tumbler_switch", -3.0)
				EventBus.toast_requested.emit("Терминал «Браво» активен! Спускайтесь на лифте в лобби.")
			elif kind == "bravo_buff" and not buff_id.is_empty():
				if not is_terminal_repaired(buff_id) and actor is PlayerController:
					repair_terminal(buff_id, (actor as PlayerController).inventory, false)
				else:
					toggle_terminal_buff(buff_id)
					terminal_state_changed.emit(active_terminal_buffs.duplicate(), repaired_terminals.duplicate())
				request_open_terminal.emit(floor_idx)
			else:
				request_open_terminal.emit(floor_idx)
		)


func _setup_hazards() -> void:
	for hz_v in (_spec.get("hazards", []) as Array):
		if not (hz_v is Dictionary):
			continue
		var hz := hz_v as Dictionary
		var cleared_by := str(hz.get("cleared_by", ""))
		var disabled_by_buff := (not cleared_by.is_empty()) and is_buff_active(cleared_by)
		if disabled_by_buff:
			continue
		var pa: Array = hz.get("pos", [0.0, 0.0, 0.0]) as Array
		var hpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var rad := float(hz.get("radius", 3.0))
		var kind := str(hz.get("kind", "rad_puddle"))

		var vis := MeshInstance3D.new()
		var pm := PlaneMesh.new()
		pm.size = Vector2(rad * 2.0, rad * 2.0)
		vis.mesh = pm
		var sh := Shader.new()
		sh.code = """shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
uniform vec4 tint : source_color = vec4(0.38, 0.78, 0.22, 0.32);
void fragment() {
	float d = length(UV - vec2(0.5));
	float fade = smoothstep(0.49, 0.10, d);
	ALBEDO = tint.rgb;
	ALPHA = fade * fade * tint.a;
}"""
		var smat := ShaderMaterial.new()
		smat.shader = sh
		match kind:
			"vent_spores":
				smat.set_shader_parameter("tint", Color(0.32, 0.72, 0.22, 0.34))
			"rad_water":
				smat.set_shader_parameter("tint", Color(0.18, 0.64, 0.72, 0.38))
			_:
				smat.set_shader_parameter("tint", Color(0.50, 0.82, 0.18, 0.38))
		vis.material_override = smat
		vis.position = hpos + Vector3(0.0, 0.04, 0.0)
		add_child(vis)

		active_hazards.append({
			"id": str(hz.get("id", "")),
			"kind": kind,
			"pos": hpos,
			"radius": rad,
			"cleared_by": cleared_by,
			"node": vis,
		})


func _setup_chests() -> void:
	var locks_open := is_buff_active("opening_locks")
	for ch_v in (_spec.get("chests", []) as Array):
		if not (ch_v is Dictionary):
			continue
		var cd := ch_v as Dictionary
		var locked_by := str(cd.get("locked_by", ""))
		var is_locked := (not locked_by.is_empty()) and not locks_open
		var pa: Array = cd.get("pos", [0.0, 0.0, 0.0]) as Array
		var cpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var tbl := str(cd.get("loot_table", "bravo_floor2_elite"))
		if not ConfigDB.loot_tables.has(tbl):
			tbl = "red_crate"
		var lc := LootContainer.new()
		lc.setup(
			str(cd.get("id", "bravo_chest")),
			str(cd.get("name", "Сейф «Браво»")),
			str(cd.get("prefab", "crate")),
			tbl,
			floor_idx if _persist_enabled else -1,
			1.0,
			0.9,
			"bunker_bravo" if _persist_enabled else ""
		)
		lc.position = cpos
		add_child(lc)
		if is_locked and lc._interact != null:
			lc._interact.enabled = false
		spawned_chests.append(lc)


func _setup_enemies() -> void:
	var turrets_off := is_buff_active("turret_deactivation")
	var patrol_off := is_buff_active("patrol_cancel")
	var spawns: Array = _spec.get("enemy_spawns", []) as Array
	for ei in range(spawns.size()):
		if not (spawns[ei] is Dictionary):
			continue
		var ed := spawns[ei] as Dictionary
		var etype := str(ed.get("type", "roaming_zombie"))
		var is_turret := bool(ed.get("is_turret", false)) or etype in ["bunker_turret", "bunker_heavy_turret"]
		var is_patrol := bool(ed.get("is_patrol", false))
		if is_turret and turrets_off:
			continue
		if is_patrol and patrol_off:
			continue
		if not ConfigDB.enemies.has(etype):
			etype = "toxic_abomination" if is_patrol else "fast_biter"
		var euid := "bravo_f%d_e%d" % [floor_idx, ei]
		if _persist_enabled and WorldState.is_zone_enemy_killed("bunker_bravo", floor_idx, euid):
			continue
		var pa: Array = ed.get("pos", [0.0, 0.0, 0.0]) as Array
		var epos := Vector3(float(pa[0]), 0.0, float(pa[2]))
		var en := EnemyController.new()
		en.persist_zone = "bunker_bravo" if _persist_enabled else ""
		en.setup(etype, euid, floor_idx if _persist_enabled else -1, _player, nav_grid, _vfx, false)
		en.position = epos
		en.rotation_degrees.y = float(ed.get("yaw", 0.0))
		add_child(en)
		if is_turret:
			spawned_turrets.append(en)
		elif is_patrol:
			spawned_patrols.append(en)
		else:
			spawned_regulars.append(en)


func _setup_boss() -> void:
	var bs: Dictionary = _spec.get("boss_spawn", {}) as Dictionary
	if bs.is_empty():
		return
	var floor_boss_map := {2: "liquidator", 3: "dr_dread", 4: "cocoon"}
	var btype := str(floor_boss_map.get(floor_idx, str(bs.get("type", ""))))
	if btype.is_empty():
		return
	var pa: Array = bs.get("pos", [0.0, 0.0, 0.0]) as Array
	var bpos := Vector3(float(pa[0]), 0.0, float(pa[2]))
	var boss := BravoBossController.new()
	var bdef: Dictionary = NEW_ENEMIES_SNIPPET.get(btype, {}) as Dictionary
	boss.setup_boss(btype, "bravo_boss_%s" % btype, floor_idx, _player, nav_grid, _vfx, self, bdef)
	boss.position = bpos
	boss.rotation_degrees.y = float(bs.get("yaw", 0.0))
	add_child(boss)
	active_boss = boss


func add_radiation(delta_rad: float) -> void:
	var resist := compute_player_rad_resist(_player)
	var eff := delta_rad * (1.0 - resist)
	radiation_level = clampf(radiation_level + eff, 0.0, 100.0)
	_apply_radiation_hp_cap()


func use_antirad_item(player: PlayerController, item_id: String = "antirad_pills", consume_inventory: bool = true) -> bool:
	register_runtime_configs()
	var resolved_id := "antirad_pills" if item_id == "antirad" else item_id
	var idef := ConfigDB.get_item(resolved_id)
	if idef.is_empty() and NEW_ITEMS_SNIPPET.has(resolved_id):
		idef = NEW_ITEMS_SNIPPET[resolved_id] as Dictionary
	var cure := float(idef.get("rad_cure", 0.0))
	if cure <= 0.0:
		return false
	if consume_inventory and is_instance_valid(player) and player.inventory != null:
		if player.inventory.count_item(resolved_id) <= 0:
			EventBus.toast_requested.emit("Нет антирадиационного препарата в инвентаре!")
			return false
		player.inventory.remove_item(resolved_id, 1)

	# Exact LimitedResourceBoostDecreaseReward (RVA 0x46F97B4): reduces DecreaseAmount & restores Max HP cap
	radiation_level = maxf(0.0, radiation_level - cure)
	antirad_buff_resist = maxf(antirad_buff_resist, float(idef.get("rad_buff_resist", 0.35)))
	antirad_buff_timer = maxf(antirad_buff_timer, float(idef.get("rad_buff_sec", 30.0)))
	_apply_radiation_hp_cap()

	var heal_amt := int(idef.get("heal_amount", 15))
	if is_instance_valid(player) and player.health != null and heal_amt > 0:
		player.health.heal(heal_amt)
	AudioHub.play_sfx("sounds_other_medicine", -3.0)
	EventBus.toast_requested.emit("Применён «%s»: радиация %.0f%%, макс. HP %d." % [
		str(idef.get("name", resolved_id)),
		radiation_level,
		compute_effective_max_hp(get_player_base_max_hp(), radiation_level),
	])
	return true


func tick_radiation(delta: float) -> void:
	if antirad_buff_timer > 0.0:
		antirad_buff_timer = maxf(0.0, antirad_buff_timer - delta)
		if antirad_buff_timer <= 0.0:
			antirad_buff_resist = 0.0

	if not is_instance_valid(_player) or _player.state == PlayerController.State.DEAD or _player.health == null:
		return

	if floor_idx < 2:
		_last_rad_rate = 0.0
		if radiation_level > 0.0:
			radiation_level = maxf(0.0, radiation_level - delta * 4.0)
			_apply_radiation_hp_cap()
		return

	floor_elapsed_sec += delta
	var base_rate := float(FLOOR_RAD_RATES.get(floor_idx, 1.65))
	var time_ramp := 1.0 + minf(1.5, floor_elapsed_sec / 120.0)
	var raw_rate := base_rate * time_ramp
	if is_buff_active("ventilation_clearance"):
		raw_rate *= 0.80

	var in_water := false
	for hz in active_hazards:
		var hpos := hz["pos"] as Vector3
		var d := Vector2(_player.global_position.x - hpos.x, _player.global_position.z - hpos.z).length()
		if d <= float(hz["radius"]):
			var kind := str(hz["kind"])
			if kind == "rad_water":
				raw_rate += 3.5
				in_water = true
			elif kind == "rad_puddle":
				raw_rate += 4.0
			elif kind == "vent_spores":
				raw_rate += 2.5

	var resist := compute_player_rad_resist(_player)
	var eff_rate := raw_rate * (1.0 - resist)
	_last_rad_rate = eff_rate
	radiation_level = clampf(radiation_level + eff_rate * delta, 0.0, 100.0)
	_apply_radiation_hp_cap()

	if in_water:
		_hazard_tick_accum += delta
		if _hazard_tick_accum >= 1.2:
			_hazard_tick_accum = 0.0
			_player.receive_enemy_hit(4, true, null)


func _apply_radiation_hp_cap() -> void:
	if not is_instance_valid(_player) or _player.health == null:
		return
	var base_max := get_player_base_max_hp()
	var eff_max := compute_effective_max_hp(base_max, radiation_level)
	# Exact RadiationDamageReward::OnAward (RVA 0x470917C):
	# reduce effective Max HP and StraightHit(HitSource.Radiation) if current HP exceeds new cap.
	var changed := (_player.health.max_hp != eff_max)
	_player.health.max_hp_cap = eff_max if radiation_level > 0.01 else -1
	_player.health.max_hp = eff_max
	if _player.health.hp > eff_max:
		_player.health.hp = eff_max
		changed = true
	if changed:
		_player.health.hp_changed.emit(_player.health.hp, _player.health.max_hp)
	radiation_changed.emit(radiation_level, eff_max, base_max, _last_rad_rate)


func _restore_base_max_hp_if_clear() -> void:
	if not is_instance_valid(_player) or _player.health == null:
		return
	var base_max := get_player_base_max_hp()
	var eff_max := compute_effective_max_hp(base_max, radiation_level)
	_player.health.max_hp_cap = eff_max if radiation_level > 0.01 else -1
	if _player.health.max_hp != eff_max:
		_player.health.max_hp = eff_max
		_player.health.hp_changed.emit(_player.health.hp, _player.health.max_hp)
	radiation_changed.emit(radiation_level, eff_max, base_max, 0.0)


func get_radiation_snapshot() -> Dictionary:
	var base_max := get_player_base_max_hp()
	var eff_max := compute_effective_max_hp(base_max, radiation_level)
	return {
		"floor_idx": floor_idx,
		"radiation_level": radiation_level,
		"effective_max_hp": eff_max,
		"base_max_hp": base_max,
		"rad_rate": _last_rad_rate,
		"rad_resist": compute_player_rad_resist(_player),
		"antirad_buff_timer": antirad_buff_timer,
	}


func get_active_hazard_count(kind_filter: String = "") -> int:
	if kind_filter.is_empty():
		return active_hazards.size()
	var cnt := 0
	for hz in active_hazards:
		if str(hz.get("kind", "")) == kind_filter:
			cnt += 1
	return cnt


func _physics_process(delta: float) -> void:
	tick_radiation(delta)
	_rad_emit_accum += delta
	if _rad_emit_accum >= 0.5:
		_rad_emit_accum = 0.0
		var base_max := get_player_base_max_hp()
		var eff_max := compute_effective_max_hp(base_max, radiation_level)
		radiation_changed.emit(radiation_level, eff_max, base_max, _last_rad_rate)

	if floor_idx == 0 and not _exiting_to_map and is_instance_valid(_player) and _player.state != PlayerController.State.DEAD:
		var p := _player.global_position
		if absf(p.x) >= EXIT_BORDER_M or absf(p.z) >= EXIT_BORDER_M:
			_exiting_to_map = true
			request_exit_to_map.emit()
