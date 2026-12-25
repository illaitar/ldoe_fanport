class_name EnemyController
extends CharacterBody3D
## Faithful LDOE enemy & boss controller: NavGrid pursuit through open doors,
## stealth-aware aggro, Floater/Spitter/Abomination/Blind One specials, Turret & direct corpse loot!

enum AiState { IDLE, CHASE, ATTACK, WINDUP, JUMP, CHARGE, STUNNED, FEEDING, DEAD }

var enemy_id: String = "roaming_zombie"
var enemy_uid: String = ""
var display_name: String = "Зомби"
var floor_idx: int = -1
var persist_zone: String = ""
var def: Dictionary = {}

var ai_state: AiState = AiState.IDLE
var health: HealthComp = null
var rig: Dictionary = {}
var anim_player: AnimationPlayer = null
var nav_grid: NavGrid = null
var vfx_pool: VfxPool = null
var player_ref: PlayerController = null

var _path: PackedVector3Array = PackedVector3Array()
var _repath_t: float = 0.0
var _attack_cd: float = 0.0
var _attack_windup_t: float = 0.0
var _attack_hit_pending: bool = false
var _spawn_origin: Vector3 = Vector3.ZERO
var _spawn_origin_set: bool = false
var _pack_alerted: bool = false
var _special_cd: float = 4.5
var _state_timer: float = 0.0
var _charge_dir: Vector3 = Vector3.ZERO
var _charge_speed: float = 6.0
var _special_target_pos: Vector3 = Vector3.ZERO
var _special_dir: Vector3 = Vector3.FORWARD
var _jump_start: Vector3 = Vector3.ZERO
var _jump_target: Vector3 = Vector3.ZERO
var _jump_elapsed: float = 0.0
var _jump_duration: float = 0.55
var _jump_height: float = 1.45
var _turret_base_yaw: float = 0.0
var _turret_yaw_init: bool = false
var _turret_grenade_cd: float = 4.5
var _turret_grenade_timer: float = 0.0
var _turret_grenade_pos: Vector3 = Vector3.ZERO
var _boss_corpse_pos: Vector3 = Vector3.ZERO
var _cur_anim: String = ""
var _col_shape: CollisionShape3D = null
var _corpse_loot: Array[Dictionary] = []
var _corpse_interact: InteractableComp = null
var _aggroed: bool = false
var _hard_mode: bool = false
var _boss_hit_counter: int = 0
var _boss_feeds_used: int = 0
var _sfx_groan_cd: float = 2.5
var _sfx_hurt_cd: float = 0.0
static var _last_global_groan_ms: int = 0
var _boss_feed_accum: float = 0.0
var _exploder_detonating: bool = false
var _exploder_timer: float = 0.0
var _exploder_triggered: bool = false


func setup(p_enemy_id: String, p_uid: String, p_floor: int, p_player: PlayerController, p_nav: NavGrid, p_vfx: VfxPool, hard_mode: bool = false) -> void:
	enemy_id = p_enemy_id
	enemy_uid = p_uid
	floor_idx = p_floor
	player_ref = p_player
	nav_grid = p_nav
	vfx_pool = p_vfx
	_hard_mode = hard_mode
	def = ConfigDB.get_enemy(enemy_id)
	if def.is_empty():
		def = {"name": "Зомби", "hp": 40, "damage": 6, "speed": 2.4, "aggro_range": 8.0, "attack_range": 1.45, "attack_speed": 1.0, "xp": 20, "rig": "roaming_zombie", "loot_table": "zombie_common"}
	display_name = str(def.get("name", enemy_id))

	var base_hp := float(def.get("max_hp", def.get("hp", 40)))
	health = HealthComp.new()
	health.max_hp = int(round(base_hp))
	health.hp = health.max_hp
	add_child(health)
	health.died.connect(_on_died)

	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_ON
	collision_layer = 8      # Layer 4 = Enemy
	collision_mask = 1 | 2   # World + Closed Doors (passes cleanly through open doorways!)

	_col_shape = CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.34 if not bool(def.get("is_turret", false)) else 0.55
	cap.height = 1.70
	_col_shape.shape = cap
	_col_shape.position = Vector3(0.0, 0.85, 0.0)
	add_child(_col_shape)

	if bool(def.get("is_turret", false)):
		var tnode := RigBuilder.build_prefab("bunker_turret", true)
		if bool(def.get("is_heavy_turret", false)):
			tnode.scale = Vector3(1.22, 1.22, 1.22)
		add_child(tnode)
	else:
		rig = RigBuilder.build_rig(str(def.get("rig", "roaming_zombie")), true)
		if not rig.is_empty():
			var rroot := rig["root"] as Node3D
			add_child(rroot)
			anim_player = rig["anim_player"] as AnimationPlayer
			var sm := float(def.get("scale_mult", 1.0))
			if enemy_id == "frenzied_giant":
				sm = 1.24
			elif enemy_id == "blind_one":
				sm = 1.18
			if absf(sm - 1.0) > 0.01:
				rroot.scale = Vector3(sm, sm, sm)
			var tex_ov := str(def.get("tex_override", ""))
			if not tex_ov.is_empty():
				var ov_mat := MaterialFactory.make_character_material(tex_ov, Color.WHITE)
				var parts_d: Dictionary = rig.get("parts", {}) as Dictionary
				for pk in parts_d.keys():
					if parts_d[pk] is MeshInstance3D:
						var pmi := parts_d[pk] as MeshInstance3D
						if pmi.mesh != null:
							for si in range(pmi.mesh.get_surface_count()):
								pmi.set_surface_override_material(si, ov_mat)

	add_to_group("enemies")


