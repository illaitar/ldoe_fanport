class_name BaseFurnitureSystem
extends Node3D

signal furniture_changed()
signal chest_opened(fid: String, proxy: Node3D)
signal workbench_requested(bench_kind: String, fid: String)
signal recycler_requested(fid: String)
signal acid_bath_requested(fid: String)
signal gunsmith_requested(fid: String)
signal radio_requested(fid: String)
signal shower_requested(fid: String, actor: Node3D)
signal spike_trap_triggered(fid: String, enemy: Node3D, damage: int, destroyed: bool)

const GRID_SIZE: float = 2.0
const GRID_MIN: int = -6
const GRID_MAX: int = 6

const RECYCLER_MAX_LEVEL: int = 50
const RECYCLER_MAX_OUTPUT_SLOTS: int = 6
const ACID_BATH_REQUIRED_ACID: int = 1
const ACID_BATH_REQUIRED_FILTER: int = 1
const ACID_BATH_CLEAN_DURATION: float = 60.0
const SPIKE_TRAP_MAX_DURABILITY: int = 100
const SPIKE_TRAP_DAMAGE: int = 25
const SPIKE_TRAP_WEAR_PER_HIT: int = 10
const SPIKE_TRAP_RADIUS: float = 1.35
const SPIKE_TRAP_COOLDOWN: float = 1.0

const KIND_ALIASES := {
	"wood_bench": "wood_workbench",
	"furnace": "smeltery",
	"radio": "radio_station",
}

const CHEST_TIERS := {
	1: {"kind": "small_box", "capacity": 15, "i2": "inventory_stack_view_furniture_chest_4_name", "fallback": "Маленький ящик", "sprite": "furniture_chest_4"},
	2: {"kind": "chest", "capacity": 25, "i2": "inventory_stack_view_furniture_chest_8_name", "fallback": "Сундук", "sprite": "furniture_chest_8"},
	3: {"kind": "trunk", "capacity": 45, "i2": "inventory_stack_view_furniture_chest_16_name", "fallback": "Хранилище", "sprite": "furniture_chest_16"},
	4: {"kind": "rack", "capacity": 75, "i2": "", "fallback": "Стеллаж", "sprite": "furniture_double_storage"},
}

const CHEST_UPGRADE_COSTS := {
	1: [{"item_id": "pine_plank", "count": 10}, {"item_id": "nails", "count": 5}, {"item_id": "iron_bar", "count": 5}],
	2: [{"item_id": "pine_plank", "count": 15}, {"item_id": "bolts", "count": 10}, {"item_id": "iron_plate", "count": 10}],
	3: [{"item_id": "oak_plank", "count": 15}, {"item_id": "iron_plate", "count": 15}, {"item_id": "steel_plate", "count": 10}],
}

const FURNITURE_CATALOG := {
	"small_box": {
		"i2": "inventory_stack_view_furniture_chest_4_name",
		"fallback": "Маленький ящик",
		"item_id": "small_box",
		"sprite": "furniture_chest_4",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 1,
		"role": "chest",
		"chest_tier": 1,
		"prefab": "crate",
		"meshes": ["Chest_Small", "Chest_small_top"],
		"mat": "Chest_Small_Builder",
	},
	"chest": {
		"i2": "inventory_stack_view_furniture_chest_8_name",
		"fallback": "Сундук",
		"item_id": "chest",
		"sprite": "furniture_chest_8",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 2,
		"role": "chest",
		"chest_tier": 2,
		"prefab": "",
		"meshes": ["Chest_Medium", "Chest_Medium_top"],
		"mat": "Chest_8_Builder",
	},
	"trunk": {
		"i2": "inventory_stack_view_furniture_chest_16_name",
		"fallback": "Хранилище",
		"item_id": "trunk",
		"sprite": "furniture_chest_16",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 3,
		"role": "chest",
		"chest_tier": 3,
		"prefab": "",
		"meshes": ["Chest_Large", "Chest_Large_top"],
		"mat": "Chest_Large_Builder",
	},
	"rack": {
		"i2": "",
		"fallback": "Стеллаж",
		"item_id": "rack",
		"sprite": "furniture_double_storage",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 3,
		"role": "chest",
		"chest_tier": 4,
		"prefab": "",
		"meshes": ["Chest_Storage"],
		"mat": "Chest_Large_Builder",
	},
	"wood_workbench": {
		"i2": "inventory_stack_view_workbench_sawmill_name",
		"fallback": "Столярный станок",
		"item_id": "wood_bench",
		"sprite": "workbench_sawmill",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 1,
		"role": "workbench",
		"prefab": "wood_workbench",
		"meshes": ["Wood_Workbench"],
		"mat": "Sawmill_Builder",
	},
	"smeltery": {
		"i2": "inventory_stack_view_workbench_smeltery_name",
		"fallback": "Плавильня",
		"item_id": "furnace",
		"sprite": "workbench_smeltery",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 1,
		"role": "workbench",
		"prefab": "smeltery",
		"meshes": ["Smeltery"],
		"mat": "Smeltery_Builder",
	},
	"sewing_table": {
		"i2": "inventory_stack_view_workbench_sewingmachine_name",
		"fallback": "Швейный стол",
		"item_id": "sewing_table",
		"sprite": "workbench_sewingmachine",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 2,
		"role": "workbench",
		"prefab": "sewing_table",
		"meshes": ["Sewing_Workbench"],
		"mat": "Sewing_Builder",
	},
	"radio_station": {
		"i2": "inventory_stack_view_buildingsite_radiotable_name",
		"fallback": "CB-Радио",
		"item_id": "radio",
		"sprite": "buildingsite_radiotable",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 1,
		"role": "radio",
		"prefab": "radio_station",
		"meshes": ["Radio_01"],
		"mat": "Radio_Builder",
	},
	"recycler": {
		"i2": "inventory_stack_view_workbench_recycling_name",
		"fallback": "Станок для переработки",
		"item_id": "recycler",
		"sprite": "workbench_recycling",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 2,
		"role": "recycler",
		"prefab": "",
		"meshes": ["Recycle_Workbench"],
		"mat": "Recycle_Builder",
	},
	"gunsmith_bench": {
		"i2": "inventory_stack_view_workbench_gunsmith_name",
		"fallback": "Стол оружейника",
		"item_id": "gunsmith_bench",
		"sprite": "workbench_gunsmith",
		"requires_floor": true,
		"min_floor": 1,
		"apk_min_floor": 2,
		"role": "gunsmith",
		"prefab": "",
		"meshes": ["workbench_weapon_1"],
		"mat": "Wood_Builder",
	},
	"campfire": {
		"i2": "inventory_stack_view_workbench_bonfire_name",
		"fallback": "Костёр",
		"item_id": "campfire",
		"sprite": "workbench_bonfire",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "workbench",
		"prefab": "campfire",
		"meshes": ["Firepit"],
		"mat": "Bonfire_Firepit",
	},
	"rain_catcher": {
		"i2": "inventory_stack_view_new_base_barrel_water_name",
		"fallback": "Водосборник",
		"item_id": "rain_catcher",
		"sprite": "new_base_barrel_water",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "workbench",
		"prefab": "rain_catcher",
		"meshes": ["Water Collector"],
		"mat": "",
	},
	"garden_bed": {
		"i2": "inventory_stack_view_workbench_gardenbed_name",
		"fallback": "Грядка",
		"item_id": "garden_bed",
		"sprite": "workbench_gardenbed",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "workbench",
		"prefab": "garden_bed",
		"meshes": ["Crop_Field"],
		"mat": "Garden_Builder",
	},
	"shower": {
		"i2": "inventory_stack_view_furniture_shower_name",
		"fallback": "Душ",
		"item_id": "shower",
		"sprite": "shower",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "shower",
		"prefab": "",
		"meshes": ["Furniture_Shower"],
		"mat": "Shower_Builder",
	},
	"acid_bath": {
		"i2": "inventory_stack_view_buildingsite_acid_bath_name",
		"fallback": "Кислотная ванна",
		"item_id": "acid_bath",
		"sprite": "workbench_bath",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "acid_bath",
		"prefab": "",
		"meshes": ["Decor_bath2"],
		"mat": "AcidBath_Builder",
	},
	"spike_trap": {
		"i2": "inventory_stack_view_furniture_spikes_name",
		"fallback": "Колья",
		"item_id": "spike_trap",
		"sprite": "furniture_spikes",
		"requires_floor": false,
		"min_floor": 0,
		"apk_min_floor": 0,
		"role": "trap",
		"prefab": "",
		"meshes": ["Spike_Trap"],
		"mat": "Spikes_Builder",
	},
}

const RECYCLER_CATEGORIES := {
	"electronics": {"i2": "ui_recycle_workbench_electronics_category_caption", "fallback": "Электроника", "icon": "Icon_RecycleElectronics"},
	"firearms": {"i2": "ui_recycle_workbench_firearms_category_caption", "fallback": "Огнестрельное оружие", "icon": "Icon_RecycleGuns"},
	"clothing": {"i2": "ui_recycle_workbench_clothing_category_caption", "fallback": "Одежда", "icon": "Icon_RecycleClothes"},
	"mechanics": {"i2": "ui_recycle_workbench_mechanics_category_caption", "fallback": "Механика", "icon": "Icon_RecycleMechanics"},
	"other": {"i2": "ui_recycle_workbench_other_category_caption", "fallback": "Прочее", "icon": "Icon_RecycleMisc"},
}

