class_name StatusComp
extends Node
## Survival needs (hunger, thirst, cold/hypothermia, smell/hygiene) matching LDOE ColdStatusChecker & BunkerShower.

signal needs_changed(hunger: float, thirst: float, cold: float)
signal smell_changed(smell: float, stinky: bool)

var hunger: float = 100.0
var thirst: float = 100.0
var cold: float = 0.0
var smell: float = 0.0
var is_freezing: bool = false

var _starve_accum: float = 0.0
var _cold_accum: float = 0.0
var _stink_warned: bool = false


func tick(delta: float, health: HealthComp, is_cold_zone: bool = false, cold_resist: float = 0.0, is_running: bool = true) -> void:
	# Exact CharacterModel.ResetConsumableRunningState (RVA 0x5E43180): pause needs on Global Map or dead!
	if not is_running or health == null or not health.is_alive():
		return
	var prev_h := int(hunger)
	var prev_t := int(thirst)
	var prev_c := int(cold)
	hunger = maxf(0.0, hunger - delta * 0.045)
	thirst = maxf(0.0, thirst - delta * 0.075)
	var stink_mult := WorldState.perks.get_noise_stink_multiplier() if WorldState.perks != null else 1.0
	smell = minf(100.0, smell + delta * 0.012 * stink_mult)
	# Continuous warmth scaling against armor cold_resist (CharacterImpactSystem RVA 0x5E59424)
	var resist := clampf(cold_resist, 0.0, 1.0)
	if is_cold_zone and resist < 0.85:
		cold = minf(100.0, cold + delta * 2.6 * (1.0 - resist))
	else:
		cold = maxf(0.0, cold - delta * 4.5)
	is_freezing = cold >= 75.0
	if int(hunger) != prev_h or int(thirst) != prev_t or int(cold) != prev_c:
		needs_changed.emit(hunger, thirst, cold)
	if smell >= 100.0 and not _stink_warned:
		_stink_warned = true
		smell_changed.emit(smell, true)
		EventBus.toast_requested.emit("От вас пахнет! Зомби чуют вас издалека — примите душ.")
	# Exact ConsumableSystem (RVA 0x5B5F448, rate=0.5f -> 2.0s period, single hit for hunger OR thirst)
	if hunger <= 0.0 or thirst <= 0.0:
		_starve_accum += delta
		if _starve_accum >= 2.0:
			_starve_accum = 0.0
			health.apply_damage(2, 0.0, false, null, true)
	else:
		_starve_accum = 0.0
	# Independent Cold DoT timer (HitSource.Cold)
	if is_freezing:
		_cold_accum += delta
		if _cold_accum >= 2.0:
			_cold_accum = 0.0
			health.apply_damage(2, 0.0, false, null, true)
			EventBus.floating_delta_requested.emit("ЗАМЕРЗАНИЕ -2", true)
	else:
		_cold_accum = 0.0


func eat(amount: float) -> void:
	hunger = minf(100.0, hunger + amount)
	needs_changed.emit(hunger, thirst, cold)


func drink(amount: float) -> void:
	thirst = minf(100.0, thirst + amount)
	needs_changed.emit(hunger, thirst, cold)


func add_smell(amount: float) -> void:
	var prev_stinky := is_stinky()
	smell = clampf(smell + amount, 0.0, 100.0)
	if is_stinky() and not prev_stinky:
		_stink_warned = true
		EventBus.toast_requested.emit("Вы запачканы кислотой! Зомби будут замечать вас в скрытности.")
	smell_changed.emit(smell, is_stinky())


func wash_clean() -> void:
	smell = 0.0
	_stink_warned = false
	smell_changed.emit(0.0, false)


func is_stinky() -> bool:
	# Exact decompiled CleanlinessStatusChecker.CheckTrigger (RVA 0x4bdeed0): triggers at Cleanliness >= Maximum (100)!
	return smell >= 100.0


func serialize() -> Dictionary:
	return {"hunger": hunger, "thirst": thirst, "cold": cold, "smell": smell}


func deserialize(d: Dictionary) -> void:
	hunger = float(d.get("hunger", 100.0))
	thirst = float(d.get("thirst", 100.0))
	cold = float(d.get("cold", 0.0))
	smell = float(d.get("smell", 0.0))
	_stink_warned = smell >= 100.0
	needs_changed.emit(hunger, thirst, cold)
