class_name DogKennelSystem
extends RefCounted

signal kennel_changed()
signal dog_grew_up(dog: Dictionary)
signal dogs_bred(child: Dictionary, ranked_up: bool)
signal true_friend_changed(dog_id: String)

# Verified IL2CPP RVAs (LDoE 1.55.2 libil2cpp.so):
#   PetWorkbench::AddChildPet      RVA 0x5E8EFE8
#   PetWorkbench::AddPet           RVA 0x5E8F8C0
#   PetWorkbench::UpdateFeedTime   RVA 0x5E8FDB8
#   PetWorkbench::UpgradeChildPet  RVA 0x5E8FEEC
#   PetWorkbench::CouplePets       RVA 0x5E91310
#   PetWorkbench::Feed             RVA 0x5E92174
#   DogPerksSource::IsFed          RVA 0x5DE0110 (dog_enclosure_feed_ts > now)
#   DogPerksSource::AddActive      RVA 0x5DE07C4
#   BreedChecker::OnCheck          RVA 0x604D85C

const PUPPY_GROWTH_SECONDS: float = 24.0 * 3600.0
const MAX_KENNEL_DOGS: int = 24
const MAX_ACTIVE_SLOTS: int = 3
const MAX_FEEDER_HOURS: float = 48.0
const MIN_RANK: int = 1
const MAX_RANK: int = 4

const FOOD_HOURS_PER_ITEM := {
	"raw_meat": 0.8333333,
	"raw_turkey": 2.5,
	"dry_food": 12.0,
}

const FOOD_LABELS := {
	"raw_meat": "Сырое мясо (+50 мин)",
	"raw_turkey": "Тушка индейки (+2.5 ч)",
	"dry_food": "Сухой корм (+12 ч)",
}

const RANK_ROMAN := {
	1: "I",
	2: "II",
	3: "III",
	4: "IV",
}

const RANK_UP_CHANCES := {
	1: 1.00,
	2: 0.40,
	3: 0.25,
	4: 0.00,
}

const TRUE_FRIEND_ROLL_CHANCE: float = 0.25
const TRUE_FRIEND_RANK4_BREED_CHANCE: float = 0.35

const BREEDS := {
	"shepherd": {
		"id": "shepherd",
		"name": "Овчарка",
		"adult_mesh": "shepherd_1",
		"puppy_mesh": "Puppy",
		"adult_mat": "dog",
		"adult_tex": "dog_black_brown",
		"puppy_tex": "Puppy1",
		"adult_sprite": "adult_sable",
		"puppy_sprite": "puppy_black",
		"base_bite_damage": 5,
		"bark_sfx": "sounds_dog_bark1",
	},
	"husky": {
		"id": "husky",
		"name": "Хаски",
		"adult_mesh": "husky_1",
		"puppy_mesh": "PuppyHusky",
		"adult_mat": "dog_hasky",
		"adult_tex": "Husky_Grey",
		"puppy_tex": "Puppy_husky1",
		"adult_sprite": "husky_adult_grey",
		"puppy_sprite": "husky_puppy_grey",
		"base_bite_damage": 5,
		"bark_sfx": "sounds_dog_bark2",
	},
	"corgi": {
		"id": "corgi",
		"name": "Корги",
		"adult_mesh": "Corgi",
		"puppy_mesh": "PuppyCorgi",
		"adult_mat": "dog",
		"adult_tex": "Corgi_main",
		"puppy_tex": "Corgi_puppy",
		"adult_sprite": "corgi_adult",
		"puppy_sprite": "corgi_puppy",
		"base_bite_damage": 4,
		"bark_sfx": "sounds_puppy_voice6_bark",
	},
}

