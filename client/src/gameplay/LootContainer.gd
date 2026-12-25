class_name LootContainer
extends Node3D
## Searchable world/bunker container with persistent items, search duration, lid open & Burglar lock.

signal container_opened(cid: String, loot_items: Array)

var container_id: String = ""
var display_name: String = "Ящик"
var loot_table: String = "pine_crate"
var search_time: float = 1.15
var searched: bool = false
var required_burglar_level: int = 0
var capacity: int = 25
var items: Array[Dictionary] = []
var persist_floor: int = -1
var persist_zone: String = ""
var custom_save_cb: Callable = Callable()
var _player_corpse_loc: String = ""

var _visual: Node3D = null
var _interact: InteractableComp = null


func setup(p_id: String, p_name: String, prefab_id: String, p_table: String, p_floor: int = -1, p_search_time: float = 1.15, p_ring_radius: float = 0.9, p_zone: String = "") -> void:
	container_id = p_id
	display_name = p_name
	loot_table = p_table
	persist_floor = p_floor
	persist_zone = p_zone
	search_time = p_search_time

	var interact_local_pos := Vector3.ZERO
	if not prefab_id.is_empty():
		_visual = RigBuilder.build_prefab(prefab_id, true)
		add_child(_visual)
		var has_box := false
		var merged := AABB()
		for ch in _visual.get_children():
			if ch is MeshInstance3D:
				var mi := ch as MeshInstance3D
				if mi.mesh == null or "parachute" in mi.name.to_lower():
					continue
				var b := mi.transform * mi.mesh.get_aabb()
				if not has_box:
					merged = b
					has_box = true
				else:
					merged = merged.merge(b)
		if has_box:
			var cx := merged.position.x + merged.size.x * 0.5
			var cz := merged.position.z + merged.size.z * 0.5
			if absf(cx) > 0.08 or absf(cz) > 0.08:
				interact_local_pos = Vector3(cx, 0.0, cz)

	var state_key := "%d:%s" % [persist_floor, container_id]
	if not persist_zone.is_empty() and persist_floor >= 0 and WorldState.has_zone_container_state(persist_zone, persist_floor, container_id):
		searched = true
		items.clear()
		for v in WorldState.get_zone_container_state(persist_zone, persist_floor, container_id):
			if v is Dictionary:
				items.append((v as Dictionary).duplicate(true))
	elif persist_zone.is_empty() and persist_floor >= 0 and WorldState.bunker_container_states.has(state_key):
		searched = true
		items.clear()
		for v in (WorldState.bunker_container_states[state_key] as Array):
			if v is Dictionary:
				items.append((v as Dictionary).duplicate(true))
	else:
		items = ConfigDB.roll_loot(loot_table)

	_interact = InteractableComp.new()
	_interact.interact_id = container_id
	_interact.interact_kind = "chest"
	_interact.display_name = display_name
	_interact.radius = 2.2
	_interact.ring_radius = p_ring_radius
	_interact.position = interact_local_pos
	_interact.add_to_group("interactables")
	add_child(_interact)
	_interact.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			if required_burglar_level > 0 and not searched:
				if WorldState.perks == null or not WorldState.perks.can_unlock_burglar_lock(required_burglar_level):
					EventBus.toast_requested.emit("Заперто! Требуется навык «Взломщик» Ур.%d." % required_burglar_level)
					AudioHub.play_sfx("sounds_other_open_bunker_alpha_stuck", -4.0)
					return
				EventBus.toast_requested.emit("Замок взломан (Взломщик Ур.%d)!" % required_burglar_level)
			(actor as PlayerController).start_search(self, 0.15 if searched else search_time)
	)


func setup_player_corpse(loc_id: String, p_floor: int, corpse_items: Array) -> void:
	container_id = "player_corpse_%s_%d" % [loc_id, p_floor]
	display_name = "Ваше тело (снаряжение)"
	loot_table = ""
	persist_floor = p_floor
	_player_corpse_loc = loc_id
	search_time = 0.45
	searched = true
	items.clear()
	for v in corpse_items:
		if v is Dictionary and not InventoryComp.is_slot_empty(v as Dictionary):
			items.append((v as Dictionary).duplicate(true))

	var rig := RigBuilder.build_rig("survivor", false, false)
	if not rig.is_empty():
		var rr := rig["root"] as Node3D
		rr.position = Vector3(0.0, 0.16, 0.0)
		rr.rotation_degrees = Vector3(90.0, 28.0, 0.0)
		add_child(rr)
		_visual = rr

	_interact = InteractableComp.new()
	_interact.interact_id = container_id
	_interact.interact_kind = "corpse"
	_interact.display_name = display_name
	_interact.radius = 2.4
	_interact.ring_radius = 0.95
	_interact.add_to_group("interactables")
	add_child(_interact)
	_interact.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			(actor as PlayerController).start_search(self, 0.35)
	)


func get_capacity() -> int:
	return maxi(5, capacity)


func get_loot_items() -> Array[Dictionary]:
	return items


func set_loot_items(new_items: Array[Dictionary]) -> void:
	items = new_items
	if custom_save_cb.is_valid():
		custom_save_cb.call(items)
	elif not _player_corpse_loc.is_empty():
		WorldState.set_corpse_items(_player_corpse_loc, persist_floor, items)
		if items.is_empty():
			if _interact != null:
				_interact.enabled = false
			visible = false
	elif not persist_zone.is_empty() and persist_floor >= 0:
		WorldState.set_zone_container_state(persist_zone, persist_floor, container_id, items)
	elif persist_floor >= 0:
		WorldState.bunker_container_states["%d:%s" % [persist_floor, container_id]] = items.duplicate(true)


func finish_search(_actor: Node3D) -> void:
	var first_open := not searched
	searched = true
	if custom_save_cb.is_valid():
		custom_save_cb.call(items)
	elif not persist_zone.is_empty() and persist_floor >= 0:
		WorldState.set_zone_container_state(persist_zone, persist_floor, container_id, items)
	elif persist_floor >= 0:
		WorldState.bunker_container_states["%d:%s" % [persist_floor, container_id]] = items.duplicate(true)
	if first_open and _player_corpse_loc.is_empty():
		var cur_loc := WorldState.current_location_id
		WorldState.notify_progression_event("open_chest", cur_loc, 1)
		if cur_loc == "motel" and ("grenade" in container_id.to_lower() or "room" in container_id.to_lower() or loot_table == "motel_chest"):
			WorldState.notify_progression_event("clear_room", "motel_grenade_room", 1)
		elif cur_loc == "farm" and ("barn" in container_id.to_lower() or "blue" in container_id.to_lower() or loot_table == "farm_barn_chest"):
			WorldState.notify_progression_event("clear_room", "farm_barn", 1)
		container_opened.emit(container_id, items)
	AudioHub.play_sfx("sounds_loot_stone_wood_open", -3.0)
	if _visual != null:
		var lid := _visual.get_node_or_null("Lid") as Node3D
		if lid != null:
			var tw := create_tween()
			tw.tween_property(lid, "rotation_degrees:x", -68.0, 0.25)
	EventBus.modal_opened.emit("loot_container:" + str(get_instance_id()))
