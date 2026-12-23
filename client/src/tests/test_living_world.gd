extends SceneTree

var _passed: int = 0
var _failed: int = 0

var _DayNightSystem: GDScript = null
var _AiSurvivorController: GDScript = null
var _WildlifeController: GDScript = null
var _PerkAndEffectSystem: GDScript = null
var _PerkModalView: GDScript = null
var _GlobalEventDirector: GDScript = null
var _PlayerController: GDScript = null
var _NavGrid: GDScript = null
var _VfxPool: GDScript = null
var _CombatSystem: GDScript = null
var _HealthComp: GDScript = null
var _LootContainer: GDScript = null

var _config_db: Node = null
var _asset_reg: Node = null
var _world_state: Node = null
var _save_store: Node = null


func _check(cond: bool, label: String) -> void:
	if cond:
		_passed += 1
		print("  [PASS] ", label)
	else:
		_failed += 1
		printerr("  [FAIL] ", label)


func _initialize() -> void:
	call_deferred("_run_all")


func _run_all() -> void:
	_save_store = root.get_node_or_null("SaveStore")
	_config_db = root.get_node_or_null("ConfigDB")
	_asset_reg = root.get_node_or_null("AssetRegistry")
	_world_state = root.get_node_or_null("WorldState")
	if _save_store != null:
		_save_store.set("disabled_for_tests", true)

	_DayNightSystem = load("res://src/world/DayNightSystem.gd") as GDScript
	_AiSurvivorController = load("res://src/gameplay/AiSurvivorController.gd") as GDScript
	_WildlifeController = load("res://src/gameplay/WildlifeController.gd") as GDScript
	_PerkAndEffectSystem = load("res://src/gameplay/PerkAndEffectSystem.gd") as GDScript
	_PerkModalView = load("res://src/ui/views/PerkModalView.gd") as GDScript
	_GlobalEventDirector = load("res://src/gameplay/GlobalEventDirector.gd") as GDScript
	_PlayerController = load("res://src/gameplay/PlayerController.gd") as GDScript
	_NavGrid = load("res://src/ecs/NavGrid.gd") as GDScript
	_VfxPool = load("res://src/render/VfxPool.gd") as GDScript
	_CombatSystem = load("res://src/gameplay/CombatSystem.gd") as GDScript
	_HealthComp = load("res://src/ecs/HealthComp.gd") as GDScript
	_LootContainer = load("res://src/gameplay/LootContainer.gd") as GDScript

	print("=== LDOE LIVING WORLD VERIFICATION SUITE ===")
	_check(
		_DayNightSystem != null and _AiSurvivorController != null and _WildlifeController != null \
		and _PerkAndEffectSystem != null and _PerkModalView != null and _GlobalEventDirector != null,
		"All 6 new Living World scripts compile & load cleanly with autoloads"
	)

	var arena := Node3D.new()
	arena.name = "LivingWorldTestArena"
	root.add_child(arena)
	await process_frame

	await _test_day_night(arena)
	await _test_ai_survivor(arena)
	await _test_wildlife(arena)
	await _test_perks_effects_and_modal(arena)
	_test_global_event_director()

	arena.queue_free()
	await process_frame

	print("=== RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	quit(0 if _failed == 0 else 1)


func _test_day_night(arena: Node3D) -> void:
	print("-- DayNightSystem --")
	var sun := DirectionalLight3D.new()
	var wenv := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	wenv.environment = env
	arena.add_child(sun)
	arena.add_child(wenv)

	var dn: Node = _DayNightSystem.new()
	dn.set("running", false)
	arena.add_child(dn)
	dn.call("bind_scene_lights", sun, wenv)

	dn.call("set_hour", 6.5)
	_check(
		str(dn.call("get_phase_name")) == "dawn" and not bool(dn.call("is_night")) and str(dn.call("get_clock_string")) == "06:30",
		"Dawn phase (06:30) and clock string exact"
	)
	var dawn_energy := sun.light_energy

	dn.call("set_hour", 12.0)
	_check(
		str(dn.call("get_phase_name")) == "day" and not bool(dn.call("is_night")) and absf(float(dn.call("get_time_of_day_01")) - 0.5) < 0.001,
		"Noon day phase (12:00, t01=0.50) exact"
	)
	_check(float(dn.call("get_night_cold_bonus")) == 0.0, "No night cold bonus during daytime")
	var day_energy := sun.light_energy
	var day_state: Dictionary = dn.call("get_last_applied_state") as Dictionary
	var day_sun_col: Vector3 = day_state["shader_sun_color"] as Vector3
	var day_sky: Vector3 = day_state["ambient_sky"] as Vector3
	var day_eq: Vector3 = day_state["ambient_equator"] as Vector3
	var day_gnd: Vector3 = day_state["ambient_ground"] as Vector3

	dn.call("set_hour", 17.0)
	_check(
		str(dn.call("get_phase_name")) == "dusk" and not bool(dn.call("is_night")) and str(dn.call("get_clock_string")) == "17:00",
		"Dusk phase (17:00) exact"
	)

	dn.call("set_hour", 22.0)
	var night_cold: float = float(dn.call("get_night_cold_bonus"))
	_check(
		str(dn.call("get_phase_name")) == "night" and bool(dn.call("is_night")) and night_cold >= 0.25,
		"Night phase (22:00) marks is_night() and grants night cold bonus (%.2f)" % night_cold
	)
	var night_energy := sun.light_energy
	var night_state: Dictionary = dn.call("get_last_applied_state") as Dictionary
	var night_sun_col: Vector3 = night_state["shader_sun_color"] as Vector3
	var night_sky: Vector3 = night_state["ambient_sky"] as Vector3
	var night_eq: Vector3 = night_state["ambient_equator"] as Vector3
	var night_gnd: Vector3 = night_state["ambient_ground"] as Vector3
	_check(day_energy > night_energy and day_energy > dawn_energy, "Daylight energy (%.2f) > dawn (%.2f) > night (%.2f)" % [day_energy, dawn_energy, night_energy])
	_check(
		day_sun_col.length() > night_sun_col.length() and day_sky.length() > night_sky.length() \
		and day_eq.length() > night_eq.length() and day_gnd.length() > night_gnd.length(),
		"LDoEBuffer shader lighting (sun, sky, equator, ground) brightens by day and darkens at night"
	)

	# Indoor Bunker override must preserve bunker lighting untouched!
	dn.call("set_indoor_override", true)
	var bunker_col := Color(0.890, 0.954, 1.000)
	var bunker_rot := Vector3(-88.0, 90.0, 0.0)
	sun.light_color = bunker_col
	sun.rotation_degrees = bunker_rot
	sun.light_energy = 1.0
	sun.shadow_enabled = false
	dn.call("set_hour", 12.0)
	dn.call("advance_time", 360.0)
	_check(
		sun.light_color.is_equal_approx(bunker_col) and sun.rotation_degrees.is_equal_approx(bunker_rot) \
		and not sun.shadow_enabled and float(dn.call("get_night_cold_bonus")) == 0.0,
		"Indoor Bunker override keeps dark bunker lighting & shadows untouched across time jumps"
	)

	dn.call("set_indoor_override", false)
	_check(sun.shadow_enabled and not sun.light_color.is_equal_approx(bunker_col), "Disabling indoor override immediately restores outdoor sun lighting")

	var saved: Dictionary = dn.call("to_save_dict") as Dictionary
	var dn2: Node = _DayNightSystem.new()
	dn2.set("running", false)
	dn2.call("from_save_dict", saved)
	_check(absf(float(dn2.call("get_hour")) - float(dn.call("get_hour"))) < 0.01, "DayNightSystem save/load preserves time of day")
	dn2.free()
	dn.queue_free()
	sun.queue_free()
	wenv.queue_free()


func _test_ai_survivor(arena: Node3D) -> void:
	print("-- AiSurvivorController --")
	var nav: Variant = _NavGrid.new()
	nav.call("setup", Vector2(-24.0, -24.0), Vector2(24.0, 24.0), 0.5)
	var vfx: Node3D = _VfxPool.new()
	arena.add_child(vfx)

	var player: CharacterBody3D = _PlayerController.new()
	player.set("vfx_pool", vfx)
	player.set("nav_grid", nav)
	arena.add_child(player)
	await physics_frame
	player.global_position = Vector3(0.0, 0.0, 0.0)
	var p_health: Node = player.get("health") as Node
	var p_equip: Node = player.get("equipment") as Node
	p_health.call("reset", 100)
	p_equip.call("set_slot", "weapon", {"item_id": "machete", "count": 1, "durability": 100})

	var bot: CharacterBody3D = _AiSurvivorController.new()
	arena.add_child(bot)
	bot.call("setup", 2, "test_bot_1", player, nav, vfx, 42)
	bot.global_position = Vector3(3.0, 0.0, 0.0)
	await physics_frame

	var rig: Dictionary = bot.get("rig") as Dictionary
	var skel: Skeleton3D = rig.get("skeleton", null) as Skeleton3D
	_check(not rig.is_empty() and skel != null and skel.get_bone_count() == 53, "AiSurvivorController builds real 53-bone survivor rig")
	_check(
		bool(bot.call("is_alive_enemy")) and int(bot.get("hp")) == int(bot.get("max_hp")) \
		and absf(float(bot.call("get_hp_ratio")) - 1.0) < 0.001 and not str(bot.get("enemy_name")).is_empty(),
		"AiSurvivorController exposes CombatSystem & HUD target contract (%s, %d/%d HP)" % [str(bot.get("enemy_name")), int(bot.get("hp")), int(bot.get("max_hp"))]
	)

	# Drop HP below 45% with 1 heal charge -> MUST enter HEAL and restore HP!
	bot.set("heal_charges", 1)
	bot.set("armor_rating", 0.0)
	var cur_hp: int = int(bot.get("hp"))
	var m_hp: int = int(bot.get("max_hp"))
	var hp_target: int = int(floor(float(m_hp) * 0.38))
	var dealt: int = int(bot.call("take_damage", cur_hp - hp_target, false, player))
	_check(
		dealt > 0 and float(bot.call("get_hp_ratio")) < 0.45 and int(bot.get("ai_state")) == int(_AiSurvivorController.AiState.HEAL),
		"AI Survivor enters HEAL state when HP < 45%% (ratio=%.2f)" % float(bot.call("get_hp_ratio"))
	)
	var hp_before_heal: int = int(bot.get("hp"))
	for _i in range(60):
		bot.call("_physics_process", 0.02)
	_check(
		int(bot.get("hp")) > hp_before_heal and int(bot.get("heal_charges")) == 0,
		"AI Survivor completes bandage/medkit heal (%d -> %d HP, charges=%d)" % [hp_before_heal, int(bot.get("hp")), int(bot.get("heal_charges"))]
	)

	# Now with 0 heal charges, drop HP below 25% -> MUST enter FLEE and run away!
	var hp_flee: int = int(floor(float(m_hp) * 0.18))
	bot.call("take_damage", int(bot.get("hp")) - hp_flee, false, player)
	_check(
		int(bot.get("ai_state")) == int(_AiSurvivorController.AiState.FLEE),
		"AI Survivor transitions to FLEE when out of heals & HP < 25%% (ratio=%.2f)" % float(bot.call("get_hp_ratio"))
	)
	var dist_before_flee: float = bot.global_position.distance_to(player.global_position)
	for _i in range(25):
		bot.call("_physics_process", 0.05)
	var dist_after_flee: float = bot.global_position.distance_to(player.global_position)
	_check(dist_after_flee > dist_before_flee + 1.5, "AI Survivor physically flees away from player (%.2fm -> %.2fm)" % [dist_before_flee, dist_after_flee])

	# Kill bot -> spawns lootable LootContainer corpse with partial-durability weapon + armor + resources!
	bot.call("take_damage", int(bot.get("hp")) + 50, true, player)
	_check(not bool(bot.call("is_alive_enemy")) and int(bot.get("ai_state")) == int(_AiSurvivorController.AiState.DEAD), "AI Survivor dies cleanly on lethal damage")
	var corpse: Variant = bot.get("spawned_corpse")
	_check(corpse != null and is_instance_of(corpse, _LootContainer), "AI Survivor spawns lootable LootContainer corpse on death")
	var corpse_items: Array = corpse.call("get_loot_items") as Array if corpse != null else []
	var has_weapon := false
	var has_partial_dur := false
	var has_armor := false
	var has_res := false
	for it_v in corpse_items:
		var it := it_v as Dictionary
		var iid := str(it.get("item_id", ""))
		var idef: Dictionary = _config_db.call("get_item", iid) as Dictionary
		var cat := str(idef.get("category", ""))
		var max_d := int(idef.get("durability", 0))
		var cur_d := int(it.get("durability", 0))
		if cat == "weapon" or cat == "tool":
			has_weapon = true
			if max_d > 0 and cur_d > 0 and cur_d < max_d:
				has_partial_dur = true
		elif cat == "armor":
			has_armor = true
		elif cat in ["resource", "consumable"]:
			has_res = true
	_check(has_weapon and has_partial_dur and has_armor and has_res, "AI Survivor corpse contains partial-durability weapon, armor & resources (%d items)" % corpse_items.size())

	# Test Danger 3 firearm bot attacks player with LOS check
	var gunner: CharacterBody3D = _AiSurvivorController.new()
	arena.add_child(gunner)
	gunner.call("setup", 3, "test_bot_gun", player, nav, vfx, 100)
	gunner.set("weapon_id", "glock")
	gunner.set("weapon_def", _config_db.call("get_item", "glock"))
	gunner.global_position = Vector3(5.0, 0.0, 0.0)
	player.global_position = Vector3(0.0, 0.0, 0.0)
	p_health.call("reset", 100)
	gunner.call("_physics_process", 0.05)
	_check(int(p_health.get("hp")) < 100, "Danger 3 firearm AI Survivor engages player with LOS check (%d HP remaining)" % int(p_health.get("hp")))
	gunner.queue_free()

	if corpse != null:
		(corpse as Node).queue_free()
	bot.queue_free()
	player.queue_free()
	vfx.queue_free()
	await process_frame


func _test_wildlife(arena: Node3D) -> void:
	print("-- WildlifeController --")
	var nav: Variant = _NavGrid.new()
	nav.call("setup", Vector2(-24.0, -24.0), Vector2(24.0, 24.0), 0.5)
	var vfx: Node3D = _VfxPool.new()
	arena.add_child(vfx)
	var player: CharacterBody3D = _PlayerController.new()
	player.set("vfx_pool", vfx)
	player.set("nav_grid", nav)
	arena.add_child(player)
	await physics_frame
	var p_status: Node = player.get("status") as Node
	var p_health: Node = player.get("health") as Node
	var p_equip: Node = player.get("equipment") as Node
	var p_inv: Node = player.get("inventory") as Node
	p_status.call("wash_clean")
	p_health.call("reset", 100)

	# 1. Verify all 4 wildlife species load real APK meshes!
	var all_apk := true
	for sp in ["deer", "fox", "wolf", "rabid_wolf"]:
		var w: CharacterBody3D = _WildlifeController.new()
		arena.add_child(w)
		w.call("setup", sp, "mesh_" + sp, player, nav, vfx, 7)
		if not bool(w.get("used_apk_mesh")):
			all_apk = false
		w.queue_free()
	_check(all_apk, "All 4 wildlife species (deer, fox, wolf, rabid_wolf) load real APK meshes")

	# 2. Deer sneaking ambush (stays unaware at 2.4m sneaking, spooks at 1.4m sneaking, spooks at 5.0m standing!)
	var deer_sneak: CharacterBody3D = _WildlifeController.new()
	arena.add_child(deer_sneak)
	deer_sneak.call("setup", "deer", "deer_sneak", player, nav, vfx, 11)
	deer_sneak.global_position = Vector3(0.0, 0.0, 0.0)
	deer_sneak.rotation.y = 0.0
	player.global_position = Vector3(0.0, 0.0, -2.4)
	player.call("set_sneaking", true)
	deer_sneak.call("_physics_process", 0.05)
	_check(int(deer_sneak.get("ai_state")) == int(_WildlifeController.AiState.GRAZE) and bool(deer_sneak.call("is_unaware")), "Deer stays unaware at 2.4m when player is sneaking")

	# Sneak 3x melee ambush kill on deer -> drops raw_meat + hide!
	p_equip.call("set_slot", "weapon", {"item_id": "spear", "count": 1, "durability": 100})
	player.global_position = Vector3(0.0, 0.0, -1.9)
	deer_sneak.call("_physics_process", 0.02)
	var ambush: Dictionary = _CombatSystem.call("resolve_player_attack", player, deer_sneak, p_equip.call("get_weapon_def"), true, p_equip, vfx, player.global_position, arena.get_world_3d().direct_space_state, 0, p_inv) as Dictionary
	_check(bool(ambush["hit"]) and bool(ambush["crit"]) and int(ambush["damage"]) == 30 and not bool(deer_sneak.call("is_alive_enemy")), "Sneaking spear ambush deals 3x crit (30 dmg) and kills deer cleanly")
	var dloot: Array = deer_sneak.call("get_loot_items") as Array
	var has_meat := false
	var has_hide := false
	for it_v in dloot:
		var it := it_v as Dictionary
		if str(it.get("item_id", "")) == "raw_meat":
			has_meat = true
		if str(it.get("item_id", "")) in ["animal_hide", "raw_hide"]:
			has_hide = true
	_check(has_meat and has_hide, "Dead deer drops raw_meat + hide (%s)" % str(dloot))
	deer_sneak.queue_free()

	# 3. Deer standing spook at 5.0m (< 6.5m) -> flees at high speed!
	var deer_stand: CharacterBody3D = _WildlifeController.new()
	arena.add_child(deer_stand)
	deer_stand.call("setup", "deer", "deer_stand", player, nav, vfx, 12)
	deer_stand.global_position = Vector3(0.0, 0.0, 0.0)
	player.call("set_sneaking", false)
	player.global_position = Vector3(0.0, 0.0, 5.0)
	deer_stand.call("_physics_process", 0.05)
	_check(int(deer_stand.get("ai_state")) == int(_WildlifeController.AiState.FLEE), "Standing player at 5.0m (< 6.5m) spooks deer into FLEE")
	var d0: float = deer_stand.global_position.distance_to(player.global_position)
	for _i in range(45):
		deer_stand.call("_physics_process", 1.0 / 60.0)
	var d1: float = deer_stand.global_position.distance_to(player.global_position)
	_check(d1 > d0 + 3.5, "Fleeing deer runs away at high speed (%.1fm -> %.1fm)" % [d0, d1])
	deer_stand.queue_free()

	# 4b. Fox passive graze -> standing spook into FLEE; Rabid Wolf aggressive chase!
	var fox: CharacterBody3D = _WildlifeController.new()
	arena.add_child(fox)
	fox.call("setup", "fox", "fox_1", player, nav, vfx, 15)
	fox.global_position = Vector3(0.0, 0.0, 0.0)
	player.call("set_sneaking", true)
	player.global_position = Vector3(0.0, 0.0, -2.5)
	fox.call("_physics_process", 0.05)
	var fox_unaware := int(fox.get("ai_state")) == int(_WildlifeController.AiState.GRAZE)
	player.call("set_sneaking", false)
	fox.call("_physics_process", 0.05)
	_check(fox_unaware and int(fox.get("ai_state")) == int(_WildlifeController.AiState.FLEE), "Fox stays unaware sneaking at 2.5m and flees when player stands")
	fox.queue_free()

	var rwolf: CharacterBody3D = _WildlifeController.new()
	arena.add_child(rwolf)
	rwolf.call("setup", "rabid_wolf", "rwolf_1", player, nav, vfx, 16)
	rwolf.global_position = Vector3(0.0, 0.0, 0.0)
	player.call("set_sneaking", false)
	player.global_position = Vector3(0.0, 0.0, 5.5)
	rwolf.call("_physics_process", 0.05)
	_check(int(rwolf.get("ai_state")) == int(_WildlifeController.AiState.CHASE) and int(rwolf.get("max_hp")) == 60, "Rabid Wolf (60 HP) aggros on player at 5.5m")
	rwolf.queue_free()

	# 4. Sneaking player closing within 1.4m (< 1.8m) DOES spook deer!
	var deer_close: CharacterBody3D = _WildlifeController.new()
	arena.add_child(deer_close)
	deer_close.call("setup", "deer", "deer_close", player, nav, vfx, 14)
	deer_close.global_position = Vector3(0.0, 0.0, 0.0)
	player.call("set_sneaking", true)
	player.global_position = Vector3(0.0, 0.0, -1.4)
	deer_close.call("_physics_process", 0.05)
	_check(int(deer_close.get("ai_state")) == int(_WildlifeController.AiState.FLEE), "Sneaking player closer than 1.8m (1.4m) spooks deer into FLEE")
	deer_close.queue_free()

	# 5. Wolf aggro at 6.0m (< 7.5m) -> chases & attacks player!
	var wolf: CharacterBody3D = _WildlifeController.new()
	arena.add_child(wolf)
	wolf.call("setup", "wolf", "wolf_1", player, nav, vfx, 13)
	var perk_sys: Variant = _PerkAndEffectSystem.new()
	wolf.set("effect_system", perk_sys)
	wolf.global_position = Vector3(0.0, 0.0, 0.0)
	player.call("set_sneaking", false)
	player.global_position = Vector3(0.0, 0.0, 6.0)
	p_health.call("reset", 100)
	wolf.call("_physics_process", 0.05)
	_check(int(wolf.get("ai_state")) == int(_WildlifeController.AiState.CHASE), "Wolf aggros on player at 6.0m (< 7.5m)")
	player.global_position = Vector3(0.0, 0.0, 1.0)
	var hp_pre: int = int(p_health.get("hp"))
	wolf.call("_physics_process", 0.05)
	_check(int(p_health.get("hp")) < hp_pre, "Wolf bites player in melee range (%d -> %d HP)" % [hp_pre, int(p_health.get("hp"))])
	wolf.call("take_damage", 100, false, player)
	_check(not bool(wolf.call("is_alive_enemy")) and (wolf.call("get_loot_items") as Array).size() == 2, "Killed wolf drops raw_meat + hide")
	wolf.queue_free()

	player.queue_free()
	vfx.queue_free()
	await process_frame


func _test_perks_effects_and_modal(arena: Node3D) -> void:
	print("-- PerkAndEffectSystem & PerkModalView --")
	var sys: Variant = _PerkAndEffectSystem.new()
	var pdefs: Dictionary = _PerkAndEffectSystem.PERK_DEFS
	_check(pdefs.size() == 14, "14 authentic LDoE perks defined")

	var missing_icons := 0
	for pid in pdefs.keys():
		var ic := str((pdefs[pid] as Dictionary).get("icon", ""))
		if (_asset_reg.call("get_sprite", ic) as Dictionary).is_empty() and _asset_reg.call("get_texture", ic) == null:
			missing_icons += 1
	_check(missing_icons == 0, "All 14 perk icons resolve to real APK ASTC sprites (missing=%d)" % missing_icons)

	# 3-card roll without duplicates
	var rng := RandomNumberGenerator.new()
	rng.seed = 2026
	var choices: Array = sys.call("roll_three_choices", rng) as Array
	_check(
		choices.size() == 3 and choices[0]["id"] != choices[1]["id"] and choices[1]["id"] != choices[2]["id"] and choices[0]["id"] != choices[2]["id"],
		"roll_three_choices returns 3 distinct perks"
	)

	# Reroll coin gating & deduction
	var fail_rr: Dictionary = sys.call("reroll_choices", 2, rng) as Dictionary
	var ok_rr: Dictionary = sys.call("reroll_choices", 15, rng) as Dictionary
	_check(
		(not bool(fail_rr["ok"])) and bool(ok_rr["ok"]) and int(ok_rr["remaining_coins"]) == 10 and (ok_rr["choices"] as Array).size() == 3,
		"reroll_choices enforces 5-coin cost and rolls 3 new perks"
	)

	# Burglar Lv.1 -> Lv.2 -> Lv.3 max cap
	_check(
		bool(sys.call("pick_perk", "burglar")) and int(sys.call("get_burglar_level")) == 1 \
		and bool(sys.call("can_unlock_burglar_lock", 1)) and not bool(sys.call("can_unlock_burglar_lock", 2)),
		"Burglar Lv.1 unlocks Lv.1 locks only"
	)
	_check(
		bool(sys.call("pick_perk", "burglar")) and bool(sys.call("pick_perk", "burglar")) \
		and int(sys.call("get_burglar_level")) == 3 and bool(sys.call("can_unlock_burglar_lock", 3)) and not bool(sys.call("pick_perk", "burglar")),
		"Burglar caps strictly at Lv.3"
	)

	# Extra Pocket unlocks WorldState.extra_pocket_unlocked & maxes at rank 1
	_world_state.set("extra_pocket_unlocked", false)
	_check(
		bool(sys.call("pick_perk", "extra_pocket")) and bool(sys.call("has_extra_pocket")) \
		and bool(_world_state.get("extra_pocket_unlocked")) and not bool(sys.call("pick_perk", "extra_pocket")),
		"Extra Pocket unlocks 2nd quick slot and caps at rank 1"
	)

	# Passive perk stat modifiers
	sys.call("pick_perk", "bruiser")
	sys.call("pick_perk", "bruiser")
	sys.call("pick_perk", "lumberjack")
	sys.call("pick_perk", "miner")
	sys.call("pick_perk", "cold_survival")
	sys.call("pick_perk", "bloodhound")
	sys.call("pick_perk", "hacker")
	sys.call("pick_perk", "motorcycle_driver")
	sys.call("pick_perk", "careful")
	_check(
		int(sys.call("get_bonus_max_hp")) == 8 and absf(float(sys.call("get_wood_bonus_chance")) - 0.10) < 0.001 \
		and absf(float(sys.call("get_ore_bonus_chance")) - 0.10) < 0.001 and absf(float(sys.call("get_cold_rate_multiplier")) - 0.85) < 0.001 \
		and absf(float(sys.call("get_rare_loot_bonus")) - 0.05) < 0.001 and bool(sys.call("has_hacker")) \
		and absf(float(sys.call("get_fuel_cost_multiplier")) - 0.95) < 0.001 and absf(float(sys.call("get_noise_stink_multiplier")) - 0.90) < 0.001,
		"All passive perk modifiers exact (Bruiser +8 HP, Lumber/Miner +10%, Cold -15%, Bloodhound +5%, Hacker, Biker -5%, Careful -10%)"
	)

	# Active Skill: Self Healing (100 HP heal, 120s cooldown)
	var hc: Node = _HealthComp.new()
	hc.set("max_hp", 100)
	hc.set("hp", 20)
	arena.add_child(hc)
	_check(bool(sys.call("pick_perk", "self_healing")) and str(sys.get("equipped_active_skill")) == "self_healing", "Self Healing auto-equips as active skill")
	var sh_ok: Dictionary = sys.call("trigger_active_skill", hc) as Dictionary
	var sh_cd: Dictionary = sys.call("trigger_active_skill", hc) as Dictionary
	_check(
		bool(sh_ok["ok"]) and int(hc.get("hp")) == 100 and (not bool(sh_cd["ok"])) and absf(float(sys.get("active_skill_cooldown")) - 120.0) < 0.01,
		"Self Healing heals +80 to 100 HP and enforces 120s cooldown"
	)
	sys.call("tick", 120.5, hc)
	_check(float(sys.get("active_skill_cooldown")) == 0.0, "Self Healing cooldown reaches 0 after 120s")

	# Active Skill: Sprint (+40% speed for 5s, 45s CD)
	sys.call("pick_perk", "sprint")
	_check(bool(sys.call("equip_active_skill", "sprint")), "Switch equipped active skill to Sprint")
	var sp_ok: Dictionary = sys.call("trigger_active_skill", hc) as Dictionary
	_check(
		bool(sp_ok["ok"]) and absf(float(sys.call("get_move_speed_multiplier")) - 1.40) < 0.001 and absf(float(sys.get("active_skill_cooldown")) - 45.0) < 0.01,
		"Sprint grants +40% speed buff with 45s cooldown"
	)
	sys.call("tick", 5.2, hc)
	_check(not bool(sys.call("has_effect", "sprint_buff")) and absf(float(sys.call("get_move_speed_multiplier")) - 1.0) < 0.001, "Sprint speed buff expires after 5s")

	# Active Skill: Roll (invulnerable dodge dash, 12s CD)
	sys.call("tick", 45.0, hc)
	sys.call("pick_perk", "roll")
	sys.call("equip_active_skill", "roll")
	var roll_ok: Dictionary = sys.call("trigger_active_skill", hc) as Dictionary
	_check(bool(roll_ok["ok"]) and bool(sys.call("is_invulnerable")) and absf(float(sys.get("active_skill_cooldown")) - 12.0) < 0.01, "Roll grants temporary invulnerability with 12s cooldown")
	sys.call("tick", 0.6, hc)
	_check(not bool(sys.call("is_invulnerable")), "Roll invulnerability window expires cleanly after 0.55s")
	sys.call("pick_perk", "throw_grenade")
	_check(absf(float(sys.call("get_grenade_damage_multiplier")) - 1.15) < 0.001 and absf(float(sys.call("get_grenade_range_bonus")) - 1.0) < 0.001, "Throw Grenade grants +15% damage and +1.0m range per rank")
	sys.call("equip_active_skill", "sprint")

	# Status Effects: Bleed, Poison, Stun, Slow, Radiation, Warmth
	hc.call("reset", 100)
	sys.call("apply_effect", "bleed", 4.0, 1)
	sys.call("apply_effect", "bleed", 4.0, 1)
	_check(int(sys.call("get_effect_stacks", "bleed")) == 2, "Bleed stacks cleanly to 2")
	var bleed_tick: Dictionary = sys.call("tick", 2.0, hc) as Dictionary
	_check(int(bleed_tick["damage_taken"]) == 16 and int(hc.get("hp")) == 84, "2-stack Bleed ticks 8 dmg/s -> 16 dmg over 2s (HP=%d)" % int(hc.get("hp")))
	sys.call("clear_effects")

	hc.call("reset", 100)
	sys.call("apply_effect", "poison", 3.0, 1)
	sys.call("apply_effect", "radiation", 4.0, 2)
	var pr_tick: Dictionary = sys.call("tick", 1.5, hc) as Dictionary
	_check(int(pr_tick["damage_taken"]) == 11 and int(hc.get("hp")) == 89, "Poison (5) + 2-stack Radiation (6) tick 11 dmg at 1.5s (HP=%d)" % int(hc.get("hp")))
	sys.call("clear_effects")

	sys.call("apply_effect", "slow", 3.0, 1)
	sys.call("apply_effect", "warmth_buff", 30.0, 1)
	_check(absf(float(sys.call("get_move_speed_multiplier")) - 0.65) < 0.001 and float(sys.call("get_cold_rate_multiplier")) < 0.40, "Slow cuts move speed to 0.65x and Warmth buff lowers cold gain")
	sys.call("clear_effects")

	sys.call("apply_effect", "stun", 2.0, 1)
	_check(bool(sys.call("is_stunned")) and float(sys.call("get_move_speed_multiplier")) == 0.0, "Stun effect locks movement (mult=0.0)")
	sys.call("tick", 2.1, hc)
	_check(not bool(sys.call("is_stunned")), "Stun expires cleanly after duration")

	# Riot Shield (ShieldArmedCharacterExtension RVA 0x4BD0E40): 75% frontal reduction vs 0% rear!
	var front_hit: Dictionary = _PerkAndEffectSystem.call("compute_riot_shield_damage", 100, Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(0.0, 0.0, 4.0), true) as Dictionary
	var rear_hit: Dictionary = _PerkAndEffectSystem.call("compute_riot_shield_damage", 100, Vector3.ZERO, Vector3(0.0, 0.0, 1.0), Vector3(0.0, 0.0, -4.0), true) as Dictionary
	_check(bool(front_hit["blocked"]) and int(front_hit["damage"]) == 25 and int(front_hit["mitigated"]) == 75, "Riot Shield blocks 75% of frontal damage (100 -> 25)")
	_check((not bool(rear_hit["blocked"])) and int(rear_hit["damage"]) == 100, "Riot Shield does NOT block rear flank attacks (100 -> 100)")

	# Save/Load round-trip
	var saved: Dictionary = sys.call("to_save_dict") as Dictionary
	var sys2: Variant = _PerkAndEffectSystem.new()
	sys2.call("from_save_dict", saved)
	_check(int(sys2.call("get_burglar_level")) == 3 and bool(sys2.call("has_extra_pocket")) and str(sys2.get("equipped_active_skill")) == "sprint", "PerkAndEffectSystem save/load preserves ranks & equipped active skill")

	# PerkModalView renders 3 cards cleanly and opens/closes without errors
	var modal: CanvasLayer = _PerkModalView.new()
	arena.add_child(modal)
	await process_frame
	modal.call("open_for", sys)
	_check(modal.visible and int(modal.call("get_displayed_card_count")) == 3, "PerkModalView opens with 3 rendered perk cards")
	modal.call("close_modal")
	_check(not modal.visible, "PerkModalView closes cleanly")
	modal.queue_free()
	hc.queue_free()


func _test_global_event_director() -> void:
	print("-- GlobalEventDirector --")
	var dir: Variant = _GlobalEventDirector.new()
	var rng := RandomNumberGenerator.new()
	rng.seed = 909
	var t0: int = 1766500000

	dir.call("tick", t0, 150.0, false, rng)
	_check(
		not bool(dir.call("is_event_active", "airdrop", t0)) and not bool(dir.call("is_event_active", "trader", t0)) and not bool(dir.call("is_event_active", "rest_stop", t0)),
		"High energy (150) does NOT spawn Airdrop, Trader, or Rest Stop"
	)
	_check(bool(dir.call("is_event_active", "destroyed_convoy", t0)), "Daily Destroyed Convoy event spawns automatically")

	var t1: int = t0 + 60
	dir.call("tick", t1, 55.0, false, rng)
	_check(bool(dir.call("is_event_active", "airdrop", t1)) and int(dir.call("get_remaining_seconds", "airdrop", t1)) == 28 * 60, "Low energy (<70) spawns Airdrop with 28 min expiry")
	var trader_ev: Dictionary = dir.call("get_event", "trader") as Dictionary
	var offer_give: Array = ((trader_ev.get("trade_offer", {}) as Dictionary).get("give", [])) as Array
	var has_offer: bool = trader_ev.has("trade_offer") and not offer_give.is_empty()
	_check(bool(dir.call("is_event_active", "trader", t1)) and int(dir.call("get_remaining_seconds", "trader", t1)) == 35 * 60 and has_offer, "Low energy (<70) spawns Trader with 35 min expiry & concrete trade offer")
	_check(not bool(dir.call("is_event_active", "rest_stop", t1)), "Biker Rest Stop stays gated until Chopper is built")

	var t2: int = t1 + 10
	dir.call("tick", t2, 60.0, true, rng)
	_check(bool(dir.call("is_event_active", "rest_stop", t2)) and int(dir.call("get_remaining_seconds", "rest_stop", t2)) == 30 * 60, "Built Chopper unlocks Biker Rest Stop (30 min expiry)")

	var t3: int = t1 + 29 * 60
	var r_exp1: Dictionary = dir.call("tick", t3, 120.0, true, rng) as Dictionary
	_check((not bool(dir.call("is_event_active", "airdrop", t3))) and bool(dir.call("is_event_active", "trader", t3)) and (r_exp1["expired"] as Array).has("airdrop"), "Airdrop expires cleanly after 28 min while Trader remains active")

	var t4: int = t1 + 36 * 60
	dir.call("tick", t4, 120.0, true, rng)
	_check((not bool(dir.call("is_event_active", "trader", t4))) and (not bool(dir.call("is_event_active", "rest_stop", t4))), "Trader (35m) and Rest Stop (30m) expire cleanly")

	var saved: Dictionary = dir.call("to_save_dict") as Dictionary
	var dir2: Variant = _GlobalEventDirector.new()
	dir2.call("from_save_dict", saved)
	_check(int(dir2.get("daily_airdrop_count")) == int(dir.get("daily_airdrop_count")) and (dir2.get("last_spawn_unix") as Dictionary).has("airdrop"), "GlobalEventDirector save/load preserves cooldowns and daily counts")
