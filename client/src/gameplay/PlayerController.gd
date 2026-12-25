class_name PlayerController
extends CharacterBody3D
## Faithful LDOE survivor controller: isometric stick movement, walk/run gait hysteresis,
## sneak 3x melee ambush, tool auto-equip, quick slots, auto-mode, and 120Hz smooth anims.

enum State { IDLE, MOVE, ATTACK, HARVEST, SEARCH, DEAD }

# Exact decompiled StatsCalculatorHelper.GetMoveSpeed (RVA 0x5E49384):
# Barefoot base MoveSpeed = 4.0 m/s (displays as 40 via * 10.0), Dad boots +0.2 -> 42, Tactical +0.6 -> 46
const WALK_SPEED: float = 2.2
const RUN_SPEED: float = 4.0
const SNEAK_SPEED: float = 2.0
const GAIT_RUN_UP: float = 0.62
const GAIT_RUN_DOWN: float = 0.48
const ROT_SPEED: float = 16.0

var state: State = State.IDLE
var is_sneaking: bool = false
var is_auto_mode: bool = false
var is_running_gait: bool = false
var camera_yaw_deg: float = 45.0

var health: HealthComp = null
var status: StatusComp = null
var inventory: InventoryComp = null
var equipment: EquipmentComp = null

var rig: Dictionary = {}
var anim_player: AnimationPlayer = null
var hand_mount: Node3D = null
var muzzle_marker: Marker3D = null
var vfx_pool: VfxPool = null
var target_ring: TargetRing = null
var nav_grid: NavGrid = null

var nearest_interactable: InteractableComp = null
var current_enemy_target: Node3D = null

var _attack_cd: float = 0.0
var _attack_anim_timer: float = 0.0
var _cast_active: bool = false
var _cast_elapsed: float = 0.0
var _cast_damage_time: float = 0.0
var _cast_ending_time: float = 0.0
var _cast_recoil_lock: float = 0.0
var _cast_completed: bool = false
var _attack_overshoot: float = 0.0
var _cast_wdef: Dictionary = {}
var _cast_target: Node3D = null
var _cast_was_sneaking: bool = false
var _burst_shots: int = 0
var _burst_reset_t: float = 0.0
var _last_bonus_max_hp: int = 0
var _combo_idx: int = 0
var _footstep_timer: float = 0.0
var _active_harvest: Node3D = null
var _harvest_timer: float = 0.0
var _active_search: Node3D = null
var _search_timer: float = 0.0
var _search_duration: float = 1.0
var _cur_anim: String = ""
var _auto_path: PackedVector3Array = PackedVector3Array()
var _auto_repath_t: float = 0.0
var _sensor_accum: float = 0.05
var _audio_listener: AudioListener3D = null
var _torch_light: OmniLight3D = null


func _ready() -> void:
	name = "Player"
	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_ON
	collision_layer = 4   # Layer 3 = Player
	collision_mask = 1 | 2 # Collide with World + Closed Doors

	var col := CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.34
	cap.height = 1.72
	col.shape = cap
	col.position = Vector3(0.0, 0.86, 0.0)
	add_child(col)

	health = HealthComp.new()
	health.max_hp = 100
	health.hp = 100
	add_child(health)
	health.hp_changed.connect(func(hp: int, mhp: int) -> void: EventBus.player_hp_changed.emit(hp, mhp))
	health.died.connect(_on_died)

	status = StatusComp.new()
	add_child(status)
	status.needs_changed.connect(func(h: float, t: float, c: float) -> void: EventBus.player_needs_changed.emit(h, t, c))

	inventory = InventoryComp.new()
	add_child(inventory)
	inventory.changed.connect(func() -> void: EventBus.inventory_changed.emit())

	equipment = EquipmentComp.new()
	add_child(equipment)
	equipment.changed.connect(_on_equipment_changed)

	rig = RigBuilder.build_rig("survivor", true)
	if not rig.is_empty():
		var rroot := rig["root"] as Node3D
		add_child(rroot)
		anim_player = rig["anim_player"] as AnimationPlayer
		hand_mount = rig["hand_mount"] as Node3D

	_audio_listener = AudioListener3D.new()
	_audio_listener.name = "PlayerAudioListener"
	_audio_listener.position = Vector3(0.0, 1.4, 0.0)
	add_child(_audio_listener)
	_audio_listener.make_current()

	_torch_light = OmniLight3D.new()
	_torch_light.name = "PlayerTorchLight"
	_torch_light.position = Vector3(0.0, 2.2, 0.0)
	_torch_light.light_color = Color(1.0, 0.90, 0.74)
	_torch_light.light_energy = 1.15
	_torch_light.omni_range = 10.5
	_torch_light.shadow_enabled = false
	_torch_light.visible = false
	add_child(_torch_light)

	# Soft grounded contact shadow disc (anchors survivor feet on bunker grates & lab floors where sun shadows are off!)
	var bsh := MeshInstance3D.new()
	bsh.name = "ContactBlobShadow"
	var bq := QuadMesh.new()
	bq.size = Vector2(0.92, 0.92)
	bsh.mesh = bq
	bsh.rotation_degrees = Vector3(-90.0, 0.0, 0.0)
	bsh.position = Vector3(0.0, 0.025, 0.0)
	bsh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	var bsh_code := Shader.new()
	bsh_code.code = """shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
void fragment() {
	float d = length(UV - vec2(0.5));
	float a = smoothstep(0.49, 0.08, d);
	ALBEDO = vec3(0.02, 0.03, 0.03);
	ALPHA = a * a * 0.44;
}"""
	var bmat := ShaderMaterial.new()
	bmat.shader = bsh_code
	bsh.material_override = bmat
	add_child(bsh)

	InputHub.action_triggered.connect(_on_action_triggered)
	var db := DragBoxCarrier.get_or_attach(self)
	if db != null:
		db.player_applies_speed_mult = true
	_on_equipment_changed()


