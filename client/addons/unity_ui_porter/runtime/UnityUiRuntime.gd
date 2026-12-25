@tool
class_name UnityUiRuntime
extends RefCounted
## Unified factory for Unity UI Porter: instantiates either ported .tscn scenes,
## live uGUI trees (packs/ui.ldoepak v3), or Unity 6 UI Toolkit UXML/USS screens.

const DEFAULT_REF_RES := Vector2(1920.0, 1080.0)


static func instantiate_ported_scene(tscn_path: String, open_dialog: bool = false) -> UnityCanvas:
	if not ResourceLoader.exists(tscn_path):
		return null
	var packed := load(tscn_path) as PackedScene
	if packed == null:
		return null
	var inst := packed.instantiate()
	if inst is UnityCanvas:
		var uc := inst as UnityCanvas
		uc.rebuild_indices()
		if open_dialog:
			uc.activate_dialog()
		return uc
	return null


static func build_from_pack(
	ui_key_or_name: String,
	viewport_size: Vector2 = Vector2(1280.0, 720.0),
	default_font: Font = null,
	open_dialog: bool = false,
	ref_res: Vector2 = DEFAULT_REF_RES
) -> UnityCanvas:
	var tree := AssetRegistry.get_ui_tree(ui_key_or_name)
	if tree.is_empty():
		return null
	if str(tree.get("kind", "")) == "uxml":
		return build_uxml_canvas(ui_key_or_name, tree, viewport_size, open_dialog)
	return build_ugui_canvas(ui_key_or_name, tree, viewport_size, default_font, open_dialog, ref_res)


static func build_uxml_canvas(
	ui_key: String,
	doc: Dictionary,
	viewport_size: Vector2 = Vector2(1280.0, 720.0),
	open_dialog: bool = false
) -> UnityCanvas:
	var canvas := UnityCanvas.new()
	canvas.name = str(doc.get("name", "UxmlCanvas")).validate_node_name()
	canvas.ui_key = ui_key
	canvas.ui_kind = "uxml"
	canvas.ref_res = DEFAULT_REF_RES
	canvas.ui_scale = UnityCanvas.compute_scale(viewport_size, DEFAULT_REF_RES, 0.5)
	canvas.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var view := UnityUxmlView.new()
	view.name = "UxmlRoot"
	view.uxml_key = ui_key
	view.ui_scale = canvas.ui_scale
	canvas.add_child(view)
	view.build_from_doc(doc, canvas.ui_scale)
	canvas.set_meta("uxml_view", view)
	canvas.rebuild_indices()
	if open_dialog:
		canvas.activate_dialog()
	return canvas


static func build_ugui_canvas(
	ui_key: String,
	tree: Dictionary,
	viewport_size: Vector2 = Vector2(1280.0, 720.0),
	default_font: Font = null,
	open_dialog: bool = false,
	ref_res: Vector2 = DEFAULT_REF_RES
) -> UnityCanvas:
	var cs: Dictionary = tree.get("canvas_scaler", {}) as Dictionary
	var rr_arr: Array = cs.get("ref_res", [ref_res.x, ref_res.y]) as Array
	var eff_ref := Vector2(maxf(1.0, float(rr_arr[0])), maxf(1.0, float(rr_arr[1])))
	var match_wh := float(cs.get("match", 0.5))
	var scale_factor := UnityCanvas.compute_scale(viewport_size, eff_ref, match_wh) if not cs.is_empty() else (viewport_size.y / maxf(1.0, ref_res.y))

	if default_font == null:
		default_font = AssetRegistry.get_font("RobotoCondensed-Regular")

	var canvas := UnityCanvas.new()
	canvas.name = str(tree.get("name", "UnityCanvas")).validate_node_name()
	canvas.ui_key = ui_key
	canvas.ui_kind = "ugui"
	canvas.ref_res = eff_ref
	canvas.match_width_or_height = match_wh
	canvas.ui_scale = scale_factor
	canvas.state_groups_data = (tree.get("state_groups", []) as Array).duplicate(true)
	canvas.bindings_data = (tree.get("bindings", {}) as Dictionary).duplicate(true)
	canvas.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)

	var root_path := str(tree.get("name", "Root"))
	canvas.set_meta("unity_path", root_path)
	canvas.set_meta("unity_name", root_path)
	if tree.has("scripts"):
		canvas.set_meta("unity_scripts", tree["scripts"])

	# Build root children inside canvas (and any visuals directly on root)
	_attach_node_visuals_and_children(canvas, tree, root_path, scale_factor, default_font, true)
	canvas.rebuild_indices()
	UnityWidgetControls.attach_all(canvas, tree)

	if open_dialog:
		canvas.activate_dialog()
	return canvas


