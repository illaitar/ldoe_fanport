class_name InventoryComp
extends Node
## Clean modular slot-based inventory supporting drag-drop swap, stack merge, split, and auto-sort.

signal changed()

const BASE_POCKET_SLOTS: int = 10
const MAX_TOTAL_SLOTS: int = 30

var _capacity: int = BASE_POCKET_SLOTS
var _slots: Array[Dictionary] = []


func _ready() -> void:
	_ensure_size(_capacity)


func set_capacity(cap: int) -> void:
	_capacity = clampi(cap, BASE_POCKET_SLOTS, MAX_TOTAL_SLOTS)
	_ensure_size(_capacity)
	changed.emit()


func get_capacity() -> int:
	return _capacity


func _ensure_size(n: int) -> void:
	while _slots.size() < n:
		_slots.append({})


static func is_slot_empty(slot: Dictionary) -> bool:
	return slot.is_empty() or str(slot.get("item_id", "")).is_empty() or int(slot.get("count", 0)) <= 0


func get_slot(idx: int) -> Dictionary:
	if idx < 0 or idx >= _capacity:
		return {}
	_ensure_size(_capacity)
	return _slots[idx].duplicate(true)


func set_slot(idx: int, data: Dictionary) -> void:
	if idx < 0 or idx >= _capacity:
		return
	_ensure_size(_capacity)
	_slots[idx] = {} if is_slot_empty(data) else data.duplicate(true)
	changed.emit()


func count_item(item_id: String) -> int:
	var total := 0
	for i in range(mini(_capacity, _slots.size())):
		if str(_slots[i].get("item_id", "")) == item_id:
			total += int(_slots[i].get("count", 0))
	return total


func find_first(item_id: String) -> int:
	for i in range(mini(_capacity, _slots.size())):
		if not is_slot_empty(_slots[i]) and str(_slots[i].get("item_id", "")) == item_id:
			return i
	return -1


func can_add_item(item_id: String, amount: int = 1) -> bool:
	if amount <= 0 or item_id.is_empty():
		return true
	var def := ConfigDB.get_item(item_id)
	if def.is_empty():
		return false
	var max_stack := maxi(1, int(def.get("max_stack", 20)))
	_ensure_size(_capacity)
	var room_total := 0
	for i in range(_capacity):
		if is_slot_empty(_slots[i]):
			room_total += max_stack
		elif max_stack > 1 and str(_slots[i].get("item_id", "")) == item_id:
			room_total += maxi(0, max_stack - int(_slots[i].get("count", 0)))
		if room_total >= amount:
			return true
	return false


func add_item(item_id: String, amount: int = 1, durability: int = -1) -> int:
	if amount <= 0 or item_id.is_empty():
		return 0
	var def := ConfigDB.get_item(item_id)
	if def.is_empty():
		return 0
	var max_stack := maxi(1, int(def.get("max_stack", 20)))
	var max_dur := int(def.get("durability", 0))
	var dur := max_dur if (durability < 0 and max_dur > 0) else maxi(0, durability)
	_ensure_size(_capacity)

	var remaining := amount
	if max_stack > 1:
		for i in range(_capacity):
			if remaining <= 0:
				break
			if str(_slots[i].get("item_id", "")) == item_id:
				var cur := int(_slots[i].get("count", 0))
				var room := max_stack - cur
				if room > 0:
					var put := mini(room, remaining)
					_slots[i]["count"] = cur + put
					remaining -= put

	for i in range(_capacity):
		if remaining <= 0:
			break
		if is_slot_empty(_slots[i]):
			var put := mini(max_stack, remaining)
			_slots[i] = {"item_id": item_id, "count": put, "durability": dur}
			remaining -= put

	var added := amount - remaining
	if added > 0:
		changed.emit()
	return added


func remove_item(item_id: String, amount: int) -> int:
	if amount <= 0 or item_id.is_empty():
		return 0
	var remaining := amount
	for i in range(mini(_capacity, _slots.size()) - 1, -1, -1):
		if remaining <= 0:
			break
		if str(_slots[i].get("item_id", "")) == item_id:
			var cur := int(_slots[i].get("count", 0))
			var take := mini(cur, remaining)
			cur -= take
			remaining -= take
			if cur <= 0:
				_slots[i] = {}
			else:
				_slots[i]["count"] = cur
	var removed := amount - remaining
	if removed > 0:
		changed.emit()
	return removed


func move_or_merge(from_idx: int, to_idx: int) -> bool:
	if from_idx == to_idx or from_idx < 0 or to_idx < 0 or from_idx >= _capacity or to_idx >= _capacity:
		return false
	_ensure_size(_capacity)
	var a := _slots[from_idx]
	var b := _slots[to_idx]
	if is_slot_empty(a):
		return false
	if not is_slot_empty(b) and str(a.get("item_id", "")) == str(b.get("item_id", "")):
		var def := ConfigDB.get_item(str(a["item_id"]))
		var max_stack := maxi(1, int(def.get("max_stack", 20)))
		if max_stack > 1:
			var total := int(a["count"]) + int(b["count"])
			if total <= max_stack:
				_slots[to_idx]["count"] = total
				_slots[from_idx] = {}
			else:
				_slots[to_idx]["count"] = max_stack
				_slots[from_idx]["count"] = total - max_stack
			changed.emit()
			return true
	_slots[to_idx] = a
	_slots[from_idx] = b
	changed.emit()
	return true


func split_slot(idx: int) -> bool:
	if idx < 0 or idx >= _capacity or is_slot_empty(_slots[idx]):
		return false
	var cnt := int(_slots[idx].get("count", 0))
	if cnt < 2:
		return false
	var free_idx := -1
	for i in range(_capacity):
		if is_slot_empty(_slots[i]):
			free_idx = i
			break
	if free_idx < 0:
		return false
	var half := cnt / 2
	_slots[idx]["count"] = cnt - half
	_slots[free_idx] = {
		"item_id": _slots[idx]["item_id"],
		"count": half,
		"durability": int(_slots[idx].get("durability", 0)),
	}
	changed.emit()
	return true


func serialize() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for i in range(_capacity):
		out.append(_slots[i].duplicate(true) if i < _slots.size() else {})
	return out


func deserialize(arr: Array) -> void:
	_slots.clear()
	for v in arr:
		if v is Dictionary and not is_slot_empty(v as Dictionary):
			var iid := str((v as Dictionary).get("item_id", ""))
			if not ConfigDB.get_item(iid).is_empty():
				_slots.append((v as Dictionary).duplicate(true))
			else:
				_slots.append({})
		else:
			_slots.append({})
	_ensure_size(_capacity)
	changed.emit()