func _on_equipment_changed() -> void:
	if not rig.is_empty():
		RigBuilder.apply_survivor_outfit(rig["parts"] as Dictionary, equipment.equipped)
		# While actively chopping/mining, keep the active gathering tool in hand without respawning/flickering on durability tick!
		if state == State.HARVEST and is_instance_valid(_active_harvest):
			var htool := str(_active_harvest.get("required_tool"))
			if not htool.is_empty() and hand_mount != null:
				if hand_mount.get_child_count() == 0 or hand_mount.get_child(0).name != ("Prefab_" + htool):
					RigBuilder.attach_weapon(hand_mount, htool)
		else:
			var wdef := equipment.get_weapon_def()
			var pref := str(wdef.get("prefab", ""))
			muzzle_marker = RigBuilder.attach_weapon(hand_mount, pref)
	var wslot := equipment.get_slot("weapon")
	var wid := str(wslot.get("item_id", "fists"))
	var wdef2 := equipment.get_weapon_def()
	EventBus.equipment_changed.emit()
	EventBus.weapon_changed.emit(wid, int(wslot.get("durability", 0)), int(wdef2.get("durability", 0)))


func _physics_process(delta: float) -> void:
	if state == State.DEAD:
		return
	DebugProfiler.begin_scope("player_phys")
	if WorldState.perks != null:
		WorldState.perks.tick(delta, health)
		var bonus_hp := WorldState.perks.get_bonus_max_hp()
		var base_max_hp := 100 + bonus_hp
		var want_max_hp := mini(base_max_hp, health.max_hp_cap) if health.max_hp_cap > 0 else base_max_hp
		if bonus_hp > _last_bonus_max_hp:
			var gained := bonus_hp - _last_bonus_max_hp
			_last_bonus_max_hp = bonus_hp
			health.max_hp = want_max_hp
			health.hp = mini(health.max_hp, health.hp + gained)
			health.hp_changed.emit(health.hp, health.max_hp)
		else:
			_last_bonus_max_hp = bonus_hp
			if health.max_hp != want_max_hp:
				health.max_hp = want_max_hp
				if health.hp > health.max_hp:
					health.hp = health.max_hp
				health.hp_changed.emit(health.hp, health.max_hp)
	var cur_loc_biome := str(ConfigDB.get_location(WorldState.current_location_id).get("biome", ""))
	var is_cold_zone := (cur_loc_biome == "winter") or (WorldState.current_location_id == "bunker_alfa" and WorldState.bunker_floor == 4 and not WorldState.bunker_warm_gen_fixed and BunkerZone.is_pos_in_frost_room(global_position))
	var needs_running := (WorldState.current_location_id != "global_map")
	var cold_res := equipment.get_cold_resist() + (1.0 - WorldState.perks.get_cold_rate_multiplier() if WorldState.perks != null else 0.0)
	status.tick(delta, health, is_cold_zone, clampf(cold_res, 0.0, 0.95), needs_running)
	_attack_cd = maxf(0.0, _attack_cd - delta)
	_attack_anim_timer = maxf(0.0, _attack_anim_timer - delta)
	if _burst_reset_t > 0.0:
		_burst_reset_t -= delta
		if _burst_reset_t <= 0.0:
			_burst_shots = 0

	# Exact decompiled WeaponAttackLocationAction::Update (RVA 0x7F43DC0) + StopCharacterMoveLocationAction:
	# During attack windup [0, _attackDamageTime] + brief recoil lock, movement is strictly LOCKED while aiming/firing!
	if _cast_active:
		_tick_attack_cast(delta)

	var move_in := InputHub.get_move_vector()
	if _is_movement_locked_by_attack():
		velocity = Vector3.ZERO
		state = State.ATTACK
	elif move_in.length_squared() > 0.004:
		if _cast_active and _cast_completed:
			# Authentic LDoE post-shot stutter-step: once bullet fired & recoil finished, moving cancels tail anim!
			_cast_active = false
			_attack_anim_timer = 0.0
		if is_auto_mode:
			set_auto_mode(false)
		_cancel_timed_actions()
		_move_with_input(move_in, delta)
	elif is_auto_mode:
		_tick_auto_mode(delta)
	elif state == State.HARVEST:
		_tick_harvest(delta)
	elif state == State.SEARCH:
		_tick_search(delta)
	else:
		velocity = Vector3.ZERO
		if _attack_anim_timer <= 0.0 and not _cast_active:
			state = State.IDLE
		if InputHub.is_attack_held() and _attack_cd <= 0.0 and not _cast_active:
			perform_attack()

	_sensor_accum += delta
	if _sensor_accum >= 0.05:
		_sensor_accum = 0.0
		_scan_sensors()
	_update_animation()
	DebugProfiler.end_scope("player_phys")


func _is_movement_locked_by_attack() -> bool:
	if not _cast_active:
		return false
	if not _cast_completed:
		return true
	return _cast_elapsed < _cast_recoil_lock


func _tick_attack_cast(delta: float) -> void:
	# Exact WeaponAttackLocationAction`1::Update (RVA 0x7F43DC0), ProcessAttackCast (RVA 0x7F43ED4),
	# and ProcessAttackEnding (RVA 0x7F43E78): subtract damage_time on cast, ending_time on finish,
	# preserving sub-frame overflow up to 0.066s (2 frames @ 30fps, RVA 0x7F437C4).
	_cast_elapsed += delta
	if not _cast_completed and is_instance_valid(_cast_target):
		var d := _cast_target.global_position - global_position
		d.y = 0.0
		if d.length_squared() > 0.001:
			rotation.y = atan2(d.x, d.z)
	if not _cast_completed and _cast_elapsed >= _cast_damage_time:
		_cast_elapsed -= _cast_damage_time
		_cast_completed = true
		_execute_attack_cast_hit()
	if _cast_completed and _cast_elapsed >= _cast_ending_time:
		_attack_overshoot = clampf(_cast_elapsed - _cast_ending_time, 0.0, 0.066)
		_attack_cd = maxf(0.0, _attack_cd - _attack_overshoot)
		_cast_active = false


