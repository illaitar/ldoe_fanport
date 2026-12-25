class_name WildlifeController
extends CharacterBody3D

signal bleed_inflicted(target: Node, stacks: int)
signal state_changed(new_state: int)

enum AiState { GRAZE, FLEE, CHASE, ATTACK, DEAD }

const SPECIES_DEFS := {
	"deer": {
		"name": "Олень",
		"passive": true,
		"max_hp": 25,
		"damage": 0,
		"walk_speed": 1.65,
		"run_speed": 5.60,
		"flee_standing": 6.5,
		"flee_sneaking": 1.8,
		"flee_stinky": 8.5,
		"aggro_range": 0.0,
		"attack_range": 0.0,
		"attack_cd": 1.0,
		"bleed_chance": 0.0,
		"xp": 25,
		"mesh": "ZombeDeer",
		"material": "deer",
		"scale": 0.78,
		"meat_min": 2,
		"meat_max": 2,
		"hide_min": 1,
		"hide_max": 2,
		"death_sfx": "sounds_deer_death",
		"attack_sfx": "",
	},
	"fox": {
		"name": "Лиса",
		"passive": true,
		"max_hp": 30,
		"damage": 0,
		"walk_speed": 1.95,
		"run_speed": 5.85,
		"flee_standing": 6.5,
		"flee_sneaking": 1.8,
		"flee_stinky": 8.5,
		"aggro_range": 0.0,
		"attack_range": 0.0,
		"attack_cd": 1.0,
		"bleed_chance": 0.0,
		"xp": 30,
		"mesh": "Fox",
		"material": "fox",
		"scale": 0.95,
		"meat_min": 1,
		"meat_max": 2,
		"hide_min": 1,
		"hide_max": 2,
		"death_sfx": "sounds_wolf_death",
		"attack_sfx": "",
	},
	"wolf": {
		"name": "Серый волк",
		"passive": false,
		"max_hp": 40,
		"damage": 7,
		"walk_speed": 1.95,
		"run_speed": 3.95,
		"flee_standing": 0.0,
		"flee_sneaking": 0.0,
		"flee_stinky": 0.0,
		"aggro_range": 7.5,
		"attack_range": 1.45,
		"attack_cd": 1.05,
		"bleed_chance": 0.25,
		"xp": 30,
		"mesh": "Wolf",
		"material": "wolf",
		"scale": 1.0,
		"meat_min": 1,
		"meat_max": 2,
		"hide_min": 1,
		"hide_max": 1,
		"death_sfx": "sounds_wolf_death",
		"attack_sfx": "audio_sounds_wolf_attack1",
	},
	"rabid_wolf": {
		"name": "Бешеный волк",
		"passive": false,
		"max_hp": 60,
		"damage": 10,
		"walk_speed": 2.25,
		"run_speed": 4.35,
		"flee_standing": 0.0,
		"flee_sneaking": 0.0,
		"flee_stinky": 0.0,
		"aggro_range": 7.5,
		"attack_range": 1.50,
		"attack_cd": 0.92,
		"bleed_chance": 0.40,
		"xp": 45,
		"mesh": "ZombieWolf",
		"material": "wolf_zombie",
		"scale": 1.05,
		"meat_min": 1,
		"meat_max": 2,
		"hide_min": 1,
		"hide_max": 2,
		"death_sfx": "sounds_wolf_death",
		"attack_sfx": "sounds_wolf_zombie_attack",
	},
}

const ZONE_BORDER_LIMIT: float = 21.8

var species: String = "deer"
var animal_uid: String = ""
var enemy_name: String = "Олень"
var display_name: String = "Олень"
var def: Dictionary = {}
var ai_state: AiState = AiState.GRAZE

var health: HealthComp = null
var hp: int:
	get:
		return health.hp if health != null else 0
var max_hp: int:
	get:
		return health.max_hp if health != null else 25

const _PerkSys = preload("res://src/gameplay/PerkAndEffectSystem.gd")

var player_ref: PlayerController = null
var nav_grid: NavGrid = null
var vfx_pool: VfxPool = null
var effect_system: _PerkSys = null
var used_apk_mesh: bool = false