const TRAIT_DEFS := {
	"well_stocked": {
		"id": "well_stocked",
		"rank": 1,
		"name": "Запасливый",
		"desc": "Увеличивает получаемый опыт.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "xp_bonus",
		"icon": "Icon_Perk_Explorer",
	},
	"hunter": {
		"id": "hunter",
		"rank": 1,
		"name": "Охотник",
		"desc": "Повышает шанс встретить редких животных.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "hunter_bonus",
		"icon": "Icon_Meat",
	},
	"bloodhound": {
		"id": "bloodhound",
		"rank": 2,
		"name": "Острый нюх",
		"desc": "Повышает шанс найти редкие предметы.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "bloodhound_bonus",
		"icon": "Icon_Perk_Additional_Loot",
	},
	"careful": {
		"id": "careful",
		"rank": 2,
		"name": "Бережливый",
		"desc": "Бонус к монетам и прочности снаряжения.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "careful_bonus",
		"icon": "Icon_Perk_Weapon_Durability",
	},
	"leader": {
		"id": "leader",
		"rank": 3,
		"name": "Вожак",
		"desc": "Увеличивает урон атак выжившего и компаньона.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "damage_bonus",
		"icon": "Icon_Leader",
	},
	"witty": {
		"id": "witty",
		"rank": 3,
		"name": "Смышлёный",
		"desc": "Дополнительно увеличивает получаемый опыт.",
		"min_pct": 1.0,
		"max_pct": 5.0,
		"stat": "xp_bonus",
		"icon": "Icon_Perk_Full_Fed_Damage",
	},
	"true_friend": {
		"id": "true_friend",
		"rank": 4,
		"name": "Верный друг",
		"desc": "Собака сопровождает вас в локациях, атакует врагов и приносит запертые ящики.",
		"min_pct": 100.0,
		"max_pct": 100.0,
		"stat": "true_friend",
		"icon": "Icon_WithDog",
	},
	"expert_hunter": {
		"id": "expert_hunter",
		"rank": 4,
		"name": "Мастер-охотник",
		"desc": "Существенно повышает шанс редкой добычи и трофеев.",
		"min_pct": 3.0,
		"max_pct": 8.0,
		"stat": "hunter_bonus",
		"icon": "Icon_Dog_Search_Loot",
	},
}

const TRAITS_BY_RANK := {
	1: ["well_stocked", "hunter"],
	2: ["bloodhound", "careful"],
	3: ["leader", "witty"],
	4: ["true_friend", "expert_hunter"],
}

const DEFAULT_MALE_NAMES := ["Рекс", "Байкал", "Вольт", "Гром", "Тайфун", "Макс", "Бой", "Шериф"]
const DEFAULT_FEMALE_NAMES := ["Альфа", "Нора", "Вьюга", "Лада", "Гера", "Искра", "Луна", "Зара"]

var dogs: Dictionary = {}
var active_slot_ids: Array[String] = []
var companion_dog_id: String = ""
var food_hours: float = 0.0
var dry_food_boost_active: bool = false
var next_seq: int = 1
var last_update_unix: int = 0


func _init() -> void:
	last_update_unix = int(Time.get_unix_time_from_system())


func is_fed() -> bool:
	return food_hours > 0.0001


func get_food_hours() -> float:
	return maxf(0.0, food_hours)


func get_food_time_str() -> String:
	var total_sec := int(round(maxf(0.0, food_hours) * 3600.0))
	var h := total_sec / 3600
	var m := (total_sec % 3600) / 60
	return "%02d:%02d" % [h, m]


func add_food_hours(hours: float, is_dry_food: bool = false) -> float:
	if hours <= 0.0:
		return food_hours
	food_hours = minf(MAX_FEEDER_HOURS, food_hours + hours)
	if is_dry_food:
		dry_food_boost_active = true
	kennel_changed.emit()
	return food_hours


func feed_from_inventory(item_id: String, inv: InventoryComp, count: int = 1) -> Dictionary:
	if not FOOD_HOURS_PER_ITEM.has(item_id):
		return {"ok": false, "reason": "Неподходящий корм для собак.", "hours_added": 0.0}
	if inv == null or count <= 0:
		return {"ok": false, "reason": "Нет инвентаря или неверное количество.", "hours_added": 0.0}
	var have := inv.count_item(item_id)
	if have <= 0:
		return {"ok": false, "reason": "В инвентаре нет выбранного корма.", "hours_added": 0.0}
	var use_cnt := mini(have, count)
	var per_item := float(FOOD_HOURS_PER_ITEM[item_id])
	var room := maxf(0.0, MAX_FEEDER_HOURS - food_hours)
	if room <= 0.001:
		return {"ok": false, "reason": "Кормушка вольера уже полна.", "hours_added": 0.0}
	inv.remove_item(item_id, use_cnt)
	var added := minf(room, per_item * float(use_cnt))
	food_hours = minf(MAX_FEEDER_HOURS, food_hours + added)
	if item_id == "dry_food":
		dry_food_boost_active = true
	AudioHub.play_sfx("sounds_dog_chewing", -3.0)
	kennel_changed.emit()
	return {"ok": true, "hours_added": added, "food_hours": food_hours, "used_count": use_cnt}