func _execute_attack_cast_hit() -> void:
	var wdef := _cast_wdef
	var wrange := float(wdef.get("range", 1.6))
	var target: Node3D = _cast_target if is_instance_valid(_cast_target) else _find_best_enemy(wrange + 1.2)
	var muzzle_pos := muzzle_marker.global_position if is_instance_valid(muzzle_marker) else (global_position + Vector3(0.0, 1.22, 0.0) + Vector3(sin(rotation.y), 0.0, cos(rotation.y)) * 0.55)
	var hit_target: Node3D = target if (is_instance_valid(target) and global_position.distance_to(target.global_position) <= wrange + 0.55) else null
	var res := CombatSystem.resolve_player_attack(self, hit_target, wdef, _cast_was_sneaking, equipment, vfx_pool, muzzle_pos, get_world_3d().direct_space_state, _burst_shots + 1, inventory)
	if bool(res.get("fatigue_applied", false)):
		_burst_shots += 1
		_burst_reset_t = 0.42
	if is_sneaking:
		set_sneaking(false)


func _move_with_input(stick: Vector2, delta: float) -> void:
	state = State.MOVE
	var mag := clampf(stick.length(), 0.0, 1.0)
	if is_running_gait:
		if mag < GAIT_RUN_DOWN:
			is_running_gait = false
	else:
		if mag >= GAIT_RUN_UP:
			is_running_gait = true

	var yaw_rad := deg_to_rad(camera_yaw_deg)
	var fwd := Vector3(-sin(yaw_rad), 0.0, -cos(yaw_rad))
	var right := Vector3(cos(yaw_rad), 0.0, -sin(yaw_rad))
	var dir := (right * stick.x - fwd * stick.y)
	if dir.length_squared() > 0.0001:
		dir = dir.normalized()

	var db_c := DragBoxCarrier.get_or_attach(self)
	var carrying_heavy := (db_c != null and db_c.is_carrying())
	if carrying_heavy:
		is_running_gait = false
	var spd := SNEAK_SPEED if is_sneaking else ((RUN_SPEED + equipment.get_move_speed_bonus()) if is_running_gait else WALK_SPEED)
	if carrying_heavy:
		spd = (RUN_SPEED + equipment.get_move_speed_bonus()) * db_c.get_move_speed_multiplier()
	if WorldState.perks != null:
		spd *= WorldState.perks.get_move_speed_multiplier()
	# Exact ColdStatusChecker (RVA 0x4BDB010): freezing slows survivor movement by 35%!
	if status != null and status.is_freezing:
		spd *= 0.65
	velocity = Vector3(dir.x * spd, 0.0, dir.z * spd)
	move_and_slide()
	global_position.y = 0.0

	var target_yaw := atan2(dir.x, dir.z)
	rotation.y = lerp_angle(rotation.y, target_yaw, minf(1.0, ROT_SPEED * delta))

	_footstep_timer -= delta
	if _footstep_timer <= 0.0:
		_footstep_timer = 0.52 if is_sneaking else (0.31 if is_running_gait else 0.44)
		var loc_id := WorldState.current_location_id
		var is_concrete := (
			(loc_id == "bunker_alfa" and WorldState.bunker_floor >= 1)
			or (loc_id == "bunker_bravo" and WorldState.bunker_floor >= 1)
			or loc_id in ["genesis_lab", "sewers", "police_station", "gas_station", "motel", "port", "factory"]
		)
		var on_wood_floor := false
		if loc_id == "home_base":
			var gx := int(floor(global_position.x / 2.0))
			var gz := int(floor(global_position.z / 2.0))
			var tk := "%d,%d" % [gx, gz]
			if WorldState.home_tiles.has(tk):
				var td := WorldState.home_tiles[tk] as Dictionary
				if int(td.get("floor", 0)) > 0:
					on_wood_floor = true
		var step_sfx := ""
		if is_concrete:
			step_sfx = ("sounds_character_concrete_invisible_footsteps%d" % (1 + (randi() % 2))) if is_sneaking else ("sounds_character_concrete_footsteps%d" % (1 + (randi() % 4)))
		elif on_wood_floor:
			step_sfx = "sounds_character_footsteps_wood%d" % (1 + (randi() % 3))
		elif is_sneaking:
			step_sfx = "audio_sounds_character_footsteps_stealth_bush%d" % (1 + (randi() % 4))
		else:
			step_sfx = "sounds_character_footsteps%d" % (2 + (randi() % 4))
		AudioHub.play_sfx(step_sfx, -12.0 if is_sneaking else -9.5, randf_range(0.92, 1.08))


func set_torch_enabled(enabled: bool, underground_subtle: bool = false) -> void:
	if _torch_light != null:
		_torch_light.visible = enabled
		_torch_light.light_energy = 0.28 if underground_subtle else 1.15


func perform_attack() -> void:
	if state == State.DEAD or _attack_cd > 0.0 or _cast_active:
		return
	if WorldState.perks != null and WorldState.perks.is_stunned():
		return
	var db_c := DragBoxCarrier.get_or_attach(self)
	if db_c != null and not db_c.can_attack():
		EventBus.toast_requested.emit("Положите тяжёлый груз, чтобы атаковать!")
		return
	var wdef := equipment.get_weapon_def()
	if WorldState.weapon_mods != null:
		var wid := str(wdef.get("id", ""))
		if not wid.is_empty():
			wdef = WorldState.weapon_mods.compute_modified_stats(wid, wdef)
	var wrange := float(wdef.get("range", 1.6))
	var target := _find_best_enemy(wrange + 1.8)
	current_enemy_target = target
	EventBus.attack_target_changed.emit(target)

	if is_instance_valid(target):
		var d := target.global_position - global_position
		d.y = 0.0
		if d.length_squared() > 0.001:
			rotation.y = atan2(d.x, d.z)

	var atk_spd := EquipmentComp.get_weapon_attack_speed(wdef)
	var cycle := 1.0 / atk_spd
	var style := str(wdef.get("weapon_anim", wdef.get("anim_style", "1h")))
	var def_dmg_t := 0.24 if style == "shotgun" else (0.05 if style == "rifle" else (0.08 if style == "pistol" else 0.20))
	var def_rec_t := 0.14 if style == "shotgun" else (0.06 if style == "rifle" else (0.08 if style == "pistol" else 0.12))
	_cast_damage_time = minf(float(wdef.get("damage_time", def_dmg_t)), cycle * 0.48)
	_cast_ending_time = maxf(0.04, cycle - _cast_damage_time)
	_cast_recoil_lock = minf(float(wdef.get("recoil_lock", def_rec_t)), _cast_ending_time * 0.65)
	_attack_cd = maxf(0.0, cycle - _attack_overshoot)
	_attack_anim_timer = minf(0.80 if style == "shotgun" else 0.48, cycle * 0.92)
	_cast_active = true
	_cast_elapsed = _attack_overshoot
	_attack_overshoot = 0.0
	_cast_completed = false
	_cast_wdef = wdef
	_cast_target = target
	_cast_was_sneaking = is_sneaking
	velocity = Vector3.ZERO
	state = State.ATTACK
	_play_attack_anim(wdef)