const RECYCLER_RECIPES := {
	"transistor": {
		"category": "electronics", "dur": 30.0, "xp": 65,
		"outputs": [
			{"item_id": "scrap_metal", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "bolts", "min": 1, "max": 2, "base": 0.45, "max_ch": 0.90},
			{"item_id": "copper_bar", "min": 1, "max": 1, "base": 0.12, "max_ch": 0.55},
		],
	},
	"floppy_disk": {
		"category": "electronics", "dur": 40.0, "xp": 110,
		"outputs": [
			{"item_id": "bolts", "min": 1, "max": 2, "base": 0.70, "max_ch": 1.0},
			{"item_id": "copper_bar", "min": 1, "max": 2, "base": 0.30, "max_ch": 0.80},
			{"item_id": "aluminium_bar", "min": 1, "max": 1, "base": 0.25, "max_ch": 0.75},
		],
	},
	"gas_mask": {
		"category": "electronics", "dur": 40.0, "xp": 95,
		"outputs": [
			{"item_id": "rubber_parts", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "air_filter", "min": 1, "max": 1, "base": 0.20, "max_ch": 0.65},
			{"item_id": "copper_bar", "min": 1, "max": 1, "base": 0.15, "max_ch": 0.50},
		],
	},
	"glock": {
		"category": "firearms", "dur": 45.0, "xp": 140,
		"outputs": [
			{"item_id": "spring", "min": 1, "max": 2, "base": 0.45, "max_ch": 0.95},
			{"item_id": "factory_parts", "min": 1, "max": 1, "base": 0.20, "max_ch": 0.72},
			{"item_id": "carbon_fiber", "min": 1, "max": 1, "base": 0.12, "max_ch": 0.55},
		],
	},
	"m16": {
		"category": "firearms", "dur": 50.0, "xp": 160,
		"outputs": [
			{"item_id": "spring", "min": 1, "max": 3, "base": 0.50, "max_ch": 1.0},
			{"item_id": "factory_parts", "min": 1, "max": 2, "base": 0.25, "max_ch": 0.80},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.15, "max_ch": 0.60},
		],
	},
	"ak47": {
		"category": "firearms", "dur": 50.0, "xp": 180,
		"outputs": [
			{"item_id": "spring", "min": 1, "max": 3, "base": 0.55, "max_ch": 1.0},
			{"item_id": "factory_parts", "min": 1, "max": 2, "base": 0.30, "max_ch": 0.85},
			{"item_id": "carbon_fiber", "min": 1, "max": 2, "base": 0.20, "max_ch": 0.70},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.18, "max_ch": 0.65},
		],
	},
	"shotgun": {
		"category": "firearms", "dur": 50.0, "xp": 170,
		"outputs": [
			{"item_id": "spring", "min": 1, "max": 2, "base": 0.50, "max_ch": 1.0},
			{"item_id": "factory_parts", "min": 1, "max": 2, "base": 0.28, "max_ch": 0.82},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.18, "max_ch": 0.65},
		],
	},
	"bearings": {
		"category": "mechanics", "dur": 30.0, "xp": 70,
		"outputs": [
			{"item_id": "scrap_metal", "min": 1, "max": 2, "base": 0.70, "max_ch": 1.0},
			{"item_id": "bolts", "min": 1, "max": 2, "base": 0.55, "max_ch": 0.95},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.12, "max_ch": 0.45},
		],
	},
	"engine_parts": {
		"category": "mechanics", "dur": 45.0, "xp": 135,
		"outputs": [
			{"item_id": "bolts", "min": 2, "max": 4, "base": 0.80, "max_ch": 1.0},
			{"item_id": "aluminium_bar", "min": 1, "max": 2, "base": 0.35, "max_ch": 0.85},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.20, "max_ch": 0.68},
		],
	},
	"chopper_wheel": {
		"category": "mechanics", "dur": 45.0, "xp": 150,
		"outputs": [
			{"item_id": "rubber_parts", "min": 2, "max": 3, "base": 0.75, "max_ch": 1.0},
			{"item_id": "bolts", "min": 2, "max": 3, "base": 0.65, "max_ch": 1.0},
			{"item_id": "steel_bar", "min": 1, "max": 2, "base": 0.25, "max_ch": 0.75},
		],
	},
	"chopper_fork": {
		"category": "mechanics", "dur": 45.0, "xp": 150,
		"outputs": [
			{"item_id": "bolts", "min": 2, "max": 3, "base": 0.75, "max_ch": 1.0},
			{"item_id": "spring", "min": 1, "max": 2, "base": 0.45, "max_ch": 0.90},
			{"item_id": "steel_bar", "min": 1, "max": 2, "base": 0.25, "max_ch": 0.75},
		],
	},
	"chopper_gastank": {
		"category": "mechanics", "dur": 45.0, "xp": 160,
		"outputs": [
			{"item_id": "iron_plate", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "copper_bar", "min": 1, "max": 2, "base": 0.35, "max_ch": 0.85},
			{"item_id": "steel_bar", "min": 1, "max": 2, "base": 0.30, "max_ch": 0.80},
		],
	},
	"rubber_parts": {
		"category": "mechanics", "dur": 25.0, "xp": 55,
		"outputs": [
			{"item_id": "scrap_metal", "min": 1, "max": 2, "base": 0.60, "max_ch": 0.95},
			{"item_id": "bolts", "min": 1, "max": 1, "base": 0.40, "max_ch": 0.85},
		],
	},
	"empty_bottle": {
		"category": "other", "dur": 15.0, "xp": 45,
		"outputs": [
			{"item_id": "scrap_metal", "min": 1, "max": 1, "base": 0.55, "max_ch": 0.95},
			{"item_id": "bolts", "min": 1, "max": 1, "base": 0.25, "max_ch": 0.65},
		],
	},
	"crowbar": {
		"category": "other", "dur": 25.0, "xp": 80,
		"outputs": [
			{"item_id": "scrap_metal", "min": 2, "max": 3, "base": 0.75, "max_ch": 1.0},
			{"item_id": "iron_bar", "min": 1, "max": 2, "base": 0.40, "max_ch": 0.85},
			{"item_id": "bolts", "min": 1, "max": 2, "base": 0.35, "max_ch": 0.80},
		],
	},
	"machete": {
		"category": "other", "dur": 30.0, "xp": 95,
		"outputs": [
			{"item_id": "iron_bar", "min": 1, "max": 3, "base": 0.65, "max_ch": 1.0},
			{"item_id": "leather", "min": 1, "max": 2, "base": 0.50, "max_ch": 0.90},
			{"item_id": "steel_bar", "min": 1, "max": 1, "base": 0.15, "max_ch": 0.50},
		],
	},
	"katana": {
		"category": "other", "dur": 35.0, "xp": 120,
		"outputs": [
			{"item_id": "iron_bar", "min": 2, "max": 3, "base": 0.75, "max_ch": 1.0},
			{"item_id": "steel_bar", "min": 1, "max": 2, "base": 0.30, "max_ch": 0.78},
		],
	},
	"baseball_bat": {
		"category": "other", "dur": 20.0, "xp": 65,
		"outputs": [
			{"item_id": "pine_plank", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "leather", "min": 1, "max": 1, "base": 0.35, "max_ch": 0.75},
		],
	},
	"spear": {
		"category": "other", "dur": 15.0, "xp": 45,
		"outputs": [
			{"item_id": "wood_log", "min": 1, "max": 2, "base": 0.70, "max_ch": 1.0},
		],
	},
	"hatchet": {
		"category": "other", "dur": 20.0, "xp": 55,
		"outputs": [
			{"item_id": "wood_log", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "stone", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
		],
	},
	"pickaxe": {
		"category": "other", "dur": 20.0, "xp": 55,
		"outputs": [
			{"item_id": "wood_log", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
			{"item_id": "stone", "min": 1, "max": 2, "base": 0.65, "max_ch": 1.0},
		],
	},
	"iron_hatchet": {
		"category": "other", "dur": 25.0, "xp": 80,
		"outputs": [
			{"item_id": "iron_bar", "min": 1, "max": 2, "base": 0.55, "max_ch": 0.95},
			{"item_id": "nails", "min": 1, "max": 2, "base": 0.50, "max_ch": 0.90},
		],
	},
	"iron_pickaxe": {
		"category": "other", "dur": 25.0, "xp": 80,
		"outputs": [
			{"item_id": "iron_bar", "min": 1, "max": 2, "base": 0.55, "max_ch": 0.95},
			{"item_id": "nails", "min": 1, "max": 2, "base": 0.50, "max_ch": 0.90},
		],
	},
}

const ACID_BATH_ELITE_LOOT := [
	{"item_id": "ak47", "min": 1, "max": 1, "chance": 0.85},
	{"item_id": "shotgun", "min": 1, "max": 1, "chance": 0.70},
	{"item_id": "c4_explosive", "min": 1, "max": 2, "chance": 0.75},
	{"item_id": "steel_plate", "min": 2, "max": 4, "chance": 0.90},
	{"item_id": "copper_bar", "min": 2, "max": 4, "chance": 0.85},
	{"item_id": "factory_parts", "min": 2, "max": 4, "chance": 0.90},
	{"item_id": "spring", "min": 3, "max": 6, "chance": 0.95},
	{"item_id": "carbon_fiber", "min": 2, "max": 3, "chance": 0.80},
	{"item_id": "medkit", "min": 3, "max": 5, "chance": 0.90},
	{"item_id": "engine_parts", "min": 2, "max": 3, "chance": 0.75},
]

const NEW_ITEMS_SNIPPET := {
	"bolts": {
		"id": "bolts",
		"name": "Болты",
		"description": "Стальные болты для улучшения сундуков, верстаков и модификаций оружия.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "screws",
	},
	"iron_plate": {
		"id": "iron_plate",
		"name": "Железная пластина",
		"description": "Прочная листовая сталь для строительства и улучшения хранилищ.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_iron_plate",
	},
	"copper_bar": {
		"id": "copper_bar",
		"name": "Медный слиток",
		"description": "Выплавленный или добытый при переработке медный слиток для стали и электроники.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_copper_bar",
	},
	"factory_parts": {
		"id": "factory_parts",
		"name": "Заводские детали",
		"description": "Редкие оружейные узлы для сборки модификаций огнестрельного оружия.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "TMP_res_weaponparts",
	},
	"air_filter": {
		"id": "air_filter",
		"name": "Воздушный фильтр",
		"description": "Расходник для очистки заражённых ящиков в кислотной ванне.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "filter",
	},
	"infected_box": {
		"id": "infected_box",
		"name": "Заражённый ящик",
		"description": "Покрытый вирусом элитный контейнер. Требует очистки в кислотной ванне.",
		"category": "resource",
		"max_stack": 1,
		"durability": 0,
		"icon_sprite": "infected_box",
	},
	"chest": {
		"id": "chest",
		"name": "Сундук",
		"description": "Улучшенное хранилище на 25 ячеек для домашней базы.",
		"category": "furniture",
		"max_stack": 5,
		"durability": 0,
		"placeable_kind": "chest",
		"icon_sprite": "furniture_chest_8",
	},
	"trunk": {
		"id": "trunk",
		"name": "Хранилище",
		"description": "Вместительное хранилище на 45 ячеек для домашней базы.",
		"category": "furniture",
		"max_stack": 5,
		"durability": 0,
		"placeable_kind": "trunk",
		"icon_sprite": "furniture_chest_16",
	},
	"rack": {
		"id": "rack",
		"name": "Стеллаж",
		"description": "Максимальное хранилище базы на 75 ячеек.",
		"category": "furniture",
		"max_stack": 5,
		"durability": 0,
		"placeable_kind": "rack",
		"icon_sprite": "furniture_double_storage",
	},
	"recycler": {
		"id": "recycler",
		"name": "Станок для переработки",
		"description": "Разбирает электронику, оружие, броню и механизмы на редкие ресурсы.",
		"category": "workbench",
		"max_stack": 1,
		"durability": 0,
		"placeable_kind": "recycler",
		"icon_sprite": "workbench_recycling",
	},
	"acid_bath": {
		"id": "acid_bath",
		"name": "Кислотная ванна",
		"description": "Очищает заражённые ящики с помощью серной кислоты и воздушных фильтров.",
		"category": "workbench",
		"max_stack": 1,
		"durability": 0,
		"placeable_kind": "acid_bath",
		"icon_sprite": "workbench_bath",
	},
	"gunsmith_bench": {
		"id": "gunsmith_bench",
		"name": "Стол оружейника",
		"description": "Сборка и установка оружейных модификаций и активных навыков.",
		"category": "workbench",
		"max_stack": 1,
		"durability": 0,
		"placeable_kind": "gunsmith_bench",
		"icon_sprite": "workbench_gunsmith",
	},
	"spike_trap": {
		"id": "spike_trap",
		"name": "Колья",
		"description": "Защитная ловушка по периметру базы. Наносит урон зомби и Орде.",
		"category": "furniture",
		"max_stack": 10,
		"durability": 0,
		"placeable_kind": "spike_trap",
		"icon_sprite": "furniture_spikes",
	},
	"shower": {
		"id": "shower",
		"name": "Душ",
		"description": "Полевой душ для смывания запаха (требует 2 бутылки воды).",
		"category": "furniture",
		"max_stack": 2,
		"durability": 0,
		"placeable_kind": "shower",
		"icon_sprite": "shower",
	},
}

const NEW_RECIPES_SNIPPET := {
	"iron_plate": {
		"id": "iron_plate",
		"name": "Железная пластина",
		"description": "Прокатанная железная пластина для хранилищ и станков.",
		"required_level": 10,
		"bp_cost": 1,
		"output_item_id": "iron_plate",
		"output_count": 1,
		"ingredients": [{"item_id": "iron_bar", "count": 2}],
	},
	"recycler": {
		"id": "recycler",
		"name": "Станок для переработки",
		"description": "Разбирает предметы на болты, медь, пружины и заводские детали.",
		"required_level": 16,
		"bp_cost": 2,
		"output_item_id": "recycler",
		"output_count": 1,
		"ingredients": [
			{"item_id": "pine_plank", "count": 10},
			{"item_id": "iron_plate", "count": 8},
			{"item_id": "bolts", "count": 10},
			{"item_id": "transistor", "count": 5},
		],
	},
	"gunsmith_bench": {
		"id": "gunsmith_bench",
		"name": "Стол оружейника",
		"description": "Сборка и установка оружейных модулей и активных навыков.",
		"required_level": 18,
		"bp_cost": 2,
		"output_item_id": "gunsmith_bench",
		"output_count": 1,
		"ingredients": [
			{"item_id": "pine_plank", "count": 15},
			{"item_id": "iron_bar", "count": 12},
			{"item_id": "bolts", "count": 12},
			{"item_id": "duct_tape", "count": 5},
		],
	},
	"acid_bath": {
		"id": "acid_bath",
		"name": "Кислотная ванна",
		"description": "Очищает заражённые ящики из бункера и схронов.",
		"required_level": 20,
		"bp_cost": 3,
		"output_item_id": "acid_bath",
		"output_count": 1,
		"ingredients": [
			{"item_id": "steel_plate", "count": 5},
			{"item_id": "iron_plate", "count": 15},
			{"item_id": "engine_parts", "count": 5},
			{"item_id": "air_filter", "count": 3},
		],
	},
	"spike_trap": {
		"id": "spike_trap",
		"name": "Колья",
		"description": "Периметровые колья против зомби и Орды.",
		"required_level": 8,
		"bp_cost": 1,
		"output_item_id": "spike_trap",
		"output_count": 1,
		"ingredients": [
			{"item_id": "wood_log", "count": 6},
			{"item_id": "rope", "count": 2},
			{"item_id": "nails", "count": 2},
		],
	},
	"shower": {
		"id": "shower",
		"name": "Душ",
		"description": "Смывает запах с персонажа за 2 бутылки воды.",
		"required_level": 6,
		"bp_cost": 1,
		"output_item_id": "shower",
		"output_count": 1,
		"ingredients": [
			{"item_id": "pine_plank", "count": 5},
			{"item_id": "scrap_metal", "count": 4},
			{"item_id": "empty_bottle", "count": 2},
		],
	},
}


class ChestProxy extends Node3D:
	var container_id: String = ""
	var display_name: String = "Сундук"
	var furniture_id: String = ""
	var owner_system: BaseFurnitureSystem = null
	var visual_root: Node3D = null

	func get_loot_items() -> Array[Dictionary]:
		if owner_system == null:
			return []
		return owner_system.get_chest_items(furniture_id)

	func set_loot_items(new_items: Array[Dictionary]) -> void:
		if owner_system != null:
			owner_system.set_chest_items(furniture_id, new_items)

	func finish_search(_actor: Node3D) -> void:
		AudioHub.play_sfx("sounds_loot_stone_wood_open", -3.0)
		if visual_root != null:
			var lid := visual_root.get_node_or_null("Lid") as Node3D
			if lid != null:
				var tw := create_tween()
				tw.tween_property(lid, "rotation_degrees:x", -68.0, 0.25)
		if owner_system != null:
			owner_system.chest_opened.emit(furniture_id, self)
		EventBus.modal_opened.emit("loot_container:" + str(get_instance_id()))


var furniture: Dictionary = {}
var recycler_skills: Dictionary = {}
var last_station_unix: int = 0
var _next_id: int = 1
var _nodes: Dictionary = {}
var _trap_cooldowns: Dictionary = {}


func _init() -> void:
	_ensure_recycler_skills()
	last_station_unix = int(Time.get_unix_time_from_system())


func _ready() -> void:
	name = "BaseFurnitureSystem"
	register_missing_config_items()
	_ensure_recycler_skills()
	rebuild_visuals()


static func register_missing_config_items() -> void:
	for iid in NEW_ITEMS_SNIPPET.keys():
		if not ConfigDB.items.has(iid):
			ConfigDB.items[iid] = (NEW_ITEMS_SNIPPET[iid] as Dictionary).duplicate(true)
	for rid in NEW_RECIPES_SNIPPET.keys():
		if ConfigDB.get_recipe(str(rid)).is_empty():
			ConfigDB.recipes.append((NEW_RECIPES_SNIPPET[rid] as Dictionary).duplicate(true))


static func normalize_kind(kind: String) -> String:
	return str(KIND_ALIASES.get(kind, kind))


static func get_furniture_display_name(kind: String) -> String:
	var canon := normalize_kind(kind)
	var cfg: Dictionary = FURNITURE_CATALOG.get(canon, {}) as Dictionary
	if cfg.is_empty():
		return canon
	var i2k := str(cfg.get("i2", ""))
	var fb := str(cfg.get("fallback", canon))
	return AssetRegistry.tr_i2(i2k, fb) if not i2k.is_empty() else fb


static func get_item_id_for_kind(kind: String) -> String:
	var canon := normalize_kind(kind)
	var cfg: Dictionary = FURNITURE_CATALOG.get(canon, {}) as Dictionary
	return str(cfg.get("item_id", canon))


static func grid_to_world(gx: int, gz: int) -> Vector3:
	return Vector3((float(gx) + 0.5) * GRID_SIZE, 0.0, (float(gz) + 0.5) * GRID_SIZE)


static func world_to_grid(world_pos: Vector3) -> Vector2i:
	return Vector2i(int(floor(world_pos.x / GRID_SIZE)), int(floor(world_pos.z / GRID_SIZE)))


static func get_chest_tier_capacity(tier: int) -> int:
	var td: Dictionary = CHEST_TIERS.get(clampi(tier, 1, 4), CHEST_TIERS[1]) as Dictionary
	return int(td.get("capacity", 15))


static func get_chest_upgrade_cost(tier: int) -> Array:
	return (CHEST_UPGRADE_COSTS.get(tier, []) as Array).duplicate(true)


static func get_recycler_xp_for_level(level: int) -> int:
	if level >= RECYCLER_MAX_LEVEL:
		return 0
	return 100 + (maxi(1, level) - 1) * 50


func _ensure_recycler_skills() -> void:
	for cat in RECYCLER_CATEGORIES.keys():
		if not recycler_skills.has(cat):
			recycler_skills[cat] = {"level": 1, "xp": 0}


func _resolve_tiles(home_tiles: Variant) -> Dictionary:
	if home_tiles is Dictionary:
		return home_tiles as Dictionary
	return WorldState.home_tiles


func get_furniture_at(gx: int, gz: int, ignore_fid: String = "") -> String:
	for fid in furniture.keys():
		if str(fid) == ignore_fid:
			continue
		var entry := furniture[fid] as Dictionary
		if int(entry.get("gx", 999)) == gx and int(entry.get("gz", 999)) == gz:
			return str(fid)
	return ""


func get_placement_error(kind: String, gx: int, gz: int, home_tiles: Variant = null, ignore_fid: String = "") -> String:
	var canon := normalize_kind(kind)
	if not FURNITURE_CATALOG.has(canon):
		return "Неизвестный тип мебели"
	if gx < GRID_MIN or gx > GRID_MAX or gz < GRID_MIN or gz > GRID_MAX:
		return "Вне границ строительной сетки базы"
	if not get_furniture_at(gx, gz, ignore_fid).is_empty():
		return "Эта клетка уже занята другим объектом"
	var cfg := FURNITURE_CATALOG[canon] as Dictionary
	var tiles := _resolve_tiles(home_tiles)
	var td := tiles.get("%d,%d" % [gx, gz], {}) as Dictionary
	var flv := int(td.get("floor", 0))
	if bool(cfg.get("requires_floor", false)):
		var req := int(cfg.get("min_floor", 1))
		if flv < req:
			return "Требуется пол (ур. %d+) для размещения в помещении" % req
	return ""


func can_place_furniture(kind: String, gx: int, gz: int, home_tiles: Variant = null, ignore_fid: String = "") -> bool:
	return get_placement_error(kind, gx, gz, home_tiles, ignore_fid).is_empty()


func place_furniture(kind: String, gx: int, gz: int, rot_step: int = 0, home_tiles: Variant = null, inv: InventoryComp = null) -> String:
	var canon := normalize_kind(kind)
	var err := get_placement_error(canon, gx, gz, home_tiles)
	if not err.is_empty():
		EventBus.toast_requested.emit(err)
		return ""
	if inv != null:
		var item_id := get_item_id_for_kind(canon)
		if inv.count_item(item_id) <= 0:
			EventBus.toast_requested.emit("Нет предмета «%s» в инвентаре" % get_furniture_display_name(canon))
			return ""
		inv.remove_item(item_id, 1)

	var fid := "%s_%d" % [canon, _next_id]
	_next_id += 1
	var cfg := FURNITURE_CATALOG[canon] as Dictionary
	var role := str(cfg.get("role", "generic"))
	var entry: Dictionary = {
		"id": fid,
		"kind": canon,
		"gx": gx,
		"gz": gz,
		"rot_step": posmod(rot_step, 4),
		"created_unix": int(Time.get_unix_time_from_system()),
	}
	if role == "chest":
		var tier := int(cfg.get("chest_tier", 1))
		entry["chest_tier"] = tier
		entry["capacity"] = get_chest_tier_capacity(tier)
		entry["items"] = []
	elif role == "recycler":
		entry["recycler"] = _make_empty_recycler_state()
	elif role == "acid_bath":
		entry["acid_bath"] = _make_empty_acid_bath_state()
	elif role == "trap":
		entry["durability"] = SPIKE_TRAP_MAX_DURABILITY
		entry["max_durability"] = SPIKE_TRAP_MAX_DURABILITY
		entry["broken"] = false

	furniture[fid] = entry
	_spawn_furniture_node(fid)
	AudioHub.play_sfx("audio_sounds_builder_landing", -2.0)
	furniture_changed.emit()
	return fid


func move_furniture(fid: String, new_gx: int, new_gz: int, new_rot: int = -1, home_tiles: Variant = null) -> bool:
	if not furniture.has(fid):
		return false
	var entry := furniture[fid] as Dictionary
	var kind := str(entry.get("kind", ""))
	var err := get_placement_error(kind, new_gx, new_gz, home_tiles, fid)
	if not err.is_empty():
		EventBus.toast_requested.emit(err)
		return false
	entry["gx"] = new_gx
	entry["gz"] = new_gz
	if new_rot >= 0:
		entry["rot_step"] = posmod(new_rot, 4)
	furniture[fid] = entry
	_update_node_transform(fid)
	AudioHub.play_sfx("audio_sounds_builder_landing", -3.0)
	furniture_changed.emit()
	return true


func rotate_furniture(fid: String, delta_steps: int = 1) -> bool:
	if not furniture.has(fid):
		return false
	var entry := furniture[fid] as Dictionary
	entry["rot_step"] = posmod(int(entry.get("rot_step", 0)) + delta_steps, 4)
	furniture[fid] = entry
	_update_node_transform(fid)
	furniture_changed.emit()
	return true


func can_pack_furniture(fid: String) -> Dictionary:
	if not furniture.has(fid):
		return {"ok": false, "reason": "Объект не найден"}
	var entry := furniture[fid] as Dictionary
	var kind := str(entry.get("kind", ""))
	var cfg := FURNITURE_CATALOG.get(kind, {}) as Dictionary
	var role := str(cfg.get("role", ""))
	if role == "chest":
		var items: Array = entry.get("items", []) as Array
		for slot_v in items:
			if slot_v is Dictionary and not InventoryComp.is_slot_empty(slot_v as Dictionary):
				return {"ok": false, "reason": "Опустошите сундук перед тем, как убрать его!"}
	elif role == "recycler":
		var rs := entry.get("recycler", {}) as Dictionary
		if not InventoryComp.is_slot_empty(rs.get("input", {}) as Dictionary):
			return {"ok": false, "reason": "Заберите предметы из переработчика перед упаковкой!"}
		for out_v in (rs.get("outputs", []) as Array):
			if out_v is Dictionary and not InventoryComp.is_slot_empty(out_v as Dictionary):
				return {"ok": false, "reason": "Заберите готовые ресурсы из переработчика!"}
	elif role == "acid_bath":
		var ab := entry.get("acid_bath", {}) as Dictionary
		if bool(ab.get("cleaning", false)) or bool(ab.get("has_infected_box", false)) or bool(ab.get("cleaned_ready", false)):
			return {"ok": false, "reason": "Завершите очистку и освободите кислотную ванну!"}
	return {"ok": true, "reason": ""}


func pack_furniture(fid: String, inventory: InventoryComp = null) -> bool:
	var chk := can_pack_furniture(fid)
	if not bool(chk["ok"]):
		EventBus.toast_requested.emit(str(chk["reason"]))
		return false
	var entry := furniture[fid] as Dictionary
	var kind := str(entry.get("kind", ""))
	var item_id := get_item_id_for_kind(kind)
	if inventory != null:
		if not ConfigDB.get_item(item_id).is_empty():
			if not inventory.can_add_item(item_id, 1):
				EventBus.toast_requested.emit("Инвентарь полон! Освободите место.")
				return false
			inventory.add_item(item_id, 1)
	_despawn_furniture_node(fid)
	furniture.erase(fid)
	_trap_cooldowns.erase(fid)
	AudioHub.play_sfx("sounds_builder_destroy", -3.0)
	furniture_changed.emit()
	return true


func get_chest_capacity(fid: String) -> int:
	if not furniture.has(fid):
		return 0
	var entry := furniture[fid] as Dictionary
	return int(entry.get("capacity", get_chest_tier_capacity(int(entry.get("chest_tier", 1)))))


func get_chest_items(fid: String) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	if not furniture.has(fid):
		return out
	var entry := furniture[fid] as Dictionary
	for v in (entry.get("items", []) as Array):
		if v is Dictionary and not InventoryComp.is_slot_empty(v as Dictionary):
			out.append((v as Dictionary).duplicate(true))
	return out


func set_chest_items(fid: String, new_items: Array[Dictionary]) -> void:
	if not furniture.has(fid):
		return
	var entry := furniture[fid] as Dictionary
	var cap := get_chest_capacity(fid)
	var cleaned: Array[Dictionary] = []
	for v in new_items:
		if cleaned.size() >= cap:
			break
		if not InventoryComp.is_slot_empty(v):
			cleaned.append(v.duplicate(true))
	entry["items"] = cleaned
	furniture[fid] = entry
	furniture_changed.emit()


func chest_add_item(fid: String, item_id: String, amount: int = 1, durability: int = -1) -> int:
	if amount <= 0 or item_id.is_empty() or not furniture.has(fid):
		return 0
	var def := ConfigDB.get_item(item_id)
	if def.is_empty():
		return 0
	var entry := furniture[fid] as Dictionary
	var cap := get_chest_capacity(fid)
	var items := get_chest_items(fid)
	var max_stack := maxi(1, int(def.get("max_stack", 20)))
	var max_dur := int(def.get("durability", 0))
	var dur := max_dur if (durability < 0 and max_dur > 0) else maxi(0, durability)
	var rem := amount

	if max_stack > 1:
		for i in range(items.size()):
			if rem <= 0:
				break
			if str(items[i].get("item_id", "")) == item_id:
				var cur := int(items[i].get("count", 0))
				var room := max_stack - cur
				if room > 0:
					var put := mini(room, rem)
					items[i]["count"] = cur + put
					rem -= put

	while rem > 0 and items.size() < cap:
		var put := mini(max_stack, rem)
		items.append({"item_id": item_id, "count": put, "durability": dur})
		rem -= put

	var added := amount - rem
	if added > 0:
		entry["items"] = items
		furniture[fid] = entry
		furniture_changed.emit()
	return added


func can_upgrade_chest(fid: String, inv: InventoryComp = null) -> Dictionary:
	if not furniture.has(fid):
		return {"ok": false, "reason": "Сундук не найден", "cost": [], "next_tier": 0}
	var entry := furniture[fid] as Dictionary
	var cfg := FURNITURE_CATALOG.get(str(entry.get("kind", "")), {}) as Dictionary
	if str(cfg.get("role", "")) != "chest":
		return {"ok": false, "reason": "Этот объект нельзя улучшить как сундук", "cost": [], "next_tier": 0}
	var tier := int(entry.get("chest_tier", 1))
	if tier >= 4:
		return {"ok": false, "reason": "Максимальный уровень (Стеллаж — 75 ячеек)", "cost": [], "next_tier": 4}
	var cost := get_chest_upgrade_cost(tier)
	if inv != null:
		for ing_v in cost:
			var ing := ing_v as Dictionary
			var iid := str(ing["item_id"])
			var need := int(ing["count"])
			if inv.count_item(iid) < need:
				var nm := str(ConfigDB.get_item(iid).get("name", iid))
				return {"ok": false, "reason": "Недостаточно: %s (%d/%d)" % [nm, inv.count_item(iid), need], "cost": cost, "next_tier": tier + 1}
	return {"ok": true, "reason": "", "cost": cost, "next_tier": tier + 1}


func upgrade_chest(fid: String, inv: InventoryComp) -> bool:
	var chk := can_upgrade_chest(fid, inv)
	if not bool(chk["ok"]):
		EventBus.toast_requested.emit(str(chk["reason"]))
		return false
	for ing_v in (chk["cost"] as Array):
		var ing := ing_v as Dictionary
		inv.remove_item(str(ing["item_id"]), int(ing["count"]))

	var entry := furniture[fid] as Dictionary
	var new_tier := int(chk["next_tier"])
	var tier_cfg := CHEST_TIERS[new_tier] as Dictionary
	entry["chest_tier"] = new_tier
	entry["kind"] = str(tier_cfg["kind"])
	entry["capacity"] = int(tier_cfg["capacity"])
	furniture[fid] = entry
	_despawn_furniture_node(fid)
	_spawn_furniture_node(fid)
	AudioHub.play_sfx("audio_sounds_builder_landing", -1.5)
	EventBus.toast_requested.emit("Хранилище улучшено до «%s» (%d ячеек)!" % [get_furniture_display_name(str(entry["kind"])), int(entry["capacity"])])
	furniture_changed.emit()
	return true


func _make_empty_recycler_state() -> Dictionary:
	return {
		"input": {},
		"progress": 0.0,
		"duration": 0.0,
		"outputs": [],
	}


func get_recycle_spec(item_id: String) -> Dictionary:
	if item_id.is_empty():
		return {}
	if RECYCLER_RECIPES.has(item_id):
		return (RECYCLER_RECIPES[item_id] as Dictionary).duplicate(true)
	var def := ConfigDB.get_item(item_id)
	if def.is_empty():
		return {}
	var cat := str(def.get("category", ""))
	if cat == "armor":
		if item_id.begins_with("swat_"):
			return {
				"category": "clothing", "dur": 35.0, "xp": 120,
				"outputs": [
					{"item_id": "cloth", "min": 2, "max": 3, "base": 0.70, "max_ch": 1.0},
					{"item_id": "leather", "min": 1, "max": 2, "base": 0.50, "max_ch": 0.90},
					{"item_id": "steel_plate", "min": 1, "max": 1, "base": 0.15, "max_ch": 0.55},
				],
			}
		if item_id.begins_with("tactical_") or item_id.begins_with("winter_"):
			return {
				"category": "clothing", "dur": 30.0, "xp": 95,
				"outputs": [
					{"item_id": "cloth", "min": 2, "max": 3, "base": 0.65, "max_ch": 1.0},
					{"item_id": "leather", "min": 1, "max": 2, "base": 0.40, "max_ch": 0.85},
				],
			}
		return {
			"category": "clothing", "dur": 25.0, "xp": 65,
			"outputs": [
				{"item_id": "cloth", "min": 1, "max": 2, "base": 0.60, "max_ch": 1.0},
				{"item_id": "rope", "min": 1, "max": 1, "base": 0.30, "max_ch": 0.75},
			],
		}
	return {}


func is_recyclable(item_id: String) -> bool:
	return not get_recycle_spec(item_id).is_empty()


func get_recycler_skill(category: String) -> Dictionary:
	_ensure_recycler_skills()
	var sk := recycler_skills.get(category, {"level": 1, "xp": 0}) as Dictionary
	var lvl := clampi(int(sk.get("level", 1)), 1, RECYCLER_MAX_LEVEL)
	var xp := maxi(0, int(sk.get("xp", 0)))
	return {"category": category, "level": lvl, "xp": xp, "xp_next": get_recycler_xp_for_level(lvl)}


func _add_recycler_xp(category: String, xp_gain: int) -> int:
	_ensure_recycler_skills()
	var sk := (recycler_skills.get(category, {"level": 1, "xp": 0}) as Dictionary).duplicate(true)
	var lvl := clampi(int(sk.get("level", 1)), 1, RECYCLER_MAX_LEVEL)
	var xp := maxi(0, int(sk.get("xp", 0))) + maxi(0, xp_gain)
	var leveled := 0
	while lvl < RECYCLER_MAX_LEVEL:
		var need := get_recycler_xp_for_level(lvl)
		if xp < need:
			break
		xp -= need
		lvl += 1
		leveled += 1
	if lvl >= RECYCLER_MAX_LEVEL:
		xp = 0
	recycler_skills[category] = {"level": lvl, "xp": xp}
	return leveled


func get_recycler_preview(item_id: String, durability: int = -1) -> Dictionary:
	var spec := get_recycle_spec(item_id)
	if spec.is_empty():
		return {}
	var cat := str(spec["category"])
	var sk := get_recycler_skill(cat)
	var lvl := int(sk["level"])
	var skill_t := clampf(float(lvl - 1) / float(RECYCLER_MAX_LEVEL - 1), 0.0, 1.0)
	var dur_ratio := 1.0
	var def := ConfigDB.get_item(item_id)
	var max_dur := int(def.get("durability", 0))
	if max_dur > 0 and durability >= 0:
		dur_ratio = clampf(float(durability) / float(max_dur), 0.05, 1.0)

	var outs: Array[Dictionary] = []
	for o_v in (spec["outputs"] as Array):
		var o := o_v as Dictionary
		var ch := clampf(lerpf(float(o["base"]), float(o["max_ch"]), skill_t) * dur_ratio, 0.01, 1.0)
		outs.append({
			"item_id": str(o["item_id"]),
			"min": int(o["min"]),
			"max": int(o["max"]),
			"chance": ch,
		})
	return {
		"category": cat,
		"level": lvl,
		"duration": float(spec["dur"]),
		"xp_gain": int(spec["xp"]),
		"durability_ratio": dur_ratio,
		"outputs": outs,
	}


func get_recycler_state(fid: String) -> Dictionary:
	if not furniture.has(fid):
		return {}
	var entry := furniture[fid] as Dictionary
	return (entry.get("recycler", _make_empty_recycler_state()) as Dictionary).duplicate(true)


func recycler_insert_item(fid: String, inv: InventoryComp, slot_idx: int) -> bool:
	if not furniture.has(fid) or inv == null:
		return false
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "recycler":
		return false
	var slot := inv.get_slot(slot_idx)
	if InventoryComp.is_slot_empty(slot):
		return false
	var iid := str(slot["item_id"])
	var spec := get_recycle_spec(iid)
	if spec.is_empty():
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("ui_recycle_workbench_incorrect_type", "Невозможно разобрать"))
		return false

	var rs := (entry.get("recycler", _make_empty_recycler_state()) as Dictionary).duplicate(true)
	var cur_in := rs.get("input", {}) as Dictionary
	if InventoryComp.is_slot_empty(cur_in):
		rs["input"] = slot.duplicate(true)
		rs["progress"] = 0.0
		rs["duration"] = float(spec["dur"])
		inv.set_slot(slot_idx, {})
	elif str(cur_in.get("item_id", "")) == iid:
		var max_stack := maxi(1, int(ConfigDB.get_item(iid).get("max_stack", 20)))
		if max_stack <= 1:
			EventBus.toast_requested.emit("Слот переработки уже занят")
			return false
		var cur_cnt := int(cur_in.get("count", 0))
		var room := max_stack - cur_cnt
		if room <= 0:
			EventBus.toast_requested.emit("Слот переработки заполнен")
			return false
		var take := mini(room, int(slot["count"]))
		cur_in["count"] = cur_cnt + take
		rs["input"] = cur_in
		var left := int(slot["count"]) - take
		if left <= 0:
			inv.set_slot(slot_idx, {})
		else:
			slot["count"] = left
			inv.set_slot(slot_idx, slot)
	else:
		EventBus.toast_requested.emit("Сначала освободите слот переработки")
		return false

	entry["recycler"] = rs
	furniture[fid] = entry
	furniture_changed.emit()
	return true