func is_alive_enemy() -> bool:
	return ai_state != AiState.DEAD and health != null and health.is_alive()


func is_unaware() -> bool:
	if bool(def.get("boss", false)) or bool(def.get("is_turret", false)):
		return false
	return not _aggroed and ai_state == AiState.IDLE


func alert_from_noise(_origin: Vector3) -> void:
	if is_alive_enemy() and not bool(def.get("is_turret", false)):
		_aggroed = true
		if ai_state == AiState.IDLE:
			ai_state = AiState.CHASE


func interrupt_boss_feeding() -> bool:
	if enemy_id == "blind_one" and ai_state == AiState.FEEDING:
		ai_state = AiState.STUNNED
		_state_timer = 4.0
		EventBus.toast_requested.emit("Сирена сбила кормление Слепого! Он оглушён!")
		return true
	return false


func get_effective_armor() -> float:
	var armor := float(def.get("armor", 0.0))
	if enemy_id == "blind_one":
		return 0.0 if ai_state == AiState.STUNNED else 300.0
	if _hard_mode and floor_idx >= 2 and floor_idx <= 4:
		if enemy_id in ["floater_bloater", "toxic_abomination", "bunker_exploder", "frozen_bloater"]:
			return maxf(armor, 20.0)
		elif enemy_id == "frenzied_giant":
			return maxf(armor, 10.0)
		elif not bool(def.get("is_turret", false)) and enemy_id != "bunker_parasite":
			return maxf(armor, 15.0)
	return armor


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
	var was_aggroed := _aggroed
	_aggroed = true
	var armor := get_effective_armor()
	var dealt := health.apply_damage(raw_dmg, armor, is_crit, attacker, false, armor_pen, damage_modifier, crit_multiplier, false)
	if ai_state == AiState.IDLE:
		ai_state = AiState.CHASE
	if not bool(def.get("is_turret", false)):
		if not was_aggroed and health.is_alive():
			_play_zombie_sfx("aggro")
		elif health.is_alive() and _sfx_hurt_cd <= 0.0:
			_sfx_hurt_cd = 0.32
			_play_zombie_sfx("hurt")
	return dealt


static func calc_jump_height(start_pos: Vector3, finish_pos: Vector3, height_mod: float = 0.55) -> float:
	# Exact JumpAttackFeasibilityHelper::CalcHeight (RVA 0x4567F40): distance(start, finish) * heightMod.
	return clampf(start_pos.distance_to(finish_pos) * height_mod, 0.65, 2.2)


static func calc_jump_duration(height: float, duration_mod: float = 1.0) -> float:
	# Exact JumpWeaponAttackLocationAction::CalcJumpDuration (RVA 0x4568FBC): 2 * sqrt(2 * h / 9.81) * mod.
	return maxf(0.18, 2.0 * sqrt(2.0 * maxf(0.05, height) / 9.81) * duration_mod)


static func calc_jump_position(start_pos: Vector3, finish_pos: Vector3, height: float, t: float) -> Vector3:
	# Exact JumpWeaponAttackLocationAction::GetNextFramePosition (RVA 0x456965C):
	# pos = lerp(start, finish, t) + UP * height * 4 * (t - t^2)
	var tc := clampf(t, 0.0, 1.0)
	var p := start_pos.lerp(finish_pos, tc)
	p.y += height * 4.0 * (tc - tc * tc)
	return p


static func calc_movement_time(accel: float, max_speed: float, distance: float) -> float:
	# Exact AttackHelper::CalcMovementTime (RVA 0x451A444).
	if accel <= 0.0 or max_speed <= 0.0 or distance <= 0.0:
		return 0.0
	var t_accel := max_speed / accel
	var d_accel := 0.5 * accel * t_accel * t_accel
	if d_accel < distance:
		return t_accel + (distance - d_accel) / max_speed
	return sqrt(2.0 * distance / accel)


static func is_charge_target_ahead(source_pos: Vector3, charge_dir: Vector3, target_pos: Vector3) -> bool:
	# Exact ChargeWeaponAttackLocationAction::CheckTargetAhead (RVA 0x4539894): angle <= 90.0 deg.
	return CombatSystem.is_in_cone_deg(source_pos, charge_dir, target_pos, 9999.0, 90.0)


static func check_charge_circles_intersection(
	source_pos: Vector3,
	charge_dir: Vector3,
	charge_radius: float,
	target_pos: Vector3,
	target_radius: float
) -> bool:
	# Exact ChargeWeaponAttackLocationAction::CheckCirclesIntersection (RVA 0x4539CE4):
	# 1. distSq(target, source) <= (chargeRadius + targetRadius)^2
	# 2. swept circle centered at source - 0.75 * (2 * chargeRadius) * dir, radius (2*chargeRadius + targetRadius).
	var dx := target_pos.x - source_pos.x
	var dz := target_pos.z - source_pos.z
	var r1 := charge_radius + target_radius
	if dx * dx + dz * dz > r1 * r1:
		return false
	var d2 := charge_radius * 2.0
	var dir_n := Vector3(charge_dir.x, 0.0, charge_dir.z)
	if dir_n.length_squared() > 1e-10:
		dir_n = dir_n.normalized()
	var cx := source_pos.x + dir_n.x * d2 * (-0.75)
	var cz := source_pos.z + dir_n.z * d2 * (-0.75)
	var sdx := target_pos.x - cx
	var sdz := target_pos.z - cz
	var r2 := d2 + target_radius
	return (sdx * sdx + sdz * sdz) <= (r2 * r2)