func _play_attack_anim(wdef: Dictionary) -> void:
	if anim_player == null:
		return
	var style := str(wdef.get("weapon_anim", wdef.get("anim_style", "1h")))
	var clip := "attack_1h"
	if style == "shotgun":
		clip = "shotgun_shoot" if anim_player.has_animation("shotgun_shoot") else "rifle_shoot"
	elif style == "pistol":
		clip = "pistol_shoot"
	elif style == "rifle":
		clip = "rifle_shoot"
	elif style == "unarmed":
		var opts := ["attack_fist", "attack_fist_1", "attack_fist_2"]
		clip = opts[_combo_idx % opts.size()]
		_combo_idx += 1
	else:
		var opts1 := ["attack_1h", "attack_1h_1", "attack_1h_2"]
		clip = opts1[_combo_idx % opts1.size()]
		_combo_idx += 1
	if anim_player.has_animation(clip):
		_cur_anim = clip
		anim_player.stop()
		anim_player.play(clip, 0.04)


func _update_animation() -> void:
	if anim_player == null or state == State.DEAD:
		return
	if _attack_anim_timer > 0.0 or _cast_active:
		return
	var wdef := equipment.get_weapon_def()
	var style := str(wdef.get("weapon_anim", "1h"))
	var want := "idle"
	if state == State.HARVEST and is_instance_valid(_active_harvest):
		var hk := str(_active_harvest.get("resource_kind"))
		want = "chop" if hk in ["tree", "oak", "maple"] else ("mine" if hk in ["rock", "iron", "copper"] else "gather_hands")
	elif state == State.SEARCH:
		want = "loot"
	elif state == State.MOVE:
		if is_sneaking:
			want = "sneak_walk"
		elif style in ["rifle", "shotgun"] and anim_player.has_animation("rifle_run"):
			want = "rifle_run" if is_running_gait else "rifle_walk"
		elif style == "pistol" and anim_player.has_animation("pistol_run"):
			want = "pistol_run" if is_running_gait else "pistol_walk"
		else:
			want = "run" if is_running_gait else "walk"
	else:
		if is_sneaking:
			want = "sneak_idle"
		elif style == "shotgun" and anim_player.has_animation("shotgun_idle"):
			want = "shotgun_idle"
		elif style in ["rifle", "shotgun"] and anim_player.has_animation("rifle_idle"):
			want = "rifle_idle"
		elif style == "pistol" and anim_player.has_animation("pistol_idle"):
			want = "pistol_idle"
		elif style == "unarmed" and anim_player.has_animation("idle_unarmed"):
			want = "idle_unarmed"
		else:
			want = "idle"
	if (want != _cur_anim or not anim_player.is_playing()) and anim_player.has_animation(want):
		_cur_anim = want
		if state == State.HARVEST and is_instance_valid(_active_harvest):
			var sw := maxf(0.25, float(_active_harvest.get("swing_time")))
			var ares := anim_player.get_animation(want)
			anim_player.speed_scale = clampf((ares.length if ares != null else 1.0) / sw, 0.85, 1.5)
		else:
			anim_player.speed_scale = 1.0
		anim_player.play(want, 0.12)


func set_sneaking(v: bool) -> void:
	if is_sneaking == v:
		return
	is_sneaking = v
	EventBus.player_sneak_changed.emit(is_sneaking)


func set_auto_mode(v: bool) -> void:
	if v:
		var db_chk := get_node_or_null("DragBoxCarrier") as DragBoxCarrier
		if db_chk != null and db_chk.is_carrying():
			EventBus.toast_requested.emit("Нельзя включить авто-режим с тяжёлым грузом!")
			return
	if is_auto_mode == v:
		return
	is_auto_mode = v
	_auto_path = PackedVector3Array()
	EventBus.player_auto_changed.emit(is_auto_mode)


func _can_harvest_node(node: Node) -> bool:
	if not is_instance_valid(node) or bool(node.get("depleted")):
		return false
	var req_tool := str(node.get("required_tool")) if node.get("required_tool") != null else ""
	var req_tier := int(node.get("required_tool_tier")) if node.get("required_tool_tier") != null else 1
	if not req_tool.is_empty() and not _has_tool_available(req_tool, req_tier):
		return false
	var yitem := str(node.get("yield_item")) if node.get("yield_item") != null else ""
	if not yitem.is_empty() and inventory != null and not inventory.can_add_item(yitem, 1):
		return false
	return true


func start_harvest(node: Node3D) -> void:
	if not is_instance_valid(node) or bool(node.get("depleted")):
		return
	var yitem := str(node.get("yield_item")) if node.get("yield_item") != null else ""
	if not yitem.is_empty() and inventory != null and not inventory.can_add_item(yitem, 1):
		EventBus.toast_requested.emit("Инвентарь полон!")
		if is_auto_mode:
			set_auto_mode(false)
		return
	var req_tool := str(node.get("required_tool"))
	var req_tier := int(node.get("required_tool_tier")) if node.get("required_tool_tier") != null else 1
	if not req_tool.is_empty():
		if not equipment.has_tool(req_tool, inventory, req_tier):
			var label := ("железный топор" if req_tier >= 2 else "топор") if req_tool == "hatchet" else ("железная кирка" if req_tier >= 2 else "кирка")
			EventBus.toast_requested.emit("Нужен %s!" % label)
			return
		# Temporarily show tool in hand visual WITHOUT unequipping active weapon (GatheringLocationAction RVA 0x455ACAC)!
		if hand_mount != null:
			RigBuilder.attach_weapon(hand_mount, req_tool)
	_active_harvest = node
	_harvest_timer = 0.0
	_cur_anim = ""
	state = State.HARVEST
	var d := node.global_position - global_position
	rotation.y = atan2(d.x, d.z)