func recycler_cancel_input(fid: String, inv: InventoryComp) -> bool:
	if not furniture.has(fid) or inv == null:
		return false
	var entry := furniture[fid] as Dictionary
	var rs := (entry.get("recycler", _make_empty_recycler_state()) as Dictionary).duplicate(true)
	var cur_in := rs.get("input", {}) as Dictionary
	if InventoryComp.is_slot_empty(cur_in):
		return false
	var added := inv.add_item(str(cur_in["item_id"]), int(cur_in["count"]), int(cur_in.get("durability", -1)))
	if added <= 0:
		EventBus.toast_requested.emit("Инвентарь полон!")
		return false
	var rem := int(cur_in["count"]) - added
	if rem <= 0:
		rs["input"] = {}
		rs["progress"] = 0.0
		rs["duration"] = 0.0
	else:
		cur_in["count"] = rem
		rs["input"] = cur_in
	entry["recycler"] = rs
	furniture[fid] = entry
	furniture_changed.emit()
	return true


func recycler_tick(fid: String, delta: float, rng_override: RandomNumberGenerator = null) -> int:
	if delta <= 0.0 or not furniture.has(fid):
		return 0
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "recycler":
		return 0
	var rs := (entry.get("recycler", _make_empty_recycler_state()) as Dictionary).duplicate(true)
	var cur_in := rs.get("input", {}) as Dictionary
	if InventoryComp.is_slot_empty(cur_in):
		return 0
	var iid := str(cur_in["item_id"])
	var spec := get_recycle_spec(iid)
	if spec.is_empty():
		return 0

	var dur := maxf(1.0, float(spec["dur"]))
	rs["duration"] = dur
	var prog := float(rs.get("progress", 0.0)) + delta
	var completed := 0
	var outputs: Array[Dictionary] = []
	for ov in (rs.get("outputs", []) as Array):
		if ov is Dictionary and not InventoryComp.is_slot_empty(ov as Dictionary):
			outputs.append((ov as Dictionary).duplicate(true))

	while prog >= dur and int(cur_in.get("count", 0)) > 0:
		if outputs.size() >= RECYCLER_MAX_OUTPUT_SLOTS:
			prog = dur
			break
		prog -= dur
		var preview := get_recycler_preview(iid, int(cur_in.get("durability", -1)))
		for o in (preview.get("outputs", []) as Array):
			var od := o as Dictionary
			var roll := rng_override.randf() if rng_override != null else randf()
			if roll <= float(od["chance"]):
				var cmin := int(od["min"])
				var cmax := int(od["max"])
				var amt := (rng_override.randi_range(cmin, cmax) if rng_override != null else randi_range(cmin, cmax))
				_append_to_buffer(outputs, str(od["item_id"]), amt, RECYCLER_MAX_OUTPUT_SLOTS)
		_add_recycler_xp(str(spec["category"]), int(spec["xp"]))
		completed += 1
		var rem_cnt := int(cur_in["count"]) - 1
		if rem_cnt <= 0:
			cur_in = {}
			prog = 0.0
			break
		cur_in["count"] = rem_cnt

	rs["input"] = cur_in
	rs["progress"] = prog if not InventoryComp.is_slot_empty(cur_in) else 0.0
	rs["outputs"] = outputs
	entry["recycler"] = rs
	furniture[fid] = entry
	if completed > 0:
		WorldState.notify_progression_event("recycle_item", iid, completed)
		furniture_changed.emit()
	return completed


