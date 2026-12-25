@tool
class_name UnityUxmlView
extends Control
## Unity 6 UI Toolkit (VisualTreeAsset .uxml + StyleSheet .uss) runtime renderer for Godot 4.
## Evaluates decoded USS selectors by specificity, applies Flexbox & absolute positioning,
## renders background sprites/colors/borders/text, and supports live USS class toggling.

@export var uxml_key: String = ""
@export var ui_scale: float = 0.6667

var _doc: Dictionary = {}
var _rules: Array = []          # Flattened [{selectors, props, order}]
var _by_name: Dictionary = {}   # element name -> Control
var _by_class: Dictionary = {}  # class name -> Array[Control]
var _elem_meta: Dictionary = {} # Control -> {type, name, classes, inline_style, parent, text, source_asset}


func _ready() -> void:
	if _doc.is_empty() and not uxml_key.is_empty():
		load_uxml(uxml_key, ui_scale)


func load_uxml(key: String, scale_factor: float = 0.6667) -> bool:
	uxml_key = key
	ui_scale = scale_factor
	var ar := get_node_or_null("/root/AssetRegistry")
	if ar == null or not ar.has_method("get_ui_tree"):
		return false
	var doc: Dictionary = ar.call("get_ui_tree", key) as Dictionary
	if doc.is_empty() or str(doc.get("kind", "")) != "uxml":
		return false
	build_from_doc(doc, scale_factor)
	return true


func build_from_doc(doc: Dictionary, scale_factor: float = 0.6667) -> void:
	_doc = doc
	ui_scale = scale_factor
	_rules.clear()
	_by_name.clear()
	_by_class.clear()
	_elem_meta.clear()
	for ch in get_children():
		ch.queue_free()

	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var order := 0
	for sh_v in (doc.get("stylesheets", []) as Array):
		if not (sh_v is Dictionary):
			continue
		for r_v in ((sh_v as Dictionary).get("rules", []) as Array):
			if r_v is Dictionary:
				var rd := (r_v as Dictionary).duplicate()
				rd["_order"] = order
				order += 1
				_rules.append(rd)

	var root_spec: Dictionary = doc.get("root", {}) as Dictionary
	if root_spec.is_empty():
		return
	var built := _build_element(root_spec, null, true)
	if built != null:
		add_child(built)
		reapply_styles_recursive(built)


func find_element(el_name: String) -> Control:
	return _by_name.get(el_name, null) as Control


func find_elements_by_class(cls_name: String) -> Array:
	var arr: Variant = _by_class.get(cls_name, [])
	return arr as Array if arr is Array else []


func set_element_class(ctrl: Control, cls_name: String, enabled: bool) -> void:
	if ctrl == null or not _elem_meta.has(ctrl):
		return
	var meta: Dictionary = _elem_meta[ctrl] as Dictionary
	var classes: Array = meta["classes"] as Array
	var has_c := cls_name in classes
	if enabled and not has_c:
		classes.append(cls_name)
	elif not enabled and has_c:
		classes.erase(cls_name)
	else:
		return
	reapply_styles_recursive(ctrl)


func get_stylesheet_rule_count() -> int:
	return _rules.size()


func get_computed_style(ctrl: Control) -> Dictionary:
	if ctrl == null or not _elem_meta.has(ctrl):
		return {}
	return _compute_style(ctrl)


