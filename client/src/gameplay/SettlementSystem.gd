class_name SettlementSystem
extends RefCounted
## Authentic LDoE Settlement (Поселение): 6 upgradable buildings (Lv.1..4), Power/Water utility balance,
## 24h wall-clock Daily Loot Collector, and 3-Region x 40-Stage Mercenary Expeditions.
## Mirrors APK IL2CPP logic:
##   PlumbingSourceLocationBehaviourController::OnPipeStatusChanged (RVA 0x5D4BCE4),
##   WaterConsumersBehaviourController::UpdateSourceChains (RVA 0x5D4D738),
##   ProducingBehaviourController::OnUpdate (RVA 0x5D4BF24),
##   ProducingLocationComponent::ChangeProduced (RVA 0x5D34B00),
##   BattlerModel::GetTimerInfo (RVA 0x8BFA544),
##   GearScoreCalculator::CalculateGearScoreSingle (RVA 0x8BF54A4),
##   GearScoreCalculator::CalculateGearScorePack (RVA 0x8BF4AEC),
##   GearScoreCalculator::CalculateAdditionPackBuffRules (RVA 0x8BF55C4),
##   MercenaryGearScoreDescription::GetGearScore (RVA 0x8B90090).

signal building_upgraded(building_id: String, new_level: int)
signal daily_loot_claimed(items: Array[Dictionary])
signal mercenary_updated(merc_id: String)
signal expedition_finished(result: Dictionary)
signal state_changed()

const MAX_BUILDING_LEVEL: int = 4
const DAILY_LOOT_INTERVAL_SEC: int = 24 * 3600
const MAX_EXPEDITION_STAGE: int = 40

const BUILDING_ORDER: Array[String] = [
	"headquarters", "substation", "barracks", "woodshop", "foundry", "workshop",
]

const BUILDINGS := {
	"headquarters": {
		"name": "Штаб",
		"role": "Лимит уровней цехов и казармы (кроме Подстанции), открытие регионов экспедиций",
		"power_prod": [0, 0, 0, 0],
		"water_prod": [0, 0, 0, 0],
		"power_use": [1, 2, 3, 4],
		"water_use": [1, 2, 3, 4],
		"upgrade_costs": {
			2: [{"item_id": "pine_plank", "count": 12}, {"item_id": "iron_bar", "count": 8}, {"item_id": "bolts", "count": 8}],
			3: [{"item_id": "oak_plank", "count": 14}, {"item_id": "iron_plate", "count": 10}, {"item_id": "duct_tape", "count": 10}],
			4: [{"item_id": "oak_plank", "count": 20}, {"item_id": "steel_plate", "count": 8}, {"item_id": "factory_parts", "count": 6}],
		},
	},
	"substation": {
		"name": "Подстанция и Водокачка",
		"role": "Выработка электроэнергии и подача воды по трубам Поселения",
		"power_prod": [10, 22, 36, 56],
		"water_prod": [10, 22, 36, 56],
		"power_use": [0, 0, 0, 0],
		"water_use": [0, 0, 0, 0],
		"upgrade_costs": {
			2: [{"item_id": "iron_bar", "count": 10}, {"item_id": "rubber_parts", "count": 6}, {"item_id": "bolts", "count": 10}],
			3: [{"item_id": "copper_bar", "count": 10}, {"item_id": "aluminium_bar", "count": 10}, {"item_id": "transistor", "count": 8}],
			4: [{"item_id": "steel_bar", "count": 10}, {"item_id": "copper_bar", "count": 14}, {"item_id": "engine_parts", "count": 6}],
		},
	},
	"barracks": {
		"name": "Казарма",
		"role": "Лимит уровня наёмников (ур.×10) и размер отряда (2→4 бойца)",
		"power_prod": [0, 0, 0, 0],
		"water_prod": [0, 0, 0, 0],
		"power_use": [1, 2, 3, 4],
		"water_use": [1, 2, 3, 4],
		"upgrade_costs": {
			2: [{"item_id": "pine_plank", "count": 10}, {"item_id": "cloth", "count": 12}, {"item_id": "nails", "count": 8}],
			3: [{"item_id": "oak_plank", "count": 12}, {"item_id": "leather", "count": 10}, {"item_id": "iron_plate", "count": 8}],
			4: [{"item_id": "oak_plank", "count": 16}, {"item_id": "steel_bar", "count": 8}, {"item_id": "carbon_fiber", "count": 4}],
		},
	},
	"woodshop": {
		"name": "Лесопилка",
		"role": "Ежедневная добыча сосновых и дубовых досок",
		"power_prod": [0, 0, 0, 0],
		"water_prod": [0, 0, 0, 0],
		"power_use": [2, 4, 7, 11],
		"water_use": [1, 3, 5, 8],
		"upgrade_costs": {
			2: [{"item_id": "wood_log", "count": 20}, {"item_id": "iron_bar", "count": 8}, {"item_id": "nails", "count": 10}],
			3: [{"item_id": "pine_plank", "count": 20}, {"item_id": "iron_plate", "count": 10}, {"item_id": "bolts", "count": 12}],
			4: [{"item_id": "oak_plank", "count": 20}, {"item_id": "steel_bar", "count": 8}, {"item_id": "bearings", "count": 10}],
		},
	},
	"foundry": {
		"name": "Литейная",
		"role": "Ежедневная выплавка железных, медных и стальных слитков",
		"power_prod": [0, 0, 0, 0],
		"water_prod": [0, 0, 0, 0],
		"power_use": [2, 5, 8, 13],
		"water_use": [2, 4, 6, 10],
		"upgrade_costs": {
			2: [{"item_id": "stone", "count": 20}, {"item_id": "iron_ore", "count": 15}, {"item_id": "charcoal", "count": 10}],
			3: [{"item_id": "iron_bar", "count": 16}, {"item_id": "aluminium_bar", "count": 10}, {"item_id": "bolts", "count": 12}],
			4: [{"item_id": "copper_bar", "count": 14}, {"item_id": "steel_bar", "count": 10}, {"item_id": "steel_plate", "count": 6}],
		},
	},
	"workshop": {
		"name": "Мастерская",
		"role": "Ежедневное производство болтов, изоленты, пружин и заводских деталей",
		"power_prod": [0, 0, 0, 0],
		"water_prod": [0, 0, 0, 0],
		"power_use": [2, 4, 7, 11],
		"water_use": [1, 3, 5, 8],
		"upgrade_costs": {
			2: [{"item_id": "pine_plank", "count": 12}, {"item_id": "scrap_metal", "count": 15}, {"item_id": "duct_tape", "count": 8}],
			3: [{"item_id": "iron_plate", "count": 12}, {"item_id": "bolts", "count": 14}, {"item_id": "spring", "count": 8}],
			4: [{"item_id": "steel_plate", "count": 8}, {"item_id": "factory_parts", "count": 6}, {"item_id": "transistor", "count": 10}],
		},
	},
}

