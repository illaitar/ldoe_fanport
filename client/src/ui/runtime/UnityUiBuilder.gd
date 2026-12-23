class_name UnityUiBuilder
extends RefCounted
## Exact 1-to-1 Unity RectTransform -> Godot Control compiler (v2).
## Supports: exact H/V/Grid layouts, LayoutElement, ContentSizeFitter, I2.Loc.Localize,
## Image.Type.Filled (H/V/Radial GPU shader), UIFlippable, Button ColorBlock/SpriteState,
## and Kefir StateGroup / State* UI state machines directly from packs/ui.ldoepak.

const DEFAULT_REF_RES := Vector2(1920.0, 1080.0)
const LDOE_REF_RES := Vector2(1334.0, 750.0)


class BuiltUi:
	extends RefCounted
	var root: Control = null
	var ui_scale: float = 1.0
	var by_path: Dictionary = {}        # "UI_MainScreen/Root/HealthPanel" -> Control
	var by_name: Dictionary = {}        # "Button_Attack" -> Array[Control]
	var by_script: Dictionary = {}      # "AttackController" -> Array[Control]
	var buttons: Dictionary = {}        # "Button_Attack" -> BaseButton
	var state_groups: Dictionary = {}   # group_path or group_name -> Dictionary

	func find_first(node_name: String) -> Control:
		var arr: Variant = by_name.get(node_name, [])
		if arr is Array and not (arr as Array).is_empty():
			return (arr as Array)[0] as Control
		return null

	func find_by_path(path: String) -> Control:
		return by_path.get(path, null) as Control

	func find_by_script(script_name: String) -> Control:
		var arr: Variant = by_script.get(script_name, [])
		if arr is Array and not (arr as Array).is_empty():
			return (arr as Array)[0] as Control
		return null

	func find_all_by_script(script_name: String) -> Array:
		var arr: Variant = by_script.get(script_name, [])
		return arr as Array if arr is Array else []

	func set_state(group_key: String, state_idx_or_name: Variant) -> bool:
		var sg: Variant = state_groups.get(group_key, null)
		if not (sg is Dictionary):
			return false
		var sgd := sg as Dictionary
		var elems: Array = sgd.get("elements", []) as Array
		for e_v in elems:
			if not (e_v is Dictionary):
				continue
			var e := e_v as Dictionary
			var ctrl := by_path.get(str(e.get("target", "")), null) as Control
			if ctrl == null:
				continue
			var states: Array = e.get("states", []) as Array
			if states.is_empty():
				continue
			var st_dict: Dictionary = {}
			if state_idx_or_name is int:
				var idx := clampi(int(state_idx_or_name), 0, states.size() - 1)
				st_dict = states[idx] as Dictionary
			elif state_idx_or_name is String:
				var want := str(state_idx_or_name)
				for sv in states:
					if sv is Dictionary and str((sv as Dictionary).get("name", "")) == want:
						st_dict = sv as Dictionary
						break
				if st_dict.is_empty():
					continue
			UnityUiBuilder.apply_state_entry(ctrl, str(e.get("kind", "")), st_dict, ui_scale)
		return true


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


static func set_image_fill(ctrl: Control, fill_amount: float) -> void:
	if ctrl == null:
		return
	var fa := clampf(fill_amount, 0.0, 1.0)
	if ctrl.material is ShaderMaterial:
		(ctrl.material as ShaderMaterial).set_shader_parameter("fill_amount", fa)
	else:
		# Fallback for non-shader ColorRect fill
		ctrl.anchor_right = fa


