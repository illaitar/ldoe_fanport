class_name EndgameVehiclesSystem
extends RefCounted

# Verified IL2CPP RVAs (LDoE 1.55.2 libil2cpp.so):
#   AtvStaticController::get_AtvContainer           RVA 0x4A63710
#   AtvPhysicsController::UpdateWheelPhysics        calls BikeWheelContainer::UpdateWheelPhysics (0x4A59D98)
#   BoatGeneralController::OnInit                   RVA 0x4A61900
#   BoatCollectionStructureController::OnCollectionIsCompleted RVA 0x4BEC800
#   CanArriveOnATVChecker::OnCheck                  RVA 0x6050478
#   CanArriveOnSpeedboatChecker::OnCheck            RVA 0x60505AC
#   TransportDescription::ConsumeFuel               RVA 0x5B825C8

signal vehicle_changed(vehicle_id: String)
signal vehicle_completed(vehicle_id: String, unlocked_locations: Array)

const ATV_MAX_FUEL: float = 200.0
const BOAT_MAX_FUEL: float = 150.0
const FUEL_PER_GASOLINE: float = 25.0
const ATV_TRAVEL_FUEL: float = 28.0
const BOAT_TRAVEL_FUEL: float = 22.0

const ATV_PARTS_EXACT_APK := {
	"atv_transmission": 10,
	"car_battery": 30,
	"gas_cylinder": 30,
	"atv_wheel": 8,
	"steel_plate": 20,
	"engine_parts": 200,
}

const ATV_PARTS_BALANCED := {
	"atv_transmission": 4,
	"car_battery": 8,
	"gas_cylinder": 8,
	"atv_wheel": 4,
	"steel_plate": 10,
	"engine_parts": 30,
}

const BOAT_PARTS_EXACT_APK := {
	"propeller": 6,
	"water_pump": 8,
	"glass": 20,
	"rubber_parts": 30,
	"engine_parts": 40,
}

const BOAT_PARTS_BALANCED := {
	"propeller": 3,
	"water_pump": 4,
	"glass": 10,
	"rubber_parts": 12,
	"engine_parts": 15,
}

const VEHICLE_UNLOCKS := {
	"atv": ["swamp_marsh", "ash_grove"],
	"boat": ["sand_quarry", "dead_island"],
}

const LOCATION_REQUIRED_VEHICLE := {
	"swamp_marsh": "atv",
	"ash_grove": "atv",
	"sand_quarry": "boat",
	"dead_island": "boat",
}

const NEW_ITEMS_SNIPPET := {
	"raw_turkey": {
		"id": "raw_turkey",
		"name": "Тушка индейки",
		"description": "Сырая индейка. Питательный корм для вольера собак (+2.5 ч).",
		"category": "consumable",
		"max_stack": 20,
		"durability": 0,
		"heal_amount": 8,
		"hunger_restore": 15,
		"thirst_restore": 0,
		"slot": "quick_heal",
		"icon_sprite": "food_turkey_raw",
	},
	"dry_food": {
		"id": "dry_food",
		"name": "Сухой корм",
		"description": "Специальный сухой корм для вольера (+12 ч и повышенный шанс редких навыков).",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "dog_food",
	},
	"dog_treat": {
		"id": "dog_treat",
		"name": "Лакомство для собак",
		"description": "Мгновенно восстанавливает +60 выносливости компаньону «Верный друг».",
		"category": "consumable",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "dog_food_energy",
	},
	"dog_enclosure": {
		"id": "dog_enclosure",
		"name": "Вольер для собак",
		"description": "Постройка на базе для выращивания щенков и разведения собак.",
		"category": "furniture",
		"max_stack": 1,
		"durability": 0,
		"icon_sprite": "dog_enclosure",
	},
	"atv_transmission": {
		"id": "atv_transmission",
		"name": "Трансмиссия вездехода",
		"description": "Редкий узел трансмиссии, необходимый для сборки Вездехода.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"icon_sprite": "atv_transmission",
	},
	"car_battery": {
		"id": "car_battery",
		"name": "Аккумулятор",
		"description": "Тяжёлая автомобильная батарея для Вездехода.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "car_battery",
	},
	"gas_cylinder": {
		"id": "gas_cylinder",
		"name": "Газовый баллон",
		"description": "Баллон высокого давления для топливной системы Вездехода.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "gas_bottle",
	},
	"atv_wheel": {
		"id": "atv_wheel",
		"name": "Колесо вездехода",
		"description": "Усиленное болотное колесо для Вездехода.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"icon_sprite": "atv_wheel",
	},
	"propeller": {
		"id": "propeller",
		"name": "Винт",
		"description": "Гребной винт для сборки моторного Катера.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"icon_sprite": "boat_screw",
	},
	"water_pump": {
		"id": "water_pump",
		"name": "Водяной насос",
		"description": "Насос откачки воды для корпуса Катера.",
		"category": "resource",
		"max_stack": 10,
		"durability": 0,
		"icon_sprite": "boat_pump",
	},
	"glass": {
		"id": "glass",
		"name": "Стекло",
		"description": "Закалённое стекло из переплавленного кварца и песка.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_glass",
	},
	"fiberglass": {
		"id": "fiberglass",
		"name": "Стекловолокно",
		"description": "Композитный материал для лодок и высокотехнологичного снаряжения.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_fiberglass",
	},
	"peat": {
		"id": "peat",
		"name": "Торф",
		"description": "Болотный торф. Спрессовывается в долгогорящие топливные брикеты.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_peat",
	},
	"peat_briquette": {
		"id": "peat_briquette",
		"name": "Топливный брикет",
		"description": "Спрессованный торф. Эффективное топливо для плавильни.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_peat_briquette",
	},
	"ash_log": {
		"id": "ash_log",
		"name": "Бревно ясеня",
		"description": "Сверхпрочная болотная древесина для улучшения сундуков и стен.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_wood_3",
	},
	"ash_plank": {
		"id": "ash_plank",
		"name": "Ясеневая доска",
		"description": "Обработанная доска ясеня для топовых стоек и укреплений.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_plank_3",
	},
	"corn": {
		"id": "corn",
		"name": "Кукуруза",
		"description": "Дикая болотная кукуруза. Восстанавливает голод и здоровье.",
		"category": "consumable",
		"max_stack": 20,
		"durability": 0,
		"heal_amount": 15,
		"hunger_restore": 25,
		"thirst_restore": 5,
		"slot": "quick_heal",
		"icon_sprite": "food_corn",
	},
	"quartz": {
		"id": "quartz",
		"name": "Кварц",
		"description": "Кристаллы кварца из песчаного карьера для производства стекла.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_quartz",
	},
	"sand": {
		"id": "sand",
		"name": "Песок",
		"description": "Карьерный песок для бетона и выплавки стекла.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_sand",
	},
	"titanium_ore": {
		"id": "titanium_ore",
		"name": "Титановая руда",
		"description": "Редчайшая руда с Мёртвого острова. Плавится в титановые слитки.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_ore_4",
	},
	"titanium_bar": {
		"id": "titanium_bar",
		"name": "Титановый слиток",
		"description": "Сверхлёгкий и прочный титановый сплав высшего тира.",
		"category": "resource",
		"max_stack": 20,
		"durability": 0,
		"icon_sprite": "res_titanium_alloy_bar",
	},
}