const REGION_ORDER: Array[String] = ["old_train_station", "ghost_town", "destroyed_highway"]

const EXPEDITION_REGIONS := {
	"old_train_station": {
		"name": "Старый вокзал",
		"en_name": "Old Train Station",
		"stages": MAX_EXPEDITION_STAGE,
		"base_gs": 780.0,
		"stage_gs_step": 145.0,
		"req_hq": 1,
		"token_reward_base": 8,
		"loot_focus": "pine_plank",
	},
	"ghost_town": {
		"name": "Город-призрак",
		"en_name": "Ghost Town",
		"stages": MAX_EXPEDITION_STAGE,
		"base_gs": 2300.0,
		"stage_gs_step": 220.0,
		"req_hq": 2,
		"token_reward_base": 14,
		"loot_focus": "iron_bar",
	},
	"destroyed_highway": {
		"name": "Разрушенное шоссе",
		"en_name": "Destroyed Highway",
		"stages": MAX_EXPEDITION_STAGE,
		"base_gs": 4600.0,
		"stage_gs_step": 310.0,
		"req_hq": 3,
		"token_reward_base": 22,
		"loot_focus": "factory_parts",
	},
}

const MERCENARY_ORDER: Array[String] = ["connor", "rachel", "lemmy", "tucker", "karma", "murphy"]

