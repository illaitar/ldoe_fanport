class_name DragBoxCarrier
extends Node
## Faithful port of APK DragBoxEffect (RVA 0x5DEB5E0) and DragBoxObjectModel (RVA 0x5DF6300).
## Handles heavy two-handed cargo carrying, speed penalty, combat/sprint lock, world drop, and Chopper rack loading.

signal cargo_changed(cargo_id: String)
signal cargo_dropped(cargo_id: String, pickup_node: Node3D)
signal cargo_loaded_to_chopper(cargo_id: String, chopper: Node3D)
signal cargo_unloaded_from_chopper(cargo_id: String, chopper: Node3D)

const DRAGBOX_SPEED_MULT: float = 0.55
const HOLD_LOCAL_OFFSET: Vector3 = Vector3(0.0, 0.95, 0.65)
const DROP_FORWARD_DIST: float = 1.15

const CARGO_DEFS := {
	"generator": {
		"i2_key": "inventory_stack_view_generator_name",
		"fallback_name": "Генератор",
		"mesh": "GeneratorPortable_Ready",
		"fallback_mesh": "Generator_01",
		"material": "Generator_Portable_Builder",
		"fallback_tex": "Bunker_Generator_01",
		"scale": 0.85,
		"rack_offset": Vector3(0.0, 0.72, -0.78),
	},
	"rusty_engine": {
		"i2_key": "inventory_stack_view_engine_bad_portable_name",
		"fallback_name": "Ржавый двигатель",
		"mesh": "Engine_Bad",
		"fallback_mesh": "Engine_Good",
		"material": "engine_portable",
		"fallback_tex": "engine_portable",
		"scale": 0.95,
		"rack_offset": Vector3(0.0, 0.72, -0.78),
	},
	"infected_box": {
		"i2_key": "inventory_stack_view_infected_box_name",
		"fallback_name": "Зараженный ящик",
		"mesh": "ArmyBoxInfection",
		"fallback_mesh": "ArmyBox_Infected",
		"material": "BunkerSet16_Drag_Box",
		"fallback_tex": "Chest_Army",
		"scale": 0.92,
		"rack_offset": Vector3(0.0, 0.72, -0.78),
	},
}

var carried_cargo_id: String = ""
var player_applies_speed_mult: bool = false

var _player: PlayerController = null
var _held_visual: Node3D = null
var _last_player_pos: Vector3 = Vector3.ZERO
var _has_last_pos: bool = false


func _ready() -> void:
	name = "DragBoxCarrier"
	if _player == null and get_parent() is PlayerController:
		bind_player(get_parent() as PlayerController)


func bind_player(player: PlayerController) -> void:
	_player = player
	if is_instance_valid(_player):
		_last_player_pos = _player.global_position
		_has_last_pos = true


func is_carrying() -> bool:
	return not carried_cargo_id.is_empty()


func get_move_speed_multiplier() -> float:
	return DRAGBOX_SPEED_MULT if is_carrying() else 1.0


func can_attack() -> bool:
	return not is_carrying()


func can_sprint() -> bool:
	return not is_carrying()


func get_held_visual() -> Node3D:
	return _held_visual


static func is_valid_cargo(cargo_id: String) -> bool:
	return CARGO_DEFS.has(cargo_id)


static func get_cargo_display_name(cargo_id: String) -> String:
	if not CARGO_DEFS.has(cargo_id):
		return cargo_id
	var cfg: Dictionary = CARGO_DEFS[cargo_id] as Dictionary
	return AssetRegistry.tr_i2(str(cfg["i2_key"]), str(cfg["fallback_name"]))


static func get_cargo_rack_offset(cargo_id: String) -> Vector3:
	if not CARGO_DEFS.has(cargo_id):
		return Vector3(0.0, 0.72, -0.78)
	return (CARGO_DEFS[cargo_id] as Dictionary).get("rack_offset", Vector3(0.0, 0.72, -0.78)) as Vector3


