class_name ProgressionViews
extends CanvasLayer
## 1-to-1 LDoE Progression Screens:
##  (a) Путь выжившего — real APK 1c906d604f951f17b7e63c3cb40f15c6/ActsDialog
##  (b) Поселение и Экспедиции — authentic full-screen LDoE olive-teal chrome
##  (c) Рейдеры и Доля добычи — real APK 0f3135be67c2bcfa85af7de72eef71c4/RaidersPanel split-screen + live Noise HUD

signal panel_closed(panel_name: String)
signal reward_claimed(quest_id: String)
signal daily_loot_claimed(items: Array)
signal expedition_completed(result: Dictionary)
signal raid_start_requested()
signal share_submitted(result: Dictionary)

const PathSys = preload("res://src/gameplay/SurvivorsPathSystem.gd")
const SettSys = preload("res://src/gameplay/SettlementSystem.gd")
const RaidSys = preload("res://src/gameplay/RaidSystem.gd")

const ACTS_PREFAB: String = "1c906d604f951f17b7e63c3cb40f15c6/ActsDialog"
const RAIDERS_PANEL_PREFAB: String = "0f3135be67c2bcfa85af7de72eef71c4/RaidersPanel"

const CARD_BG := Color(0.10, 0.14, 0.13, 0.92)
const CARD_BORDER := Color(0.28, 0.38, 0.36, 0.88)
const TEAL_HEADER := Color(0.11, 0.36, 0.35, 0.92)
const TEAL_BORDER := Color(0.26, 0.72, 0.68, 0.90)
const BTN_PRIMARY := Color(0.11, 0.42, 0.40, 0.96)
const BTN_WARN := Color(0.62, 0.22, 0.18, 0.96)
const BTN_GOLD := Color(0.58, 0.44, 0.12, 0.96)

var _active_panel: String = ""
var _path_sys: PathSys = null
var _settlement_sys: SettSys = null
var _raid_sys: RaidSys = null
var _active_inv: InventoryComp = null

# Survivor's Path (APK ActsDialog)
var _sp_root: Control = null
var _sp_built: UnityUiBuilder.BuiltUi = null
var _sp_act_tabs: HBoxContainer = null
var _sp_list: VBoxContainer = null
var _sp_tracker_lbl: Label = null
var _sp_selected_act: int = 1

# Settlement
var _st_root: Control = null
var _st_tab_bar: HBoxContainer = null
var _st_power_lbl: Label = null
var _st_water_lbl: Label = null
var _st_daily_lbl: Label = null
var _st_daily_btn: Button = null
var _st_content: VBoxContainer = null
var _st_mode: String = "buildings"
var _st_selected_region: String = "old_train_station"

# Raiders (Tasks view + Real APK RaidersPanel Split-Screen Share view!)
var _rd_root: Control = null
var _rd_tasks_view: Control = null
var _rd_threat_box: HBoxContainer = null
var _rd_rep_lbl: Label = null
var _rd_revenge_lbl: Label = null
var _rd_task_list: VBoxContainer = null
var _rd_action_box: HBoxContainer = null

var _rd_share_view: Control = null
var _rd_share_inv_grid: GridContainer = null
var _rd_apk_built: UnityUiBuilder.BuiltUi = null
var _rd_share_msg_lbl: Label = null
var _rd_share_rep_lbl: Label = null
var _rd_share_rep_fill: Control = null
var _rd_share_cells: Array[Control] = []
var _rd_share_commit_btn: BaseButton = null
var _rd_share_commit_lbl: Label = null
var _rd_selected_offer: Dictionary = {} # item_id -> count

# Live Noise Meter HUD Bar
var _noise_hud: PanelContainer = null
var _noise_fill: ColorRect = null
var _noise_lbl: Label = null
var _noise_warn_lbl: Label = null


func _ready() -> void:
	name = "ProgressionViews"
	layer = 26
	_build_survivors_path_dialog()
	_build_settlement_dialog()
	_build_raiders_dialog()
	_build_noise_hud()


func is_any_open() -> bool:
	return not _active_panel.is_empty()


func get_active_panel() -> String:
	return _active_panel


func close_all() -> void:
	var prev := _active_panel
	_active_panel = ""
	if _sp_root != null: _sp_root.visible = false
	if _st_root != null: _st_root.visible = false
	if _rd_root != null: _rd_root.visible = false
	InputHub.set_gameplay_blocked(false)
	if not prev.is_empty():
		panel_closed.emit(prev)


func _open_panel(panel_name: String, ctrl: Control) -> void:
	if _sp_root != null: _sp_root.visible = false
	if _st_root != null: _st_root.visible = false
	if _rd_root != null: _rd_root.visible = false
	_active_panel = panel_name
	if ctrl != null:
		ctrl.visible = true
	InputHub.set_gameplay_blocked(true)


# ==============================================================================
# PUBLIC OPENERS
# ==============================================================================
func open_survivors_path(path_sys: PathSys, inv: InventoryComp) -> void:
	_path_sys = path_sys
	_active_inv = inv
	if _path_sys != null:
		_sp_selected_act = _path_sys.current_act
	_refresh_survivors_path()
	_open_panel("survivors_path", _sp_root)


func open_settlement(settlement_sys: SettSys, inv: InventoryComp, initial_mode: String = "buildings") -> void:
	_settlement_sys = settlement_sys
	_active_inv = inv
	_st_mode = initial_mode if initial_mode in ["buildings", "expeditions"] else "buildings"
	_refresh_settlement()
	_open_panel("settlement", _st_root)


func open_raiders(raid_sys: RaidSys, inv: InventoryComp) -> void:
	_raid_sys = raid_sys
	_active_inv = inv
	_rd_selected_offer.clear()
	_refresh_raiders()
	_open_panel("raiders", _rd_root)


func open_raiders_share(raid_sys: RaidSys, inv: InventoryComp) -> void:
	_raid_sys = raid_sys
	_active_inv = inv
	if _raid_sys != null:
		_raid_sys.raid_share_pending = true
	_rd_selected_offer.clear()
	_refresh_raiders()
	_open_panel("raiders_share", _rd_root)


func show_noise_hud(raid_sys: RaidSys) -> void:
	_raid_sys = raid_sys
	if _noise_hud != null:
		_noise_hud.visible = true
	if _raid_sys != null:
		update_noise_hud(_raid_sys.raid_noise, RaidSys.NOISE_MAX)


func hide_noise_hud() -> void:
	if _noise_hud != null:
		_noise_hud.visible = false


func update_noise_hud(noise: int, max_noise: int = 100) -> void:
	if _noise_hud == null:
		return
	var frac := clampf(float(noise) / float(maxi(1, max_noise)), 0.0, 1.0)
	_noise_fill.anchor_right = frac
	if noise >= 100:
		_noise_fill.color = Color(0.95, 0.14, 0.12, 1.0)
		_noise_warn_lbl.text = "ГРОМИЛА (THE BIG ONE) ПРИБЫЛ! БЕГИТЕ!"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(1.0, 0.30, 0.24))
	elif noise >= 75:
		_noise_fill.color = Color(0.96, 0.42, 0.14, 1.0)
		_noise_warn_lbl.text = "КРИТИЧЕСКИЙ ШУМ (Волна 3 — скоро Громила!)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(1.0, 0.65, 0.28))
	elif noise >= 50:
		_noise_fill.color = Color(0.94, 0.72, 0.18, 1.0)
		_noise_warn_lbl.text = "Громко (Волна 2: Токсичные толстяки)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.98, 0.84, 0.34))
	elif noise >= 25:
		_noise_fill.color = Color(0.62, 0.84, 0.24, 1.0)
		_noise_warn_lbl.text = "Замечены (Волна 1: Быстрые кусаки)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.76, 0.94, 0.42))
	else:
		_noise_fill.color = Color(0.24, 0.80, 0.56, 1.0)
		_noise_warn_lbl.text = "Тихо (пороги волн: 25 / 50 / 75 / 100)"
		_noise_warn_lbl.add_theme_color_override("font_color", Color(0.74, 0.88, 0.82))
	_noise_lbl.text = "ШУМ РЕЙДА: %d / %d" % [noise, max_noise]