func _physics_process(delta: float) -> void:
	if ai_state == AiState.DEAD or not is_instance_valid(player_ref) or player_ref.state == PlayerController.State.DEAD:
		return
	DebugProfiler.begin_scope("enemies_phys")
	_tick_ai(delta)
	DebugProfiler.end_scope("enemies_phys")


func _tick_ai(delta: float) -> void:
	_attack_cd = maxf(0.0, _attack_cd - delta)
	_special_cd = maxf(0.0, _special_cd - delta)
	_sfx_hurt_cd = maxf(0.0, _sfx_hurt_cd - delta)
	_sfx_groan_cd -= delta

	var to_p := player_ref.global_position - global_position
	to_p.y = 0.0
	var dist := to_p.length()

	if _sfx_groan_cd <= 0.0 and not bool(def.get("is_turret", false)):
		_sfx_groan_cd = randf_range(3.2, 7.0)
		if dist <= 13.5:
			var now_ms := Time.get_ticks_msec()
			if now_ms - _last_global_groan_ms >= 650:
				_last_global_groan_ms = now_ms
				_play_zombie_sfx("groan")

	if bool(def.get("exploder", false)) and _hard_mode and not _exploder_detonating and not _exploder_triggered and health.hp <= 50:
		_exploder_detonating = true
		_exploder_timer = 1.8
		velocity = Vector3.ZERO
		ai_state = AiState.WINDUP
		_state_timer = 1.85
		if vfx_pool != null:
			vfx_pool.spawn_aoe_ring(global_position, 3.6, 1.8, Color(0.96, 0.16, 0.10, 0.62))
		AudioHub.play_sfx("sounds_zombie_blind_tank_aggression", -4.0)
		EventBus.toast_requested.emit("Взрывник детонирует! Добейте или отойдите!")
		return
	if _exploder_detonating:
		velocity = Vector3.ZERO
		_exploder_timer -= delta
		_play_anim("idle")
		if _exploder_timer <= 0.0:
			_exploder_detonating = false
			_exploder_triggered = true
			_detonate_exploder()
		return
	if bool(def.get("is_turret", false)):
		_tick_turret(delta, to_p, dist)
		return

	# ConeDetectorRequirement (RVA 0x4752C60): 130 deg frontal vision cone (65 deg half-angle) vs rear proximity.
	var aggro_r := float(def.get("aggro_radius", def.get("aggro_range", 8.5)))
	var sneak_mult := float(def.get("sneak_aggro_mult", 0.45))
	var efwd := Vector3(sin(rotation.y), 0.0, cos(rotation.y))
	var in_front_cone := dist > 0.05 and CombatSystem.is_in_cone_deg(global_position, efwd, player_ref.global_position, 9999.0, 65.0)
	if player_ref.status != null and player_ref.status.is_stinky():
		aggro_r *= 1.55
	elif not _aggroed:
		if player_ref.is_sneaking:
			aggro_r *= (sneak_mult if in_front_cone else (sneak_mult * 0.55))
		elif not in_front_cone:
			aggro_r *= 0.62
	if not _aggroed and dist <= aggro_r:
		var los := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
		if bool(los["clear"]):
			_aggroed = true
			ai_state = AiState.CHASE
			_play_zombie_sfx("aggro")

	# Blind One authentic LDOE 70% / 40% HP corpse-feeding triggers (walks to arena corpse, interruptible via AlarmBox!)
	if enemy_id == "blind_one" and ai_state in [AiState.CHASE, AiState.ATTACK]:
		var hp_frac := float(health.hp) / float(maxi(1, health.max_hp))
		if (_boss_feeds_used == 0 and hp_frac <= 0.70) or (_boss_feeds_used == 1 and hp_frac <= 0.40):
			_boss_feeds_used += 1
			ai_state = AiState.FEEDING
			_state_timer = 10.0
			_boss_feed_accum = 0.0
			_boss_corpse_pos = Vector3(-28.6, 0.0, 51.0)
			EventBus.toast_requested.emit("Слепой бежит кормиться (+HP)! Нажмите кнопку тревоги на стене!")

	match ai_state:
		AiState.IDLE:
			velocity = Vector3.ZERO
			_play_anim("idle")
		AiState.FEEDING:
			_state_timer -= delta
			var to_c := _boss_corpse_pos - global_position
			to_c.y = 0.0
			if to_c.length() > 1.2:
				var cdir := to_c.normalized()
				velocity = cdir * 4.2
				move_and_slide()
				global_position.y = 0.0
				rotation.y = lerp_angle(rotation.y, atan2(cdir.x, cdir.z), minf(1.0, 10.0 * delta))
				_play_anim("run")
			else:
				velocity = Vector3.ZERO
				_boss_feed_accum += delta
				_play_anim("idle")
				if _boss_feed_accum >= 0.75:
					_boss_feed_accum = 0.0
					health.heal(15)
					EventBus.damage_dealt.emit(self, -15, false, global_position)
			if _state_timer <= 0.0:
				ai_state = AiState.CHASE
		AiState.STUNNED:
			velocity = Vector3.ZERO
			_state_timer -= delta
			_play_anim("stun")
			if _state_timer <= 0.0:
				ai_state = AiState.CHASE
		AiState.WINDUP:
			velocity = Vector3.ZERO
			_state_timer -= delta
			if _state_timer <= 0.0:
				_finish_special()
		AiState.JUMP:
			_tick_jump_slam(delta)
		AiState.CHARGE:
			_tick_blind_one_charge(delta)
		AiState.CHASE:
			_tick_chase(delta, to_p, dist)
		AiState.ATTACK:
			_state_timer -= delta
			if _attack_hit_pending:
				_attack_windup_t -= delta
				if _attack_windup_t <= 0.0:
					_attack_hit_pending = false
					var atk_r2 := float(def.get("attack_range", 1.5)) + 0.45
					if is_instance_valid(player_ref) and dist <= atk_r2:
						var hit_los := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
						if bool(hit_los["clear"]):
							var hit_dmg := float(def.get("damage", 6))
							if bool(def.get("enrage_frozen", false)):
								if health.hp < 80:
									hit_dmg *= 1.40
								elif health.hp < 150:
									hit_dmg *= 1.20
							player_ref.receive_enemy_hit(int(round(hit_dmg)), false, self)
							if enemy_id == "blind_one":
								_boss_hit_counter += 1
			if _state_timer <= 0.0:
				_attack_hit_pending = false
				ai_state = AiState.CHASE


