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
	return clampf(total, 0.0, 1.0)


func has_gas_mask() -> bool:
	var h := get_slot("head")
	if InventoryComp.is_slot_empty(h):
		return false
	var def := ConfigDB.get_item(str(h["item_id"]))
	return bool(def.get("gas_resist", false)) or str(h["item_id"]) == "gas_mask"


func damage_gas_mask(amount: int = 1) -> bool:
	if not has_gas_mask():
		return false
	var h := get_slot("head")
	var dur := int(h.get("durability", 0))
	if dur <= 0:
		return false
	dur -= amount
	if dur <= 0:
		equipped["head"] = {}
		EventBus.toast_requested.emit("Противогаз разрушен!")
		changed.emit()
		return true
	h["durability"] = dur
	equipped["head"] = h
	changed.emit()
	return false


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


static func get_item_allowed_slots(item_id: String) -> Array[String]:
	var def := ConfigDB.get_item(item_id)
	if def.is_empty():
		return []
	var s := str(def.get("equip_slot", def.get("slot", "")))
	if s == "body" or s == "chest":
		s = "torso"
	elif s == "quick_heal":
		s = "quick_1"
	var cat := str(def.get("category", def.get("cat", def.get("type", ""))))
	if s == "head" or s == "torso" or s == "legs" or s == "feet" or s == "backpack":
		return [s]
	if s == "weapon" or cat == "weapon" or cat == "tool" or float(def.get("damage", 0.0)) > 0.0:
		return ["weapon", "quick_2", "quick_1"]
	if s == "quick_1" or s == "quick_2" or cat in ["consumable", "food", "heal", "med"]:
		return ["quick_1", "quick_2"]
	return []


static func can_equip_in_slot(item_id: String, target_slot: String) -> bool:
	if target_slot.is_empty() or not SLOTS.has(target_slot):
		return false
	if target_slot == "quick_2" and not WorldState.extra_pocket_unlocked:
		return false
	return get_item_allowed_slots(item_id).has(target_slot)


func _has_items_beyond_capacity(inv: InventoryComp, new_cap: int, ignore_idx: int = -1) -> bool:
	var cur_cap := inv.get_capacity()
	for i in range(new_cap, cur_cap):
		if i == ignore_idx:
			continue
		if not InventoryComp.is_slot_empty(inv.get_slot(i)):
			return true
	return false


func equip_from_inventory(inv: InventoryComp, inv_idx: int, target_slot: String = "") -> bool:
	var item := inv.get_slot(inv_idx)
	if InventoryComp.is_slot_empty(item):
		return false
	var iid := str(item["item_id"])
	var allowed := get_item_allowed_slots(iid)
	if allowed.is_empty():
		return false
	var slot_name := target_slot if not target_slot.is_empty() else allowed[0]
	if not can_equip_in_slot(iid, slot_name):
		EventBus.toast_requested.emit("Этот предмет нельзя поместить в данный слот!")
		return false

	# Exact LDoE backpack capacity rule: cannot swap to a smaller backpack while extra slots contain items!
	if slot_name == "backpack":
		var new_bonus := int(ConfigDB.get_item(iid).get("bonus_slots", 0))
		var new_cap := InventoryComp.BASE_POCKET_SLOTS + new_bonus
		if _has_items_beyond_capacity(inv, new_cap, inv_idx):
			EventBus.toast_requested.emit("Сначала освободите рюкзак!")
			return false
		# If the new backpack itself came from a slot >= new_cap, ensure prev backpack fits inside 0..new_cap-1
		var prev_bp := get_slot("backpack")
		if inv_idx >= new_cap and not InventoryComp.is_slot_empty(prev_bp):
			var free_base := -1
			for bi in range(new_cap):
				if InventoryComp.is_slot_empty(inv.get_slot(bi)):
					free_base = bi
					break
			if free_base < 0:
				EventBus.toast_requested.emit("Нет свободного места в карманах!")
				return false
			equipped["backpack"] = item
			inv.set_slot(inv_idx, {})
			inv.set_slot(free_base, prev_bp)
			inv.set_capacity(new_cap)
			changed.emit()
			return true

	var prev := get_slot(slot_name)
	equipped[slot_name] = item
	inv.set_slot(inv_idx, prev)
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS + get_bonus_slots())
	changed.emit()
	return true


