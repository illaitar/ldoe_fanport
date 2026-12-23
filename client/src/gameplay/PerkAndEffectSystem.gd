class_name PerkAndEffectSystem
extends RefCounted

const REROLL_COIN_COST: int = 5
const RIOT_SHIELD_BLOCK_RATIO: float = 0.75

const RARITY_WEIGHTS := {
	"common": 60.0,
	"rare": 30.0,
	"very_rare": 10.0,
}

const PERK_DEFS := {
	"burglar": {
		"id": "burglar",
		"name": "Взломщик",
		"description": "Позволяет вскрывать запертые сундуки и двери (ур. 1–3).",
		"max_rank": 3,
		"rarity": "very_rare",
		"active": false,
		"icon": "Icon_Lock",
	},
	"extra_pocket": {
		"id": "extra_pocket",
		"name": "Ещё один карман",
		"description": "Открывает дополнительный быстрый слот снаряжения.",
		"max_rank": 1,
		"rarity": "very_rare",
		"active": false,
		"icon": "reward_pocket",
	},
	"bruiser": {
		"id": "bruiser",
		"name": "Здоровяк",
		"description": "Увеличивает максимальный запас здоровья (+4 ОЗ за уровень).",
		"max_rank": 5,
		"rarity": "common",
		"active": false,
		"icon": "Icon_Health",
	},
	"lumberjack": {
		"id": "lumberjack",
		"name": "Лесоруб",
		"description": "+10% к добыче древесины за уровень при рубке деревьев.",
		"max_rank": 5,
		"rarity": "common",
		"active": false,
		"icon": "Icon_Axe",
	},
	"miner": {
		"id": "miner",
		"name": "Рудокоп",
		"description": "+10% к добыче камня и руды за уровень при разработке жил.",
		"max_rank": 5,
		"rarity": "common",
		"active": false,
		"icon": "Icon_Pickaxe",
	},
	"cold_survival": {
		"id": "cold_survival",
		"name": "Горячая кровь",
		"description": "Замедляет скорость замерзания на 15% за уровень.",
		"max_rank": 5,
		"rarity": "common",
		"active": false,
		"icon": "Icon_Cold_Resist",
	},
	"bloodhound": {
		"id": "bloodhound",
		"name": "Ищейка",
		"description": "+5% к шансу найти редкие предметы в ящиках за уровень.",
		"max_rank": 5,
		"rarity": "rare",
		"active": false,
		"icon": "Icon_Perk_Additional_Loot",
	},
	"hacker": {
		"id": "hacker",
		"name": "Хакер",
		"description": "Позволяет взламывать заблокированные компьютерные терминалы.",
		"max_rank": 1,
		"rarity": "very_rare",
		"active": false,
		"icon": "Icon_Perk_Electro_Traps_Shutdown",
	},
	"motorcycle_driver": {
		"id": "motorcycle_driver",
		"name": "Байкер",
		"description": "Снижает расход топлива чоппера на 5% за уровень.",
		"max_rank": 5,
		"rarity": "rare",
		"active": false,
		"icon": "Icon_BikeSpeed",
	},
	"careful": {
		"id": "careful",
		"name": "Осторожность",
		"description": "Снижает шум и скорость загрязнения на 10% за уровень.",
		"max_rank": 5,
		"rarity": "common",
		"active": false,
		"icon": "Icon_Perk_Reduced_Detect",
	},
	"self_healing": {
		"id": "self_healing",
		"name": "Самолечение",
		"description": "Активный навык: мгновенно восстанавливает 100 ОЗ (перезарядка 120 с).",
		"max_rank": 1,
		"rarity": "very_rare",
		"active": true,
		"cooldown": 120.0,
		"heal_amount": 100,
		"icon": "Icon_Heal",
	},
	"sprint": {
		"id": "sprint",
		"name": "Спринт",
		"description": "Активный навык: +40% к скорости бега на 5 сек (перезарядка 45 с).",
		"max_rank": 1,
		"rarity": "rare",
		"active": true,
		"cooldown": 45.0,
		"duration": 5.0,
		"speed_bonus": 0.40,
		"icon": "Icon_Running",
	},
	"roll": {
		"id": "roll",
		"name": "Кувырок",
		"description": "Активный навык: быстрый кувырок с неуязвимостью (перезарядка 12 с).",
		"max_rank": 1,
		"rarity": "very_rare",
		"active": true,
		"cooldown": 12.0,
		"duration": 0.55,
		"dash_distance": 3.2,
		"icon": "Icon_Perk_Player_Dodge",
	},
	"throw_grenade": {
		"id": "throw_grenade",
		"name": "Гранатомётчик",
		"description": "Активный навык: усиливает урон (+15%/ур.) и дальность (+1 м/ур.) гранат.",
		"max_rank": 3,
		"rarity": "rare",
		"active": true,
		"cooldown": 15.0,
		"duration": 8.0,
		"icon": "Icon_Skill_Grenade",
	},
}

