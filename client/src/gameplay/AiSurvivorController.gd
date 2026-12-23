class_name AiSurvivorController
extends CharacterBody3D

signal healed(amount: int, remaining_charges: int)
signal state_changed(new_state: int)
signal corpse_spawned(corpse: LootContainer)

enum AiState { ROAM_LOOT, CHASE, ATTACK, HEAL, FLEE, DEAD }

const SURVIVOR_NAMES: Array[String] = [
	"Иван", "Сталкер", "Макс", "Виктор", "Рейдер",
	"Артём", "Волк", "Дмитрий", "Костя", "Седой", "Глеб", "Кирилл",
]

const WALK_SPEED: float = 2.15
const RUN_SPEED: float = 3.65
const FLEE_SPEED: float = 4.35
const AGGRO_RANGE_STANDING: float = 11.5
const AGGRO_RANGE_SNEAK: float = 4.5
const AGGRO_RANGE_STINKY: float = 15.5
const HEAL_HP_THRESHOLD: float = 0.45
const FLEE_HP_THRESHOLD: float = 0.25
const HEAL_CAST_DURATION: float = 0.75
const HEAL_COOLDOWN_SEC: float = 6.0
const ZONE_BORDER_LIMIT: float = 21.5

var bot_uid: String = ""
var danger_tier: int = 1
var enemy_name: String = "Выживший"
var display_name: String = "Выживший"
var ai_state: AiState = AiState.ROAM_LOOT

var health: HealthComp = null
var hp: int:
	get:
		return health.hp if health != null else 0
var max_hp: int:
	get:
		return health.max_hp if health != null else 100

var rig: Dictionary = {}
var anim_player: AnimationPlayer = null
var hand_mount: Node3D = null
var muzzle_marker: Marker3D = null
var nav_grid: NavGrid = null
var vfx_pool: VfxPool = null
var player_ref: PlayerController = null
var spawned_corpse: LootContainer = null

var weapon_id: String = "spear"
var weapon_def: Dictionary = {}
var heal_item_id: String = "bandage"
var heal_charges: int = 1
var heal_amount: int = 40
var armor_rating: float = 0.0

var _equipped: Dictionary = {}
var _gathered_loot: Array[Dictionary] = []
var _col_shape: CollisionShape3D = null
var _path: PackedVector3Array = PackedVector3Array()
var _repath_t: float = 0.0
var _attack_cd: float = 0.0
var _heal_cd: float = 0.0
var _state_timer: float = 0.0
var _roam_target: Vector3 = Vector3.ZERO
var _roam_wait: float = 0.0
var _cur_anim: String = ""
var _aggroed: bool = false
var _rng := RandomNumberGenerator.new()


func setup(
	p_danger: int,
	p_uid: String,
	p_player: PlayerController,
	p_nav: NavGrid,
	p_vfx: VfxPool,
	p_seed: int = 0
) -> void:
	danger_tier = clampi(p_danger, 1, 3)
	bot_uid = p_uid if not p_uid.is_empty() else ("ai_surv_%d" % get_instance_id())
	player_ref = p_player
	nav_grid = p_nav
	vfx_pool = p_vfx

	if p_seed != 0:
		_rng.seed = p_seed
	else:
		_rng.randomize()

	enemy_name = SURVIVOR_NAMES[_rng.randi() % SURVIVOR_NAMES.size()]
	display_name = enemy_name
	name = "AiSurvivor_" + bot_uid

	_build_loadout(danger_tier)

	health = HealthComp.new()
	health.max_hp = 75 if danger_tier == 1 else (95 if danger_tier == 2 else 115)
	health.hp = health.max_hp
	add_child(health)
	health.died.connect(_on_died)

	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	collision_layer = 8
	collision_mask = 1 | 2

	_col_shape = CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.34
	cap.height = 1.72
	_col_shape.shape = cap
	_col_shape.position = Vector3(0.0, 0.86, 0.0)
	add_child(_col_shape)

	rig = RigBuilder.build_rig("survivor", true)
	if not rig.is_empty():
		add_child(rig["root"] as Node3D)
		anim_player = rig["anim_player"] as AnimationPlayer
		hand_mount = rig["hand_mount"] as Node3D
		RigBuilder.apply_survivor_outfit(rig["parts"] as Dictionary, _equipped)
		var pref := str(weapon_def.get("prefab", ""))
		muzzle_marker = RigBuilder.attach_weapon(hand_mount, pref)

	add_to_group("enemies")
	_pick_next_roam_target()
	_play_anim("idle")