func unequip_to_inventory(inv: InventoryComp, slot_name: String, dst_idx: int = -1) -> bool:
	var cur := get_slot(slot_name)
	if InventoryComp.is_slot_empty(cur):
		return false

	if slot_name == "backpack":
		# Exact LDoE rule: NEVER allow removing backpack while any backpack slot (10..cap-1) holds items!
		if _has_items_beyond_capacity(inv, InventoryComp.BASE_POCKET_SLOTS):
			EventBus.toast_requested.emit("Сначала освободите рюкзак!")
			return false
		# Must fit inside BASE_POCKET_SLOTS (0..9)
		var target_i := -1
		if dst_idx >= 0 and dst_idx < InventoryComp.BASE_POCKET_SLOTS and InventoryComp.is_slot_empty(inv.get_slot(dst_idx)):
			target_i = dst_idx
		else:
			for bi in range(InventoryComp.BASE_POCKET_SLOTS):
				if InventoryComp.is_slot_empty(inv.get_slot(bi)):
					target_i = bi
					break
		if target_i < 0:
			EventBus.toast_requested.emit("Освободите место в карманах, чтобы снять рюкзак!")
			return false
		equipped["backpack"] = {}
		inv.set_slot(target_i, cur)
		inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS)
		changed.emit()
		return true

	if dst_idx >= 0 and dst_idx < inv.get_capacity():
		var dst_item := inv.get_slot(dst_idx)
		if InventoryComp.is_slot_empty(dst_item):
			equipped[slot_name] = {}
			inv.set_slot(dst_idx, cur)
			changed.emit()
			return true
		elif can_equip_in_slot(str(dst_item["item_id"]), slot_name):
			return equip_from_inventory(inv, dst_idx, slot_name)
		else:
			EventBus.toast_requested.emit("Этот предмет нельзя надеть в этот слот!")
			return false

	var added := inv.add_item(str(cur["item_id"]), int(cur["count"]), int(cur.get("durability", -1)))
	if added < int(cur["count"]):
		EventBus.toast_requested.emit("Инвентарь полон!")
		return false
	equipped[slot_name] = {}
	inv.set_capacity(InventoryComp.BASE_POCKET_SLOTS + get_bonus_slots())
	changed.emit()
	return true


func consume_weapon_durability(amount: int = 1, inv: InventoryComp = null) -> bool:
	var w := get_slot("weapon")
	if InventoryComp.is_slot_empty(w):
		return false
	var dur := int(w.get("durability", 0))
	if dur <= 0:
		return false
	# Apply weapon modification durability_pct bonus (reduces wear probability proportionally)
	var eff_amount := amount
	var wid := str(w.get("item_id", ""))
	if WorldState.weapon_mods != null and not wid.is_empty():
		var base_def := ConfigDB.get_item(wid)
		var base_dur := maxi(1, int(base_def.get("durability", 100)))
		var mstats := WorldState.weapon_mods.compute_modified_stats(wid, base_def)
		var mod_dur := maxi(base_dur, int(mstats.get("durability", base_dur)))
		if mod_dur > base_dur:
			var save_chance := clampf(1.0 - float(base_dur) / float(mod_dur), 0.0, 0.65)
			if randf() < save_chance:
				eff_amount = maxi(0, amount - 1)
	if eff_amount <= 0:
		return false
	dur -= eff_amount
	if dur <= 0:
		equipped["weapon"] = {}
		# Exact decompiled InventoryExtensions.TryToSwitchWeapon (RVA 0x5B5A230):
		# Priority 1: quick_1 -> Priority 2: quick_2 -> Priority 3: Inventory (Pockets -> Backpack)!
		var swapped := false
		for qslot in ["quick_1", "quick_2"]:
			if qslot == "quick_2" and not WorldState.extra_pocket_unlocked:
				continue
			var qs := get_slot(qslot)
			if not InventoryComp.is_slot_empty(qs) and can_equip_in_slot(str(qs["item_id"]), "weapon"):
				var qdef := ConfigDB.get_item(str(qs["item_id"]))
				if float(qdef.get("damage", 0.0)) > 0.0:
					equipped["weapon"] = qs
					equipped[qslot] = {}
					swapped = true
					EventBus.toast_requested.emit("Оружие сломалось! Взято запасное из быстрого слота.")
					break
		if not swapped and inv != null:
			for i in range(inv.get_capacity()):
				var islot := inv.get_slot(i)
				if InventoryComp.is_slot_empty(islot):
					continue
				var iid := str(islot["item_id"])
				var idef := ConfigDB.get_item(iid)
				if str(idef.get("category", "")) == "weapon" and float(idef.get("damage", 0.0)) > 0.0:
					equipped["weapon"] = islot
					inv.set_slot(i, {})
					swapped = true
					EventBus.toast_requested.emit("Оружие сломалось! Взято запасное из рюкзака.")
					break
		changed.emit()
		return true
	w["durability"] = dur
	equipped["weapon"] = w
	changed.emit()
	return false


