class_name CombatSystem
extends RefCounted
## Unified LDOE combat resolver: firearm wall-LOS raycast, shotgun cone AoE, auto-rifle burst spread miss,
## gunshot noise aggro, melee cone, 3x sneak ambush crit, armor mitigation & durability wear.

const WALL_DOOR_MASK: int = 1 | 2 # Layer 1=World, Layer 2=Closed Doors


static func has_line_of_sight(space_state: PhysicsDirectSpaceState3D, from_pos: Vector3, to_pos: Vector3, exclude: Array[RID] = []) -> Dictionary:
	if space_state == null:
		return {"clear": true, "hit_pos": to_pos}
	# Exact decompiled WeaponAttackLocationAction::CheckWalls (RVA 0x7f44f98): y + 0.6m raycast!
	var p0 := Vector3(from_pos.x, from_pos.y + 0.60, from_pos.z)
	var p1 := Vector3(to_pos.x, to_pos.y + 0.60, to_pos.z)
	var q := PhysicsRayQueryParameters3D.create(p0, p1, WALL_DOOR_MASK, exclude)
	q.collide_with_areas = false
	var res := space_state.intersect_ray(q)
	if res.is_empty():
		return {"clear": true, "hit_pos": p1}
	return {"clear": false, "hit_pos": res["position"] as Vector3, "collider": res.get("collider")}


