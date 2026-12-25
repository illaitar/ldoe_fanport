class_name RaidSystem
extends RefCounted
## Authentic LDoE Raiders & Neighbor Base Raid System (RaidGraph, Noise 0..100, Big One, Raiders Share).
## Mirrors APK IL2CPP logic:
##   RaidersRadioState::OnConfirmClick / QuestActivate (RVA 0x4ED2188 / 0x4ED235C),
##   Raid::PlayOfflineRaid (RVA 0x5EC6B80), Raid::GetStackCost (RVA 0x5ECE8B4),
##   RaidPower::UseAttackPower (RVA 0x5EC71D4), RaidPower::UseOverAllPower (RVA 0x5EC7234),
##   DangerLevelBarController::GetBarValue (RVA 0x4CED70C), OnResourceChanged (RVA 0x4CED780),
##   RaidersShareDialog::UpdateMessage (RVA 0x50A9F20), OnShareClick (RVA 0x50A9084),
##   RaidDangerLevelDialog::OnShow (RVA 0x4F70B00).

signal tasks_updated()
signal raid_unlocked(base_info: Dictionary)
signal noise_changed(noise: int, max_noise: int)
signal wave_triggered(threshold: int, wave_info: Dictionary)
signal raid_finished(summary: Dictionary)
signal share_resolved(result: Dictionary)
signal state_changed()

const NOISE_MAX: int = 100
const NOISE_WALL_HATCHET: int = 8
const NOISE_WALL_C4: int = 25
const NOISE_OPEN_CHEST: int = 6
const NOISE_GUNFIRE: int = 4
const MAX_SKULL_THREAT: int = 4
const REVENGE_DURATION_SEC: int = 24 * 3600

const NOISE_THRESHOLDS: Array[int] = [25, 50, 75, 100]

const NOISE_WAVES := {
	25: {
		"title": "Волна 1: Быстрые кусаки",
		"phrase": "Шум привлёк Быстрых кусак!",
		"enemies": ["fast_biter", "fast_biter", "fast_biter", "fast_biter"],
	},
	50: {
		"title": "Волна 2: Токсичные толстяки",
		"phrase": "Осторожно! Идут Токсичные толстяки!",
		"enemies": ["toxic_abomination", "toxic_abomination", "toxic_abomination", "fast_biter"],
	},
	75: {
		"title": "Волна 3: Толстяки",
		"phrase": "Толпа Толстяков окружает базу!",
		"enemies": ["floater_bloater", "floater_bloater", "floater_bloater", "floater_bloater", "toxic_spitter"],
	},
	100: {
		"title": "ГРОМИЛА (The Big One)",
		"phrase": "ГРОМИЛА (The Big One) ПРИБЫЛ! НЕМЕДЛЕННО БЕГИТЕ С БАЗЫ!",
		"enemies": ["the_big_one"],
	},
}

const RAIDER_TASK_POOL: Array[Dictionary] = [
	{"id": "rt_kill_pine_wood", "title": "Убить 15 зомби в Сосновой чаще", "event": "kill_in_zone", "target": "pine_wood", "required": 15},
	{"id": "rt_clear_alfa_f2", "title": "Зачистить 2-й этаж Бункера «Альфа»", "event": "clear_floor", "target": "bunker_alfa_2", "required": 1},
	{"id": "rt_craft_iron_hatchets", "title": "Создать 3 железных топора", "event": "craft", "target": "iron_hatchet", "required": 3},
	{"id": "rt_open_motel_chests", "title": "Открыть 3 ящика в Мотеле", "event": "open_chest", "target": "motel", "required": 3},
	{"id": "rt_make_iron_plates", "title": "Сделать 5 железных пластин", "event": "craft", "target": "iron_plate", "required": 5},
	{"id": "rt_kill_cliffs", "title": "Убить 20 зомби в Известняковых утёсах", "event": "kill_in_zone", "target": "limestone_cliffs", "required": 20},
	{"id": "rt_craft_medkits", "title": "Создать 5 аптечек", "event": "craft", "target": "medkit", "required": 5},
	{"id": "rt_clear_farm", "title": "Зачистить амбар на Ферме", "event": "clear_room", "target": "farm_barn", "required": 1},
	{"id": "rt_kill_giant", "title": "Убить 2 Яростных гигантов", "event": "kill_enemy", "target": "frenzied_giant", "required": 2},
]

const NEIGHBOR_BASE_NAMES: Array[String] = [
	"База «Ворон»",
	"База «Сталкер-7»",
	"База «Кочевник»",
	"База «Ржавый Клык»",
	"База «Охотник»",
]