func adopt_puppy(
	breed: String = "shepherd",
	gender: String = "",
	rank: int = 1,
	custom_name: String = "",
	rng: RandomNumberGenerator = null,
	force_true_friend: bool = false
) -> Dictionary:
	if dogs.size() >= MAX_KENNEL_DOGS:
		return {}
	var r := rng if rng != null else _make_rng()
	var br := breed if BREEDS.has(breed) else "shepherd"
	var gen := gender.to_lower()
	if gen != "male" and gen != "female":
		gen = "male" if r.randf() < 0.5 else "female"
	var rk := clampi(rank, MIN_RANK, MAX_RANK)
	var dog_id := "dog_%04d" % next_seq
	next_seq += 1
	var nm := custom_name
	if nm.is_empty():
		var pool: Array = DEFAULT_MALE_NAMES if gen == "male" else DEFAULT_FEMALE_NAMES
		nm = str(pool[(next_seq - 2) % pool.size()])
	var traits := _roll_traits_for_rank(rk, r, force_true_friend, false)
	var dog := {
		"id": dog_id,
		"name": nm,
		"breed": br,
		"gender": gen,
		"rank": rk,
		"is_adult": false,
		"growth_sec": 0.0,
		"traits": traits,
	}
	dogs[dog_id] = dog
	AudioHub.play_sfx("sounds_puppy_voice1", -4.0)
	kennel_changed.emit()
	return dog.duplicate(true)


func _make_rng() -> RandomNumberGenerator:
	var r := RandomNumberGenerator.new()
	r.randomize()
	return r


func _roll_traits_for_rank(
	rank: int,
	rng: RandomNumberGenerator,
	force_true_friend: bool = false,
	rank4_reroll_bonus: bool = false
) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for tier in range(1, clampi(rank, MIN_RANK, MAX_RANK) + 1):
		var chosen_id := ""
		if tier == 4:
			var tf_chance := TRUE_FRIEND_RANK4_BREED_CHANCE if rank4_reroll_bonus else TRUE_FRIEND_ROLL_CHANCE
			if dry_food_boost_active:
				tf_chance = minf(0.85, tf_chance + 0.15)
			if force_true_friend or rng.randf() < tf_chance:
				chosen_id = "true_friend"
			else:
				chosen_id = "expert_hunter"
		else:
			var tier_pool: Array = TRAITS_BY_RANK[tier]
			chosen_id = str(tier_pool[rng.randi() % tier_pool.size()])
		var tdef := TRAIT_DEFS[chosen_id] as Dictionary
		var val := float(tdef["max_pct"])
		if chosen_id != "true_friend":
			var mn := int(round(float(tdef["min_pct"])))
			var mx := int(round(float(tdef["max_pct"])))
			val = float(rng.randi_range(mn, mx))
		out.append({
			"id": chosen_id,
			"rank": tier,
			"value_pct": val,
		})
	return out


func tick(delta_seconds: float) -> Dictionary:
	var dt := maxf(0.0, delta_seconds)
	var grown_ids: Array[String] = []
	if dt <= 0.0:
		return {"grown_ids": grown_ids, "food_hours_left": food_hours, "fed_seconds": 0.0}

	var available_fed_sec := maxf(0.0, food_hours * 3600.0)
	var fed_sec := minf(dt, available_fed_sec)
	if fed_sec > 0.0:
		food_hours = maxf(0.0, food_hours - (fed_sec / 3600.0))
		if food_hours <= 0.0001:
			food_hours = 0.0
			dry_food_boost_active = false
		for did in dogs.keys():
			var d := dogs[did] as Dictionary
			if bool(d.get("is_adult", false)):
				continue
			var g := float(d.get("growth_sec", 0.0)) + fed_sec
			if g >= PUPPY_GROWTH_SECONDS:
				d["growth_sec"] = PUPPY_GROWTH_SECONDS
				d["is_adult"] = true
				dogs[did] = d
				grown_ids.append(str(did))
				dog_grew_up.emit(d.duplicate(true))
			else:
				d["growth_sec"] = g
				dogs[did] = d
		kennel_changed.emit()

	last_update_unix = int(Time.get_unix_time_from_system())
	return {"grown_ids": grown_ids, "food_hours_left": food_hours, "fed_seconds": fed_sec}