func recycler_collect_output(fid: String, inv: InventoryComp) -> int:
	if not furniture.has(fid) or inv == null:
		return 0
	var entry := furniture[fid] as Dictionary
	var rs := (entry.get("recycler", _make_empty_recycler_state()) as Dictionary).duplicate(true)
	var outputs: Array = rs.get("outputs", []) as Array
	var leftovers: Array[Dictionary] = []
	var collected := 0
	for ov in outputs:
		if not (ov is Dictionary) or InventoryComp.is_slot_empty(ov as Dictionary):
			continue
		var od := ov as Dictionary
		var added := inv.add_item(str(od["item_id"]), int(od["count"]), int(od.get("durability", -1)))
		collected += added
		var rem := int(od["count"]) - added
		if rem > 0:
			var cp := od.duplicate(true)
			cp["count"] = rem
			leftovers.append(cp)
	rs["outputs"] = leftovers
	entry["recycler"] = rs
	furniture[fid] = entry
	if collected > 0:
		furniture_changed.emit()
	return collected


func _append_to_buffer(buf: Array[Dictionary], item_id: String, amount: int, max_slots: int) -> int:
	if amount <= 0 or item_id.is_empty():
		return 0
	var def := ConfigDB.get_item(item_id)
	var max_stack := maxi(1, int(def.get("max_stack", 20)))
	var max_dur := int(def.get("durability", 0))
	var rem := amount
	if max_stack > 1:
		for i in range(buf.size()):
			if rem <= 0:
				break
			if str(buf[i].get("item_id", "")) == item_id:
				var cur := int(buf[i].get("count", 0))
				var room := max_stack - cur
				if room > 0:
					var put := mini(room, rem)
					buf[i]["count"] = cur + put
					rem -= put
	while rem > 0 and buf.size() < max_slots:
		var put := mini(max_stack, rem)
		buf.append({"item_id": item_id, "count": put, "durability": max_dur})
		rem -= put
	return amount - rem