const NEW_RECIPES_SNIPPET := [
	{
		"id": "dog_enclosure",
		"name": "Вольер для собак",
		"description": "Постройка на базе для выращивания щенков и разведения собак.",
		"output_item_id": "dog_enclosure",
		"output_count": 1,
		"category": "base",
		"required_level": 10,
		"bp_cost": 1,
		"ingredients": [
			{"item_id": "pine_plank", "count": 15},
			{"item_id": "iron_bar", "count": 10},
			{"item_id": "rope", "count": 10},
			{"item_id": "nails", "count": 10},
		],
	},
	{
		"id": "dog_treat",
		"name": "Лакомство для собак",
		"description": "Восстанавливает выносливость компаньону «Верный друг».",
		"output_item_id": "dog_treat",
		"output_count": 2,
		"required_level": 12,
		"bp_cost": 1,
		"ingredients": [
			{"item_id": "raw_meat", "count": 2},
			{"item_id": "corn", "count": 1},
		],
	},
	{
		"id": "ash_plank",
		"name": "Ясеневая доска",
		"description": "Обработанная доска ясеня для топовых укреплений.",
		"output_item_id": "ash_plank",
		"output_count": 1,
		"required_level": 24,
		"bp_cost": 1,
		"ingredients": [
			{"item_id": "ash_log", "count": 2},
		],
	},
	{
		"id": "peat_briquette",
		"name": "Топливный брикет",
		"description": "Спрессованный торф для плавильни.",
		"output_item_id": "peat_briquette",
		"output_count": 2,
		"required_level": 22,
		"bp_cost": 1,
		"ingredients": [
			{"item_id": "peat", "count": 3},
		],
	},
	{
		"id": "glass",
		"name": "Стекло",
		"description": "Закалённое стекло из кварца и песка.",
		"output_item_id": "glass",
		"output_count": 2,
		"required_level": 20,
		"bp_cost": 1,
		"ingredients": [
			{"item_id": "sand", "count": 3},
			{"item_id": "quartz", "count": 2},
		],
	},
	{
		"id": "fiberglass",
		"name": "Стекловолокно",
		"description": "Композитный материал для катера и лаборатории.",
		"output_item_id": "fiberglass",
		"output_count": 1,
		"required_level": 24,
		"bp_cost": 2,
		"ingredients": [
			{"item_id": "glass", "count": 2},
			{"item_id": "rubber_parts", "count": 1},
		],
	},
	{
		"id": "titanium_bar",
		"name": "Титановый слиток",
		"description": "Сверхпрочный титановый сплав высшего тира.",
		"output_item_id": "titanium_bar",
		"output_count": 1,
		"required_level": 28,
		"bp_cost": 2,
		"ingredients": [
			{"item_id": "titanium_ore", "count": 4},
			{"item_id": "peat_briquette", "count": 2},
		],
	},
]

const NEW_LOCATIONS_SNIPPET := {
	"swamp_marsh": {
		"id": "swamp_marsh",
		"name": "Болота",
		"kind": "endgame_swamp",
		"biome": "swamp",
		"danger": 3,
		"required_vehicle": "atv",
		"fuel_cost": 28,
		"preview_sprite": "Image_Swamp",
		"desc": "Вязкие топи за рекой (требуется Вездеход). Торф, кукуруза, болотные толстяки и аллигаторы.",
	},
	"ash_grove": {
		"id": "ash_grove",
		"name": "Ясеневая роща",
		"kind": "endgame_ash",
		"biome": "swamp",
		"danger": 3,
		"required_vehicle": "atv",
		"fuel_cost": 28,
		"preview_sprite": "Image_Swamp_Sunken_Forest",
		"desc": "Дремучая роща ясеня в глубине болот (требуется Вездеход). Брёвна ясеня, торф и редкие ящики.",
	},
	"sand_quarry": {
		"id": "sand_quarry",
		"name": "Песчаный карьер",
		"kind": "endgame_quarry",
		"biome": "island",
		"danger": 2,
		"required_vehicle": "boat",
		"fuel_cost": 22,
		"preview_sprite": "Image_Career_Sandy",
		"desc": "Прибрежный островной карьер (требуется Катер). Залежи кварца, песка и деталей катера.",
	},
	"dead_island": {
		"id": "dead_island",
		"name": "Мёртвый остров",
		"kind": "endgame_island",
		"biome": "island",
		"danger": 4,
		"required_vehicle": "boat",
		"fuel_cost": 22,
		"preview_sprite": "Image_DeadIsland",
		"desc": "Смертельно опасный остров за океаном (требуется Катер). Жилы титановой руды, кварц и элитные зомби.",
	},
}

const ENDGAME_ENEMIES_SNIPPET := {
	"swamp_bloater": {
		"id": "swamp_bloater",
		"name": "Болотный толстяк",
		"max_hp": 320,
		"damage": 18,
		"attack_cooldown": 1.45,
		"attack_range": 2.05,
		"move_speed": 2.35,
		"aggro_radius": 8.5,
		"sneak_aggro_mult": 0.45,
		"aoe_damage": 40,
		"aoe_radius": 3.5,
		"aoe_telegraph": 1.0,
		"aoe_cooldown": 4.6,
		"loot_table": "zombie_toxic_fat",
		"rig": "toxic_abomination",
	},
	"island_zombie": {
		"id": "island_zombie",
		"name": "Островной мертвец",
		"max_hp": 140,
		"damage": 15,
		"attack_cooldown": 0.92,
		"attack_range": 1.65,
		"move_speed": 3.45,
		"aggro_radius": 8.5,
		"sneak_aggro_mult": 0.45,
		"loot_table": "zombie_toxic",
		"rig": "fast_biter",
	},
}

var balance_mode: String = "balanced"
var atv_built: bool = false
var atv_parts: Dictionary = {}
var atv_fuel: float = 0.0
var boat_built: bool = false
var boat_parts: Dictionary = {}
var boat_fuel: float = 0.0


func _init() -> void:
	_init_part_maps()


func _init_part_maps() -> void:
	for k in ATV_PARTS_EXACT_APK.keys():
		if not atv_parts.has(k):
			atv_parts[k] = 0
	for k in BOAT_PARTS_EXACT_APK.keys():
		if not boat_parts.has(k):
			boat_parts[k] = 0


func set_balance_mode(mode: String) -> void:
	balance_mode = "exact_apk" if mode == "exact_apk" else "balanced"
	_check_completion("atv")
	_check_completion("boat")


func get_required_parts(vehicle_id: String) -> Dictionary:
	if vehicle_id == "atv":
		return (ATV_PARTS_EXACT_APK if balance_mode == "exact_apk" else ATV_PARTS_BALANCED).duplicate(true)
	if vehicle_id == "boat":
		return (BOAT_PARTS_EXACT_APK if balance_mode == "exact_apk" else BOAT_PARTS_BALANCED).duplicate(true)
	return {}


func get_installed_parts(vehicle_id: String) -> Dictionary:
	_init_part_maps()
	if vehicle_id == "atv":
		return atv_parts.duplicate(true)
	if vehicle_id == "boat":
		return boat_parts.duplicate(true)
	return {}


func is_vehicle_built(vehicle_id: String) -> bool:
	if vehicle_id == "atv":
		return atv_built
	if vehicle_id == "boat":
		return boat_built
	return false