func _build_element(spec: Dictionary, parent_ctrl: Control, is_root: bool) -> Control:
	var el_type := str(spec.get("type", "VisualElement"))
	var el_name := str(spec.get("name", el_type))
	var classes: Array = (spec.get("classes", []) as Array).duplicate()
	var text_val := str(spec.get("text", ""))
	var src_asset := str(spec.get("source_asset", ""))

	var ctrl: Control = null
	if el_type == "Label":
		var lbl := Label.new()
		lbl.text = text_val
		ctrl = lbl
	elif el_type == "Button":
		var btn := Button.new()
		btn.text = text_val
		btn.focus_mode = Control.FOCUS_NONE
		ctrl = btn
	elif el_type == "Image":
		var img := UnityImage.new()
		img.ui_scale = ui_scale
		if not src_asset.is_empty():
			img.sprite_key = src_asset
		ctrl = img
	else:
		var panel := Panel.new()
		var empty_sb := StyleBoxEmpty.new()
		panel.add_theme_stylebox_override("panel", empty_sb)
		ctrl = panel

	ctrl.name = el_name.validate_node_name()
	ctrl.set_meta("unity_name", el_name)
	ctrl.set_meta("uxml_type", el_type)
	ctrl.set_meta("uxml_classes", classes)
	if is_root:
		ctrl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	_elem_meta[ctrl] = {
		"type": el_type,
		"name": el_name,
		"classes": classes,
		"inline_style": spec.get("inline_style", {}) as Dictionary,
		"parent": parent_ctrl,
		"text": text_val,
		"source_asset": src_asset,
	}
	if not el_name.is_empty() and not _by_name.has(el_name):
		_by_name[el_name] = ctrl
	for c_v in classes:
		var cs := str(c_v)
		if not _by_class.has(cs):
			_by_class[cs] = []
		(_by_class[cs] as Array).append(ctrl)

	for ch_v in (spec.get("children", []) as Array):
		if ch_v is Dictionary:
			var ch_ctrl := _build_element(ch_v as Dictionary, ctrl, false)
			if ch_ctrl != null:
				ctrl.add_child(ch_ctrl)
	return ctrl


func reapply_styles_recursive(ctrl: Control) -> void:
	if ctrl == null:
		return
	var style := _compute_style(ctrl)
	_apply_style(ctrl, style)
	for ch in ctrl.get_children():
		if ch is Control and _elem_meta.has(ch):
			reapply_styles_recursive(ch as Control)
	_layout_flex_children(ctrl, style)


func _compute_style(ctrl: Control) -> Dictionary:
	var matched: Array[Dictionary] = []
	for r_v in _rules:
		var r := r_v as Dictionary
		var best_spec := -1
		for sel_v in (r.get("selectors", []) as Array):
			var sel := sel_v as Dictionary
			if _matches_complex_selector(ctrl, sel.get("chain", []) as Array):
				best_spec = maxi(best_spec, int(sel.get("spec", 0)))
		if best_spec >= 0:
			matched.append({"spec": best_spec, "order": int(r.get("_order", 0)), "props": r.get("props", {})})

	matched.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
		if int(a["spec"]) != int(b["spec"]):
			return int(a["spec"]) < int(b["spec"])
		return int(a["order"]) < int(b["order"])
	)

	var out: Dictionary = {}
	for m in matched:
		var props: Dictionary = m["props"] as Dictionary
		for pk in props.keys():
			out[pk] = props[pk]
	var inline: Dictionary = (_elem_meta[ctrl] as Dictionary).get("inline_style", {}) as Dictionary
	for ik in inline.keys():
		out[ik] = inline[ik]
	return out


func _matches_complex_selector(ctrl: Control, chain: Array) -> bool:
	if chain.is_empty():
		return false
	if not _matches_simple(ctrl, (chain[chain.size() - 1] as Dictionary).get("parts", []) as Array):
		return false
	var cur: Control = ctrl
	var idx := chain.size() - 2
	while idx >= 0:
		var prev_rel := int((chain[idx + 1] as Dictionary).get("rel", 1)) # 1=Descendant, 2=Child
		var want_parts: Array = (chain[idx] as Dictionary).get("parts", []) as Array
		var p_node := (_elem_meta[cur] as Dictionary).get("parent", null) as Control
		if prev_rel == 2:
			if p_node == null or not _matches_simple(p_node, want_parts):
				return false
			cur = p_node
		else:
			var found: Control = null
			var anc := p_node
			while anc != null and _elem_meta.has(anc):
				if _matches_simple(anc, want_parts):
					found = anc
					break
				anc = (_elem_meta[anc] as Dictionary).get("parent", null) as Control
			if found == null:
				return false
			cur = found
		idx -= 1
	return true