func _make_empty_acid_bath_state() -> Dictionary:
	return {
		"assembled": true,
		"acid_count": 0,
		"filter_count": 0,
		"filter_charge": 0.0,
		"has_infected_box": false,
		"box_item_id": "",
		"cleaning": false,
		"progress": 0.0,
		"duration": ACID_BATH_CLEAN_DURATION,
		"cleaned_ready": false,
		"cleaned_items": [],
	}


func get_acid_bath_state(fid: String) -> Dictionary:
	if not furniture.has(fid):
		return {}
	var entry := furniture[fid] as Dictionary
	return (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)


func acid_bath_add_consumable(fid: String, inv: InventoryComp, item_id: String, amount: int = 1) -> int:
	if not furniture.has(fid) or inv == null or amount <= 0:
		return 0
	if item_id != "sulphuric_acid" and item_id != "air_filter":
		return 0
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "acid_bath":
		return 0
	var have := inv.count_item(item_id)
	var put := mini(have, amount)
	if put <= 0:
		return 0
	inv.remove_item(item_id, put)
	var ab := (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)
	if item_id == "sulphuric_acid":
		ab["acid_count"] = int(ab.get("acid_count", 0)) + put
	else:
		ab["filter_count"] = int(ab.get("filter_count", 0)) + put
	entry["acid_bath"] = ab
	furniture[fid] = entry
	_try_autostart_acid_bath(fid)
	furniture_changed.emit()
	return put


