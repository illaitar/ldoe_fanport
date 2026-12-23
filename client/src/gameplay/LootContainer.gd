class_name LootContainer
extends Node3D
## Searchable world/bunker container with persistent items, search duration, lid open & Burglar lock.

var container_id: String = ""
var display_name: String = "Ящик"
var loot_table: String = "pine_crate"
var search_time: float = 1.15
var searched: bool = false
var items: Array[Dictionary] = []
var persist_floor: int = -1

var _visual: Node3D = null
var _interact: InteractableComp = null


func setup(p_id: String, p_name: String, prefab_id: String, p_table: String, p_floor: int = -1, p_search_time: float = 1.15) -> void:
	container_id = p_id
	display_name = p_name
	loot_table = p_table
	persist_floor = p_floor
	search_time = p_search_time

	if not prefab_id.is_empty():
		_visual = RigBuilder.build_prefab(prefab_id, true)
		add_child(_visual)

	var state_key := "%d:%s" % [persist_floor, container_id]
	if persist_floor >= 0 and WorldState.bunker_container_states.has(state_key):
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
	_interact.ring_radius = 0.9
	_interact.add_to_group("interactables")
	add_child(_interact)
	_interact.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			(actor as PlayerController).start_search(self, 0.15 if searched else search_time)
	)


func get_loot_items() -> Array[Dictionary]:
	return items


func set_loot_items(new_items: Array[Dictionary]) -> void:
	items = new_items
	if persist_floor >= 0:
		WorldState.bunker_container_states["%d:%s" % [persist_floor, container_id]] = items.duplicate(true)


func finish_search(_actor: Node3D) -> void:
	searched = true
	if persist_floor >= 0:
		WorldState.bunker_container_states["%d:%s" % [persist_floor, container_id]] = items.duplicate(true)
	AudioHub.play_sfx("sounds_loot_stone_wood_open", -3.0)
	if _visual != null:
		var lid := _visual.get_node_or_null("Lid") as Node3D
		if lid != null:
			var tw := create_tween()
			tw.tween_property(lid, "rotation_degrees:x", -68.0, 0.25)
	EventBus.modal_opened.emit("loot_container:" + str(get_instance_id()))