# ==============================================================================
# SHARED WIDGET FACTORIES
# ==============================================================================
func _make_header(icon_sprite: String, title_text: String) -> HBoxContainer:
	var hdr := HBoxContainer.new()
	hdr.add_theme_constant_override("separation", 10)
	var ic := TextureRect.new()
	ic.custom_minimum_size = Vector2(34, 34)
	ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(ic, icon_sprite)
	hdr.add_child(ic)
	var title_bg := PanelContainer.new()
	title_bg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	title_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(TEAL_HEADER, TEAL_BORDER, 1, 0))
	hdr.add_child(title_bg)
	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 14); tmg.add_theme_constant_override("margin_right", 14)
	tmg.add_theme_constant_override("margin_top", 6); tmg.add_theme_constant_override("margin_bottom", 6)
	title_bg.add_child(tmg)
	tmg.add_child(_make_label(title_text.to_upper(), 21, Color(0.95, 0.98, 0.96), true))
	return hdr


func _make_label(txt: String, fsize: int = 15, col: Color = Color(0.90, 0.94, 0.92), bold: bool = false) -> Label:
	var l := Label.new()
	l.text = txt
	l.add_theme_font_size_override("font_size", fsize)
	l.add_theme_color_override("font_color", col)
	var f := UiSpriteHelper.font_bold() if bold else UiSpriteHelper.font_regular()
	if f != null:
		l.add_theme_font_override("font", f)
	return l


func _make_btn(txt: String, sz: Vector2, primary: bool, cb: Callable, enabled: bool = true, bg_override: Color = Color(0, 0, 0, 0)) -> Button:
	var b := Button.new()
	b.text = txt
	b.custom_minimum_size = sz
	b.disabled = not enabled
	var bg := bg_override if bg_override.a > 0.01 else (BTN_PRIMARY if primary else Color(0.16, 0.20, 0.19, 0.94))
	var bd := bg_override.lightened(0.30) if bg_override.a > 0.01 else (TEAL_BORDER if primary else CARD_BORDER)
	b.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, 2 if primary else 1, 2))
	b.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.12), bd.lightened(0.12), 2 if primary else 1, 2))
	b.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.16, 0.19, 0.18, 0.88), Color(0.32, 0.36, 0.35, 0.76), 1, 2))
	b.add_theme_font_size_override("font_size", 14)
	b.add_theme_color_override("font_color", Color.WHITE)
	b.add_theme_color_override("font_disabled_color", Color(0.72, 0.78, 0.76, 0.92))
	if UiSpriteHelper.font_bold() != null:
		b.add_theme_font_override("font", UiSpriteHelper.font_bold())
	if cb.is_valid():
		b.pressed.connect(cb)
	return b


func _clear_children(node: Node) -> void:
	for c in node.get_children():
		c.queue_free()


# ==============================================================================
# (A) 1-TO-1 REAL APK ActsDialog — SURVIVOR'S PATH (5 ACTS, 25 QUESTS)
# ==============================================================================
func _build_survivors_path_dialog() -> void:
	_sp_built = UnityUiBuilder.build_from_pack(
		ACTS_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		true,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _sp_built != null and _sp_built.root != null:
		_sp_root = _sp_built.root
		_sp_root.name = "SurvivorsPathDialog"
		_sp_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		UnityUiBuilder.activate_dialog(_sp_root)
		add_child(_sp_root)
		var rn := _sp_built.find_first("Root")
		if rn != null:
			rn.visible = true
			rn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		var bgn := _sp_built.find_first("BackgroundContainer")
		if bgn != null:
			bgn.visible = true
			bgn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		for hide_nm in ["ButtonClose", "Border", "Border (1)", "ContentPanels"]:
			var hn := _sp_built.find_first(hide_nm)
			if hn != null:
				hn.visible = false
	else:
		_sp_root = Control.new()
		_sp_root.name = "SurvivorsPathDialog"
		_sp_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		add_child(_sp_root)
		_sp_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	_sp_root.visible = false

	var vb := VBoxContainer.new()
	vb.anchor_left = 0.035; vb.anchor_right = 0.910
	vb.anchor_top = 0.040; vb.anchor_bottom = 0.955
	vb.add_theme_constant_override("separation", 10)
	_sp_root.add_child(vb)

	vb.add_child(_make_header("Icon_Global_Quest_Marker", "Путь выжившего"))

	var tr_card := PanelContainer.new()
	tr_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.14, 0.13, 0.90), TEAL_BORDER, 1, 2))
	vb.add_child(tr_card)
	var tr_mg := MarginContainer.new()
	tr_mg.add_theme_constant_override("margin_left", 12); tr_mg.add_theme_constant_override("margin_right", 12)
	tr_mg.add_theme_constant_override("margin_top", 6); tr_mg.add_theme_constant_override("margin_bottom", 6)
	tr_card.add_child(tr_mg)
	_sp_tracker_lbl = _make_label("", 15, Color(0.46, 0.96, 0.82), true)
	tr_mg.add_child(_sp_tracker_lbl)

	_sp_act_tabs = HBoxContainer.new()
	_sp_act_tabs.add_theme_constant_override("separation", 8)
	vb.add_child(_sp_act_tabs)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	vb.add_child(scroll)

	var sp_pad := MarginContainer.new()
	sp_pad.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	sp_pad.add_theme_constant_override("margin_right", 16)
	scroll.add_child(sp_pad)

	_sp_list = VBoxContainer.new()
	_sp_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_sp_list.add_theme_constant_override("separation", 8)
	sp_pad.add_child(_sp_list)

	_sp_root.add_child(LootDialogView.make_close_strip(close_all))