const EFFECT_DEFS := {
	"bleed": {
		"name": "Кровотечение",
		"default_duration": 6.0,
		"tick_period": 1.0,
		"tick_damage": 4,
		"max_stacks": 3,
		"is_debuff": true,
	},
	"poison": {
		"name": "Отравление",
		"default_duration": 8.0,
		"tick_period": 1.0,
		"tick_damage": 5,
		"max_stacks": 3,
		"is_debuff": true,
	},
	"stun": {
		"name": "Оглушение",
		"default_duration": 2.5,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 1,
		"is_debuff": true,
	},
	"slow": {
		"name": "Замедление",
		"default_duration": 4.0,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 2,
		"is_debuff": true,
	},
	"radiation": {
		"name": "Радиация",
		"default_duration": 12.0,
		"tick_period": 1.5,
		"tick_damage": 3,
		"max_stacks": 5,
		"is_debuff": true,
	},
	"sprint_buff": {
		"name": "Спринт",
		"default_duration": 5.0,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 1,
		"is_debuff": false,
	},
	"warmth_buff": {
		"name": "Согревание",
		"default_duration": 60.0,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 1,
		"is_debuff": false,
	},
	"roll_invuln": {
		"name": "Кувырок",
		"default_duration": 0.55,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 1,
		"is_debuff": false,
	},
	"grenade_buff": {
		"name": "Бросок гранаты",
		"default_duration": 8.0,
		"tick_period": 0.0,
		"tick_damage": 0,
		"max_stacks": 1,
		"is_debuff": false,
	},
}

var perk_ranks: Dictionary = {}
var current_choices: Array[Dictionary] = []
var equipped_active_skill: String = ""
var active_skill_cooldown: float = 0.0
var pending_perk_points: int = 0
var _effects: Dictionary = {}


static func get_perk_def(perk_id: String) -> Dictionary:
	return (PERK_DEFS.get(perk_id, {}) as Dictionary).duplicate(true)


static func get_all_perk_ids() -> Array[String]:
	var ids: Array[String] = []
	for k in PERK_DEFS.keys():
		ids.append(str(k))
	return ids


func get_perk_rank(perk_id: String) -> int:
	return int(perk_ranks.get(perk_id, 0))


func is_perk_maxed(perk_id: String) -> bool:
	var def := PERK_DEFS.get(perk_id, {}) as Dictionary
	if def.is_empty():
		return true
	return get_perk_rank(perk_id) >= int(def["max_rank"])


func roll_three_choices(rng: RandomNumberGenerator = null) -> Array[Dictionary]:
	# Exact PlayerPerksHelper::GetLevelUpPerkIds (RVA 0x4EDAC88) weighted rarity group sampling without replacement
	var r := rng
	if r == null:
		r = RandomNumberGenerator.new()
		r.randomize()

	var groups: Dictionary = {}
	for rarity_k in RARITY_WEIGHTS.keys():
		groups[str(rarity_k)] = []
	for pid_v in PERK_DEFS.keys():
		var pid := str(pid_v)
		if is_perk_maxed(pid):
			continue
		var rar := str((PERK_DEFS[pid] as Dictionary)["rarity"])
		(groups[rar] as Array).append(pid)

	var active_groups: Array[Dictionary] = []
	var total_weight := 0.0
	for rarity_k in ["common", "rare", "very_rare"]:
		var ids: Array = groups[rarity_k] as Array
		if not ids.is_empty():
			var w := float(RARITY_WEIGHTS[rarity_k])
			active_groups.append({"rarity": rarity_k, "weight": w, "ids": ids})
			total_weight += w

	var picked: Array[Dictionary] = []
	for _slot in range(3):
		if active_groups.is_empty() or total_weight <= 0.0:
			break
		var roll_v := r.randf()
		var cum := 0.0
		var chosen_g_idx := active_groups.size() - 1
		for gi in range(active_groups.size()):
			cum += float(active_groups[gi]["weight"])
			if (cum / total_weight) >= roll_v:
				chosen_g_idx = gi
				break
		var grp := active_groups[chosen_g_idx]
		var ids := grp["ids"] as Array
		var pick_i := r.randi() % ids.size()
		var pid := str(ids[pick_i])
		ids.remove_at(pick_i)
		if ids.is_empty():
			total_weight -= float(grp["weight"])
			active_groups.remove_at(chosen_g_idx)

		var def := get_perk_def(pid)
		var cur_rank := get_perk_rank(pid)
		def["current_rank"] = cur_rank
		def["next_rank"] = cur_rank + 1
		picked.append(def)

	current_choices = picked
	return picked.duplicate(true)