func get_fuel(vehicle_id: String) -> float:
	if vehicle_id == "atv":
		return atv_fuel
	if vehicle_id == "boat":
		return boat_fuel
	return 0.0


func get_max_fuel(vehicle_id: String) -> float:
	return ATV_MAX_FUEL if vehicle_id == "atv" else (BOAT_MAX_FUEL if vehicle_id == "boat" else 100.0)


func get_assembly_progress(vehicle_id: String) -> Dictionary:
	var req := get_required_parts(vehicle_id)
	var cur := get_installed_parts(vehicle_id)
	var done_sum := 0
	var need_sum := 0
	for k in req.keys():
		var n := int(req[k])
		need_sum += n
		done_sum += mini(n, int(cur.get(k, 0)))
	var frac := 1.0 if need_sum <= 0 else clampf(float(done_sum) / float(need_sum), 0.0, 1.0)
	return {
		"installed_total": done_sum,
		"required_total": need_sum,
		"fraction": frac,
		"is_built": is_vehicle_built(vehicle_id),
	}


func install_part(vehicle_id: String, item_id: String, inv: InventoryComp, count: int = 1) -> Dictionary:
	if vehicle_id != "atv" and vehicle_id != "boat":
		return {"ok": false, "reason": "Неизвестный транспорт.", "installed": 0}
	if is_vehicle_built(vehicle_id):
		return {"ok": false, "reason": "Транспорт уже собран.", "installed": 0}
	var req := get_required_parts(vehicle_id)
	if not req.has(item_id):
		return {"ok": false, "reason": "Эта деталь не требуется для сборки.", "installed": 0}
	var parts_map: Dictionary = atv_parts if vehicle_id == "atv" else boat_parts
	var need := int(req[item_id])
	var have_inst := int(parts_map.get(item_id, 0))
	var rem_need := maxi(0, need - have_inst)
	if rem_need <= 0:
		return {"ok": false, "reason": "Эта деталь уже установлена полностью.", "installed": 0}
	if inv == null or count <= 0:
		return {"ok": false, "reason": "Нет инвентаря.", "installed": 0}
	var in_inv := inv.count_item(item_id)
	if in_inv <= 0:
		return {"ok": false, "reason": "Нет нужной детали в инвентаре.", "installed": 0}
	var put := mini(mini(in_inv, rem_need), count)
	inv.remove_item(item_id, put)
	parts_map[item_id] = have_inst + put
	AudioHub.play_sfx("audio_sounds_builder_landing", -3.0)
	var just_built := _check_completion(vehicle_id)
	vehicle_changed.emit(vehicle_id)
	return {
		"ok": true,
		"installed": put,
		"current": int(parts_map[item_id]),
		"required": need,
		"just_built": just_built,
	}


func _check_completion(vehicle_id: String) -> bool:
	if is_vehicle_built(vehicle_id):
		return false
	var req := get_required_parts(vehicle_id)
	var parts_map: Dictionary = atv_parts if vehicle_id == "atv" else boat_parts
	for k in req.keys():
		if int(parts_map.get(k, 0)) < int(req[k]):
			return false
	if vehicle_id == "atv":
		atv_built = true
		atv_fuel = maxf(atv_fuel, 60.0)
		AudioHub.play_sfx("sounds_atv_engine_start", -2.0)
		WorldState.notify_progression_event("assemble_vehicle", "atv", 1)
	else:
		boat_built = true
		boat_fuel = maxf(boat_fuel, 60.0)
		EndgameLocationZone.state["motorboat_built"] = true
		AudioHub.play_sfx("audio_sounds_port_boat", -2.0)
		WorldState.notify_progression_event("assemble_vehicle", "motorboat", 1)
	var unlocks: Array = VEHICLE_UNLOCKS.get(vehicle_id, []) as Array
	vehicle_completed.emit(vehicle_id, unlocks)
	return true


func refuel_vehicle(vehicle_id: String, inv: InventoryComp, item_id: String = "gasoline") -> Dictionary:
	if vehicle_id != "atv" and vehicle_id != "boat":
		return {"ok": false, "reason": "Неизвестный транспорт."}
	var max_f := get_max_fuel(vehicle_id)
	var cur_f := get_fuel(vehicle_id)
	if cur_f >= max_f - 0.01:
		return {"ok": false, "reason": "Бак уже полон."}
	if inv == null or inv.count_item(item_id) <= 0:
		return {"ok": false, "reason": "Нужен бензин в инвентаре."}
	inv.remove_item(item_id, 1)
	var new_f := minf(max_f, cur_f + FUEL_PER_GASOLINE)
	if vehicle_id == "atv":
		atv_fuel = new_f
	else:
		boat_fuel = new_f
	AudioHub.play_sfx("sounds_interface_fuel", -3.0)
	vehicle_changed.emit(vehicle_id)
	return {"ok": true, "fuel": new_f, "max_fuel": max_f}


func can_travel_to(loc_id: String) -> Dictionary:
	if not LOCATION_REQUIRED_VEHICLE.has(loc_id):
		return {"ok": true, "vehicle": "", "fuel_cost": 0.0, "reason": ""}
	var req_v := str(LOCATION_REQUIRED_VEHICLE[loc_id])
	var fcost := ATV_TRAVEL_FUEL if req_v == "atv" else BOAT_TRAVEL_FUEL
	if not is_vehicle_built(req_v):
		var vname := "Вездеход" if req_v == "atv" else "Катер"
		return {"ok": false, "vehicle": req_v, "fuel_cost": fcost, "reason": "Сначала соберите %s!" % vname}
	if get_fuel(req_v) < fcost:
		var vname2 := "Вездехода" if req_v == "atv" else "Катера"
		return {"ok": false, "vehicle": req_v, "fuel_cost": fcost, "reason": "Недостаточно топлива в баке %s (%d/%d)." % [vname2, int(get_fuel(req_v)), int(fcost)]}
	return {"ok": true, "vehicle": req_v, "fuel_cost": fcost, "reason": ""}


func consume_travel_fuel(loc_id: String) -> bool:
	var chk := can_travel_to(loc_id)
	if not bool(chk["ok"]):
		return false
	var req_v := str(chk["vehicle"])
	var fcost := float(chk["fuel_cost"])
	if req_v == "atv":
		atv_fuel = maxf(0.0, atv_fuel - fcost)
		AudioHub.play_sfx("sounds_atv_engine_start", -3.0)
	elif req_v == "boat":
		boat_fuel = maxf(0.0, boat_fuel - fcost)
		AudioHub.play_sfx("audio_sounds_port_boat", -3.0)
	vehicle_changed.emit(req_v)
	return true


func get_unlocked_locations() -> Array[String]:
	var out: Array[String] = []
	if atv_built:
		for l in (VEHICLE_UNLOCKS["atv"] as Array):
			out.append(str(l))
	if boat_built:
		for l in (VEHICLE_UNLOCKS["boat"] as Array):
			out.append(str(l))
	return out


func to_save_dict() -> Dictionary:
	return {
		"balance_mode": balance_mode,
		"atv_built": atv_built,
		"atv_parts": atv_parts.duplicate(true),
		"atv_fuel": atv_fuel,
		"boat_built": boat_built,
		"boat_parts": boat_parts.duplicate(true),
		"boat_fuel": boat_fuel,
	}


