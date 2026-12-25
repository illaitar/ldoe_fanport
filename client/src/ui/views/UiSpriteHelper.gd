class_name UiSpriteHelper
extends RefCounted
## Shared helper for zero-recompression APK ASTC sprites, LDOE item slots & drag-and-drop cells.

static var _font_reg: Font = null
static var _font_bold: Font = null


static func font_regular() -> Font:
	if _font_reg == null:
		_font_reg = AssetRegistry.get_font("RobotoCondensed-Regular")
	return _font_reg


static func font_bold() -> Font:
	if _font_bold == null:
		_font_bold = AssetRegistry.get_font("RobotoCondensed-Bold")
	return _font_bold


static func apply_sprite(tr: TextureRect, sprite_name: String) -> bool:
	if tr == null or sprite_name.is_empty():
		return false
	var sd := AssetRegistry.get_sprite(sprite_name)
	if not sd.is_empty():
		tr.texture = sd["atlas"] as Texture2D
		tr.material = sd.get("material", null) as Material
		tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		return true
	var tex := AssetRegistry.get_texture(sprite_name)
	if tex != null:
		tr.texture = tex
		tr.material = null
		tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
		return true
	return false


static func make_nine_patch(sprite_name: String, tint: Color = Color.WHITE) -> Control:
	var sd := AssetRegistry.get_sprite(sprite_name)
	if not sd.is_empty():
		var atlas := sd["atlas"] as Texture2D
		var mat := sd.get("material", null) as Material
		var border: Vector4 = sd.get("border", Vector4.ZERO) as Vector4
		if bool(sd.get("has_border", false)) and (border.x > 0.0 or border.y > 0.0 or border.z > 0.0 or border.w > 0.0):
			var np := NinePatchRect.new()
			np.texture = atlas
			np.patch_margin_left = int(round(border.x))
			np.patch_margin_bottom = int(round(border.y))
			np.patch_margin_right = int(round(border.z))
			np.patch_margin_top = int(round(border.w))
			np.self_modulate = tint
			if mat != null:
				np.material = mat
			np.mouse_filter = Control.MOUSE_FILTER_IGNORE
			return np
		var tr := TextureRect.new()
		tr.texture = atlas
		tr.material = mat
		tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		tr.stretch_mode = TextureRect.STRETCH_SCALE
		tr.self_modulate = tint
		tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
		return tr
	var cr := ColorRect.new()
	cr.color = Color(0.18, 0.22, 0.21, 0.85) * tint
	cr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	return cr


static func apply_item_icon(tr: TextureRect, item_id: String) -> bool:
	if item_id.is_empty():
		tr.texture = null
		tr.material = null
		return false
	var def := ConfigDB.get_item(item_id)
	var skey := str(def.get("icon_sprite", ""))
	return apply_sprite(tr, skey)


static func make_panel_style(bg: Color, border: Color = Color(0.32, 0.36, 0.34, 0.9), bw: int = 1, radius: int = 4) -> StyleBoxFlat:
	var sb := StyleBoxFlat.new()
	sb.bg_color = bg
	sb.border_color = border
	sb.set_border_width_all(bw)
	sb.set_corner_radius_all(radius)
	return sb


static func make_item_slot_visual(slot_data: Dictionary, cell_size: Vector2 = Vector2(68, 68), selected: bool = false, placeholder_sprite: String = "", show_durability: bool = true) -> PanelContainer:
	var pc := PanelContainer.new()
	pc.custom_minimum_size = cell_size
	pc.size = cell_size
	var border := Color(0.28, 0.85, 0.72, 1.0) if selected else Color(0.36, 0.42, 0.40, 0.95)
	pc.add_theme_stylebox_override("panel", make_panel_style(Color(0.13, 0.16, 0.15, 0.92), border, 2 if selected else 1, 3))

	var box := Control.new()
	box.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	box.mouse_filter = Control.MOUSE_FILTER_IGNORE
	pc.add_child(box)

	var icon := TextureRect.new()
	icon.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	icon.offset_left = 5; icon.offset_top = 5; icon.offset_right = -5; icon.offset_bottom = -8
	icon.mouse_filter = Control.MOUSE_FILTER_IGNORE
	box.add_child(icon)

	if not InventoryComp.is_slot_empty(slot_data):
		var iid := str(slot_data["item_id"])
		apply_item_icon(icon, iid)
		var cnt := int(slot_data.get("count", 1))
		if cnt > 1:
			var cl := Label.new()
			cl.text = str(cnt)
			cl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			cl.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
			cl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			cl.offset_right = -4; cl.offset_bottom = -2
			cl.add_theme_font_size_override("font_size", 15)
			cl.add_theme_color_override("font_color", Color.WHITE)
			cl.add_theme_color_override("font_outline_color", Color.BLACK)
			cl.add_theme_constant_override("outline_size", 3)
			if font_bold() != null:
				cl.add_theme_font_override("font", font_bold())
			cl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			box.add_child(cl)

		var def := ConfigDB.get_item(iid)
		var max_dur := int(def.get("durability", 0))
		var cur_dur := int(slot_data.get("durability", 0))
		if show_durability and max_dur > 0:
			var frac := clampf(float(cur_dur) / float(max_dur), 0.0, 1.0)
			var bar_bg := ColorRect.new()
			bar_bg.color = Color(0.06, 0.07, 0.07, 0.9)
			bar_bg.anchor_left = 0.0; bar_bg.anchor_right = 0.0; bar_bg.anchor_top = 0.1; bar_bg.anchor_bottom = 0.9
			bar_bg.offset_left = 3; bar_bg.offset_right = 7
			bar_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			box.add_child(bar_bg)
			var bar_fill := ColorRect.new()
			bar_fill.color = Color(0.28, 0.78, 0.82) if frac > 0.25 else Color(0.92, 0.24, 0.20)
			bar_fill.anchor_left = 0.0; bar_fill.anchor_right = 1.0; bar_fill.anchor_top = 1.0 - frac; bar_fill.anchor_bottom = 1.0
			bar_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
			bar_bg.add_child(bar_fill)
	elif not placeholder_sprite.is_empty():
		apply_sprite(icon, placeholder_sprite)
		icon.modulate = Color(1, 1, 1, 0.22)

	return pc