func _refresh_survivors_path() -> void:
	if _path_sys == null:
		return
	_sp_tracker_lbl.text = "Текущая цель — %s   •   Выполнено заданий: %d / %d" % [
		_path_sys.get_active_tracker_text().replace(": ", " • "),
		_path_sys.get_total_claimed_count(),
		PathSys.QUEST_CATALOG.size(),
	]

	_clear_children(_sp_act_tabs)
	for act_d in PathSys.ACTS:
		var a := int(act_d["act"])
		var sm := _path_sys.get_act_summary(a)
		var is_sel := (a == _sp_selected_act)
		var label := "АКТ %d (%d/%d)" % [a, int(sm["claimed"]), int(sm["total"])]
		var btn := _make_btn(label, Vector2(0, 38), is_sel, func() -> void:
			_sp_selected_act = a
			_refresh_survivors_path()
		)
		btn.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_sp_act_tabs.add_child(btn)

	_clear_children(_sp_list)
	var act_meta := PathSys.ACTS[_sp_selected_act - 1] as Dictionary
	var head_lbl := _make_label("%s — %s" % [str(act_meta["title"]), str(act_meta["subtitle"])], 16, Color(0.86, 0.94, 0.90), true)
	_sp_list.add_child(head_lbl)

	for q in _path_sys.get_quests_for_act(_sp_selected_act):
		var qid := str(q["id"])
		var st := int(q["state"])
		var card := PanelContainer.new()
		var border := Color(0.28, 0.92, 0.62) if st == PathSys.QuestState.COMPLETED else (TEAL_BORDER if st == PathSys.QuestState.ACTIVE else CARD_BORDER)
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, border, 2 if st in [PathSys.QuestState.ACTIVE, PathSys.QuestState.COMPLETED] else 1, 2))
		_sp_list.add_child(card)

		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
		mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
		card.add_child(mg)

		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 12)
		mg.add_child(row)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		info.add_theme_constant_override("separation", 4)
		row.add_child(info)

		var st_tag := "ЗАКРЫТО"
		var st_col := Color(0.55, 0.62, 0.60)
		if st == PathSys.QuestState.ACTIVE:
			st_tag = "АКТИВНО • %d/%d" % [int(q["current"]), int(q["required"])]
			st_col = Color(0.98, 0.86, 0.36)
		elif st == PathSys.QuestState.COMPLETED:
			st_tag = "ГОТОВО"
			st_col = Color(0.32, 0.96, 0.56)
		elif st == PathSys.QuestState.CLAIMED:
			st_tag = "ПОЛУЧЕНО"
			st_col = Color(0.46, 0.80, 0.76)

		var title_row := HBoxContainer.new()
		title_row.add_theme_constant_override("separation", 10)
		info.add_child(title_row)
		title_row.add_child(_make_label("#%d  %s" % [int(q["order"]), str(q["title"])], 16, Color.WHITE, true))
		title_row.add_child(_make_label(st_tag, 13, st_col, true))

		var d_lbl := _make_label(str(q["description"]), 13, Color(0.80, 0.86, 0.84), false)
		d_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		info.add_child(d_lbl)

		var rew := q["reward"] as Dictionary
		var rew_row := HBoxContainer.new()
		rew_row.add_theme_constant_override("separation", 6)
		info.add_child(rew_row)
		for it_v in (rew.get("items", []) as Array):
			var it := it_v as Dictionary
			rew_row.add_child(UiSpriteHelper.make_item_slot_visual({"item_id": str(it["item_id"]), "count": int(it["count"]), "durability": 0}, Vector2(44, 44)))
		rew_row.add_child(_make_label("+%d опыта   •   +%d очк. пропуска" % [int(rew.get("xp", 0)), int(rew.get("bp", 0))], 13, Color(0.96, 0.84, 0.40), true))

		# Right-side progress gauge / Claim button so cards look rich and balanced!
		if st == PathSys.QuestState.COMPLETED:
			var claim_btn := _make_btn("ЗАБРАТЬ", Vector2(128, 44), true, func() -> void:
				if _path_sys.claim_reward(qid, _active_inv):
					reward_claimed.emit(qid)
					_sp_selected_act = _path_sys.current_act
					_refresh_survivors_path()
			, true, Color(0.14, 0.54, 0.28, 0.96))
			claim_btn.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			row.add_child(claim_btn)
		elif st == PathSys.QuestState.CLAIMED:
			var chk := TextureRect.new()
			chk.custom_minimum_size = Vector2(32, 32)
			chk.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			UiSpriteHelper.apply_sprite(chk, "Icon_Check")
			row.add_child(chk)
		else:
			var pcol := VBoxContainer.new()
			pcol.custom_minimum_size = Vector2(150, 0)
			pcol.alignment = BoxContainer.ALIGNMENT_CENTER
			pcol.add_theme_constant_override("separation", 5)
			row.add_child(pcol)
			var qcur := int(q["current"])
			var qreq := maxi(1, int(q["required"]))
			var pl := _make_label("%d / %d" % [qcur, qreq], 14, st_col, true)
			pl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
			pcol.add_child(pl)
			var pbg := ColorRect.new()
			pbg.custom_minimum_size = Vector2(150, 8)
			pbg.color = Color(0.06, 0.08, 0.08, 0.95)
			pcol.add_child(pbg)
			var pfill := ColorRect.new()
			pfill.anchor_left = 0.0; pfill.anchor_top = 0.0; pfill.anchor_bottom = 1.0
			pfill.anchor_right = clampf(float(qcur) / float(qreq), 0.0, 1.0)
			pfill.color = Color(0.28, 0.88, 0.78) if st == PathSys.QuestState.ACTIVE else Color(0.32, 0.36, 0.34)
			pbg.add_child(pfill)


# ==============================================================================
# (B) FULL-SCREEN LDoE SETTLEMENT & EXPEDITIONS
# ==============================================================================
func _build_settlement_dialog() -> void:
	_st_root = Control.new()
	_st_root.name = "SettlementDialog"
	_st_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_st_root.visible = false
	add_child(_st_root)
	_st_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	var vb := VBoxContainer.new()
	vb.anchor_left = 0.035; vb.anchor_right = 0.910
	vb.anchor_top = 0.040; vb.anchor_bottom = 0.955
	vb.add_theme_constant_override("separation", 10)
	_st_root.add_child(vb)

	vb.add_child(_make_header("Icon_Base_Settlement", "Поселение и Экспедиции"))

	# Top utility + Daily Loot bar
	var top_bar := PanelContainer.new()
	top_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 2))
	vb.add_child(top_bar)
	var tmg := MarginContainer.new()
	tmg.add_theme_constant_override("margin_left", 12); tmg.add_theme_constant_override("margin_right", 12)
	tmg.add_theme_constant_override("margin_top", 7); tmg.add_theme_constant_override("margin_bottom", 7)
	top_bar.add_child(tmg)
	var thb := HBoxContainer.new()
	thb.add_theme_constant_override("separation", 14)
	tmg.add_child(thb)

	var p_ic := TextureRect.new(); p_ic.custom_minimum_size = Vector2(24, 24); p_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(p_ic, "Icon_Power")
	thb.add_child(p_ic)
	_st_power_lbl = _make_label("Энергия: 0/0", 15, Color(0.98, 0.86, 0.32), true)
	thb.add_child(_st_power_lbl)

	var w_ic := TextureRect.new(); w_ic.custom_minimum_size = Vector2(24, 24); w_ic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(w_ic, "Icon_Water")
	thb.add_child(w_ic)
	_st_water_lbl = _make_label("Вода: 0/0", 15, Color(0.38, 0.82, 0.98), true)
	thb.add_child(_st_water_lbl)

	var spacer := Control.new()
	spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	thb.add_child(spacer)

	_st_daily_lbl = _make_label("Ежедневная добыча", 14, Color(0.84, 0.90, 0.86), false)
	thb.add_child(_st_daily_lbl)
	_st_daily_btn = _make_btn("СОБРАТЬ ДОБЫЧУ", Vector2(162, 36), true, _on_claim_daily_loot, true, BTN_GOLD)
	thb.add_child(_st_daily_btn)

	_st_tab_bar = HBoxContainer.new()
	_st_tab_bar.add_theme_constant_override("separation", 8)
	vb.add_child(_st_tab_bar)

	var scroll := ScrollContainer.new()
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	vb.add_child(scroll)

	var st_pad := MarginContainer.new()
	st_pad.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	st_pad.add_theme_constant_override("margin_right", 16)
	scroll.add_child(st_pad)

	_st_content = VBoxContainer.new()
	_st_content.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_st_content.add_theme_constant_override("separation", 8)
	st_pad.add_child(_st_content)

	_st_root.add_child(LootDialogView.make_close_strip(close_all))


func _on_claim_daily_loot() -> void:
	if _settlement_sys == null:
		return
	var got := _settlement_sys.claim_daily_loot(_active_inv)
	if not got.is_empty():
		daily_loot_claimed.emit(got)
	_refresh_settlement()


func _refresh_settlement() -> void:
	if _settlement_sys == null:
		return
	var util := _settlement_sys.get_utility_balance()
	_st_power_lbl.text = "Энергия: %d / %d Вт" % [int(util["power_demand"]), int(util["power_supply"])]
	_st_power_lbl.add_theme_color_override("font_color", Color(0.98, 0.86, 0.32) if bool(util["is_powered"]) else Color(0.98, 0.32, 0.28))
	_st_water_lbl.text = "Вода: %d / %d л" % [int(util["water_demand"]), int(util["water_supply"])]
	_st_water_lbl.add_theme_color_override("font_color", Color(0.38, 0.82, 0.98) if bool(util["is_watered"]) else Color(0.98, 0.32, 0.28))

	var can_daily := _settlement_sys.can_claim_daily_loot()
	_st_daily_lbl.text = _settlement_sys.format_daily_timer()
	_st_daily_btn.disabled = not can_daily

	_clear_children(_st_tab_bar)
	var btab := _make_btn("ПОСТРОЙКИ ПОСЕЛЕНИЯ (6)", Vector2(260, 38), _st_mode == "buildings", func() -> void:
		_st_mode = "buildings"
		_refresh_settlement()
	)
	var etab := _make_btn("ЭКСПЕДИЦИИ И НАЁМНИКИ (%d жетонов)" % _settlement_sys.merc_tokens, Vector2(320, 38), _st_mode == "expeditions", func() -> void:
		_st_mode = "expeditions"
		_refresh_settlement()
	)
	_st_tab_bar.add_child(btab)
	_st_tab_bar.add_child(etab)

	_clear_children(_st_content)
	if _st_mode == "buildings":
		_populate_settlement_buildings()
	else:
		_populate_settlement_expeditions()