const MERCENARY_CATALOG := {
	"connor": {
		"name": "Коннор",
		"en_name": "Connor",
		"role": "tank",
		"role_ru": "Танк",
		"faction": "vanguard",
		"base_gs": 420.0,
		"base_hp": 960.0,
		"base_dps": 68.0,
		"heal_per_turn": 0.0,
		"recruit_tokens": 0,
		"sprite": "Image_Mercenary_Fat_Man",
		"role_icon": "Icon_Mercenary_Defence",
	},
	"rachel": {
		"name": "Рэйчел",
		"en_name": "Rachel",
		"role": "dps",
		"role_ru": "Стрелок",
		"faction": "scavengers",
		"base_gs": 450.0,
		"base_hp": 640.0,
		"base_dps": 108.0,
		"heal_per_turn": 0.0,
		"recruit_tokens": 0,
		"sprite": "Image_Mercenary_Tennis_Player",
		"role_icon": "Icon_Mercenary_Attack",
	},
	"lemmy": {
		"name": "Лемми",
		"en_name": "Lemmy",
		"role": "dps",
		"role_ru": "Пулемётчик",
		"faction": "vanguard",
		"base_gs": 520.0,
		"base_hp": 720.0,
		"base_dps": 132.0,
		"heal_per_turn": 0.0,
		"recruit_tokens": 12,
		"sprite": "Image_Mercenary_Crazy",
		"role_icon": "Icon_Mercenary_Attack",
	},
	"tucker": {
		"name": "Такер",
		"en_name": "Tucker",
		"role": "dps",
		"role_ru": "Штурмовик",
		"faction": "scavengers",
		"base_gs": 485.0,
		"base_hp": 710.0,
		"base_dps": 118.0,
		"heal_per_turn": 0.0,
		"recruit_tokens": 10,
		"sprite": "Image_Mercenary_African",
		"role_icon": "Icon_Mercenary_Attack",
	},
	"karma": {
		"name": "Карма",
		"en_name": "Karma",
		"role": "support",
		"role_ru": "Медик",
		"faction": "nomads",
		"base_gs": 500.0,
		"base_hp": 760.0,
		"base_dps": 84.0,
		"heal_per_turn": 65.0,
		"recruit_tokens": 14,
		"sprite": "Image_Nomad_Mercenary",
		"role_icon": "Icon_Mercenary_Support",
	},
	"murphy": {
		"name": "Мёрфи",
		"en_name": "Murphy",
		"role": "tank",
		"role_ru": "Щитоносец",
		"faction": "nomads",
		"base_gs": 540.0,
		"base_hp": 1220.0,
		"base_dps": 80.0,
		"heal_per_turn": 0.0,
		"recruit_tokens": 16,
		"sprite": "Image_Mercenary_Fat_Man",
		"role_icon": "Icon_Mercenary_Defence",
	},
}

var buildings: Dictionary = {}             # bid -> int (1..4)
var mercenaries: Dictionary = {}           # mid -> {"recruited": bool, "level": int, "grade": int}
var active_squad: Array[String] = []       # selected mercenary IDs (up to barracks limit)
var expedition_progress: Dictionary = {}   # region_id -> int (0..40 completed stages)
var merc_tokens: int = 25                  # Mercenary contracts/tags currency
var vehicle_grade: int = 1                 # Minivan grade (1..5), contributes transport GS
var last_daily_claim_unix: int = 0
var last_expedition_result: Dictionary = {}


func _init() -> void:
	reset()


func reset() -> void:
	buildings.clear()
	for bid in BUILDING_ORDER:
		buildings[bid] = 1
	mercenaries.clear()
	for mid in MERCENARY_ORDER:
		var starter := mid in ["connor", "rachel"]
		mercenaries[mid] = {"recruited": starter, "level": 1, "grade": 1}
	active_squad = ["connor", "rachel"]
	expedition_progress.clear()
	for rid in REGION_ORDER:
		expedition_progress[rid] = 0
	merc_tokens = 25
	vehicle_grade = 1
	last_daily_claim_unix = 0
	last_expedition_result = {}
	state_changed.emit()


func get_building_level(bid: String) -> int:
	return clampi(int(buildings.get(bid, 1)), 1, MAX_BUILDING_LEVEL)


func get_settlement_level() -> int:
	var sum := 0
	for bid in BUILDING_ORDER:
		sum += get_building_level(bid)
	return sum


func get_utility_balance(projected_overrides: Dictionary = {}) -> Dictionary:
	var p_sup := 0
	var p_use := 0
	var w_sup := 0
	var w_use := 0
	for bid in BUILDING_ORDER:
		var def := BUILDINGS[bid] as Dictionary
		var lv := clampi(int(projected_overrides.get(bid, get_building_level(bid))), 1, MAX_BUILDING_LEVEL)
		var idx := lv - 1
		p_sup += int((def["power_prod"] as Array)[idx])
		w_sup += int((def["water_prod"] as Array)[idx])
		p_use += int((def["power_use"] as Array)[idx])
		w_use += int((def["water_use"] as Array)[idx])
	var p_net := p_sup - p_use
	var w_net := w_sup - w_use
	var is_p := p_net >= 0
	var is_w := w_net >= 0
	var eff := 1.0 if (is_p and is_w) else (0.55 if (is_p or is_w) else 0.25)
	return {
		"power_supply": p_sup,
		"power_demand": p_use,
		"power_net": p_net,
		"water_supply": w_sup,
		"water_demand": w_use,
		"water_net": w_net,
		"is_powered": is_p,
		"is_watered": is_w,
		"efficiency": eff,
	}