func start_search(container: Node3D, duration: float = 1.1) -> void:
	if not is_instance_valid(container):
		return
	_active_search = container
	_search_timer = 0.0
	_search_duration = maxf(0.15, duration)
	state = State.SEARCH
	var d := container.global_position - global_position
	rotation.y = atan2(d.x, d.z)
	EventBus.search_progress_changed.emit(true, 0.0, container.global_position)


func _tick_harvest(delta: float) -> void:
	if not is_instance_valid(_active_harvest) or bool(_active_harvest.get("depleted")):
		_cancel_timed_actions()
		return
	_harvest_timer += delta
	var swing_time := float(_active_harvest.get("swing_time"))
	EventBus.search_progress_changed.emit(true, clampf(_harvest_timer / maxf(0.2, swing_time), 0.0, 1.0), _active_harvest.global_position)
	if _harvest_timer >= swing_time:
		_harvest_timer = 0.0
		var req_tool := str(_active_harvest.get("required_tool"))
		if not req_tool.is_empty() and not equipment.has_tool(req_tool, inventory):
			_cancel_timed_actions()
			return
		var ok := bool(_active_harvest.call("apply_hit", self))
		if not ok or bool(_active_harvest.get("depleted")):
			_cancel_timed_actions()
		elif not req_tool.is_empty() and not equipment.has_tool(req_tool, inventory):
			_cancel_timed_actions()
		elif anim_player != null and not _cur_anim.is_empty() and anim_player.has_animation(_cur_anim):
			# Re-sync chop/mine swing cleanly with next hit cycle!
			anim_player.seek(0.0, true)
			if not anim_player.is_playing():
				anim_player.play(_cur_anim, 0.06)


func _tick_search(delta: float) -> void:
	if not is_instance_valid(_active_search):
		_cancel_timed_actions()
		return
	_search_timer += delta
	EventBus.search_progress_changed.emit(true, clampf(_search_timer / _search_duration, 0.0, 1.0), _active_search.global_position)
	if _search_timer >= _search_duration:
		var c := _active_search
		_cancel_timed_actions()
		if c.has_method("finish_search"):
			c.call("finish_search", self)


func _cancel_timed_actions() -> void:
	var was_harvest := (_active_harvest != null)
	if _active_harvest != null or _active_search != null:
		EventBus.search_progress_changed.emit(false, 0.0, Vector3.ZERO)
	_active_harvest = null
	_active_search = null
	if was_harvest and hand_mount != null:
		# Restore equipped weapon visual after gathering completes (GatheringLocationAction.Completed)!
		var wdef := equipment.get_weapon_def()
		muzzle_marker = RigBuilder.attach_weapon(hand_mount, str(wdef.get("prefab", "")))
	if anim_player != null:
		anim_player.speed_scale = 1.0
	if state in [State.HARVEST, State.SEARCH]:
		state = State.IDLE


func _has_tool_available(tool_kind: String, min_tier: int = 1) -> bool:
	return equipment.has_tool(tool_kind, inventory, min_tier)


func use_quick_slot(slot_name: String) -> void:
	if WorldState.perks != null and WorldState.perks.is_stunned():
		return
	if slot_name == "quick_2" and not WorldState.extra_pocket_unlocked:
		EventBus.toast_requested.emit("Дополнительный карман заблокирован!")
		return
	var s := equipment.get_slot(slot_name)
	if InventoryComp.is_slot_empty(s):
		return
	var iid := str(s["item_id"])
	var def := ConfigDB.get_item(iid)
	var cat := str(def.get("category", def.get("type", "")))
	# Authentic LDoE throwable grenade (M67: 200 AoE damage in 4.5m radius!)
	var throw_dmg := int(def.get("throw_damage", 0))
	if throw_dmg > 0:
		_throw_grenade(def, slot_name, s)
		return
	# Exact UseQuickSlotLocationAction.FindEquipInventoryCell (RVA 0x570899C): supports weapons, tools AND armor!
	var allowed := EquipmentComp.get_item_allowed_slots(iid)
	if not allowed.is_empty() and allowed[0] in ["weapon", "head", "torso", "legs", "feet"]:
		var dst_slot := allowed[0]
		var cur_e := equipment.get_slot(dst_slot)
		equipment.set_slot(dst_slot, s)
		equipment.set_slot(slot_name, cur_e)
		return
	var heal_amt := int(def.get("heal_amount", def.get("heal", 0)))
	var food_amt := float(def.get("hunger_restore", def.get("food", 0.0)))
	var water_amt := float(def.get("thirst_restore", def.get("water", 0.0)))
	if def.has("rad_cure"):
		var zm_p := get_parent()
		if zm_p != null and zm_p.get("active_zone") is BunkerBravoZone:
			(zm_p.get("active_zone") as BunkerBravoZone).use_antirad_item(self, iid, false)
	if heal_amt > 0:
		health.heal(heal_amt)
		EventBus.floating_delta_requested.emit("+%d HP" % heal_amt, false)
	if food_amt > 0.0:
		status.eat(food_amt)
	if water_amt > 0.0:
		status.drink(water_amt)
	if iid == "bandage":
		AudioHub.play_sfx("sync_sounds_bandage", -3.0)
	elif iid == "medkit":
		AudioHub.play_sfx("sounds_other_medicine", -3.0)
	elif water_amt > food_amt:
		AudioHub.play_sfx("sounds_character_drink", -3.0)
	else:
		AudioHub.play_sfx("sounds_other_medicament", -4.0)
	# Decrement/clear stack BEFORE adding return_item (empty_bottle) so full inventory never drops the bottle!
	var rem := int(s["count"]) - 1
	if rem <= 0:
		equipment.set_slot(slot_name, {})
	else:
		s["count"] = rem
		equipment.set_slot(slot_name, s)
	var ret_item := str(def.get("return_item", ""))
	if not ret_item.is_empty():
		inventory.add_item(ret_item, 1)