func _tick_chase(delta: float, to_p: Vector3, dist: float) -> void:
	var atk_r := float(def.get("attack_range", 1.5))
	# Trigger boss/heavy special abilities (Blind One charges strictly after 5 melee strikes!)
	if enemy_id == "blind_one" and _boss_hit_counter >= 5 and dist < 12.0:
		_boss_hit_counter = 0
		_charge_dir = to_p.normalized() if to_p.length_squared() > 0.01 else Vector3.FORWARD
		rotation.y = atan2(_charge_dir.x, _charge_dir.z)
		ai_state = AiState.WINDUP
		_state_timer = 1.05
		_special_cd = 6.5
		AudioHub.play_sfx("sounds_zombie_blind_tank_aggression", -2.0)
		if vfx_pool != null:
			vfx_pool.spawn_line_telegraph(global_position, _charge_dir, 11.5, 1.9, 1.05, Color(0.95, 0.14, 0.10, 0.45))
		return
	elif _special_cd <= 0.0:
		var has_aoe_jump := int(def.get("aoe_damage", 0)) > 0
		var has_spit := bool(def.get("ranged_spit", false)) or enemy_id in ["toxic_spitter", "toxic_spewer", "ravager"]
		if has_aoe_jump and dist <= float(def.get("aoe_radius", 3.2)) + 1.8:
			var aoe_r := float(def.get("aoe_radius", 3.2))
			var wind := float(def.get("aoe_telegraph", 0.95))
			var jump_vec := player_ref.global_position - global_position
			jump_vec.y = 0.0
			var jlen := minf(jump_vec.length(), 3.0)
			_special_target_pos = global_position + (jump_vec.normalized() * jlen if jump_vec.length_squared() > 0.04 else Vector3.ZERO)
			var jlos := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, _special_target_pos)
			if not bool(jlos["clear"]):
				_special_target_pos = global_position
			ai_state = AiState.WINDUP
			_state_timer = wind
			_special_cd = float(def.get("aoe_cooldown", 5.0))
			if vfx_pool != null:
				vfx_pool.spawn_aoe_ring(_special_target_pos, aoe_r, wind + _jump_duration, Color(0.86, 0.25, 0.12, 0.42))
			return
		elif has_spit and dist <= float(def.get("spit_range", 7.5)):
			var wind_s := float(def.get("spit_windup", 0.65))
			_special_dir = to_p.normalized() if to_p.length_squared() > 0.01 else Vector3.FORWARD
			_special_target_pos = global_position + _special_dir * minf(dist, float(def.get("spit_range", 7.5)) * 0.65)
			rotation.y = atan2(_special_dir.x, _special_dir.z)
			ai_state = AiState.WINDUP
			_state_timer = wind_s
			_special_cd = float(def.get("spit_cooldown", 3.4))
			if vfx_pool != null:
				vfx_pool.spawn_cone_telegraph(global_position, _special_dir, float(def.get("spit_range", 7.5)), 28.0, wind_s, Color(0.24, 0.82, 0.22, 0.45))
			return

	if not _spawn_origin_set:
		_spawn_origin = global_position
		_spawn_origin_set = true
	if not _pack_alerted:
		_pack_alerted = true
		_alert_nearby_pack()
	if floor_idx < 0 and dist > 24.0 and global_position.distance_to(_spawn_origin) > 18.0:
		ai_state = AiState.IDLE
		_pack_alerted = false
		return

	if dist <= atk_r:
		var melee_los := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
		if bool(melee_los["clear"]):
			velocity = Vector3.ZERO
			if to_p.length_squared() > 0.001:
				rotation.y = lerp_angle(rotation.y, atan2(to_p.x, to_p.z), minf(1.0, 14.0 * delta))
			if _attack_cd <= 0.0:
				var cd_val := float(def.get("attack_cooldown", 0.0))
				_attack_cd = cd_val if cd_val > 0.05 else (1.0 / maxf(0.4, float(def.get("attack_speed", 1.0))))
				if bool(def.get("enrage_frozen", false)):
					if health.hp < 80:
						_attack_cd *= 0.68
					elif health.hp < 150:
						_attack_cd *= 0.82
				var def_wind := 0.58 if enemy_id in ["frenzied_giant", "savage_giant", "ravager", "blind_one"] else (0.44 if float(def.get("attack_speed", 1.0)) < 1.0 else 0.30)
				_attack_windup_t = clampf(float(def.get("attack_damage_time", def_wind)), 0.16, 0.72)
				_attack_hit_pending = true
				ai_state = AiState.ATTACK
				_state_timer = maxf(_attack_windup_t + 0.15, minf(0.65, _attack_cd * 0.65))
				_play_anim("attack", true)
				_play_zombie_sfx("attack")
			elif anim_player != null and not anim_player.is_playing():
				_play_anim("idle")
			return

	# Smart NavGrid pursuit (zero wall sticking, walks cleanly through open doors!)
	_repath_t -= delta
	if _repath_t <= 0.0 and nav_grid != null:
		_repath_t = 0.35
		_path = nav_grid.find_path(global_position, player_ref.global_position)

	var wp := player_ref.global_position
	while not _path.is_empty() and Vector2(_path[0].x - global_position.x, _path[0].z - global_position.z).length() < 0.45:
		_path.remove_at(0)
	if not _path.is_empty():
		wp = _path[0]

	var dir := wp - global_position
	dir.y = 0.0
	if dir.length_squared() > 0.002:
		dir = dir.normalized()
		var spd := get_effective_move_speed()
		velocity = dir * spd
		move_and_slide()
		global_position.y = _get_surface_y(global_position)
		rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 12.0 * delta))
		_play_anim("run" if spd >= 3.2 else "walk")
	else:
		_play_anim("idle")


