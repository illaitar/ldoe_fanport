extends Node
## Autoload: WorldState — persistent world, travel, energy, Home Base, and Bunker Alfa 48h cycle state.

const MAX_ENERGY: int = 200
const MAX_CHOPPER_FUEL: float = 200.0
const ENERGY_REGEN_SEC: float = 300.0 # Exact LDoE 1 energy / 5 min (200 max)
const BUNKER_CYCLE_SEC: int = 48 * 3600
const HORDE_CYCLE_SEC: int = 24 * 3600
const GLOBAL_WALK_SPEED: float = 1.55
const GLOBAL_RUN_SPEED: float = 11.5
const GLOBAL_RIDE_SPEED: float = 22.0
const GLOBAL_SEC_PER_ENERGY: float = 0.85
const PERSISTENT_CORPSE_LOCATIONS := ["home_base", "bunker_alfa", "bunker_bravo", "port", "sewers", "genesis_lab", "watchtower_north", "watchtower_east", "motel", "police_station", "gas_station", "floppy_forest", "farm"]
const ZONE_CYCLE_SEC := {
	"motel": 36 * 3600,
	"farm": 48 * 3600,
	"police_station": 72 * 3600,
	"gas_station": 48 * 3600,
	"bunker_bravo": 48 * 3600,
	"port": 48 * 3600,
	"sewers": 48 * 3600,
	"genesis_lab": 48 * 3600,
}
const CHOPPER_REQUIRED_PARTS := {"chopper_wheel": 2, "chopper_fork": 1, "chopper_gastank": 1, "engine_parts": 10}

var player_name: String = "Выживший"
var current_location_id: String = "home_base"
var last_playable_location_id: String = "home_base"
var bunker_floor: int = 0 # 0=Surface, 1=Lobby, 2=Level0(2nd), 3=Level1(3rd), 4=Level2(4th)
var energy: float = 180.0
var coins: int = 25
var player_level: int = 18
var player_xp: int = 120
var blueprint_points: int = 15
var unlocked_recipes: Dictionary = {}
var extra_pocket_unlocked: bool = true

# Chopper motorcycle & world progression state (pre-assembled & fueled for immediate driving tests!)
var chopper_built: bool = true
var chopper_parts: Dictionary = {"chopper_wheel": 2, "chopper_fork": 1, "chopper_gastank": 1, "engine_parts": 10}
var chopper_fuel: float = 200.0
var chopper_trunk: Dictionary = {"capacity": 4, "slots": [], "rear_cargo": ""}
var arrived_by_chopper: bool = false
var floppy_unlocked: bool = false
var police_wave_best: int = 0
var player_corpses: Dictionary = {} # "loc:floor" -> {"pos": [x, z], "items": Array[Dictionary]}
var last_death_had_corpse: bool = false
var last_death_loc_name: String = ""
var home_furniture_data: Dictionary = {}
var weapon_mods: WeaponModSystem = WeaponModSystem.new()
var perks: PerkAndEffectSystem = PerkAndEffectSystem.new()
var event_director: GlobalEventDirector = GlobalEventDirector.new()
var dog_kennel: DogKennelSystem = DogKennelSystem.new()
var endgame_vehicles: EndgameVehiclesSystem = EndgameVehiclesSystem.new()
var survivors_path: SurvivorsPathSystem = SurvivorsPathSystem.new()
var settlement: SettlementSystem = SettlementSystem.new()
var raid_sys: RaidSystem = RaidSystem.new()
var day_night_hour: float = 10.5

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
var bunker_gas_valve_closed: bool = false
var horde_next_unix: int = 0
var last_workbench_unix: int = 0
var home_pickup_loot: Array[Dictionary] = []
var home_pickup_initialized: bool = false
var zone_reset_unix: Dictionary = {}             # loc_id -> int unix
var zone_container_states: Dictionary = {}       # "loc:floor:cid" -> Array[Dictionary]
var zone_killed_ids: Dictionary = {}             # "loc:floor:uid" -> true

# Home Base state
var home_intro_shown: bool = false
var home_starter_zombie_killed: bool = false
var home_house_zombie_killed: bool = false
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
	bunker_code = compute_daily_bunker_code()
	if horde_next_unix <= 0:
		horde_next_unix = int(Time.get_unix_time_from_system()) + HORDE_CYCLE_SEC
	if last_workbench_unix <= 0:
		last_workbench_unix = int(Time.get_unix_time_from_system())
	_ensure_starter_blueprints()


static func compute_daily_bunker_code(unix_sec: int = -1) -> String:
	# Exact deterministic daily code from CodeLocation (RVA 0x5e32754): changes every 86400s UTC!
	var now_s := unix_sec if unix_sec >= 0 else int(Time.get_unix_time_from_system())
	var period := int(now_s / 86400)
	var out := ""
	for i in range(5):
		var seed_v := int((period * 2654435761 + i * i * 40503 + 1013904223) & 0x7FFFFFFF)
		var digit := int((seed_v >> 8) % 10)
		out += str(digit)
	return out


func unlock_bunker_cycle() -> void:
	# Exact CodeLocation.Enter (RVA 0x5e33420): 48h timer starts ONLY when entering the valid daily code!
	if not bunker_unlocked:
		bunker_unlocked = true
		bunker_reset_unix = int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC
		EventBus.bunker_state_changed.emit()