const ITEM_SHARE_VALUES := {
	"c4_explosive": 45,
	"ak47": 40,
	"m16": 38,
	"shotgun": 34,
	"katana": 30,
	"steel_plate": 28,
	"steel_bar": 24,
	"factory_parts": 25,
	"carbon_fiber": 24,
	"glock": 22,
	"swat_jacket": 26,
	"swat_hat": 22,
	"swat_pants": 24,
	"swat_boots": 22,
	"tactical_backpack": 35,
	"military_backpack": 20,
	"medkit": 16,
	"grenade": 18,
	"copper_bar": 16,
	"aluminium_bar": 12,
	"engine_parts": 16,
	"gasoline": 14,
	"coupon_red": 12,
	"coupon_yellow": 6,
	"coupon_green": 3,
	"oak_plank": 8,
	"iron_plate": 8,
	"spring": 8,
	"bolts": 4,
	"duct_tape": 4,
	"iron_bar": 4,
	"pine_plank": 2,
	"bandage": 2,
	"wood_log": 1,
	"stone": 1,
}

# Inner subclass for THE BIG ONE (1,000 HP, 80.0 armor ~83% mitigation -> forces immediate escape!)
class BigOneEnemy extends EnemyController:
	const BIG_ONE_ARMOR: float = 80.0

	func setup_big_one(p_uid: String, p_player: PlayerController, p_nav: NavGrid, p_vfx: VfxPool) -> void:
		setup("frenzied_giant", p_uid, -1, p_player, p_nav, p_vfx, false)
		enemy_id = "the_big_one"
		display_name = "Громила (The Big One)"
		def = def.duplicate(true)
		def["id"] = "the_big_one"
		def["name"] = display_name
		def["max_hp"] = 1000
		def["damage"] = 50
		def["move_speed"] = 3.85
		def["attack_cooldown"] = 1.15
		def["aggro_radius"] = 32.0
		def["boss"] = true
		if health != null:
			health.max_hp = 1000
			health.hp = 1000
		if not rig.is_empty() and rig.has("root"):
			(rig["root"] as Node3D).scale = Vector3(1.48, 1.48, 1.48)
		_aggroed = true
		ai_state = EnemyController.AiState.CHASE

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
		var dealt := health.apply_damage(raw_dmg, BIG_ONE_ARMOR, is_crit, attacker, false, armor_pen, damage_modifier, crit_multiplier, false)
		if ai_state == EnemyController.AiState.IDLE:
			ai_state = EnemyController.AiState.CHASE
		return dealt


var raiders_called: bool = false
var active_tasks: Array[Dictionary] = []        # 5 tasks with {"id","title","event","target","required","current"}
var raid_base_unlocked: bool = false
var raid_active: bool = false
var raid_share_pending: bool = false
var current_raid_base: Dictionary = {}          # {"name": String, "seed": int}

var raid_noise: int = 0
var triggered_thresholds: Dictionary = {}       # threshold_int -> true
var big_one_spawned: bool = false
var raid_loot_value: int = 0
var raid_chests_opened: int = 0
var raid_walls_broken: int = 0

var raider_reputation: int = 0                  # 0..200
var skull_threat_level: int = 0                 # 0..4 (RaidDangerLevelDialog)
var revenge_raid_active: bool = false
var revenge_countdown_unix: int = 0
var raids_completed: int = 0

var _active_zone_ctx: Dictionary = {}


func _init() -> void:
	reset()


func reset() -> void:
	raiders_called = false
	active_tasks.clear()
	raid_base_unlocked = false
	raid_active = false
	raid_share_pending = false
	current_raid_base = {}
	raid_noise = 0
	triggered_thresholds.clear()
	big_one_spawned = false
	raid_loot_value = 0
	raid_chests_opened = 0
	raid_walls_broken = 0
	raider_reputation = 0
	skull_threat_level = 0
	revenge_raid_active = false
	revenge_countdown_unix = 0
	raids_completed = 0
	_active_zone_ctx = {}
	state_changed.emit()


func call_raiders(seed_val: int = -1) -> Array[Dictionary]:
	# Mirrors RaidersRadioState::QuestActivate (RVA 0x4ED235C): assigns 5 Raider Tasks!
	if raiders_called and not active_tasks.is_empty() and not raid_share_pending:
		return active_tasks
	active_tasks.clear()
	var pool: Array[Dictionary] = []
	for t in RAIDER_TASK_POOL:
		pool.append(t.duplicate(true))
	if seed_val >= 0:
		var rng := RandomNumberGenerator.new()
		rng.seed = seed_val
		# Keep first 5 canonical tasks on seed 0, shuffle on other seeds
		if seed_val > 0:
			for i in range(pool.size() - 1, 0, -1):
				var j := rng.randi() % (i + 1)
				var tmp := pool[i]
				pool[i] = pool[j]
				pool[j] = tmp
	for i in range(mini(5, pool.size())):
		var task := pool[i]
		task["current"] = 0
		active_tasks.append(task)
	raiders_called = true
	raid_base_unlocked = false
	raid_active = false
	raid_share_pending = false
	AudioHub.play_sfx("sounds_other_radio_contact", -3.0)
	EventBus.toast_requested.emit("Рейдеры вышли на связь! Выполните 5 заданий, чтобы получить координаты базы.")
	tasks_updated.emit()
	state_changed.emit()
	return active_tasks