func get_upgrade_cost(bid: String) -> Array[Dictionary]:
	if not BUILDINGS.has(bid):
		return []
	var next_lv := get_building_level(bid) + 1
	if next_lv > MAX_BUILDING_LEVEL:
		return []
	var costs: Dictionary = (BUILDINGS[bid] as Dictionary)["upgrade_costs"] as Dictionary
	var raw: Array = costs.get(next_lv, []) as Array
	var out: Array[Dictionary] = []
	for c in raw:
		out.append((c as Dictionary).duplicate(true))
	return out


func can_upgrade_building(bid: String, inv: InventoryComp = null) -> Dictionary:
	if not BUILDINGS.has(bid):
		return {"ok": false, "reason": "Неизвестная постройка"}
	var cur_lv := get_building_level(bid)
	if cur_lv >= MAX_BUILDING_LEVEL:
		return {"ok": false, "reason": "Максимальный уровень (Ур.4)"}
	var next_lv := cur_lv + 1
	var reasons: Array[String] = []
	if bid != "headquarters" and bid != "substation" and next_lv > get_building_level("headquarters"):
		reasons.append("Требуется Штаб Ур. %d" % next_lv)
	if bid != "substation":
		var proj := get_utility_balance({bid: next_lv})
		if not bool(proj["is_powered"]) or not bool(proj["is_watered"]):
			reasons.append("Недостаточно энергии/воды (%d/%d Вт, %d/%d л)" % [
				int(proj["power_demand"]), int(proj["power_supply"]),
				int(proj["water_demand"]), int(proj["water_supply"]),
			])
	if inv != null:
		var missing: Array[String] = []
		for c in get_upgrade_cost(bid):
			var iid := str(c["item_id"])
			var need := int(c["count"])
			var have := inv.count_item(iid)
			if have < need:
				var iname := str(ConfigDB.get_item(iid).get("name", iid))
				missing.append("%s (%d/%d)" % [iname, have, need])
		if not missing.is_empty():
			reasons.append("Не хватает: " + ", ".join(missing))
	if not reasons.is_empty():
		return {"ok": false, "reason": " • ".join(reasons)}
	return {"ok": true, "reason": ""}


func upgrade_building(bid: String, inv: InventoryComp) -> bool:
	var chk := can_upgrade_building(bid, inv)
	if not bool(chk["ok"]):
		EventBus.toast_requested.emit(str(chk["reason"]))
		return false
	for c in get_upgrade_cost(bid):
		inv.remove_item(str(c["item_id"]), int(c["count"]))
	var new_lv := get_building_level(bid) + 1
	buildings[bid] = new_lv
	if bid == "headquarters" and new_lv > vehicle_grade:
		vehicle_grade = new_lv
	AudioHub.play_sfx("audio_sounds_builder_landing", -2.0)
	EventBus.toast_requested.emit("Поселение: «%s» улучшено до Ур.%d!" % [str((BUILDINGS[bid] as Dictionary)["name"]), new_lv])
	building_upgraded.emit(bid, new_lv)
	state_changed.emit()
	return true


func get_total_expedition_stages() -> int:
	var total := 0
	for rid in REGION_ORDER:
		total += int(expedition_progress.get(rid, 0))
	return total


func can_claim_daily_loot(now_unix: int = -1) -> bool:
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	if last_daily_claim_unix <= 0:
		return true
	return (now_s - last_daily_claim_unix) >= DAILY_LOOT_INTERVAL_SEC


func get_daily_loot_remaining_sec(now_unix: int = -1) -> int:
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	if can_claim_daily_loot(now_s):
		return 0
	return maxi(0, DAILY_LOOT_INTERVAL_SEC - (now_s - last_daily_claim_unix))


func format_daily_timer(now_unix: int = -1) -> String:
	var rem := get_daily_loot_remaining_sec(now_unix)
	if rem <= 0:
		return "Готово к сбору!"
	var h := rem / 3600
	var m := (rem % 3600) / 60
	return "Через %02dч %02dм" % [h, m]