static func resolve_player_attack(
	player: Node3D,
	target: Node3D,
	weapon_def: Dictionary,
	is_sneaking: bool,
	equip: EquipmentComp,
	vfx: VfxPool,
	muzzle_pos: Vector3,
	space_state: PhysicsDirectSpaceState3D,
	burst_count: int = 0,
	inv: InventoryComp = null
) -> Dictionary:
	var is_firearm := bool(weapon_def.get("is_firearm", weapon_def.get("is_ranged", weapon_def.get("ranged", false))))
	var base_dmg := int(weapon_def.get("damage", 6))
	if WorldState.dog_kennel != null:
		base_dmg = int(round(float(base_dmg) * (1.0 + WorldState.dog_kennel.get_damage_bonus())))
	var armor_pen := float(weapon_def.get("armor_penetration", 0.0))
	var crit_chance := float(weapon_def.get("crit_chance", 0.05))
	var crit_mult := float(weapon_def.get("crit_mult", 1.5))
	var wid := str(weapon_def.get("id", ""))
	var sfx_name := str(weapon_def.get("sfx", ""))
	if sfx_name.is_empty():
		sfx_name = "sounds_weapons_ak47" if is_firearm else "sounds_hit_01"
	AudioHub.play_sfx(sfx_name, 0.0 if is_firearm else -2.0, randf_range(0.95, 1.06))

	# Firearm path: STRICT wall/door raycast — never shoots through walls!
	if is_firearm:
		var noise_r := 11.0 if wid == "glock" else 14.5
		var is_silenced := bool(weapon_def.get("silenced", false))
		if is_silenced:
			noise_r *= 0.35
		_alert_enemies_by_noise(player, noise_r, space_state)
		if WorldState.current_location_id == "raid_base" and WorldState.raid_sys != null:
			WorldState.raid_sys.on_gunshot_fired(is_silenced)
		var wrange := float(weapon_def.get("range", 10.0))
		var fwd := Vector3(sin(player.rotation.y), 0.0, cos(player.rotation.y))
		var aim_pos := target.global_position if is_instance_valid(target) else (player.global_position + fwd * wrange)
		var los := has_line_of_sight(space_state, player.global_position, aim_pos)
		var broke_f := equip.consume_weapon_durability(1, inv)
		if broke_f:
			EventBus.toast_requested.emit("Оружие сломалось!")

		if not bool(los["clear"]):
			if vfx != null:
				vfx.spawn_gunshot(muzzle_pos, los["hit_pos"] as Vector3, false)
			return {"hit": false, "blocked": true, "damage": 0, "crit": false}

		# Authentic LDOE automatic rifle fatigue spread miss chance (escalates per sustained round, mitigated by Weapon Mods stability!)
		if wid in ["ak47", "m16"] and burst_count >= 5 and is_instance_valid(target):
			var stab := clampf(float(weapon_def.get("spread_stability", 0.0)), 0.0, 0.85)
			var fatigue_miss := clampf(float(burst_count - 4) * 0.045, 0.045, 0.28) * (1.0 - stab)
			if randf() < fatigue_miss:
				if vfx != null:
					var miss_p := aim_pos + Vector3(randf_range(-0.9, 0.9), 1.0, randf_range(-0.9, 0.9))
					vfx.spawn_gunshot(muzzle_pos, miss_p, false)
				EventBus.floating_delta_requested.emit("ПРОМАХ", false)
				return {"hit": false, "blocked": false, "damage": 0, "crit": false}

		# Authentic LDOE Shotgun ConeWeaponAttackLocationAction (42-deg buckshot cone, 5 visible pellet tracers, up to 5 targets!)
		if wid == "shotgun" and player.get_tree() != null:
			var total_dealt := 0
			var hits := 0
			var hit_pts: Array[Vector3] = []
			var shoot_dir := (aim_pos - player.global_position)
			shoot_dir.y = 0.0
			shoot_dir = shoot_dir.normalized() if shoot_dir.length_squared() > 0.01 else fwd
			for n in player.get_tree().get_nodes_in_group("enemies"):
				if hits >= 5:
					break
				if not (n is Node3D) or not n.has_method("is_alive_enemy") or not bool(n.call("is_alive_enemy")):
					continue
				var en := n as Node3D
				var to_e := en.global_position - player.global_position
				to_e.y = 0.0
				var dist_e := to_e.length()
				if dist_e > wrange + 0.55:
					continue
				if dist_e > 0.25 and to_e.normalized().dot(shoot_dir) < 0.90:
					continue
				var elos := has_line_of_sight(space_state, player.global_position, en.global_position)
				if not bool(elos["clear"]):
					continue
				var s_crit := randf() < crit_chance
				var s_raw := int(round(float(base_dmg) * crit_mult)) if s_crit else base_dmg
				var dmg_e: int = en.call("receive_damage", s_raw, s_crit, player, armor_pen)
				EventBus.damage_dealt.emit(en, dmg_e, s_crit, en.global_position)
				hit_pts.append(en.global_position + Vector3(0.0, 1.0, 0.0))
				total_dealt += dmg_e
				hits += 1
			if vfx != null:
				vfx.spawn_shotgun_blast(muzzle_pos, shoot_dir, wrange, hit_pts)
			return {"hit": hits > 0, "blocked": false, "damage": total_dealt, "crit": false}

		if vfx != null:
			var hit_p := Vector3(aim_pos.x, aim_pos.y + 1.05, aim_pos.z) if is_instance_valid(target) else (los["hit_pos"] as Vector3)
			vfx.spawn_gunshot(muzzle_pos, hit_p, is_instance_valid(target))

		if not is_instance_valid(target) or not target.has_method("receive_damage"):
			return {"hit": false, "blocked": false, "damage": 0, "crit": false}
		var is_f_crit := randf() < crit_chance
		var f_raw := int(round(float(base_dmg) * crit_mult)) if is_f_crit else base_dmg
		# Authentic ShieldArmedCharacterExtension (RVA 0x4BD0E40): Riot Zombie frontal 75% shield mitigation!
		if target.get("enemy_def") is Dictionary and bool((target.get("enemy_def") as Dictionary).get("has_riot_shield", false)):
			var sh_res := PerkAndEffectSystem.compute_riot_shield_damage(f_raw, target.global_position, Vector3(sin(target.rotation.y), 0.0, cos(target.rotation.y)), player.global_position, true)
			f_raw = int(sh_res.get("damage", f_raw))
			if bool(sh_res.get("blocked", false)):
				AudioHub.play_sfx(str(sh_res.get("sfx", "sounds_police_station_shield_damage")), -4.0)
		var dealt_f: int = target.call("receive_damage", f_raw, is_f_crit, player, armor_pen)
		EventBus.damage_dealt.emit(target, dealt_f, is_f_crit, target.global_position)
		return {"hit": true, "blocked": false, "damage": dealt_f, "crit": is_f_crit}

	# Melee path: check wall obstruction & exact HasCritical (sneaking + unaware + behind/flank + not stinky!)
	if not is_instance_valid(target) or not target.has_method("receive_damage"):
		return {"hit": false, "blocked": false, "damage": 0, "crit": false}
	var m_los := has_line_of_sight(space_state, player.global_position, target.global_position)
	if not bool(m_los["clear"]):
		return {"hit": false, "blocked": true, "damage": 0, "crit": false}

	var is_unaware := bool(target.call("is_unaware")) if target.has_method("is_unaware") else false
	var is_stinky := (player is PlayerController and (player as PlayerController).status != null and (player as PlayerController).status.is_stinky())
	var enemy_fwd := Vector3(sin(target.rotation.y), 0.0, cos(target.rotation.y))
	var dir_to_player := (player.global_position - target.global_position)
	dir_to_player.y = 0.0
	var not_in_front := true
	if dir_to_player.length_squared() > 0.01:
		not_in_front = enemy_fwd.dot(dir_to_player.normalized()) < 0.42 # Behind or flanking (~130 deg frontal cone excluded!)
	var is_sneak_crit := is_sneaking and is_unaware and not is_stinky and not_in_front
	var is_rand_crit := (not is_sneak_crit) and (randf() < crit_chance)
	var is_crit := is_sneak_crit or is_rand_crit
	var raw_dmg := base_dmg * 3 if is_sneak_crit else (int(round(float(base_dmg) * crit_mult)) if is_rand_crit else base_dmg)
	var dealt_m: int = target.call("receive_damage", raw_dmg, is_crit, player, armor_pen)
	if vfx != null:
		vfx.spawn_blood(target.global_position)
	var broke_m := equip.consume_weapon_durability(1, inv)
	if broke_m:
		EventBus.toast_requested.emit("Оружие сломалось!")
	EventBus.damage_dealt.emit(target, dealt_m, is_crit, target.global_position)
	return {"hit": true, "blocked": false, "damage": dealt_m, "crit": is_crit}


static func _alert_enemies_by_noise(player: Node3D, noise_radius: float, space_state: PhysicsDirectSpaceState3D) -> void:
	if player == null or player.get_tree() == null:
		return
	for n in player.get_tree().get_nodes_in_group("enemies"):
		if n is Node3D and n.has_method("alert_from_noise"):
			var en := n as Node3D
			var d := Vector2(en.global_position.x - player.global_position.x, en.global_position.z - player.global_position.z).length()
			if d <= noise_radius:
				var los := has_line_of_sight(space_state, player.global_position, en.global_position)
				if bool(los["clear"]):
					en.call("alert_from_noise", player.global_position)