static func apply_state_entry(ctrl: Control, kind: String, st: Dictionary, ui_scale: float) -> void:
	if ctrl == null or st.is_empty():
		return
	match kind:
		"StateGameObject":
			if st.has("active"):
				ctrl.visible = bool(st["active"])
		"StateImage":
			if st.has("enable"):
				ctrl.visible = bool(st["enable"])
			if st.has("color"):
				var ca: Array = st["color"] as Array
				if ca.size() >= 4:
					ctrl.self_modulate = Color(float(ca[0]), float(ca[1]), float(ca[2]), float(ca[3]))
			var spk := str(st.get("sprite", ""))
			if not spk.is_empty() and (ctrl is TextureRect or ctrl is NinePatchRect):
				var spr := AssetRegistry.get_sprite(spk)
				if not spr.is_empty():
					if ctrl is TextureRect:
						(ctrl as TextureRect).texture = spr["atlas"] as Texture2D
					elif ctrl is NinePatchRect:
						(ctrl as NinePatchRect).texture = spr["atlas"] as Texture2D
					if spr["material"] != null:
						ctrl.material = spr["material"] as ShaderMaterial
		"StateGraphicColor":
			if st.has("enable"):
				ctrl.visible = bool(st["enable"])
			if st.has("color"):
				var ca: Array = st["color"] as Array
				if ca.size() >= 4:
					var c := Color(float(ca[0]), float(ca[1]), float(ca[2]), float(ca[3]))
					if ctrl is Label:
						(ctrl as Label).add_theme_color_override("font_color", c)
					else:
						ctrl.self_modulate = c
		"StateCustomTextColor":
			if st.has("enable"):
				ctrl.visible = bool(st["enable"])
			if st.has("color"):
				var ca: Array = st["color"] as Array
				if ca.size() >= 4:
					var c := Color(float(ca[0]), float(ca[1]), float(ca[2]), float(ca[3]))
					if ctrl is Label:
						(ctrl as Label).add_theme_color_override("font_color", c)
		"StateRectTransform":
			_apply_unity_rect(ctrl, st, ui_scale)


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
	result.ui_scale = scale_factor
	if default_font == null:
		default_font = AssetRegistry.get_font("RobotoCondensed-Regular")
	result.root = _build_node(tree, "", result, scale_factor, default_font, true)

	# Register Kefir StateGroups (by exact path and short name)
	for sg_v in (tree.get("state_groups", []) as Array):
		if sg_v is Dictionary:
			var sg := sg_v as Dictionary
			var sp := str(sg.get("path", ""))
			var sn := str(sg.get("name", ""))
			if not sp.is_empty():
				result.state_groups[sp] = sg
			if not sn.is_empty() and not result.state_groups.has(sn):
				result.state_groups[sn] = sg
	return result