func pick_perk(perk_id: String) -> bool:
	if not PERK_DEFS.has(perk_id):
		return false
	var def := PERK_DEFS[perk_id] as Dictionary
	var cur := get_perk_rank(perk_id)
	var max_r := int(def["max_rank"])
	if cur >= max_r:
		return false

	perk_ranks[perk_id] = cur + 1
	if pending_perk_points > 0:
		pending_perk_points -= 1
	if perk_id == "extra_pocket":
		WorldState.extra_pocket_unlocked = true
	if bool(def.get("active", false)) and equipped_active_skill.is_empty():
		equipped_active_skill = perk_id
	current_choices.clear()
	return true


func reroll_choices(coins_available: int, rng: RandomNumberGenerator = null) -> Dictionary:
	if coins_available < REROLL_COIN_COST:
		return {
			"ok": false,
			"cost": REROLL_COIN_COST,
			"remaining_coins": coins_available,
			"choices": current_choices.duplicate(true),
		}
	var next_choices := roll_three_choices(rng)
	return {
		"ok": true,
		"cost": REROLL_COIN_COST,
		"remaining_coins": coins_available - REROLL_COIN_COST,
		"choices": next_choices,
	}


func equip_active_skill(skill_id: String) -> bool:
	if not PERK_DEFS.has(skill_id):
		return false
	var def := PERK_DEFS[skill_id] as Dictionary
	if not bool(def.get("active", false)):
		return false
	if get_perk_rank(skill_id) <= 0:
		return false
	equipped_active_skill = skill_id
	return true


func trigger_active_skill(target_health: HealthComp = null) -> Dictionary:
	if equipped_active_skill.is_empty():
		return {"ok": false, "reason": "no_active_skill"}
	if get_perk_rank(equipped_active_skill) <= 0:
		return {"ok": false, "reason": "not_unlocked"}
	if active_skill_cooldown > 0.0:
		return {"ok": false, "reason": "cooldown", "remaining": active_skill_cooldown}

	var def := PERK_DEFS[equipped_active_skill] as Dictionary
	var cd := float(def.get("cooldown", 30.0))
	active_skill_cooldown = cd
	var result := {"ok": true, "skill_id": equipped_active_skill, "cooldown": cd}

	match equipped_active_skill:
		"self_healing":
			var heal_amt := int(def.get("heal_amount", 100))
			var gained := target_health.heal(heal_amt) if target_health != null else heal_amt
			result["healed"] = gained
			AudioHub.play_sfx("sounds_other_medicine", -2.0)
		"sprint":
			var dur := float(def.get("duration", 5.0))
			apply_effect("sprint_buff", dur, 1)
			result["duration"] = dur
			result["speed_mult"] = 1.40
		"roll":
			var rdur := float(def.get("duration", 0.55))
			apply_effect("roll_invuln", rdur, 1)
			result["duration"] = rdur
			result["dash_distance"] = float(def.get("dash_distance", 3.2))
		"throw_grenade":
			var gdur := float(def.get("duration", 8.0))
			apply_effect("grenade_buff", gdur, 1)
			result["damage_mult"] = get_grenade_damage_multiplier()
			result["range_bonus"] = get_grenade_range_bonus()

	return result


func get_burglar_level() -> int:
	return get_perk_rank("burglar")


func can_unlock_burglar_lock(required_level: int) -> bool:
	return get_burglar_level() >= required_level


func has_extra_pocket() -> bool:
	return get_perk_rank("extra_pocket") >= 1


func has_hacker() -> bool:
	return get_perk_rank("hacker") >= 1


func get_bonus_max_hp() -> int:
	return get_perk_rank("bruiser") * 4


func get_wood_bonus_chance() -> float:
	return float(get_perk_rank("lumberjack")) * 0.10


