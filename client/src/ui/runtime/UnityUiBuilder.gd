class_name UnityUiBuilder
extends RefCounted
## Exact 1-to-1 Unity RectTransform -> Godot Control compiler.
## Reconstructs Unity UI prefab hierarchies directly from ui.ldoepak with exact anchors,
## anchoredPosition, sizeDelta, pivot, 9-slice NinePatchRect, ASTC sprites, Text, and Buttons.

const DEFAULT_REF_RES := Vector2(1920.0, 1080.0)
const LDOE_REF_RES := Vector2(1334.0, 750.0)


class BuiltUi:
	extends RefCounted
	var root: Control = null
	var by_path: Dictionary = {}   # "Canvas/MainUi/AttackButton" -> Control
	var by_name: Dictionary = {}   # "AttackButton" -> Array[Control]
	var by_script: Dictionary = {} # "AttackController" -> Array[Control]
	var buttons: Dictionary = {}   # "AttackButton" -> BaseButton

	func find_first(node_name: String) -> Control:
		var arr: Variant = by_name.get(node_name, [])
		if arr is Array and not (arr as Array).is_empty():
			return (arr as Array)[0] as Control
		return null

	func find_by_script(script_name: String) -> Control:
		var arr: Variant = by_script.get(script_name, [])
		if arr is Array and not (arr as Array).is_empty():
			return (arr as Array)[0] as Control
		return null


static func build_from_pack(
	ui_key_or_name: String,
	target_viewport_size: Vector2 = Vector2(1280.0, 720.0),
	default_font: Font = null,
	open_dialog: bool = false,
	ref_res: Vector2 = DEFAULT_REF_RES
) -> BuiltUi:
	var tree := AssetRegistry.get_ui_tree(ui_key_or_name)
	if tree.is_empty():
		return null
	var built := build_from_tree(tree, target_viewport_size, default_font, ref_res)
	if open_dialog and built != null and built.root != null:
		activate_dialog(built)
	return built


static func build_prefab(
	ui_key_or_name: String,
	target_viewport_size: Vector2 = Vector2(1280.0, 720.0),
	ref_res: Vector2 = DEFAULT_REF_RES
) -> Control:
	var f := AssetRegistry.get_font("RobotoCondensed-Regular")
	var built := build_from_pack(ui_key_or_name, target_viewport_size, f, false, ref_res)
	return built.root if built != null else null


static func find_node(root: Node, target: String) -> Control:
	if root == null:
		return null
	if root.name == target and root is Control:
		return root as Control
	for ch in root.get_children():
		var hit := find_node(ch, target)
		if hit != null:
			return hit
	return null


static func find_label(root: Node) -> Label:
	if root == null:
		return null
	if root is Label:
		return root as Label
	for ch in root.get_children():
		var hit := find_label(ch)
		if hit != null:
			return hit
	return null


static func get_button(ctrl: Control) -> BaseButton:
	if ctrl == null:
		return null
	if ctrl is BaseButton:
		return ctrl as BaseButton
	var ov := ctrl.get_node_or_null("_BtnOverlay")
	if ov is BaseButton:
		return ov as BaseButton
	return null


static func activate_dialog(target: Variant) -> void:
	var root_ctrl: Control = null
	if target is BuiltUi:
		root_ctrl = (target as BuiltUi).root
	elif target is Control:
		root_ctrl = target as Control
	if root_ctrl == null:
		return
	root_ctrl.visible = true
	root_ctrl.modulate.a = 1.0
	for ch in root_ctrl.get_children():
		if ch is Control:
			var nm := str(ch.name)
			if nm == "Background" or nm == "Root" or nm == "Content" or nm == "Window" or nm == "Panel" or nm == "MainPanel":
				(ch as Control).visible = true
				(ch as Control).modulate.a = 1.0


static func build_from_tree(
	tree: Dictionary,
	target_viewport_size: Vector2 = Vector2(1280.0, 720.0),
	default_font: Font = null,
	ref_res: Vector2 = DEFAULT_REF_RES
) -> BuiltUi:
	var result := BuiltUi.new()
	var scale_factor := _compute_canvas_scale(tree, target_viewport_size, ref_res)
	result.root = _build_node(tree, "", result, scale_factor, default_font, true)
	return result


static func _compute_canvas_scale(root_tree: Dictionary, vp_size: Vector2, ref_res: Vector2 = DEFAULT_REF_RES) -> float:
	var cs: Dictionary = root_tree.get("canvas_scaler", {})
	if cs.is_empty():
		return vp_size.y / maxf(1.0, ref_res.y)
	var rr: Array = cs.get("ref_res", [ref_res.x, ref_res.y])
	var ref_w := maxf(1.0, float(rr[0]))
	var ref_h := maxf(1.0, float(rr[1]))
	var match_wh := clampf(float(cs.get("match", 0.5)), 0.0, 1.0)
	var log_w := log(vp_size.x / ref_w) / log(2.0)
	var log_h := log(vp_size.y / ref_h) / log(2.0)
	return pow(2.0, lerpf(log_w, log_h, match_wh))


