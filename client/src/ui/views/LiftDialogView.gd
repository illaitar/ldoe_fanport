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

	for i in range(6):
		var bctrl := _find_first(_apk_root, "Button%d" % i)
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

	# 48h Bunker cycle countdown footer
	_timer_lbl = Label.new()
	_timer_lbl.anchor_left = 0.5; _timer_lbl.anchor_right = 0.5
	_timer_lbl.anchor_top = 0.85; _timer_lbl.anchor_bottom = 0.85
	_timer_lbl.offset_left = -220; _timer_lbl.offset_right = 220; _timer_lbl.offset_top = -18; _timer_lbl.offset_bottom = 18
	_timer_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_timer_lbl.add_theme_font_size_override("font_size", 17)
	_timer_lbl.add_theme_color_override("font_color", Color(0.86, 0.94, 0.82))
	if UiSpriteHelper.font_bold() != null:
		_timer_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	add_child(_timer_lbl)


func _refresh_buttons() -> void:
	if _apk_root == null:
		return
	for i in range(6):
		var btn := _find_first(_apk_root, "Button%d" % i)
		if btn != null:
			if i == _current_floor:
				btn.self_modulate = Color(0.42, 0.95, 0.58, 1.0)
			elif i == 5:
				btn.self_modulate = Color(0.55, 0.45, 0.45, 0.72)
			else:
				btn.self_modulate = Color.WHITE
			# Update authentic APK green arrow indicator sibling ("Image") inside Item!
			var parent_item := btn.get_parent()
			if parent_item != null:
				var arrow := parent_item.get_node_or_null("Image") as Control
				if arrow != null:
					arrow.self_modulate = Color(0.12, 0.93, 0.12, 1.0) if i == _current_floor else Color(0.15, 0.15, 0.15, 1.0)


func _process(_delta: float) -> void:
	if visible and _timer_lbl != null:
		var mode_s := " | ПРОТОКОЛ АКТИВЕН" if WorldState.bunker_hard_mode else ""
		_timer_lbl.text = "Обновление бункера через: %s%s" % [WorldState.get_bunker_reset_remaining_str(), mode_s]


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
