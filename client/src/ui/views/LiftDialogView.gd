class_name LiftDialogView
extends Control
## 1-to-1 Bunker Alfa Elevator Floor Selector bound directly to APK 635c08481939acaec8ce5c480954dd76/LiftDialog.

signal floor_selected(target_floor: int)
signal closed()

const PREFAB_KEY: String = "635c08481939acaec8ce5c480954dd76/LiftDialog"

var _apk_root: Control = null
var _current_floor: int = 1
var _timer_lbl: Label = null


func _ready() -> void:
	name = "LiftDialogView"
	set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	visible = false
	var dim := ColorRect.new()
	dim.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	dim.color = Color(0.02, 0.03, 0.03, 0.72)
	add_child(dim)
	_apk_root = UnityUiBuilder.build_prefab(PREFAB_KEY)
	if _apk_root != null:
		UnityUiBuilder.activate_dialog(_apk_root)
		add_child(_apk_root)
		_wire_apk_nodes()


func open_for_floor(cur_floor: int) -> void:
	_current_floor = cur_floor
	visible = true
	InputHub.set_gameplay_blocked(true)
	_refresh_buttons()


func close_dialog() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	closed.emit()


func _wire_apk_nodes() -> void:
	var header := _find_first(_apk_root, "Header")
	if header != null:
		var lbl := _find_label(header)
		if lbl != null:
			lbl.text = "ЛИФТ «АЛЬФА»"
			lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
			lbl.add_theme_font_size_override("font_size", 22)
	var bg := UnityUiBuilder.get_button(_find_first(_apk_root, "Background"))
	if bg != null:
		bg.pressed.connect(close_dialog)
	var cancel_ctrl := _find_first(_apk_root, "ButtonCancel")
	var cancel := UnityUiBuilder.get_button(cancel_ctrl)
	if cancel != null:
		cancel.pressed.connect(close_dialog)
	if cancel_ctrl != null:
		var cl := _find_label(cancel_ctrl)
		if cl != null:
			cl.text = "ОТМЕНА"
			cl.add_theme_color_override("font_color", Color.WHITE)

	for i in range(6):
		var bctrl := _find_first(_apk_root, "Button%d" % i)
		if bctrl != null:
			var bl := _find_label(bctrl)
			if bl != null:
				bl.add_theme_color_override("font_color", Color.WHITE if i < 5 else Color(0.68, 0.70, 0.70))
			if i == 5:
				bctrl.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
				if bl != null:
					bl.offset_left -= 6.0; bl.offset_top -= 5.0
				var f5 := Panel.new()
				f5.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				f5.mouse_filter = Control.MOUSE_FILTER_IGNORE
				f5.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.20, 0.24, 0.23, 0.96), Color(0.56, 0.64, 0.62, 0.94), 2, 3))
				bctrl.add_child(f5)
				bctrl.move_child(f5, 0)
				var lk := TextureRect.new()
				lk.anchor_left = 1.0; lk.anchor_right = 1.0; lk.anchor_top = 1.0; lk.anchor_bottom = 1.0
				lk.offset_left = -20.0; lk.offset_right = -5.0; lk.offset_top = -20.0; lk.offset_bottom = -5.0
				lk.mouse_filter = Control.MOUSE_FILTER_IGNORE
				if not UiSpriteHelper.apply_sprite(lk, "Icon_Lock_Small"):
					UiSpriteHelper.apply_sprite(lk, "Icon_Lock")
				lk.modulate = Color(0.90, 0.84, 0.58, 0.96)
				bctrl.add_child(lk)
		var btn := UnityUiBuilder.get_button(bctrl)
		if btn != null:
			var f_idx := i
			btn.pressed.connect(func() -> void:
				if f_idx >= 5:
					EventBus.toast_requested.emit("Этаж 5 заблокирован!")
					return
				if f_idx == _current_floor:
					close_dialog()
					return
				AudioHub.play_sfx("sounds_bunker_bravo_elevator2", -2.0)
				close_dialog()
				floor_selected.emit(f_idx)
			)

	# 48h Bunker cycle countdown footer inside crisp dark pill
	var timer_pill := PanelContainer.new()
	timer_pill.anchor_left = 0.5; timer_pill.anchor_right = 0.5
	timer_pill.anchor_top = 0.84; timer_pill.anchor_bottom = 0.84
	timer_pill.offset_left = -260; timer_pill.offset_right = 260; timer_pill.offset_top = -18; timer_pill.offset_bottom = 22
	timer_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.06, 0.08, 0.08, 0.88), Color(0.28, 0.42, 0.38, 0.78), 1, 4))
	add_child(timer_pill)
	_timer_lbl = Label.new()
	_timer_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_timer_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_timer_lbl.add_theme_font_size_override("font_size", 16)
	_timer_lbl.add_theme_color_override("font_color", Color(0.90, 0.96, 0.88))
	if UiSpriteHelper.font_bold() != null:
		_timer_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	timer_pill.add_child(_timer_lbl)


func _refresh_buttons() -> void:
	if _apk_root == null:
		return
	for i in range(6):
		var btn := _find_first(_apk_root, "Button%d" % i)
		if btn != null:
			if i == _current_floor:
				btn.self_modulate = Color(0.32, 0.88, 0.52, 1.0)
			elif i == 5:
				btn.self_modulate = Color(0.0, 0.0, 0.0, 0.0)
			else:
				btn.self_modulate = Color(0.86, 0.94, 0.94, 1.0)
			var parent_item := btn.get_parent()
			if parent_item != null:
				var arrow := parent_item.get_node_or_null("Image") as Control
				if arrow != null:
					arrow.visible = false
			var badge := btn.get_node_or_null("_CurFloorArrow") as Label
			if badge == null:
				badge = Label.new()
				badge.name = "_CurFloorArrow"
				badge.text = "▶"
				badge.anchor_left = 0.0; badge.anchor_right = 0.0
				badge.anchor_top = 0.5; badge.anchor_bottom = 0.5
				badge.offset_left = -22.0; badge.offset_right = -4.0
				badge.offset_top = -12.0; badge.offset_bottom = 12.0
				badge.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				badge.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				badge.add_theme_font_size_override("font_size", 16)
				badge.add_theme_color_override("font_color", Color(0.32, 0.98, 0.48))
				badge.mouse_filter = Control.MOUSE_FILTER_IGNORE
				btn.add_child(badge)
			badge.visible = (i == _current_floor)


func _process(_delta: float) -> void:
	if visible and _timer_lbl != null:
		var rem_s := WorldState.get_bunker_reset_remaining_str()
		if rem_s == "Закрыт" or not WorldState.bunker_unlocked:
			_timer_lbl.text = "Бункер закрыт — введите код доступа на поверхности"
		else:
			var mode_s := "  •  ПРОТОКОЛ АКТИВЕН" if WorldState.bunker_hard_mode else ""
			_timer_lbl.text = "Обновление бункера через: %s%s" % [rem_s, mode_s]


func _find_first(root: Node, target: String) -> Control:
	if root.name == target and root is Control:
		return root as Control
	for ch in root.get_children():
		var hit := _find_first(ch, target)
		if hit != null:
			return hit
	return null


func _find_label(root: Node) -> Label:
	if root is Label:
		return root as Label
	for ch in root.get_children():
		var hit := _find_label(ch)
		if hit != null:
			return hit
	return null