func _populate_settlement_buildings() -> void:
	var b_icons := {
		"headquarters": "new_base_warehouse",
		"substation": "new_base_generator_1",
		"barracks": "barrack",
		"woodshop": "new_base_sawmill_workbench",
		"foundry": "new_base_workbench_foundry",
		"workshop": "new_base_cutting_workbench",
	}
	for bid in SettSys.BUILDING_ORDER:
		var bdef := SettSys.BUILDINGS[bid] as Dictionary
		var lv := _settlement_sys.get_building_level(bid)
		var card := PanelContainer.new()
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 2))
		_st_content.add_child(card)
		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
		mg.add_theme_constant_override("margin_top", 10); mg.add_theme_constant_override("margin_bottom", 10)
		card.add_child(mg)
		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 12)
		mg.add_child(row)

		var bic := TextureRect.new()
		bic.custom_minimum_size = Vector2(40, 40)
		bic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		if not UiSpriteHelper.apply_sprite(bic, str(b_icons.get(bid, "Icon_Base_Settlement"))):
			UiSpriteHelper.apply_sprite(bic, "Icon_Base_Settlement")
		row.add_child(bic)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		info.add_theme_constant_override("separation", 4)
		row.add_child(info)
		info.add_child(_make_label("%s  —  Ур. %d / %d" % [str(bdef["name"]), lv, SettSys.MAX_BUILDING_LEVEL], 16, Color(0.94, 0.98, 0.95), true))
		info.add_child(_make_label(str(bdef["role"]), 13, Color(0.76, 0.84, 0.82), false))

		var chk := _settlement_sys.can_upgrade_building(bid, _active_inv)
		if lv < SettSys.MAX_BUILDING_LEVEL:
			var cost_bb: Array[String] = []
			for c in _settlement_sys.get_upgrade_cost(bid):
				var cid := str(c["item_id"])
				var need := int(c["count"])
				var have := _active_inv.count_item(cid) if _active_inv != null else 0
				var iname := str(ConfigDB.get_item(cid).get("name", cid))
				var hex := "#6EE8A0" if have >= need else "#F27462"
				cost_bb.append("[color=%s]%s %d/%d[/color]" % [hex, iname, have, need])
			var cost_rt := RichTextLabel.new()
			cost_rt.bbcode_enabled = true
			cost_rt.fit_content = true
			cost_rt.scroll_active = false
			cost_rt.mouse_filter = Control.MOUSE_FILTER_IGNORE
			cost_rt.text = "[color=#EED87A]Улучшение до Ур. %d: [/color]" % (lv + 1) + ", ".join(cost_bb)
			cost_rt.add_theme_font_size_override("normal_font_size", 13)
			if UiSpriteHelper.font_regular() != null:
				cost_rt.add_theme_font_override("normal_font", UiSpriteHelper.font_regular())
			info.add_child(cost_rt)
			if not bool(chk["ok"]):
				info.add_child(_make_label(str(chk["reason"]).replace("Ур.", "Ур. "), 12, Color(0.96, 0.46, 0.40), false))
			var up_btn := _make_btn("УЛУЧШИТЬ", Vector2(130, 40), bool(chk["ok"]), func() -> void:
				_settlement_sys.upgrade_building(bid, _active_inv)
				_refresh_settlement()
			, bool(chk["ok"]))
			up_btn.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			row.add_child(up_btn)
		else:
			row.add_child(_make_label("МАКС. УРОВЕНЬ", 14, Color(0.34, 0.94, 0.64), true))


func _populate_settlement_expeditions() -> void:
	var reg_bar := HBoxContainer.new()
	reg_bar.add_theme_constant_override("separation", 8)
	_st_content.add_child(reg_bar)
	for rid in SettSys.REGION_ORDER:
		var rdef := SettSys.EXPEDITION_REGIONS[rid] as Dictionary
		var prog := int(_settlement_sys.expedition_progress.get(rid, 0))
		var unl := _settlement_sys.is_region_unlocked(rid)
		var txt := "%s (%d/%d)%s" % [str(rdef["name"]), prog, SettSys.MAX_EXPEDITION_STAGE, "" if unl else " [Закрыт]"]
		var rb := _make_btn(txt, Vector2(0, 36), _st_selected_region == rid, func() -> void:
			_st_selected_region = rid
			_refresh_settlement()
		)
		rb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		reg_bar.add_child(rb)

	var cur_cleared := int(_settlement_sys.expedition_progress.get(_st_selected_region, 0))
	var next_stage := mini(SettSys.MAX_EXPEDITION_STAGE, cur_cleared + 1)
	var squad_gs := _settlement_sys.get_squad_gear_score()
	var rec_gs := _settlement_sys.get_recommended_stage_gs(_st_selected_region, next_stage)
	var launch_row := HBoxContainer.new()
	launch_row.add_theme_constant_override("separation", 12)
	_st_content.add_child(launch_row)
	var g_lbl := _make_label(
		"Этап %d/%d   •   Сила отряда (GS): %d  /  Реком.: %d   •   Отряд: %d/%d" % [
			next_stage, SettSys.MAX_EXPEDITION_STAGE,
			int(squad_gs), int(rec_gs),
			_settlement_sys.active_squad.size(), _settlement_sys.get_max_squad_size(),
		], 15, Color(0.42, 0.94, 0.78) if squad_gs >= rec_gs * 0.9 else Color(0.98, 0.64, 0.34), true
	)
	g_lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	launch_row.add_child(g_lbl)
	var run_btn := _make_btn("В ЭКСПЕДИЦИЮ!", Vector2(168, 40), true, func() -> void:
		var res := _settlement_sys.run_expedition(_st_selected_region, next_stage)
		expedition_completed.emit(res)
		_refresh_settlement()
	, _settlement_sys.is_region_unlocked(_st_selected_region))
	launch_row.add_child(run_btn)

	if not _settlement_sys.last_expedition_result.is_empty():
		var lr := _settlement_sys.last_expedition_result
		var col := Color(0.32, 0.96, 0.52) if bool(lr.get("victory", false)) else Color(0.98, 0.36, 0.32)
		var summary := "%s — %s Этап %d (%d/3 волн, +%d жетонов)" % [
			"ПОБЕДА" if bool(lr.get("victory", false)) else "ПОРАЖЕНИЕ",
			str(lr.get("region_name", "")), int(lr.get("stage", 1)),
			int(lr.get("waves_cleared", 0)), int(lr.get("tokens_earned", 0)),
		]
		_st_content.add_child(_make_label(summary, 14, col, true))

	for mid in SettSys.MERCENARY_ORDER:
		var mdef := SettSys.MERCENARY_CATALOG[mid] as Dictionary
		var rec := _settlement_sys.is_mercenary_recruited(mid)
		var in_sq := _settlement_sys.active_squad.has(mid)
		var card := PanelContainer.new()
		card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, TEAL_BORDER if in_sq else CARD_BORDER, 2 if in_sq else 1, 2))
		_st_content.add_child(card)
		var mg := MarginContainer.new()
		mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
		mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
		card.add_child(mg)
		var row := HBoxContainer.new()
		row.add_theme_constant_override("separation", 10)
		mg.add_child(row)

		var pic := TextureRect.new(); pic.custom_minimum_size = Vector2(44, 44); pic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		UiSpriteHelper.apply_sprite(pic, str(mdef["sprite"]))
		row.add_child(pic)

		var info := VBoxContainer.new()
		info.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		info.alignment = BoxContainer.ALIGNMENT_CENTER
		row.add_child(info)
		if rec:
			info.add_child(_make_label("%s (%s)  —  Ур.%d  •  GS: %d" % [
				str(mdef["name"]), str(mdef["role_ru"]),
				_settlement_sys.get_mercenary_level(mid), int(_settlement_sys.get_mercenary_gear_score(mid)),
			], 15, Color(0.94, 0.98, 0.95), true))
			row.add_child(_make_btn("Ур.+1 (%d ж.)" % _settlement_sys.get_level_up_token_cost(mid), Vector2(126, 36), false, func() -> void:
				_settlement_sys.level_up_mercenary(mid, 1)
				_refresh_settlement()
			))
			row.add_child(_make_btn("В ОТРЯДЕ" if in_sq else "ВЗЯТЬ", Vector2(108, 36), in_sq, func() -> void:
				_settlement_sys.toggle_squad_member(mid)
				_refresh_settlement()
			))
		else:
			info.add_child(_make_label("%s (%s) — Не нанят (Баз. GS: %d)" % [str(mdef["name"]), str(mdef["role_ru"]), int(mdef["base_gs"])], 15, Color(0.68, 0.74, 0.72), true))
			row.add_child(_make_btn("НАНЯТЬ (%d ж.)" % int(mdef["recruit_tokens"]), Vector2(142, 36), true, func() -> void:
				_settlement_sys.recruit_mercenary(mid, _active_inv)
				_refresh_settlement()
			))