func activate_bunker_hard_mode() -> void:
	# Exact HardModeTerminalDialog: resets Floors 2-4 into Hard Mode while PRESERVING remaining 48h timer!
	bunker_hard_mode = true
	bunker_opened_doors.clear()
	bunker_killed_ids.clear()
	bunker_warm_gen_fixed = false
	bunker_gas_valve_closed = false
	for k in bunker_container_states.keys().duplicate():
		if not str(k).begins_with("0:") and not str(k).begins_with("1:"):
			bunker_container_states.erase(k)
	if bunker_reset_unix <= 0:
		bunker_reset_unix = int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC
	EventBus.bunker_state_changed.emit()


func trigger_horde_attack() -> int:
	# Sweeps 1 random edge of Home Base; Spike Traps absorb power first, Lv.1-2 wood walls break, Lv.3+ hold!
	var power := 6
	if not home_furniture_data.is_empty():
		var tmp_fs := BaseFurnitureSystem.new()
		tmp_fs.from_save_dict(home_furniture_data)
		var trap_res := tmp_fs.apply_horde_damage_to_traps(power)
		var absorbed := int(trap_res.get("horde_power_absorbed", 0))
		if absorbed > 0:
			power = maxi(0, power - absorbed)
			home_furniture_data = tmp_fs.to_save_dict()
	var broken := 0
	var edge_keys := ["wall_s", "wall_n", "wall_e", "wall_w"]
	var pick_edge: String = edge_keys[randi() % edge_keys.size()]
	for tile_k in home_tiles.keys():
		if power <= 0:
			break
		var td := (home_tiles[tile_k] as Dictionary).duplicate(true)
		var wv := int(td.get(pick_edge, 0))
		if wv in [1, 2, 10, 20]: # Lv.1-2 wood wall, window, or wood door
			var cost := 2 if wv == 1 else 3
			if power >= cost:
				td.erase(pick_edge)
				home_tiles[tile_k] = td
				power -= cost
				broken += 1
		elif wv >= 3 and wv <= 4:
			# Lv.3 Stone / Lv.4 Steel completely stops Horde!
			power = 0
			break
	horde_next_unix = int(Time.get_unix_time_from_system()) + HORDE_CYCLE_SEC
	EventBus.world_state_changed.emit()
	return broken


func _ensure_starter_blueprints() -> void:
	if not unlocked_recipes.is_empty():
		return
	for rid in [
		"hatchet", "pickaxe", "spear", "basic_backpack", "bandage",
		"rag_cap", "rag_shirt", "rag_pants", "rag_boots",
		"cloth", "rope", "small_box", "campfire", "wood_bench",
		"furnace", "garden_bed", "rain_catcher", "radio", "sewing_table",
		"leather", "nails", "crowbar", "baseball_bat",
	]:
		unlocked_recipes[rid] = true


func is_recipe_unlocked(recipe_id: String) -> bool:
	_ensure_starter_blueprints()
	return bool(unlocked_recipes.get(recipe_id, false))


func unlock_recipe(recipe: Dictionary) -> bool:
	var rid := str(recipe.get("id", ""))
	if rid.is_empty():
		return false
	if is_recipe_unlocked(rid):
		return true
	var req_lvl := int(recipe.get("required_level", 1))
	var bp_cost := int(recipe.get("bp_cost", 1))
	if player_level < req_lvl:
		EventBus.toast_requested.emit("Требуется уровень %d!" % req_lvl)
		return false
	if blueprint_points < bp_cost:
		EventBus.toast_requested.emit("Недостаточно очков чертежей (%d/%d)!" % [blueprint_points, bp_cost])
		return false
	blueprint_points -= bp_cost
	unlocked_recipes[rid] = true
	AudioHub.play_sfx("sounds_character_craft_success", -3.0)
	EventBus.toast_requested.emit("Чертёж «%s» изучен!" % str(recipe.get("name", rid)))
	EventBus.world_state_changed.emit()
	return true


func add_chopper_part(item_id: String, inv: InventoryComp) -> bool:
	if chopper_built or not CHOPPER_REQUIRED_PARTS.has(item_id):
		return false
	var need := int(CHOPPER_REQUIRED_PARTS[item_id])
	var cur := int(chopper_parts.get(item_id, 0))
	if cur >= need:
		EventBus.toast_requested.emit("Эта деталь уже установлена полностью!")
		return false
	if inv.count_item(item_id) <= 0:
		EventBus.toast_requested.emit("Нет нужной детали в инвентаре!")
		return false
	inv.remove_item(item_id, 1)
	chopper_parts[item_id] = cur + 1
	AudioHub.play_sfx("audio_sounds_builder_landing", -3.0)
	var all_done := true
	for k in CHOPPER_REQUIRED_PARTS.keys():
		if int(chopper_parts.get(k, 0)) < int(CHOPPER_REQUIRED_PARTS[k]):
			all_done = false
			break
	if all_done:
		chopper_built = true
		chopper_fuel = maxf(chopper_fuel, 60.0)
		notify_progression_event("assemble_vehicle", "chopper", 1)
		AudioHub.play_sfx("sounds_chopper_start_engine", -2.0)
		EventBus.toast_requested.emit("Чоппер собран! На глобальной карте открыта кнопка «Ехать»!")
	else:
		EventBus.toast_requested.emit("Деталь установлена в чоппер (%d/%d)" % [cur + 1, need])
	EventBus.world_state_changed.emit()
	return true