func from_save_dict(d: Dictionary) -> void:
	balance_mode = str(d.get("balance_mode", "balanced"))
	atv_built = bool(d.get("atv_built", false))
	boat_built = bool(d.get("boat_built", false))
	atv_fuel = clampf(float(d.get("atv_fuel", 0.0)), 0.0, ATV_MAX_FUEL)
	boat_fuel = clampf(float(d.get("boat_fuel", 0.0)), 0.0, BOAT_MAX_FUEL)
	atv_parts.clear()
	boat_parts.clear()
	var ap: Variant = d.get("atv_parts", {})
	if ap is Dictionary:
		atv_parts = (ap as Dictionary).duplicate(true)
	var bp: Variant = d.get("boat_parts", {})
	if bp is Dictionary:
		boat_parts = (bp as Dictionary).duplicate(true)
	_init_part_maps()


static func register_runtime_configs() -> Dictionary:
	var added_items := 0
	var added_recipes := 0
	var added_locs := 0
	var added_enemies := 0
	if ConfigDB != null:
		for iid in NEW_ITEMS_SNIPPET.keys():
			if not ConfigDB.items.has(iid):
				ConfigDB.items[iid] = (NEW_ITEMS_SNIPPET[iid] as Dictionary).duplicate(true)
				added_items += 1
		var existing_rids: Dictionary = {}
		for r in ConfigDB.recipes:
			existing_rids[str(r.get("id", ""))] = true
		for r_v in NEW_RECIPES_SNIPPET:
			var r := r_v as Dictionary
			var rid := str(r["id"])
			if not existing_rids.has(rid):
				ConfigDB.recipes.append(r.duplicate(true))
				existing_rids[rid] = true
				added_recipes += 1
		for lid in NEW_LOCATIONS_SNIPPET.keys():
			if not ConfigDB.locations.has(lid):
				ConfigDB.locations[lid] = (NEW_LOCATIONS_SNIPPET[lid] as Dictionary).duplicate(true)
				added_locs += 1
		for eid in ENDGAME_ENEMIES_SNIPPET.keys():
			if not ConfigDB.enemies.has(eid):
				ConfigDB.enemies[eid] = (ENDGAME_ENEMIES_SNIPPET[eid] as Dictionary).duplicate(true)
				added_enemies += 1
	return {
		"items": added_items,
		"recipes": added_recipes,
		"locations": added_locs,
		"enemies": added_enemies,
	}


static func spawn_atv_prop(parent: Node3D, pos: Vector3, rot_y_deg: float = 0.0, on_interact: Callable = Callable()) -> Node3D:
	var root := StaticBody3D.new()
	root.name = "ATV_Vehicle"
	root.position = pos
	root.rotation_degrees.y = rot_y_deg
	root.collision_layer = 1
	root.collision_mask = 0

	var parts_loaded := 0
	var atv_pf := RigBuilder.build_prefab("atv_full", true)
	if atv_pf != null and atv_pf.get_child_count() > 0:
		atv_pf.position = Vector3(2.0, -0.05, -2.0)
		parts_loaded = atv_pf.get_child_count()
		root.add_child(atv_pf)
	else:
		if atv_pf != null:
			atv_pf.queue_free()
		for spec in [
			["ATV_Body", "ATV_Genesis"],
			["ATV_RunningGear", "ATV_Module_RunningGear"],
			["ATV_Tracks_Left", "ATV_Tracks"],
			["ATV_Tracks_Right", "ATV_Tracks"],
		]:
			var m := AssetRegistry.get_mesh(str(spec[0]))
			if m == null:
				continue
			parts_loaded += 1
			var mi := MeshInstance3D.new()
			mi.name = str(spec[0])
			mi.mesh = m
			mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
			var mat := MaterialFactory.get_material(str(spec[1]))
			if mat == null:
				mat = MaterialFactory.get_material("ATV_Preview")
			if mat != null:
				for si in range(m.get_surface_count()):
					mi.set_surface_override_material(si, mat)
			root.add_child(mi)

	if parts_loaded == 0:
		var fb := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(2.4, 1.8, 4.6)
		fb.mesh = bm
		fb.position = Vector3(0.0, 0.9, 0.0)
		root.add_child(fb)
	root.set_meta("used_apk_mesh", parts_loaded > 0)
	root.set_meta("apk_parts_count", parts_loaded)

	var col := CollisionShape3D.new()
	var cbox := BoxShape3D.new()
	cbox.size = Vector3(2.5, 1.9, 4.8)
	col.shape = cbox
	col.position = Vector3(0.0, 0.95, 0.0)
	root.add_child(col)

	var ic := InteractableComp.new()
	ic.interact_id = "vehicle_atv"
	ic.interact_kind = "vehicle_atv"
	ic.display_name = AssetRegistry.tr_i2("inventory_stack_view_buildingsite_atv_name", "Вездеход")
	ic.radius = 3.6
	ic.ring_radius = 1.9
	ic.add_to_group("interactables")
	root.add_child(ic)
	if on_interact.is_valid():
		ic.interacted.connect(func(_actor: Node3D) -> void: on_interact.call())

	if parent != null:
		parent.add_child(root)
	return root


static func spawn_boat_prop(parent: Node3D, pos: Vector3, rot_y_deg: float = 0.0, on_interact: Callable = Callable()) -> Node3D:
	var root := StaticBody3D.new()
	root.name = "Motorboat_Vehicle"
	root.position = pos
	root.rotation_degrees.y = rot_y_deg
	root.collision_layer = 1
	root.collision_mask = 0

	var used_apk := false
	var boat_pf := RigBuilder.build_prefab("boat_full", true)
	if boat_pf != null and boat_pf.get_child_count() > 0:
		used_apk = true
		boat_pf.position = Vector3(0.39, 0.34, 0.0)
		root.add_child(boat_pf)
	else:
		if boat_pf != null:
			boat_pf.queue_free()
		var bm := AssetRegistry.get_mesh("boat")
		if bm != null:
			used_apk = true
			var mi := MeshInstance3D.new()
			mi.name = "BoatMesh"
			mi.mesh = bm
			mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
			var mat := MaterialFactory.get_material("Boat")
			if mat == null:
				mat = MaterialFactory.get_material("Boat_Collection")
			if mat != null:
				for si in range(bm.get_surface_count()):
					mi.set_surface_override_material(si, mat)
			root.add_child(mi)
		else:
			var fb := MeshInstance3D.new()
			var box := BoxMesh.new()
			box.size = Vector3(2.2, 1.4, 5.4)
			fb.mesh = box
			fb.position = Vector3(0.0, 0.7, 0.0)
			root.add_child(fb)
	root.set_meta("used_apk_mesh", used_apk)

	var col := CollisionShape3D.new()
	var cbox := BoxShape3D.new()
	cbox.size = Vector3(2.2, 1.5, 5.6)
	col.shape = cbox
	col.position = Vector3(0.0, 0.75, 0.0)
	root.add_child(col)

	var ic := InteractableComp.new()
	ic.interact_id = "vehicle_boat"
	ic.interact_kind = "vehicle_boat"
	ic.display_name = AssetRegistry.tr_i2("inventory_stack_view_buildingsite_speedboat_name", "Катер")
	ic.radius = 3.8
	ic.ring_radius = 1.9
	ic.add_to_group("interactables")
	root.add_child(ic)
	if on_interact.is_valid():
		ic.interacted.connect(func(_actor: Node3D) -> void: on_interact.call())

	if parent != null:
		parent.add_child(root)
	return root