func _matches_simple(ctrl: Control, parts: Array) -> bool:
	if not _elem_meta.has(ctrl):
		return false
	var meta: Dictionary = _elem_meta[ctrl] as Dictionary
	var classes: Array = meta["classes"] as Array
	for pt_v in parts:
		var pt := pt_v as Dictionary
		var t := int(pt.get("t", 0))
		var v := str(pt.get("v", ""))
		if t == 1: # Wildcard *
			continue
		elif t == 2: # Type
			if str(meta["type"]) != v:
				return false
		elif t == 3: # Class .foo
			if not (v in classes):
				return false
		elif t == 6: # ID #foo
			if str(meta["name"]) != v:
				return false
		elif t == 4: # PseudoClass (:hover, :active, :disabled) -> skip in static rest pass
			return false
	return true


func _dim_px(val: Variant, parent_dim: float = 0.0) -> float:
	if val is Dictionary:
		var d := val as Dictionary
		var v := float(d.get("v", 0.0))
		var u := str(d.get("u", "px"))
		if u == "%":
			return parent_dim * (v * 0.01)
		return v * ui_scale
	if val is float or val is int:
		return float(val) * ui_scale
	return 0.0


func _parse_color(val: Variant, def_c: Color = Color.TRANSPARENT) -> Color:
	if val is Array and (val as Array).size() >= 4:
		var a := val as Array
		return Color(float(a[0]), float(a[1]), float(a[2]), float(a[3]))
	return def_c


func _apply_style(ctrl: Control, st: Dictionary) -> void:
	if str(st.get("display", "")) == "none" or (st.get("display") is Dictionary and str((st["display"] as Dictionary).get("kw", "")) == "none"):
		ctrl.visible = false
	else:
		ctrl.visible = true

	if str(st.get("overflow", "")) == "hidden":
		ctrl.clip_contents = true

	if st.has("opacity"):
		ctrl.modulate.a = clampf(float(st["opacity"]), 0.0, 1.0)

	# Background color + border + radius -> StyleBoxFlat on Panel/Button
	if ctrl is Panel or ctrl is Button:
		var bg := _parse_color(st.get("background-color"), Color(0, 0, 0, 0))
		var bcol := _parse_color(st.get("border-color", st.get("border-bottom-color")), Color(0, 0, 0, 0))
		var bw := int(round(_dim_px(st.get("border-width", st.get("border-bottom-width", 0.0)))))
		var br := int(round(_dim_px(st.get("border-radius", 0.0))))
		if bg.a > 0.001 or bw > 0:
			var sb := StyleBoxFlat.new()
			sb.bg_color = bg
			sb.border_color = bcol
			sb.set_border_width_all(bw)
			sb.set_corner_radius_all(br)
			if ctrl is Panel:
				(ctrl as Panel).add_theme_stylebox_override("panel", sb)
			else:
				(ctrl as Button).add_theme_stylebox_override("normal", sb)

	# Background image sprite from USS AssetReference
	var bg_img: Variant = st.get("background-image", null)
	if bg_img is Dictionary and (bg_img as Dictionary).has("asset"):
		var akey := str((bg_img as Dictionary)["asset"])
		if not akey.is_empty():
			var bg_tint := _parse_color(st.get("-unity-background-image-tint-color"), Color.WHITE)
			if ctrl is UnityImage:
				(ctrl as UnityImage).tint_color = bg_tint
				(ctrl as UnityImage).sprite_key = akey
			else:
				var bg_child := ctrl.get_node_or_null("_UssBg") as UnityImage
				if bg_child == null:
					bg_child = UnityImage.new()
					bg_child.name = "_UssBg"
					bg_child.ui_scale = ui_scale
					bg_child.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					bg_child.mouse_filter = Control.MOUSE_FILTER_IGNORE
					ctrl.add_child(bg_child)
					ctrl.move_child(bg_child, 0)
				bg_child.tint_color = bg_tint
				bg_child.sprite_key = akey

	# Text color, font size, alignment
	if ctrl is Label or ctrl is Button:
		if st.has("color"):
			ctrl.add_theme_color_override("font_color", _parse_color(st["color"], Color.WHITE))
		if st.has("font-size"):
			var fsz := maxi(8, int(round(_dim_px(st["font-size"]))))
			ctrl.add_theme_font_size_override("font_size", fsz)
		if ctrl is Label and st.has("-unity-text-align"):
			var ta := str(st["-unity-text-align"])
			var l := ctrl as Label
			if "left" in ta: l.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
			elif "right" in ta: l.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			else: l.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			if "upper" in ta: l.vertical_alignment = VERTICAL_ALIGNMENT_TOP
			elif "lower" in ta: l.vertical_alignment = VERTICAL_ALIGNMENT_BOTTOM
			else: l.vertical_alignment = VERTICAL_ALIGNMENT_CENTER

	# Positioning & sizing
	var pos_mode := str(st.get("position", "relative"))
	var p_size := (ctrl.get_parent() as Control).size if ctrl.get_parent() is Control else Vector2(1280.0, 720.0)
	if p_size.x < 1.0: p_size = Vector2(1280.0, 720.0)

	var w_val := _dim_px(st.get("width", null), p_size.x) if st.has("width") else 0.0
	var h_val := _dim_px(st.get("height", null), p_size.y) if st.has("height") else 0.0
	if w_val > 0.0 or h_val > 0.0:
		ctrl.custom_minimum_size = Vector2(maxf(0.0, w_val), maxf(0.0, h_val))

	if pos_mode == "absolute":
		var has_l := st.has("left")
		var has_r := st.has("right")
		var has_t := st.has("top")
		var has_b := st.has("bottom")
		ctrl.anchor_left = 0.0 if (has_l or not has_r) else 1.0
		ctrl.anchor_right = 1.0 if has_r else (0.0 if has_l else 1.0)
		ctrl.anchor_top = 0.0 if (has_t or not has_b) else 1.0
		ctrl.anchor_bottom = 1.0 if has_b else (0.0 if has_t else 1.0)
		var l_px := _dim_px(st.get("left", 0.0), p_size.x)
		var r_px := _dim_px(st.get("right", 0.0), p_size.x)
		var t_px := _dim_px(st.get("top", 0.0), p_size.y)
		var b_px := _dim_px(st.get("bottom", 0.0), p_size.y)
		ctrl.offset_left = l_px if has_l else (-r_px - w_val if has_r and w_val > 0.0 else 0.0)
		ctrl.offset_right = -r_px if has_r else (l_px + w_val if w_val > 0.0 else 0.0)
		ctrl.offset_top = t_px if has_t else (-b_px - h_val if has_b and h_val > 0.0 else 0.0)
		ctrl.offset_bottom = -b_px if has_b else (t_px + h_val if h_val > 0.0 else 0.0)