func refuel_chopper(inv: InventoryComp) -> bool:
	if chopper_fuel >= MAX_CHOPPER_FUEL:
		EventBus.toast_requested.emit("Бак чоппера уже полон!")
		return false
	if inv.count_item("gasoline") <= 0:
		EventBus.toast_requested.emit("Нужен бензин в инвентаре!")
		return false
	inv.remove_item("gasoline", 1)
	chopper_fuel = minf(MAX_CHOPPER_FUEL, chopper_fuel + 25.0)
	notify_progression_event("refuel_vehicle", "chopper", 1)
	AudioHub.play_sfx("sounds_interface_fuel", -3.0)
	EventBus.toast_requested.emit("Чоппер заправлен (+25 топлива: %d/%d)" % [int(chopper_fuel), int(MAX_CHOPPER_FUEL)])
	EventBus.world_state_changed.emit()
	return true


func record_player_death(loc_id: String, floor_idx: int, death_pos: Vector3, inv: InventoryComp, equip: EquipmentComp) -> bool:
	var dropped: Array[Dictionary] = []
	if inv != null:
		for i in range(inv.get_capacity()):
			var s := inv.get_slot(i)
			if not InventoryComp.is_slot_empty(s):
				dropped.append(s.duplicate(true))
				inv.set_slot(i, {})
	if equip != null:
		for sk in EquipmentComp.SLOTS:
			var es := equip.get_slot(sk)
			if not InventoryComp.is_slot_empty(es):
				dropped.append(es.duplicate(true))
				equip.set_slot(sk, {})
	if inv != null:
		inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS)

	last_death_loc_name = str(ConfigDB.get_location(loc_id).get("name", loc_id))
	var persistent := loc_id in PERSISTENT_CORPSE_LOCATIONS
	if loc_id == "sewers" and bool(EndgameLocationZone.state.get("sewer_upper_risk_active", false)):
		persistent = false
	last_death_had_corpse = persistent and not dropped.is_empty()
	if persistent and not dropped.is_empty():
		var key := "%s:%d" % [loc_id, floor_idx]
		player_corpses[key] = {
			"pos": [death_pos.x, death_pos.z],
			"items": dropped,
		}
		EventBus.world_state_changed.emit()
		return true
	EventBus.world_state_changed.emit()
	return false


func get_corpse_at(loc_id: String, floor_idx: int) -> Dictionary:
	var key := "%s:%d" % [loc_id, floor_idx]
	return (player_corpses.get(key, {}) as Dictionary).duplicate(true)


func set_corpse_items(loc_id: String, floor_idx: int, items: Array[Dictionary]) -> void:
	var key := "%s:%d" % [loc_id, floor_idx]
	if items.is_empty():
		player_corpses.erase(key)
	elif player_corpses.has(key):
		var c := player_corpses[key] as Dictionary
		c["items"] = items.duplicate(true)
		player_corpses[key] = c
	EventBus.world_state_changed.emit()


func _process(delta: float) -> void:
	if energy < float(MAX_ENERGY):
		energy = minf(float(MAX_ENERGY), energy + delta / ENERGY_REGEN_SEC)
	if travel_active:
		travel_remaining = maxf(0.0, travel_remaining - delta)
		if travel_remaining <= 0.0:
			travel_active = false
			arrived_by_chopper = (travel_mode == "ride")
			last_playable_location_id = travel_to
			if last_playable_location_id == "bunker_alfa":
				bunker_floor = 0
			EventBus.travel_arrived.emit(travel_to)
			EventBus.world_state_changed.emit()
	# Check Bunker Alfa 48h cycle expiration (CodeLocation: relocks elevator & clears underground corpses!)
	var now_u := int(Time.get_unix_time_from_system())
	bunker_code = compute_daily_bunker_code(now_u)
	if bunker_unlocked and bunker_reset_unix > 0 and now_u >= bunker_reset_unix:
		reset_bunker_cycle(false)
		bunker_unlocked = false
		bunker_reset_unix = 0
		for ck in player_corpses.keys().duplicate():
			if str(ck).begins_with("bunker_alfa:"):
				player_corpses.erase(ck)
		EventBus.toast_requested.emit("Цикл Бункера «Альфа» истёк! Введите новый код дня.")
	# Check persistent zone 36h/48h/72h cycle expirations
	for zloc in ZONE_CYCLE_SEC.keys():
		var zloc_s := str(zloc)
		var zexp := int(zone_reset_unix.get(zloc_s, 0))
		if zexp > 0 and now_u >= zexp:
			clear_zone_persistence(zloc_s)
			if zloc_s == "bunker_bravo":
				BunkerBravoZone.radiation_level = 0.0
			for ck2 in player_corpses.keys().duplicate():
				if str(ck2).begins_with(zloc_s + ":"):
					player_corpses.erase(ck2)
	# Check Revenge Raid expiration
	if raid_sys != null and raid_sys.revenge_raid_active and raid_sys.revenge_end_unix > 0 and now_u >= raid_sys.revenge_end_unix:
		var rev := raid_sys.simulate_revenge_raid_on_home(home_tiles)
		var b_walls := int(rev.get("broken_walls", 0))
		if b_walls > 0:
			EventBus.toast_requested.emit("Рейдеры отомстили за скупую долю! Разрушено стен базы: %d." % b_walls)
		else:
			EventBus.toast_requested.emit("Рейдеры напали на базу, но ваши стены выдержали!")
	# Check 24h Zombie Horde arrival
	if horde_next_unix > 0 and now_u >= horde_next_unix:
		var brk := trigger_horde_attack()
		if brk > 0:
			EventBus.toast_requested.emit("Орда зомби атаковала базу! Разрушено деревянных стен: %d." % brk)
		else:
			EventBus.toast_requested.emit("Орда зомби прошла мимо — укреплённые стены выдержали!")
	_tick_workbenches(delta)
	if weapon_mods != null:
		weapon_mods.tick_cooldowns(delta)
	if dog_kennel != null:
		dog_kennel.tick(delta)
	if event_director != null:
		var ev_res := event_director.tick(now_u, energy, chopper_built)
		if current_location_id == "global_map":
			for ev in (ev_res.get("spawned", []) as Array):
				if ev is Dictionary:
					EventBus.toast_requested.emit("На карте появилось событие: %s" % str((ev as Dictionary).get("name", "")))
	last_workbench_unix = now_u