func on_event(event_kind: String, target_id: String = "", amount: int = 1) -> bool:
	if not raiders_called or active_tasks.is_empty() or amount <= 0:
		return false
	var changed := false
	for i in range(active_tasks.size()):
		var t := active_tasks[i]
		if str(t.get("event", "")) != event_kind:
			continue
		var tgt := str(t.get("target", ""))
		if tgt != "any" and tgt != target_id:
			continue
		var req := maxi(1, int(t.get("required", 1)))
		var cur := int(t.get("current", 0))
		if cur >= req:
			continue
		t["current"] = mini(req, cur + amount)
		active_tasks[i] = t
		changed = true
	if not changed:
		return false
	tasks_updated.emit()
	if are_all_tasks_complete() and not raid_base_unlocked:
		_unlock_neighbor_raid()
	state_changed.emit()
	return true


func are_all_tasks_complete() -> bool:
	if active_tasks.size() < 5:
		return false
	for t in active_tasks:
		if int(t.get("current", 0)) < maxi(1, int(t.get("required", 1))):
			return false
	return true


func get_completed_task_count() -> int:
	var c := 0
	for t in active_tasks:
		if int(t.get("current", 0)) >= maxi(1, int(t.get("required", 1))):
			c += 1
	return c


func _unlock_neighbor_raid() -> void:
	raid_base_unlocked = true
	var bseed := 1000 + raids_completed * 37 + int(raider_reputation)
	var bname := NEIGHBOR_BASE_NAMES[raids_completed % NEIGHBOR_BASE_NAMES.size()]
	current_raid_base = {"name": bname, "seed": bseed}
	AudioHub.play_sfx("sounds_other_raiders_quest_complete", -2.0)
	EventBus.toast_requested.emit("Все 5 заданий рейдеров выполнены! Открыта цель рейда: %s!" % bname)
	raid_unlocked.emit(current_raid_base.duplicate(true))


func start_raid() -> bool:
	if not raid_base_unlocked:
		EventBus.toast_requested.emit("Сначала выполните все 5 заданий рейдеров!")
		return false
	raid_active = true
	raid_noise = 0
	triggered_thresholds.clear()
	big_one_spawned = false
	raid_loot_value = 0
	raid_chests_opened = 0
	raid_walls_broken = 0
	noise_changed.emit(0, NOISE_MAX)
	state_changed.emit()
	return true


func get_noise_normalized() -> float:
	# Mirrors DangerLevelBarController::GetBarValue (RVA 0x4CED70C): current / Maximum
	return clampf(float(raid_noise) / float(NOISE_MAX), 0.0, 1.0)


func add_noise(delta: int, _reason: String = "") -> Array[Dictionary]:
	# Mirrors DangerLevelBarController::OnResourceChanged (RVA 0x4CED780) & SayPhrase (RVA 0x4CED81C)
	if delta <= 0:
		return []
	raid_noise = clampi(raid_noise + delta, 0, NOISE_MAX)
	noise_changed.emit(raid_noise, NOISE_MAX)
	var newly_triggered: Array[Dictionary] = []
	for thr in NOISE_THRESHOLDS:
		if raid_noise >= thr and not triggered_thresholds.has(thr):
			triggered_thresholds[thr] = true
			var wdef := (NOISE_WAVES[thr] as Dictionary).duplicate(true)
			wdef["threshold"] = thr
			if thr == 100:
				big_one_spawned = true
				AudioHub.play_sfx("sounds_bunker_hard_mode_alarm", -1.0)
			else:
				AudioHub.play_sfx("sounds_police_station_siren", -4.0)
			EventBus.toast_requested.emit(str(wdef["phrase"]))
			if not _active_zone_ctx.is_empty():
				var spawned := _spawn_raid_wave(_active_zone_ctx, thr, wdef)
				wdef["spawned_nodes"] = spawned
			newly_triggered.append(wdef)
			wave_triggered.emit(thr, wdef)
	state_changed.emit()
	return newly_triggered


func on_gunshot_fired(silenced: bool = false) -> Array[Dictionary]:
	if not raid_active or silenced:
		return []
	return add_noise(NOISE_GUNFIRE, "gunfire")