func get_effective_move_speed() -> float:
	var base_spd := float(def.get("move_speed", def.get("speed", 2.5)))
	if _hard_mode and enemy_id == "frenzied_giant":
		if health != null and health.hp < 150:
			return 4.35
		elif health != null and health.hp < 300:
			return 2.65
		return base_spd
	return base_spd


func _detonate_exploder() -> void:
	AudioHub.play_3d("sounds_other_barrel_explosion", global_position, 0.8)
	if vfx_pool != null:
		vfx_pool.spawn_explosion(global_position, 3.6)
	if is_instance_valid(player_ref):
		var dd := Vector2(player_ref.global_position.x - global_position.x, player_ref.global_position.z - global_position.z).length()
		if dd <= 3.6:
			var blos := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
			if bool(blos["clear"]):
				player_ref.receive_enemy_hit(120, false, self)
	var parent_n := get_parent()
	if parent_n != null:
		var offsets: Array[Vector3] = [Vector3(0.85, 0.0, 0.25), Vector3(-0.80, 0.0, 0.35), Vector3(0.0, 0.0, -0.85)]
		for pi in range(offsets.size()):
			var par := EnemyController.new()
			par.setup("bunker_parasite", "%s_par_%d" % [enemy_uid, pi], floor_idx, player_ref, nav_grid, vfx_pool, _hard_mode)
			par.position = position + offsets[pi]
			par._aggroed = true
			par.ai_state = AiState.CHASE
			parent_n.add_child(par)
	if health != null and health.is_alive():
		health.apply_damage(9999, 0.0, false, self, true)


func _finish_special() -> void:
	if enemy_id == "blind_one":
		ai_state = AiState.CHARGE
		_charge_speed = 6.5
		_state_timer = maxf(1.1, calc_movement_time(14.0, 13.5, 13.0))
		_play_anim("charge")
		return
	if int(def.get("aoe_damage", 0)) > 0:
		_jump_start = global_position
		_jump_target = _special_target_pos
		_jump_elapsed = 0.0
		_jump_height = calc_jump_height(_jump_start, _jump_target, 0.55)
		_jump_duration = calc_jump_duration(_jump_height, 0.85)
		ai_state = AiState.JUMP
		return
	if bool(def.get("ranged_spit", false)) or enemy_id in ["toxic_spitter", "toxic_spewer", "ravager"]:
		AudioHub.play_3d("sounds_zombie_toxic_throw", global_position, 0.5)
		var max_r := float(def.get("spit_range", 7.5))
		var in_cone := CombatSystem.is_in_cone_deg(global_position, _special_dir, player_ref.global_position, max_r, 28.0)
		if in_cone:
			var slos := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
			if bool(slos["clear"]):
				var spit_dmg := int(def.get("spit_damage", int(def.get("damage", 14))))
				player_ref.receive_enemy_hit(spit_dmg, false, self)
				if enemy_id == "ravager":
					player_ref.equipment.damage_all_armor(6)
					if WorldState.perks != null:
						WorldState.perks.apply_effect("slow", 3.5, 1)
				else:
					var spore_immune := (WorldState.current_location_id == "genesis_lab" and str(EndgameLocationZone.state.get("lab_selected_perk", "")) == "perk_clean_slate")
					if not spore_immune and WorldState.perks != null:
						WorldState.perks.apply_effect("poison", 4.0, 1)
				if player_ref.status != null:
					player_ref.status.add_smell(25.0)
	ai_state = AiState.CHASE


func _alert_nearby_pack() -> void:
	if get_tree() == null:
		return
	var space := get_world_3d().direct_space_state if is_inside_tree() else null
	for other in get_tree().get_nodes_in_group("enemies"):
		if other == self or not (other is EnemyController):
			continue
		var oe := other as EnemyController
		if oe.ai_state != AiState.IDLE or not oe.is_alive_enemy():
			continue
		var d := Vector2(oe.global_position.x - global_position.x, oe.global_position.z - global_position.z).length()
		if d <= 5.2:
			if space == null or bool(CombatSystem.has_line_of_sight(space, global_position, oe.global_position)["clear"]):
				oe.ai_state = AiState.CHASE
				oe._pack_alerted = true


func _tick_jump_slam(delta: float) -> void:
	_jump_elapsed += delta
	var t := clampf(_jump_elapsed / maxf(0.1, _jump_duration), 0.0, 1.0)
	global_position = calc_jump_position(_jump_start, _jump_target, _jump_height, t)
	if t >= 1.0:
		global_position = Vector3(_jump_target.x, 0.0, _jump_target.z)
		AudioHub.play_sfx("sounds_zombie_tank_tower_jump_finish_01", -3.0)
		var d := Vector2(player_ref.global_position.x - global_position.x, player_ref.global_position.z - global_position.z).length()
		if d <= float(def.get("aoe_radius", 3.2)):
			var slam_los := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
			if bool(slam_los["clear"]):
				var aoe_dmg := int(def.get("aoe_damage", int(float(def.get("damage", 18)) * 2.5)))
				player_ref.receive_enemy_hit(aoe_dmg, false, self)
		ai_state = AiState.CHASE