var _visual_root: Node3D = null
var _rig_anim: AnimationPlayer = null
var _cur_anim: String = ""
var _col_shape: CollisionShape3D = null
var _corpse_loot: Array[Dictionary] = []
var _corpse_interact: InteractableComp = null
var _path: PackedVector3Array = PackedVector3Array()
var _repath_t: float = 0.0
var _attack_cd: float = 0.0
var _graze_target: Vector3 = Vector3.ZERO
var _graze_wait: float = 0.0
var _flee_timer: float = 0.0
var _gait_phase: float = 0.0
var _aggroed: bool = false
var _rng := RandomNumberGenerator.new()


static func resolve_hide_item_id() -> String:
	if not ConfigDB.get_item("animal_hide").is_empty():
		return "animal_hide"
	return "raw_hide"


func setup(
	p_species: String,
	p_uid: String,
	p_player: PlayerController,
	p_nav: NavGrid,
	p_vfx: VfxPool,
	p_seed: int = 0
) -> void:
	species = p_species if SPECIES_DEFS.has(p_species) else "deer"
	def = (SPECIES_DEFS[species] as Dictionary).duplicate(true)
	animal_uid = p_uid if not p_uid.is_empty() else ("%s_%d" % [species, get_instance_id()])
	enemy_name = str(def["name"])
	display_name = enemy_name
	name = "Wildlife_" + animal_uid
	player_ref = p_player
	nav_grid = p_nav
	vfx_pool = p_vfx

	if p_seed != 0:
		_rng.seed = p_seed
	else:
		_rng.randomize()

	health = HealthComp.new()
	health.max_hp = int(def["max_hp"])
	health.hp = health.max_hp
	add_child(health)
	health.died.connect(_on_died)

	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	collision_layer = 8
	collision_mask = 1 | 2

	_col_shape = CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.36
	cap.height = 1.05
	_col_shape.shape = cap
	_col_shape.position = Vector3(0.0, 0.52, 0.0)
	add_child(_col_shape)

	_build_visual()
	add_to_group("enemies")
	_pick_graze_target()


func _build_visual() -> void:
	_visual_root = Node3D.new()
	_visual_root.name = "AnimalVisual"
	add_child(_visual_root)

	var sc := float(def.get("scale", 1.0))
	var rig_id := "wolf" if species == "rabid_wolf" else species
	var built_rig := RigBuilder.build_rig(rig_id, true)
	if not built_rig.is_empty():
		used_apk_mesh = true
		var rroot := built_rig["root"] as Node3D
		rroot.scale = Vector3(sc, sc, sc)
		_visual_root.add_child(rroot)
		_rig_anim = built_rig.get("anim_player", null) as AnimationPlayer
		_play_animal_anim("idle")
		return

	var mesh_name := str(def.get("mesh", ""))
	var mat_name := str(def.get("material", ""))
	var apk_mesh := AssetRegistry.get_mesh(mesh_name) if not mesh_name.is_empty() else null
	if apk_mesh != null:
		used_apk_mesh = true
		var mi := MeshInstance3D.new()
		mi.name = "ApkMesh"
		mi.mesh = apk_mesh
		mi.scale = Vector3(sc, sc, sc)
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		var mat := MaterialFactory.get_material(mat_name)
		if mat == null and not mat_name.is_empty():
			mat = MaterialFactory.make_character_material(mat_name)
		if mat != null:
			for si in range(apk_mesh.get_surface_count()):
				mi.set_surface_override_material(si, mat)
		_visual_root.add_child(mi)
		return

	used_apk_mesh = false
	_build_fallback_visual()


func _play_animal_anim(want: String) -> void:
	if _rig_anim == null:
		return
	var clip := want
	if not _rig_anim.has_animation(clip):
		if clip == "eat" and _rig_anim.has_animation("idle"):
			clip = "idle"
		elif clip == "attack" and _rig_anim.has_animation("run"):
			clip = "run"
		elif _rig_anim.has_animation("idle"):
			clip = "idle"
		else:
			return
	if _cur_anim != clip or not _rig_anim.is_playing():
		_cur_anim = clip
		_rig_anim.play(clip, 0.14)