func get_ore_bonus_chance() -> float:
	return float(get_perk_rank("miner")) * 0.10


func get_cold_rate_multiplier() -> float:
	var perk_red := float(get_perk_rank("cold_survival")) * 0.15
	var base := maxf(0.15, 1.0 - perk_red)
	if has_effect("warmth_buff"):
		base *= 0.40
	return base


func get_rare_loot_bonus() -> float:
	return float(get_perk_rank("bloodhound")) * 0.05


func get_fuel_cost_multiplier() -> float:
	return maxf(0.50, 1.0 - float(get_perk_rank("motorcycle_driver")) * 0.05)


func get_noise_stink_multiplier() -> float:
	return maxf(0.35, 1.0 - float(get_perk_rank("careful")) * 0.10)


func get_grenade_damage_multiplier() -> float:
	return 1.0 + float(get_perk_rank("throw_grenade")) * 0.15


func get_grenade_range_bonus() -> float:
	return float(get_perk_rank("throw_grenade")) * 1.0


func get_move_speed_multiplier() -> float:
	if is_stunned():
		return 0.0
	var mult := 1.0
	if has_effect("sprint_buff"):
		mult *= 1.40
	var slow_stacks := get_effect_stacks("slow")
	if slow_stacks > 0:
		mult *= maxf(0.40, 1.0 - 0.35 * float(slow_stacks))
	return mult


func apply_effect(effect_id: String, duration: float = -1.0, stacks: int = 1, power: float = -1.0) -> void:
	if not EFFECT_DEFS.has(effect_id):
		return
	var edef := EFFECT_DEFS[effect_id] as Dictionary
	var dur := duration if duration > 0.0 else float(edef["default_duration"])
	var max_s := int(edef["max_stacks"])
	var add_s := maxi(1, stacks)
	var tick_dmg := int(round(power)) if power > 0.0 else int(edef["tick_damage"])
	if _effects.has(effect_id):
		var cur := _effects[effect_id] as Dictionary
		cur["stacks"] = mini(max_s, int(cur["stacks"]) + add_s)
		cur["remaining"] = maxf(float(cur["remaining"]), dur)
		cur["duration"] = maxf(float(cur["duration"]), dur)
		if power > 0.0:
			cur["tick_damage"] = tick_dmg
		_effects[effect_id] = cur
	else:
		_effects[effect_id] = {
			"id": effect_id,
			"name": str(edef["name"]),
			"stacks": mini(max_s, add_s),
			"remaining": dur,
			"duration": dur,
			"tick_period": float(edef["tick_period"]),
			"tick_damage": tick_dmg,
			"elapsed": 0.0,
			"is_debuff": bool(edef["is_debuff"]),
		}


func remove_effect(effect_id: String) -> void:
	_effects.erase(effect_id)


func clear_effects() -> void:
	_effects.clear()


func has_effect(effect_id: String) -> bool:
	return _effects.has(effect_id) and float((_effects[effect_id] as Dictionary).get("remaining", 0.0)) > 0.0


func get_effect_stacks(effect_id: String) -> int:
	if not has_effect(effect_id):
		return 0
	return int((_effects[effect_id] as Dictionary).get("stacks", 0))


func get_effect_remaining(effect_id: String) -> float:
	if not _effects.has(effect_id):
		return 0.0
	return maxf(0.0, float((_effects[effect_id] as Dictionary).get("remaining", 0.0)))


func is_stunned() -> bool:
	return has_effect("stun")


func is_invulnerable() -> bool:
	return has_effect("roll_invuln")


func get_active_effects() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for k in _effects.keys():
		out.append((_effects[k] as Dictionary).duplicate(true))
	return out