func fast_forward_hours(hours: float) -> Dictionary:
	return tick(maxf(0.0, hours) * 3600.0)


func can_breed(id_a: String, id_b: String) -> Dictionary:
	if id_a.is_empty() or id_b.is_empty() or id_a == id_b:
		return {"ok": false, "reason": "Выберите двух разных собак."}
	if not dogs.has(id_a) or not dogs.has(id_b):
		return {"ok": false, "reason": "Собака не найдена в вольере."}
	var da := dogs[id_a] as Dictionary
	var db := dogs[id_b] as Dictionary
	if not bool(da.get("is_adult", false)) or not bool(db.get("is_adult", false)):
		return {"ok": false, "reason": "Скрещивать можно только взрослых собак."}
	if str(da.get("gender", "")) == str(db.get("gender", "")):
		return {"ok": false, "reason": "Нужны самец (♂) и самка (♀)."}
	if int(da.get("rank", 1)) != int(db.get("rank", 1)):
		return {"ok": false, "reason": "Собаки должны быть одного ранга."}
	if str(da.get("breed", "")) != str(db.get("breed", "")):
		return {"ok": false, "reason": "Скрещивание доступно только для одной породы."}
	var rk := int(da.get("rank", 1))
	var chance := float(RANK_UP_CHANCES.get(rk, 0.0))
	if dry_food_boost_active and rk < MAX_RANK:
		chance = minf(1.0, chance + 0.15)
	return {"ok": true, "reason": "", "rank": rk, "rank_up_chance": chance}


func breed_dogs(
	id_a: String,
	id_b: String,
	rng: RandomNumberGenerator = null,
	force_rank_up: int = -1,
	force_true_friend: bool = false,
	keep_parent_traits_id: String = ""
) -> Dictionary:
	var chk := can_breed(id_a, id_b)
	if not bool(chk["ok"]):
		return {"ok": false, "reason": str(chk["reason"]), "puppy": {}, "ranked_up": false}

	var r := rng if rng != null else _make_rng()
	var da := (dogs[id_a] as Dictionary).duplicate(true)
	var db := (dogs[id_b] as Dictionary).duplicate(true)
	var old_rank := int(da["rank"])
	var breed := str(da["breed"])
	var chance := float(chk["rank_up_chance"])
	var ranked_up := false
	var new_rank := old_rank
	if old_rank < MAX_RANK:
		if force_rank_up == 1:
			ranked_up = true
		elif force_rank_up == 0:
			ranked_up = false
		else:
			ranked_up = (r.randf() <= chance)
		if ranked_up:
			new_rank = old_rank + 1

	var inherited_traits: Array[Dictionary] = []
	if keep_parent_traits_id == id_a:
		inherited_traits = _dup_traits(da.get("traits", []) as Array)
	elif keep_parent_traits_id == id_b:
		inherited_traits = _dup_traits(db.get("traits", []) as Array)

	# Consume parents just like LDoE PetWorkbench::CouplePets (RVA 0x5E91310)
	_remove_dog_internal(id_a)
	_remove_dog_internal(id_b)

	var gen := "male" if r.randf() < 0.5 else "female"
	var dog_id := "dog_%04d" % next_seq
	next_seq += 1
	var pool: Array = DEFAULT_MALE_NAMES if gen == "male" else DEFAULT_FEMALE_NAMES
	var nm := str(pool[(next_seq - 2) % pool.size()])
	var traits := _roll_traits_for_rank(new_rank, r, force_true_friend, old_rank == MAX_RANK)
	if not inherited_traits.is_empty():
		for i in range(mini(inherited_traits.size(), traits.size())):
			if i < old_rank:
				traits[i] = inherited_traits[i]

	var child := {
		"id": dog_id,
		"name": nm,
		"breed": breed,
		"gender": gen,
		"rank": new_rank,
		"is_adult": false,
		"growth_sec": 0.0,
		"traits": traits,
	}
	dogs[dog_id] = child
	AudioHub.play_sfx("sounds_puppy_voice6_bark", -3.0)
	dogs_bred.emit(child.duplicate(true), ranked_up)
	kennel_changed.emit()
	return {
		"ok": true,
		"reason": "",
		"puppy": child.duplicate(true),
		"ranked_up": ranked_up,
		"old_rank": old_rank,
		"new_rank": new_rank,
	}


