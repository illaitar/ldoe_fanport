@tool
extends EditorPlugin

const DOCK_SCENE := "res://addons/unity_ui_porter/editor/UnityUiDock.tscn"

var _dock: Control = null


func _enter_tree() -> void:
	if ResourceLoader.exists(DOCK_SCENE):
		var scn := load(DOCK_SCENE) as PackedScene
		if scn != null:
			_dock = scn.instantiate() as Control
			add_control_to_dock(DOCK_SLOT_RIGHT_UL, _dock)


func _exit_tree() -> void:
	if _dock != null:
		remove_control_from_docks(_dock)
		_dock.queue_free()
		_dock = null