# ==============================================================================
# (C) RAIDERS TASKS + 1-TO-1 REAL APK RaidersPanel SPLIT-SCREEN SHARE!
# ==============================================================================
func _build_raiders_dialog() -> void:
	_rd_root = Control.new()
	_rd_root.name = "RaidersDialogRoot"
	_rd_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_rd_root.visible = false
	add_child(_rd_root)
	_rd_root.add_child(LootDialogView.make_ldoe_dialog_backdrop())

	# --- SUBVIEW 1: RAIDERS TASKS & RAID LAUNCH ---
	_rd_tasks_view = VBoxContainer.new()
	_rd_tasks_view.anchor_left = 0.035; _rd_tasks_view.anchor_right = 0.910
	_rd_tasks_view.anchor_top = 0.040; _rd_tasks_view.anchor_bottom = 0.955
	(_rd_tasks_view as VBoxContainer).add_theme_constant_override("separation", 10)
	_rd_root.add_child(_rd_tasks_view)

	_rd_tasks_view.add_child(_make_header("Image_Raiders", "Рейдеры и Рейды"))

	# Top status strip (Skulls 0..4, Reputation, Revenge Timer)
	var strip := PanelContainer.new()
	strip.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, CARD_BORDER, 1, 2))
	_rd_tasks_view.add_child(strip)
	var smg := MarginContainer.new()
	smg.add_theme_constant_override("margin_left", 12); smg.add_theme_constant_override("margin_right", 12)
	smg.add_theme_constant_override("margin_top", 7); smg.add_theme_constant_override("margin_bottom", 7)
	strip.add_child(smg)
	var shb := HBoxContainer.new()
	shb.add_theme_constant_override("separation", 14)
	smg.add_child(shb)

	shb.add_child(_make_label("Угроза:", 15, Color(0.90, 0.92, 0.90), true))
	_rd_threat_box = HBoxContainer.new()
	_rd_threat_box.add_theme_constant_override("separation", 4)
	shb.add_child(_rd_threat_box)
	_rd_rep_lbl = _make_label("Репутация: 0/200", 15, Color(0.42, 0.92, 0.78), true)
	shb.add_child(_rd_rep_lbl)
	var sp := Control.new(); sp.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	shb.add_child(sp)
	_rd_revenge_lbl = _make_label("Ответный рейд: не активен", 14, Color(0.76, 0.82, 0.80), false)
	shb.add_child(_rd_revenge_lbl)

	var r_body := HBoxContainer.new()
	r_body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	r_body.add_theme_constant_override("separation", 14)
	_rd_tasks_view.add_child(r_body)

	# Left Raider Portrait & Speech Card
	var r_left := PanelContainer.new()
	r_left.custom_minimum_size = Vector2(280, 0)
	r_left.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.12, 0.11, 0.92), CARD_BORDER, 1, 2))
	r_body.add_child(r_left)
	var rl_mg := MarginContainer.new()
	rl_mg.add_theme_constant_override("margin_left", 14); rl_mg.add_theme_constant_override("margin_right", 14)
	rl_mg.add_theme_constant_override("margin_top", 14); rl_mg.add_theme_constant_override("margin_bottom", 14)
	r_left.add_child(rl_mg)
	var rl_vb := VBoxContainer.new()
	rl_vb.add_theme_constant_override("separation", 10)
	rl_mg.add_child(rl_vb)
	var r_pic := TextureRect.new()
	r_pic.custom_minimum_size = Vector2(180, 180)
	r_pic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
	UiSpriteHelper.apply_sprite(r_pic, "Image_Raider")
	rl_vb.add_child(r_pic)
	var r_quote := _make_label("«Выполни наши 5 заданий — и мы наведём тебя на богатую базу соседа. Но после рейда не забудь поделиться добычей!»", 13, Color(0.86, 0.90, 0.88), false)
	r_quote.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	r_quote.size_flags_vertical = Control.SIZE_EXPAND_FILL
	rl_vb.add_child(r_quote)
	_rd_action_box = HBoxContainer.new()
	_rd_action_box.alignment = BoxContainer.ALIGNMENT_CENTER
	rl_vb.add_child(_rd_action_box)

	# Right 5-Task Checklist
	var tscroll := ScrollContainer.new()
	tscroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	tscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	r_body.add_child(tscroll)
	_rd_task_list = VBoxContainer.new()
	_rd_task_list.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	_rd_task_list.add_theme_constant_override("separation", 8)
	tscroll.add_child(_rd_task_list)

	# --- SUBVIEW 2: 1-TO-1 REAL APK RaidersPanel SPLIT-SCREEN SHARE! ---
	_rd_share_view = Control.new()
	_rd_share_view.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_rd_share_view.visible = false
	_rd_root.add_child(_rd_share_view)

	# Left half: Inventory (click item to add 1 to Raiders Share tray!)
	var sh_left := VBoxContainer.new()
	sh_left.anchor_left = 0.035; sh_left.anchor_right = 0.445
	sh_left.anchor_top = 0.045; sh_left.anchor_bottom = 0.945
	sh_left.add_theme_constant_override("separation", 8)
	_rd_share_view.add_child(sh_left)
	sh_left.add_child(_make_header("Icon_inventory", "Инвентарь (нажмите, чтобы предложить)"))
	var sh_iscroll := ScrollContainer.new()
	sh_iscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	sh_left.add_child(sh_iscroll)
	_rd_share_inv_grid = GridContainer.new()
	_rd_share_inv_grid.columns = 5
	_rd_share_inv_grid.add_theme_constant_override("h_separation", 6)
	_rd_share_inv_grid.add_theme_constant_override("v_separation", 6)
	sh_iscroll.add_child(_rd_share_inv_grid)

	# Right half: REAL APK 0f3135be67c2bcfa85af7de72eef71c4/RaidersPanel!
	var r_host := Control.new()
	r_host.anchor_left = 0.465; r_host.anchor_right = 0.915
	r_host.anchor_top = 0.025; r_host.anchor_bottom = 0.975
	_rd_share_view.add_child(r_host)

	_rd_apk_built = UnityUiBuilder.build_from_pack(
		RAIDERS_PANEL_PREFAB,
		Vector2(1280.0, 720.0),
		UiSpriteHelper.font_regular(),
		false,
		UnityUiBuilder.LDOE_REF_RES
	)
	if _rd_apk_built != null and _rd_apk_built.root != null:
		_rd_apk_built.root.visible = true
		_rd_apk_built.root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		r_host.add_child(_rd_apk_built.root)

		var tp := _rd_apk_built.find_first("TitlePanel")
		if tp != null:
			tp.anchor_left = 0.02; tp.anchor_right = 0.98; tp.anchor_top = 0.01; tp.anchor_bottom = 0.01
			tp.offset_left = 0; tp.offset_right = 0; tp.offset_top = 8; tp.offset_bottom = 52
			var tic := UnityUiBuilder.find_node(tp, "Icon")
			if tic != null:
				tic.anchor_left = 0.0; tic.anchor_right = 0.0; tic.anchor_top = 0.5; tic.anchor_bottom = 0.5
				tic.offset_left = 0; tic.offset_right = 38; tic.offset_top = -19; tic.offset_bottom = 19
			var thdr := UnityUiBuilder.find_node(tp, "Header")
			if thdr != null:
				thdr.anchor_left = 0.0; thdr.anchor_right = 1.0; thdr.anchor_top = 0.0; thdr.anchor_bottom = 1.0
				thdr.offset_left = 48; thdr.offset_right = 0; thdr.offset_top = 4; thdr.offset_bottom = -4
				var tlbl := UnityUiBuilder.find_label(thdr)
				if tlbl != null:
					tlbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					tlbl.offset_left = 12; tlbl.offset_right = -10
					tlbl.text = "РЕЙДЕР — ДОЛЯ ДОБЫЧИ"
					tlbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_LEFT
					tlbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					tlbl.add_theme_font_size_override("font_size", 21)
					tlbl.add_theme_color_override("font_color", Color.WHITE)
					if UiSpriteHelper.font_bold() != null:
						tlbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

		var rp := _rd_apk_built.find_first("RaiderPanel")
		if rp != null:
			rp.anchor_left = 0.02; rp.anchor_right = 0.98; rp.anchor_top = 0.10; rp.anchor_bottom = 0.32
			rp.offset_left = 0; rp.offset_right = 0; rp.offset_top = 0; rp.offset_bottom = 0
			var r_img := rp.get_node_or_null("Image") as TextureRect
			if r_img != null:
				r_img.anchor_left = 0.0; r_img.anchor_right = 0.0; r_img.anchor_top = 0.0; r_img.anchor_bottom = 1.0
				r_img.offset_left = 4; r_img.offset_right = 144; r_img.offset_top = 4; r_img.offset_bottom = -4
				r_img.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
			var mp := UnityUiBuilder.find_node(rp, "MessagePanel")
			if mp != null:
				mp.anchor_left = 0.0; mp.anchor_right = 1.0; mp.anchor_top = 0.05; mp.anchor_bottom = 0.95
				mp.offset_left = 166; mp.offset_right = -4; mp.offset_top = 0; mp.offset_bottom = 0
				_rd_share_msg_lbl = UnityUiBuilder.find_label(mp)
				if _rd_share_msg_lbl != null:
					_rd_share_msg_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
					_rd_share_msg_lbl.offset_left = 16; _rd_share_msg_lbl.offset_right = -14
					_rd_share_msg_lbl.offset_top = 8; _rd_share_msg_lbl.offset_bottom = -8
					_rd_share_msg_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
					_rd_share_msg_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
					_rd_share_msg_lbl.add_theme_font_size_override("font_size", 15)
					_rd_share_msg_lbl.add_theme_color_override("font_color", Color(0.10, 0.12, 0.11, 1.0))
					if UiSpriteHelper.font_bold() != null:
						_rd_share_msg_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())

		var ep := _rd_apk_built.find_first("ExchangePanel")
		if ep != null:
			ep.anchor_left = 0.02; ep.anchor_right = 0.98; ep.anchor_top = 0.34; ep.anchor_bottom = 0.69
			ep.offset_left = 0; ep.offset_right = 0; ep.offset_top = 0; ep.offset_bottom = 0
			var items_n := UnityUiBuilder.find_node(ep, "Items")
			_rd_share_cells.clear()
			if items_n != null:
				items_n.visible = false
			var tip_n := UnityUiBuilder.find_node(ep, "Tip")
			if tip_n != null:
				tip_n.visible = false
			# Clean 4x2 Raider Share Tray inside authentic ExchangePanel
			var tray_vb := VBoxContainer.new()
			tray_vb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			tray_vb.offset_left = 10; tray_vb.offset_right = -10; tray_vb.offset_top = 8; tray_vb.offset_bottom = -8
			tray_vb.add_theme_constant_override("separation", 6)
			ep.add_child(tray_vb)
			tray_vb.add_child(_make_label("ДОЛЯ РЕЙДЕРОВ (НАЖМИТЕ НА СЛОТ, ЧТОБЫ УБРАТЬ)", 13, Color(0.76, 0.92, 0.84), true))
			var center_g := CenterContainer.new()
			center_g.size_flags_vertical = Control.SIZE_EXPAND_FILL
			tray_vb.add_child(center_g)
			var tray_grid := GridContainer.new()
			tray_grid.columns = 4
			tray_grid.add_theme_constant_override("h_separation", 10)
			tray_grid.add_theme_constant_override("v_separation", 10)
			center_g.add_child(tray_grid)
			for _ci in range(8):
				var chost := Control.new()
				chost.custom_minimum_size = Vector2(78, 78)
				tray_grid.add_child(chost)
				_rd_share_cells.append(chost)

		var rep_p := _rd_apk_built.find_first("ReputationPanel")
		if rep_p != null:
			rep_p.anchor_left = 0.02; rep_p.anchor_right = 0.98; rep_p.anchor_top = 0.71; rep_p.anchor_bottom = 0.85
			rep_p.offset_left = 0; rep_p.offset_right = 0; rep_p.offset_top = 0; rep_p.offset_bottom = 0
			# Reposition knife icon cleanly to far-left so ZERO overlap with "Оценка доли и репутация"!
			var knife_ic := rep_p.get_node_or_null("Image") as Control
			if knife_ic != null:
				knife_ic.anchor_left = 0.0; knife_ic.anchor_right = 0.0
				knife_ic.anchor_top = 0.5; knife_ic.anchor_bottom = 0.5
				knife_ic.offset_left = 10; knife_ic.offset_right = 62
				knife_ic.offset_top = -26; knife_ic.offset_bottom = 26
			var r_lbl := UnityUiBuilder.find_node(rep_p, "Label") as Label
			if r_lbl != null:
				r_lbl.anchor_left = 0.0; r_lbl.anchor_right = 0.54; r_lbl.anchor_top = 0.14; r_lbl.anchor_bottom = 0.48
				r_lbl.offset_left = 76; r_lbl.offset_right = 0; r_lbl.offset_top = 0; r_lbl.offset_bottom = 0
				r_lbl.text = "Оценка доли"
				r_lbl.add_theme_font_size_override("font_size", 15)
				r_lbl.add_theme_color_override("font_color", Color.WHITE)
			_rd_share_rep_lbl = UnityUiBuilder.find_node(rep_p, "Amount") as Label
			if _rd_share_rep_lbl != null:
				_rd_share_rep_lbl.anchor_left = 0.48; _rd_share_rep_lbl.anchor_right = 0.96; _rd_share_rep_lbl.anchor_top = 0.14; _rd_share_rep_lbl.anchor_bottom = 0.48
				_rd_share_rep_lbl.offset_left = 0; _rd_share_rep_lbl.offset_right = 0; _rd_share_rep_lbl.offset_top = 0; _rd_share_rep_lbl.offset_bottom = 0
				_rd_share_rep_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
				_rd_share_rep_lbl.add_theme_font_size_override("font_size", 14)
				_rd_share_rep_lbl.add_theme_color_override("font_color", Color(0.94, 0.96, 0.92))
			var r_pb := UnityUiBuilder.find_node(rep_p, "ProgressBar")
			if r_pb != null:
				r_pb.anchor_left = 0.0; r_pb.anchor_right = 0.96; r_pb.anchor_top = 0.58; r_pb.anchor_bottom = 0.76
				r_pb.offset_left = 76; r_pb.offset_right = 0; r_pb.offset_top = 0; r_pb.offset_bottom = 0
				_rd_share_rep_fill = UnityUiBuilder.find_node(r_pb, "Level")
				if _rd_share_rep_fill != null:
					_rd_share_rep_fill.anchor_left = 0.0; _rd_share_rep_fill.anchor_top = 0.0; _rd_share_rep_fill.anchor_bottom = 1.0
					_rd_share_rep_fill.offset_left = 0; _rd_share_rep_fill.offset_right = 0; _rd_share_rep_fill.offset_top = 0; _rd_share_rep_fill.offset_bottom = 0

		var b_sh := _rd_apk_built.find_first("ButtonShare")
		if b_sh != null:
			b_sh.anchor_left = 0.08; b_sh.anchor_right = 0.92; b_sh.anchor_top = 0.87; b_sh.anchor_bottom = 0.97
			b_sh.offset_left = 0; b_sh.offset_right = 0; b_sh.offset_top = 0; b_sh.offset_bottom = 0
			_rd_share_commit_lbl = UnityUiBuilder.find_label(b_sh)
			if _rd_share_commit_lbl != null:
				_rd_share_commit_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
				_rd_share_commit_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
				_rd_share_commit_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
				_rd_share_commit_lbl.add_theme_font_size_override("font_size", 18)
				_rd_share_commit_lbl.add_theme_color_override("font_color", Color.WHITE)
				if UiSpriteHelper.font_bold() != null:
					_rd_share_commit_lbl.add_theme_font_override("font", UiSpriteHelper.font_bold())
				_rd_share_commit_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
			_rd_share_commit_btn = UnityUiBuilder.get_button(b_sh)
			if _rd_share_commit_btn != null:
				_rd_share_commit_btn.pressed.connect(_on_commit_share)

	_rd_root.add_child(LootDialogView.make_close_strip(close_all))