static func _resolve_text_string(spec: Dictionary) -> String:
	var txt_spec: Dictionary = spec.get("text", {}) as Dictionary
	var raw_text := str(txt_spec.get("text", ""))
	if spec.has("i2"):
		var i2: Dictionary = spec["i2"] as Dictionary
		var term := str(i2.get("term", ""))
		if not term.is_empty():
			var tr_s := AssetRegistry.tr_i2(term, raw_text)
			if not tr_s.is_empty():
				raw_text = str(i2.get("prefix", "")) + tr_s + str(i2.get("suffix", ""))
				var mod_i := int(i2.get("mod", 0))
				if mod_i == 1:
					raw_text = raw_text.to_upper()
				elif mod_i == 2:
					raw_text = raw_text.to_lower()
	if bool(txt_spec.get("upper", false)):
		raw_text = raw_text.to_upper()
	return raw_text


static func _make_label(spec: Dictionary, ui_scale: float, default_font: Font) -> Label:
	var txt_spec: Dictionary = spec.get("text", {}) as Dictionary
	var lbl := Label.new()
	lbl.text = _resolve_text_string(spec)
	var fsz := maxi(8, int(round(float(txt_spec.get("font_size", 18.0)) * ui_scale)))
	lbl.add_theme_font_size_override("font_size", fsz)
	var col_a: Array = txt_spec.get("color", [1, 1, 1, 1])
	lbl.add_theme_color_override("font_color", Color(float(col_a[0]), float(col_a[1]), float(col_a[2]), float(col_a[3])))
	var use_bold := bool(txt_spec.get("bold", false)) or (spec.has("i2") and bool((spec["i2"] as Dictionary).get("bold", false)))
	var chosen_font := AssetRegistry.get_font("RobotoCondensed-Bold") if use_bold else default_font
	if chosen_font == null:
		chosen_font = default_font
	if chosen_font != null:
		lbl.add_theme_font_override("font", chosen_font)
	if bool(txt_spec.get("wrap", false)):
		lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART

	if spec.has("effect"):
		var ef: Dictionary = spec["effect"] as Dictionary
		var eca: Array = ef.get("color", [0, 0, 0, 0.8])
		var ecol := Color(float(eca[0]), float(eca[1]), float(eca[2]), float(eca[3]))
		if str(ef.get("kind", "")) == "outline":
			lbl.add_theme_color_override("font_outline_color", ecol)
			lbl.add_theme_constant_override("outline_size", 2)
		else:
			lbl.add_theme_color_override("font_shadow_color", ecol)
			lbl.add_theme_constant_override("shadow_offset_x", 1)
			lbl.add_theme_constant_override("shadow_offset_y", 2)

	var align := int(txt_spec.get("align", 514))
	if bool(txt_spec.get("tmp", false)):
		var ha := int(txt_spec.get("h_align", 0))
		var va := int(txt_spec.get("v_align", 0))
		if ha > 0:
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if (ha & 1) != 0 else (HORIZONTAL_ALIGNMENT_RIGHT if (ha & 4) != 0 else HORIZONTAL_ALIGNMENT_CENTER)
		elif align >= 256:
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if (align & 1) != 0 else (HORIZONTAL_ALIGNMENT_RIGHT if (align & 4) != 0 else HORIZONTAL_ALIGNMENT_CENTER)
		else:
			var rem := align % 4
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if rem == 0 else (HORIZONTAL_ALIGNMENT_RIGHT if rem == 2 else HORIZONTAL_ALIGNMENT_CENTER)
		if va > 0:
			lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP if (va & 256) != 0 else (VERTICAL_ALIGNMENT_BOTTOM if (va & 1024) != 0 else VERTICAL_ALIGNMENT_CENTER)
		elif align >= 256:
			lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP if (align & 256) != 0 else (VERTICAL_ALIGNMENT_BOTTOM if (align & 1024) != 0 else VERTICAL_ALIGNMENT_CENTER)
		else:
			var row_l := align / 4
			lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP if row_l == 0 else (VERTICAL_ALIGNMENT_BOTTOM if row_l >= 2 else VERTICAL_ALIGNMENT_CENTER)
	else:
		var col_i := align % 3
		var row_i := align / 3
		lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if col_i == 0 else (HORIZONTAL_ALIGNMENT_CENTER if col_i == 1 else HORIZONTAL_ALIGNMENT_RIGHT)
		lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP if row_i == 0 else (VERTICAL_ALIGNMENT_CENTER if row_i == 1 else VERTICAL_ALIGNMENT_BOTTOM)
	return lbl


