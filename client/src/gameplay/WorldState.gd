extends Node
## Autoload: WorldState — persistent world, travel, energy, Home Base, and Bunker Alfa 48h cycle state.

const MAX_ENERGY: int = 200
const ENERGY_REGEN_SEC: float = 300.0 # Exact LDoE 1 energy / 5 min (200 max)
const BUNKER_CYCLE_SEC: int = 48 * 3600
const GLOBAL_WALK_SPEED: float = 1.55
const GLOBAL_RUN_SPEED: float = 11.5
const GLOBAL_SEC_PER_ENERGY: float = 0.85

var current_location_id: String = "bunker_alfa"
var last_playable_location_id: String = "bunker_alfa"
var bunker_floor: int = 0 # 0=Surface, 1=Lobby, 2=Level0(2nd), 3=Level1(3rd), 4=Level2(4th)
var energy: float = 180.0
var coins: int = 25
var player_level: int = 18
var player_xp: int = 120
var extra_pocket_unlocked: bool = true

# Bunker Alfa state
var bunker_code: String = "42917"
var bunker_code_known: bool = true
var bunker_unlocked: bool = false
var bunker_hard_mode: bool = false
var bunker_reset_unix: int = 0
var bunker_specialist_rep: int = 0
var bunker_opened_doors: Dictionary = {}       # "floor:group_id" -> true
var bunker_opened_conveyors: Dictionary = {}   # "green"|"yellow"|"red" -> true
var bunker_container_states: Dictionary = {}   # "floor:chest_id" -> Array[Dictionary]
var bunker_killed_ids: Dictionary = {}         # "floor:enemy_id" -> true
var bunker_warm_gen_fixed: bool = false

# Home Base state
var home_tiles: Dictionary = {}       # "x,z" -> {"floor": 1, "wall_n": 0, ...}
var home_workbenches: Dictionary = {} # bench_id -> {"input":..., "output":..., "progress":...}
var home_chests: Dictionary = {}      # chest_id -> Array[Dictionary]

# Global Map travel state
var travel_active: bool = false
var travel_from: String = "bunker_alfa"
var travel_to: String = "bunker_alfa"
var travel_mode: String = "walk"
var travel_remaining: float = 0.0
var travel_total: float = 0.0

# User preferences (SettingsDialog)
var sound_enabled: bool = true
var music_enabled: bool = true
var mobile_hud_enabled: bool = true
var target_fps: int = 120


func _ready() -> void:
	if bunker_reset_unix <= 0:
		bunker_reset_unix = int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC


func _process(delta: float) -> void:
	if energy < float(MAX_ENERGY):
		energy = minf(float(MAX_ENERGY), energy + delta / ENERGY_REGEN_SEC)
	if travel_active:
		travel_remaining = maxf(0.0, travel_remaining - delta)
		if travel_remaining <= 0.0:
			travel_active = false
			last_playable_location_id = travel_to
			if last_playable_location_id == "bunker_alfa":
				bunker_floor = 0
			EventBus.travel_arrived.emit(travel_to)
			EventBus.world_state_changed.emit()
	# Tick persistent timed Home Base workbench production queues!
	for bid in home_workbenches.keys():
		var wb := home_workbenches[bid] as Dictionary
		var q_cnt := int(wb.get("queued", 0))
		if q_cnt > 0:
			var dur := maxf(1.0, float(wb.get("dur", 6.0)))
			var prog := float(wb.get("progress", 0.0)) + delta
			if prog >= dur:
				prog -= dur
				wb["queued"] = q_cnt - 1
				wb["ready"] = int(wb.get("ready", 0)) + int(wb.get("out_per", 1))
			wb["progress"] = prog if int(wb["queued"]) > 0 else 0.0
			home_workbenches[bid] = wb


func get_xp_for_next_level() -> int:
	return 100 + player_level * 45


func add_xp(amount: int) -> void:
	if amount <= 0:
		return
	player_xp += amount
	while player_xp >= get_xp_for_next_level():
		player_xp -= get_xp_for_next_level()
		player_level += 1
		EventBus.toast_requested.emit("Новый уровень: %d!" % player_level)
	EventBus.player_xp_changed.emit(player_level, player_xp, get_xp_for_next_level())


func get_bunker_reset_remaining_str() -> String:
	var rem := maxi(0, bunker_reset_unix - int(Time.get_unix_time_from_system()))
	var h := rem / 3600
	var m := (rem % 3600) / 60
	var s := rem % 60
	return "%02d:%02d:%02d" % [h, m, s]