static func build_endgame_biome(
	zone_node: Node3D,
	loc_id: String,
	player: PlayerController,
	vfx: VfxPool,
	nav_grid: NavGrid
) -> Dictionary:
	register_runtime_configs()
	var rng := RandomNumberGenerator.new()
	rng.seed = loc_id.hash() + 55155

	var spawn_pos := Vector3(0.0, 0.0, 17.5)
	if nav_grid != null:
		nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)

	var is_swamp := (loc_id == "swamp_marsh" or loc_id == "ash_grove")
	var ground := _make_biome_ground(loc_id, 60.0)
	zone_node.add_child(ground)

	var harvestables: Array[Node3D] = []
	var enemies: Array[Node3D] = []
	var chests: Array[Node3D] = []
	var mud_zones: Array[Dictionary] = []
	var apk_meshes_used := 0

	var used: Array[Vector2] = [Vector2(spawn_pos.x, spawn_pos.z)]
	var pick_spot := func(min_sep: float) -> Vector3:
		for _t in range(28):
			var pt := Vector2(rng.randf_range(-19.5, 19.5), rng.randf_range(-19.5, 13.5))
			var ok := true
			for u in used:
				if u.distance_to(pt) < min_sep:
					ok = false
					break
			if ok:
				used.append(pt)
				return Vector3(pt.x, 0.0, pt.y)
		return Vector3(rng.randf_range(-17.0, 17.0), 0.0, rng.randf_range(-17.0, 11.0))

	var vehicle_prop: Node3D = null
	if is_swamp:
		vehicle_prop = spawn_atv_prop(zone_node, Vector3(-5.2, 0.0, 18.2), 18.0)
		apk_meshes_used += int(vehicle_prop.get_meta("apk_parts_count", 0))
	else:
		var pier := _spawn_static_apk_mesh(zone_node, "Islands_pier", "Boat_Collection", Vector3(-6.0, 0.0, 20.5), 0.0)
		if pier != null:
			apk_meshes_used += 1
		vehicle_prop = spawn_boat_prop(zone_node, Vector3(-5.5, 0.0, 18.4), -12.0)
		if bool(vehicle_prop.get_meta("used_apk_mesh", false)):
			apk_meshes_used += 1

	match loc_id:
		"swamp_marsh":
			apk_meshes_used += _populate_swamp_scenery(zone_node, rng, mud_zones, 6)
			for pair in [
				["peat", 9, 2.8],
				["corn", 8, 2.2],
				["ash_tree", 6, 3.0],
			]:
				for i in range(int(pair[1])):
					var hn := _spawn_endgame_harvestable(zone_node, str(pair[0]), pick_spot.call(float(pair[2])), rng.randf() * TAU, vfx)
					harvestables.append(hn)
					if bool(hn.get_meta("used_apk_mesh", false)):
						apk_meshes_used += 1
			for ai in range(3):
				var al := _spawn_alligator_enemy(zone_node, "swamp_alligator_%d" % ai, pick_spot.call(4.5), player, nav_grid, vfx, ai == 2)
				enemies.append(al)
				if bool(al.get_meta("used_apk_mesh", false)):
					apk_meshes_used += 1
			for zi in range(5):
				var en := EnemyController.new()
				en.setup("swamp_bloater" if zi < 3 else "toxic_spitter", "swamp_z_%d" % zi, -1, player, nav_grid, vfx, false)
				en.position = pick_spot.call(4.0)
				zone_node.add_child(en)
				enemies.append(en)
			for ci in range(3):
				var ch := _spawn_endgame_chest(zone_node, "swamp_chest_%d" % ci, "Болотный ящик", pick_spot.call(3.8), _roll_endgame_chest_loot("swamp_marsh", rng), true)
				chests.append(ch)
				if bool(ch.get_meta("used_apk_mesh", false)):
					apk_meshes_used += 1

		"ash_grove":
			apk_meshes_used += _populate_swamp_scenery(zone_node, rng, mud_zones, 4)
			for pair in [
				["ash_tree", 14, 2.8],
				["peat", 6, 2.6],
				["corn", 5, 2.2],
			]:
				for i in range(int(pair[1])):
					var hn := _spawn_endgame_harvestable(zone_node, str(pair[0]), pick_spot.call(float(pair[2])), rng.randf() * TAU, vfx)
					harvestables.append(hn)
					if bool(hn.get_meta("used_apk_mesh", false)):
						apk_meshes_used += 1
			for ai in range(2):
				var al := _spawn_alligator_enemy(zone_node, "ash_alligator_%d" % ai, pick_spot.call(4.5), player, nav_grid, vfx, ai == 1)
				enemies.append(al)
				if bool(al.get_meta("used_apk_mesh", false)):
					apk_meshes_used += 1
			for zi in range(6):
				var en := EnemyController.new()
				en.setup("swamp_bloater" if zi % 2 == 0 else "toxic_abomination", "ash_z_%d" % zi, -1, player, nav_grid, vfx, false)
				en.position = pick_spot.call(4.0)
				zone_node.add_child(en)
				enemies.append(en)
			for ci in range(4):
				var ch := _spawn_endgame_chest(zone_node, "ash_chest_%d" % ci, "Ящик Ясеневой рощи", pick_spot.call(3.8), _roll_endgame_chest_loot("ash_grove", rng), true)
				chests.append(ch)
				if bool(ch.get_meta("used_apk_mesh", false)):
					apk_meshes_used += 1

		"sand_quarry":
			for pair in [
				["quartz", 10, 2.6],
				["sand", 10, 2.5],
			]:
				for i in range(int(pair[1])):
					var hn := _spawn_endgame_harvestable(zone_node, str(pair[0]), pick_spot.call(float(pair[2])), rng.randf() * TAU, vfx)
					harvestables.append(hn)
					if bool(hn.get_meta("used_apk_mesh", false)):
						apk_meshes_used += 1
			for zi in range(6):
				var en := EnemyController.new()
				en.setup("island_zombie" if zi < 4 else "floater_bloater", "quarry_z_%d" % zi, -1, player, nav_grid, vfx, false)
				en.position = pick_spot.call(4.0)
				zone_node.add_child(en)
				enemies.append(en)
			for ci in range(3):
				var ch := _spawn_endgame_chest(zone_node, "quarry_chest_%d" % ci, "Ящик карьера", pick_spot.call(3.8), _roll_endgame_chest_loot("sand_quarry", rng), false)
				chests.append(ch)

		"dead_island", _:
			for pair in [
				["titanium", 10, 2.8],
				["quartz", 7, 2.6],
				["sand", 5, 2.5],
			]:
				for i in range(int(pair[1])):
					var hn := _spawn_endgame_harvestable(zone_node, str(pair[0]), pick_spot.call(float(pair[2])), rng.randf() * TAU, vfx)
					harvestables.append(hn)
					if bool(hn.get_meta("used_apk_mesh", false)):
						apk_meshes_used += 1
			for zi in range(7):
				var etype := "island_zombie" if zi < 3 else ("toxic_abomination" if zi < 5 else "frenzied_giant")
				var en := EnemyController.new()
				en.setup(etype, "island_z_%d" % zi, -1, player, nav_grid, vfx, false)
				en.position = pick_spot.call(4.2)
				zone_node.add_child(en)
				enemies.append(en)
			for ci in range(4):
				var ch := _spawn_endgame_chest(zone_node, "dead_island_chest_%d" % ci, "Титановый схрон острова", pick_spot.call(3.8), _roll_endgame_chest_loot("dead_island", rng), false)
				chests.append(ch)

	if not mud_zones.is_empty():
		var monitor := MudSlowMonitor.new()
		monitor.setup(player, mud_zones)
		zone_node.add_child(monitor)

	return {
		"spawn_pos": spawn_pos,
		"loc_id": loc_id,
		"harvestables": harvestables,
		"enemies": enemies,
		"chests": chests,
		"mud_zones": mud_zones,
		"vehicle_prop": vehicle_prop,
		"apk_meshes_used": apk_meshes_used,
	}