func _dup_traits(arr: Array) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for t in arr:
		if t is Dictionary:
			out.append((t as Dictionary).duplicate(true))
	return out


func _remove_dog_internal(dog_id: String) -> void:
	dogs.erase(dog_id)
	active_slot_ids.erase(dog_id)
	if companion_dog_id == dog_id:
		companion_dog_id = ""
		true_friend_changed.emit("")


func remove_dog(dog_id: String) -> bool:
	if not dogs.has(dog_id):
		return false
	_remove_dog_internal(dog_id)
	kennel_changed.emit()
	return true


func set_dog_active(dog_id: String, active: bool) -> Dictionary:
	if not dogs.has(dog_id):
		return {"ok": false, "reason": "Собака не найдена."}
	var d := dogs[dog_id] as Dictionary
	if active:
		if not bool(d.get("is_adult", false)):
			return {"ok": false, "reason": "Щенка нельзя назначить в активный слот."}
		if active_slot_ids.has(dog_id):
			return {"ok": true, "reason": ""}
		if active_slot_ids.size() >= MAX_ACTIVE_SLOTS:
			return {"ok": false, "reason": "Все активные слоты вольера (%d/%d) заняты." % [active_slot_ids.size(), MAX_ACTIVE_SLOTS]}
		active_slot_ids.append(dog_id)
	else:
		active_slot_ids.erase(dog_id)
	kennel_changed.emit()
	return {"ok": true, "reason": ""}


func dog_has_trait(dog: Dictionary, trait_id: String) -> bool:
	for t in (dog.get("traits", []) as Array):
		if t is Dictionary and str((t as Dictionary).get("id", "")) == trait_id:
			return true
	return false


func set_true_friend_companion(dog_id: String) -> Dictionary:
	if dog_id.is_empty():
		companion_dog_id = ""
		true_friend_changed.emit("")
		kennel_changed.emit()
		return {"ok": true, "reason": ""}
	if not dogs.has(dog_id):
		return {"ok": false, "reason": "Собака не найдена."}
	var d := dogs[dog_id] as Dictionary
	if not bool(d.get("is_adult", false)):
		return {"ok": false, "reason": "Компаньон должен быть взрослой собакой."}
	if not dog_has_trait(d, "true_friend"):
		return {"ok": false, "reason": "У собаки нет навыка «Верный друг» (Ранг IV)."}
	companion_dog_id = dog_id
	AudioHub.play_sfx("sounds_dog_bark_once", -3.0)
	true_friend_changed.emit(companion_dog_id)
	kennel_changed.emit()
	return {"ok": true, "reason": ""}


func get_true_friend_dog() -> Dictionary:
	if not companion_dog_id.is_empty() and dogs.has(companion_dog_id):
		var c := dogs[companion_dog_id] as Dictionary
		if bool(c.get("is_adult", false)) and dog_has_trait(c, "true_friend"):
			return c.duplicate(true)
	for did in dogs.keys():
		var d := dogs[did] as Dictionary
		if bool(d.get("is_adult", false)) and dog_has_trait(d, "true_friend"):
			return d.duplicate(true)
	return {}


func get_equipped_companion_dog() -> Dictionary:
	if companion_dog_id.is_empty() or not dogs.has(companion_dog_id):
		return {}
	var d := dogs[companion_dog_id] as Dictionary
	if not bool(d.get("is_adult", false)) or not dog_has_trait(d, "true_friend"):
		return {}
	return d.duplicate(true)


func has_true_friend() -> bool:
	return not get_true_friend_dog().is_empty()