func on_raid_chest_opened(chest_id: String, items: Array) -> Array[Dictionary]:
	if not raid_active:
		return []
	raid_chests_opened += 1
	var val := 0
	for it_v in items:
		if it_v is Dictionary:
			val += get_item_share_value(str((it_v as Dictionary).get("item_id", "")), int((it_v as Dictionary).get("count", 1)))
	raid_loot_value += maxi(10, val)
	return add_noise(NOISE_OPEN_CHEST, "chest:" + chest_id)


func finish_raid() -> Dictionary:
	raid_active = false
	raid_base_unlocked = false
	raid_share_pending = true
	raids_completed += 1
	_active_zone_ctx = {}
	var summary := {
		"base_name": str(current_raid_base.get("name", "База соседа")),
		"noise": raid_noise,
		"walls_broken": raid_walls_broken,
		"chests_opened": raid_chests_opened,
		"loot_value": raid_loot_value,
		"big_one_spawned": big_one_spawned,
		"required_share_value": get_required_share_value(),
	}
	raid_finished.emit(summary)
	state_changed.emit()
	return summary


static func get_item_share_value(item_id: String, count: int = 1) -> int:
	if item_id.is_empty() or count <= 0:
		return 0
	if ITEM_SHARE_VALUES.has(item_id):
		return int(ITEM_SHARE_VALUES[item_id]) * count
	var def := ConfigDB.get_item(item_id)
	var cat := str(def.get("category", "resource"))
	var unit := 10 if cat == "weapon" else (8 if cat == "armor" else (5 if cat == "consumable" else 2))
	return unit * count


func get_required_share_value() -> int:
	return clampi(int(round(float(maxi(60, raid_loot_value)) * 0.30)), 20, 180)


func evaluate_share(offered_items: Array[Dictionary], consume_inv: InventoryComp = null, commit: bool = false, now_unix: int = -1) -> Dictionary:
	# Mirrors RaidersShareDialog::UpdateMessage (RVA 0x50A9F20) & OnShareClick (RVA 0x50A9084):
	# 5 tiered satisfaction responses (0..4); tier >= 3 satisfied, tier <= 2 triggers Revenge Raid + Skull Threat 0..4!
	var offered_val := 0
	for it in offered_items:
		offered_val += get_item_share_value(str(it.get("item_id", "")), int(it.get("count", 1)))
	var required_val := get_required_share_value()
	var ratio := float(offered_val) / float(maxi(1, required_val))

	var tier := 0
	var message := ""
	var satisfied := false
	if ratio >= 1.45:
		tier = 4
		satisfied = true
		message = "Щедрая доля! В следующий раз подкинем базу побогаче!"
	elif ratio >= 1.0:
		tier = 3
		satisfied = true
		message = "Отличная сделка. Приятно иметь с тобой дело!"
	elif ratio >= 0.65:
		tier = 2
		satisfied = false
		message = "Почти хватает... добавь ещё немного, иначе пожалеешь."
	elif ratio >= 0.25:
		tier = 1
		satisfied = false
		message = "Этого явно мало. Мы заберём остальное с твоей базы!"
	else:
		tier = 0
		satisfied = false
		message = "Ты издеваешься?! Готовься к визиту рейдеров!"

	var revenge_triggered := false
	var rep_delta := 0
	if commit:
		if consume_inv != null:
			for it in offered_items:
				consume_inv.remove_item(str(it.get("item_id", "")), int(it.get("count", 1)))
		if satisfied:
			rep_delta = 20 if tier == 4 else 10
			raider_reputation = clampi(raider_reputation + rep_delta, 0, 200)
			AudioHub.play_sfx("audio_sounds_interface_reward", -3.0)
		else:
			rep_delta = -10 if tier == 0 else -5
			raider_reputation = maxi(0, raider_reputation + rep_delta)
			var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
			revenge_raid_active = true
			revenge_countdown_unix = now_s + REVENGE_DURATION_SEC
			skull_threat_level = clampi(skull_threat_level + 1, 1, MAX_SKULL_THREAT)
			revenge_triggered = true
			AudioHub.play_sfx("sounds_bunker_hard_mode_alarm", -3.0)
		raid_share_pending = false
		raiders_called = false
		active_tasks.clear()
		var out_commit := {
			"tier": tier,
			"satisfied": satisfied,
			"message": message,
			"offered_value": offered_val,
			"required_value": required_val,
			"ratio": ratio,
			"committed": true,
			"revenge_triggered": revenge_triggered,
			"reputation_delta": rep_delta,
			"raider_reputation": raider_reputation,
			"skull_threat_level": skull_threat_level,
		}
		share_resolved.emit(out_commit)
		state_changed.emit()
		return out_commit

	return {
		"tier": tier,
		"satisfied": satisfied,
		"message": message,
		"offered_value": offered_val,
		"required_value": required_val,
		"ratio": ratio,
		"committed": false,
		"revenge_triggered": not satisfied,
		"reputation_delta": (20 if tier == 4 else (10 if tier == 3 else (-10 if tier == 0 else -5))),
		"raider_reputation": raider_reputation,
		"skull_threat_level": skull_threat_level,
	}