static func _build_node(
	spec: Dictionary,
	parent_path: String,
	out: BuiltUi,
	ui_scale: float,
	default_font: Font,
	is_root: bool
) -> Control:
	var node_name := str(spec.get("name", "Node"))
	var path := node_name if parent_path.is_empty() else (parent_path + "/" + node_name)
	var has_img := spec.has("image")
	var has_txt := spec.has("text")
	var has_btn := spec.has("button")
	var has_lay := spec.has("layout")

	var ctrl: Control = null
	var use_layout := has_lay and not has_img and not has_txt and _should_use_layout_container(spec)
	if use_layout:
		ctrl = _make_layout_container(spec, ui_scale)
	elif has_txt and not has_img and not has_btn:
		ctrl = _make_label(spec["text"] as Dictionary, ui_scale, default_font)
	elif has_img:
		ctrl = _make_image(spec["image"] as Dictionary)
	else:
		ctrl = Control.new()

	ctrl.name = node_name.validate_node_name()
	ctrl.visible = bool(spec.get("active", true))

	if is_root:
		ctrl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	else:
		_apply_unity_rect(ctrl, spec, ui_scale)

	# CanvasGroup alpha & raycast control
	if spec.has("canvas_group"):
		var cg: Dictionary = spec["canvas_group"]
		ctrl.modulate.a *= clampf(float(cg.get("alpha", 1.0)), 0.0, 1.0)

	# Mask clipping — when Unity Mask has show_mask_graphic=false, hide the stencil image itself!
	if spec.has("mask"):
		ctrl.clip_contents = true
		if not bool((spec["mask"] as Dictionary).get("show", true)):
			ctrl.self_modulate.a = 0.0

	# Unity Button ColorTint normalColor multiplies into targetGraphic (self_modulate only!)
	if has_btn and has_img:
		var bspec: Dictionary = spec["button"] as Dictionary
		if int(bspec.get("transition", 1)) == 1 and bspec.has("normal_color"):
			var nc: Array = bspec["normal_color"] as Array
			var ncol := Color(float(nc[0]), float(nc[1]), float(nc[2]), float(nc[3]))
			ctrl.self_modulate = Color(
				ctrl.self_modulate.r * ncol.r,
				ctrl.self_modulate.g * ncol.g,
				ctrl.self_modulate.b * ncol.b,
				ctrl.self_modulate.a * ncol.a
			)

	# Mouse filter: only interactive/raycast-target controls intercept input
	var raycast := has_btn
	if has_img and bool((spec["image"] as Dictionary).get("raycast", false)):
		raycast = true
	if has_txt and bool((spec["text"] as Dictionary).get("raycast", false)):
		raycast = true
	ctrl.mouse_filter = Control.MOUSE_FILTER_STOP if raycast else Control.MOUSE_FILTER_IGNORE

	# If this node has BOTH image and text (rare), attach text child cleanly
	if has_txt and (has_img or has_btn):
		var lbl := _make_label(spec["text"] as Dictionary, ui_scale, default_font)
		lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		ctrl.add_child(lbl)

	# If this node has a Unity Button component, attach a transparent interactive BaseButton overlay
	if has_btn:
		var btn := Button.new()
		btn.name = "_BtnOverlay"
		btn.flat = true
		btn.focus_mode = Control.FOCUS_NONE
		btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		btn.disabled = not bool((spec["button"] as Dictionary).get("interactable", true))
		var empty_sb := StyleBoxEmpty.new()
		btn.add_theme_stylebox_override("normal", empty_sb)
		btn.add_theme_stylebox_override("hover", empty_sb)
		btn.add_theme_stylebox_override("pressed", empty_sb)
		btn.add_theme_stylebox_override("disabled", empty_sb)
		ctrl.add_child(btn)
		out.buttons[node_name] = btn
		out.buttons[path] = btn

	out.by_path[path] = ctrl
	if not out.by_name.has(node_name):
		out.by_name[node_name] = []
	(out.by_name[node_name] as Array).append(ctrl)
	for sc_v in (spec.get("scripts", []) as Array):
		var sc := str(sc_v)
		if not out.by_script.has(sc):
			out.by_script[sc] = []
		(out.by_script[sc] as Array).append(ctrl)

	var parent_sd: Array = spec.get("size_delta", [0.0, 0.0])
	var parent_h := maxf(0.0, float(parent_sd[1]) * ui_scale)
	for ch_v in (spec.get("children", []) as Array):
		if ch_v is Dictionary:
			var ch_d := ch_v as Dictionary
			var ch_ctrl := _build_node(ch_d, path, out, ui_scale, default_font, false)
			if ctrl is GridContainer or ctrl is HBoxContainer or ctrl is VBoxContainer:
				var sd_a: Array = ch_d.get("size_delta", [0.0, 0.0])
				if has_lay and str((spec["layout"] as Dictionary).get("kind", "")) == "grid":
					var cs_a: Array = (spec["layout"] as Dictionary).get("cell_size", [100.0, 100.0])
					ch_ctrl.custom_minimum_size = Vector2(float(cs_a[0]) * ui_scale, float(cs_a[1]) * ui_scale)
				elif float(sd_a[0]) > 1.0 and float(sd_a[1]) > 1.0:
					ch_ctrl.custom_minimum_size = Vector2(float(sd_a[0]) * ui_scale, float(sd_a[1]) * ui_scale)
				elif ctrl is HBoxContainer and parent_h > 4.0 and (ch_d.has("button") or ch_d.has("image") or ch_d.has("children")):
					var ch_w := float(sd_a[0]) * ui_scale if float(sd_a[0]) > 1.0 else parent_h
					var ch_h := float(sd_a[1]) * ui_scale if float(sd_a[1]) > 1.0 else parent_h
					ch_ctrl.custom_minimum_size = Vector2(ch_w, ch_h)
			ctrl.add_child(ch_ctrl)

	return ctrl


