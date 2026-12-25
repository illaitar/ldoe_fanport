@tool
extends VBoxContainer
## Godot Editor Dock for Unity UI Porter: browse 1,355 APK uGUI/UXML trees,
## preview live, toggle Kefir StateGroups, inspect C# MonoBehaviour bindings, and export .tscn + Bindings.gd.

@onready var _search: LineEdit = %SearchEdit
@onready var _list: ItemList = %ScreenList
@onready var _preview_vp: SubViewport = %PreviewViewport
@onready var _sg_select: OptionButton = %StateGroupSelect
@onready var _state_spin: SpinBox = %StateIndexSpin
@onready var _apply_sg_btn: Button = %ApplyStateBtn
@onready var _info_box: TextEdit = %InfoText
@onready var _export_btn: Button = %ExportBtn
@onready var _status_lbl: Label = %StatusLabel

var _all_keys: PackedStringArray = PackedStringArray()
var _filtered: PackedStringArray = PackedStringArray()
var _cur_key: String = ""
var _cur_canvas: UnityCanvas = null


func _ready() -> void:
	_search.text_changed.connect(_on_search_changed)
	_list.item_selected.connect(_on_item_selected)
	_apply_sg_btn.pressed.connect(_on_apply_state)
	_export_btn.pressed.connect(_on_export_pressed)
	_reload_keys()


func _reload_keys() -> void:
	var ar := get_node_or_null("/root/AssetRegistry")
	if ar != null and ar.has_method("list_ui_keys"):
		_all_keys = ar.call("list_ui_keys") as PackedStringArray
	else:
		_all_keys = PackedStringArray()
	_on_search_changed(_search.text)


func _on_search_changed(q: String) -> void:
	var ql := q.strip_edges().to_lower()
	_list.clear()
	_filtered.clear()
	for k in _all_keys:
		if ql.is_empty() or ql in k.to_lower():
			_filtered.append(k)
			_list.add_item(k)
			if _filtered.size() >= 250:
				break
	_status_lbl.text = "Found %d / %d screens" % [_filtered.size(), _all_keys.size()]


func _on_item_selected(idx: int) -> void:
	if idx < 0 or idx >= _filtered.size():
		return
	_cur_key = _filtered[idx]
	_preview_screen(_cur_key)


func _preview_screen(ui_key: String) -> void:
	for ch in _preview_vp.get_children():
		ch.queue_free()
	_cur_canvas = UnityUiRuntime.build_from_pack(ui_key, Vector2(1280.0, 720.0), null, true)
	if _cur_canvas == null:
		_status_lbl.text = "Failed to load: %s" % ui_key
		return
	_preview_vp.add_child(_cur_canvas)
	_sg_select.clear()
	for sg_k in _cur_canvas.state_groups.keys():
		_sg_select.add_item(str(sg_k))
	var info_lines: PackedStringArray = PackedStringArray()
	info_lines.append("Key: %s (%s)" % [ui_key, _cur_canvas.ui_kind])
	info_lines.append("Nodes: %d | Buttons: %d | StateGroups: %d" % [_cur_canvas.by_path.size(), _cur_canvas.buttons.size(), _cur_canvas.state_groups_data.size()])
	info_lines.append("C# Controllers (%d):" % _cur_canvas.bindings_data.size())
	var shown := 0
	for ck in _cur_canvas.bindings_data.keys():
		if shown >= 12:
			break
		var fields: Dictionary = (_cur_canvas.bindings_data[ck] as Dictionary).get("fields", {}) as Dictionary
		info_lines.append("  • %s: %s" % [str(ck), ", ".join(PackedStringArray(fields.keys()))])
		shown += 1
	_info_box.text = "\n".join(info_lines)
	_status_lbl.text = "Previewing %s" % ui_key


func _on_apply_state() -> void:
	if _cur_canvas == null or _sg_select.selected < 0:
		return
	var gname := _sg_select.get_item_text(_sg_select.selected)
	_cur_canvas.set_state(gname, int(_state_spin.value))


func _on_export_pressed() -> void:
	if _cur_key.is_empty():
		return
	var safe := _cur_key.get_file().validate_node_name()
	var tscn_p := "res://ui_ported/%s.tscn" % safe
	var bind_p := "res://ui_ported/%sBindings.gd" % safe
	var res := UnityTscnExporter.export_screen(_cur_key, tscn_p, bind_p)
	if bool(res.get("ok", false)):
		_status_lbl.text = "Exported %s" % tscn_p
	else:
		_status_lbl.text = "Error: %s" % str(res.get("error", ""))