static func _configure_unity_image(img: UnityImage, img_spec: Dictionary, flip_arr: Variant, ui_scale: float) -> void:
	var col_a: Array = img_spec.get("color", [1, 1, 1, 1])
	img.ui_scale = ui_scale
	img.image_type = int(img_spec.get("type", 0))
	img.tint_color = Color(float(col_a[0]), float(col_a[1]), float(col_a[2]), float(col_a[3]))
	img.ppu_mult = float(img_spec.get("ppu_mult", 1.0))
	img.preserve_aspect = bool(img_spec.get("preserve_aspect", false))
	img.fill_method = int(img_spec.get("fill_method", 4))
	img.fill_origin = int(img_spec.get("fill_origin", 0))
	img.fill_amount = float(img_spec.get("fill_amount", 1.0))
	img.fill_cw = bool(img_spec.get("fill_cw", true))
	if flip_arr is Array and (flip_arr as Array).size() >= 2:
		img.flip_x = bool((flip_arr as Array)[0])
		img.flip_y = bool((flip_arr as Array)[1])
	img.sprite_key = str(img_spec.get("sprite", ""))


static func _configure_layout_group(lg: UnityLayoutGroup, spec: Dictionary, ui_scale: float) -> void:
	var lay: Dictionary = spec.get("layout", {}) as Dictionary
	lg.layout_kind = str(lay.get("kind", "vert"))
	var pad: Array = lay.get("padding", [0, 0, 0, 0]) as Array
	if pad.size() >= 4:
		lg.padding_left = float(pad[0]) * ui_scale
		lg.padding_right = float(pad[1]) * ui_scale
		lg.padding_top = float(pad[2]) * ui_scale
		lg.padding_bottom = float(pad[3]) * ui_scale
	lg.child_alignment = int(lay.get("align", 0))
	if lg.layout_kind == "grid":
		var cs_a: Array = lay.get("cell_size", [100.0, 100.0]) as Array
		var sp_a: Array = lay.get("spacing", [0.0, 0.0]) as Array
		lg.grid_cell_size = Vector2(float(cs_a[0]) * ui_scale, float(cs_a[1]) * ui_scale)
		lg.spacing = Vector2(float(sp_a[0]) * ui_scale, float(sp_a[1]) * ui_scale)
		lg.grid_constraint = int(lay.get("constraint", 0))
		lg.grid_constraint_count = maxi(1, int(lay.get("constraint_count", 2)))
		lg.grid_start_axis = int(lay.get("start_axis", 0))
	else:
		var sp_f := float(lay.get("spacing", 0.0)) * ui_scale
		lg.spacing = Vector2(sp_f, sp_f)
		lg.child_control_width = bool(lay.get("ctrl_w", false))
		lg.child_control_height = bool(lay.get("ctrl_h", false))
		lg.child_force_expand_width = bool(lay.get("exp_w", false))
		lg.child_force_expand_height = bool(lay.get("exp_h", false))
		lg.reverse_arrangement = bool(lay.get("rev", false))
	if spec.has("size_fitter"):
		var sf: Dictionary = spec["size_fitter"] as Dictionary
		lg.fitter_h = int(sf.get("h", 0))
		lg.fitter_v = int(sf.get("v", 0))