func _throw_grenade(def: Dictionary, slot_name: String, slot_data: Dictionary) -> void:
	var g_dmg_mult := WorldState.perks.get_grenade_damage_multiplier() if WorldState.perks != null else 1.0
	var g_rad_bonus := WorldState.perks.get_grenade_range_bonus() if WorldState.perks != null else 0.0
	var dmg := int(round(float(int(def.get("throw_damage", 200))) * g_dmg_mult))
	var rad := float(def.get("throw_radius", 4.5)) + g_rad_bonus
	var target := _find_best_enemy(9.0)
	var impact := target.global_position if is_instance_valid(target) else (global_position + Vector3(sin(rotation.y), 0.0, cos(rotation.y)) * 4.5)
	if is_instance_valid(target):
		var d := impact - global_position
		d.y = 0.0
		if d.length_squared() > 0.01:
			rotation.y = atan2(d.x, d.z)
	var rem := int(slot_data["count"]) - 1
	if rem <= 0:
		equipment.set_slot(slot_name, {})
	else:
		slot_data["count"] = rem
		equipment.set_slot(slot_name, slot_data)
	var fuse_sec := 0.75
	if vfx_pool != null:
		vfx_pool.spawn_aoe_ring(impact, rad, fuse_sec, Color(1.0, 0.35, 0.10, 0.55))
	EventBus.toast_requested.emit("Граната брошена!")
	var tw := create_tween()
	tw.tween_interval(fuse_sec)
	tw.tween_callback(func() -> void:
		if not is_inside_tree():
			return
		if vfx_pool != null:
			vfx_pool.spawn_explosion(impact, rad)
		AudioHub.play_3d("sounds_other_barrel_explosion", impact, 1.0)
		var hits := 0
		var space := get_world_3d().direct_space_state
		for n in get_tree().get_nodes_in_group("enemies"):
			if n is Node3D and n.has_method("is_alive_enemy") and bool(n.call("is_alive_enemy")):
				var en := n as Node3D
				var dist := Vector2(en.global_position.x - impact.x, en.global_position.z - impact.z).length()
				if dist <= rad:
					var los := CombatSystem.has_line_of_sight(space, impact, en.global_position)
					if bool(los["clear"]) and en.has_method("receive_damage"):
						var dealt: int = en.call("receive_damage", dmg, true, self)
						EventBus.damage_dealt.emit(en, dealt, true, en.global_position)
						hits += 1
		var self_d := Vector2(global_position.x - impact.x, global_position.z - impact.z).length()
		if self_d <= rad * 0.75 and state != State.DEAD:
			var slos := CombatSystem.has_line_of_sight(space, impact, global_position)
			if bool(slos["clear"]):
				receive_enemy_hit(maxi(25, int(float(dmg) * 0.35)), false, self)
		EventBus.toast_requested.emit("Взрыв гранаты! Задето врагов: %d" % hits)
	)