func preview_daily_loot() -> Array[Dictionary]:
	# Scales cleanly with Settlement buildings (woodshop, foundry, workshop, HQ), utility balance & completed expeditions!
	var util := get_utility_balance()
	var eff := float(util["efficiency"])
	var hq_lv := get_building_level("headquarters")
	var wood_lv := get_building_level("woodshop")
	var fnd_lv := get_building_level("foundry")
	var work_lv := get_building_level("workshop")
	var exp_stages := get_total_expedition_stages()
	var exp_bonus := 1.0 + float(exp_stages) * 0.04

	var out: Array[Dictionary] = []
	var add_row := func(iid: String, base_cnt: float) -> void:
		var cnt := maxi(1, int(round(base_cnt * eff * exp_bonus)))
		if not ConfigDB.get_item(iid).is_empty():
			out.append({"item_id": iid, "count": cnt})

	add_row.call("pine_plank", float(4 + wood_lv * 3))
	add_row.call("iron_bar", float(3 + fnd_lv * 2))
	add_row.call("bolts", float(3 + work_lv * 2))
	add_row.call("duct_tape", float(2 + work_lv * 2))
	if wood_lv >= 2 or exp_stages >= 3:
		add_row.call("oak_plank", float(1 + wood_lv * 2))
	if work_lv >= 2 or exp_stages >= 2:
		add_row.call("nails", float(3 + work_lv * 2))
	if fnd_lv >= 2 or exp_stages >= 4:
		add_row.call("copper_bar", float(1 + fnd_lv * 2))
	if fnd_lv >= 3 or exp_stages >= 10:
		add_row.call("steel_bar", float(1 + fnd_lv))
	if work_lv >= 3 or hq_lv >= 3 or exp_stages >= 12:
		add_row.call("factory_parts", float(1 + work_lv))
	if hq_lv >= 4 or exp_stages >= 25:
		add_row.call("steel_plate", float(1 + hq_lv))
	return out


func claim_daily_loot(inv: InventoryComp, now_unix: int = -1) -> Array[Dictionary]:
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	if not can_claim_daily_loot(now_s):
		EventBus.toast_requested.emit("Ежедневный лут будет готов %s" % format_daily_timer(now_s))
		return []
	var loot := preview_daily_loot()
	if inv != null:
		for it in loot:
			inv.add_item(str(it["item_id"]), int(it["count"]))
	last_daily_claim_unix = now_s
	AudioHub.play_sfx("audio_sounds_battler_reward", -2.0)
	EventBus.toast_requested.emit("Ежедневный лут Поселения собран (%d позиций)!" % loot.size())
	daily_loot_claimed.emit(loot)
	state_changed.emit()
	return loot


func get_max_mercenary_level() -> int:
	return get_building_level("barracks") * 10


func get_max_squad_size() -> int:
	var b_lv := get_building_level("barracks")
	return mini(4, 1 + b_lv)


func is_mercenary_recruited(merc_id: String) -> bool:
	return bool((mercenaries.get(merc_id, {}) as Dictionary).get("recruited", false))


func get_mercenary_level(merc_id: String) -> int:
	return maxi(1, int((mercenaries.get(merc_id, {}) as Dictionary).get("level", 1)))


func get_mercenary_grade(merc_id: String) -> int:
	return maxi(1, int((mercenaries.get(merc_id, {}) as Dictionary).get("grade", 1)))


func recruit_mercenary(merc_id: String, inv: InventoryComp = null) -> bool:
	if not MERCENARY_CATALOG.has(merc_id):
		return false
	if is_mercenary_recruited(merc_id):
		return true
	var cost := int((MERCENARY_CATALOG[merc_id] as Dictionary)["recruit_tokens"])
	if merc_tokens >= cost:
		merc_tokens -= cost
	elif inv != null and inv.count_item("dog_tag") >= maxi(2, cost / 2):
		inv.remove_item("dog_tag", maxi(2, cost / 2))
	else:
		EventBus.toast_requested.emit("Нужно %d жетонов наёмников для найма!" % cost)
		return false
	mercenaries[merc_id] = {"recruited": true, "level": 1, "grade": 1}
	if active_squad.size() < get_max_squad_size() and not active_squad.has(merc_id):
		active_squad.append(merc_id)
	AudioHub.play_sfx("audio_sounds_ui_mercenary_gacha_reward_summary", -2.0)
	EventBus.toast_requested.emit("Наёмник %s присоединился к Поселению!" % str((MERCENARY_CATALOG[merc_id] as Dictionary)["name"]))
	mercenary_updated.emit(merc_id)
	state_changed.emit()
	return true


func get_level_up_token_cost(merc_id: String) -> int:
	return 2 + int(get_mercenary_level(merc_id) / 3)