static func build_cargo_visual(cargo_id: String, cast_shadows: bool = true) -> Node3D:
	var root := Node3D.new()
	root.name = "DragBoxVisual_" + cargo_id
	if not CARGO_DEFS.has(cargo_id):
		return root
	var cfg: Dictionary = CARGO_DEFS[cargo_id] as Dictionary
	var mesh := AssetRegistry.get_mesh(str(cfg["mesh"]))
	if mesh == null:
		mesh = AssetRegistry.get_mesh(str(cfg["fallback_mesh"]))
	var mi := MeshInstance3D.new()
	mi.name = "CargoMesh"
	mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	if mesh != null:
		mi.mesh = mesh
		var mat: Material = MaterialFactory.get_material(str(cfg["material"]))
		if mat == null:
			mat = MaterialFactory.make_prop_material(str(cfg["fallback_tex"]))
		if mat != null:
			for si in range(mesh.get_surface_count()):
				mi.set_surface_override_material(si, mat)
		var sc := float(cfg.get("scale", 1.0))
		mi.scale = Vector3(sc, sc, sc)
	else:
		var box := BoxMesh.new()
		box.size = Vector3(0.75, 0.48, 0.55)
		mi.mesh = box
	root.add_child(mi)
	return root


static func spawn_world_pickup(cargo_id: String, parent_node: Node3D, world_pos: Vector3, rot_y: float = 0.0) -> Node3D:
	if not is_valid_cargo(cargo_id) or not is_instance_valid(parent_node):
		return null
	var pickup := Node3D.new()
	pickup.name = "DragBoxPickup_%s_%d" % [cargo_id, Time.get_ticks_usec()]
	pickup.set_meta("cargo_id", cargo_id)
	pickup.add_to_group("dragbox_pickups")

	var vis := build_cargo_visual(cargo_id, true)
	pickup.add_child(vis)

	var ic := InteractableComp.new()
	ic.interact_id = "dragbox_" + cargo_id
	ic.interact_kind = "dragbox"
	ic.display_name = "Поднять: %s" % get_cargo_display_name(cargo_id)
	ic.radius = 2.2
	ic.ring_radius = 0.88
	ic.meta = {"cargo_id": cargo_id, "pickup": pickup}
	ic.add_to_group("interactables")
	pickup.add_child(ic)

	parent_node.add_child(pickup)
	pickup.global_position = Vector3(world_pos.x, 0.0, world_pos.z)
	pickup.rotation.y = rot_y

	ic.interacted.connect(func(actor: Node3D) -> void:
		if not (actor is PlayerController):
			return
		var pc := actor as PlayerController
		var carrier := get_or_attach(pc)
		if carrier != null:
			carrier.pickup_cargo(cargo_id, pickup)
	)
	return pickup


static func get_or_attach(player: PlayerController) -> DragBoxCarrier:
	if not is_instance_valid(player):
		return null
	var existing := player.get_node_or_null("DragBoxCarrier")
	if existing is DragBoxCarrier:
		return existing as DragBoxCarrier
	var created: DragBoxCarrier = new()
	player.add_child(created)
	created.bind_player(player)
	return created


func pickup_cargo(cargo_id: String, world_node: Node3D = null) -> bool:
	if not is_valid_cargo(cargo_id):
		return false
	if is_carrying():
		EventBus.toast_requested.emit("Руки заняты тяжёлым грузом!")
		return false
	if _player == null and get_parent() is PlayerController:
		bind_player(get_parent() as PlayerController)
	if not is_instance_valid(_player):
		return false

	carried_cargo_id = cargo_id
	if is_instance_valid(world_node):
		for child in world_node.get_children():
			if child is InteractableComp:
				(child as InteractableComp).enabled = false
		world_node.queue_free()

	_clear_held_visual()
	_held_visual = build_cargo_visual(cargo_id, true)
	_held_visual.position = HOLD_LOCAL_OFFSET
	_player.add_child(_held_visual)

	if _player.is_sneaking:
		_player.set_sneaking(false)
	if _player.is_auto_mode:
		_player.set_auto_mode(false)
	_player.is_running_gait = false
	if is_instance_valid(_player.hand_mount):
		_player.hand_mount.visible = false
	_player._attack_cd = maxf(_player._attack_cd, 0.35)
	_last_player_pos = _player.global_position
	_has_last_pos = true

	AudioHub.play_sfx("audio_sounds_builder_landing", -3.0)
	var label := get_cargo_display_name(cargo_id)
	EventBus.toast_requested.emit("Вы несёте: %s" % label)
	cargo_changed.emit(carried_cargo_id)
	return true