func _tick_blind_one_charge(delta: float) -> void:
	_state_timer -= delta
	# AttackInMovementLocationActionBase`1::UpdateSpeed (RVA 0x7B208B0): accelerate while speed < maxSpeed.
	if _charge_speed < 13.5:
		_charge_speed = minf(13.5, _charge_speed + delta * 14.0)
	velocity = _charge_dir * _charge_speed
	move_and_slide()
	global_position.y = 0.0
	# ChargeWeaponAttackLocationAction::CheckTargetAhead (RVA 0x4539894) + CheckCirclesIntersection (RVA 0x4539CE4)
	if is_charge_target_ahead(global_position, _charge_dir, player_ref.global_position) \
		and check_charge_circles_intersection(global_position, _charge_dir, 0.95, player_ref.global_position, 0.40):
		player_ref.receive_enemy_hit(45, false, self)
		ai_state = AiState.CHASE
		return
	if get_slide_collision_count() > 0:
		# Hit bunker wall -> STUNNED for 5.0s (armor drops to 0)
		ai_state = AiState.STUNNED
		_state_timer = 5.0
		EventBus.toast_requested.emit("Слепой оглушён о стену! Бейте сейчас (5 сек)!")
		return
	if _state_timer <= 0.0:
		ai_state = AiState.CHASE


func _tick_turret(delta: float, to_p: Vector3, dist: float) -> void:
	if not _turret_yaw_init:
		_turret_base_yaw = rotation.y
		_turret_yaw_init = true
	if _turret_grenade_timer > 0.0:
		_turret_grenade_timer -= delta
		if _turret_grenade_timer <= 0.0:
			AudioHub.play_3d("sounds_other_barrel_explosion", _turret_grenade_pos, 1.0)
			if vfx_pool != null:
				vfx_pool.spawn_explosion(_turret_grenade_pos, float(def.get("grenade_radius", 2.35)))
			var gd := Vector2(player_ref.global_position.x - _turret_grenade_pos.x, player_ref.global_position.z - _turret_grenade_pos.z).length()
			if gd <= float(def.get("grenade_radius", 2.35)):
				player_ref.receive_enemy_hit(int(def.get("grenade_damage", 45)), false, self)
	var max_r := float(def.get("aggro_range", 10.5))
	var follow_angle := float(def.get("follow_angle", 75.0))
	var base_fwd := Vector3(sin(_turret_base_yaw), 0.0, cos(_turret_base_yaw))
	# TurretWeaponAttackLocationAction::HasTarget / CheckAngle (RVA 0x4656230 / 0x4656384)
	if not CombatSystem.is_in_cone_deg(global_position, base_fwd, player_ref.global_position, max_r, follow_angle):
		return
	var want_yaw := atan2(to_p.x, to_p.z)
	var los := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
	if not bool(los["clear"]):
		return
	rotation.y = lerp_angle(rotation.y, want_yaw, minf(1.0, 8.0 * delta))
	if bool(def.get("is_heavy_turret", false)):
		_turret_grenade_cd = maxf(0.0, _turret_grenade_cd - delta)
		if _turret_grenade_cd <= 0.0 and _turret_grenade_timer <= 0.0:
			_turret_grenade_cd = float(def.get("grenade_cooldown", 5.0))
			_turret_grenade_timer = float(def.get("grenade_windup", 1.25))
			_turret_grenade_pos = player_ref.global_position
			if vfx_pool != null:
				vfx_pool.spawn_aoe_ring(_turret_grenade_pos, float(def.get("grenade_radius", 2.35)), _turret_grenade_timer, Color(1.0, 0.22, 0.14, 0.55))
	if _attack_cd <= 0.0:
		_attack_cd = 1.0 / maxf(1.0, float(def.get("attack_speed", 4.0)))
		AudioHub.play_sfx("sounds_other_bunker_turret_fire", -4.0, randf_range(0.95, 1.05))
		var muzzle := global_position + Vector3(0.0, 1.25, 0.0) + Vector3(sin(rotation.y), 0.0, cos(rotation.y)) * 0.65
		if vfx_pool != null:
			vfx_pool.spawn_gunshot(muzzle, player_ref.global_position + Vector3(0.0, 1.0, 0.0), true)
		player_ref.receive_enemy_hit(int(def.get("damage", 12)), false, self)


func _get_surface_y(pos: Vector3) -> float:
	if WorldState.current_location_id == "home_base":
		var gx := int(floor(pos.x / 2.0))
		var gz := int(floor(pos.z / 2.0))
		var tk := "%d,%d" % [gx, gz]
		if WorldState.home_tiles.has(tk):
			var td := WorldState.home_tiles[tk] as Dictionary
			if int(td.get("floor", 0)) > 0:
				return 0.16
	return 0.0


