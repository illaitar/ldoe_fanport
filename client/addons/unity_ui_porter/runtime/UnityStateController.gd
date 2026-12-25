@tool
class_name UnityStateController
extends RefCounted
## Executes Kefir Unity UI StateGroup / State* transitions on UnityCanvas trees.


static func apply_group(canvas: UnityCanvas, group_key: String, state_idx_or_name: Variant) -> bool:
	if canvas == null:
		return false
	var sg: Variant = canvas.state_groups.get(group_key, null)
	if not (sg is Dictionary):
		return false
	var elems: Array = (sg as Dictionary).get("elements", []) as Array
	for e_v in elems:
		if not (e_v is Dictionary):
			continue
		var e := e_v as Dictionary
		var ctrl := canvas.by_path.get(str(e.get("target", "")), null) as Control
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
		apply_entry(ctrl, str(e.get("kind", "")), st_dict, canvas.ui_scale)
	return true


static func apply_entry(ctrl: Control, kind: String, st: Dictionary, ui_scale: float) -> void:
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
					var col := Color(float(ca[0]), float(ca[1]), float(ca[2]), float(ca[3]))
					if ctrl is UnityImage:
						(ctrl as UnityImage).tint_color = col
					else:
						ctrl.self_modulate = col
			var spk := str(st.get("sprite", ""))
			if not spk.is_empty():
				if ctrl is UnityImage:
					(ctrl as UnityImage).set_sprite_by_key(spk)
				elif ctrl is TextureRect or ctrl is NinePatchRect:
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
					elif ctrl is UnityImage:
						(ctrl as UnityImage).tint_color = c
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
			apply_unity_rect(ctrl, st, ui_scale)


static func apply_unity_rect(ctrl: Control, spec: Dictionary, s: float) -> void:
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
	ctrl.set_meta("unity_scaled_sd", Vector2(maxf(0.0, sd_x), maxf(0.0, sd_y)))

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