static func _compute_canvas_scale(root_tree: Dictionary, vp_size: Vector2, ref_res: Vector2 = DEFAULT_REF_RES) -> float:
	var cs: Dictionary = root_tree.get("canvas_scaler", {})
	if cs.is_empty():
		return vp_size.y / maxf(1.0, ref_res.y)
	var rr: Array = cs.get("ref_res", [ref_res.x, ref_res.y])
	var ref_w := maxf(1.0, float(rr[0]))
	var ref_h := maxf(1.0, float(rr[1]))
	# LDoE Unity scenes store ref_res=(750,1334) while running landscape -> orient to match viewport!
	if vp_size.x > vp_size.y and ref_w < ref_h:
		var tmp := ref_w
		ref_w = ref_h
		ref_h = tmp
	var match_wh := clampf(float(cs.get("match", 0.5)), 0.0, 1.0)
	var log_w := log(vp_size.x / ref_w) / log(2.0)
	var log_h := log(vp_size.y / ref_h) / log(2.0)
	return pow(2.0, lerpf(log_w, log_h, match_wh))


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
	var img_present := spec.has("image")
	var img_enabled := img_present and bool((spec["image"] as Dictionary).get("enabled", true))
	var txt_present := spec.has("text")
	var txt_enabled := txt_present and bool((spec["text"] as Dictionary).get("enabled", true))
	var has_img := img_enabled
	var has_txt := txt_enabled
	var has_btn := spec.has("button")
	var has_lay := spec.has("layout") and bool((spec["layout"] as Dictionary).get("enabled", true))
	var has_children := not (spec.get("children", []) as Array).is_empty()

	var ctrl: Control = null
	var use_layout := has_lay and not has_img and not has_txt and _should_use_layout_container(spec)
	var start_disabled_leaf := false
	if use_layout:
		ctrl = _make_layout_container(spec, ui_scale)
	elif has_txt and not has_img and not has_btn:
		ctrl = _make_label(spec, ui_scale, default_font)
	elif has_img:
		ctrl = _make_image(spec["image"] as Dictionary, spec.get("flip", []))
	elif img_present and not img_enabled and not has_btn and not has_children:
		ctrl = _make_image(spec["image"] as Dictionary, spec.get("flip", []), true)
		start_disabled_leaf = true
	elif txt_present and not txt_enabled and not has_btn and not has_children:
		ctrl = _make_label(spec, ui_scale, default_font)
		start_disabled_leaf = true
	else:
		ctrl = Control.new()

	ctrl.name = node_name.validate_node_name()
	ctrl.visible = bool(spec.get("active", true)) and not start_disabled_leaf

	if is_root:
		ctrl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	else:
		_apply_unity_rect(ctrl, spec, ui_scale)

	# Respect Unity LayoutElement explicit min/preferred/flexible sizing
	if spec.has("layout_elem"):
		var le: Dictionary = spec["layout_elem"] as Dictionary
		var mw := maxf(float(le.get("min_w", -1.0)), float(le.get("pref_w", -1.0)))
		var mh := maxf(float(le.get("min_h", -1.0)), float(le.get("pref_h", -1.0)))
		if mw > 0.0 or mh > 0.0:
			ctrl.custom_minimum_size = Vector2(maxf(0.0, mw * ui_scale), maxf(0.0, mh * ui_scale))
		var fw := float(le.get("flex_w", -1.0))
		var fh := float(le.get("flex_h", -1.0))
		if fw > 0.0:
			ctrl.size_flags_horizontal |= Control.SIZE_EXPAND
			ctrl.size_flags_stretch_ratio = fw
		if fh > 0.0:
			ctrl.size_flags_vertical |= Control.SIZE_EXPAND
			ctrl.size_flags_stretch_ratio = fh

	# CanvasGroup alpha & raycast control
	if spec.has("canvas_group"):
		var cg: Dictionary = spec["canvas_group"]
		ctrl.modulate.a *= clampf(float(cg.get("alpha", 1.0)), 0.0, 1.0)

	# Mask / RectMask2D clipping
	if spec.has("mask"):
		ctrl.clip_contents = true
		if not bool((spec["mask"] as Dictionary).get("show", true)):
			ctrl.self_modulate.a = 0.0

	# Unity Button ColorTint normalColor multiplies into targetGraphic (self_modulate only)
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

	if has_txt and (has_img or has_btn):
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
		# Wire press color tint feedback directly on target graphic!
		if has_img and int(bspec.get("transition", 1)) == 1 and bspec.has("pressed_color"):
			var base_col := ctrl.self_modulate
			var pc_a: Array = bspec["pressed_color"] as Array
			var pcol := Color(float(pc_a[0]), float(pc_a[1]), float(pc_a[2]), float(pc_a[3]))
			btn.button_down.connect(func() -> void: ctrl.self_modulate = base_col * pcol)
			btn.button_up.connect(func() -> void: ctrl.self_modulate = base_col)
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
				elif ch_ctrl.custom_minimum_size == Vector2.ZERO:
					if float(sd_a[0]) > 1.0 and float(sd_a[1]) > 1.0:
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
	if kind == "grid":
		return true
	var children: Array = spec.get("children", []) as Array
	var active_pos: Array[Vector2] = []
	for ch_v in children:
		if not (ch_v is Dictionary):
			continue
		var ch := ch_v as Dictionary
		if not bool(ch.get("active", true)):
			continue
		var le: Dictionary = ch.get("layout_elem", {}) as Dictionary
		if bool(le.get("ignore", false)):
			return false
		var nm := str(ch.get("name", "")).to_lower()
		if nm == "bg" or nm == "background" or nm == "separatorline":
			return false
		var ap: Array = ch.get("anchored_pos", [0.0, 0.0])
		active_pos.append(Vector2(float(ap[0]), float(ap[1])))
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
		g.columns = maxi(1, int(lay.get("constraint_count", 2)))
		var sp_a: Array = lay.get("spacing", [0.0, 0.0])
		g.add_theme_constant_override("h_separation", int(round(float(sp_a[0]) * s)))
		g.add_theme_constant_override("v_separation", int(round(float(sp_a[1]) * s)))
		return g
	var align_i := int(lay.get("align", 0))
	if kind == "horiz":
		var h := HBoxContainer.new()
		h.add_theme_constant_override("separation", int(round(float(lay.get("spacing", 0.0)) * s)))
		var col_a := align_i % 3
		h.alignment = BoxContainer.ALIGNMENT_BEGIN if col_a == 0 else (BoxContainer.ALIGNMENT_CENTER if col_a == 1 else BoxContainer.ALIGNMENT_END)
		return h
	var v := VBoxContainer.new()
	v.add_theme_constant_override("separation", int(round(float(lay.get("spacing", 0.0)) * s)))
	var row_a := align_i / 3
	v.alignment = BoxContainer.ALIGNMENT_BEGIN if row_a == 0 else (BoxContainer.ALIGNMENT_CENTER if row_a == 1 else BoxContainer.ALIGNMENT_END)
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

	ctrl.anchor_left = ax0
	ctrl.anchor_right = ax1
	ctrl.anchor_top = 1.0 - ay1
	ctrl.anchor_bottom = 1.0 - ay0
	ctrl.offset_left = pos_x - sd_x * px
	ctrl.offset_right = pos_x + sd_x * (1.0 - px)
	ctrl.offset_top = -(pos_y + sd_y * (1.0 - py))
	ctrl.offset_bottom = -(pos_y - sd_y * py)
	ctrl.grow_horizontal = Control.GROW_DIRECTION_BEGIN if px > 0.75 else (Control.GROW_DIRECTION_END if px < 0.25 else Control.GROW_DIRECTION_BOTH)
	ctrl.grow_vertical = Control.GROW_DIRECTION_BEGIN if py < 0.25 else (Control.GROW_DIRECTION_END if py > 0.75 else Control.GROW_DIRECTION_BOTH)

	var sx := float(sc[0])
	var sy := float(sc[1])
	var rot_z := float(spec.get("rot_z", 0.0))
	var has_scale := (not is_equal_approx(sx, 1.0)) or (not is_equal_approx(sy, 1.0))
	var has_rot := absf(rot_z) > 0.01
	if has_scale or has_rot:
		ctrl.pivot_offset = Vector2(maxf(0.0, sd_x) * px, maxf(0.0, sd_y) * (1.0 - py))
		var piv_x := px
		var piv_y := 1.0 - py
		ctrl.resized.connect(func() -> void:
			ctrl.pivot_offset = Vector2(ctrl.size.x * piv_x, ctrl.size.y * piv_y)
		)
	if has_scale:
		ctrl.scale = Vector2(sx, sy)
	if has_rot:
		ctrl.rotation = deg_to_rad(-rot_z)


