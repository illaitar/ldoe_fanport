extends Node
## Autoload: InputHub — unified virtual joystick, touch buttons, and keyboard/mouse router.

signal action_triggered(action_name: String)

const STICK_DEADZONE: float = 0.06

var _virtual_stick: Vector2 = Vector2.ZERO
var _gameplay_blocked: bool = false
var _attack_held: bool = false


func set_gameplay_blocked(blocked: bool) -> void:
	_gameplay_blocked = blocked
	if blocked:
		_virtual_stick = Vector2.ZERO
		_attack_held = false


func is_gameplay_blocked() -> bool:
	return _gameplay_blocked


func set_virtual_stick(vec: Vector2) -> void:
	if _gameplay_blocked:
		_virtual_stick = Vector2.ZERO
		return
	if vec.length() < STICK_DEADZONE:
		_virtual_stick = Vector2.ZERO
	elif vec.length() > 1.0:
		_virtual_stick = vec.normalized()
	else:
		_virtual_stick = vec


func set_attack_held(held: bool) -> void:
	_attack_held = held and not _gameplay_blocked


func is_attack_held() -> bool:
	if _gameplay_blocked:
		return false
	return _attack_held or Input.is_key_pressed(KEY_SPACE)


func emit_action(action_name: String) -> void:
	if _gameplay_blocked and action_name not in ["escape", "toggle_inventory", "toggle_craft", "toggle_map", "toggle_settings"]:
		return
	action_triggered.emit(action_name)


func get_move_vector() -> Vector2:
	if _gameplay_blocked:
		return Vector2.ZERO
	if _virtual_stick.length_squared() > 0.0001:
		return _virtual_stick
	var kb := Vector2.ZERO
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
		kb.x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
		kb.x += 1.0
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
		kb.y -= 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
		kb.y += 1.0
	return kb.normalized() if kb.length_squared() > 1.0 else kb


func _unhandled_key_input(event: InputEvent) -> void:
	if not (event is InputEventKey):
		return
	var ke := event as InputEventKey
	if not ke.pressed or ke.echo:
		return
	match ke.keycode:
		KEY_E:
			emit_action("interact")
		KEY_SPACE:
			emit_action("attack")
		KEY_C, KEY_SHIFT:
			emit_action("sneak_toggle")
		KEY_Q:
			emit_action("quick_1")
		KEY_R:
			emit_action("quick_2")
		KEY_TAB, KEY_I:
			emit_action("toggle_inventory")
		KEY_K:
			emit_action("toggle_craft")
		KEY_M:
			emit_action("toggle_map")
		KEY_B:
			emit_action("toggle_build")
		KEY_F:
			emit_action("auto_toggle")
		KEY_N:
			emit_action("toggle_furniture")
		KEY_G:
			emit_action("drop_cargo")
		KEY_V:
			emit_action("active_skill")
		KEY_X:
			emit_action("weapon_skill")
		KEY_P:
			emit_action("toggle_perks")
		KEY_J:
			emit_action("toggle_quests")
		KEY_U:
			emit_action("toggle_settlement")
		KEY_O:
			emit_action("toggle_dogs")
		KEY_Y:
			emit_action("toggle_raiders")
		KEY_ESCAPE:
			emit_action("escape")
