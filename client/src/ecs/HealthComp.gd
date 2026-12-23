class_name HealthComp
extends Node
## Modular entity health & armor damage mitigation component.

signal hp_changed(hp: int, max_hp: int)
signal damaged(amount: int, is_crit: bool, attacker: Node)
signal healed(amount: int)
signal died(killer: Node)

@export var max_hp: int = 100
var hp: int = 100
var dead: bool = false
var invulnerable: bool = false


func _ready() -> void:
	hp = clampi(hp, 0, max_hp)


func reset(new_max_hp: int = -1) -> void:
	if new_max_hp > 0:
		max_hp = new_max_hp
	hp = max_hp
	dead = false
	hp_changed.emit(hp, max_hp)


static func compute_armor_mitigated(raw_damage: float, armor: float, armor_penetration: float = 0.0) -> int:
	# Exact decompiled LDoE libil2cpp.so AttackHelper.ApplyArmorReduction (RVA 0x451ACE0):
	# effArmor = (1.0 - armorPenetration) * armor
	# reduction = (0.06 * effArmor) / (1.0 + 0.06 * effArmor)
	# final = max(1, Round(rawDamage * (1.0 - reduction)))
	if raw_damage <= 0.0:
		return 0
	var eff_armor := maxf(0.0, (1.0 - clampf(armor_penetration, 0.0, 1.0)) * armor)
	var x := eff_armor * 0.06
	var reduction := x / (1.0 + x)
	var mitigated := raw_damage * (1.0 - reduction)
	return maxi(1, int(round(mitigated)))


static func compute_boss_armor_mitigated(raw_damage: float, armor: float) -> int:
	# Exact decompiled WeaponAttackLocationAction`1::GetDamageModifier (RVA 0x7F45FC8) boss branch:
	# reduction = armor / (5.0 * rawDamage + armor)
	if raw_damage <= 0.0:
		return 0
	var a := maxf(0.0, armor)
	var reduction := a / (5.0 * raw_damage + a)
	return maxi(1, int(round(raw_damage * (1.0 - reduction))))


func apply_damage(raw_amount: int, armor: float = 0.0, is_crit: bool = false, attacker: Node = null, ignore_armor: bool = false, armor_penetration: float = 0.0) -> int:
	if dead or invulnerable or raw_amount <= 0:
		return 0
	var final_dmg := raw_amount if ignore_armor else compute_armor_mitigated(float(raw_amount), armor, armor_penetration)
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
