@tool
class_name UnityUiBindings
extends RefCounted
## Resolves serialized C# MonoBehaviour controller fields (extracted into packs/ui.ldoepak v3)
## directly into live Godot Control / BaseButton / Label / Sprite references.

var _canvas: UnityCanvas = null
var _raw: Dictionary = {} # bkey -> {script, node, fields}


func _init(canvas: UnityCanvas, raw_bindings: Dictionary) -> void:
	_canvas = canvas
	_raw = raw_bindings


func list_controllers() -> PackedStringArray:
	var out := PackedStringArray()
	for k in _raw.keys():
		out.append(str(k))
	out.sort()
	return out


func get_controller(script_or_key: String) -> Dictionary:
	if _raw.has(script_or_key):
		return _raw[script_or_key] as Dictionary
	for k in _raw.keys():
		var d := _raw[k] as Dictionary
		if str(d.get("script", "")) == script_or_key:
			return d
	return {}


func get_controller_for_node(node_ctrl: Control, script_filter: String = "") -> Dictionary:
	if node_ctrl == null:
		return {}
	var np := str(node_ctrl.get_meta("unity_path", ""))
	if np.is_empty():
		return {}
	for k in _raw.keys():
		var d := _raw[k] as Dictionary
		if str(d.get("node", "")) == np:
			if script_filter.is_empty() or str(d.get("script", "")) == script_filter:
				return d
	return {}


func get_field_entry(script_or_key: String, field_name: String) -> Dictionary:
	var c := get_controller(script_or_key)
	var fields: Dictionary = c.get("fields", {}) as Dictionary
	if fields.has(field_name):
		return fields[field_name] as Dictionary
	return {}


func find_field_anywhere(field_name: String) -> Dictionary:
	var best: Dictionary = {}
	var best_score := -1
	var keys := list_controllers()
	for k in keys:
		var fields: Dictionary = (_raw[k] as Dictionary).get("fields", {}) as Dictionary
		if fields.has(field_name):
			var ent := fields[field_name] as Dictionary
			var sc := 1 if ("#" in k) else 10
			if str(ent.get("t", "")) == "node_list":
				sc += (ent.get("v", []) as Array).size() * 2
			if sc > best_score:
				best_score = sc
				best = ent
	return best


func get_node_ref(script_or_key: String, field_name: String) -> Control:
	if _canvas == null:
		return null
	var entry := get_field_entry(script_or_key, field_name)
	if entry.is_empty() and script_or_key.is_empty():
		entry = find_field_anywhere(field_name)
	if str(entry.get("t", "")) != "node":
		return null
	return _canvas.find_by_path(str(entry.get("v", "")))


func get_node_on_ctrl(owner_ctrl: Control, field_name: String, script_filter: String = "") -> Control:
	if _canvas == null or owner_ctrl == null:
		return null
	var c := get_controller_for_node(owner_ctrl, script_filter)
	var fields: Dictionary = c.get("fields", {}) as Dictionary
	var entry: Dictionary = fields.get(field_name, {}) as Dictionary
	if str(entry.get("t", "")) != "node":
		return null
	return _canvas.find_by_path(str(entry.get("v", "")))


func get_button_ref(script_or_key: String, field_name: String) -> BaseButton:
	var ctrl := get_node_ref(script_or_key, field_name)
	return UnityCanvas.get_button_on(ctrl)


func get_label_ref(script_or_key: String, field_name: String) -> Label:
	var ctrl := get_node_ref(script_or_key, field_name)
	if ctrl is Label:
		return ctrl as Label
	if ctrl != null:
		for ch in ctrl.get_children():
			if ch is Label:
				return ch as Label
	return null


func get_node_list(script_or_key: String, field_name: String) -> Array[Control]:
	var out: Array[Control] = []
	if _canvas == null:
		return out
	var entry := get_field_entry(script_or_key, field_name)
	if entry.is_empty() and script_or_key.is_empty():
		entry = find_field_anywhere(field_name)
	if str(entry.get("t", "")) != "node_list":
		return out
	for p_v in (entry.get("v", []) as Array):
		var c := _canvas.find_by_path(str(p_v))
		if c != null:
			out.append(c)
	return out


func get_asset_ref(script_or_key: String, field_name: String) -> String:
	var entry := get_field_entry(script_or_key, field_name)
	if entry.is_empty() and script_or_key.is_empty():
		entry = find_field_anywhere(field_name)
	if str(entry.get("t", "")) == "asset":
		return str(entry.get("v", ""))
	return ""


func get_asset_on_ctrl(owner_ctrl: Control, field_name: String) -> String:
	var c := get_controller_for_node(owner_ctrl)
	var fields: Dictionary = c.get("fields", {}) as Dictionary
	var entry: Dictionary = fields.get(field_name, {}) as Dictionary
	if str(entry.get("t", "")) == "asset":
		return str(entry.get("v", ""))
	return ""


func get_scalar(script_or_key: String, field_name: String, default_val: Variant = null) -> Variant:
	var entry := get_field_entry(script_or_key, field_name)
	if str(entry.get("t", "")) == "scalar":
		return entry.get("v", default_val)
	return default_val