func _refresh_raiders() -> void:
	if _raid_sys == null:
		return
	var share_mode := _raid_sys.raid_share_pending
	_rd_tasks_view.visible = not share_mode
	_rd_share_view.visible = share_mode

	if share_mode:
		_refresh_raiders_share()
		return

	_clear_children(_rd_threat_box)
	for i in range(RaidSys.MAX_SKULL_THREAT):
		var badge := PanelContainer.new()
		badge.custom_minimum_size = Vector2(28, 28)
		var is_on := i < _raid_sys.skull_threat_level
		badge.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(
			Color(0.68, 0.16, 0.14, 0.96) if is_on else Color(0.24, 0.28, 0.27, 0.92),
			Color(1.0, 0.42, 0.34, 1.0) if is_on else Color(0.48, 0.56, 0.54, 0.86), 1, 4
		))
		var bmg := MarginContainer.new()
		bmg.add_theme_constant_override("margin_left", 3); bmg.add_theme_constant_override("margin_right", 3)
		bmg.add_theme_constant_override("margin_top", 3); bmg.add_theme_constant_override("margin_bottom", 3)
		badge.add_child(bmg)
		var sk := TextureRect.new()
		sk.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		sk.size_flags_vertical = Control.SIZE_EXPAND_FILL
		if not UiSpriteHelper.apply_sprite(sk, "Icon_Threat_Boss_Damage_And_Hp"):
			UiSpriteHelper.apply_sprite(sk, "Icon_Threat_Increased_Damage")
		sk.modulate = Color(1.0, 0.96, 0.92, 1.0) if is_on else Color(0.84, 0.88, 0.86, 0.86)
		bmg.add_child(sk)
		_rd_threat_box.add_child(badge)

	_rd_rep_lbl.text = "Репутация рейдеров: %d / 200" % _raid_sys.raider_reputation
	_rd_revenge_lbl.text = ("Ответный рейд через: %s" % _raid_sys.get_revenge_remaining_str()) if _raid_sys.revenge_raid_active else "Ответный рейд: не активен"
	_rd_revenge_lbl.add_theme_color_override("font_color", Color(1.0, 0.38, 0.30) if _raid_sys.revenge_raid_active else Color(0.72, 0.80, 0.78))

	_clear_children(_rd_task_list)
	if not _raid_sys.raiders_called:
		_rd_task_list.add_child(_make_label("Вызовите рейдеров по CB-Радио, чтобы получить 5 заданий на разведку соседней базы.", 15, Color(0.84, 0.90, 0.88), false))
	else:
		_rd_task_list.add_child(_make_label("ЗАДАНИЯ РЕЙДЕРОВ (%d / 5)" % _raid_sys.get_completed_task_count(), 16, Color(0.95, 0.98, 0.96), true))
		for t in _raid_sys.active_tasks:
			var cur := int(t.get("current", 0))
			var req := maxi(1, int(t.get("required", 1)))
			var done := cur >= req
			var row_p := PanelContainer.new()
			row_p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(CARD_BG, Color(0.28, 0.90, 0.56) if done else CARD_BORDER, 2 if done else 1, 2))
			_rd_task_list.add_child(row_p)
			var mg := MarginContainer.new()
			mg.add_theme_constant_override("margin_left", 12); mg.add_theme_constant_override("margin_right", 12)
			mg.add_theme_constant_override("margin_top", 8); mg.add_theme_constant_override("margin_bottom", 8)
			row_p.add_child(mg)
			var hb := HBoxContainer.new()
			hb.add_theme_constant_override("separation", 10)
			mg.add_child(hb)
			var lbl := _make_label(str(t["title"]), 15, Color(0.42, 0.96, 0.62) if done else Color(0.92, 0.95, 0.93), done)
			lbl.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			hb.add_child(lbl)
			hb.add_child(_make_label("%d / %d" % [cur, req], 15, Color(0.42, 0.96, 0.62) if done else Color(0.94, 0.82, 0.40), true))
			if done:
				var chk := TextureRect.new()
				chk.custom_minimum_size = Vector2(24, 24)
				UiSpriteHelper.apply_sprite(chk, "Icon_Check")
				hb.add_child(chk)
		var footer_p := PanelContainer.new()
		footer_p.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.12, 0.11, 0.88), Color(0.24, 0.42, 0.38, 0.75), 1, 2))
		_rd_task_list.add_child(footer_p)
		var fmg := MarginContainer.new()
		fmg.add_theme_constant_override("margin_left", 12); fmg.add_theme_constant_override("margin_right", 12)
		fmg.add_theme_constant_override("margin_top", 8); fmg.add_theme_constant_override("margin_bottom", 8)
		footer_p.add_child(fmg)
		var flbl := _make_label("Выполните все 5 заданий, чтобы открыть координаты соседней базы на глобальной карте. В рейде следите за шкалой шума — на 100 прибывает Громила.", 13, Color(0.78, 0.88, 0.84), false)
		flbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
		fmg.add_child(flbl)

	_clear_children(_rd_action_box)
	if not _raid_sys.raiders_called:
		_rd_action_box.add_child(_make_btn("ВЫЗВАТЬ РЕЙДЕРОВ", Vector2(230, 44), true, func() -> void:
			_raid_sys.call_raiders(0)
			_refresh_raiders()
		))
	elif _raid_sys.raid_base_unlocked:
		var bname := str(_raid_sys.current_raid_base.get("name", "База соседа"))
		_rd_action_box.add_child(_make_btn("НАЧАТЬ РЕЙД: %s" % bname.to_upper(), Vector2(240, 46), true, func() -> void:
			_raid_sys.start_raid()
			show_noise_hud(_raid_sys)
			close_all()
			raid_start_requested.emit()
		, true, BTN_WARN))
	else:
		_rd_action_box.add_child(_make_btn("ОТКАЗАТЬСЯ ОТ ЗАДАНИЙ", Vector2(236, 42), true, func() -> void:
			_raid_sys.raiders_called = false
			_raid_sys.active_tasks.clear()
			_refresh_raiders()
		, true, BTN_WARN))