func level_up_mercenary(merc_id: String, levels: int = 1) -> bool:
	if not MERCENARY_CATALOG.has(merc_id) or not is_mercenary_recruited(merc_id) or levels <= 0:
		return false
	var cap := get_max_mercenary_level()
	var upgraded := false
	for _i in range(levels):
		var cur_lv := get_mercenary_level(merc_id)
		if cur_lv >= cap:
			break
		var cost := get_level_up_token_cost(merc_id)
		if merc_tokens < cost:
			break
		merc_tokens -= cost
		var md := (mercenaries[merc_id] as Dictionary).duplicate(true)
		md["level"] = cur_lv + 1
		if (cur_lv + 1) % 10 == 0:
			md["grade"] = int(md.get("grade", 1)) + 1
		mercenaries[merc_id] = md
		upgraded = true
	if not upgraded:
		EventBus.toast_requested.emit("Недостаточно жетонов или достигнут лимит Казармы (Ур.%d)!" % cap)
		return false
	AudioHub.play_sfx("sounds_character_level_up", -4.0)
	mercenary_updated.emit(merc_id)
	state_changed.emit()
	return true


func set_active_squad(merc_ids: Array[String]) -> bool:
	var cleaned: Array[String] = []
	var limit := get_max_squad_size()
	for mid in merc_ids:
		if is_mercenary_recruited(mid) and not cleaned.has(mid) and cleaned.size() < limit:
			cleaned.append(mid)
	if cleaned.is_empty():
		return false
	active_squad = cleaned
	state_changed.emit()
	return true


func toggle_squad_member(merc_id: String) -> bool:
	if not is_mercenary_recruited(merc_id):
		return false
	if active_squad.has(merc_id):
		if active_squad.size() <= 1:
			return false
		active_squad.erase(merc_id)
		state_changed.emit()
		return true
	if active_squad.size() >= get_max_squad_size():
		EventBus.toast_requested.emit("Максимум бойцов в отряде: %d (улучшите Казарму)" % get_max_squad_size())
		return false
	active_squad.append(merc_id)
	state_changed.emit()
	return true


func get_mercenary_gear_score(merc_id: String) -> float:
	# Mirrors GearScoreCalculator::CalculateGearScoreSingle (RVA 0x8BF54A4) + MercenaryGearScoreDescription::GetGearScore (RVA 0x8B90090)
	if not MERCENARY_CATALOG.has(merc_id) or not is_mercenary_recruited(merc_id):
		return 0.0
	var def := MERCENARY_CATALOG[merc_id] as Dictionary
	var base_gs := float(def["base_gs"])
	var lv := clampi(get_mercenary_level(merc_id), 1, 40)
	var gr := maxi(1, get_mercenary_grade(merc_id))
	var lv_idx := float(lv - 1)
	var growth := 1.0 + 0.16 * lv_idx + 0.012 * pow(lv_idx, 1.55)
	var grade_mult := 1.0 + 0.25 * float(gr - 1)
	return round(base_gs * growth * grade_mult)


func get_squad_synergy_multiplier(squad_ids: Array[String] = []) -> float:
	# Mirrors GearScoreCalculator::CalculateAdditionPackBuffRules (RVA 0x8BF55C4)
	var sq := active_squad if squad_ids.is_empty() else squad_ids
	var has_tank := false
	var has_dps := false
	var has_support := false
	var factions: Dictionary = {}
	for mid in sq:
		if not MERCENARY_CATALOG.has(mid) or not is_mercenary_recruited(mid):
			continue
		var def := MERCENARY_CATALOG[mid] as Dictionary
		var role := str(def["role"])
		if role == "tank": has_tank = true
		elif role == "dps": has_dps = true
		elif role == "support": has_support = true
		var fac := str(def["faction"])
		factions[fac] = int(factions.get(fac, 0)) + 1
	var mult := 1.0
	if has_tank and has_dps:
		mult += 0.08
	if has_support:
		mult += 0.10
	for fac in factions.keys():
		if int(factions[fac]) >= 2:
			mult += 0.07
	return mult


func get_squad_gear_score(squad_ids: Array[String] = []) -> float:
	# Mirrors GearScoreCalculator::CalculateGearScorePack (RVA 0x8BF4AEC):
	# total_gs = (sum(CalculateGearScoreSingle) + transport_gs) * CalculateAdditionPackBuffRules(squad)
	var sq := active_squad if squad_ids.is_empty() else squad_ids
	var sum_gs := 0.0
	for mid in sq:
		sum_gs += get_mercenary_gear_score(mid)
	var transport_gs := 180.0 * float(vehicle_grade)
	return round((sum_gs + transport_gs) * get_squad_synergy_multiplier(sq))