func is_door_opened(floor_idx: int, group_id: String) -> bool:
	return bunker_opened_doors.has("%d:%s" % [floor_idx, group_id])


func mark_door_opened(floor_idx: int, group_id: String) -> void:
	bunker_opened_doors["%d:%s" % [floor_idx, group_id]] = true
	EventBus.bunker_state_changed.emit()


func mark_enemy_killed(floor_idx: int, enemy_uid: String) -> void:
	bunker_killed_ids["%d:%s" % [floor_idx, enemy_uid]] = true


func is_enemy_killed(floor_idx: int, enemy_uid: String) -> bool:
	return bunker_killed_ids.has("%d:%s" % [floor_idx, enemy_uid])


func reset_bunker_cycle(hard_mode: bool = false) -> void:
	bunker_hard_mode = hard_mode
	bunker_opened_doors.clear()
	bunker_opened_conveyors.clear()
	bunker_container_states.clear()
	bunker_killed_ids.clear()
	bunker_reset_unix = int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC
	EventBus.bunker_state_changed.emit()


static func calc_travel_stats(dist_units: float) -> Dictionary:
	# Exact decompiled GlobalMapMovement::CalcWaitTime (RVA 0x5DC77D8) & GetBoostPrice (RVA 0x5DC7D6C):
	# walk_time = min(86400, ceil(dist / walk_speed))
	# energy_cost = min(MAX_ENERGY, ceil(walk_time / sec_per_energy))
	var d := maxf(1.0, dist_units)
	var walk_sec := minf(86400.0, ceilf(d / GLOBAL_WALK_SPEED))
	var run_sec := clampf(ceilf(d / GLOBAL_RUN_SPEED), 1.4, 3.5)
	var ecost := mini(MAX_ENERGY, maxi(4, int(ceilf(walk_sec / GLOBAL_SEC_PER_ENERGY))))
	return {"walk_sec": walk_sec, "run_sec": run_sec, "energy_cost": ecost}


func start_travel(to_loc: String, run_mode: bool, dist_units: float) -> bool:
	if to_loc == last_playable_location_id and not travel_active:
		return true
	var st := calc_travel_stats(dist_units)
	var energy_cost := int(st["energy_cost"])
	if run_mode:
		if int(energy) < energy_cost:
			EventBus.toast_requested.emit("Недостаточно энергии (%d/%d)" % [int(energy), energy_cost])
			return false
		energy -= float(energy_cost)
		travel_total = float(st["run_sec"])
	else:
		travel_total = float(st["walk_sec"])
	travel_from = last_playable_location_id
	travel_to = to_loc
	travel_mode = "run" if run_mode else "walk"
	travel_remaining = travel_total
	travel_active = true
	EventBus.world_state_changed.emit()
	return true


func get_boost_energy_cost() -> int:
	if not travel_active or travel_mode == "run":
		return 0
	return mini(MAX_ENERGY, maxi(1, int(ceilf(travel_remaining / GLOBAL_SEC_PER_ENERGY))))


func boost_active_travel() -> bool:
	if not travel_active or travel_mode == "run":
		return false
	var cost := get_boost_energy_cost()
	if int(energy) < cost:
		EventBus.toast_requested.emit("Недостаточно энергии (%d/%d)" % [int(energy), cost])
		return false
	energy -= float(cost)
	var frac_done := 1.0 - clampf(travel_remaining / maxf(0.01, travel_total), 0.0, 0.98)
	var new_rem := clampf(travel_remaining * 0.14, 1.0, 2.4)
	travel_mode = "run"
	travel_remaining = new_rem
	travel_total = new_rem / maxf(0.02, 1.0 - frac_done)
	EventBus.world_state_changed.emit()
	return true


func cancel_travel() -> void:
	if not travel_active:
		return
	travel_active = false
	travel_to = travel_from
	travel_remaining = 0.0
	EventBus.world_state_changed.emit()