func get_revenge_remaining_str(now_unix: int = -1) -> String:
	if not revenge_raid_active:
		return "Нет угрозы"
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	var rem := maxi(0, revenge_countdown_unix - now_s)
	var h := rem / 3600
	var m := (rem % 3600) / 60
	return "%02d:%02d" % [h, m]


func simulate_revenge_raid_on_home(home_tiles: Dictionary) -> Dictionary:
	# Mirrors RaidPower::UseAttackPower (RVA 0x5EC71D4) & UseOverAllPower (RVA 0x5EC7234)
	var attack_power := float(4 + skull_threat_level * 3)
	var overall_power := float(6 + skull_threat_level * 4)
	var broken_walls := 0
	for tile_k in home_tiles.keys():
		if attack_power <= 0.0 or overall_power <= 0.0:
			break
		var td := (home_tiles[tile_k] as Dictionary).duplicate(true)
		var modified := false
		for sk in ["wall_n", "wall_s", "wall_w", "wall_e"]:
			var wv := int(td.get(sk, 0))
			if wv <= 0 or wv == 4:
				continue
			var break_cost := 2.0 if wv <= 1 else (3.5 if wv == 2 else 8.0)
			if attack_power >= break_cost and overall_power >= break_cost:
				attack_power -= break_cost
				overall_power -= break_cost
				attack_power = minf(attack_power, overall_power)
				td.erase(sk)
				broken_walls += 1
				modified = true
		if modified:
			home_tiles[tile_k] = td
	revenge_raid_active = false
	revenge_countdown_unix = 0
	skull_threat_level = maxi(0, skull_threat_level - 1)
	state_changed.emit()
	return {"broken_walls": broken_walls, "remaining_threat": skull_threat_level}