func acid_bath_insert_box_from_inv(fid: String, inv: InventoryComp, box_item_id: String = "infected_box") -> bool:
	if inv == null or inv.count_item(box_item_id) <= 0:
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("ui_acid_bath_simple_use", "Требуется зараженный ящик"))
		return false
	if not acid_bath_insert_drag_box(fid, box_item_id):
		return false
	inv.remove_item(box_item_id, 1)
	return true


func acid_bath_insert_drag_box(fid: String, box_item_id: String = "infected_box") -> bool:
	if not furniture.has(fid):
		return false
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "acid_bath":
		return false
	var ab := (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)
	if bool(ab.get("cleaned_ready", false)):
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("ui_acid_bath_finished_use", "Заберите всё из очищенного ящика"))
		return false
	if bool(ab.get("cleaning", false)) or bool(ab.get("has_infected_box", false)):
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("ui_acid_bath_busy_use", "Очищается другой ящик"))
		return false
	ab["has_infected_box"] = true
	ab["box_item_id"] = box_item_id
	ab["progress"] = 0.0
	ab["duration"] = ACID_BATH_CLEAN_DURATION
	entry["acid_bath"] = ab
	furniture[fid] = entry
	_try_autostart_acid_bath(fid)
	furniture_changed.emit()
	return true


