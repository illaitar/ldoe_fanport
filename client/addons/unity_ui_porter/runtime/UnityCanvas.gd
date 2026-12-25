@tool
class_name UnityCanvas
extends Control
## Root Unity CanvasScaler container + runtime lookup registry for ported uGUI & UXML trees.
## Persists exported metadata cleanly inside .tscn scenes and rebuilds fast lookup tables on load.

@export var ui_key: String = ""
@export var ui_kind: String = "ugui" # "ugui" | "uxml"
@export var ref_res: Vector2 = Vector2(1920.0, 1080.0)
@export var match_width_or_height: float = 0.5
@export var ui_scale: float = 1.0
@export var state_groups_data: Array = []
@export var bindings_data: Dictionary = {}

var by_path: Dictionary = {}       # Unity path -> Control
var by_name: Dictionary = {}       # Node name -> Array[Control]
var by_script: Dictionary = {}     # Script short name -> Array[Control]
var buttons: Dictionary = {}       # Name or path -> BaseButton
var state_groups: Dictionary = {}  # Group path or name -> Dictionary
var bindings: UnityUiBindings = null

var _indexed: bool = false


func _ready() -> void:
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	if not _indexed:
		rebuild_indices()


func rebuild_indices() -> void:
	_indexed = true
	by_path.clear()
	by_name.clear()
	by_script.clear()
	buttons.clear()
	state_groups.clear()

	_index_subtree(self)

	for sg_v in state_groups_data:
		if sg_v is Dictionary:
			var sg := sg_v as Dictionary
			var sp := str(sg.get("path", ""))
			var sn := str(sg.get("name", ""))
			if not sp.is_empty():
				state_groups[sp] = sg
			if not sn.is_empty() and not state_groups.has(sn):
				state_groups[sn] = sg

	bindings = UnityUiBindings.new(self, bindings_data)


func _index_subtree(node: Node) -> void:
	if node is Control:
		var ctrl := node as Control
		var upath := str(ctrl.get_meta("unity_path", ""))
		if not upath.is_empty():
			by_path[upath] = ctrl
		var orig_name := str(ctrl.get_meta("unity_name", ctrl.name))
		if not by_name.has(orig_name):
			by_name[orig_name] = []
		(by_name[orig_name] as Array).append(ctrl)
		var sc_v: Variant = ctrl.get_meta("unity_scripts", [])
		if sc_v is Array:
			for s in (sc_v as Array):
				var ss := str(s)
				if not by_script.has(ss):
					by_script[ss] = []
				(by_script[ss] as Array).append(ctrl)
		var btn := get_button_on(ctrl)
		if btn != null:
			buttons[orig_name] = btn
			if not upath.is_empty():
				buttons[upath] = btn
	for ch in node.get_children():
		if ch.name == "_BtnOverlay" or ch.name == "_ImgVisual":
			continue
		_index_subtree(ch)


static func compute_scale(vp_size: Vector2, ref_resolution: Vector2, match_wh: float) -> float:
	var rw := maxf(1.0, ref_resolution.x)
	var rh := maxf(1.0, ref_resolution.y)
	if vp_size.x > vp_size.y and rw < rh:
		var tmp := rw
		rw = rh
		rh = tmp
	var log_w := log(maxf(1.0, vp_size.x) / rw) / log(2.0)
	var log_h := log(maxf(1.0, vp_size.y) / rh) / log(2.0)
	return pow(2.0, lerpf(log_w, log_h, clampf(match_wh, 0.0, 1.0)))


static func get_button_on(ctrl: Control) -> BaseButton:
	if ctrl == null:
		return null
	if ctrl is BaseButton:
		return ctrl as BaseButton
	var ov := ctrl.get_node_or_null("_BtnOverlay")
	if ov is BaseButton:
		return ov as BaseButton
	return null


func find_first(node_name: String) -> Control:
	if not _indexed:
		rebuild_indices()
	var arr: Variant = by_name.get(node_name, [])
	if arr is Array and not (arr as Array).is_empty():
		return (arr as Array)[0] as Control
	return null


func find_by_path(path: String) -> Control:
	if not _indexed:
		rebuild_indices()
	return by_path.get(path, null) as Control


func find_by_script(script_name: String) -> Control:
	if not _indexed:
		rebuild_indices()
	var arr: Variant = by_script.get(script_name, [])
	if arr is Array and not (arr as Array).is_empty():
		return (arr as Array)[0] as Control
	return null


func find_all_by_script(script_name: String) -> Array:
	if not _indexed:
		rebuild_indices()
	var arr: Variant = by_script.get(script_name, [])
	return arr as Array if arr is Array else []


func set_state(group_key: String, state_idx_or_name: Variant) -> bool:
	if not _indexed:
		rebuild_indices()
	return UnityStateController.apply_group(self, group_key, state_idx_or_name)


func bind(script_name: String) -> Dictionary:
	if not _indexed:
		rebuild_indices()
	return bindings.get_controller(script_name) if bindings != null else {}


func get_bound_node(script_name: String, field_name: String) -> Control:
	if not _indexed:
		rebuild_indices()
	return bindings.get_node_ref(script_name, field_name) if bindings != null else null


func get_bound_button(script_name: String, field_name: String) -> BaseButton:
	if not _indexed:
		rebuild_indices()
	return bindings.get_button_ref(script_name, field_name) if bindings != null else null


func get_bound_list(script_name: String, field_name: String) -> Array[Control]:
	if not _indexed:
		rebuild_indices()
	return bindings.get_node_list(script_name, field_name) if bindings != null else ([] as Array[Control])


func activate_dialog() -> void:
	visible = true
	modulate.a = 1.0
	for ch in get_children():
		if ch is Control:
			var nm := str(ch.name)
			if nm in ["Background", "Root", "Content", "Window", "Panel", "MainPanel"]:
				(ch as Control).visible = true
				(ch as Control).modulate.a = 1.0