func build_raid_base_zone(parent_node: Node3D, player: PlayerController, vfx: VfxPool, nav_grid: NavGrid) -> Dictionary:
	## Spawns a playable multi-room Neighbor AI Base zone with Lv.1-3 breakable walls (Hatchet/C4),
	## loot chests, and live noise wave spawners (25/50/75/100 -> Big One).
	if not raid_active:
		if not raid_base_unlocked:
			raid_base_unlocked = true
			if current_raid_base.is_empty():
				current_raid_base = {"name": NEIGHBOR_BASE_NAMES[0], "seed": 1000}
		start_raid()

	var zone_root := Node3D.new()
	zone_root.name = "NeighborRaidBaseZone"
	parent_node.add_child(zone_root)

	if nav_grid != null:
		nav_grid.setup(Vector2(-28.0, -28.0), Vector2(28.0, 28.0), 0.5)

	zone_root.add_child(BunkerZone._make_wasteland_ground(60.0))

	var struct_mat: Material = MaterialFactory.make_prop_material("Home_Structures")
	var tile_size: float = BaseBuildSystem.TILE_SIZE
	var walls: Dictionary = {}
	var chests: Array[LootContainer] = []
	var spawned_enemies: Array[Node3D] = []

	# Multi-room 5x4 layout: outer Lv.1/Lv.2 wooden perimeter + inner Lv.3 Stone vault room (gx in [0,1], gz in [-2,-1])
	var layout: Dictionary = {}
	for gx in range(-2, 3):
		for gz in range(-2, 2):
			var is_vault := (gx >= 0 and gx <= 1 and gz >= -2 and gz <= -1)
			var td := {"floor": 3 if is_vault else 1}
			if gz == -2:
				td["wall_n"] = 3 if is_vault else 1
			if gz == 1:
				td["wall_s"] = 2 if gx == 0 else 1
			if gx == -2:
				td["wall_w"] = 1
			if gx == 2:
				td["wall_e"] = 2 if gz >= 0 else 1
			if is_vault and gx == 0:
				td["wall_w"] = 3
			if is_vault and gz == -1:
				td["wall_s"] = 3
			if is_vault and gx == 1:
				td["wall_e"] = 3
			layout["%d,%d" % [gx, gz]] = td

	var zone_ctx := {
		"root": zone_root,
		"player": player,
		"vfx": vfx,
		"nav_grid": nav_grid,
		"walls": walls,
		"chests": chests,
		"spawned_enemies": spawned_enemies,
		"spawn_pos": Vector3(0.0, 0.0, 8.5),
		"wave_spawns": [
			Vector3(-14.0, 0.0, 12.0),
			Vector3(14.0, 0.0, 12.0),
			Vector3(-14.0, 0.0, -12.0),
			Vector3(14.0, 0.0, -12.0),
		],
	}
	_active_zone_ctx = zone_ctx

	# Build floors and breakable walls
	for key in layout.keys():
		var parts := str(key).split(",")
		var gx := int(parts[0])
		var gz := int(parts[1])
		var cx := (float(gx) + 0.5) * tile_size
		var cz := (float(gz) + 0.5) * tile_size
		var td := layout[key] as Dictionary
		var flv := int(td.get("floor", 1))
		_spawn_raid_mesh(zone_root, "Floor_0%d" % clampi(flv, 1, 3), Vector3(cx, 0.0, cz), 0.0, Vector3(0.94, 1.0, 0.94), struct_mat)

		for pair in [
			["wall_n", Vector3(0.0, 0.0, -tile_size * 0.5), 0.0],
			["wall_s", Vector3(0.0, 0.0, tile_size * 0.5), 180.0],
			["wall_w", Vector3(-tile_size * 0.5, 0.0, 0.0), 90.0],
			["wall_e", Vector3(tile_size * 0.5, 0.0, 0.0), -90.0],
		]:
			var sk := str(pair[0])
			var wtier := int(td.get(sk, 0))
			if wtier <= 0:
				continue
			var wid := "wall_%d_%d_%s" % [gx, gz, sk]
			var wpos := Vector3(cx, 0.0, cz) + (pair[1] as Vector3)
			var ry := float(pair[2])
			var holder := Node3D.new()
			holder.name = wid
			holder.position = wpos
			holder.rotation_degrees.y = ry
			zone_root.add_child(holder)

			_spawn_raid_mesh(holder, "Wall_0%d" % clampi(wtier, 1, 3), Vector3.ZERO, 0.0, Vector3(0.96, 1.0, 1.0), struct_mat)
			var sb := StaticBody3D.new()
			sb.collision_layer = 1
			sb.position = Vector3(0.0, 1.25, 0.0)
			var cs := CollisionShape3D.new()
			var bs := BoxShape3D.new()
			bs.size = Vector3(tile_size, 2.5, 0.24)
			cs.shape = bs
			sb.add_child(cs)
			holder.add_child(sb)
			var wall_nav_id := -1
			if nav_grid != null:
				wall_nav_id = nav_grid.register_door_box(wpos + Vector3(0.0, 1.25, 0.0), Vector3(tile_size, 2.5, 0.24), Quaternion(Vector3.UP, deg_to_rad(ry)))

			var ic := InteractableComp.new()
			ic.interact_id = wid
			ic.interact_kind = "raid_wall"
			ic.display_name = "Стена Ур.%d (%s)" % [wtier, "Взрывчатка C4" if wtier == 3 else ("Железный топор" if wtier == 2 else "Топор")]
			ic.radius = 2.4
			ic.ring_radius = 0.85
			ic.add_to_group("interactables")
			holder.add_child(ic)

			walls[wid] = {
				"id": wid,
				"tier": wtier,
				"broken": false,
				"holder": holder,
				"collider": cs,
				"interactable": ic,
				"nav_id": wall_nav_id,
			}
			ic.interacted.connect(func(actor: Node3D) -> void:
				if actor is PlayerController:
					breach_wall(wid, (actor as PlayerController).inventory, zone_ctx)
			)

	# Place 4 raid chests (3 outer room chests + 1 high-value vault chest inside Lv.3 Stone room)
	var chest_specs := [
		{"id": "raid_chest_1", "name": "Сундук соседа #1", "pos": Vector3(-3.0, 0.0, 2.5), "items": [{"item_id": "pine_plank", "count": 15}, {"item_id": "iron_bar", "count": 10}, {"item_id": "medkit", "count": 3}]},
		{"id": "raid_chest_2", "name": "Сундук соседа #2", "pos": Vector3(-3.0, 0.0, -2.5), "items": [{"item_id": "glock", "count": 1}, {"item_id": "bolts", "count": 15}, {"item_id": "duct_tape", "count": 10}]},
		{"id": "raid_chest_3", "name": "Сундук соседа #3", "pos": Vector3(4.5, 0.0, 2.5), "items": [{"item_id": "oak_plank", "count": 10}, {"item_id": "copper_bar", "count": 6}, {"item_id": "gasoline", "count": 4}]},
		{"id": "raid_vault_chest", "name": "Хранилище соседа (Каменная комната)", "pos": Vector3(2.0, 0.0, -2.5), "items": [{"item_id": "ak47", "count": 1}, {"item_id": "steel_plate", "count": 6}, {"item_id": "factory_parts", "count": 5}, {"item_id": "c4_explosive", "count": 1}]},
	]
	for cs_d in chest_specs:
		var lc := LootContainer.new()
		lc.setup(str(cs_d["id"]), str(cs_d["name"]), "crate", "pine_crate", -1, 0.6)
		lc.position = cs_d["pos"] as Vector3
		var custom_items: Array[Dictionary] = []
		for it_v in (cs_d["items"] as Array):
			var it := it_v as Dictionary
			var def := ConfigDB.get_item(str(it["item_id"]))
			custom_items.append({"item_id": str(it["item_id"]), "count": int(it["count"]), "durability": int(def.get("durability", 0))})
		lc.items = custom_items
		var rcid := str(cs_d["id"])
		lc.container_opened.connect(func(_cid: String, opened_items: Array) -> void:
			on_raid_chest_opened(rcid, opened_items)
		)
		zone_root.add_child(lc)
		chests.append(lc)

	return zone_ctx