func create_bunker_starter_inventory(inv: InventoryComp, equip: EquipmentComp) -> void:
	equip.set_slot("backpack", {"item_id": "military_backpack", "count": 1, "durability": 0} if not ConfigDB.get_item("military_backpack").is_empty() else {"item_id": "basic_backpack", "count": 1, "durability": 0})
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS + equip.get_bonus_slots())
	equip.set_slot("head", {"item_id": "tactical_hat", "count": 1, "durability": 120})
	equip.set_slot("torso", {"item_id": "tactical_jacket", "count": 1, "durability": 120})
	equip.set_slot("legs", {"item_id": "tactical_pants", "count": 1, "durability": 120})
	equip.set_slot("feet", {"item_id": "tactical_boots", "count": 1, "durability": 120})
	equip.set_slot("weapon", {"item_id": "ak47", "count": 1, "durability": 100})
	equip.set_slot("quick_1", {"item_id": "bandage", "count": 20, "durability": 0})
	equip.set_slot("quick_2", {"item_id": "glock", "count": 1, "durability": 80})

	inv.add_item("machete", 1)
	inv.add_item("crowbar", 1)
	inv.add_item("hatchet", 1)
	inv.add_item("pickaxe", 1)
	inv.add_item("glock", 1)
	inv.add_item("shotgun", 1)
	inv.add_item("coupon_green", 25)
	inv.add_item("coupon_yellow", 30)
	inv.add_item("coupon_red", 35)
	inv.add_item("medkit", 10)
	inv.add_item("berries", 20)
	inv.add_item("wood_log", 20)
	inv.add_item("stone", 20)
	inv.add_item("iron_ore", 12)
	inv.add_item("cloth", 15)
	inv.add_item("rope", 10)


func serialize() -> Dictionary:
	return {
		"current_location_id": current_location_id,
		"last_playable_location_id": last_playable_location_id,
		"bunker_floor": bunker_floor,
		"energy": energy,
		"coins": coins,
		"player_level": player_level,
		"player_xp": player_xp,
		"extra_pocket_unlocked": extra_pocket_unlocked,
		"bunker_code": bunker_code,
		"bunker_code_known": bunker_code_known,
		"bunker_unlocked": bunker_unlocked,
		"bunker_hard_mode": bunker_hard_mode,
		"bunker_reset_unix": bunker_reset_unix,
		"bunker_specialist_rep": bunker_specialist_rep,
		"bunker_opened_doors": bunker_opened_doors,
		"bunker_opened_conveyors": bunker_opened_conveyors,
		"bunker_container_states": bunker_container_states,
		"bunker_killed_ids": bunker_killed_ids,
		"bunker_warm_gen_fixed": bunker_warm_gen_fixed,
		"home_tiles": home_tiles,
		"home_workbenches": home_workbenches,
		"home_chests": home_chests,
		"sound_enabled": sound_enabled,
		"music_enabled": music_enabled,
		"mobile_hud_enabled": mobile_hud_enabled,
		"target_fps": target_fps,
	}


func deserialize(d: Dictionary) -> void:
	current_location_id = str(d.get("current_location_id", "bunker_alfa"))
	var fallback_last := current_location_id if current_location_id != "global_map" else "bunker_alfa"
	last_playable_location_id = str(d.get("last_playable_location_id", fallback_last))
	bunker_floor = int(d.get("bunker_floor", 0))
	energy = float(d.get("energy", 180.0))
	coins = int(d.get("coins", 25))
	player_level = int(d.get("player_level", 18))
	player_xp = int(d.get("player_xp", 120))
	extra_pocket_unlocked = bool(d.get("extra_pocket_unlocked", true))
	bunker_code = str(d.get("bunker_code", "42917"))
	bunker_code_known = bool(d.get("bunker_code_known", true))
	bunker_unlocked = bool(d.get("bunker_unlocked", false))
	bunker_hard_mode = bool(d.get("bunker_hard_mode", false))
	bunker_reset_unix = int(d.get("bunker_reset_unix", int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC))
	bunker_specialist_rep = int(d.get("bunker_specialist_rep", 0))
	bunker_opened_doors = (d.get("bunker_opened_doors", {}) as Dictionary).duplicate(true)
	bunker_opened_conveyors = (d.get("bunker_opened_conveyors", {}) as Dictionary).duplicate(true)
	bunker_container_states = (d.get("bunker_container_states", {}) as Dictionary).duplicate(true)
	bunker_killed_ids = (d.get("bunker_killed_ids", {}) as Dictionary).duplicate(true)
	bunker_warm_gen_fixed = bool(d.get("bunker_warm_gen_fixed", false))
	home_tiles = (d.get("home_tiles", {}) as Dictionary).duplicate(true)
	home_workbenches = (d.get("home_workbenches", {}) as Dictionary).duplicate(true)
	home_chests = (d.get("home_chests", {}) as Dictionary).duplicate(true)
	sound_enabled = bool(d.get("sound_enabled", true))
	music_enabled = bool(d.get("music_enabled", true))
	mobile_hud_enabled = bool(d.get("mobile_hud_enabled", true))
	target_fps = int(d.get("target_fps", 120))