func _tick_workbenches(elapsed: float) -> void:
	# Exact libil2cpp.so FuelWorkbench::InnerUpdate (RVA 0x5E7D85C) & Refuel (RVA 0x5E7BA90):
	# 1. While elapsed > 0 and recipe can run (queued > 0, ready < 20):
	#    if fuel_sec <= 0: Refuel() pops 1 item from fuel_stack into fuel_sec (or stops work).
	#    dt = min(elapsed, fuel_sec); burn fuel_sec -= dt; advance craft progress.
	# 2. After loop: if elapsed > 0 and active fuel_sec > 0 (lit log in firebox),
	#    fuel_sec = max(0.0, fuel_sec - elapsed) WITHOUT refueling a new log while idle.
	if elapsed <= 0.0:
		return
	for bid in home_workbenches.keys():
		var wb := home_workbenches[bid] as Dictionary
		var q_cnt := int(wb.get("queued", 0))
		var r_cnt := int(wb.get("ready", 0))
		var needs_fuel := bool(wb.get("needs_fuel", false))
		var fuel_sec := maxf(0.0, float(wb.get("fuel_sec", 0.0)))
		var fuel_stack_cnt := maxi(0, int(wb.get("fuel_stack_count", 0)))
		var fuel_unit_sec := maxf(1.0, float(wb.get("fuel_unit_sec", 20.0)))
		var dur := maxf(1.0, float(wb.get("dur", 6.0)))
		var prog := maxf(0.0, float(wb.get("progress", 0.0)))
		var out_per := maxi(1, int(wb.get("out_per", 1)))
		var rem_dt := elapsed

		while rem_dt > 0.0 and q_cnt > 0 and r_cnt < 20:
			if needs_fuel:
				if fuel_sec <= 0.0:
					if fuel_stack_cnt <= 0:
						break
					fuel_stack_cnt -= 1
					fuel_sec = fuel_unit_sec
					wb["fuel_max"] = fuel_sec
				var step := minf(rem_dt, fuel_sec)
				fuel_sec = maxf(0.0, fuel_sec - step)
				rem_dt -= step
				prog += step
			else:
				prog += rem_dt
				rem_dt = 0.0

			while prog >= dur and q_cnt > 0 and r_cnt < 20:
				prog -= dur
				q_cnt -= 1
				r_cnt = mini(20, r_cnt + out_per)

			if q_cnt <= 0 or r_cnt >= 20:
				prog = 0.0
				break

		# Exact FuelWorkbench::InnerUpdate post-loop (0x5E81F3C..0x5E81F70): active lit fuel burns out while idle.
		if needs_fuel and rem_dt > 0.0 and fuel_sec > 0.0:
			fuel_sec = maxf(0.0, fuel_sec - rem_dt)

		wb["queued"] = q_cnt
		wb["ready"] = r_cnt
		wb["progress"] = prog if (q_cnt > 0 and r_cnt < 20) else 0.0
		if needs_fuel:
			wb["fuel_sec"] = fuel_sec
			if wb.has("fuel_stack_count") or fuel_stack_cnt > 0:
				wb["fuel_stack_count"] = fuel_stack_cnt
		home_workbenches[bid] = wb


func get_xp_for_next_level() -> int:
	return 100 + player_level * 45


func add_xp(amount: int) -> void:
	if amount <= 0:
		return
	var mult := 1.0 + (dog_kennel.get_xp_bonus() if dog_kennel != null else 0.0)
	player_xp += int(round(float(amount) * mult))
	while player_xp >= get_xp_for_next_level():
		player_xp -= get_xp_for_next_level()
		player_level += 1
		blueprint_points += 3
		if perks != null:
			perks.pending_perk_points += 1
			EventBus.modal_opened.emit("level_up_perk")
		AudioHub.play_sfx("sounds_character_level_up", -2.0)
		EventBus.toast_requested.emit("Новый уровень: %d! (+3 очка чертежей, доступен навык!)" % player_level)
	EventBus.player_xp_changed.emit(player_level, player_xp, get_xp_for_next_level())