func _try_autostart_acid_bath(fid: String) -> bool:
	if not furniture.has(fid):
		return false
	var entry := furniture[fid] as Dictionary
	var ab := (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)
	if bool(ab.get("cleaning", false)) or bool(ab.get("cleaned_ready", false)):
		return false
	if not bool(ab.get("assembled", true)) or not bool(ab.get("has_infected_box", false)):
		return false
	var acid_n := int(ab.get("acid_count", 0))
	var filt_n := int(ab.get("filter_count", 0))
	var filt_ch := float(ab.get("filter_charge", 0.0))
	if acid_n < ACID_BATH_REQUIRED_ACID:
		return false
	if filt_ch < 1.0 and filt_n < ACID_BATH_REQUIRED_FILTER:
		return false
	ab["acid_count"] = acid_n - ACID_BATH_REQUIRED_ACID
	if filt_ch < 1.0:
		ab["filter_count"] = filt_n - ACID_BATH_REQUIRED_FILTER
		ab["filter_charge"] = 1.0
	ab["cleaning"] = true
	ab["progress"] = 0.0
	ab["duration"] = ACID_BATH_CLEAN_DURATION
	entry["acid_bath"] = ab
	furniture[fid] = entry
	return true


func acid_bath_tick(fid: String, delta: float, rng_override: RandomNumberGenerator = null) -> bool:
	if delta <= 0.0 or not furniture.has(fid):
		return false
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "acid_bath":
		return false
	var ab := (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)
	if not bool(ab.get("cleaning", false)):
		return false
	var dur := maxf(1.0, float(ab.get("duration", ACID_BATH_CLEAN_DURATION)))
	var prog := minf(dur, float(ab.get("progress", 0.0)) + delta)
	ab["progress"] = prog
	ab["filter_charge"] = maxf(0.0, 1.0 - prog / dur)
	var finished := false
	if prog >= dur:
		ab["cleaning"] = false
		ab["has_infected_box"] = false
		ab["cleaned_ready"] = true
		ab["progress"] = dur
		ab["filter_charge"] = 0.0
		ab["cleaned_items"] = _roll_acid_bath_loot(rng_override)
		finished = true
	entry["acid_bath"] = ab
	furniture[fid] = entry
	if finished:
		furniture_changed.emit()
	return finished


func _roll_acid_bath_loot(rng_override: RandomNumberGenerator = null) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for e_v in ACID_BATH_ELITE_LOOT:
		var e := e_v as Dictionary
		var r := rng_override.randf() if rng_override != null else randf()
		if r <= float(e["chance"]):
			var iid := str(e["item_id"])
			var def := ConfigDB.get_item(iid)
			if def.is_empty():
				continue
			var cnt := rng_override.randi_range(int(e["min"]), int(e["max"])) if rng_override != null else randi_range(int(e["min"]), int(e["max"]))
			out.append({"item_id": iid, "count": cnt, "durability": int(def.get("durability", 0))})
	while out.size() < 4:
		var fallback_e := ACID_BATH_ELITE_LOOT[out.size() % ACID_BATH_ELITE_LOOT.size()] as Dictionary
		var fiid := str(fallback_e["item_id"])
		var fdef := ConfigDB.get_item(fiid)
		out.append({"item_id": fiid, "count": int(fallback_e["min"]), "durability": int(fdef.get("durability", 0))})
	return out


func acid_bath_collect_loot(fid: String, inv: InventoryComp) -> int:
	if not furniture.has(fid) or inv == null:
		return 0
	var entry := furniture[fid] as Dictionary
	var ab := (entry.get("acid_bath", _make_empty_acid_bath_state()) as Dictionary).duplicate(true)
	if not bool(ab.get("cleaned_ready", false)):
		return 0
	var items: Array = ab.get("cleaned_items", []) as Array
	var leftovers: Array[Dictionary] = []
	var total := 0
	for it_v in items:
		if not (it_v is Dictionary) or InventoryComp.is_slot_empty(it_v as Dictionary):
			continue
		var it := it_v as Dictionary
		var added := inv.add_item(str(it["item_id"]), int(it["count"]), int(it.get("durability", -1)))
		total += added
		var rem := int(it["count"]) - added
		if rem > 0:
			var cp := it.duplicate(true)
			cp["count"] = rem
			leftovers.append(cp)
	ab["cleaned_items"] = leftovers
	if leftovers.is_empty():
		ab["cleaned_ready"] = false
		ab["progress"] = 0.0
	entry["acid_bath"] = ab
	furniture[fid] = entry
	if total > 0:
		AudioHub.play_sfx("sounds_loot_metal_open", -2.0)
		furniture_changed.emit()
	return total


func trigger_spike_trap(fid: String, enemy: Node3D = null) -> Dictionary:
	if not furniture.has(fid):
		return {"hit": false, "damage": 0, "durability": 0, "destroyed": false}
	var entry := furniture[fid] as Dictionary
	if str(entry.get("kind", "")) != "spike_trap":
		return {"hit": false, "damage": 0, "durability": 0, "destroyed": false}
	var dur := int(entry.get("durability", 0))
	if dur <= 0 or bool(entry.get("broken", false)):
		return {"hit": false, "damage": 0, "durability": 0, "destroyed": true}

	var eid := enemy.get_instance_id() if is_instance_valid(enemy) else 0
	var cd_map := _trap_cooldowns.get(fid, {}) as Dictionary
	if eid != 0 and float(cd_map.get(eid, 0.0)) > 0.0:
		return {"hit": false, "damage": 0, "durability": dur, "destroyed": false}
	if eid != 0:
		cd_map[eid] = SPIKE_TRAP_COOLDOWN
		_trap_cooldowns[fid] = cd_map

	var dealt := SPIKE_TRAP_DAMAGE
	if is_instance_valid(enemy) and enemy.has_method("receive_damage"):
		dealt = int(enemy.call("receive_damage", SPIKE_TRAP_DAMAGE, false, null, 0.0))

	dur = maxi(0, dur - SPIKE_TRAP_WEAR_PER_HIT)
	var destroyed := dur <= 0
	entry["durability"] = dur
	entry["broken"] = destroyed
	furniture[fid] = entry
	if destroyed:
		_despawn_furniture_node(fid)
		_spawn_furniture_node(fid)
	AudioHub.play_sfx("sounds_hit_01", -4.0)
	spike_trap_triggered.emit(fid, enemy, dealt, destroyed)
	furniture_changed.emit()
	return {"hit": true, "damage": dealt, "durability": dur, "destroyed": destroyed}


func check_spike_traps_against_enemies(enemies: Array, delta: float) -> Array[Dictionary]:
	for fid in _trap_cooldowns.keys().duplicate():
		var cd_map := _trap_cooldowns[fid] as Dictionary
		for eid in cd_map.keys().duplicate():
			var rem := float(cd_map[eid]) - delta
			if rem <= 0.0:
				cd_map.erase(eid)
			else:
				cd_map[eid] = rem
		_trap_cooldowns[fid] = cd_map

	var events: Array[Dictionary] = []
	for fid in furniture.keys():
		var entry := furniture[fid] as Dictionary
		if str(entry.get("kind", "")) != "spike_trap" or bool(entry.get("broken", false)):
			continue
		var tpos := grid_to_world(int(entry["gx"]), int(entry["gz"]))
		for e_v in enemies:
			if not (e_v is Node3D) or not is_instance_valid(e_v):
				continue
			var en := e_v as Node3D
			if en.has_method("is_alive_enemy") and not bool(en.call("is_alive_enemy")):
				continue
			var dist := Vector2(en.global_position.x - tpos.x, en.global_position.z - tpos.z).length()
			if dist <= SPIKE_TRAP_RADIUS:
				var res := trigger_spike_trap(str(fid), en)
				if bool(res["hit"]):
					res["fid"] = str(fid)
					events.append(res)
				if bool(res["destroyed"]):
					break
	return events


func apply_horde_damage_to_traps(horde_power: int) -> Dictionary:
	var rem_power := maxi(0, horde_power)
	var traps_hit := 0
	var traps_broken := 0
	for fid in furniture.keys():
		if rem_power <= 0:
			break
		var entry := furniture[fid] as Dictionary
		if str(entry.get("kind", "")) != "spike_trap" or bool(entry.get("broken", false)):
			continue
		var res := trigger_spike_trap(str(fid), null)
		if bool(res["hit"]):
			traps_hit += 1
			rem_power = maxi(0, rem_power - 2)
			if bool(res["destroyed"]):
				traps_broken += 1
	return {"remaining_power": rem_power, "traps_hit": traps_hit, "traps_broken": traps_broken}


func tick_stations(delta: float, rng_override: RandomNumberGenerator = null) -> void:
	if delta <= 0.0:
		return
	for fid in furniture.keys():
		var entry := furniture[fid] as Dictionary
		var kind := str(entry.get("kind", ""))
		if kind == "recycler":
			recycler_tick(str(fid), delta, rng_override)
		elif kind == "acid_bath":
			acid_bath_tick(str(fid), delta, rng_override)
	last_station_unix = int(Time.get_unix_time_from_system())


func _process(delta: float) -> void:
	tick_stations(delta)


func _physics_process(delta: float) -> void:
	if get_tree() != null:
		check_spike_traps_against_enemies(get_tree().get_nodes_in_group("enemies"), delta)


func rebuild_visuals() -> void:
	for fid in _nodes.keys().duplicate():
		_despawn_furniture_node(str(fid))
	for fid in furniture.keys():
		_spawn_furniture_node(str(fid))


func _despawn_furniture_node(fid: String) -> void:
	if _nodes.has(fid):
		var n := _nodes[fid] as Node
		if is_instance_valid(n):
			n.queue_free()
		_nodes.erase(fid)