func _build_loadout(tier: int) -> void:
	_equipped.clear()
	_gathered_loot.clear()
	var w_pool: Array[String] = []
	var armor_prefix := "rag"
	if tier == 1:
		w_pool = ["spear", "hatchet", "crowbar"]
		armor_prefix = "rag"
		heal_item_id = "bandage"
		heal_charges = 1
		heal_amount = 40
	elif tier == 2:
		w_pool = ["crowbar", "baseball_bat", "machete", "glock"]
		armor_prefix = "thick"
		heal_item_id = "bandage"
		heal_charges = 2
		heal_amount = 40
	else:
		w_pool = ["glock", "ak47", "m16", "shotgun", "machete", "katana"]
		armor_prefix = "tactical"
		heal_item_id = "medkit"
		heal_charges = 2
		heal_amount = 100

	weapon_id = w_pool[_rng.randi() % w_pool.size()]
	weapon_def = ConfigDB.get_item(weapon_id)
	if weapon_def.is_empty():
		weapon_def = ConfigDB.get_fists_def()
		weapon_id = "fists"

	_equipped["weapon"] = {
		"item_id": weapon_id,
		"count": 1,
		"durability": int(weapon_def.get("durability", 60)),
	}
	if tier >= 2:
		_equipped["backpack"] = {"item_id": "basic_backpack", "count": 1, "durability": 0}

	var armor_map := {
		"rag": ["rag_cap", "rag_shirt", "rag_pants", "rag_boots"],
		"thick": ["thick_hat", "thick_jacket", "thick_pants", "thick_boots"],
		"tactical": ["tactical_hat", "tactical_jacket", "tactical_pants", "tactical_boots"],
	}
	var slots := ["head", "torso", "legs", "feet"]
	var set_ids: Array = armor_map.get(armor_prefix, armor_map["rag"]) as Array
	armor_rating = 0.0
	for i in range(4):
		var aid := str(set_ids[i])
		var adef := ConfigDB.get_item(aid)
		if not adef.is_empty():
			_equipped[slots[i]] = {
				"item_id": aid,
				"count": 1,
				"durability": int(adef.get("durability", 60)),
			}
			armor_rating += float(adef.get("armor", 0.0))

	var res_pool := ["wood_log", "stone", "iron_ore", "plant_fiber", "berries", "cloth", "rope"]
	var pick_cnt := 2 + tier
	for _i in range(pick_cnt):
		var rid: String = res_pool[_rng.randi() % res_pool.size()]
		if not ConfigDB.get_item(rid).is_empty():
			_gathered_loot.append({
				"item_id": rid,
				"count": _rng.randi_range(2, 5 + tier * 2),
				"durability": 0,
			})


func is_alive_enemy() -> bool:
	return ai_state != AiState.DEAD and health != null and health.is_alive()


func is_unaware() -> bool:
	return not _aggroed and ai_state == AiState.ROAM_LOOT


func get_hp_ratio() -> float:
	if health == null or health.max_hp <= 0:
		return 0.0
	return clampf(float(health.hp) / float(health.max_hp), 0.0, 1.0)


func alert_from_noise(_origin: Vector3) -> void:
	if not is_alive_enemy():
		return
	_aggroed = true
	if ai_state == AiState.ROAM_LOOT:
		_set_state(AiState.CHASE)


func take_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
	return receive_damage(raw_dmg, is_crit, attacker, armor_pen)


func receive_damage(raw_dmg: int, is_crit: bool = false, attacker: Node = null, armor_pen: float = 0.0) -> int:
	if not is_alive_enemy():
		return 0
	_aggroed = true
	var dealt := health.apply_damage(raw_dmg, armor_rating, is_crit, attacker, false, armor_pen)
	if is_alive_enemy():
		_evaluate_survival_transitions()
		if ai_state == AiState.ROAM_LOOT:
			_set_state(AiState.CHASE)
	return dealt


func _set_state(next_state: AiState) -> void:
	if ai_state == next_state:
		return
	ai_state = next_state
	state_changed.emit(int(ai_state))