func notify_progression_event(event_kind: String, target_id: String = "", amount: int = 1) -> void:
	if survivors_path != null:
		survivors_path.on_event(event_kind, target_id, amount)
	if raid_sys != null:
		raid_sys.on_event(event_kind, target_id, amount)


func get_bunker_reset_remaining_str() -> String:
	if not bunker_unlocked or bunker_reset_unix <= 0:
		return "Закрыт"
	var rem := maxi(0, bunker_reset_unix - int(Time.get_unix_time_from_system()))
	var h := rem / 3600
	var m := (rem % 3600) / 60
	var s := rem % 60
	return "%02d:%02d:%02d" % [h, m, s]


func get_horde_remaining_str() -> String:
	var rem := maxi(0, horde_next_unix - int(Time.get_unix_time_from_system()))
	var h := rem / 3600
	var m := (rem % 3600) / 60
	return "%02d:%02d" % [h, m]


func is_door_opened(floor_idx: int, group_id: String) -> bool:
	return bunker_opened_doors.has("%d:%s" % [floor_idx, group_id])


func mark_door_opened(floor_idx: int, group_id: String) -> void:
	bunker_opened_doors["%d:%s" % [floor_idx, group_id]] = true
	EventBus.bunker_state_changed.emit()


func mark_enemy_killed(floor_idx: int, enemy_uid: String) -> void:
	bunker_killed_ids["%d:%s" % [floor_idx, enemy_uid]] = true


func is_enemy_killed(floor_idx: int, enemy_uid: String) -> bool:
	return bunker_killed_ids.has("%d:%s" % [floor_idx, enemy_uid])


func ensure_zone_cycle(loc_id: String) -> void:
	if not ZONE_CYCLE_SEC.has(loc_id):
		return
	var now_u := int(Time.get_unix_time_from_system())
	var cur_exp := int(zone_reset_unix.get(loc_id, 0))
	if cur_exp <= 0 or now_u >= cur_exp:
		if cur_exp > 0 and now_u >= cur_exp:
			clear_zone_persistence(loc_id)
		zone_reset_unix[loc_id] = now_u + int(ZONE_CYCLE_SEC[loc_id])


func get_zone_reset_remaining_str(loc_id: String) -> String:
	var exp_u := int(zone_reset_unix.get(loc_id, 0))
	if exp_u <= 0:
		return ""
	var rem := maxi(0, exp_u - int(Time.get_unix_time_from_system()))
	var h := rem / 3600
	var m := (rem % 3600) / 60
	return "%02d:%02d" % [h, m]


func has_zone_container_state(loc_id: String, floor_idx: int, cid: String) -> bool:
	return zone_container_states.has("%s:%d:%s" % [loc_id, floor_idx, cid])


func get_zone_container_state(loc_id: String, floor_idx: int, cid: String) -> Array:
	return zone_container_states.get("%s:%d:%s" % [loc_id, floor_idx, cid], []) as Array


func set_zone_container_state(loc_id: String, floor_idx: int, cid: String, items: Array) -> void:
	ensure_zone_cycle(loc_id)
	zone_container_states["%s:%d:%s" % [loc_id, floor_idx, cid]] = items.duplicate(true)


func mark_zone_enemy_killed(loc_id: String, floor_idx: int, enemy_uid: String) -> void:
	ensure_zone_cycle(loc_id)
	zone_killed_ids["%s:%d:%s" % [loc_id, floor_idx, enemy_uid]] = true


func is_zone_enemy_killed(loc_id: String, floor_idx: int, enemy_uid: String) -> bool:
	return zone_killed_ids.has("%s:%d:%s" % [loc_id, floor_idx, enemy_uid])


func clear_zone_persistence(loc_id: String) -> void:
	zone_reset_unix.erase(loc_id)
	var pfx := loc_id + ":"
	for k in zone_container_states.keys().duplicate():
		if str(k).begins_with(pfx):
			zone_container_states.erase(k)
	for k in zone_killed_ids.keys().duplicate():
		if str(k).begins_with(pfx):
			zone_killed_ids.erase(k)


func reset_bunker_cycle(hard_mode: bool = false) -> void:
	bunker_hard_mode = hard_mode
	bunker_opened_doors.clear()
	bunker_opened_conveyors.clear()
	bunker_container_states.clear()
	bunker_killed_ids.clear()
	bunker_warm_gen_fixed = false
	bunker_gas_valve_closed = false
	bunker_reset_unix = int(Time.get_unix_time_from_system()) + BUNKER_CYCLE_SEC
	EventBus.bunker_state_changed.emit()