func _play_anim(want: String, force_restart: bool = false) -> void:
	if anim_player == null:
		return
	var chosen := want
	if not anim_player.has_animation(chosen):
		if chosen == "run" and anim_player.has_animation("walk"):
			chosen = "walk"
		elif chosen == "attack" and anim_player.has_animation("attack_claw"):
			chosen = "attack_claw"
		elif not anim_player.has_animation("idle"):
			return
		else:
			chosen = "idle"
	if not force_restart and chosen == _cur_anim and anim_player.is_playing():
		return
	_cur_anim = chosen
	if force_restart:
		anim_player.stop()
		# Speed up long Unity attack loops (~2.3s) so each melee strike visually completes in sync with attack cooldown!
		var anim_res := anim_player.get_animation(chosen)
		if anim_res != null and chosen in ["attack", "attack_claw"] and anim_res.length > 1.35:
			anim_player.speed_scale = clampf(anim_res.length / maxf(0.85, _attack_cd), 1.4, 2.4)
		else:
			anim_player.speed_scale = 1.0
		anim_player.play(chosen, 0.08)
	else:
		anim_player.speed_scale = 1.0
		anim_player.play(chosen, 0.12)


func _on_died(_killer: Node) -> void:
	ai_state = AiState.DEAD
	velocity = Vector3.ZERO
	if _col_shape != null:
		_col_shape.disabled = true
	if floor_idx >= 0 and not enemy_uid.is_empty():
		if not persist_zone.is_empty():
			WorldState.mark_zone_enemy_killed(persist_zone, floor_idx, enemy_uid)
		else:
			WorldState.mark_enemy_killed(floor_idx, enemy_uid)
	WorldState.add_xp(int(def.get("xp", 25)))
	WorldState.notify_progression_event("kill_enemy", enemy_id, 1)
	if enemy_id == "liquidator":
		WorldState.notify_progression_event("kill_enemy", "bravo_f2_boss", 1)
	WorldState.notify_progression_event("kill_in_zone", WorldState.current_location_id, 1)
	var alive_remaining := 0
	for other in get_tree().get_nodes_in_group("enemies"):
		if other != self and other is EnemyController and (other as EnemyController).is_alive_enemy():
			alive_remaining += 1
	if alive_remaining == 0:
		var cur_loc := WorldState.current_location_id
		if cur_loc == "bunker_alfa" and floor_idx >= 2:
			WorldState.notify_progression_event("clear_floor", "bunker_alfa_%d" % floor_idx, 1)
		elif cur_loc == "sewers":
			WorldState.notify_progression_event("clear_location", "port_sewers", 1)
		elif cur_loc == "farm":
			WorldState.notify_progression_event("clear_room", "farm_barn", 1)
	if bool(get_meta("explosive_death", false)) and is_instance_valid(player_ref):
		AudioHub.play_3d("sounds_other_barrel_explosion", global_position, 0.5)
		if vfx_pool != null:
			vfx_pool.spawn_explosion(global_position, 2.8)
		var dd := Vector2(player_ref.global_position.x - global_position.x, player_ref.global_position.z - global_position.z).length()
		if dd <= 2.8:
			var blos := CombatSystem.has_line_of_sight(get_world_3d().direct_space_state, global_position, player_ref.global_position)
			if bool(blos["clear"]):
				player_ref.receive_enemy_hit(45, false, self)
	if bool(def.get("is_turret", false)):
		AudioHub.play_sfx("sounds_other_bunker_turret_death", -2.0)
	else:
		_play_zombie_sfx("death")
		# Seat corpse cleanly ON TOP of floor planks (y=0.16) or ground (y=0.0) so torso/head never sink into floor texture!
		var surf_y := _get_surface_y(global_position)
		var corpse_lift := 0.05 if enemy_id in ["floater_bloater", "toxic_abomination"] else 0.10
		global_position.y = surf_y + corpse_lift
		if anim_player != null and anim_player.has_animation("death"):
			anim_player.speed_scale = 1.0
			anim_player.play("death", 0.22)
		else:
			var tw := create_tween()
			tw.tween_property(self, "rotation_degrees:x", -84.0, 0.35)

	_corpse_loot = _build_bunker_or_default_loot()
	if not _corpse_loot.is_empty():
		_corpse_interact = InteractableComp.new()
		_corpse_interact.interact_id = "corpse_" + enemy_uid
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


