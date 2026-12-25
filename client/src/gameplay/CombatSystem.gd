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


static func is_in_cone_deg(source_pos: Vector3, forward_dir: Vector3, target_pos: Vector3, max_range: float, half_angle_deg: float) -> bool:
	# Exact libil2cpp.so ConeWeaponAttackLocationAction::CheckTarget/CheckAngle (RVA 0x453DD68, 0x453DEC4)
	# and ConeDetectorRequirement::OnCheck (RVA 0x4752C60): squared distance + degree angle <= halfAngle.
	var diff := Vector3(target_pos.x - source_pos.x, 0.0, target_pos.z - source_pos.z)
	var sqr_dist := diff.length_squared()
	if sqr_dist > max_range * max_range:
		return false
	if sqr_dist <= 1e-10:
		return true
	var fwd := Vector3(forward_dir.x, 0.0, forward_dir.z)
	var fwd_sq := fwd.length_squared()
	if fwd_sq <= 1e-10:
		return true
	var denom := sqrt(fwd_sq * sqr_dist)
	if denom < 1e-15:
		return true
	var cos_a := clampf(fwd.dot(diff) / denom, -1.0, 1.0)
	var angle_deg := absf(acos(cos_a) * 57.29578)
	return angle_deg <= half_angle_deg


static func _deliver_weapon_hit(
	target: Node3D,
	weapon_base_dmg: int,
	damage_mod: float,
	is_crit: bool,
	crit_mult: float,
	attacker: Node3D,
	armor_pen: float
) -> int:
	var final_mod := damage_mod
	if WorldState.current_location_id == "genesis_lab":
		var lab_perk := str(EndgameLocationZone.state.get("lab_selected_perk", ""))
		if lab_perk == "perk_agility":
			final_mod *= 1.20
		elif lab_perk == "perk_jagged_wounds" and bool(target.get_meta("is_endgame_boss", false)):
			final_mod *= 1.35
	if target is EnemyController:
		return (target as EnemyController).receive_damage(weapon_base_dmg, is_crit, attacker, armor_pen, final_mod, crit_mult if is_crit else 1.0)
	var scaled := float(weapon_base_dmg) * final_mod * (crit_mult if is_crit else 1.0)
	return int(target.call("receive_damage", maxi(1, HealthComp.bankers_round(scaled)), is_crit, attacker, armor_pen))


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
	var weapon_base_dmg := int(weapon_def.get("damage", 6))
	var dmg_mod := 1.0 + (WorldState.dog_kennel.get_damage_bonus() if WorldState.dog_kennel != null else 0.0)
	var armor_pen := float(weapon_def.get("armor_penetration", 0.0))
	var crit_chance := float(weapon_def.get("crit_chance", 0.05))
	var crit_mult := float(weapon_def.get("crit_mult", 1.5))
	var wid := str(weapon_def.get("id", ""))
	var sfx_name := str(weapon_def.get("sfx", ""))
	if sfx_name.is_empty():
		sfx_name = "sounds_weapons_ak47" if is_firearm else "sounds_hit_01"
	AudioHub.play_sfx(sfx_name, 0.0 if is_firearm else -2.0, randf_range(0.95, 1.06))

	# Firearm path: WeaponAttackLocationAction`1::MakeHit (RVA 0x7F43FC8)
	# Wall-blocked / blank shot still consumes durability, does NOT trigger WeaponsFatigue.
	if is_firearm:
		var noise_r := 11.0 if wid == "glock" else 14.5
		var is_silenced := bool(weapon_def.get("silenced", false))
		if is_silenced:
			noise_r *= 0.35
		if WorldState.perks != null:
			noise_r *= WorldState.perks.get_noise_stink_multiplier()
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
			return {"hit": false, "blocked": true, "damage": 0, "crit": false, "fatigue_applied": false}

		# ProcessMiss (RVA 0x7F441D8): miss still consumes durability AND applies WeaponsFatigue.
		if wid in ["ak47", "m16"] and burst_count >= 5 and is_instance_valid(target):
			var stab := clampf(float(weapon_def.get("spread_stability", 0.0)), 0.0, 0.85)
			var fatigue_miss := clampf(float(burst_count - 4) * 0.045, 0.045, 0.28) * (1.0 - stab)
			if randf() < fatigue_miss:
				if vfx != null:
					var miss_p := aim_pos + Vector3(randf_range(-0.9, 0.9), 1.0, randf_range(-0.9, 0.9))
					vfx.spawn_gunshot(muzzle_pos, miss_p, false)
				EventBus.floating_delta_requested.emit("ПРОМАХ", false)
				return {"hit": false, "blocked": false, "damage": 0, "crit": false, "fatigue_applied": true}

		# ConeWeaponAttackLocationAction (RVA 0x453DD68 / 0x453DEC4): 42 deg full cone (21 deg half-angle), up to 5 targets.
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
				if not is_in_cone_deg(player.global_position, shoot_dir, en.global_position, wrange + 0.55, 21.0):
					continue
				var elos := has_line_of_sight(space_state, player.global_position, en.global_position)
				if not bool(elos["clear"]):
					continue
				var s_crit := randf() < crit_chance
				var dmg_e := _deliver_weapon_hit(en, weapon_base_dmg, dmg_mod, s_crit, crit_mult, player, armor_pen)
				EventBus.damage_dealt.emit(en, dmg_e, s_crit, en.global_position)
				hit_pts.append(en.global_position + Vector3(0.0, 1.0, 0.0))
				total_dealt += dmg_e
				hits += 1
			if vfx != null:
				vfx.spawn_shotgun_blast(muzzle_pos, shoot_dir, wrange, hit_pts)
			return {"hit": hits > 0, "blocked": false, "damage": total_dealt, "crit": false, "fatigue_applied": true}

		if vfx != null:
			var hit_p := Vector3(aim_pos.x, aim_pos.y + 1.05, aim_pos.z) if is_instance_valid(target) else (los["hit_pos"] as Vector3)
			vfx.spawn_gunshot(muzzle_pos, hit_p, is_instance_valid(target))

		if not is_instance_valid(target) or not target.has_method("receive_damage"):
			return {"hit": false, "blocked": false, "damage": 0, "crit": false, "fatigue_applied": false}
		var is_f_crit := randf() < crit_chance
		var f_dmg_mod := dmg_mod
		# ShieldArmedCharacterExtension (RVA 0x4BD0E40): Riot Zombie frontal 75% shield mitigation.
		var edef_v: Variant = target.get("def") if target.get("def") is Dictionary else target.get("enemy_def")
		if edef_v is Dictionary and bool((edef_v as Dictionary).get("has_riot_shield", false)):
			var sh_res := PerkAndEffectSystem.compute_riot_shield_damage(weapon_base_dmg, target.global_position, Vector3(sin(target.rotation.y), 0.0, cos(target.rotation.y)), player.global_position, true)
			if bool(sh_res.get("blocked", false)):
				f_dmg_mod *= 0.25
				AudioHub.play_sfx(str(sh_res.get("sfx", "sounds_police_station_shield_damage")), -4.0)
		var dealt_f := _deliver_weapon_hit(target, weapon_base_dmg, f_dmg_mod, is_f_crit, crit_mult, player, armor_pen)
		EventBus.damage_dealt.emit(target, dealt_f, is_f_crit, target.global_position)
		return {"hit": true, "blocked": false, "damage": dealt_f, "crit": is_f_crit, "fatigue_applied": true}

	# Melee path: wall obstruction + HasCritical (sneaking + unaware + outside frontal 130 deg cone + not stinky).
	if not is_instance_valid(target) or not target.has_method("receive_damage"):
		return {"hit": false, "blocked": false, "damage": 0, "crit": false, "fatigue_applied": false}
	var m_los := has_line_of_sight(space_state, player.global_position, target.global_position)
	if not bool(m_los["clear"]):
		return {"hit": false, "blocked": true, "damage": 0, "crit": false, "fatigue_applied": false}

	var is_unaware := bool(target.call("is_unaware")) if target.has_method("is_unaware") else false
	var is_stinky := (player is PlayerController and (player as PlayerController).status != null and (player as PlayerController).status.is_stinky())
	var enemy_fwd := Vector3(sin(target.rotation.y), 0.0, cos(target.rotation.y))
	var in_front_cone := is_in_cone_deg(target.global_position, enemy_fwd, player.global_position, 999.0, 65.0)
	var is_sneak_crit := is_sneaking and is_unaware and not is_stinky and not in_front_cone
	var is_rand_crit := (not is_sneak_crit) and (randf() < crit_chance)
	var is_crit := is_sneak_crit or is_rand_crit
	var applied_crit_mult := 3.0 if is_sneak_crit else (crit_mult if is_rand_crit else 1.0)
	var m_dmg_mod := dmg_mod
	var medef_v: Variant = target.get("def") if target.get("def") is Dictionary else target.get("enemy_def")
	if medef_v is Dictionary and bool((medef_v as Dictionary).get("has_riot_shield", false)):
		var msh_res := PerkAndEffectSystem.compute_riot_shield_damage(weapon_base_dmg, target.global_position, enemy_fwd, player.global_position, true)
		if bool(msh_res.get("blocked", false)):
			m_dmg_mod *= 0.25
			AudioHub.play_sfx(str(msh_res.get("sfx", "sounds_police_station_shield_damage")), -4.0)
	var dealt_m := _deliver_weapon_hit(target, weapon_base_dmg, m_dmg_mod, is_crit, applied_crit_mult, player, armor_pen)
	if vfx != null:
		vfx.spawn_blood(target.global_position)
	var broke_m := equip.consume_weapon_durability(1, inv)
	if broke_m:
		EventBus.toast_requested.emit("Оружие сломалось!")
	EventBus.damage_dealt.emit(target, dealt_m, is_crit, target.global_position)
	return {"hit": true, "blocked": false, "damage": dealt_m, "crit": is_crit, "fatigue_applied": true}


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