func get_recommended_stage_gs(region_id: String, stage: int) -> float:
	if not EXPEDITION_REGIONS.has(region_id):
		return 1000.0
	var r := EXPEDITION_REGIONS[region_id] as Dictionary
	var st := clampi(stage, 1, MAX_EXPEDITION_STAGE)
	return round(float(r["base_gs"]) + float(st - 1) * float(r["stage_gs_step"]) * (1.0 + float(st - 1) * 0.015))


func is_region_unlocked(region_id: String) -> bool:
	if not EXPEDITION_REGIONS.has(region_id):
		return false
	var req_hq := int((EXPEDITION_REGIONS[region_id] as Dictionary)["req_hq"])
	if get_building_level("headquarters") >= req_hq:
		return true
	if region_id == "ghost_town" and int(expedition_progress.get("old_train_station", 0)) >= 5:
		return true
	if region_id == "destroyed_highway" and int(expedition_progress.get("ghost_town", 0)) >= 5:
		return true
	return false


func run_expedition(region_id: String, stage: int = -1, squad_ids: Array[String] = []) -> Dictionary:
	if not EXPEDITION_REGIONS.has(region_id):
		return {"victory": false, "error": "Неизвестный регион"}
	if not is_region_unlocked(region_id):
		var req_hq := int((EXPEDITION_REGIONS[region_id] as Dictionary)["req_hq"])
		return {"victory": false, "error": "Регион закрыт! Нужен Штаб Ур.%d." % req_hq}
	var sq := active_squad if squad_ids.is_empty() else squad_ids
	var valid_sq: Array[String] = []
	for mid in sq:
		if is_mercenary_recruited(mid) and MERCENARY_CATALOG.has(mid):
			valid_sq.append(mid)
	if valid_sq.is_empty():
		return {"victory": false, "error": "Назначьте хотя бы одного наёмника в отряд!"}

	var cleared := int(expedition_progress.get(region_id, 0))
	var target_stage := mini(MAX_EXPEDITION_STAGE, cleared + 1) if stage <= 0 else clampi(stage, 1, MAX_EXPEDITION_STAGE)
	if target_stage > cleared + 1:
		return {"victory": false, "error": "Сначала пройдите этап %d!" % (cleared + 1)}

	var squad_gs := get_squad_gear_score(valid_sq)
	var rec_gs := get_recommended_stage_gs(region_id, target_stage)
	var synergy := get_squad_synergy_multiplier(valid_sq)

	# Aggregate deterministic squad combat stats (vehicle armor + mercenary HP/DPS/Heal)
	var squad_max_hp := 360.0 * float(vehicle_grade)
	var squad_dps := 28.0 * float(vehicle_grade)
	var squad_heal := 0.0
	for mid in valid_sq:
		var def := MERCENARY_CATALOG[mid] as Dictionary
		var lv := float(get_mercenary_level(mid) - 1)
		var gr := float(get_mercenary_grade(mid) - 1)
		var scale := (1.0 + 0.15 * lv + 0.01 * pow(lv, 1.5)) * (1.0 + 0.25 * gr)
		squad_max_hp += float(def["base_hp"]) * scale
		squad_dps += float(def["base_dps"]) * scale * synergy
		squad_heal += float(def["heal_per_turn"]) * scale
	var squad_hp := squad_max_hp

	# Deterministic 3-wave zombie battle simulation
	var rng := RandomNumberGenerator.new()
	rng.seed = int(hash("%s:%d:%d" % [region_id, target_stage, int(squad_gs)]))
	var waves_cleared := 0
	var log_lines: Array[String] = []
	var wave_names := ["Волна 1: Бродяги и Кусаки", "Волна 2: Токсичные плевуны и Толстяки", "Волна 3: Элитная орда и Босс"]
	for w in range(3):
		var wave_mult := 0.28 if w == 0 else (0.34 if w == 1 else 0.42)
		var enemy_hp := rec_gs * 2.15 * wave_mult * rng.randf_range(0.96, 1.04)
		var enemy_dps := rec_gs * 0.145 * wave_mult * rng.randf_range(0.95, 1.05)
		var turns := 0
		while enemy_hp > 0.0 and squad_hp > 0.0 and turns < 30:
			turns += 1
			var crit := 1.25 if rng.randf() < 0.18 else 1.0
			enemy_hp -= squad_dps * crit
			if enemy_hp <= 0.0:
				break
			var dmg_in := maxf(8.0, enemy_dps * rng.randf_range(0.92, 1.08))
			squad_hp = maxf(0.0, squad_hp - dmg_in)
			if squad_hp > 0.0 and squad_heal > 0.0:
				squad_hp = minf(squad_max_hp, squad_hp + squad_heal)
		if squad_hp > 0.0 and enemy_hp <= 0.0:
			waves_cleared += 1
			log_lines.append("%s — зачищена за %d ходов (HP отряда: %d%%)" % [wave_names[w], turns, int(round(squad_hp / squad_max_hp * 100.0))])
		else:
			log_lines.append("%s — отряд отступил на %d-м ходу!" % [wave_names[w], turns])
			break

	var victory := waves_cleared == 3 and squad_hp > 0.0
	var first_clear := victory and target_stage > cleared
	var tokens_earned := 0
	if victory:
		var base_tok := int((EXPEDITION_REGIONS[region_id] as Dictionary)["token_reward_base"])
		tokens_earned = (base_tok + target_stage * 2) if first_clear else maxi(2, base_tok / 3)
		merc_tokens += tokens_earned
		if first_clear:
			expedition_progress[region_id] = target_stage
		AudioHub.play_sfx("audio_sounds_battler_reward", -2.0)
	else:
		AudioHub.play_sfx("sounds_zombie_death", -5.0)

	var res := {
		"victory": victory,
		"region_id": region_id,
		"region_name": str((EXPEDITION_REGIONS[region_id] as Dictionary)["name"]),
		"stage": target_stage,
		"squad_gs": squad_gs,
		"recommended_gs": rec_gs,
		"waves_cleared": waves_cleared,
		"total_waves": 3,
		"hp_remaining_pct": round(clampf(squad_hp / maxf(1.0, squad_max_hp), 0.0, 1.0) * 100.0),
		"tokens_earned": tokens_earned,
		"first_clear": first_clear,
		"log": log_lines,
	}
	last_expedition_result = res
	expedition_finished.emit(res)
	state_changed.emit()
	return res