func _evaluate_survival_transitions() -> bool:
	var ratio := get_hp_ratio()
	if ratio < HEAL_HP_THRESHOLD and heal_charges > 0 and _heal_cd <= 0.0 and ai_state != AiState.HEAL:
		_set_state(AiState.HEAL)
		_state_timer = HEAL_CAST_DURATION
		velocity = Vector3.ZERO
		return true
	if ratio < FLEE_HP_THRESHOLD and heal_charges <= 0 and ai_state != AiState.FLEE:
		_set_state(AiState.FLEE)
		return true
	return false


func _physics_process(delta: float) -> void:
	if ai_state == AiState.DEAD:
		return
	_attack_cd = maxf(0.0, _attack_cd - delta)
	_heal_cd = maxf(0.0, _heal_cd - delta)

	var has_player := is_instance_valid(player_ref) and player_ref.state != PlayerController.State.DEAD
	var to_p := (player_ref.global_position - global_position) if has_player else Vector3.ZERO
	to_p.y = 0.0
	var dist := to_p.length() if has_player else 999.0

	if has_player and not _aggroed and ai_state == AiState.ROAM_LOOT:
		var detect_r := AGGRO_RANGE_STANDING
		if player_ref.status != null and player_ref.status.is_stinky():
			detect_r = AGGRO_RANGE_STINKY
		elif player_ref.is_sneaking:
			detect_r = AGGRO_RANGE_SNEAK
		if dist <= detect_r:
			var space := get_world_3d().direct_space_state if get_world_3d() != null else null
			var los := CombatSystem.has_line_of_sight(space, global_position, player_ref.global_position)
			if bool(los["clear"]):
				_aggroed = true
				_set_state(AiState.CHASE)

	match ai_state:
		AiState.ROAM_LOOT:
			_tick_roam(delta)
		AiState.HEAL:
			_tick_heal(delta)
		AiState.FLEE:
			_tick_flee(delta, has_player, to_p)
		AiState.CHASE:
			if not has_player:
				_set_state(AiState.ROAM_LOOT)
				return
			if _evaluate_survival_transitions():
				return
			_tick_chase(delta, to_p, dist)
		AiState.ATTACK:
			if not has_player:
				_set_state(AiState.ROAM_LOOT)
				return
			if _evaluate_survival_transitions():
				return
			_tick_attack(delta, to_p, dist)


func _tick_roam(delta: float) -> void:
	if _roam_wait > 0.0:
		_roam_wait -= delta
		velocity = Vector3.ZERO
		_play_anim("loot" if _roam_wait > 0.8 else "idle")
		return
	var d := _roam_target - global_position
	d.y = 0.0
	if d.length() < 0.75:
		_roam_wait = _rng.randf_range(1.2, 2.6)
		_pick_next_roam_target()
		velocity = Vector3.ZERO
		_play_anim("loot")
		return
	var dir := d.normalized()
	velocity = dir * WALK_SPEED
	move_and_slide()
	global_position.y = 0.0
	rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 10.0 * delta))
	_play_anim(_get_locomotion_anim(false))


func _tick_chase(delta: float, to_p: Vector3, dist: float) -> void:
	var wrange := float(weapon_def.get("range", 1.75))
	var is_firearm := bool(weapon_def.get("is_firearm", weapon_def.get("ranged", false)))
	var engage_dist := (wrange * 0.92) if is_firearm else (wrange + 0.15)
	if dist <= engage_dist:
		var space := get_world_3d().direct_space_state if get_world_3d() != null else null
		var los := CombatSystem.has_line_of_sight(space, global_position, player_ref.global_position)
		if bool(los["clear"]):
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
		var spd := RUN_SPEED + (0.4 if danger_tier >= 3 else 0.0)
		velocity = dir * spd
		move_and_slide()
		global_position.y = 0.0
		rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 12.0 * delta))
		_play_anim(_get_locomotion_anim(true))
	else:
		_play_anim(_get_idle_anim())