static func calc_travel_stats(dist_units: float) -> Dictionary:
	# Exact decompiled GlobalMapMovement::CalcWaitTime (RVA 0x5DC77D8) & GetBoostPrice (RVA 0x5DC7D6C):
	# walk_time = min(86400, ceil(dist / walk_speed))
	# energy_cost = min(MAX_ENERGY, ceil(walk_time / sec_per_energy))
	var d := maxf(1.0, dist_units)
	var walk_sec := minf(86400.0, ceilf(d / GLOBAL_WALK_SPEED))
	var run_sec := clampf(ceilf(d / GLOBAL_RUN_SPEED), 1.4, 3.5)
	var ride_sec := clampf(ceilf(d / GLOBAL_RIDE_SPEED), 0.9, 2.2)
	var ecost := mini(MAX_ENERGY, maxi(4, int(ceilf(walk_sec / GLOBAL_SEC_PER_ENERGY))))
	var fcost := maxi(2, int(ceilf(d * 0.65)))
	return {"walk_sec": walk_sec, "run_sec": run_sec, "ride_sec": ride_sec, "energy_cost": ecost, "fuel_cost": fcost}


func start_travel(to_loc: String, run_mode: bool, dist_units: float, ride_mode: bool = false) -> bool:
	if to_loc == last_playable_location_id and not travel_active:
		return true
	var st := calc_travel_stats(dist_units)
	if ride_mode:
		if not chopper_built:
			EventBus.toast_requested.emit("Сначала соберите чоппер на домашней базе!")
			return false
		var fcost := maxi(1, int(round(float(int(st["fuel_cost"])) * (perks.get_fuel_cost_multiplier() if perks != null else 1.0))))
		if chopper_fuel <= 0.0:
			EventBus.toast_requested.emit("Бак чоппера пуст! Заправьте бензином на базе.")
			return false
		# Exact GlobalMapMovement::Ride (RVA 0x5dc9750): partial-fuel ride+walk split!
		if chopper_fuel >= float(fcost):
			chopper_fuel -= float(fcost)
			travel_total = float(st["ride_sec"])
			travel_mode = "ride"
		else:
			var ride_frac := clampf(chopper_fuel / float(maxi(1, fcost)), 0.05, 0.95)
			chopper_fuel = 0.0
			travel_total = float(st["ride_sec"]) * ride_frac + float(st["walk_sec"]) * (1.0 - ride_frac)
			travel_mode = "ride"
			EventBus.toast_requested.emit("Топлива хватило на %d%% пути — остаток пешком!" % int(ride_frac * 100.0))
		AudioHub.play_sfx("sounds_chopper_start_engine", -3.0)
		notify_progression_event("travel_ride", to_loc, 1)
	elif run_mode:
		var energy_cost := int(st["energy_cost"])
		if int(energy) < energy_cost:
			EventBus.toast_requested.emit("Недостаточно энергии (%d/%d)" % [int(energy), energy_cost])
			return false
		energy -= float(energy_cost)
		travel_total = float(st["run_sec"])
		travel_mode = "run"
	else:
		travel_total = float(st["walk_sec"])
		travel_mode = "walk"
	travel_from = last_playable_location_id
	travel_to = to_loc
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


func create_authentic_starter_inventory(inv: InventoryComp, equip: EquipmentComp) -> void:
	# Exact 1-to-1 LDoE Lv.1 Home Base survival start (matching reference_apk 05_home_base & 14_apk_inventory)
	current_location_id = "home_base"
	last_playable_location_id = "home_base"
	bunker_floor = 0
	player_level = 1
	player_xp = 0
	blueprint_points = 3
	extra_pocket_unlocked = false
	energy = float(MAX_ENERGY)
	coins = 25
	chopper_built = false
	chopper_parts = {"chopper_wheel": 0, "chopper_fork": 0, "chopper_gastank": 0, "engine_parts": 0}
	chopper_fuel = 0.0
	bunker_code_known = false
	bunker_unlocked = false
	home_intro_shown = false
	home_starter_zombie_killed = false
	home_house_zombie_killed = false
	home_tiles.clear()
	home_furniture_data.clear()
	home_pickup_loot.clear()
	home_pickup_initialized = false
	zone_reset_unix.clear()
	zone_container_states.clear()
	zone_killed_ids.clear()
	for sk in EquipmentComp.SLOTS:
		equip.set_slot(sk, {})
	inv.deserialize([])
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS)
	# Lv.1 survivor begins in default ManBasic0 outfit (empty armor slots, matching live APK 05_home_base & 14_apk_inventory!)
	EventBus.player_xp_changed.emit(player_level, player_xp, get_xp_for_next_level())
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
	inv.add_item("water_bottle", 4)
	inv.add_item("gas_mask", 1)
	inv.add_item("grenade", 3)
	inv.add_item("wood_log", 20)
	inv.add_item("stone", 20)
	inv.add_item("iron_ore", 12)
	inv.add_item("cloth", 15)
	inv.add_item("rope", 10)