func _build_fallback_visual() -> void:
	var coat := StandardMaterial3D.new()
	if species == "deer":
		coat.albedo_color = Color(0.56, 0.40, 0.24)
	elif species == "fox":
		coat.albedo_color = Color(0.84, 0.42, 0.14)
	elif species == "rabid_wolf":
		coat.albedo_color = Color(0.36, 0.34, 0.30)
	else:
		coat.albedo_color = Color(0.46, 0.48, 0.50)
	coat.roughness = 0.85

	var body := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = Vector3(0.42, 0.40, 0.95) if species != "fox" else Vector3(0.30, 0.28, 0.72)
	body.mesh = bm
	body.material_override = coat
	body.position = Vector3(0.0, 0.58 if species == "deer" else 0.44, 0.0)
	_visual_root.add_child(body)

	var head := MeshInstance3D.new()
	var hm := BoxMesh.new()
	hm.size = Vector3(0.24, 0.24, 0.34)
	head.mesh = hm
	head.material_override = coat
	head.position = Vector3(0.0, 0.92 if species == "deer" else 0.62, 0.52)
	_visual_root.add_child(head)

	for lx in [-0.14, 0.14]:
		for lz in [-0.32, 0.32]:
			var leg := MeshInstance3D.new()
			var lm := BoxMesh.new()
			lm.size = Vector3(0.09, 0.46 if species == "deer" else 0.34, 0.09)
			leg.mesh = lm
			leg.material_override = coat
			leg.position = Vector3(lx, lm.size.y * 0.5, lz)
			_visual_root.add_child(leg)


func is_passive() -> bool:
	return bool(def.get("passive", true))


func is_alive_enemy() -> bool:
	return ai_state != AiState.DEAD and health != null and health.is_alive()


func is_unaware() -> bool:
	return not _aggroed and ai_state == AiState.GRAZE


func get_hp_ratio() -> float:
	if health == null or health.max_hp <= 0:
		return 0.0
	return clampf(float(health.hp) / float(health.max_hp), 0.0, 1.0)


func alert_from_noise(_origin: Vector3) -> void:
	if not is_alive_enemy():
		return
	_aggroed = true
	if is_passive():
		_flee_timer = 5.0
		_set_state(AiState.FLEE)
	elif ai_state == AiState.GRAZE:
		_set_state(AiState.CHASE)


func take_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
	return receive_damage(raw_dmg, is_crit, attacker, armor_pen)


func receive_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
	if not is_alive_enemy():
		return 0
	_aggroed = true
	var dealt := health.apply_damage(raw_dmg, 0.0, is_crit, attacker, false, armor_pen)
	if is_alive_enemy():
		if is_passive():
			_flee_timer = 6.0
			_set_state(AiState.FLEE)
		elif ai_state == AiState.GRAZE:
			_set_state(AiState.CHASE)
	return dealt


func _set_state(next_state: AiState) -> void:
	if ai_state == next_state:
		return
	ai_state = next_state
	state_changed.emit(int(ai_state))


func _physics_process(delta: float) -> void:
	if ai_state == AiState.DEAD:
		return
	_attack_cd = maxf(0.0, _attack_cd - delta)

	var has_player := is_instance_valid(player_ref) and player_ref.state != PlayerController.State.DEAD
	var to_p := (player_ref.global_position - global_position) if has_player else Vector3.ZERO
	to_p.y = 0.0
	var dist := to_p.length() if has_player else 999.0

	if has_player:
		_check_player_detection(dist)

	match ai_state:
		AiState.GRAZE:
			_tick_graze(delta)
		AiState.FLEE:
			_tick_flee(delta, has_player, to_p)
		AiState.CHASE:
			if not has_player:
				_set_state(AiState.GRAZE)
				return
			_tick_chase(delta, to_p, dist)
		AiState.ATTACK:
			if not has_player:
				_set_state(AiState.GRAZE)
				return
			_tick_attack(delta, to_p, dist)

	_update_procedural_gait(delta)