func _build_offered_array() -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for iid in _rd_selected_offer.keys():
		var cnt := int(_rd_selected_offer[iid])
		if cnt > 0:
			out.append({"item_id": str(iid), "count": cnt})
	return out


func _refresh_raiders_share() -> void:
	var offered_arr := _build_offered_array()
	var preview := _raid_sys.evaluate_share(offered_arr, null, false)
	if _rd_share_msg_lbl != null:
		_rd_share_msg_lbl.text = "«%s»" % str(preview["message"])
		# Crisp dark ink on light parchment MessagePanel -> 10:1 contrast!
		_rd_share_msg_lbl.add_theme_color_override("font_color", Color(0.06, 0.36, 0.14, 1.0) if bool(preview["satisfied"]) else Color(0.12, 0.14, 0.12, 1.0))

	var off_val := int(preview["offered_value"])
	var req_val := maxi(1, int(preview["required_value"]))
	var ratio := clampf(float(preview["ratio"]), 0.0, 1.0)
	if _rd_share_rep_lbl != null:
		_rd_share_rep_lbl.text = "%d / %d (%.0f%%) • Репутация: %d / 200" % [off_val, req_val, ratio * 100.0, _raid_sys.raider_reputation]
	if _rd_share_rep_fill != null:
		_rd_share_rep_fill.anchor_right = ratio
		_rd_share_rep_fill.self_modulate = Color(0.32, 0.92, 0.56) if bool(preview["satisfied"]) else Color(0.96, 0.68, 0.22)

	var b_sh_c := _rd_apk_built.find_first("ButtonShare") if _rd_apk_built != null else null
	if _rd_share_commit_lbl != null:
		_rd_share_commit_lbl.text = "ОТДАТЬ ДОЛЮ РЕЙДЕРАМ" if not offered_arr.is_empty() else "НЕ ОТДАВАТЬ НИЧЕГО"
	if b_sh_c != null:
		var warn_bg := b_sh_c.get_node_or_null("_ShareWarnBg") as Panel
		if warn_bg == null:
			warn_bg = Panel.new()
			warn_bg.name = "_ShareWarnBg"
			warn_bg.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			warn_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			b_sh_c.add_child(warn_bg)
			b_sh_c.move_child(warn_bg, 0)
		b_sh_c.self_modulate = Color(0, 0, 0, 0)
		if offered_arr.is_empty():
			warn_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.56, 0.16, 0.14, 0.96), Color(0.96, 0.42, 0.34, 1.0), 2, 3))
		else:
			warn_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.11, 0.44, 0.42, 0.96), Color(0.28, 0.90, 0.84, 1.0), 2, 3))

	# Populate 8-slot APK Raider Share Tray
	for i in range(_rd_share_cells.size()):
		var chost := _rd_share_cells[i]
		_clear_children(chost)
		if i < offered_arr.size():
			var it := offered_arr[i]
			var iid := str(it["item_id"])
			var btn := Button.new()
			btn.flat = true
			btn.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			var vis := UiSpriteHelper.make_item_slot_visual({"item_id": iid, "count": int(it["count"]), "durability": 0}, Vector2(78, 78), true)
			vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
			btn.add_child(vis)
			var iid_cap := iid
			btn.pressed.connect(func() -> void:
				var c := int(_rd_selected_offer.get(iid_cap, 0)) - 1
				if c <= 0:
					_rd_selected_offer.erase(iid_cap)
				else:
					_rd_selected_offer[iid_cap] = c
				_refresh_raiders_share()
			)
			chost.add_child(btn)
		else:
			chost.add_child(UiSpriteHelper.make_item_slot_visual({}, Vector2(78, 78), false))

	# Populate left Inventory Grid (25+ slots, clicking adds 1 to Raider Share Tray)
	_clear_children(_rd_share_inv_grid)
	if _active_inv != null:
		var cap := _active_inv.get_capacity()
		for i in range(maxi(25, cap)):
			var locked := i >= cap
			var sl := {} if locked else _active_inv.get_slot(i)
			var btn := Button.new()
			btn.flat = true
			btn.disabled = locked
			btn.custom_minimum_size = Vector2(68, 68)
			var iid := str(sl.get("item_id", ""))
			var offered_cnt := int(_rd_selected_offer.get(iid, 0)) if not iid.is_empty() else 0
			var vis := UiSpriteHelper.make_item_slot_visual(sl, Vector2(68, 68), offered_cnt > 0)
			if locked:
				vis.modulate = Color(0.55, 0.58, 0.54, 0.42)
			vis.mouse_filter = Control.MOUSE_FILTER_IGNORE
			btn.add_child(vis)
			if (not locked) and not InventoryComp.is_slot_empty(sl):
				var iid_cap := iid
				btn.pressed.connect(func() -> void:
					var owned := _active_inv.count_item(iid_cap)
					var cur_o := int(_rd_selected_offer.get(iid_cap, 0))
					if cur_o < owned and (_rd_selected_offer.has(iid_cap) or _rd_selected_offer.size() < 8):
						_rd_selected_offer[iid_cap] = cur_o + 1
						_refresh_raiders_share()
				)
			_rd_share_inv_grid.add_child(btn)


