class_name EquipmentComp
extends Node
## Modular survivor equipment slots (armor, backpack, weapon, quick slots 1 & 2) + derived stats.

signal changed()

const SLOTS := ["head", "torso", "legs", "feet", "backpack", "weapon", "quick_1", "quick_2"]

var equipped: Dictionary = {}


func _ready() -> void:
	for s in SLOTS:
		if not equipped.has(s):
			equipped[s] = {}


func get_slot(slot_name: String) -> Dictionary:
	return (equipped.get(slot_name, {}) as Dictionary).duplicate(true)


func set_slot(slot_name: String, data: Dictionary) -> void:
	if not SLOTS.has(slot_name):
		return
	equipped[slot_name] = {} if InventoryComp.is_slot_empty(data) else data.duplicate(true)
	changed.emit()


func get_weapon_def() -> Dictionary:
	var w := get_slot("weapon")
	if InventoryComp.is_slot_empty(w):
		return ConfigDB.get_fists_def()
	var def := ConfigDB.get_item(str(w["item_id"]))
	return def if not def.is_empty() else ConfigDB.get_fists_def()


static func get_weapon_attack_speed(wdef: Dictionary) -> float:
	var cd := float(wdef.get("cooldown", 0.0))
	if cd > 0.01:
		return 1.0 / cd
	return maxf(0.4, float(wdef.get("attack_speed", 1.2)))


func get_total_armor() -> float:
	var total := 0.0
	for s in ["head", "torso", "legs", "feet"]:
		var d := get_slot(s)
		if not InventoryComp.is_slot_empty(d):
			total += float(ConfigDB.get_item(str(d["item_id"])).get("armor", 0.0))
	return total


func get_cold_resist() -> float:
	var total := 0.0
	for s in ["head", "torso", "legs", "feet"]:
		var d := get_slot(s)
		if not InventoryComp.is_slot_empty(d):
			total += float(ConfigDB.get_item(str(d["item_id"])).get("cold_resist", 0.0))
	return clampf(total, 0.0, 0.90)


func get_bonus_slots() -> int:
	var bp := get_slot("backpack")
	if InventoryComp.is_slot_empty(bp):
		return 0
	return int(ConfigDB.get_item(str(bp["item_id"])).get("bonus_slots", 0))


func get_move_speed_bonus() -> float:
	var boots := get_slot("feet")
	if InventoryComp.is_slot_empty(boots):
		return 0.0
	return float(ConfigDB.get_item(str(boots["item_id"])).get("speed_bonus", 0.0))


func equip_from_inventory(inv: InventoryComp, inv_idx: int, target_slot: String = "") -> bool:
	var item := inv.get_slot(inv_idx)
	if InventoryComp.is_slot_empty(item):
		return false
	var def := ConfigDB.get_item(str(item["item_id"]))
	var slot_name := target_slot if not target_slot.is_empty() else str(def.get("equip_slot", def.get("slot", "")))
	if slot_name == "body" or slot_name == "chest":
		slot_name = "torso"
	elif slot_name == "quick_heal":
		slot_name = "quick_1"
	if slot_name.is_empty():
		var cat := str(def.get("category", def.get("type", "")))
		if cat == "weapon" or float(def.get("damage", 0)) > 0.0:
			slot_name = "weapon"
		elif cat == "consumable" or cat == "food" or cat == "heal":
			slot_name = "quick_1"
	if slot_name.is_empty() or not SLOTS.has(slot_name):
		return false
	var prev := get_slot(slot_name)
	equipped[slot_name] = item
	inv.set_slot(inv_idx, prev)
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS + get_bonus_slots())
	changed.emit()
	return true


func unequip_to_inventory(inv: InventoryComp, slot_name: String) -> bool:
	var cur := get_slot(slot_name)
	if InventoryComp.is_slot_empty(cur):
		return false
	var added := inv.add_item(str(cur["item_id"]), int(cur["count"]), int(cur.get("durability", -1)))
	if added < int(cur["count"]):
		return false
	equipped[slot_name] = {}
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS + get_bonus_slots())
	changed.emit()
	return true


func consume_weapon_durability(amount: int = 1) -> bool:
	var w := get_slot("weapon")
	if InventoryComp.is_slot_empty(w):
		return false
	var dur := int(w.get("durability", 0))
	if dur <= 0:
		return false
	dur -= amount
	if dur <= 0:
		equipped["weapon"] = {}
		changed.emit()
		return true # weapon broke
	w["durability"] = dur
	equipped["weapon"] = w
	changed.emit()
	return false


func damage_random_armor(amount: int = 1) -> void:
	var active: Array[String] = []
	for s in ["head", "torso", "legs", "feet"]:
		if not InventoryComp.is_slot_empty(get_slot(s)):
			active.append(s)
	if active.is_empty():
		return
	var pick := active[randi() % active.size()]
	var a := get_slot(pick)
	var dur := int(a.get("durability", 0))
	if dur <= 0:
		return
	dur -= amount
	if dur <= 0:
		equipped[pick] = {}
	else:
		a["durability"] = dur
		equipped[pick] = a
	changed.emit()


func serialize() -> Dictionary:
	return equipped.duplicate(true)


func deserialize(d: Dictionary) -> void:
	for s in SLOTS:
		var v: Variant = d.get(s, {})
		if v is Dictionary and not InventoryComp.is_slot_empty(v as Dictionary):
			if not ConfigDB.get_item(str((v as Dictionary).get("item_id", ""))).is_empty():
				equipped[s] = (v as Dictionary).duplicate(true)
			else:
				equipped[s] = {}
		else:
			equipped[s] = {}
	changed.emit()