func _layout_flex_children(ctrl: Control, parent_st: Dictionary) -> void:
	var flex_dir := str(parent_st.get("flex-direction", "column"))
	var is_row := (flex_dir == "row" or flex_dir == "row-reverse")
	var pad_l := _dim_px(parent_st.get("padding-left", 0.0))
	var pad_t := _dim_px(parent_st.get("padding-top", 0.0))
	var cursor := pad_l if is_row else pad_t
	for ch in ctrl.get_children():
		if not (ch is Control) or not _elem_meta.has(ch):
			continue
		var c := ch as Control
		if not c.visible:
			continue
		var cst := _compute_style(c)
		if str(cst.get("position", "relative")) == "absolute":
			continue
		var ml := _dim_px(cst.get("margin-left", 0.0))
		var mt := _dim_px(cst.get("margin-top", 0.0))
		var mr := _dim_px(cst.get("margin-right", 0.0))
		var mb := _dim_px(cst.get("margin-bottom", 0.0))
		var cw := maxf(c.custom_minimum_size.x, c.size.x)
		var ch_h := maxf(c.custom_minimum_size.y, c.size.y)
		if is_row:
			c.position = Vector2(cursor + ml, pad_t + mt)
			c.size = Vector2(cw, ch_h)
			cursor += ml + cw + mr
		else:
			c.position = Vector2(pad_l + ml, cursor + mt)
			c.size = Vector2(cw, ch_h)
			cursor += mt + ch_h + mb