static func _should_use_layout_container(spec: Dictionary) -> bool:
	var lay: Dictionary = spec.get("layout", {}) as Dictionary
	var kind := str(lay.get("kind", ""))
	var children: Array = spec.get("children", []) as Array
	var active_pos: Array[Vector2] = []
	for ch_v in children:
		if not (ch_v is Dictionary):
			continue
		var ch := ch_v as Dictionary
		if not bool(ch.get("active", true)):
			continue
		var nm := str(ch.get("name", "")).to_lower()
		if nm == "bg" or nm == "background" or nm == "separatorline":
			return false
		var ap: Array = ch.get("anchored_pos", [0.0, 0.0])
		active_pos.append(Vector2(float(ap[0]), float(ap[1])))
	if kind == "grid":
		return true
	# If Unity already baked distinct child RectTransform positions, preserve them 1-to-1!
	if active_pos.size() >= 2:
		var p0 := active_pos[0]
		for i in range(1, active_pos.size()):
			if active_pos[i].distance_to(p0) > 2.0:
				return false
	return true


static func _make_layout_container(spec: Dictionary, s: float) -> Control:
	var lay: Dictionary = spec.get("layout", {}) as Dictionary
	var kind := str(lay.get("kind", "vert"))
	if kind == "grid":
		var g := GridContainer.new()
		var cc := maxi(1, int(lay.get("constraint_count", 2)))
		g.columns = cc
		var sp_a: Array = lay.get("spacing", [0.0, 0.0])
		g.add_theme_constant_override("h_separation", int(round(float(sp_a[0]) * s)))
		g.add_theme_constant_override("v_separation", int(round(float(sp_a[1]) * s)))
		return g
	var sd: Array = spec.get("size_delta", [0.0, 0.0])
	var align_i := int(lay.get("align", 0))
	var is_horiz := (kind == "horiz")
	if kind == "box":
		is_horiz = (align_i in [3, 4, 5]) or (float(sd[1]) > 0.0 and float(sd[1]) <= 96.0)
	if is_horiz:
		var h := HBoxContainer.new()
		h.add_theme_constant_override("separation", int(round(float(lay.get("spacing", 0.0)) * s)))
		var col_a := align_i % 3
		h.alignment = BoxContainer.ALIGNMENT_BEGIN if col_a == 0 else (BoxContainer.ALIGNMENT_CENTER if col_a == 1 else BoxContainer.ALIGNMENT_END)
		return h
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", int(round(float(lay.get("spacing", 0.0)) * s)))
	return v


