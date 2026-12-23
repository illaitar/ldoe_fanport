class_name InteractableComp
extends Node3D
## Standard proximity interactable handle (doors, containers, resource nodes, terminals, elevators, NPCs).

signal interacted(actor: Node3D)

@export var interact_id: String = ""
@export var interact_kind: String = "generic"  # door, chest, corpse, resource, terminal, elevator, workbench, npc, radio
@export var display_name: String = ""
@export var radius: float = 2.0
@export var ring_radius: float = 0.85
@export var enabled: bool = true
@export var meta: Dictionary = {}


func can_interact(actor_pos: Vector3) -> bool:
	if not enabled:
		return false
	var d := Vector2(global_position.x - actor_pos.x, global_position.z - actor_pos.z).length()
	return d <= radius


func trigger(actor: Node3D) -> void:
	if enabled:
		interacted.emit(actor)