func _check_player_detection(dist: float) -> void:
	var stinky := player_ref.status != null and player_ref.status.is_stinky()
	if is_passive():
		var spook_r := float(def.get("flee_standing", 6.5))
		if stinky:
			spook_r = float(def.get("flee_stinky", 8.5))
		elif player_ref.is_sneaking:
			spook_r = float(def.get("flee_sneaking", 1.8))
		if dist <= spook_r:
			_aggroed = true
			_flee_timer = 5.5
			_set_state(AiState.FLEE)
	else:
		if _aggroed or ai_state != AiState.GRAZE:
			return
		var aggro_r := float(def.get("aggro_range", 7.5))
		if stinky:
			aggro_r *= 1.40
		elif player_ref.is_sneaking:
			aggro_r *= 0.48
		if dist <= aggro_r:
			var space := get_world_3d().direct_space_state if get_world_3d() != null else null
			var los := CombatSystem.has_line_of_sight(space, global_position, player_ref.global_position)
			if bool(los["clear"]):
				_aggroed = true
				AudioHub.play_sfx("sounds_wolf_howl", -6.0, randf_range(0.95, 1.08))
				_set_state(AiState.CHASE)


func _tick_graze(delta: float) -> void:
	if _graze_wait > 0.0:
		_graze_wait -= delta
		velocity = Vector3.ZERO
		return
	var d := _graze_target - global_position
	d.y = 0.0
	if d.length() < 0.65:
		_graze_wait = _rng.randf_range(1.6, 3.8)
		_pick_graze_target()
		velocity = Vector3.ZERO
		return
	var dir := d.normalized()
	velocity = dir * float(def.get("walk_speed", 1.7))
	move_and_slide()
	global_position.y = 0.0
	rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 7.0 * delta))


func _tick_flee(delta: float, has_player: bool, to_p: Vector3) -> void:
	_flee_timer -= delta
	if not has_player or (_flee_timer <= 0.0 and to_p.length() > 13.0):
		_aggroed = false
		_set_state(AiState.GRAZE)
		return
	var away := (-to_p).normalized() if to_p.length_squared() > 0.01 else Vector3(1.0, 0.0, 0.0)
	var next_p := global_position + away * 3.0
	if absf(next_p.x) > ZONE_BORDER_LIMIT or absf(next_p.z) > ZONE_BORDER_LIMIT:
		var best_dir := away
		var best_d := -1.0
		for i in range(7):
			var ang := (float(i) - 3.0) * 0.45
			var cand := Vector3(away.x * cos(ang) - away.z * sin(ang), 0.0, away.x * sin(ang) + away.z * cos(ang)).normalized()
			var p := global_position + cand * 3.0
			if absf(p.x) <= ZONE_BORDER_LIMIT and absf(p.z) <= ZONE_BORDER_LIMIT:
				var sc := p.distance_to(player_ref.global_position)
				if sc > best_d:
					best_d = sc
					best_dir = cand
		away = best_dir

	velocity = away * float(def.get("run_speed", 5.6))
	move_and_slide()
	global_position.y = 0.0
	global_position.x = clampf(global_position.x, -ZONE_BORDER_LIMIT, ZONE_BORDER_LIMIT)
	global_position.z = clampf(global_position.z, -ZONE_BORDER_LIMIT, ZONE_BORDER_LIMIT)
	rotation.y = lerp_angle(rotation.y, atan2(away.x, away.z), minf(1.0, 14.0 * delta))


func _tick_chase(delta: float, to_p: Vector3, dist: float) -> void:
	var atk_r := float(def.get("attack_range", 1.45))
	if dist <= atk_r:
		velocity = Vector3.ZERO
		_set_state(AiState.ATTACK)
		_tick_attack(delta, to_p, dist)
		return

	_repath_t -= delta
	if _repath_t <= 0.0 and nav_grid != null:
		_repath_t = 0.35
		_path = nav_grid.find_path(global_position, player_ref.global_position)

	var wp := player_ref.global_position
	if not _path.is_empty():
		while _path.size() > 1 and Vector2(_path[0].x - global_position.x, _path[0].z - global_position.z).length() < 0.45:
			_path.remove_at(0)
		wp = _path[0]

	var dir := wp - global_position
	dir.y = 0.0
	if dir.length_squared() > 0.002:
		dir = dir.normalized()
		velocity = dir * float(def.get("run_speed", 3.95))
		move_and_slide()
		global_position.y = 0.0
		rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 12.0 * delta))