static func _make_biome_ground(loc_id: String, size_m: float) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	mi.name = "BiomeGround_" + loc_id
	var pm := PlaneMesh.new()
	pm.size = Vector2(size_m, size_m)
	mi.mesh = pm
	var mat_name := "Water_Swamp" if loc_id == "swamp_marsh" else ("GroundGlobalSwamp01" if loc_id == "ash_grove" else ("quarry_sand" if loc_id == "sand_quarry" else "TerrainSandIsland"))
	var mat := MaterialFactory.get_material(mat_name)
	if mat == null:
		var sm := StandardMaterial3D.new()
		if loc_id == "swamp_marsh":
			sm.albedo_color = Color(0.20, 0.25, 0.16)
		elif loc_id == "ash_grove":
			sm.albedo_color = Color(0.24, 0.27, 0.19)
		elif loc_id == "sand_quarry":
			sm.albedo_color = Color(0.68, 0.60, 0.44)
		else:
			sm.albedo_color = Color(0.42, 0.41, 0.36)
		sm.roughness = 0.94
		mat = sm
	mi.material_override = mat
	return mi


static func _populate_swamp_scenery(zone_node: Node3D, rng: RandomNumberGenerator, mud_zones: Array[Dictionary], puddle_count: int) -> int:
	var used_apk := 0
	var shack := _spawn_static_apk_mesh(zone_node, "swamp_shack_01", "swamp_shack_wall", Vector3(11.5, 0.0, -10.5), -25.0)
	if shack != null:
		used_apk += 1
	for i in range(puddle_count):
		var px := -12.0 + float(i % 3) * 11.5 + rng.randf_range(-1.8, 1.8)
		var pz := -8.0 + float(i / 3) * 12.0 + rng.randf_range(-1.8, 1.8)
		var pos := Vector3(px, 0.02, pz)
		var rad := 3.1
		var pnode := _spawn_static_apk_mesh(zone_node, "puddle_full" if i % 2 == 0 else "puddle_water", "Water_Puddle_Swamp", pos, rng.randf() * 360.0)
		if pnode != null:
			used_apk += 1
		mud_zones.append({"pos": pos, "radius": rad, "slow_mult": 0.55})
	for _r in range(10):
		var rpos := Vector3(rng.randf_range(-19.0, 19.0), 0.0, rng.randf_range(-19.0, 14.0))
		var reed := _spawn_static_apk_mesh(zone_node, "sync_reed" if rng.randf() < 0.5 else "swamp_fern_a", "Swamp_Reed", rpos, rng.randf() * 360.0)
		if reed != null:
			used_apk += 1
	for _h in range(3):
		var hpos := Vector3(rng.randf_range(-18.0, 18.0), 0.0, rng.randf_range(-18.0, -4.0))
		var huge := _spawn_static_apk_mesh(zone_node, "Tree_Swamp_Huge", "Tree_Swamp_Huge", hpos, rng.randf() * 360.0)
		if huge != null:
			used_apk += 1
	return used_apk


static func _spawn_static_apk_mesh(parent: Node3D, mesh_name: String, mat_name: String, pos: Vector3, rot_y: float) -> MeshInstance3D:
	var m := AssetRegistry.get_mesh(mesh_name)
	if m == null:
		return null
	var mi := MeshInstance3D.new()
	mi.mesh = m
	mi.position = pos
	mi.rotation_degrees.y = rot_y
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
	var mat := MaterialFactory.get_material(mat_name)
	if mat != null:
		for si in range(m.get_surface_count()):
			mi.set_surface_override_material(si, mat)
	parent.add_child(mi)
	return mi


static func _spawn_endgame_harvestable(parent: Node3D, kind: String, pos: Vector3, rot_y: float, vfx: VfxPool) -> Node3D:
	var hn := EndgameHarvestNode.new()
	hn.setup(kind, vfx)
	hn.position = pos
	hn.rotation.y = rot_y
	parent.add_child(hn)
	return hn


static func _spawn_alligator_enemy(
	parent: Node3D,
	uid: String,
	pos: Vector3,
	player: PlayerController,
	nav_grid: NavGrid,
	vfx: VfxPool,
	elite: bool = false
) -> Node3D:
	var al := SwampAlligatorController.new()
	al.position = pos
	parent.add_child(al)
	al.setup(uid, player, nav_grid, vfx, elite)
	return al


static func _spawn_endgame_chest(parent: Node3D, cid: String, label: String, pos: Vector3, loot_items: Array[Dictionary], use_swamp_mesh: bool) -> LootContainer:
	var lc := LootContainer.new()
	lc.setup(cid, label, "" if use_swamp_mesh else "crate", "red_crate", -1, 1.2)
	lc.set_loot_items(loot_items)
	lc.position = pos
	var used_apk := false
	if use_swamp_mesh:
		var m := AssetRegistry.get_mesh("swamp_chest_box")
		if m != null:
			used_apk = true
			var mi := MeshInstance3D.new()
			mi.mesh = m
			mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
			var mat := MaterialFactory.get_material("Peat")
			if mat != null:
				for si in range(m.get_surface_count()):
					mi.set_surface_override_material(si, mat)
			lc.add_child(mi)
	lc.set_meta("used_apk_mesh", used_apk)
	parent.add_child(lc)
	return lc


static func _roll_endgame_chest_loot(loc_id: String, rng: RandomNumberGenerator) -> Array[Dictionary]:
	match loc_id:
		"swamp_marsh":
			return [
				{"item_id": "peat", "count": rng.randi_range(3, 6), "durability": 0},
				{"item_id": "corn", "count": rng.randi_range(2, 4), "durability": 0},
				{"item_id": "car_battery", "count": 1, "durability": 0},
				{"item_id": "gas_cylinder", "count": 1, "durability": 0},
				{"item_id": "dog_treat", "count": 2, "durability": 0},
			]
		"ash_grove":
			return [
				{"item_id": "ash_log", "count": rng.randi_range(3, 6), "durability": 0},
				{"item_id": "peat_briquette", "count": rng.randi_range(2, 4), "durability": 0},
				{"item_id": "atv_wheel", "count": 1, "durability": 0},
				{"item_id": "steel_plate", "count": rng.randi_range(1, 3), "durability": 0},
			]
		"sand_quarry":
			return [
				{"item_id": "quartz", "count": rng.randi_range(3, 6), "durability": 0},
				{"item_id": "sand", "count": rng.randi_range(4, 8), "durability": 0},
				{"item_id": "glass", "count": rng.randi_range(2, 4), "durability": 0},
				{"item_id": "propeller", "count": 1, "durability": 0},
				{"item_id": "water_pump", "count": 1, "durability": 0},
			]
		_:
			return [
				{"item_id": "titanium_ore", "count": rng.randi_range(3, 6), "durability": 0},
				{"item_id": "titanium_bar", "count": rng.randi_range(1, 2), "durability": 0},
				{"item_id": "fiberglass", "count": rng.randi_range(2, 3), "durability": 0},
				{"item_id": "c4_explosive", "count": 1, "durability": 0},
				{"item_id": "dog_treat", "count": 2, "durability": 0},
			]


