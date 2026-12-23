class_name PerkModalView
extends CanvasLayer

signal perk_selected(perk_id: String)
signal reroll_requested()
signal modal_closed()

const RARITY_STYLES := {
	"common": {
		"border": Color(0.28, 0.80, 0.38, 1.0),
		"bg": Color(0.11, 0.16, 0.12, 0.96),
		"badge_bg": Color(0.18, 0.42, 0.22, 0.95),
		"label": "ОБЫЧНЫЙ",
	},
	"rare": {
		"border": Color(0.24, 0.62, 0.96, 1.0),
		"bg": Color(0.10, 0.14, 0.19, 0.96),
		"badge_bg": Color(0.16, 0.36, 0.56, 0.95),
		"label": "РЕДКИЙ",
	},
	"very_rare": {
		"border": Color(0.74, 0.38, 0.98, 1.0),
		"bg": Color(0.16, 0.11, 0.20, 0.96),
		"badge_bg": Color(0.42, 0.20, 0.58, 0.95),
		"label": "ОЧЕНЬ РЕДКИЙ",
	},
}

const _PerkSys = preload("res://src/gameplay/PerkAndEffectSystem.gd")

var perk_system: _PerkSys = null
var _root: Control = null
var _cards_box: HBoxContainer = null
var _reroll_btn: Button = null
var _coins_lbl: Label = null
var _displayed_choices: Array[Dictionary] = []


func _ready() -> void:
	name = "PerkModalView"
	layer = 20
	visible = false
	_build_ui()


func _build_ui() -> void:
	_root = Control.new()
	_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(_root)

	var backdrop := ColorRect.new()
	backdrop.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	backdrop.color = Color(0.03, 0.04, 0.05, 0.78)
	_root.add_child(backdrop)

	var panel := PanelContainer.new()
	panel.anchor_left = 0.5; panel.anchor_right = 0.5
	panel.anchor_top = 0.5; panel.anchor_bottom = 0.5
	panel.offset_left = -430; panel.offset_right = 430
	panel.offset_top = -255; panel.offset_bottom = 255
	panel.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.11, 0.11, 0.97), Color(0.32, 0.44, 0.40, 0.95), 2, 8))
	_root.add_child(panel)

	var vbox := VBoxContainer.new()
	vbox.add_theme_constant_override("separation", 14)
	panel.add_child(vbox)

	var header := HBoxContainer.new()
	header.alignment = BoxContainer.ALIGNMENT_CENTER
	vbox.add_child(header)

	var title := Label.new()
	title.text = "ВЫБОР НАВЫКА"
	title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size", 28)
	title.add_theme_color_override("font_color", Color(0.96, 0.98, 0.94))
	if UiSpriteHelper.font_bold() != null:
		title.add_theme_font_override("font", UiSpriteHelper.font_bold())
	header.add_child(title)

	_coins_lbl = Label.new()
	_coins_lbl.text = "Монеты: 0"
	_coins_lbl.add_theme_font_size_override("font_size", 16)
	_coins_lbl.add_theme_color_override("font_color", Color(0.98, 0.84, 0.34))
	if UiSpriteHelper.font_bold() != null:
		_coins_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	header.add_child(_coins_lbl)

	var sub := Label.new()
	sub.text = "Выберите один из трёх навыков выжившего для повышения уровня"
	sub.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	sub.add_theme_font_size_override("font_size", 14)
	sub.add_theme_color_override("font_color", Color(0.76, 0.82, 0.78))
	if UiSpriteHelper.font_regular() != null:
		sub.add_theme_font_override("font", UiSpriteHelper.font_regular())
	vbox.add_child(sub)

	_cards_box = HBoxContainer.new()
	_cards_box.alignment = BoxContainer.ALIGNMENT_CENTER
	_cards_box.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_cards_box.add_theme_constant_override("separation", 16)
	vbox.add_child(_cards_box)

	var footer := HBoxContainer.new()
	footer.alignment = BoxContainer.ALIGNMENT_CENTER
	footer.add_theme_constant_override("separation", 18)
	vbox.add_child(footer)

	_reroll_btn = Button.new()
	_reroll_btn.custom_minimum_size = Vector2(230, 44)
	_reroll_btn.text = "ОБНОВИТЬ (%d МОНЕТ)" % _PerkSys.REROLL_COIN_COST
	_reroll_btn.add_theme_font_size_override("font_size", 17)
	_reroll_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.24, 0.22, 0.12), Color(0.92, 0.76, 0.28), 2, 5))
	_reroll_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.34, 0.30, 0.16), Color(1.0, 0.86, 0.36), 2, 5))
	if UiSpriteHelper.font_bold() != null:
		_reroll_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_reroll_btn.pressed.connect(_on_reroll_pressed)
	footer.add_child(_reroll_btn)

	var close_btn := Button.new()
	close_btn.custom_minimum_size = Vector2(150, 44)
	close_btn.text = "ПОЗЖЕ"
	close_btn.add_theme_font_size_override("font_size", 17)
	close_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.18, 0.20, 0.20), Color(0.46, 0.50, 0.48), 1, 5))
	if UiSpriteHelper.font_bold() != null:
		close_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	close_btn.pressed.connect(close_modal)
	footer.add_child(close_btn)