func breach_wall(wall_id: String, inv: InventoryComp, zone_ctx: Dictionary = {}) -> Dictionary:
	var ctx := _active_zone_ctx if zone_ctx.is_empty() else zone_ctx
	var walls: Dictionary = ctx.get("walls", {}) as Dictionary
	if not walls.has(wall_id):
		return {"ok": false, "reason": "Стена не найдена", "noise_added": 0, "waves": []}
	var w := walls[wall_id] as Dictionary
	if bool(w.get("broken", false)):
		return {"ok": false, "reason": "Стена уже разрушена", "noise_added": 0, "waves": []}

	var tier := int(w.get("tier", 1))
	var noise_add := NOISE_WALL_HATCHET
	if tier == 1:
		if inv != null and inv.count_item("hatchet") <= 0 and inv.count_item("iron_hatchet") <= 0:
			EventBus.toast_requested.emit("Для стены Ур.1 нужен Топор!")
			return {"ok": false, "reason": "Нужен Топор", "noise_added": 0, "waves": []}
		noise_add = NOISE_WALL_HATCHET
		AudioHub.play_sfx("sounds_builder_destroy", -2.0)
	elif tier == 2:
		if inv != null and inv.count_item("iron_hatchet") <= 0:
			EventBus.toast_requested.emit("Для стены Ур.2 нужен Железный топор!")
			return {"ok": false, "reason": "Нужен Железный топор", "noise_added": 0, "waves": []}
		noise_add = NOISE_WALL_HATCHET
		AudioHub.play_sfx("sounds_builder_destroy", -2.0)
	elif tier == 3:
		if inv != null:
			if inv.count_item("c4_explosive") <= 0:
				EventBus.toast_requested.emit("Для каменной стены Ур.3 нужна Взрывчатка C4!")
				return {"ok": false, "reason": "Нужна Взрывчатка C4", "noise_added": 0, "waves": []}
			inv.remove_item("c4_explosive", 1)
		noise_add = NOISE_WALL_C4
		AudioHub.play_sfx("sounds_weapons_c4_impact", -1.0)
	else:
		EventBus.toast_requested.emit("Стальную стену Ур.4 невозможно пробить!")
		return {"ok": false, "reason": "Сталь неразрушима", "noise_added": 0, "waves": []}

	w["broken"] = true
	var holder := w.get("holder", null) as Node3D
	if is_instance_valid(holder):
		holder.visible = false
	var cs := w.get("collider", null) as CollisionShape3D
	if is_instance_valid(cs):
		cs.disabled = true
	var ic := w.get("interactable", null) as InteractableComp
	if is_instance_valid(ic):
		ic.enabled = false
	var w_nav_id := int(w.get("nav_id", -1))
	var nav_g := ctx.get("nav_grid", null) as NavGrid
	if nav_g != null and w_nav_id >= 0:
		nav_g.set_door_open(w_nav_id, true)
	walls[wall_id] = w
	raid_walls_broken += 1

	var waves := add_noise(noise_add, "breach_lv%d" % tier)
	return {"ok": true, "tier": tier, "noise_added": noise_add, "noise_total": raid_noise, "waves": waves}