static func _build_node(spec: Dictionary, parent_path: String, ui_scale: float, default_font: Font) -> Control:
	var node_name := str(spec.get("name", "Node"))
	var path := node_name if parent_path.is_empty() else (parent_path + "/" + node_name)
	var img_present := spec.has("image")
	var img_enabled := img_present and bool((spec["image"] as Dictionary).get("enabled", true))
	var txt_present := spec.has("text")
	var txt_enabled := txt_present and bool((spec["text"] as Dictionary).get("enabled", true))
	var has_btn := spec.has("button")
	var has_lay := spec.has("layout") and bool((spec["layout"] as Dictionary).get("enabled", true))
	var has_children := not (spec.get("children", []) as Array).is_empty()

	var ctrl: Control = null
	var start_disabled_leaf := false
	if has_lay:
		var lg := UnityLayoutGroup.new()
		_configure_layout_group(lg, spec, ui_scale)
		ctrl = lg
	elif txt_enabled and not img_enabled and not has_btn:
		ctrl = _make_label(spec, ui_scale, default_font)
	elif img_enabled:
		var ui_img := UnityImage.new()
		_configure_unity_image(ui_img, spec["image"] as Dictionary, spec.get("flip", []), ui_scale)
		ctrl = ui_img
	elif img_present and not img_enabled and not has_btn and not has_children:
		var ui_img2 := UnityImage.new()
		_configure_unity_image(ui_img2, spec["image"] as Dictionary, spec.get("flip", []), ui_scale)
		ctrl = ui_img2
		start_disabled_leaf = true
	elif txt_present and not txt_enabled and not has_btn and not has_children:
		ctrl = _make_label(spec, ui_scale, default_font)
		start_disabled_leaf = true
	else:
		ctrl = Control.new()

	ctrl.name = node_name.validate_node_name()
	ctrl.visible = bool(spec.get("active", true)) and not start_disabled_leaf
	ctrl.set_meta("unity_path", path)
	ctrl.set_meta("unity_name", node_name)
	if spec.has("scripts"):
		ctrl.set_meta("unity_scripts", spec["scripts"])

	UnityStateController.apply_unity_rect(ctrl, spec, ui_scale)

	# LayoutGroup can also carry a background Image natively!
	if has_lay and img_enabled:
		var bg_img := UnityImage.new()
		bg_img.name = "_ImgVisual"
		_configure_unity_image(bg_img, spec["image"] as Dictionary, spec.get("flip", []), ui_scale)
		bg_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		bg_img.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ctrl.add_child(bg_img)

	# LayoutElement metadata for 2-pass UnityLayoutGroup
	if spec.has("layout_elem"):
		var le: Dictionary = spec["layout_elem"] as Dictionary
		if bool(le.get("ignore", false)):
			ctrl.set_meta("unity_ignore_layout", true)
		if le.has("min_w"): ctrl.set_meta("unity_min_w", float(le["min_w"]) * ui_scale)
		if le.has("min_h"): ctrl.set_meta("unity_min_h", float(le["min_h"]) * ui_scale)
		if le.has("pref_w"): ctrl.set_meta("unity_pref_w", float(le["pref_w"]) * ui_scale)
		if le.has("pref_h"): ctrl.set_meta("unity_pref_h", float(le["pref_h"]) * ui_scale)
		if le.has("flex_w"): ctrl.set_meta("unity_flex_w", float(le["flex_w"]))
		if le.has("flex_h"): ctrl.set_meta("unity_flex_h", float(le["flex_h"]))
		var mw := maxf(float(le.get("min_w", -1.0)), float(le.get("pref_w", -1.0)))
		var mh := maxf(float(le.get("min_h", -1.0)), float(le.get("pref_h", -1.0)))
		if mw > 0.0 or mh > 0.0:
			ctrl.custom_minimum_size = Vector2(maxf(0.0, mw * ui_scale), maxf(0.0, mh * ui_scale))

	_attach_node_visuals_and_children(ctrl, spec, path, ui_scale, default_font, false)
	return ctrl