func trigger_weapon_active_skill() -> bool:
	if state == State.DEAD or WorldState.weapon_mods == null:
		return false
	if WorldState.perks != null and WorldState.perks.is_stunned():
		return false
	var wdef := equipment.get_weapon_def()
	var wid := str(wdef.get("id", ""))
	if wid.is_empty():
		return false
	var res := WorldState.weapon_mods.trigger_active_skill(wid, wdef)
	if not bool(res.get("ok", false)):
		var rsn := str(res.get("reason", ""))
		if not rsn.is_empty():
			EventBus.toast_requested.emit(rsn)
		return false
	var skill_id := str(res.get("skill_id", ""))
	var base_dmg := int(wdef.get("damage", 20))
	var skill_dmg := maxi(1, int(res.get("damage", base_dmg)))
	var wrange := float(wdef.get("range", 8.0))
	var target := current_enemy_target if is_instance_valid(current_enemy_target) else _find_best_enemy(wrange + 1.5, true)
	var space := get_world_3d().direct_space_state
	var fwd := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
	if is_instance_valid(target):
		var to_t := target.global_position - global_position
		to_t.y = 0.0
		if to_t.length_squared() > 0.01:
			fwd = to_t.normalized()
			rotation.y = atan2(fwd.x, fwd.z)
	var muzzle := muzzle_marker.global_position if is_instance_valid(muzzle_marker) else (global_position + Vector3(0.0, 1.25, 0.0))
	match skill_id:
		"grenade_launcher":
			var impact := target.global_position if is_instance_valid(target) else (global_position + fwd * minf(wrange, 7.5))
			var rad := maxf(3.0, float(res.get("aoe_radius", 3.5)))
			var gl_dmg := maxi(80, skill_dmg)
			if vfx_pool != null:
				vfx_pool.spawn_explosion(impact, rad)
			AudioHub.play_3d("sounds_other_barrel_explosion", impact, 0.5)
			for n in get_tree().get_nodes_in_group("enemies"):
				if n is Node3D and n.has_method("is_alive_enemy") and bool(n.call("is_alive_enemy")):
					var en := n as Node3D
					if Vector2(en.global_position.x - impact.x, en.global_position.z - impact.z).length() <= rad:
						if bool(CombatSystem.has_line_of_sight(space, impact, en.global_position)["clear"]) and en.has_method("receive_damage"):
							var dealt: int = en.call("receive_damage", gl_dmg, true, self, 0.2)
							EventBus.damage_dealt.emit(en, dealt, true, en.global_position)
		"spread_shot":
			var hits := 0
			var hit_pts: Array[Vector3] = []
			AudioHub.play_sfx("sounds_weapons_shotgun", 0.5, 0.92)
			for n in get_tree().get_nodes_in_group("enemies"):
				if hits >= 6:
					break
				if n is Node3D and n.has_method("is_alive_enemy") and bool(n.call("is_alive_enemy")):
					var en := n as Node3D
					if CombatSystem.is_in_cone_deg(global_position, fwd, en.global_position, wrange + 1.0, 28.0):
						if bool(CombatSystem.has_line_of_sight(space, global_position, en.global_position)["clear"]) and en.has_method("receive_damage"):
							var dealt: int = en.call("receive_damage", skill_dmg, true, self, 0.15)
							EventBus.damage_dealt.emit(en, dealt, true, en.global_position)
							hit_pts.append(en.global_position + Vector3(0.0, 1.0, 0.0))
							hits += 1
			if vfx_pool != null:
				vfx_pool.spawn_shotgun_blast(muzzle, fwd, wrange + 1.0, hit_pts)
		"leg_shot":
			if is_instance_valid(target) and target.has_method("receive_damage"):
				var dealt: int = target.call("receive_damage", skill_dmg, true, self, 0.15)
				EventBus.damage_dealt.emit(target, dealt, true, target.global_position)
				if vfx_pool != null:
					vfx_pool.spawn_gunshot(muzzle, target.global_position + Vector3(0.0, 0.7, 0.0), true)
				if target is EnemyController:
					var ec := target as EnemyController
					ec.def = ec.def.duplicate(true)
					ec.def["move_speed"] = maxf(0.8, float(ec.def.get("move_speed", 2.5)) * 0.55)
			AudioHub.play_sfx("sounds_weapons_glock", 0.0, 0.88)
		"heavy_burst":
			if is_instance_valid(target) and target.has_method("receive_damage"):
				var dealt: int = target.call("receive_damage", maxi(skill_dmg, int(float(base_dmg) * 2.2)), true, self, 0.25)
				EventBus.damage_dealt.emit(target, dealt, true, target.global_position)
				if vfx_pool != null:
					vfx_pool.spawn_gunshot(muzzle, target.global_position + Vector3(0.0, 1.0, 0.0), true)
			AudioHub.play_sfx("sounds_weapons_m16", 0.0, 1.05)
		"gut_hook":
			if is_instance_valid(target) and target.has_method("receive_damage"):
				var dealt: int = target.call("receive_damage", skill_dmg, true, self, 0.20)
				EventBus.damage_dealt.emit(target, dealt, true, target.global_position)
				var bleed_tw := create_tween()
				for _bi in range(3):
					bleed_tw.tween_interval(1.0)
					bleed_tw.tween_callback(func() -> void:
						if is_instance_valid(target) and target.has_method("is_alive_enemy") and bool(target.call("is_alive_enemy")):
							var bd: int = target.call("receive_damage", 12, false, self, 1.0)
							EventBus.damage_dealt.emit(target, bd, false, target.global_position)
					)
			AudioHub.play_sfx("sounds_hit_01", 0.0, 0.85)
		"piercing_blow":
			if is_instance_valid(target) and target.has_method("receive_damage"):
				var dealt: int = target.call("receive_damage", skill_dmg, true, self, 1.0)
				EventBus.damage_dealt.emit(target, dealt, true, target.global_position)
			AudioHub.play_sfx("sounds_hit_01", 0.0, 1.15)
	equipment.consume_weapon_durability(2, inventory)
	EventBus.floating_delta_requested.emit(str(res.get("name", skill_id)).to_upper(), false)
	return true


func _on_action_triggered(action_name: String) -> void:
	if state == State.DEAD:
		return
	match action_name:
		"attack":
			perform_attack()
		"interact":
			if is_instance_valid(nearest_interactable):
				nearest_interactable.trigger(self)
		"sneak_toggle":
			set_sneaking(not is_sneaking)
		"auto_toggle":
			set_auto_mode(not is_auto_mode)
		"quick_1":
			use_quick_slot("quick_1")
		"quick_2":
			if WorldState.extra_pocket_unlocked:
				use_quick_slot("quick_2")
		"active_skill":
			if WorldState.perks != null:
				var sk_res := WorldState.perks.trigger_active_skill(health)
				if bool(sk_res.get("ok", false)) and str(sk_res.get("skill_id", "")) == "roll":
					var dash_dist := float(sk_res.get("dash_distance", 3.2))
					var dash_dir := Vector3(sin(rotation.y), 0.0, cos(rotation.y)).normalized()
					move_and_collide(dash_dir * dash_dist)
					global_position.y = 0.0
					EventBus.floating_delta_requested.emit("ПЕРЕКАТ!", false)
		"weapon_skill":
			trigger_weapon_active_skill()
		"drop_cargo":
			var db_d := DragBoxCarrier.get_or_attach(self)
			if db_d != null and db_d.is_carrying():
				db_d.drop_cargo()


func _scan_sensors() -> void:
	var best: InteractableComp = null
	var best_d := 2.85
	for n in get_tree().get_nodes_in_group("interactables"):
		if n is InteractableComp and (n as InteractableComp).enabled:
			var ic := n as InteractableComp
			var d := Vector2(ic.global_position.x - global_position.x, ic.global_position.z - global_position.z).length()
			if d <= ic.radius and d < best_d:
				best_d = d
				best = ic
	if best != nearest_interactable:
		nearest_interactable = best
		EventBus.interact_target_changed.emit(best)

	var wdef := equipment.get_weapon_def()
	var wrange := float(wdef.get("range", 1.6))
	var lock_dist := maxf(3.8, wrange + 1.4)
	var best_e := _find_best_enemy(lock_dist, true)
	if best_e == null:
		# Still lock onto any enemy actively chasing/aggroed with line of sight within 8.5m
		var near_e := _find_best_enemy(8.5, true)
		if near_e != null and near_e is EnemyController and int((near_e as EnemyController).ai_state) >= 1:
			best_e = near_e
	if best_e != current_enemy_target:
		current_enemy_target = best_e
		EventBus.attack_target_changed.emit(best_e)

	if target_ring != null:
		if is_instance_valid(best):
			target_ring.show_at(best.global_position, best.ring_radius, false)
		elif is_instance_valid(best_e):
			target_ring.show_at(best_e.global_position, 0.85, true)
		else:
			target_ring.hide_ring()