func has_equipped_true_friend() -> bool:
	return not get_equipped_companion_dog().is_empty()


func get_active_trait_bonuses() -> Dictionary:
	var out := {
		"fed": is_fed(),
		"bloodhound_bonus": 0.0,
		"damage_bonus": 0.0,
		"xp_bonus": 0.0,
		"hunter_bonus": 0.0,
		"careful_bonus": 0.0,
		"true_friend": has_true_friend(),
		"equipped_companion": has_equipped_true_friend(),
		"active_count": 0,
	}
	if not is_fed():
		return out

	var counted: Dictionary = {}
	for did in active_slot_ids:
		counted[did] = true
	if not companion_dog_id.is_empty():
		counted[companion_dog_id] = true

	var act_n := 0
	for did in counted.keys():
		if not dogs.has(did):
			continue
		var d := dogs[did] as Dictionary
		if not bool(d.get("is_adult", false)):
			continue
		act_n += 1
		for t_v in (d.get("traits", []) as Array):
			if not (t_v is Dictionary):
				continue
			var t := t_v as Dictionary
			var tid := str(t.get("id", ""))
			if not TRAIT_DEFS.has(tid):
				continue
			var stat_key := str((TRAIT_DEFS[tid] as Dictionary).get("stat", ""))
			if stat_key == "true_friend":
				continue
			var frac := float(t.get("value_pct", 0.0)) / 100.0
			if out.has(stat_key):
				out[stat_key] = float(out[stat_key]) + frac
	out["active_count"] = act_n
	return out


func get_bloodhound_bonus() -> float:
	return float(get_active_trait_bonuses()["bloodhound_bonus"])


func get_damage_bonus() -> float:
	return float(get_active_trait_bonuses()["damage_bonus"])


func get_xp_bonus() -> float:
	return float(get_active_trait_bonuses()["xp_bonus"])


func get_hunter_bonus() -> float:
	return float(get_active_trait_bonuses()["hunter_bonus"])


func get_careful_bonus() -> float:
	return float(get_active_trait_bonuses()["careful_bonus"])


func get_dog(dog_id: String) -> Dictionary:
	if not dogs.has(dog_id):
		return {}
	return (dogs[dog_id] as Dictionary).duplicate(true)


func get_all_dogs() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	var ids := dogs.keys()
	ids.sort()
	for did in ids:
		out.append((dogs[did] as Dictionary).duplicate(true))
	return out


func get_adults() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for d in get_all_dogs():
		if bool(d.get("is_adult", false)):
			out.append(d)
	return out


func get_puppies() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for d in get_all_dogs():
		if not bool(d.get("is_adult", false)):
			out.append(d)
	return out


func get_puppy_growth_ratio(dog: Dictionary) -> float:
	if bool(dog.get("is_adult", false)):
		return 1.0
	return clampf(float(dog.get("growth_sec", 0.0)) / PUPPY_GROWTH_SECONDS, 0.0, 1.0)


func format_dog_traits(dog: Dictionary) -> String:
	var parts: PackedStringArray = []
	for t_v in (dog.get("traits", []) as Array):
		if not (t_v is Dictionary):
			continue
		var t := t_v as Dictionary
		var tid := str(t.get("id", ""))
		var tdef := TRAIT_DEFS.get(tid, {}) as Dictionary
		var tname := str(tdef.get("name", tid))
		if tid == "true_friend":
			parts.append("★ " + tname)
		else:
			parts.append("%s +%d%%" % [tname, int(round(float(t.get("value_pct", 0.0))))])
	return ", ".join(parts)