func _update_node_transform(fid: String) -> void:
	if not _nodes.has(fid) or not furniture.has(fid):
		return
	var n := _nodes[fid] as Node3D
	if not is_instance_valid(n):
		return
	var entry := furniture[fid] as Dictionary
	var cfg := FURNITURE_CATALOG.get(str(entry["kind"]), {}) as Dictionary
	# Floor_01 top surface is at y=0.16m; seat indoor furniture flush on top of floor so bases & TargetRing never sink!
	var y_off := 0.16 if bool(cfg.get("requires_floor", false)) else 0.0
	n.position = grid_to_world(int(entry["gx"]), int(entry["gz"])) + Vector3(0.0, y_off, 0.0)
	n.rotation_degrees = Vector3(0.0, float(int(entry.get("rot_step", 0))) * 90.0, 0.0)


func _build_mesh_visual(kind: String, broken: bool = false) -> Node3D:
	var cfg := FURNITURE_CATALOG.get(kind, {}) as Dictionary
	var prefab_id := str(cfg.get("prefab", ""))
	if not broken and not prefab_id.is_empty():
		var p := RigBuilder.build_prefab(prefab_id, true)
		if p.get_child_count() > 0:
			return p
		p.queue_free()

	var root := Node3D.new()
	root.name = "Visual_" + kind
	var mat_name := str(cfg.get("mat", ""))
	var mat: Material = MaterialFactory.get_material(mat_name) if not mat_name.is_empty() else null
	var mesh_list: Array = (["Spike_Trap_Broken"] if (broken and kind == "spike_trap") else (cfg.get("meshes", []) as Array))
	var spawned_any := false
	for idx in range(mesh_list.size()):
		var mn := str(mesh_list[idx])
		var m := AssetRegistry.get_mesh(mn)
		if m == null:
			continue
		var mi := MeshInstance3D.new()
		var mlow := mn.to_lower()
		mi.name = "Lid" if ("top" in mlow) else mn
		mi.mesh = m
		if mlow == "chest_small_top":
			mi.position = Vector3(0.0, 0.48, -0.31)
		elif mlow == "chest_medium_top":
			mi.position = Vector3(0.0, 0.47, -0.30)
		elif mlow == "chest_large_top":
			mi.position = Vector3(0.0, 0.49, -0.33)
		if mat != null:
			for si in range(m.get_surface_count()):
				mi.set_surface_override_material(si, mat)
		root.add_child(mi)
		spawned_any = true
	if not spawned_any:
		var fb := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(1.1, 0.8, 1.1)
		fb.mesh = bm
		fb.position.y = 0.4
		root.add_child(fb)
	return root


func _add_furniture_collider(root: Node3D, vis: Node3D, kind: String, role: String) -> void:
	if role == "trap" or kind == "garden_bed":
		return
	var merged := AABB()
	var has_aabb := false
	var stack: Array[Node] = [vis]
	while not stack.is_empty():
		var cur := stack.pop_back() as Node
		if cur is MeshInstance3D:
			var mi := cur as MeshInstance3D
			if mi.mesh != null:
				var a := mi.transform * mi.get_aabb()
				if a.size.length() > 0.05:
					merged = a if not has_aabb else merged.merge(a)
					has_aabb = true
		for ch in cur.get_children():
			stack.append(ch)
	var sz := Vector3(1.0, 1.1, 0.8)
	var ctr := Vector3(0.0, 0.55, 0.0)
	if has_aabb:
		sz = Vector3(clampf(merged.size.x * 0.90, 0.55, 1.75), clampf(merged.size.y, 0.55, 2.0), clampf(merged.size.z * 0.90, 0.45, 1.75))
		ctr = Vector3(merged.position.x + merged.size.x * 0.5, sz.y * 0.5, merged.position.z + merged.size.z * 0.5)
	var sb := StaticBody3D.new()
	sb.name = "FurnitureCollider"
	sb.collision_layer = 1
	sb.collision_mask = 0
	var cs := CollisionShape3D.new()
	var bs := BoxShape3D.new()
	bs.size = sz
	cs.shape = bs
	cs.position = ctr
	sb.add_child(cs)
	root.add_child(sb)


func _spawn_furniture_node(fid: String) -> void:
	if not furniture.has(fid):
		return
	_despawn_furniture_node(fid)
	var entry := furniture[fid] as Dictionary
	var kind := str(entry["kind"])
	var cfg := FURNITURE_CATALOG.get(kind, {}) as Dictionary
	var role := str(cfg.get("role", "generic"))
	var broken := bool(entry.get("broken", false))

	var root: Node3D = null
	if role == "chest":
		var proxy := ChestProxy.new()
		proxy.name = "Furn_" + fid
		proxy.container_id = fid
		proxy.furniture_id = fid
		proxy.display_name = get_furniture_display_name(kind)
		proxy.owner_system = self
		root = proxy
	else:
		root = Node3D.new()
		root.name = "Furn_" + fid

	var vis := _build_mesh_visual(kind, broken)
	root.add_child(vis)
	_add_furniture_collider(root, vis, kind, role)
	if root is ChestProxy:
		(root as ChestProxy).visual_root = vis

	if role != "trap":
		var ic := InteractableComp.new()
		ic.interact_id = fid
		ic.display_name = get_furniture_display_name(kind)
		ic.radius = 2.2
		ic.ring_radius = 0.9
		ic.meta = {"fid": fid, "kind": kind, "role": role}
		ic.add_to_group("interactables")
		match role:
			"chest":
				ic.interact_kind = "chest"
				var proxy_ref := root as ChestProxy
				ic.interacted.connect(func(actor: Node3D) -> void:
					if actor is PlayerController:
						(actor as PlayerController).start_search(proxy_ref, 0.25)
					else:
						proxy_ref.finish_search(actor)
				)
			"workbench":
				ic.interact_kind = "workbench"
				ic.interacted.connect(func(_actor: Node3D) -> void: workbench_requested.emit(kind, fid))
			"recycler":
				ic.interact_kind = "workbench"
				ic.interacted.connect(func(_actor: Node3D) -> void: recycler_requested.emit(fid))
			"acid_bath":
				ic.interact_kind = "workbench"
				ic.interacted.connect(func(_actor: Node3D) -> void: acid_bath_requested.emit(fid))
			"gunsmith":
				ic.interact_kind = "workbench"
				ic.interacted.connect(func(_actor: Node3D) -> void: gunsmith_requested.emit(fid))
			"radio":
				ic.interact_kind = "radio"
				ic.interacted.connect(func(_actor: Node3D) -> void: radio_requested.emit(fid))
			"shower":
				ic.interact_kind = "workbench"
				ic.interacted.connect(func(actor: Node3D) -> void: shower_requested.emit(fid, actor))
		root.add_child(ic)

	add_child(root)
	_nodes[fid] = root
	_update_node_transform(fid)


func migrate_starter_home_base(home_tiles: Variant = null) -> void:
	if not furniture.is_empty():
		return
	var tiles := _resolve_tiles(home_tiles)
	if tiles.is_empty():
		tiles = BaseBuildSystem.build_authentic_starter_tiles()
	# Exact 1-to-1 Lv.1 APK ruined starter house interactables (verified against 41_inspect_house.png minimap):
	# Campfire outside SW yard clear of wall (-3,0), Small Box inside (-2,-2), Woodworking Bench (-2,-4), Radio (-1,-4).
	var defaults := [
		["campfire", -3, 0, 0],
		["small_box", -2, -2, 1],
		["wood_workbench", -2, -4, 0],
		["radio_station", -1, -4, 0],
	]
	for d in defaults:
		var k := str(d[0])
		var gx := int(d[1])
		var gz := int(d[2])
		var rot := int(d[3])
		if can_place_furniture(k, gx, gz, tiles):
			var fid := place_furniture(k, gx, gz, rot, tiles)
			if k == "small_box" and not fid.is_empty() and furniture.has(fid):
				var fentry := furniture[fid] as Dictionary
				fentry["items"] = [
					{"item_id": "basic_backpack", "count": 1, "durability": 0},
					{"item_id": "water_bottle", "count": 2, "durability": 0},
					{"item_id": "berries", "count": 5, "durability": 0},
					{"item_id": "hatchet", "count": 1, "durability": 50},
					{"item_id": "pickaxe", "count": 1, "durability": 50},
				]
				furniture[fid] = fentry


func to_save_dict() -> Dictionary:
	return {
		"next_id": _next_id,
		"furniture": furniture.duplicate(true),
		"recycler_skills": recycler_skills.duplicate(true),
		"last_station_unix": int(Time.get_unix_time_from_system()),
	}


func from_save_dict(data: Dictionary, apply_offline_catchup: bool = true) -> void:
	for fid in _nodes.keys().duplicate():
		_despawn_furniture_node(str(fid))
	furniture.clear()
	_trap_cooldowns.clear()
	_next_id = maxi(1, int(data.get("next_id", 1)))
	var f_in: Variant = data.get("furniture", {})
	if f_in is Dictionary:
		furniture = (f_in as Dictionary).duplicate(true)
	var rs_in: Variant = data.get("recycler_skills", {})
	recycler_skills = (rs_in as Dictionary).duplicate(true) if (rs_in is Dictionary) else {}
	_ensure_recycler_skills()
	var saved_unix := int(data.get("last_station_unix", int(Time.get_unix_time_from_system())))
	last_station_unix = saved_unix
	if apply_offline_catchup:
		var now_u := int(Time.get_unix_time_from_system())
		var offline_dt := clampf(float(now_u - saved_unix), 0.0, 86400.0)
		if offline_dt > 1.0:
			tick_stations(offline_dt)
	rebuild_visuals()
	furniture_changed.emit()
