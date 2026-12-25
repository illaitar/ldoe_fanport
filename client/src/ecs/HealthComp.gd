class_name HealthComp
extends Node
## Modular entity health & armor damage mitigation component.

signal hp_changed(hp: int, max_hp: int)
signal damaged(amount: int, is_crit: bool, attacker: Node)
signal healed(amount: int)
signal died(killer: Node)

@export var max_hp: int = 100
var max_hp_cap: int = -1
var hp: int = 100
var dead: bool = false
var invulnerable: bool = false


func _ready() -> void:
	hp = clampi(hp, 0, max_hp)


func reset(new_max_hp: int = -1) -> void:
	max_hp_cap = -1
	if new_max_hp > 0:
		max_hp = new_max_hp
	hp = max_hp
	dead = false
	hp_changed.emit(hp, max_hp)


static func bankers_round(v: float) -> int:
	# Exact C# Math.Round (IEEE-754 round half-to-even) verified in libil2cpp.so:
	# WeaponAttackLocationAction`1::CalculateDamage (RVA 0x7F45C9C, 0x7F49F28..0x7F49F98)
	# and AttackHelper::ApplyArmorReduction (RVA 0x451ACE0, 0x451EF08..0x451EF74).
	if v >= 0.0:
		var fl := floorf(v)
		var frac := v - fl
		if absf(frac - 0.5) < 1e-6:
			var n := int(fl)
			return n if (n % 2) == 0 else (n + 1)
		return int(floorf(v + 0.5))
	var cl := ceilf(v)
	var nfrac := v - cl
	if absf(nfrac + 0.5) < 1e-6:
		var nn := int(cl)
		return nn if (nn % 2) == 0 else (nn - 1)
	return int(ceilf(v - 0.5))


static func calculate_weapon_damage(
	weapon_damage: float,
	target_armor: float,
	armor_penetration: float = 0.0,
	damage_modifier: float = 1.0,
	is_crit: bool = false,
	crit_multiplier: float = 1.5,
	use_mercenary_formula: bool = false
) -> int:
	# Exact libil2cpp.so WeaponAttackLocationAction`1::CalculateDamage (RVA 0x7F45C9C)
	# and GetDamageModifier (RVA 0x7F45FC8) order of operations:
	# 1. effArmor = (1.0 - armorPen) * targetArmor
	# 2. reduction = UseMercenaryFormula ? effArmor / (5*weaponDamage + effArmor)
	#                                    : (0.06 * effArmor) / (1.0 + 0.06 * effArmor)
	# 3. dmg = weaponDamage * (1.0 - reduction)
	# 4. dmg = GetWeaponDamageWithModifier(dmg)  (RVA 0x5E48D44, post-armor!)
	# 5. if critical: dmg *= critMultiplier      (post-armor & post-modifier!)
	# 6. clamp >= 1.0 and round via IEEE-754 Banker's Rounding (half-to-even).
	if weapon_damage <= 0.0:
		return 0
	var eff_armor := maxf(0.0, (1.0 - clampf(armor_penetration, 0.0, 1.0)) * target_armor)
	var reduction := 0.0
	if use_mercenary_formula:
		var denom := 5.0 * weapon_damage + eff_armor
		reduction = eff_armor / denom if denom > 0.0 else 0.0
	else:
		var x := 0.06 * eff_armor
		reduction = x / (1.0 + x)
	var dmg := weapon_damage * (1.0 - reduction)
	dmg *= maxf(0.0, damage_modifier)
	if is_crit:
		dmg *= maxf(1.0, crit_multiplier)
	if dmg < 1.0:
		dmg = 1.0
	return maxi(1, bankers_round(dmg))


static func compute_armor_mitigated(raw_damage: float, armor: float, armor_penetration: float = 0.0) -> int:
	return calculate_weapon_damage(raw_damage, armor, armor_penetration, 1.0, false, 1.0, false)


static func compute_mercenary_armor_mitigated(raw_damage: float, armor: float, armor_penetration: float = 0.0) -> int:
	return calculate_weapon_damage(raw_damage, armor, armor_penetration, 1.0, false, 1.0, true)


static func compute_boss_armor_mitigated(raw_damage: float, armor: float, armor_penetration: float = 0.0) -> int:
	return compute_mercenary_armor_mitigated(raw_damage, armor, armor_penetration)


func apply_damage(
	raw_amount: int,
	armor: float = 0.0,
	is_crit: bool = false,
	attacker: Node = null,
	ignore_armor: bool = false,
	armor_penetration: float = 0.0,
	damage_modifier: float = 1.0,
	crit_multiplier: float = 1.0,
	use_mercenary_formula: bool = false
) -> int:
	if dead or invulnerable or raw_amount <= 0:
		return 0
	var final_dmg := 0
	if ignore_armor:
		var flat := float(raw_amount) * maxf(0.0, damage_modifier)
		if is_crit and crit_multiplier > 1.0:
			flat *= crit_multiplier
		final_dmg = maxi(1, bankers_round(flat))
	else:
		final_dmg = calculate_weapon_damage(
			float(raw_amount),
			armor,
			armor_penetration,
			damage_modifier,
			is_crit and crit_multiplier > 1.0,
			crit_multiplier if crit_multiplier > 1.0 else 1.0,
			use_mercenary_formula
		)
	hp = maxi(0, hp - final_dmg)
	hp_changed.emit(hp, max_hp)
	damaged.emit(final_dmg, is_crit, attacker)
	if hp <= 0 and not dead:
		dead = true
		died.emit(attacker)
	return final_dmg


func heal(amount: int) -> int:
	if dead or amount <= 0:
		return 0
	var before := hp
	hp = mini(max_hp, hp + amount)
	var gained := hp - before
	if gained > 0:
		hp_changed.emit(hp, max_hp)
		healed.emit(gained)
	return gained


func is_alive() -> bool:
	return not dead and hp > 0