func find_tool(tool_kind: String, inv: InventoryComp, min_tier: int = 1) -> Dictionary:
	# Exact decompiled TagToolFinder.FindToolStack (RVA 0x5B96A98):
	# Searches Inventory FIRST (preferring lowest valid tier so Stone is used on pine/stone before Iron!),
	# then Equip slots SECOND — NEVER replaces the player's equipped weapon!
	if tool_kind.is_empty():
		return {}
	var order: Array[String] = []
	if min_tier <= 1:
		order.append(tool_kind)
	order.append("iron_" + tool_kind)
	if inv != null:
		for tid in order:
			var idx := inv.find_first(tid)
			if idx >= 0:
				return {"where": "inv", "index": idx, "item_id": tid}
	for tid in order:
		for s in ["weapon", "quick_1", "quick_2"]:
			var es := get_slot(s)
			if not InventoryComp.is_slot_empty(es) and str(es["item_id"]) == tid:
				return {"where": "equip", "slot": s, "item_id": tid}
	return {}


func has_tool(tool_kind: String, inv: InventoryComp, min_tier: int = 1) -> bool:
	return tool_kind.is_empty() or not find_tool(tool_kind, inv, min_tier).is_empty()


func consume_tool_durability(tool_kind: String, inv: InventoryComp, amount: int = 1, min_tier: int = 1) -> bool:
	# Exact decompiled TagDurabilityTool.OnUse (RVA 0x5B97F94): deducts durability directly from matched stack!
	var found := find_tool(tool_kind, inv, min_tier)
	if found.is_empty():
		return false
	if str(found["where"]) == "inv" and inv != null:
		var idx := int(found["index"])
		var s := inv.get_slot(idx)
		var dur := int(s.get("durability", 0)) - amount
		if dur <= 0:
			inv.set_slot(idx, {})
			EventBus.toast_requested.emit("Инструмент сломался!")
		else:
			s["durability"] = dur
			inv.set_slot(idx, s)
		return true
	var sname := str(found["slot"])
	var es := get_slot(sname)
	var edur := int(es.get("durability", 0)) - amount
	if edur <= 0:
		equipped[sname] = {}
		EventBus.toast_requested.emit("Инструмент сломался!")
		changed.emit()
	else:
		es["durability"] = edur
		equipped[sname] = es
		changed.emit()
	return true


func damage_all_armor(amount: int = 1) -> void:
	# Exact decompiled CharacterModel::ChangeArmorDurability (RVA 0x5e436f4):
	# degrades ALL worn armor pieces simultaneously by TargetDurabilityPrice!
	if amount <= 0:
		return
	var any_changed := false
	for s in ["head", "torso", "legs", "feet"]:
		var a := get_slot(s)
		if InventoryComp.is_slot_empty(a):
			continue
		var dur := int(a.get("durability", 0))
		if dur <= 0:
			continue
		dur -= amount
		if dur <= 0:
			equipped[s] = {}
			EventBus.toast_requested.emit("Элемент брони разрушен!")
		else:
			a["durability"] = dur
			equipped[s] = a
		any_changed = true
	if any_changed:
		changed.emit()


func damage_random_armor(amount: int = 1) -> void:
	damage_all_armor(amount)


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