func open_for(p_sys: _PerkSys, choices: Array[Dictionary] = []) -> void:
	perk_system = p_sys
	var use_choices := choices
	if use_choices.is_empty() and perk_system != null:
		if not perk_system.current_choices.is_empty():
			use_choices = perk_system.current_choices.duplicate(true)
		else:
			use_choices = perk_system.roll_three_choices()
	refresh_cards(use_choices)
	visible = true
	InputHub.set_gameplay_blocked(true)
	AudioHub.play_sfx("sounds_interface_perk_plate", -3.0)


func refresh_cards(choices: Array[Dictionary]) -> void:
	_displayed_choices = choices.duplicate(true)
	if _coins_lbl != null:
		_coins_lbl.text = "Монеты: %d" % WorldState.coins
	if _reroll_btn != null:
		_reroll_btn.disabled = WorldState.coins < _PerkSys.REROLL_COIN_COST
	if _cards_box == null:
		return
	for ch in _cards_box.get_children():
		ch.queue_free()
	for card_data in _displayed_choices:
		_cards_box.add_child(_make_perk_card(card_data))


func _make_perk_card(data: Dictionary) -> PanelContainer:
	var pid := str(data.get("id", ""))
	var rarity := str(data.get("rarity", "common"))
	var st := RARITY_STYLES.get(rarity, RARITY_STYLES["common"]) as Dictionary
	var border_col := st["border"] as Color
	var bg_col := st["bg"] as Color
	var badge_col := st["badge_bg"] as Color

	var card := PanelContainer.new()
	card.name = "PerkCard_" + pid
	card.custom_minimum_size = Vector2(256, 330)
	card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(bg_col, border_col, 2, 7))

	var box := VBoxContainer.new()
	box.add_theme_constant_override("separation", 8)
	card.add_child(box)

	var top_bar := HBoxContainer.new()
	box.add_child(top_bar)

	var rar_pill := PanelContainer.new()
	rar_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(badge_col, border_col, 1, 3))
	var rar_lbl := Label.new()
	rar_lbl.text = str(st["label"])
	rar_lbl.add_theme_font_size_override("font_size", 11)
	rar_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		rar_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	rar_pill.add_child(rar_lbl)
	top_bar.add_child(rar_pill)

	var kind_lbl := Label.new()
	kind_lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	kind_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
	kind_lbl.text = "АКТИВНЫЙ" if bool(data.get("active", false)) else "ПАССИВНЫЙ"
	kind_lbl.add_theme_font_size_override("font_size", 11)
	kind_lbl.add_theme_color_override("font_color", Color(0.96, 0.82, 0.36) if bool(data.get("active", false)) else Color(0.72, 0.80, 0.76))
	top_bar.add_child(kind_lbl)

	var icon_wrap := CenterContainer.new()
	icon_wrap.custom_minimum_size = Vector2(0, 76)
	box.add_child(icon_wrap)
	var icon_rect := TextureRect.new()
	icon_rect.custom_minimum_size = Vector2(68, 68)
	UiSpriteHelper.apply_sprite(icon_rect, str(data.get("icon", "")))
	icon_wrap.add_child(icon_rect)

	var name_lbl := Label.new()
	name_lbl.text = str(data.get("name", pid))
	name_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	name_lbl.add_theme_font_size_override("font_size", 20)
	name_lbl.add_theme_color_override("font_color", Color.WHITE)
	if UiSpriteHelper.font_bold() != null:
		name_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	box.add_child(name_lbl)

	var cur_rank := int(data.get("current_rank", 0))
	var next_rank := int(data.get("next_rank", cur_rank + 1))
	var max_rank := maxi(1, int(data.get("max_rank", 1)))
	var pips_row := HBoxContainer.new()
	pips_row.alignment = BoxContainer.ALIGNMENT_CENTER
	pips_row.add_theme_constant_override("separation", 5)
	box.add_child(pips_row)

	for r_i in range(max_rank):
		var pip := ColorRect.new()
		pip.custom_minimum_size = Vector2(18, 8)
		if r_i < cur_rank:
			pip.color = border_col
		elif r_i == cur_rank:
			pip.color = Color(1.0, 0.90, 0.36, 1.0)
		else:
			pip.color = Color(0.24, 0.28, 0.26, 0.9)
		pips_row.add_child(pip)

	var rank_lbl := Label.new()
	rank_lbl.text = "%d/%d" % [next_rank, max_rank]
	rank_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	rank_lbl.add_theme_font_size_override("font_size", 14)
	rank_lbl.add_theme_color_override("font_color", border_col)
	if UiSpriteHelper.font_bold() != null:
		rank_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
	box.add_child(rank_lbl)

	var desc_lbl := Label.new()
	desc_lbl.text = str(data.get("description", ""))
	desc_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	desc_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	desc_lbl.size_flags_vertical = Control.SIZE_EXPAND_FILL
	desc_lbl.add_theme_font_size_override("font_size", 14)
	desc_lbl.add_theme_color_override("font_color", Color(0.84, 0.88, 0.86))
	if UiSpriteHelper.font_regular() != null:
		desc_lbl.add_theme_font_override("font", UiSpriteHelper.font_regular())
	box.add_child(desc_lbl)

	var pick_btn := Button.new()
	pick_btn.custom_minimum_size = Vector2(0, 40)
	pick_btn.text = "ВЫБРАТЬ"
	pick_btn.add_theme_font_size_override("font_size", 17)
	pick_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(badge_col, border_col, 2, 4))
	pick_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(border_col.darkened(0.2), Color.WHITE, 2, 4))
	if UiSpriteHelper.font_bold() != null:
		pick_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	pick_btn.pressed.connect(func() -> void: _on_pick_card(pid))
	box.add_child(pick_btn)

	return card


func _on_pick_card(perk_id: String) -> void:
	if perk_system != null:
		perk_system.pick_perk(perk_id)
	AudioHub.play_sfx("audio_sounds_perk_button_apply_ui", -2.0)
	perk_selected.emit(perk_id)
	close_modal()


func _on_reroll_pressed() -> void:
	if perk_system == null:
		return
	var res := perk_system.reroll_choices(WorldState.coins)
	if not bool(res.get("ok", false)):
		EventBus.toast_requested.emit("Недостаточно монет для обновления навыков!")
		return
	WorldState.coins = int(res["remaining_coins"])
	AudioHub.play_sfx("audio_sounds_reroll_animation_perk_ui", -2.0)
	refresh_cards(res["choices"] as Array[Dictionary])
	reroll_requested.emit()


func close_modal() -> void:
	visible = false
	InputHub.set_gameplay_blocked(false)
	modal_closed.emit()


func get_displayed_card_count() -> int:
	return _displayed_choices.size()