static func spawn_home_kennel_prop(parent: Node3D, pos: Vector3, rot_y_deg: float = 0.0, on_interact: Callable = Callable()) -> Node3D:
	var root := StaticBody3D.new()
	root.name = "DogEnclosure"
	root.position = pos
	root.rotation_degrees.y = rot_y_deg
	root.collision_layer = 1
	root.collision_mask = 0

	var used_apk := false
	var kennel_pf := RigBuilder.build_prefab("dog_enclosure", true)
	if kennel_pf != null and kennel_pf.get_child_count() > 0:
		used_apk = true
		root.add_child(kennel_pf)
	else:
		if kennel_pf != null:
			kennel_pf.queue_free()
		var enc_mesh := AssetRegistry.get_mesh("Dog_Enclosure_Grade_1_Builder")
		if enc_mesh == null:
			enc_mesh = AssetRegistry.get_mesh("doghouse")
		var mi := MeshInstance3D.new()
		mi.name = "KennelMesh"
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		if enc_mesh != null:
			used_apk = true
			mi.mesh = enc_mesh
			var mat := MaterialFactory.get_material("Dog_Enclosure_Grade_1_Builder")
			if mat == null:
				mat = MaterialFactory.make_prop_material("Dog_Enclosure_Grade_1_Builder")
			if mat != null:
				for si in range(enc_mesh.get_surface_count()):
					mi.set_surface_override_material(si, mat)
		else:
			var box := BoxMesh.new()
			box.size = Vector3(3.6, 1.8, 3.6)
			mi.mesh = box
			mi.position = Vector3(0.0, 0.9, 0.0)
		root.add_child(mi)
	root.set_meta("used_apk_mesh", used_apk)

	var col := CollisionShape3D.new()
	var cbox := BoxShape3D.new()
	cbox.size = Vector3(3.8, 1.8, 3.8)
	col.shape = cbox
	col.position = Vector3(0.0, 0.9, 0.0)
	root.add_child(col)

	var ic := InteractableComp.new()
	ic.interact_id = "home_dog_enclosure"
	ic.interact_kind = "dog_kennel"
	ic.display_name = AssetRegistry.tr_i2("inventory_stack_view_buildingsite_dog_enclosure_name", "Вольер для собак")
	ic.radius = 3.2
	ic.ring_radius = 1.6
	ic.add_to_group("interactables")
	root.add_child(ic)
	if on_interact.is_valid():
		ic.interacted.connect(func(_actor: Node3D) -> void: on_interact.call())

	if parent != null:
		parent.add_child(root)
	return root


func to_save_dict() -> Dictionary:
	var dogs_copy: Dictionary = {}
	for k in dogs.keys():
		dogs_copy[str(k)] = (dogs[k] as Dictionary).duplicate(true)
	var slots_copy: Array[String] = []
	for sid in active_slot_ids:
		slots_copy.append(sid)
	return {
		"dogs": dogs_copy,
		"active_slot_ids": slots_copy,
		"companion_dog_id": companion_dog_id,
		"food_hours": food_hours,
		"dry_food_boost_active": dry_food_boost_active,
		"next_seq": next_seq,
		"last_update_unix": last_update_unix,
	}


func from_save_dict(d: Dictionary, apply_offline_catchup: bool = false) -> void:
	dogs.clear()
	active_slot_ids.clear()
	var in_dogs: Variant = d.get("dogs", {})
	if in_dogs is Dictionary:
		for k in (in_dogs as Dictionary).keys():
			var v: Variant = (in_dogs as Dictionary)[k]
			if v is Dictionary:
				dogs[str(k)] = (v as Dictionary).duplicate(true)
	var in_slots: Variant = d.get("active_slot_ids", [])
	if in_slots is Array:
		for s in (in_slots as Array):
			var sid := str(s)
			if dogs.has(sid) and not active_slot_ids.has(sid) and active_slot_ids.size() < MAX_ACTIVE_SLOTS:
				active_slot_ids.append(sid)
	companion_dog_id = str(d.get("companion_dog_id", ""))
	if not companion_dog_id.is_empty() and not dogs.has(companion_dog_id):
		companion_dog_id = ""
	food_hours = clampf(float(d.get("food_hours", 0.0)), 0.0, MAX_FEEDER_HOURS)
	dry_food_boost_active = bool(d.get("dry_food_boost_active", false))
	next_seq = maxi(1, int(d.get("next_seq", dogs.size() + 1)))
	last_update_unix = int(d.get("last_update_unix", int(Time.get_unix_time_from_system())))
	if apply_offline_catchup:
		var now_u := int(Time.get_unix_time_from_system())
		var dt := clampf(float(now_u - last_update_unix), 0.0, 72.0 * 3600.0)
		if dt > 1.0:
			tick(dt)
	kennel_changed.emit()