func serialize() -> Dictionary:
	return {
		"player_name": player_name,
		"current_location_id": current_location_id,
		"last_playable_location_id": last_playable_location_id,
		"bunker_floor": bunker_floor,
		"energy": energy,
		"coins": coins,
		"player_level": player_level,
		"player_xp": player_xp,
		"blueprint_points": blueprint_points,
		"unlocked_recipes": unlocked_recipes,
		"extra_pocket_unlocked": extra_pocket_unlocked,
		"chopper_built": chopper_built,
		"chopper_parts": chopper_parts,
		"chopper_fuel": chopper_fuel,
		"chopper_trunk": chopper_trunk,
		"arrived_by_chopper": arrived_by_chopper,
		"home_furniture_data": home_furniture_data,
		"weapon_mods": weapon_mods.to_save_dict() if weapon_mods != null else {},
		"perks": perks.to_save_dict() if perks != null else {},
		"global_events": event_director.to_save_dict() if event_director != null else {},
		"dog_kennel": dog_kennel.to_save_dict() if dog_kennel != null else {},
		"endgame_vehicles": endgame_vehicles.to_save_dict() if endgame_vehicles != null else {},
		"survivors_path": survivors_path.to_save_dict() if survivors_path != null else {},
		"settlement": settlement.to_save_dict() if settlement != null else {},
		"raid_sys": raid_sys.to_save_dict() if raid_sys != null else {},
		"endgame_zones": EndgameLocationZone.serialize_state(),
		"bunker_bravo": {
			"generator_installed": BunkerBravoZone.bravo_generator_installed,
			"repaired_terminals": BunkerBravoZone.repaired_terminals.duplicate(true),
			"active_terminal_buffs": BunkerBravoZone.active_terminal_buffs.duplicate(),
			"radiation_level": BunkerBravoZone.radiation_level,
		},
		"day_night_hour": day_night_hour,
		"floppy_unlocked": floppy_unlocked,
		"police_wave_best": police_wave_best,
		"player_corpses": player_corpses,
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
		"bunker_gas_valve_closed": bunker_gas_valve_closed,
		"horde_next_unix": horde_next_unix,
		"last_workbench_unix": int(Time.get_unix_time_from_system()),
		"home_intro_shown": home_intro_shown,
		"home_starter_zombie_killed": home_starter_zombie_killed,
		"home_house_zombie_killed": home_house_zombie_killed,
		"home_tiles": home_tiles,
		"home_workbenches": home_workbenches,
		"home_chests": home_chests,
		"home_pickup_loot": home_pickup_loot,
		"home_pickup_initialized": home_pickup_initialized,
		"zone_reset_unix": zone_reset_unix,
		"zone_container_states": zone_container_states,
		"zone_killed_ids": zone_killed_ids,
		"travel_active": travel_active,
		"travel_from": travel_from,
		"travel_to": travel_to,
		"travel_mode": travel_mode,
		"travel_remaining": travel_remaining,
		"travel_total": travel_total,
		"sound_enabled": sound_enabled,
		"music_enabled": music_enabled,
		"mobile_hud_enabled": mobile_hud_enabled,
		"target_fps": target_fps,
	}