static func _make_image(img_spec: Dictionary, flip_arr: Variant = null, force_texture_rect: bool = false) -> Control:
	var col_a: Array = img_spec.get("color", [1, 1, 1, 1])
	var col := Color(float(col_a[0]), float(col_a[1]), float(col_a[2]), float(col_a[3]))
	var spr_key := str(img_spec.get("sprite", ""))
	var img_type := int(img_spec.get("type", 0)) # 0=Simple, 1=Sliced, 2=Tiled, 3=Filled
	var spr := AssetRegistry.get_sprite(spr_key) if not spr_key.is_empty() else {}
	var fx := (flip_arr is Array and (flip_arr as Array).size() >= 1 and bool((flip_arr as Array)[0]))
	var fy := (flip_arr is Array and (flip_arr as Array).size() >= 2 and bool((flip_arr as Array)[1]))

	if spr.is_empty():
		if force_texture_rect:
			var tr_empty := TextureRect.new()
			tr_empty.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
			tr_empty.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			tr_empty.self_modulate = col
			return tr_empty
		var cr := ColorRect.new()
		cr.color = col
		return cr

	var atlas := spr["atlas"] as Texture2D
	var need_unique_mat := (img_type == 3) or fx or fy
	var mat: ShaderMaterial = AssetRegistry.make_unique_ui_material(spr) if need_unique_mat else (spr["material"] as ShaderMaterial)
	if mat != null and need_unique_mat:
		if fx:
			mat.set_shader_parameter("flip_x", 1.0)
		if fy:
			mat.set_shader_parameter("flip_y_ui", 1.0)
		if img_type == 3:
			mat.set_shader_parameter("fill_method", int(img_spec.get("fill_method", 0)))
			mat.set_shader_parameter("fill_origin", int(img_spec.get("fill_origin", 0)))
			mat.set_shader_parameter("fill_amount", clampf(float(img_spec.get("fill_amount", 1.0)), 0.0, 1.0))
			mat.set_shader_parameter("fill_cw", 1.0 if bool(img_spec.get("fill_cw", true)) else 0.0)

	var border: Vector4 = spr["border"] as Vector4
	if img_type == 1 and bool(spr["has_border"]):
		var np := NinePatchRect.new()
		np.texture = atlas
		np.patch_margin_left = int(round(border.z if fx else border.x))
		np.patch_margin_bottom = int(round(border.w if fy else border.y))
		np.patch_margin_right = int(round(border.x if fx else border.z))
		np.patch_margin_top = int(round(border.y if fy else border.w))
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