static func _apply_unity_rect(ctrl: Control, spec: Dictionary, s: float) -> void:
	var amin: Array = spec.get("anchor_min", [0.5, 0.5])
	var amax: Array = spec.get("anchor_max", [0.5, 0.5])
	var apos: Array = spec.get("anchored_pos", [0.0, 0.0])
	var sdel: Array = spec.get("size_delta", [0.0, 0.0])
	var piv: Array = spec.get("pivot", [0.5, 0.5])
	var sc: Array = spec.get("scale", [1.0, 1.0])

	var ax0 := float(amin[0])
	var ay0 := float(amin[1])
	var ax1 := float(amax[0])
	var ay1 := float(amax[1])
	var px := float(piv[0])
	var py := float(piv[1])
	var pos_x := float(apos[0]) * s
	var pos_y := float(apos[1]) * s
	var sd_x := float(sdel[0]) * s
	var sd_y := float(sdel[1]) * s

	# Exact Unity (Y-up) -> Godot (Y-down) RectTransform bijection:
	ctrl.anchor_left = ax0
	ctrl.anchor_right = ax1
	ctrl.anchor_top = 1.0 - ay1
	ctrl.anchor_bottom = 1.0 - ay0
	ctrl.offset_left = pos_x - sd_x * px
	ctrl.offset_right = pos_x + sd_x * (1.0 - px)
	ctrl.offset_top = -(pos_y + sd_y * (1.0 - py))
	ctrl.offset_bottom = -(pos_y - sd_y * py)

	var sx := float(sc[0])
	var sy := float(sc[1])
	if not is_equal_approx(sx, 1.0) or not is_equal_approx(sy, 1.0):
		ctrl.scale = Vector2(sx, sy)
	var rot_z := float(spec.get("rot_z", 0.0))
	if absf(rot_z) > 0.01:
		# Unity +Z rotation is CCW (Y-up); Godot +rotation is CW (Y-down) -> negate!
		ctrl.rotation = deg_to_rad(-rot_z)
		ctrl.pivot_offset = Vector2(maxf(0.0, sd_x) * px, maxf(0.0, sd_y) * (1.0 - py))


static func _make_image(img_spec: Dictionary) -> Control:
	var col_a: Array = img_spec.get("color", [1, 1, 1, 1])
	var col := Color(float(col_a[0]), float(col_a[1]), float(col_a[2]), float(col_a[3]))
	var spr_key := str(img_spec.get("sprite", ""))
	var img_type := int(img_spec.get("type", 0)) # 0=Simple, 1=Sliced, 2=Tiled, 3=Filled
	var spr := AssetRegistry.get_sprite(spr_key) if not spr_key.is_empty() else {}

	if spr.is_empty():
		var cr := ColorRect.new()
		cr.color = col
		return cr

	var atlas := spr["atlas"] as Texture2D
	var mat := spr["material"] as ShaderMaterial
	var border: Vector4 = spr["border"] as Vector4

	if img_type == 1 and bool(spr["has_border"]):
		var np := NinePatchRect.new()
		np.texture = atlas
		np.patch_margin_left = int(round(border.x))
		np.patch_margin_bottom = int(round(border.y))
		np.patch_margin_right = int(round(border.z))
		np.patch_margin_top = int(round(border.w))
		np.self_modulate = col
		if mat != null:
			np.material = mat
		return np

	var tr := TextureRect.new()
	tr.texture = atlas
	tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED if bool(img_spec.get("preserve_aspect", false)) else TextureRect.STRETCH_SCALE
	tr.self_modulate = col
	if mat != null:
		tr.material = mat
	return tr


static func _make_label(txt_spec: Dictionary, ui_scale: float, default_font: Font) -> Label:
	var lbl := Label.new()
	lbl.text = str(txt_spec.get("text", ""))
	var fsz := maxi(8, int(round(float(txt_spec.get("font_size", 18.0)) * ui_scale)))
	lbl.add_theme_font_size_override("font_size", fsz)
	var col_a: Array = txt_spec.get("color", [1, 1, 1, 1])
	lbl.add_theme_color_override("font_color", Color(float(col_a[0]), float(col_a[1]), float(col_a[2]), float(col_a[3])))
	if default_font != null:
		lbl.add_theme_font_override("font", default_font)

	var align := int(txt_spec.get("align", 514))
	if bool(txt_spec.get("tmp", false)):
		var ha := int(txt_spec.get("h_align", 0))
		var va := int(txt_spec.get("v_align", 0))
		if ha > 0:
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if (ha & 1) != 0 else (HORIZONTAL_ALIGNMENT_RIGHT if (ha & 4) != 0 else HORIZONTAL_ALIGNMENT_CENTER)
		elif align >= 256:
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if (align & 1) != 0 else (HORIZONTAL_ALIGNMENT_RIGHT if (align & 4) != 0 else HORIZONTAL_ALIGNMENT_CENTER)
		else:
			# Legacy TMP alignment (0=TL,1=TC,2=TR, 4=ML,5=MC,6=MR, 8=BL,9=BC,10=BR)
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
		# Unity TextAnchor (0..8 = UL, UC, UR, ML, MC, MR, LL, LC, LR)
		var col_i := align % 3
		var row_i := align / 3
		lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT if col_i == 0 else (HORIZONTAL_ALIGNMENT_CENTER if col_i == 1 else HORIZONTAL_ALIGNMENT_RIGHT)
		lbl.vertical_alignment = VERTICAL_ALIGNMENT_TOP if row_i == 0 else (VERTICAL_ALIGNMENT_CENTER if row_i == 1 else VERTICAL_ALIGNMENT_BOTTOM)
	return lbl