func drop_cargo(parent_override: Node3D = null) -> Node3D:
	if not is_carrying() or not is_instance_valid(_player):
		return null
	var drop_parent: Node3D = parent_override
	if drop_parent == null:
		var p := _player.get_parent()
		if p is Node3D:
			drop_parent = p as Node3D
	if not is_instance_valid(drop_parent):
		return null

	var fwd := Vector3(sin(_player.rotation.y), 0.0, cos(_player.rotation.y))
	var drop_pos := _player.global_position + fwd * DROP_FORWARD_DIST
	drop_pos.y = 0.0

	var old_id := carried_cargo_id
	var pickup := spawn_world_pickup(old_id, drop_parent, drop_pos, _player.rotation.y)
	_release_carried_state()
	AudioHub.play_sfx("sounds_other_chest_zombie_drop_to_chopper", -3.0)
	EventBus.toast_requested.emit("Груз «%s» опущен на землю." % get_cargo_display_name(old_id))
	cargo_dropped.emit(old_id, pickup)
	cargo_changed.emit("")
	return pickup


func load_onto_chopper(chopper: Node3D) -> bool:
	if not is_carrying() or not is_instance_valid(chopper):
		return false
	if not chopper.has_method("can_load_rear_cargo") or not chopper.has_method("load_rear_cargo"):
		return false
	var cid := carried_cargo_id
	if not bool(chopper.call("can_load_rear_cargo", cid)):
		EventBus.toast_requested.emit(AssetRegistry.tr_i2("drag_box_notify_wrong_place", "Нельзя поставить здесь"))
		return false
	if not bool(chopper.call("load_rear_cargo", cid)):
		return false
	_release_carried_state()
	EventBus.toast_requested.emit("Груз «%s» закреплён на багажнике чоппера." % get_cargo_display_name(cid))
	cargo_loaded_to_chopper.emit(cid, chopper)
	cargo_changed.emit("")
	return true


func unload_from_chopper(chopper: Node3D) -> bool:
	if is_carrying() or not is_instance_valid(chopper):
		return false
	if not chopper.has_method("has_rear_cargo") or not chopper.has_method("unload_rear_cargo"):
		return false
	if not bool(chopper.call("has_rear_cargo")):
		return false
	var cid := str(chopper.call("unload_rear_cargo"))
	if cid.is_empty():
		return false
	if not pickup_cargo(cid, null):
		chopper.call("load_rear_cargo", cid)
		return false
	cargo_unloaded_from_chopper.emit(cid, chopper)
	return true


func get_carried_cargo() -> String:
	return carried_cargo_id


func consume_carried_cargo() -> String:
	var old_id := carried_cargo_id
	if old_id.is_empty():
		return ""
	_release_carried_state()
	cargo_changed.emit("")
	return old_id


func _release_carried_state() -> void:
	carried_cargo_id = ""
	_clear_held_visual()
	if is_instance_valid(_player):
		if is_instance_valid(_player.hand_mount):
			_player.hand_mount.visible = true
		_player._attack_cd = 0.0
		_last_player_pos = _player.global_position


func _clear_held_visual() -> void:
	if is_instance_valid(_held_visual):
		_held_visual.queue_free()
	_held_visual = null


func _physics_process(_delta: float) -> void:
	if not is_instance_valid(_player):
		return
	if not is_carrying():
		_last_player_pos = _player.global_position
		_has_last_pos = true
		return

	_player.is_running_gait = false
	if _player.is_sneaking:
		_player.set_sneaking(false)
	_player._attack_cd = maxf(_player._attack_cd, 0.25)

	if not player_applies_speed_mult and _has_last_pos:
		var disp := _player.global_position - _last_player_pos
		disp.y = 0.0
		var dlen := disp.length()
		if dlen > 0.0001 and dlen < 1.5:
			_player.global_position = Vector3(
				_last_player_pos.x + disp.x * DRAGBOX_SPEED_MULT,
				0.0,
				_last_player_pos.z + disp.z * DRAGBOX_SPEED_MULT
			)
			_player.velocity *= DRAGBOX_SPEED_MULT
	_last_player_pos = _player.global_position
	_has_last_pos = true