func _tick_attack(delta: float, to_p: Vector3, dist: float) -> void:
	var wrange := float(weapon_def.get("range", 1.75))
	var is_firearm := bool(weapon_def.get("is_firearm", weapon_def.get("ranged", false)))
	var space := get_world_3d().direct_space_state if get_world_3d() != null else null
	var los := CombatSystem.has_line_of_sight(space, global_position, player_ref.global_position)
	if dist > wrange + 0.55 or not bool(los["clear"]):
		_set_state(AiState.CHASE)
		return

	velocity = Vector3.ZERO
	if to_p.length_squared() > 0.001:
		rotation.y = lerp_angle(rotation.y, atan2(to_p.x, to_p.z), minf(1.0, 14.0 * delta))

	if _attack_cd > 0.0:
		_play_anim(_get_idle_anim())
		return

	var atk_spd := EquipmentComp.get_weapon_attack_speed(weapon_def)
	# Slightly tempered bot fire cadence so red-zone automatic rifles feel fair like LDoE AI survivors
	var rate_scale := 0.55 if is_firearm else 0.85
	_attack_cd = 1.0 / maxf(0.45, atk_spd * rate_scale)

	var dmg := maxi(4, int(round(float(weapon_def.get("damage", 8)) * (0.72 if is_firearm else 0.90))))
	var sfx_name := str(weapon_def.get("sfx", ""))
	if sfx_name.is_empty():
		sfx_name = "sounds_weapons_ak47" if is_firearm else "sounds_hit_01"
	AudioHub.play_sfx(sfx_name, -3.0, randf_range(0.94, 1.06))

	if is_firearm:
		var muzzle := muzzle_marker.global_position if is_instance_valid(muzzle_marker) else (global_position + Vector3(0.0, 1.24, 0.0) + Vector3(sin(rotation.y), 0.0, cos(rotation.y)) * 0.6)
		if vfx_pool != null:
			vfx_pool.spawn_gunshot(muzzle, player_ref.global_position + Vector3(0.0, 1.0, 0.0), true)
	elif vfx_pool != null:
		vfx_pool.spawn_blood(player_ref.global_position)

	player_ref.receive_enemy_hit(dmg, false, self)
	_play_attack_anim()


func _tick_heal(delta: float) -> void:
	velocity = Vector3.ZERO
	_play_anim("idle")
	_state_timer -= delta
	if _state_timer > 0.0:
		return
	if heal_charges > 0 and is_alive_enemy():
		heal_charges -= 1
		_heal_cd = HEAL_COOLDOWN_SEC
		var gained := health.heal(heal_amount)
		var sfx := "sounds_other_medicine" if heal_item_id == "medkit" else "sync_sounds_bandage"
		AudioHub.play_sfx(sfx, -3.0)
		if gained > 0:
			EventBus.damage_dealt.emit(self, -gained, false, global_position)
		if vfx_pool != null:
			vfx_pool.spawn_aoe_ring(global_position, 0.95, 0.45, Color(0.28, 0.92, 0.46, 0.45))
		healed.emit(gained, heal_charges)
	_set_state(AiState.CHASE)


func _tick_flee(delta: float, has_player: bool, to_p: Vector3) -> void:
	if not has_player:
		_set_state(AiState.ROAM_LOOT)
		return
	var away := (-to_p).normalized() if to_p.length_squared() > 0.01 else Vector3(1.0, 0.0, 0.0)
	var candidate := global_position + away * 3.0
	if absf(candidate.x) > ZONE_BORDER_LIMIT or absf(candidate.z) > ZONE_BORDER_LIMIT:
		# Sample alternate escape directions inside border inset (AvatarFleeTask)
		var best_dir := away
		var best_score := -9999.0
		for i in range(7):
			var ang := (float(i) - 3.0) * 0.42
			var d := Vector3(away.x * cos(ang) - away.z * sin(ang), 0.0, away.x * sin(ang) + away.z * cos(ang)).normalized()
			var p := global_position + d * 3.0
			if absf(p.x) <= ZONE_BORDER_LIMIT and absf(p.z) <= ZONE_BORDER_LIMIT:
				var sc := p.distance_to(player_ref.global_position)
				if sc > best_score:
					best_score = sc
					best_dir = d
		away = best_dir

	velocity = away * FLEE_SPEED
	move_and_slide()
	global_position.y = 0.0
	global_position.x = clampf(global_position.x, -ZONE_BORDER_LIMIT, ZONE_BORDER_LIMIT)
	global_position.z = clampf(global_position.z, -ZONE_BORDER_LIMIT, ZONE_BORDER_LIMIT)
	rotation.y = lerp_angle(rotation.y, atan2(away.x, away.z), minf(1.0, 14.0 * delta))
	_play_anim(_get_locomotion_anim(true))


func _pick_next_roam_target() -> void:
	_roam_target = Vector3(
		clampf(global_position.x + _rng.randf_range(-7.5, 7.5), -18.5, 18.5),
		0.0,
		clampf(global_position.z + _rng.randf_range(-7.5, 7.5), -18.5, 14.0)
	)