class EndgameHarvestNode extends StaticBody3D:
	var resource_kind: String = "peat"
	var required_tool: String = ""
	var required_tool_tier: int = 1
	var yield_item: String = "peat"
	var yield_per_hit: int = 1
	var hits_left: int = 3
	var swing_time: float = 0.85
	var depleted: bool = false

	var _visual_full: Node3D = null
	var _visual_empty: Node3D = null
	var _interact: InteractableComp = null
	var _vfx: VfxPool = null

	func setup(kind: String, vfx: VfxPool) -> void:
		resource_kind = kind
		_vfx = vfx
		collision_layer = 16
		collision_mask = 0

		var full_mesh := "Peat_Resource_1"
		var empty_mesh := ""
		var mat_name := "Peat"
		var disp := "Торф"
		var col_r := 0.0
		match kind:
			"ash_tree":
				full_mesh = "Swamp_Tree_Trunk_Dark_01"
				empty_mesh = "Swamp_Tree_Stump_Dark_01"
				mat_name = "Swamp_Tree_Weak_Infected"
				required_tool = "hatchet"
				required_tool_tier = 2
				yield_item = "ash_log"
				yield_per_hit = 1
				hits_left = 4
				swing_time = 0.95
				disp = "Ясень"
				col_r = 0.55
			"peat":
				full_mesh = "Peat_Resource_1"
				empty_mesh = "Peat_Resource_2"
				mat_name = "Peat"
				required_tool = ""
				yield_item = "peat"
				yield_per_hit = 2
				hits_left = 2
				swing_time = 0.80
				disp = "Залежь торфа"
				col_r = 0.0
			"corn":
				full_mesh = "Corn_01"
				mat_name = "Farm_Corn"
				required_tool = ""
				yield_item = "corn"
				yield_per_hit = 2
				hits_left = 1
				swing_time = 0.55
				disp = "Кукуруза"
				col_r = 0.0
			"quartz":
				full_mesh = "Resource_Quartz_Full"
				empty_mesh = "Resource_Quartz_Split"
				mat_name = "Quartz_Resource"
				required_tool = "pickaxe"
				required_tool_tier = 2
				yield_item = "quartz"
				yield_per_hit = 1
				hits_left = 3
				swing_time = 0.95
				disp = "Кварц"
				col_r = 0.60
			"sand":
				full_mesh = "Peat_Resource_2"
				mat_name = "Sand_Pile"
				required_tool = ""
				yield_item = "sand"
				yield_per_hit = 2
				hits_left = 2
				swing_time = 0.70
				disp = "Куча песка"
				col_r = 0.0
			"titanium":
				full_mesh = "Titanium_ore_big"
				empty_mesh = "titanium_ore_small_cut"
				mat_name = "Titanium_Lode_Item"
				required_tool = "pickaxe"
				required_tool_tier = 2
				yield_item = "titanium_ore"
				yield_per_hit = 1
				hits_left = 4
				swing_time = 1.05
				disp = "Титановая руда"
				col_r = 0.65

		var used_apk := false
		var fm := AssetRegistry.get_mesh(full_mesh)
		var fmi := MeshInstance3D.new()
		fmi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		if fm != null:
			used_apk = true
			fmi.mesh = fm
			var mat := MaterialFactory.get_material(mat_name)
			if mat != null:
				for si in range(fm.get_surface_count()):
					fmi.set_surface_override_material(si, mat)
		else:
			var bm := BoxMesh.new()
			bm.size = Vector3(0.9, 1.2, 0.9)
			fmi.mesh = bm
			fmi.position = Vector3(0.0, 0.6, 0.0)
		_visual_full = fmi
		add_child(_visual_full)
		set_meta("used_apk_mesh", used_apk)

		if not empty_mesh.is_empty():
			var em := AssetRegistry.get_mesh(empty_mesh)
			if em != null:
				var emi := MeshInstance3D.new()
				emi.mesh = em
				var mat2 := MaterialFactory.get_material(mat_name)
				if mat2 != null:
					for si in range(em.get_surface_count()):
						emi.set_surface_override_material(si, mat2)
				emi.visible = false
				_visual_empty = emi
				add_child(_visual_empty)

		if col_r > 0.0:
			collision_layer = 1
			var cs := CollisionShape3D.new()
			var cyl := CylinderShape3D.new()
			cyl.radius = col_r
			cyl.height = 2.0
			cs.shape = cyl
			cs.position = Vector3(0.0, 1.0, 0.0)
			add_child(cs)

		_interact = InteractableComp.new()
		_interact.interact_kind = "resource"
		_interact.display_name = disp
		_interact.radius = 2.3
		_interact.ring_radius = maxf(0.80, col_r + 0.35)
		_interact.add_to_group("interactables")
		add_child(_interact)
		_interact.interacted.connect(func(actor: Node3D) -> void:
			if actor is PlayerController:
				(actor as PlayerController).start_harvest(self)
		)

	func apply_hit(player: PlayerController) -> bool:
		if depleted or player == null:
			return false
		if not player.inventory.can_add_item(yield_item, yield_per_hit):
			EventBus.toast_requested.emit("Инвентарь полон!")
			return false
		if not required_tool.is_empty():
			if not player.equipment.consume_tool_durability(required_tool, player.inventory, 1, required_tool_tier):
				var label := ("железный топор" if required_tool_tier >= 2 else "топор") if required_tool == "hatchet" else ("железная кирка" if required_tool_tier >= 2 else "кирка")
				EventBus.toast_requested.emit("Нужен %s!" % label)
				return false
		hits_left -= 1
		var qty := yield_per_hit
		if WorldState.perks != null:
			if resource_kind == "ash_tree" and randf() < WorldState.perks.get_wood_bonus_chance():
				qty += 1
			elif resource_kind in ["quartz", "titanium"] and randf() < WorldState.perks.get_ore_bonus_chance():
				qty += 1
		var added := player.inventory.add_item(yield_item, qty)
		if added > 0:
			var def := ConfigDB.get_item(yield_item)
			EventBus.floating_delta_requested.emit("+%d %s" % [added, str(def.get("name", yield_item))], false)
			WorldState.add_xp(18)
		if _vfx != null:
			_vfx.spawn_debris(global_position, Color(0.45, 0.42, 0.32))
		var sfx := "sounds_tools_shovel_digging_swamp1" if resource_kind in ["peat", "sand"] else "sounds_loot_stone_wood_open"
		AudioHub.play_sfx(sfx, -4.0)
		if hits_left <= 0:
			depleted = true
			_interact.enabled = false
			if _visual_empty != null:
				_visual_full.visible = false
				_visual_empty.visible = true
			else:
				_visual_full.visible = false
				collision_layer = 0
		return true