func to_save_dict() -> Dictionary:
	return {
		"version": 1,
		"buildings": buildings.duplicate(true),
		"mercenaries": mercenaries.duplicate(true),
		"active_squad": active_squad.duplicate(),
		"expedition_progress": expedition_progress.duplicate(true),
		"merc_tokens": merc_tokens,
		"vehicle_grade": vehicle_grade,
		"last_daily_claim_unix": last_daily_claim_unix,
	}


func from_save_dict(d: Dictionary) -> void:
	reset()
	if d.is_empty():
		return
	var b_in: Variant = d.get("buildings", null)
	if b_in is Dictionary:
		for bid in BUILDING_ORDER:
			if (b_in as Dictionary).has(bid):
				buildings[bid] = clampi(int((b_in as Dictionary)[bid]), 1, MAX_BUILDING_LEVEL)
	var m_in: Variant = d.get("mercenaries", null)
	if m_in is Dictionary:
		for mid in MERCENARY_ORDER:
			if (m_in as Dictionary).has(mid) and (m_in as Dictionary)[mid] is Dictionary:
				var md := (m_in as Dictionary)[mid] as Dictionary
				mercenaries[mid] = {
					"recruited": bool(md.get("recruited", mid in ["connor", "rachel"])),
					"level": clampi(int(md.get("level", 1)), 1, 40),
					"grade": clampi(int(md.get("grade", 1)), 1, 5),
				}
	var sq_in: Variant = d.get("active_squad", null)
	if sq_in is Array and not (sq_in as Array).is_empty():
		var cleaned: Array[String] = []
		for v in (sq_in as Array):
			var mid := str(v)
			if is_mercenary_recruited(mid) and not cleaned.has(mid):
				cleaned.append(mid)
		if not cleaned.is_empty():
			active_squad = cleaned
	var ep_in: Variant = d.get("expedition_progress", null)
	if ep_in is Dictionary:
		for rid in REGION_ORDER:
			if (ep_in as Dictionary).has(rid):
				expedition_progress[rid] = clampi(int((ep_in as Dictionary)[rid]), 0, MAX_EXPEDITION_STAGE)
	merc_tokens = maxi(0, int(d.get("merc_tokens", 25)))
	vehicle_grade = clampi(int(d.get("vehicle_grade", 1)), 1, 5)
	last_daily_claim_unix = maxi(0, int(d.get("last_daily_claim_unix", 0)))
	state_changed.emit()