func deserialize(d: Dictionary) -> void:
	player_name = str(d.get("player_name", "Выживший"))
	current_location_id = str(d.get("current_location_id", "home_base"))
	var fallback_last := current_location_id if current_location_id != "global_map" else "home_base"
	last_playable_location_id = str(d.get("last_playable_location_id", fallback_last))
	bunker_floor = int(d.get("bunker_floor", 0))
	energy = float(d.get("energy", 180.0))
	coins = int(d.get("coins", 25))
	player_level = int(d.get("player_level", 1))
	player_xp = int(d.get("player_xp", 0))
	blueprint_points = int(d.get("blueprint_points", 1))
	unlocked_recipes = (d.get("unlocked_recipes", {}) as Dictionary).duplicate(true)
	_ensure_starter_blueprints()
	extra_pocket_unlocked = bool(d.get("extra_pocket_unlocked", false))
	chopper_built = bool(d.get("chopper_built", false))
	var cp_in: Variant = d.get("chopper_parts", null)
	if cp_in is Dictionary and not (cp_in as Dictionary).is_empty():
		chopper_parts = (cp_in as Dictionary).duplicate(true)
	chopper_fuel = float(d.get("chopper_fuel", 50.0))
	var ct_in: Variant = d.get("chopper_trunk", null)
	if ct_in is Dictionary and not (ct_in as Dictionary).is_empty():
		chopper_trunk = (ct_in as Dictionary).duplicate(true)
	arrived_by_chopper = bool(d.get("arrived_by_chopper", false))
	var hf_in: Variant = d.get("home_furniture_data", null)
	if hf_in is Dictionary:
		home_furniture_data = (hf_in as Dictionary).duplicate(true)
	var wm_in: Variant = d.get("weapon_mods", null)
	if wm_in is Dictionary and weapon_mods != null:
		weapon_mods.from_save_dict(wm_in as Dictionary)
	var pk_in: Variant = d.get("perks", null)
	if pk_in is Dictionary and perks != null:
		perks.from_save_dict(pk_in as Dictionary)
	var ge_in: Variant = d.get("global_events", null)
	if ge_in is Dictionary and event_director != null:
		event_director.from_save_dict(ge_in as Dictionary)
	var dk_in: Variant = d.get("dog_kennel", null)
	if dk_in is Dictionary and dog_kennel != null:
		dog_kennel.from_save_dict(dk_in as Dictionary, true)
	var ev_in: Variant = d.get("endgame_vehicles", null)
	if ev_in is Dictionary and endgame_vehicles != null:
		endgame_vehicles.from_save_dict(ev_in as Dictionary)
	var sp_in: Variant = d.get("survivors_path", null)
	if sp_in is Dictionary and survivors_path != null:
		survivors_path.from_save_dict(sp_in as Dictionary)
	var st_in: Variant = d.get("settlement", null)
	if st_in is Dictionary and settlement != null:
		settlement.from_save_dict(st_in as Dictionary)
	var rd_in: Variant = d.get("raid_sys", null)
	if rd_in is Dictionary and raid_sys != null:
		raid_sys.from_save_dict(rd_in as Dictionary)
	var ez_in: Variant = d.get("endgame_zones", null)
	if ez_in is Dictionary:
		EndgameLocationZone.deserialize_state(ez_in as Dictionary)
	var bb_in: Variant = d.get("bunker_bravo", null)
	if bb_in is Dictionary and not (bb_in as Dictionary).is_empty():
		var bbd := bb_in as Dictionary
		BunkerBravoZone.bravo_generator_installed = bool(bbd.get("generator_installed", false))
		if bbd.get("repaired_terminals") is Dictionary:
			BunkerBravoZone.repaired_terminals = (bbd["repaired_terminals"] as Dictionary).duplicate(true)
		BunkerBravoZone.active_terminal_buffs.clear()
		for b_v in (bbd.get("active_terminal_buffs", []) as Array):
			BunkerBravoZone.active_terminal_buffs.append(str(b_v))
		BunkerBravoZone.radiation_level = float(bbd.get("radiation_level", 0.0))
	day_night_hour = float(d.get("day_night_hour", 10.5))
	floppy_unlocked = bool(d.get("floppy_unlocked", false))
	police_wave_best = int(d.get("police_wave_best", 0))
	player_corpses = (d.get("player_corpses", {}) as Dictionary).duplicate(true)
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
	bunker_gas_valve_closed = bool(d.get("bunker_gas_valve_closed", false))
	horde_next_unix = int(d.get("horde_next_unix", int(Time.get_unix_time_from_system()) + HORDE_CYCLE_SEC))
	last_workbench_unix = int(d.get("last_workbench_unix", int(Time.get_unix_time_from_system())))
	bunker_code = compute_daily_bunker_code()
	home_intro_shown = bool(d.get("home_intro_shown", false))
	home_starter_zombie_killed = bool(d.get("home_starter_zombie_killed", false))
	home_house_zombie_killed = bool(d.get("home_house_zombie_killed", false))
	home_tiles = (d.get("home_tiles", {}) as Dictionary).duplicate(true)
	home_workbenches = (d.get("home_workbenches", {}) as Dictionary).duplicate(true)
	home_chests = (d.get("home_chests", {}) as Dictionary).duplicate(true)
	home_pickup_loot.clear()
	home_pickup_initialized = bool(d.get("home_pickup_initialized", false))
	var hp_in: Variant = d.get("home_pickup_loot", null)
	if hp_in is Array:
		for it_v in (hp_in as Array):
			if it_v is Dictionary:
				home_pickup_loot.append((it_v as Dictionary).duplicate(true))
	elif bunker_container_states.has("99:home_pickup_truck"):
		# Migrate legacy Home Base pickup truck storage out of Bunker Alfa container state
		home_pickup_initialized = true
		for it_v in (bunker_container_states["99:home_pickup_truck"] as Array):
			if it_v is Dictionary:
				home_pickup_loot.append((it_v as Dictionary).duplicate(true))
		bunker_container_states.erase("99:home_pickup_truck")
	zone_reset_unix = (d.get("zone_reset_unix", {}) as Dictionary).duplicate(true)
	zone_container_states = (d.get("zone_container_states", {}) as Dictionary).duplicate(true)
	zone_killed_ids = (d.get("zone_killed_ids", {}) as Dictionary).duplicate(true)
	travel_active = bool(d.get("travel_active", false))
	travel_from = str(d.get("travel_from", last_playable_location_id))
	travel_to = str(d.get("travel_to", last_playable_location_id))
	travel_mode = str(d.get("travel_mode", "walk"))
	travel_total = maxf(0.0, float(d.get("travel_total", 0.0)))
	travel_remaining = maxf(0.0, float(d.get("travel_remaining", 0.0)))
	# Offline wall-clock catch-up for workbenches, energy regen, and active travel (after dicts load)
	var offline_dt := clampf(float(int(Time.get_unix_time_from_system()) - last_workbench_unix), 0.0, 86400.0)
	if offline_dt > 1.0:
		_tick_workbenches(offline_dt)
		if energy < float(MAX_ENERGY):
			energy = minf(float(MAX_ENERGY), energy + offline_dt / ENERGY_REGEN_SEC)
		if travel_active:
			travel_remaining = maxf(0.0, travel_remaining - offline_dt)
			if travel_remaining <= 0.0:
				travel_active = false
				arrived_by_chopper = (travel_mode == "ride")
				last_playable_location_id = travel_to
	sound_enabled = bool(d.get("sound_enabled", true))
	music_enabled = bool(d.get("music_enabled", true))
	mobile_hud_enabled = bool(d.get("mobile_hud_enabled", true))
	target_fps = int(d.get("target_fps", 120))