func _build_bunker_or_default_loot() -> Array[Dictionary]:
	if WorldState.current_location_id == "bunker_alfa" and floor_idx >= 1 and floor_idx <= 4 and not bool(def.get("is_turret", false)):
		var out: Array[Dictionary] = []
		if _hard_mode and floor_idx >= 2:
			if enemy_id == "blind_one":
				out.append({"item_id": "coupon_red", "count": 10, "durability": 0})
				out.append({"item_id": "dog_tag", "count": 3, "durability": 0})
				out.append({"item_id": "bunker_chevron", "count": 3, "durability": 0})
				out.append({"item_id": "bunker_notebook", "count": 3, "durability": 0})
				out.append({"item_id": "floppy_disk", "count": 1, "durability": 0})
				return out
			if enemy_id == "bunker_parasite":
				return out
			var r := randf()
			if enemy_id == "frenzied_giant":
				if r < 0.30:
					out.append({"item_id": "dog_tag", "count": 1, "durability": 0})
				elif r < 0.65:
					out.append({"item_id": "bunker_chevron", "count": 1, "durability": 0})
				elif r < 0.90:
					out.append({"item_id": "bunker_notebook", "count": 1, "durability": 0})
				if randf() < 0.15:
					out.append({"item_id": "coupon_red", "count": 1, "durability": 0})
			elif enemy_id in ["floater_bloater", "toxic_abomination", "bunker_exploder", "frozen_bloater"]:
				if r < 0.50:
					out.append({"item_id": "dog_tag", "count": 1, "durability": 0})
				elif r < 0.60:
					out.append({"item_id": "bunker_chevron", "count": 1, "durability": 0})
				elif r < 0.65:
					out.append({"item_id": "bunker_notebook", "count": 1, "durability": 0})
				if randf() < 0.02:
					out.append({"item_id": "coupon_red", "count": 1, "durability": 0})
			else:
				if r < 0.50:
					out.append({"item_id": "dog_tag", "count": 1, "durability": 0})
				elif r < 0.55:
					out.append({"item_id": "bunker_chevron", "count": 1, "durability": 0})
				elif r < 0.60 and enemy_id in ["toxic_spitter", "numb_zombie"]:
					out.append({"item_id": "bunker_notebook", "count": 1, "durability": 0})
			return out
		# Normal mode exact Kefir Bunker Alfa coupon drop weights
		var rn := randf()
		if enemy_id == "frenzied_giant":
			if rn < 0.55:
				out.append({"item_id": "coupon_red", "count": 1, "durability": 0})
			elif rn < 0.90:
				out.append({"item_id": "coupon_yellow", "count": 1, "durability": 0})
		elif enemy_id in ["toxic_abomination", "frozen_bloater"]:
			if rn < 0.22:
				out.append({"item_id": "coupon_red", "count": 1, "durability": 0})
			elif rn < 0.62:
				out.append({"item_id": "coupon_yellow", "count": 1, "durability": 0})
			elif rn < 0.82:
				out.append({"item_id": "coupon_green", "count": 1, "durability": 0})
		elif enemy_id in ["floater_bloater", "toxic_spitter", "numb_zombie"]:
			if rn < 0.04:
				out.append({"item_id": "coupon_red", "count": 1, "durability": 0})
			elif rn < 0.20:
				out.append({"item_id": "coupon_yellow", "count": 1, "durability": 0})
			elif rn < 0.68:
				out.append({"item_id": "coupon_green", "count": 1, "durability": 0})
		else:
			if rn < 0.02:
				out.append({"item_id": "coupon_yellow", "count": 1, "durability": 0})
			elif rn < 0.25:
				out.append({"item_id": "coupon_green", "count": 1, "durability": 0})
		return out
	return ConfigDB.roll_loot(str(def.get("loot_table", "zombie_common")))


func _play_zombie_sfx(event_kind: String) -> void:
	var clip := ""
	var vol := -1.5
	var is_heavy := enemy_id in [
		"frenzied_giant", "savage_giant", "floater_bloater", "toxic_abomination",
		"frozen_bloater", "ravager", "liquidator", "dread", "cocoon",
		"riot_zombie", "bunker_exploder",
	]
	match event_kind:
		"aggro":
			vol = 0.0
			if enemy_id == "blind_one":
				clip = "sounds_zombie_blind_tank_aggression" if randf() < 0.5 else "sounds_zombie_blind_tank_aggression2"
			elif enemy_id == "bunker_parasite":
				clip = "sounds_zombie_parasite_aggression%d" % (1 + (randi() % 5))
			elif is_heavy:
				var h_agg := ["sounds_zombie_tank_aggression", "sounds_zombie_tank_aggression2", "sounds_zombie_tank_aggression3", "sounds_zombie_tank_aggression4"]
				clip = h_agg[randi() % h_agg.size()]
			else:
				var n_agg := ["sounds_zombie_aggression", "sounds_zombie_aggression2", "sounds_zombie_aggression3", "sounds_zombie_aggression4", "sounds_zombie_aggression5"]
				clip = n_agg[randi() % n_agg.size()]
		"groan":
			vol = -4.0
			if enemy_id == "blind_one":
				clip = "sounds_zombie_blind_tank_aggression2"
			elif enemy_id == "bunker_parasite":
				clip = "sounds_zombie_parasite_aggression%d" % (1 + (randi() % 5))
			elif is_heavy:
				var h_g := ["sounds_zombie_tank_aggression", "sounds_zombie_tank_aggression2", "sounds_zombie_tank_aggression3", "sounds_zombie_tank_aggression4"]
				clip = h_g[randi() % h_g.size()]
			else:
				var n_g := ["sounds_zombie_aggression", "sounds_zombie_aggression2", "sounds_zombie_aggression3", "sounds_zombie_aggression4", "sounds_zombie_aggression5"]
				clip = n_g[randi() % n_g.size()]
		"attack":
			vol = 0.0
			if enemy_id == "riot_zombie":
				clip = "sounds_police_shielded_zombie_bash"
			elif enemy_id == "blind_one":
				clip = "sounds_zombie_tank_kick"
			elif enemy_id == "bunker_parasite":
				clip = "sounds_zombie_parasite_claw" if randf() < 0.5 else "sounds_zombie_parasite_claw2"
			elif enemy_id in ["floater_bloater", "toxic_abomination", "frozen_bloater", "bunker_exploder"]:
				clip = "sounds_zombie_fat_attack"
			elif is_heavy:
				clip = "sounds_zombie_tank_attack"
			else:
				clip = "sounds_zombie_attack"
		"hurt":
			vol = -2.0
			clip = "sounds_zombie_tank_damage" if (is_heavy or enemy_id == "blind_one") else "sounds_zombie_damage"
		"death":
			vol = 0.0
			clip = "sounds_zombie_tank_death" if (is_heavy or enemy_id == "blind_one") else "sounds_zombie_death"
	if not clip.is_empty():
		AudioHub.play_3d(clip, global_position, vol, 0.08)


func get_loot_items() -> Array[Dictionary]:
	return _corpse_loot


func set_loot_items(items: Array[Dictionary]) -> void:
	_corpse_loot = items
	if _corpse_loot.is_empty() and _corpse_interact != null:
		_corpse_interact.enabled = false


func finish_search(_actor: Node3D) -> void:
	EventBus.modal_opened.emit("loot_corpse:" + str(get_instance_id()))