func _find_best_enemy(max_dist: float, require_los: bool = false) -> Node3D:
	var best: Node3D = null
	var best_d := max_dist
	var space := get_world_3d().direct_space_state if (require_los and is_inside_tree()) else null
	for n in get_tree().get_nodes_in_group("enemies"):
		if n is Node3D and n.has_method("is_alive_enemy") and bool(n.call("is_alive_enemy")):
			var en := n as Node3D
			var d := Vector2(en.global_position.x - global_position.x, en.global_position.z - global_position.z).length()
			if d < best_d:
				if space != null and d > 2.2:
					var los := CombatSystem.has_line_of_sight(space, global_position, en.global_position)
					if not bool(los["clear"]):
						continue
				best_d = d
				best = en
	return best


func _tick_auto_mode(delta: float) -> void:
	if WorldState.perks != null and WorldState.perks.is_stunned():
		return
	var db_chk := get_node_or_null("DragBoxCarrier") as DragBoxCarrier
	if db_chk != null and db_chk.is_carrying():
		set_auto_mode(false)
		return
	# If actively harvesting or searching, let the timed action finish cleanly
	if state == State.HARVEST:
		_tick_harvest(delta)
		return
	if state == State.SEARCH:
		_tick_search(delta)
		return

	var en := _find_best_enemy(14.0, true)
	var target_node: Node3D = en
	var want_attack := true
	var skipped_inv_full := false
	if target_node == null:
		want_attack = false
		var best_d := 24.0
		for n in get_tree().get_nodes_in_group("interactables"):
			if not (n is InteractableComp) or not (n as InteractableComp).enabled:
				continue
			var ic := n as InteractableComp
			if ic.interact_kind == "resource":
				var parent_res := ic.get_parent()
				if parent_res == null or bool(parent_res.get("depleted")):
					continue
				var req_tool := str(parent_res.get("required_tool")) if parent_res.get("required_tool") != null else ""
				var req_tier := int(parent_res.get("required_tool_tier")) if parent_res.get("required_tool_tier") != null else 1
				if not _has_tool_available(req_tool, req_tier):
					continue
				var yitem := str(parent_res.get("yield_item")) if parent_res.get("yield_item") != null else ""
				if not yitem.is_empty() and inventory != null and not inventory.can_add_item(yitem, 1):
					skipped_inv_full = true
					continue
				var d := global_position.distance_to(ic.global_position)
				if d < best_d:
					best_d = d
					target_node = ic
			elif ic.interact_kind in ["chest", "corpse"]:
				var par := ic.get_parent()
				if par != null and par.has_method("get_loot_items"):
					var li: Array = par.call("get_loot_items") as Array
					if li.is_empty():
						continue
					if par.get("searched") != null and bool(par.get("searched")):
						continue
					var any_fits := false
					for item_v in li:
						if item_v is Dictionary and not InventoryComp.is_slot_empty(item_v as Dictionary):
							if inventory == null or inventory.can_add_item(str((item_v as Dictionary).get("item_id", "")), 1):
								any_fits = true
								break
					if not any_fits:
						skipped_inv_full = true
						continue
					var d2 := global_position.distance_to(ic.global_position)
					if d2 < best_d:
						best_d = d2
						target_node = ic
	if target_node == null:
		set_auto_mode(false)
		EventBus.toast_requested.emit("Инвентарь полон! Авто-режим остановлен." if skipped_inv_full else "Авто-режим завершён: нет доступных целей.")
		return
	var reach := float(equipment.get_weapon_def().get("range", 1.6)) if want_attack else 1.85
	if global_position.distance_to(target_node.global_position) <= reach:
		velocity = Vector3.ZERO
		if want_attack:
			perform_attack()
		elif target_node is InteractableComp:
			(target_node as InteractableComp).trigger(self)
		return
	_auto_repath_t -= delta
	if _auto_repath_t <= 0.0 and nav_grid != null:
		_auto_repath_t = 0.45
		_auto_path = nav_grid.find_path(global_position, target_node.global_position)
	var wp := target_node.global_position
	if not _auto_path.is_empty():
		while _auto_path.size() > 1 and global_position.distance_to(_auto_path[0]) < 0.45:
			_auto_path.remove_at(0)
		wp = _auto_path[0]
	var dir := wp - global_position
	dir.y = 0.0
	if dir.length_squared() > 0.01:
		dir = dir.normalized()
		state = State.MOVE
		is_running_gait = true
		var auto_spd := RUN_SPEED + equipment.get_move_speed_bonus()
		if status != null and status.is_freezing:
			auto_spd *= 0.65
		if WorldState.perks != null:
			auto_spd *= WorldState.perks.get_move_speed_multiplier()
		velocity = dir * auto_spd
		move_and_slide()
		global_position.y = 0.0
		rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, ROT_SPEED * delta))


func play_scripted_anim(anim_name: String) -> void:
	if anim_player == null:
		return
	var target := anim_name
	if not anim_player.has_animation(target):
		if target == "walk" and anim_player.has_animation("run"):
			target = "run"
		elif anim_player.has_animation("idle"):
			target = "idle"
		else:
			return
	_cur_anim = target
	anim_player.speed_scale = 1.0
	anim_player.play(target, 0.10)


func receive_enemy_hit(raw_dmg: int, ignore_armor: bool = false, attacker: Node = null) -> int:
	if state == State.DEAD:
		return 0
	if WorldState.perks != null and WorldState.perks.is_invulnerable():
		EventBus.floating_delta_requested.emit("УКЛОНЕНИЕ", false)
		return 0
	var armor := equipment.get_total_armor()
	var dealt := health.apply_damage(raw_dmg, armor, false, attacker, ignore_armor)
	if dealt > 0 and not ignore_armor:
		equipment.damage_random_armor(1)
	if dealt > 0:
		var cam := get_viewport().get_camera_3d() if get_viewport() != null else null
		if cam is IsoCamera:
			(cam as IsoCamera).add_shake(0.16)
	EventBus.damage_dealt.emit(self, dealt, false, global_position)
	return dealt


func _on_died(_killer: Node) -> void:
	state = State.DEAD
	velocity = Vector3.ZERO
	_cancel_timed_actions()
	if anim_player != null and anim_player.has_animation("death"):
		anim_player.play("death")
	EventBus.player_died.emit()