func _get_idle_anim() -> String:
	var style := str(weapon_def.get("weapon_anim", "1h"))
	if style == "rifle":
		return "rifle_idle"
	if style == "pistol":
		return "pistol_idle"
	return "idle"


func _get_locomotion_anim(is_run: bool) -> String:
	var style := str(weapon_def.get("weapon_anim", "1h"))
	if style == "rifle":
		return "rifle_run" if is_run else "rifle_walk"
	if style == "pistol":
		return "pistol_run" if is_run else "pistol_walk"
	return "run" if is_run else "walk"


func _play_attack_anim() -> void:
	var style := str(weapon_def.get("weapon_anim", "1h"))
	if style == "rifle":
		_play_anim("rifle_shoot", true)
	elif style == "pistol":
		_play_anim("pistol_shoot", true)
	else:
		_play_anim("attack_1h", true)


func _play_anim(want: String, restart: bool = false) -> void:
	if anim_player == null:
		return
	var chosen := want
	if not anim_player.has_animation(chosen):
		if chosen.ends_with("_run") and anim_player.has_animation("run"):
			chosen = "run"
		elif chosen.ends_with("_walk") and anim_player.has_animation("walk"):
			chosen = "walk"
		elif anim_player.has_animation("idle"):
			chosen = "idle"
		else:
			return
	if not restart and chosen == _cur_anim:
		return
	_cur_anim = chosen
	if restart:
		anim_player.stop()
	anim_player.play(chosen, 0.08)


func _build_corpse_loot() -> Array[Dictionary]:
	var drops: Array[Dictionary] = []
	if weapon_id != "fists" and not weapon_def.is_empty():
		var max_dur := maxi(1, int(weapon_def.get("durability", 50)))
		var frac := _rng.randf_range(0.18, 0.62)
		drops.append({
			"item_id": weapon_id,
			"count": 1,
			"durability": maxi(3, int(round(float(max_dur) * frac))),
		})

	var armor_slots := ["head", "torso", "legs", "feet"]
	var dropped_armor := 0
	for s in armor_slots:
		if dropped_armor >= 2:
			break
		var piece := _equipped.get(s, {}) as Dictionary
		if InventoryComp.is_slot_empty(piece):
			continue
		if _rng.randf() < 0.65 or dropped_armor == 0:
			var aid := str(piece["item_id"])
			var max_d := maxi(1, int(ConfigDB.get_item(aid).get("durability", 50)))
			drops.append({
				"item_id": aid,
				"count": 1,
				"durability": maxi(4, int(round(float(max_d) * _rng.randf_range(0.20, 0.65)))),
			})
			dropped_armor += 1

	if heal_charges > 0 and not ConfigDB.get_item(heal_item_id).is_empty():
		drops.append({
			"item_id": heal_item_id,
			"count": heal_charges,
			"durability": 0,
		})

	for g in _gathered_loot:
		drops.append(g.duplicate(true))

	return drops


func _on_died(_killer: Node) -> void:
	_set_state(AiState.DEAD)
	velocity = Vector3.ZERO
	if _col_shape != null:
		_col_shape.disabled = true
	WorldState.add_xp(60 + danger_tier * 35)
	AudioHub.play_sfx("sounds_zombie_death", -4.0, 1.05)

	var corpse_items := _build_corpse_loot()
	var container := LootContainer.new()
	container.container_id = "ai_corpse_" + bot_uid
	container.display_name = "Выживший: %s" % enemy_name
	container.loot_table = ""
	container.persist_floor = -1
	container.search_time = 0.65
	container.searched = false
	container.items = corpse_items

	var ic := InteractableComp.new()
	ic.interact_id = container.container_id
	ic.interact_kind = "corpse"
	ic.display_name = container.display_name
	ic.radius = 2.2
	ic.ring_radius = 0.9
	ic.add_to_group("interactables")
	container.add_child(ic)
	ic.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			(actor as PlayerController).start_search(container, 0.45)
	)
	container.position = Vector3(global_position.x, 0.0, global_position.z)

	var parent_node := get_parent()
	if parent_node != null:
		parent_node.add_child(container)
	else:
		add_child(container)
	spawned_corpse = container
	corpse_spawned.emit(container)

	if anim_player != null and anim_player.has_animation("death"):
		anim_player.play("death")
	else:
		rotation_degrees.x = -84.0