func _on_commit_share() -> void:
	if _raid_sys == null:
		return
	var res := _raid_sys.evaluate_share(_build_offered_array(), _active_inv, true)
	_rd_selected_offer.clear()
	share_submitted.emit(res)
	_refresh_raiders()


func _build_noise_hud() -> void:
	_noise_hud = PanelContainer.new()
	_noise_hud.name = "RaidNoiseHud"
	_noise_hud.anchor_left = 0.5; _noise_hud.anchor_right = 0.5
	_noise_hud.anchor_top = 0.0; _noise_hud.anchor_bottom = 0.0
	_noise_hud.offset_left = -210; _noise_hud.offset_right = 210
	_noise_hud.offset_top = 12; _noise_hud.offset_bottom = 78
	_noise_hud.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_noise_hud.visible = false
	_noise_hud.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.08, 0.10, 0.10, 0.90), Color(0.86, 0.42, 0.24, 0.90), 2, 5))
	add_child(_noise_hud)

	var mg := MarginContainer.new()
	mg.add_theme_constant_override("margin_left", 10); mg.add_theme_constant_override("margin_right", 10)
	mg.add_theme_constant_override("margin_top", 6); mg.add_theme_constant_override("margin_bottom", 6)
	mg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_noise_hud.add_child(mg)

	var vb := VBoxContainer.new()
	vb.add_theme_constant_override("separation", 4)
	vb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	mg.add_child(vb)

	var top := HBoxContainer.new()
	top.add_theme_constant_override("separation", 8)
	top.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(top)
	var nic := TextureRect.new(); nic.custom_minimum_size = Vector2(20, 20)
	nic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(nic, "Icon_Contracts_Noise")
	top.add_child(nic)
	_noise_lbl = _make_label("ШУМ РЕЙДА: 0 / 100", 14, Color.WHITE, true)
	_noise_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	top.add_child(_noise_lbl)

	var bar_bg := ColorRect.new()
	bar_bg.custom_minimum_size = Vector2(390, 12)
	bar_bg.color = Color(0.14, 0.16, 0.16, 0.95)
	bar_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(bar_bg)

	_noise_fill = ColorRect.new()
	_noise_fill.anchor_left = 0.0; _noise_fill.anchor_right = 0.0
	_noise_fill.anchor_top = 0.0; _noise_fill.anchor_bottom = 1.0
	_noise_fill.color = Color(0.24, 0.80, 0.56, 1.0)
	_noise_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	bar_bg.add_child(_noise_fill)

	for frac in [0.25, 0.50, 0.75]:
		var mk := ColorRect.new()
		mk.anchor_left = frac; mk.anchor_right = frac
		mk.anchor_top = 0.0; mk.anchor_bottom = 1.0
		mk.offset_left = -1; mk.offset_right = 1
		mk.color = Color(0.05, 0.05, 0.05, 0.85)
		mk.mouse_filter = Control.MOUSE_FILTER_IGNORE
		bar_bg.add_child(mk)

	_noise_warn_lbl = _make_label("Тихо (пороги волн: 25 / 50 / 75 / 100)", 12, Color(0.74, 0.88, 0.82), false)
	_noise_warn_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vb.add_child(_noise_warn_lbl)