static func _attach_node_visuals_and_children(
	ctrl: Control,
	spec: Dictionary,
	path: String,
	ui_scale: float,
	default_font: Font,
	is_root: bool
) -> void:
	var img_enabled := spec.has("image") and bool((spec["image"] as Dictionary).get("enabled", true))
	var txt_enabled := spec.has("text") and bool((spec["text"] as Dictionary).get("enabled", true))
	var has_btn := spec.has("button")

	if is_root and img_enabled:
		var root_img := UnityImage.new()
		root_img.name = "_ImgVisual"
		_configure_unity_image(root_img, spec["image"] as Dictionary, spec.get("flip", []), ui_scale)
		root_img.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		root_img.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ctrl.add_child(root_img)

	if spec.has("canvas_group"):
		var cg: Dictionary = spec["canvas_group"] as Dictionary
		ctrl.modulate.a *= clampf(float(cg.get("alpha", 1.0)), 0.0, 1.0)

	if spec.has("mask"):
		ctrl.clip_contents = true
		if not bool((spec["mask"] as Dictionary).get("show", true)):
			if ctrl is UnityImage:
				(ctrl as UnityImage).tint_color.a = 0.0
			else:
				ctrl.self_modulate.a = 0.0

	if has_btn and img_enabled and ctrl is UnityImage:
		var bspec: Dictionary = spec["button"] as Dictionary
		if int(bspec.get("transition", 1)) == 1 and bspec.has("normal_color"):
			var nc: Array = bspec["normal_color"] as Array
			var ncol := Color(float(nc[0]), float(nc[1]), float(nc[2]), float(nc[3]))
			var ui_im := ctrl as UnityImage
			ui_im.tint_color = Color(
				ui_im.tint_color.r * ncol.r,
				ui_im.tint_color.g * ncol.g,
				ui_im.tint_color.b * ncol.b,
				ui_im.tint_color.a * ncol.a
			)

	var raycast := has_btn
	if img_enabled and bool((spec["image"] as Dictionary).get("raycast", false)):
		raycast = true
	if txt_enabled and bool((spec["text"] as Dictionary).get("raycast", false)):
		raycast = true
	ctrl.mouse_filter = Control.MOUSE_FILTER_STOP if raycast else Control.MOUSE_FILTER_IGNORE

	if txt_enabled and not (ctrl is Label):
		var lbl := _make_label(spec, ui_scale, default_font)
		lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ctrl.add_child(lbl)

	if has_btn:
		var bspec := spec["button"] as Dictionary
		var btn := Button.new()
		btn.name = "_BtnOverlay"
		btn.flat = true
		btn.focus_mode = Control.FOCUS_NONE
		btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		btn.disabled = not bool(bspec.get("interactable", true))
		var empty_sb := StyleBoxEmpty.new()
		btn.add_theme_stylebox_override("normal", empty_sb)
		btn.add_theme_stylebox_override("hover", empty_sb)
		btn.add_theme_stylebox_override("pressed", empty_sb)
		btn.add_theme_stylebox_override("disabled", empty_sb)
		ctrl.add_child(btn)

	for ch_v in (spec.get("children", []) as Array):
		if ch_v is Dictionary:
			var ch_ctrl := _build_node(ch_v as Dictionary, path, ui_scale, default_font)
			ctrl.add_child(ch_ctrl)