func _spawn_raid_wave(ctx: Dictionary, threshold: int, wdef: Dictionary) -> Array[Node3D]:
	var out: Array[Node3D] = []
	var root := ctx.get("root", null) as Node3D
	if not is_instance_valid(root):
		return out
	var player := ctx.get("player", null) as PlayerController
	var vfx := ctx.get("vfx", null) as VfxPool
	var nav := ctx.get("nav_grid", null) as NavGrid
	var spawns: Array = ctx.get("wave_spawns", [Vector3(-12.0, 0.0, 10.0)]) as Array
	var enemy_list: Array = wdef.get("enemies", []) as Array
	var spawned_arr: Array = ctx.get("spawned_enemies", []) as Array
	for i in range(enemy_list.size()):
		var eid := str(enemy_list[i])
		var sp: Vector3 = (spawns[i % spawns.size()] as Vector3) + Vector3(float(i) * 0.9, 0.0, 0.0)
		var uid := "raid_w%d_%d" % [threshold, i]
		if eid == "the_big_one":
			var bo := BigOneEnemy.new()
			root.add_child(bo)
			bo.setup_big_one(uid, player, nav, vfx)
			bo.global_position = sp
			out.append(bo)
			spawned_arr.append(bo)
		else:
			var ec := EnemyController.new()
			root.add_child(ec)
			ec.setup(eid, uid, -1, player, nav, vfx, false)
			ec.global_position = sp
			ec.alert_from_noise(sp)
			out.append(ec)
			spawned_arr.append(ec)
	return out


func _spawn_raid_mesh(parent: Node3D, mesh_name: String, pos: Vector3, rot_y_deg: float, sc: Vector3, mat: Material) -> void:
	var m := AssetRegistry.get_mesh(mesh_name)
	var mi := MeshInstance3D.new()
	if m != null:
		mi.mesh = m
		for si in range(m.get_surface_count()):
			mi.set_surface_override_material(si, mat)
	else:
		var bm := BoxMesh.new()
		bm.size = Vector3(1.95, 2.4, 0.22) if mesh_name.begins_with("Wall") else Vector3(1.98, 0.10, 1.98)
		mi.mesh = bm
		mi.material_override = mat
	mi.position = pos
	mi.rotation_degrees = Vector3(0.0, rot_y_deg, 0.0)
	mi.scale = sc
	parent.add_child(mi)


func to_save_dict() -> Dictionary:
	var tasks_out: Array[Dictionary] = []
	for t in active_tasks:
		tasks_out.append(t.duplicate(true))
	var thr_out: Array[int] = []
	for k in triggered_thresholds.keys():
		thr_out.append(int(k))
	return {
		"version": 1,
		"raiders_called": raiders_called,
		"active_tasks": tasks_out,
		"raid_base_unlocked": raid_base_unlocked,
		"raid_active": raid_active,
		"raid_share_pending": raid_share_pending,
		"current_raid_base": current_raid_base.duplicate(true),
		"raid_noise": raid_noise,
		"triggered_thresholds": thr_out,
		"big_one_spawned": big_one_spawned,
		"raid_loot_value": raid_loot_value,
		"raid_chests_opened": raid_chests_opened,
		"raid_walls_broken": raid_walls_broken,
		"raider_reputation": raider_reputation,
		"skull_threat_level": skull_threat_level,
		"revenge_raid_active": revenge_raid_active,
		"revenge_countdown_unix": revenge_countdown_unix,
		"raids_completed": raids_completed,
	}


func from_save_dict(d: Dictionary) -> void:
	reset()
	if d.is_empty():
		return
	raiders_called = bool(d.get("raiders_called", false))
	var t_in: Variant = d.get("active_tasks", null)
	if t_in is Array:
		for tv in (t_in as Array):
			if tv is Dictionary:
				active_tasks.append((tv as Dictionary).duplicate(true))
	raid_base_unlocked = bool(d.get("raid_base_unlocked", false))
	raid_active = bool(d.get("raid_active", false))
	raid_share_pending = bool(d.get("raid_share_pending", false))
	var cb_in: Variant = d.get("current_raid_base", null)
	if cb_in is Dictionary:
		current_raid_base = (cb_in as Dictionary).duplicate(true)
	raid_noise = clampi(int(d.get("raid_noise", 0)), 0, NOISE_MAX)
	var thr_in: Variant = d.get("triggered_thresholds", null)
	if thr_in is Array:
		for tv in (thr_in as Array):
			triggered_thresholds[int(tv)] = true
	big_one_spawned = bool(d.get("big_one_spawned", false))
	raid_loot_value = maxi(0, int(d.get("raid_loot_value", 0)))
	raid_chests_opened = maxi(0, int(d.get("raid_chests_opened", 0)))
	raid_walls_broken = maxi(0, int(d.get("raid_walls_broken", 0)))
	raider_reputation = clampi(int(d.get("raider_reputation", 0)), 0, 200)
	skull_threat_level = clampi(int(d.get("skull_threat_level", 0)), 0, MAX_SKULL_THREAT)
	revenge_raid_active = bool(d.get("revenge_raid_active", false))
	revenge_countdown_unix = maxi(0, int(d.get("revenge_countdown_unix", 0)))
	raids_completed = maxi(0, int(d.get("raids_completed", 0)))
	state_changed.emit()