func _tick_attack(delta: float, to_p: Vector3, dist: float) -> void:
	var atk_r := float(def.get("attack_range", 1.45))
	if dist > atk_r + 0.35:
		_set_state(AiState.CHASE)
		return
	velocity = Vector3.ZERO
	if to_p.length_squared() > 0.001:
		rotation.y = lerp_angle(rotation.y, atan2(to_p.x, to_p.z), minf(1.0, 14.0 * delta))
	if _attack_cd > 0.0:
		return
	var wlos := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
	if not bool(wlos["clear"]):
		_set_state(AiState.CHASE)
		return
	_attack_cd = float(def.get("attack_cd", 1.0))
	var sfx := str(def.get("attack_sfx", ""))
	if not sfx.is_empty():
		AudioHub.play_sfx(sfx, -3.5, randf_range(0.92, 1.08))
	var dmg := int(def.get("damage", 7))
	player_ref.receive_enemy_hit(dmg, false, self)
	if vfx_pool != null:
		vfx_pool.spawn_blood(player_ref.global_position)
	var b_chance := float(def.get("bleed_chance", 0.0))
	if b_chance > 0.0 and _rng.randf() < b_chance:
		if effect_system != null:
			effect_system.apply_effect("bleed", 6.0, 1)
		bleed_inflicted.emit(player_ref, 1)


func _update_procedural_gait(delta: float) -> void:
	if _visual_root == null:
		return
	var spd := Vector2(velocity.x, velocity.z).length()
	if _rig_anim != null:
		if ai_state == AiState.ATTACK:
			_play_animal_anim("attack")
		elif spd >= 3.2:
			_play_animal_anim("run")
		elif spd > 0.25:
			_play_animal_anim("walk")
		else:
			_play_animal_anim("eat" if (ai_state == AiState.GRAZE and _rig_anim.has_animation("eat")) else "idle")
		return
	if spd > 0.25:
		var freq := 13.0 if spd >= 3.5 else 7.5
		_gait_phase += delta * freq
		_visual_root.position.y = absf(sin(_gait_phase)) * (0.11 if spd >= 3.5 else 0.04)
		_visual_root.rotation_degrees.x = sin(_gait_phase) * (5.5 if spd >= 3.5 else 2.2)
	else:
		_visual_root.position.y = lerpf(_visual_root.position.y, 0.0, minf(1.0, 10.0 * delta))
		_visual_root.rotation_degrees.x = lerpf(_visual_root.rotation_degrees.x, 0.0, minf(1.0, 10.0 * delta))


func _pick_graze_target() -> void:
	_graze_target = Vector3(
		clampf(global_position.x + _rng.randf_range(-5.5, 5.5), -19.0, 19.0),
		0.0,
		clampf(global_position.z + _rng.randf_range(-5.5, 5.5), -19.0, 14.0)
	)


func _on_died(_killer: Node) -> void:
	_set_state(AiState.DEAD)
	velocity = Vector3.ZERO
	if _col_shape != null:
		_col_shape.disabled = true
	WorldState.add_xp(int(def.get("xp", 25)))
	var dsfx := str(def.get("death_sfx", ""))
	if not dsfx.is_empty():
		AudioHub.play_sfx(dsfx, -3.5)

	if _visual_root != null:
		_visual_root.position.y = 0.08
		_visual_root.rotation_degrees.z = 84.0

	var meat_cnt := _rng.randi_range(int(def.get("meat_min", 1)), int(def.get("meat_max", 2)))
	var hide_cnt := _rng.randi_range(int(def.get("hide_min", 1)), int(def.get("hide_max", 1)))
	var hide_id := resolve_hide_item_id()
	_corpse_loot = [
		{"item_id": "raw_meat", "count": meat_cnt, "durability": 0},
		{"item_id": hide_id, "count": hide_cnt, "durability": 0},
	]

	_corpse_interact = InteractableComp.new()
	_corpse_interact.interact_id = "wildlife_corpse_" + animal_uid
	_corpse_interact.interact_kind = "corpse"
	_corpse_interact.display_name = display_name
	_corpse_interact.radius = 2.0
	_corpse_interact.ring_radius = 0.78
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