class SwampAlligatorController extends CharacterBody3D:
	var enemy_uid: String = ""
	var display_name: String = "Болотный аллигатор"
	var enemy_name: String = "Болотный аллигатор"
	var health: HealthComp = null
	var player_ref: PlayerController = null
	var nav_grid: NavGrid = null
	var vfx_pool: VfxPool = null
	var damage: int = 22
	var move_speed: float = 3.2
	var aggro_range: float = 8.0
	var attack_range: float = 1.75
	var _attack_cd: float = 0.0
	var _dead: bool = false
	var _aggroed: bool = false
	var _corpse_loot: Array[Dictionary] = []
	var _corpse_interact: InteractableComp = null
	var _visual: Node3D = null
	var _col: CollisionShape3D = null

	func setup(uid: String, p_player: PlayerController, p_nav: NavGrid, p_vfx: VfxPool, elite: bool = false) -> void:
		enemy_uid = uid
		player_ref = p_player
		nav_grid = p_nav
		vfx_pool = p_vfx
		display_name = "Элитный аллигатор" if elite else "Болотный аллигатор"
		enemy_name = display_name
		name = "Alligator_" + uid
		damage = 30 if elite else 22
		move_speed = 3.6 if elite else 3.2

		health = HealthComp.new()
		health.max_hp = 260 if elite else 180
		health.hp = health.max_hp
		add_child(health)
		health.died.connect(_on_died)

		physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
		collision_layer = 8
		collision_mask = 1 | 2
		_col = CollisionShape3D.new()
		var cap := CapsuleShape3D.new()
		cap.radius = 0.55
		cap.height = 1.2
		_col.shape = cap
		_col.position = Vector3(0.0, 0.5, 0.0)
		add_child(_col)

		var mname := "Alligator_Elite" if elite else "Alligator_Common"
		var mat_name := "Alligator_elite" if elite else "alligator"
		var m := AssetRegistry.get_mesh(mname)
		var mi := MeshInstance3D.new()
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		if m != null:
			mi.mesh = m
			var mat := MaterialFactory.get_material(mat_name)
			if mat != null:
				for si in range(m.get_surface_count()):
					mi.set_surface_override_material(si, mat)
			set_meta("used_apk_mesh", true)
		else:
			var bm := BoxMesh.new()
			bm.size = Vector3(0.8, 0.45, 2.2)
			mi.mesh = bm
			mi.position = Vector3(0.0, 0.25, 0.0)
			set_meta("used_apk_mesh", false)
		_visual = mi
		add_child(mi)
		add_to_group("enemies")

	func is_alive_enemy() -> bool:
		return not _dead and health != null and health.is_alive()

	func is_unaware() -> bool:
		return not _aggroed and not _dead

	func get_hp_ratio() -> float:
		if health == null or health.max_hp <= 0:
			return 0.0
		return clampf(float(health.hp) / float(health.max_hp), 0.0, 1.0)

	func alert_from_noise(_origin: Vector3) -> void:
		if is_alive_enemy():
			_aggroed = true

	func receive_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
		if not is_alive_enemy():
			return 0
		_aggroed = true
		return health.apply_damage(raw_dmg, 8.0, is_crit, attacker, false, armor_pen)

	func take_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
		return receive_damage(raw_dmg, is_crit, attacker, armor_pen)

	func _physics_process(delta: float) -> void:
		if _dead or not is_instance_valid(player_ref) or player_ref.state == PlayerController.State.DEAD:
			return
		_attack_cd = maxf(0.0, _attack_cd - delta)
		var to_p := player_ref.global_position - global_position
		to_p.y = 0.0
		var dist := to_p.length()
		if not _aggroed and dist <= aggro_range:
			_aggroed = true
		if not _aggroed:
			velocity = Vector3.ZERO
			return
		if dist <= attack_range:
			velocity = Vector3.ZERO
			if to_p.length_squared() > 0.001:
				rotation.y = lerp_angle(rotation.y, atan2(to_p.x, to_p.z), minf(1.0, 10.0 * delta))
			if _attack_cd <= 0.0:
				_attack_cd = 1.25
				AudioHub.play_sfx("sounds_boss_alligator_attack_bite_01", -3.0)
				player_ref.receive_enemy_hit(damage, false, self)
				if vfx_pool != null:
					vfx_pool.spawn_blood(player_ref.global_position)
		else:
			var dir := to_p.normalized()
			velocity = dir * move_speed
			move_and_slide()
			global_position.y = 0.0
			rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 10.0 * delta))

	func _on_died(_killer: Node) -> void:
		_dead = true
		velocity = Vector3.ZERO
		if _col != null:
			_col.disabled = true
		if _visual != null:
			_visual.rotation_degrees.z = 90.0
		WorldState.add_xp(85)
		_corpse_loot = [
			{"item_id": "raw_meat", "count": 3, "durability": 0},
			{"item_id": "raw_hide", "count": 3, "durability": 0},
		]
		_corpse_interact = InteractableComp.new()
		_corpse_interact.interact_id = "alligator_corpse_" + enemy_uid
		_corpse_interact.interact_kind = "corpse"
		_corpse_interact.display_name = display_name
		_corpse_interact.radius = 2.2
		_corpse_interact.ring_radius = 0.9
		_corpse_interact.meta = {"corpse": self}
		_corpse_interact.add_to_group("interactables")
		add_child(_corpse_interact)
		_corpse_interact.interacted.connect(func(actor: Node3D) -> void:
			if actor is PlayerController:
				(actor as PlayerController).start_search(self, 0.45)
		)

	func get_loot_items() -> Array[Dictionary]:
		return _corpse_loot

	func set_loot_items(items: Array[Dictionary]) -> void:
		_corpse_loot = items
		if _corpse_loot.is_empty() and _corpse_interact != null:
			_corpse_interact.enabled = false

	func finish_search(_actor: Node3D) -> void:
		EventBus.modal_opened.emit("loot_corpse:" + str(get_instance_id()))


class MudSlowMonitor extends Node:
	var player_ref: PlayerController = null
	var zones: Array[Dictionary] = []
	var player_in_mud: bool = false
	var _step_sfx_cd: float = 0.0

	func setup(p_player: PlayerController, p_zones: Array[Dictionary]) -> void:
		name = "MudSlowMonitor"
		player_ref = p_player
		zones = p_zones

	func check_position_in_mud(pos: Vector3) -> bool:
		for z in zones:
			var zp := z["pos"] as Vector3
			var rad := float(z["radius"])
			if Vector2(pos.x - zp.x, pos.z - zp.z).length() <= rad:
				return true
		return false

	func _physics_process(delta: float) -> void:
		_step_sfx_cd = maxf(0.0, _step_sfx_cd - delta)
		if not is_instance_valid(player_ref) or player_ref.state == PlayerController.State.DEAD:
			return
		var in_mud := check_position_in_mud(player_ref.global_position)
		player_in_mud = in_mud
		player_ref.set_meta("in_swamp_mud", in_mud)
		if in_mud:
			if WorldState.perks != null:
				WorldState.perks.apply_effect("slow", 0.35, 1)
			if player_ref.velocity.length() > 0.35 and _step_sfx_cd <= 0.0:
				_step_sfx_cd = 0.55
				AudioHub.play_sfx("sounds_character_footsteps_deepwater1", -8.0)
