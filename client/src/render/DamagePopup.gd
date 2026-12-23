class_name DamagePopup
extends Control
## Screen-space floating combat/heal/loot popup layer projected from 3D world coordinates.

var _entries: Array[Dictionary] = []
var _font: Font = null


func _ready() -> void:
	name = "DamagePopupLayer"
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_font = AssetRegistry.get_font("RobotoCondensed-Bold")


func spawn(world_pos: Vector3, text: String, col: Color = Color(1.0, 0.95, 0.88), big: bool = false) -> void:
	var lbl := Label.new()
	lbl.text = text
	lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	lbl.add_theme_font_size_override("font_size", 28 if big else 21)
	lbl.add_theme_color_override("font_color", col)
	lbl.add_theme_color_override("font_outline_color", Color(0, 0, 0, 0.85))
	lbl.add_theme_constant_override("outline_size", 4)
	if _font != null:
		lbl.add_theme_font_override("font", _font)
	add_child(lbl)
	_entries.append({
		"lbl": lbl,
		"wpos": world_pos + Vector3(randf_range(-0.22, 0.22), 1.65, randf_range(-0.22, 0.22)),
		"t": 0.0,
		"dur": 0.95 if big else 0.75,
	})


func _process(delta: float) -> void:
	var cam := get_viewport().get_camera_3d()
	var i := _entries.size() - 1
	while i >= 0:
		var e := _entries[i]
		e["t"] = float(e["t"]) + delta
		var t := float(e["t"])
		var dur := float(e["dur"])
		var lbl := e["lbl"] as Label
		if not is_instance_valid(lbl) or t >= dur:
			if is_instance_valid(lbl):
				lbl.queue_free()
			_entries.remove_at(i)
			i -= 1
			continue
		var wp := (e["wpos"] as Vector3) + Vector3(0.0, t * 1.15, 0.0)
		if cam != null and not cam.is_position_behind(wp):
			lbl.visible = true
			var sp := cam.unproject_position(wp)
			lbl.position = sp - Vector2(lbl.size.x * 0.5, lbl.size.y * 0.5)
			lbl.modulate.a = clampf(1.0 - maxf(0.0, (t / dur - 0.55) / 0.45), 0.0, 1.0)
		else:
			lbl.visible = false
		i -= 1