func tick(delta: float, health: HealthComp = null) -> Dictionary:
	if delta <= 0.0:
		return {"damage_taken": 0, "ticks": [], "expired": []}
	active_skill_cooldown = maxf(0.0, active_skill_cooldown - delta)

	var total_dmg := 0
	var tick_events: Array[Dictionary] = []
	var expired_ids: Array[String] = []

	for eid_v in _effects.keys().duplicate():
		var eid := str(eid_v)
		var eff := _effects[eid] as Dictionary
		var step_dt := minf(delta, float(eff["remaining"]))
		eff["remaining"] = float(eff["remaining"]) - delta

		# Exact TickEffect::Update (RVA 0x5DF1B30) accumulator loop
		var period := float(eff["tick_period"])
		var base_dmg := int(eff["tick_damage"])
		if period > 0.0 and base_dmg > 0:
			var el := float(eff["elapsed"]) + step_dt
			while el >= period:
				el -= period
				var dmg := base_dmg * int(eff["stacks"])
				var dealt := dmg
				if health != null and health.is_alive() and not is_invulnerable():
					dealt = health.apply_damage(dmg, 0.0, false, null, true)
				elif is_invulnerable():
					dealt = 0
				total_dmg += dealt
				tick_events.append({"id": eid, "damage": dealt, "stacks": int(eff["stacks"])})
			eff["elapsed"] = el

		if float(eff["remaining"]) <= 0.0:
			_effects.erase(eid)
			expired_ids.append(eid)
		else:
			_effects[eid] = eff

	return {
		"damage_taken": total_dmg,
		"ticks": tick_events,
		"expired": expired_ids,
	}


static func compute_riot_shield_damage(
	raw_damage: int,
	defender_pos: Vector3,
	defender_forward: Vector3,
	attacker_pos: Vector3,
	shield_equipped: bool = true
) -> Dictionary:
	# Exact ShieldArmedCharacterExtension::OnHit (RVA 0x4BD0E40): frontal hemisphere dot > 0 blocks hit!
	if not shield_equipped or raw_damage <= 0:
		return {"blocked": false, "damage": maxi(0, raw_damage), "mitigated": 0, "sfx": ""}
	var to_attacker := attacker_pos - defender_pos
	to_attacker.y = 0.0
	var fwd := Vector3(defender_forward.x, 0.0, defender_forward.z)
	if to_attacker.length_squared() < 0.0001 or fwd.length_squared() < 0.0001:
		return {"blocked": false, "damage": raw_damage, "mitigated": 0, "sfx": ""}
	var dot_val := to_attacker.normalized().dot(fwd.normalized())
	if dot_val > 0.0:
		var reduced := maxi(1, int(round(float(raw_damage) * (1.0 - RIOT_SHIELD_BLOCK_RATIO))))
		return {
			"blocked": true,
			"damage": reduced,
			"mitigated": raw_damage - reduced,
			"sfx": "sounds_police_station_shield_damage",
		}
	return {"blocked": false, "damage": raw_damage, "mitigated": 0, "sfx": ""}


func to_save_dict() -> Dictionary:
	var saved_choices: Array[String] = []
	for c in current_choices:
		saved_choices.append(str(c.get("id", "")))
	return {
		"perk_ranks": perk_ranks.duplicate(true),
		"current_choices": saved_choices,
		"equipped_active_skill": equipped_active_skill,
		"active_skill_cooldown": active_skill_cooldown,
		"pending_perk_points": pending_perk_points,
		"effects": _effects.duplicate(true),
	}


func from_save_dict(d: Dictionary) -> void:
	perk_ranks.clear()
	var pr: Variant = d.get("perk_ranks", {})
	if pr is Dictionary:
		for k in (pr as Dictionary).keys():
			var pid := str(k)
			if PERK_DEFS.has(pid):
				var max_r := int((PERK_DEFS[pid] as Dictionary)["max_rank"])
				perk_ranks[pid] = clampi(int((pr as Dictionary)[k]), 0, max_r)
	equipped_active_skill = str(d.get("equipped_active_skill", ""))
	if not equipped_active_skill.is_empty() and get_perk_rank(equipped_active_skill) <= 0:
		equipped_active_skill = ""
	active_skill_cooldown = maxf(0.0, float(d.get("active_skill_cooldown", 0.0)))
	pending_perk_points = maxi(0, int(d.get("pending_perk_points", 0)))

	current_choices.clear()
	var sc: Variant = d.get("current_choices", [])
	if sc is Array:
		for pid_v in (sc as Array):
			var pid := str(pid_v)
			if PERK_DEFS.has(pid) and not is_perk_maxed(pid):
				var def := get_perk_def(pid)
				def["current_rank"] = get_perk_rank(pid)
				def["next_rank"] = get_perk_rank(pid) + 1
				current_choices.append(def)

	_effects.clear()
	var ef: Variant = d.get("effects", {})
	if ef is Dictionary:
		for k in (ef as Dictionary).keys():
			if EFFECT_DEFS.has(str(k)) and (ef as Dictionary)[k] is Dictionary:
				_effects[str(k)] = ((ef as Dictionary)[k] as Dictionary).duplicate(true)

	if has_extra_pocket():
		WorldState.extra_pocket_unlocked = true
