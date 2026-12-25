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

# Survivor's Path — 1-to-1 APK NewTrophyRoadDialog (UI Toolkit UXML + TrophyRoad.uss + 13 chapters)
const TROPHY_ROAD_CHAPTERS: Dictionary = {
	"main": [
		{
			"id": "tutor_ch_1", "title": "Новое начало", "image": "image_trophyroad_builder", "icon": "Icon_Builder",
			"desc": "Моя жизнь не закончилась после апокалипсиса. Но нужно привыкнуть к новой реальности.",
			"quest_ids": ["sp_1_1", "sp_1_2", "sp_1_3"],
			"showcase": [{"item_id": "glock", "count": 1}, {"item_id": "medkit", "count": 5}],
			"premium_bonus": {"item_id": "glock", "count": 1},
		},
		{
			"id": "tutor_ch_2", "title": "Верный друг", "image": "image_trophyroad_dog", "icon": "Icon_Puppy",
			"desc": "Надёжный компаньон с клыками и острым нюхом — хорошая опора для выживания.",
			"quest_ids": ["sp_1_4", "sp_1_5"],
			"showcase": [{"item_id": "crowbar", "count": 1}, {"item_id": "coupon_green", "count": 5}],
			"premium_bonus": {"item_id": "medkit", "count": 10},
		},
		{
			"id": "tutor_ch_3", "title": "Мощный выстрел", "image": "image_trophyroad_workbench", "icon": "Icon_Weapon_mod",
			"desc": "Жизнь теперь — опасная штука. Стоит позаботиться о качественном оружии.",
			"quest_ids": ["sp_2_1", "sp_2_2", "sp_2_3"],
			"showcase": [{"item_id": "m16", "count": 1}, {"item_id": "chopper_fork", "count": 1}],
			"premium_bonus": {"item_id": "ak47", "count": 1},
		},
		{
			"id": "tutor_ch_4", "title": "Железный воин", "image": "image_trophyroad_chopper", "icon": "Icon_CollectionChopper",
			"desc": "Морпех ждёт, что я помогу ему в «Альфе». Сколько же там должно быть амуниции...",
			"quest_ids": ["sp_2_4", "sp_2_5", "sp_3_1"],
			"showcase": [{"item_id": "ak47", "count": 1}, {"item_id": "military_backpack", "count": 1}],
			"premium_bonus": {"item_id": "tactical_backpack", "count": 1},
		},
		{
			"id": "ch_winter_region", "title": "Север", "image": "image_trophyroad_winter_region", "icon": "Icon_CollectionChopper",
			"desc": "Крис пытается изучить регион, чтобы спасти всё человечество. Надо ему помочь.",
			"quest_ids": ["sp_3_2", "sp_3_3", "sp_3_4"],
			"showcase": [{"item_id": "swat_jacket", "count": 1}, {"item_id": "shotgun", "count": 1}],
			"premium_bonus": {"item_id": "winter_jacket", "count": 1},
		},
		{
			"id": "ch_craft_speedboat", "title": "К новым берегам", "image": "image_trophyroad_boats_craft", "icon": "Icon_Boat",
			"desc": "Кей решил проникнуть в Лабораторию через остров, куда раньше свозили отходы.",
			"quest_ids": ["sp_3_5", "sp_4_1"],
			"showcase": [{"item_id": "floppy_disk", "count": 1}, {"item_id": "katana", "count": 1}],
			"premium_bonus": {"item_id": "coupon_red", "count": 15},
		},
		{
			"id": "ch_island_region", "title": "Острова", "image": "image_trophyroad_island_region", "icon": "Icon_Spore",
			"desc": "Споры, которые размножаются на Полигоне отходов, уже заразили и соседние острова.",
			"quest_ids": ["sp_4_2", "sp_4_3"],
			"showcase": [{"item_id": "engine_parts", "count": 5}, {"item_id": "bolts", "count": 15}],
			"premium_bonus": {"item_id": "cbrn_helmet", "count": 1},
		},
		{
			"id": "ch_craft_atv", "title": "Тяжелая техника", "image": "image_trophyroad_atv", "icon": "Icon_CollectionATV",
			"desc": "В Лаборатории мы сможем выяснить, откуда взялось споровое заражение.",
			"quest_ids": ["sp_4_4", "sp_4_5"],
			"showcase": [{"item_id": "m16", "count": 1}, {"item_id": "steel_bar", "count": 5}],
			"premium_bonus": {"item_id": "atv_transmission", "count": 1},
		},
		{
			"id": "ch_swamp_region", "title": "Операция «Мертвая вода»", "image": "image_trophyroad_swamp_region", "icon": "Icon_CollectionATV",
			"desc": "Болота хранят запасы ресурсов для антирадиационного снаряжения.",
			"quest_ids": ["sp_5_1", "sp_5_2", "sp_5_3", "sp_5_4"],
			"showcase": [{"item_id": "cbrn_jacket", "count": 1}, {"item_id": "ak47", "count": 1}],
			"premium_bonus": {"item_id": "tactical_backpack", "count": 1},
		},
	],
	"settlement": [
		{
			"id": "tutor_ch_5", "title": "Экспедиции", "image": "image_trophyroad_mercs", "icon": "Icon_Minivan",
			"desc": "Наёмники, Поселение и вылазки на мощном минивэне. Что может быть лучше?",
			"quest_ids": ["sp_5_5"],
			"showcase": [{"item_id": "ak47", "count": 1}, {"item_id": "medkit", "count": 10}],
			"premium_bonus": {"item_id": "swat_jacket", "count": 1},
		},
		{
			"id": "tutor_ch_6", "title": "Новый дом", "image": "image_trophyroad_minivan", "icon": "Icon_Base_Settlement",
			"desc": "Хочу, чтобы Поселение стало настоящим пристанищем в Пустоши. Нужно построить рабочие комнаты.",
			"quest_ids": [],
			"milestones": [
				{"title": "Склад Поселения", "tasks": ["Построить комнату в Поселении", "Установить стол учёта: Склад"], "items": [{"item_id": "pine_plank", "count": 20}, {"item_id": "nails", "count": 10}]},
				{"title": "Столярная мастерская", "tasks": ["Построить пилораму", "Изготовить сосновую балку"], "items": [{"item_id": "iron_bar", "count": 10}, {"item_id": "oak_plank", "count": 10}]},
			],
			"showcase": [{"item_id": "pine_plank", "count": 20}, {"item_id": "oak_plank", "count": 10}],
			"premium_bonus": {"item_id": "steel_bar", "count": 10},
		},
		{
			"id": "tutor_ch_7", "title": "Инженерные сети", "image": "image_trophyroad_communications", "icon": "Icon_WaterPipe",
			"desc": "Самое время подключить все станки к воде и электричеству. Не на дровах же им работать...",
			"quest_ids": [],
			"milestones": [
				{"title": "Линии электропередач", "tasks": ["Построить малый энергоблок", "Проложить алюминиевый кабель"], "items": [{"item_id": "wire", "count": 15}, {"item_id": "transistor", "count": 10}]},
				{"title": "Водоснабжение базы", "tasks": ["Подключить насосную станцию", "Запустить промышленную дробилку"], "items": [{"item_id": "medkit", "count": 10}, {"item_id": "ak47", "count": 1}]},
			],
			"showcase": [{"item_id": "wire", "count": 15}, {"item_id": "transistor", "count": 10}],
			"premium_bonus": {"item_id": "medkit", "count": 20},
		},
		{
			"id": "tutor_ch_8", "title": "Поддержка с воздуха", "image": "image_trophyroad_drone_dock", "icon": "Icon_Drone",
			"desc": "Транспортный хаб — кладезь полезного! Но без дрона там мне делать нечего.",
			"quest_ids": [],
			"milestones": [
				{"title": "Сектор А1 Лаборатории", "tasks": ["Спуститься в Лабораторию «Генезис»", "Зачистить Сектор А1"], "items": [{"item_id": "cbrn_helmet", "count": 1}, {"item_id": "medkit", "count": 15}]},
				{"title": "Станция управления дроном", "tasks": ["Собрать док-станцию дрона", "Открыть ворота Транспортного хаба"], "items": [{"item_id": "m16", "count": 1}, {"item_id": "tactical_backpack", "count": 1}]},
			],
			"showcase": [{"item_id": "cbrn_helmet", "count": 1}, {"item_id": "tactical_backpack", "count": 1}],
			"premium_bonus": {"item_id": "ak47", "count": 1},
		},
	],
}

var _sp_root: Control = null
var _sp_tabs_row: HBoxContainer = null
var _sp_hscroll: ScrollContainer = null
var _sp_chapters_row: HBoxContainer = null
var _sp_claim_all_btn: Button = null
var _sp_claim_all_lbl: Label = null
var _sp_premium_btn: Button = null
var _sp_premium_lbl: Label = null
var _sp_jump_btn: Button = null
var _sp_section: String = "main"
var _sp_expanded_ch: String = ""
var _sp_premium_unlocked: bool = false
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
	_sp_section = "main"
	_sp_expanded_ch = _find_active_chapter_id("main")
	if _path_sys != null:
		_sp_selected_act = _path_sys.current_act
	_refresh_survivors_path()
	_open_panel("survivors_path", _sp_root)
	call_deferred("_scroll_to_chapter", _sp_expanded_ch)


func select_trophy_road_section(sec: String) -> void:
	_sp_section = "settlement" if sec == "settlement" else "main"
	if _sp_hscroll != null:
		_sp_hscroll.scroll_horizontal = 0
	var cand := _find_active_chapter_id(_sp_section)
	# Only auto-expand if the chapter is actually active/unlocked (keep locked Settlement chapters neatly collapsed!)
	var list: Array = TROPHY_ROAD_CHAPTERS.get(_sp_section, []) as Array
	_sp_expanded_ch = ""
	for ci in range(list.size()):
		var ch := list[ci] as Dictionary
		if str(ch["id"]) == cand:
			var cst := _get_chapter_status(ch, _sp_section, ci)
			if not bool(cst["locked"]):
				_sp_expanded_ch = cand
			break
	_refresh_survivors_path()
	if not _sp_expanded_ch.is_empty():
		call_deferred("_scroll_to_chapter", _sp_expanded_ch)


func get_trophy_road_chapter_count(sec: String = "main") -> int:
	return (TROPHY_ROAD_CHAPTERS.get(sec, []) as Array).size()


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
# (A) 1-TO-1 REAL APK NewTrophyRoadDialog (UXML + TrophyRoad.uss, 13 CHAPTERS)
# ==============================================================================
func _build_survivors_path_dialog() -> void:
	_sp_root = Control.new()
	_sp_root.name = "SurvivorsPathDialog"
	_sp_root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_sp_root.visible = false
	add_child(_sp_root)

	# 1. Exact TrophyRoad.uss .tr-dialog olive-slate textured background + 78px dark bottom action band
	var bg_base := ColorRect.new()
	bg_base.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	bg_base.color = Color(0.149, 0.169, 0.157, 1.0)
	_sp_root.add_child(bg_base)

	var bg_grad := LootDialogView.make_ldoe_dialog_backdrop()
	bg_grad.modulate = Color(1.0, 1.0, 1.0, 0.55)
	_sp_root.add_child(bg_grad)

	var bot_band := ColorRect.new()
	bot_band.name = "DialogBgBot"
	bot_band.anchor_left = 0.0; bot_band.anchor_right = 0.928
	bot_band.anchor_top = 1.0; bot_band.anchor_bottom = 1.0
	bot_band.offset_top = -76.0; bot_band.offset_bottom = 0.0
	bot_band.color = Color(0.137, 0.157, 0.157, 0.56)
	_sp_root.add_child(bot_band)

	# 2. Top-left Section Tabs (tr-tabs: "ПУТЬ ВЫЖИВШЕГО" + "ПОСЕЛЕНИЕ")
	_sp_tabs_row = HBoxContainer.new()
	_sp_tabs_row.name = "TrophyRoadTabs"
	_sp_tabs_row.anchor_left = 0.0; _sp_tabs_row.anchor_right = 0.928
	_sp_tabs_row.anchor_top = 0.0; _sp_tabs_row.anchor_bottom = 0.0
	_sp_tabs_row.offset_left = 24.0; _sp_tabs_row.offset_right = -20.0
	_sp_tabs_row.offset_top = 16.0; _sp_tabs_row.offset_bottom = 62.0
	_sp_tabs_row.add_theme_constant_override("separation", 6)
	_sp_root.add_child(_sp_tabs_row)

	# 3. Center Horizontal Chapter Roadmap Viewport (tr-dialog__content-band)
	_sp_hscroll = ScrollContainer.new()
	_sp_hscroll.name = "TrophyRoadContentViewport"
	_sp_hscroll.anchor_left = 0.0; _sp_hscroll.anchor_right = 0.928
	_sp_hscroll.anchor_top = 0.0; _sp_hscroll.anchor_bottom = 1.0
	_sp_hscroll.offset_left = 0.0; _sp_hscroll.offset_right = 0.0
	_sp_hscroll.offset_top = 74.0; _sp_hscroll.offset_bottom = -82.0
	_sp_hscroll.vertical_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	_sp_hscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_AUTO
	_sp_root.add_child(_sp_hscroll)

	var hpad := MarginContainer.new()
	hpad.size_flags_vertical = Control.SIZE_EXPAND_FILL
	hpad.add_theme_constant_override("margin_left", 24)
	hpad.add_theme_constant_override("margin_right", 28)
	hpad.add_theme_constant_override("margin_top", 4)
	hpad.add_theme_constant_override("margin_bottom", 6)
	_sp_hscroll.add_child(hpad)

	_sp_chapters_row = HBoxContainer.new()
	_sp_chapters_row.name = "ChaptersRow"
	_sp_chapters_row.size_flags_vertical = Control.SIZE_EXPAND_FILL
	_sp_chapters_row.add_theme_constant_override("separation", 18)
	hpad.add_child(_sp_chapters_row)

	# 4. Bottom Action Panel (tr-buttons-panel: "ЗАБРАТЬ ВСЁ" cyan + "ПРЕМИУМ" gold + jump-to-current)
	var btn_bar := HBoxContainer.new()
	btn_bar.name = "TrophyRoadButtonsPanel"
	btn_bar.anchor_left = 0.0; btn_bar.anchor_right = 0.928
	btn_bar.anchor_top = 1.0; btn_bar.anchor_bottom = 1.0
	btn_bar.offset_left = 24.0; btn_bar.offset_right = -24.0
	btn_bar.offset_top = -64.0; btn_bar.offset_bottom = -12.0
	btn_bar.add_theme_constant_override("separation", 14)
	_sp_root.add_child(btn_bar)

	# Left: gold-framed Jump to Current Chapter button (tr-dialog__current-chapter)
	_sp_jump_btn = Button.new()
	_sp_jump_btn.name = "JumpCurrentChapterBtn"
	_sp_jump_btn.text = "◀  К ТЕКУЩЕЙ ГЛАВЕ"
	_sp_jump_btn.custom_minimum_size = Vector2(210.0, 48.0)
	_sp_jump_btn.focus_mode = Control.FOCUS_NONE
	_sp_jump_btn.add_theme_font_size_override("font_size", 14)
	_sp_jump_btn.add_theme_color_override("font_color", Color(0.95, 0.86, 0.42))
	_sp_jump_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.34, 0.32, 0.27, 0.94), Color(0.85, 0.66, 0.0, 0.92), 2, 4))
	_sp_jump_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.42, 0.39, 0.32, 0.98), Color(0.98, 0.80, 0.14, 1.0), 2, 4))
	if UiSpriteHelper.font_bold() != null:
		_sp_jump_btn.add_theme_font_override("font", UiSpriteHelper.font_bold())
	_sp_jump_btn.pressed.connect(func() -> void:
		var aid := _find_active_chapter_id(_sp_section)
		_sp_expanded_ch = aid
		_refresh_survivors_path()
		call_deferred("_scroll_to_chapter", aid)
	)
	btn_bar.add_child(_sp_jump_btn)

	var spacer := Control.new()
	spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	spacer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	btn_bar.add_child(spacer)

	# Right: "ЗАБРАТЬ ВСЁ" (Button_Blue_New cyan when rewards available / Button_Grey_New disabled)
	_sp_claim_all_btn = Button.new()
	_sp_claim_all_btn.name = "ButtonClaimAll"
	_sp_claim_all_btn.custom_minimum_size = Vector2(236.0, 48.0)
	_sp_claim_all_btn.focus_mode = Control.FOCUS_NONE
	_sp_claim_all_btn.pressed.connect(_on_claim_all_pressed)
	btn_bar.add_child(_sp_claim_all_btn)
	_sp_claim_all_lbl = _make_label("ЗАБРАТЬ ВСЁ", 17, Color(0.20, 0.95, 0.86), true)
	_sp_claim_all_lbl.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	_sp_claim_all_lbl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	_sp_claim_all_lbl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	_sp_claim_all_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_sp_claim_all_btn.add_child(_sp_claim_all_lbl)

	# Rightmost: "ОТКРЫТЬ УЛЬТРА" (Button_Yellow_New gold + Icon_Premium_New crown)
	_sp_premium_btn = Button.new()
	_sp_premium_btn.name = "ButtonUnlockPremium"
	_sp_premium_btn.custom_minimum_size = Vector2(236.0, 48.0)
	_sp_premium_btn.focus_mode = Control.FOCUS_NONE
	_sp_premium_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.32, 0.26, 0.09, 0.96), Color(0.95, 0.78, 0.16, 0.98), 2, 4))
	_sp_premium_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.42, 0.34, 0.12, 0.98), Color(1.0, 0.86, 0.28, 1.0), 2, 4))
	_sp_premium_btn.pressed.connect(func() -> void:
		_sp_premium_unlocked = not _sp_premium_unlocked
		_refresh_survivors_path()
		EventBus.toast_requested.emit("Путь выжившего: Премиум-награды %s" % ("открыты!" if _sp_premium_unlocked else "скрыты"))
	)
	btn_bar.add_child(_sp_premium_btn)
	var phb := HBoxContainer.new()
	phb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	phb.alignment = BoxContainer.ALIGNMENT_CENTER
	phb.add_theme_constant_override("separation", 8)
	phb.mouse_filter = Control.MOUSE_FILTER_IGNORE
	_sp_premium_btn.add_child(phb)
	var pic := TextureRect.new()
	pic.custom_minimum_size = Vector2(26, 26)
	pic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	pic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	UiSpriteHelper.apply_sprite(pic, "Icon_Premium_New")
	pic.modulate = Color(0.953, 0.780, 0.165, 1.0)
	phb.add_child(pic)
	_sp_premium_lbl = _make_label("УЛЬТРА-НАГРАДЫ", 16, Color(0.953, 0.780, 0.165, 1.0), true)
	_sp_premium_lbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
	phb.add_child(_sp_premium_lbl)

	# 5. Uniform vertical Close strip matching all APK full-screen dialogs
	_sp_root.add_child(LootDialogView.make_close_strip(close_all))


func _find_active_chapter_id(sec: String) -> String:
	var list: Array = TROPHY_ROAD_CHAPTERS.get(sec, []) as Array
	if list.is_empty():
		return ""
	if _path_sys != null:
		var act_q := _path_sys.get_active_quest_id()
		for ch_v in list:
			var ch := ch_v as Dictionary
			var qids: Array = ch.get("quest_ids", []) as Array
			if not act_q.is_empty() and act_q in qids:
				return str(ch["id"])
			for qid_v in qids:
				var st := _path_sys.get_quest_state(str(qid_v))
				if st == PathSys.QuestState.COMPLETED or st == PathSys.QuestState.ACTIVE:
					return str(ch["id"])
	return str((list[0] as Dictionary)["id"])


func _get_chapter_status(ch: Dictionary, sec: String, idx: int) -> Dictionary:
	var qids: Array = ch.get("quest_ids", []) as Array
	var total := qids.size()
	var claimed := 0
	var claimable := 0
	var active := false
	if total > 0 and _path_sys != null:
		for qid_v in qids:
			var st := _path_sys.get_quest_state(str(qid_v))
			if st == PathSys.QuestState.CLAIMED:
				claimed += 1
			elif st == PathSys.QuestState.COMPLETED:
				claimable += 1
				active = true
			elif st == PathSys.QuestState.ACTIVE:
				active = true
		var completed := (claimed >= total)
		var locked := (not completed and not active and claimed == 0)
		return {"completed": completed, "locked": locked, "active": active, "claimed": claimed, "claimable": claimable, "total": total}
	# Settlement milestone preview chapters
	var ms: Array = ch.get("milestones", []) as Array
	return {"completed": false, "locked": (sec == "settlement" and idx > 0), "active": (idx == 0), "claimed": 0, "claimable": 0, "total": maxi(1, ms.size())}


func _count_claimable_in_section(sec: String) -> int:
	if _path_sys == null:
		return 0
	var n := 0
	for ch_v in (TROPHY_ROAD_CHAPTERS.get(sec, []) as Array):
		var qids: Array = (ch_v as Dictionary).get("quest_ids", []) as Array
		for qid_v in qids:
			if _path_sys.get_quest_state(str(qid_v)) == PathSys.QuestState.COMPLETED:
				n += 1
	return n


func _on_claim_all_pressed() -> void:
	if _path_sys == null:
		return
	var claimed_any := 0
	for qd in PathSys.QUEST_CATALOG:
		var qid := str(qd["id"])
		if _path_sys.get_quest_state(qid) == PathSys.QuestState.COMPLETED:
			if _path_sys.claim_reward(qid, _active_inv):
				reward_claimed.emit(qid)
				claimed_any += 1
	if claimed_any > 0:
		AudioHub.play_sfx("audio_sounds_ui_click", -4.0)
		_sp_expanded_ch = _find_active_chapter_id(_sp_section)
		_refresh_survivors_path()


func _scroll_to_chapter(ch_id: String) -> void:
	if _sp_hscroll == null or _sp_chapters_row == null:
		return
	for ch_node in _sp_chapters_row.get_children():
		if ch_node is Control and str(ch_node.get_meta("chapter_id", "")) == ch_id:
			_sp_hscroll.scroll_horizontal = maxi(0, int((ch_node as Control).position.x) - 16)
			return


func _refresh_survivors_path() -> void:
	if _path_sys == null or _sp_tabs_row == null or _sp_chapters_row == null:
		return

	# 1. Section Tabs (tr-tab: "ПУТЬ ВЫЖИВШЕГО" & "ПОСЕЛЕНИЕ" with cyan bottom line & gift dot)
	_clear_children(_sp_tabs_row)
	var tab_defs := [
		{"sec": "main", "title": AssetRegistry.tr_i2("trophy_road_main_name", "Путь выжившего").to_upper(), "icon": "Icon_Trophy_Road", "w": 248.0},
		{"sec": "settlement", "title": AssetRegistry.tr_i2("global_maps_view_new_base_name", "Поселение").to_upper(), "icon": "Icon_Home_New", "w": 196.0},
	]
	for td in tab_defs:
		var sec_id := str(td["sec"])
		var is_sel := (_sp_section == sec_id)
		var claim_cnt := _count_claimable_in_section(sec_id)
		var tab := Button.new()
		tab.custom_minimum_size = Vector2(float(td["w"]), 44.0)
		tab.focus_mode = Control.FOCUS_NONE
		var tbg := Color(0.0, 0.541, 0.537, 0.94) if is_sel else Color(0.239, 0.239, 0.239, 0.56)
		var tbd := Color(0.137, 0.843, 0.804, 0.96) if is_sel else Color(0.659, 0.663, 0.635, 0.35)
		tab.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(tbg, tbd, 1, 2))
		tab.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(tbg.lightened(0.08), tbd.lightened(0.10), 1, 2))
		tab.pressed.connect(func() -> void: select_trophy_road_section(sec_id))
		_sp_tabs_row.add_child(tab)

		var thb := HBoxContainer.new()
		thb.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		thb.alignment = BoxContainer.ALIGNMENT_CENTER
		thb.add_theme_constant_override("separation", 8)
		thb.mouse_filter = Control.MOUSE_FILTER_IGNORE
		tab.add_child(thb)

		var tic := TextureRect.new()
		tic.custom_minimum_size = Vector2(26, 26)
		tic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		tic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(tic, str(td["icon"]))
		tic.modulate = Color(0.961, 0.953, 0.922) if is_sel else Color(0.80, 0.792, 0.769)
		thb.add_child(tic)

		var tl := _make_label(str(td["title"]), 17, Color(0.961, 0.953, 0.922) if is_sel else Color(0.80, 0.792, 0.769), true)
		tl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		thb.add_child(tl)

		if is_sel:
			var bline := ColorRect.new()
			bline.anchor_left = 0.0; bline.anchor_right = 1.0
			bline.anchor_top = 1.0; bline.anchor_bottom = 1.0
			bline.offset_top = -3.0; bline.offset_bottom = 0.0
			bline.color = Color(0.0, 0.808, 0.800, 1.0)
			bline.mouse_filter = Control.MOUSE_FILTER_IGNORE
			tab.add_child(bline)

		if claim_cnt > 0:
			var gdot := PanelContainer.new()
			gdot.anchor_left = 1.0; gdot.anchor_right = 1.0
			gdot.anchor_top = 0.0; gdot.anchor_bottom = 0.0
			gdot.offset_left = -16.0; gdot.offset_right = 6.0
			gdot.offset_top = -8.0; gdot.offset_bottom = 14.0
			gdot.mouse_filter = Control.MOUSE_FILTER_IGNORE
			gdot.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.369, 0.761, 0.306, 1.0), Color(0.75, 0.98, 0.72, 0.9), 1, 11))
			tab.add_child(gdot)
			var gic := TextureRect.new()
			gic.custom_minimum_size = Vector2(12, 12)
			gic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
			gic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			gic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			UiSpriteHelper.apply_sprite(gic, "icon_gift")
			gdot.add_child(gic)

	# 2. Horizontal Chapter Cards (NewChapterContainer: Left Illustrated Info Panel + Expandable Right Quest Panel + Bottom Progress Line)
	_clear_children(_sp_chapters_row)
	var ch_list: Array = TROPHY_ROAD_CHAPTERS.get(_sp_section, []) as Array
	if _sp_expanded_ch.is_empty() and not ch_list.is_empty():
		_sp_expanded_ch = _find_active_chapter_id(_sp_section)

	for ci in range(ch_list.size()):
		var ch := ch_list[ci] as Dictionary
		var ch_id := str(ch["id"])
		var cst := _get_chapter_status(ch, _sp_section, ci)
		var is_exp := (ch_id == _sp_expanded_ch)
		var is_comp := bool(cst["completed"])
		var is_lock := bool(cst["locked"])

		var ch_col := VBoxContainer.new()
		ch_col.name = "Chapter_" + ch_id
		ch_col.set_meta("chapter_id", ch_id)
		ch_col.size_flags_vertical = Control.SIZE_EXPAND_FILL
		ch_col.add_theme_constant_override("separation", 10)
		_sp_chapters_row.add_child(ch_col)

		var body_hb := HBoxContainer.new()
		body_hb.size_flags_vertical = Control.SIZE_EXPAND_FILL
		body_hb.add_theme_constant_override("separation", 10)
		ch_col.add_child(body_hb)

		# --- LEFT ILLUSTRATED INFO CARD (334px wide, bg rgba(73,74,66) matching .tr-chapter__info-panel) ---
		var info_card := Panel.new()
		info_card.custom_minimum_size = Vector2(334.0, 502.0)
		info_card.size_flags_vertical = Control.SIZE_EXPAND_FILL
		info_card.clip_contents = true
		var card_bg := Color(0.286, 0.290, 0.259, 1.0)
		var card_bd := Color(0.361, 0.765, 0.298, 0.85) if is_comp else (Color(0.20, 0.84, 0.80, 0.75) if bool(cst["active"]) else Color(0.42, 0.44, 0.40, 0.65))
		info_card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(card_bg, card_bd, 2 if (is_comp or bool(cst["active"])) else 1, 2))
		body_hb.add_child(info_card)

		# Hero chapter illustration (top 57.6% = ~286px, real APK image_trophyroad_*)
		var hero := TextureRect.new()
		hero.anchor_left = 0.0; hero.anchor_right = 1.0
		hero.anchor_top = 0.0; hero.anchor_bottom = 0.58
		hero.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		hero.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_COVERED
		hero.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(hero, str(ch["image"]))
		if is_lock:
			hero.modulate = Color(0.68, 0.70, 0.68, 0.92)
		info_card.add_child(hero)

		# Smooth vertical fade at bottom of illustration into rgba(73,74,66)
		var img_fade := TextureRect.new()
		img_fade.anchor_left = 0.0; img_fade.anchor_right = 1.0
		img_fade.anchor_top = 0.44; img_fade.anchor_bottom = 0.59
		img_fade.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		img_fade.stretch_mode = TextureRect.STRETCH_SCALE
		img_fade.mouse_filter = Control.MOUSE_FILTER_IGNORE
		var fg := Gradient.new()
		fg.colors = PackedColorArray([Color(0.286, 0.290, 0.259, 0.0), Color(0.286, 0.290, 0.259, 1.0)])
		var fgt := GradientTexture2D.new()
		fgt.gradient = fg; fgt.width = 4; fgt.height = 32
		fgt.fill = GradientTexture2D.FILL_LINEAR
		fgt.fill_from = Vector2(0.5, 0.0); fgt.fill_to = Vector2(0.5, 1.0)
		img_fade.texture = fgt
		info_card.add_child(img_fade)

		if is_comp:
			var done_wash := ColorRect.new()
			done_wash.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			done_wash.color = Color(0.361, 0.765, 0.212, 0.16)
			done_wash.mouse_filter = Control.MOUSE_FILTER_IGNORE
			info_card.add_child(done_wash)

		# Top-left status corner badge (clean subtle dark badge + Icon_Check_New / Icon_Lock_New — zero hard gradient seam!)
		if is_comp or is_lock:
			var badge_bg := PanelContainer.new()
			badge_bg.position = Vector2(10.0, 10.0)
			badge_bg.size = Vector2(36.0, 36.0)
			badge_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
			badge_bg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.11, 0.10, 0.82), Color(0.36, 0.76, 0.30, 0.80) if is_comp else Color(0.75, 0.78, 0.74, 0.42), 1, 4))
			info_card.add_child(badge_bg)

			var sic := TextureRect.new()
			sic.custom_minimum_size = Vector2(20.0, 20.0)
			sic.size_flags_horizontal = Control.SIZE_SHRINK_CENTER
			sic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
			sic.mouse_filter = Control.MOUSE_FILTER_IGNORE
			if is_comp:
				UiSpriteHelper.apply_sprite(sic, "Icon_Check_New")
				sic.modulate = Color(0.361, 0.765, 0.298, 1.0)
			else:
				UiSpriteHelper.apply_sprite(sic, "Icon_Lock_New")
				sic.modulate = Color(0.906, 0.894, 0.851, 1.0)
			badge_bg.add_child(sic)

		# Top-right chapter number pill ("ГЛАВА 1")
		var num_pill := PanelContainer.new()
		num_pill.anchor_left = 1.0; num_pill.anchor_right = 1.0
		num_pill.anchor_top = 0.0; num_pill.anchor_bottom = 0.0
		num_pill.offset_left = -92.0; num_pill.offset_right = -10.0
		num_pill.offset_top = 10.0; num_pill.offset_bottom = 34.0
		num_pill.mouse_filter = Control.MOUSE_FILTER_IGNORE
		num_pill.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.11, 0.10, 0.78), Color(0.75, 0.78, 0.74, 0.35), 1, 3))
		info_card.add_child(num_pill)
		var nl := _make_label("ГЛАВА %d" % (ci + 1), 12, Color(0.90, 0.92, 0.88), true)
		nl.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		nl.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
		num_pill.add_child(nl)

		# Lower card content: Title + Rough Divider Line + Description OR Showcase Rewards + Toggle Footer
		var lower := VBoxContainer.new()
		lower.anchor_left = 0.0; lower.anchor_right = 1.0
		lower.anchor_top = 0.56; lower.anchor_bottom = 1.0
		lower.offset_left = 14.0; lower.offset_right = -14.0
		lower.offset_top = 4.0; lower.offset_bottom = -8.0
		lower.add_theme_constant_override("separation", 6)
		info_card.add_child(lower)

		var title_lbl := _make_label(str(ch["title"]), 22, Color(0.93, 0.95, 0.92), true)
		title_lbl.clip_text = true
		lower.add_child(title_lbl)

		var line_tex := TextureRect.new()
		line_tex.custom_minimum_size = Vector2(0.0, 3.0)
		line_tex.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
		line_tex.stretch_mode = TextureRect.STRETCH_SCALE
		line_tex.modulate = Color(0.773, 0.796, 0.800, 0.80)
		line_tex.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if not UiSpriteHelper.apply_sprite(line_tex, "TextureRoughWhiteLineLong"):
			var fb_l := ColorRect.new()
			fb_l.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
			fb_l.color = Color(0.773, 0.796, 0.800, 0.55)
			line_tex.add_child(fb_l)
		lower.add_child(line_tex)

		if is_lock and not is_exp:
			# Exact TrophyRoad.uss .tr-chapter--locked.tr-chapter--collapsed: show Chapter Showcase Rewards!
			var rh := _make_label("Награды главы:", 13, Color(0.773, 0.796, 0.800, 0.75), false)
			lower.add_child(rh)
			var srow := HBoxContainer.new()
			srow.size_flags_vertical = Control.SIZE_EXPAND_FILL
			srow.add_theme_constant_override("separation", 8)
			lower.add_child(srow)
			for sh_it in (ch.get("showcase", []) as Array):
				var sid := str((sh_it as Dictionary).get("item_id", ""))
				var scnt := int((sh_it as Dictionary).get("count", 1))
				var scell := _make_trophy_cell(sid, scnt, false, false, false, false, Callable())
				scell.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				srow.add_child(scell)
			if ch.has("premium_bonus"):
				var pb := ch["premium_bonus"] as Dictionary
				var pcell := _make_trophy_cell(str(pb["item_id"]), int(pb["count"]), true, not _sp_premium_unlocked, false, false, Callable())
				pcell.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				srow.add_child(pcell)
		else:
			var desc_lbl := _make_label(str(ch["desc"]), 14, Color(0.84, 0.87, 0.85, 0.86), false)
			desc_lbl.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
			desc_lbl.size_flags_vertical = Control.SIZE_EXPAND_FILL
			lower.add_child(desc_lbl)

		# Bottom toggle strip (tr-chapter__quest-list-button: "Скрыть" / "Задания" + Icon_Hide)
		var tog_btn := Button.new()
		tog_btn.custom_minimum_size = Vector2(0.0, 28.0)
		tog_btn.focus_mode = Control.FOCUS_NONE
		tog_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.14, 0.16, 0.15, 0.68), Color(0.65, 0.68, 0.64, 0.35), 1, 2))
		tog_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.18, 0.24, 0.23, 0.84), Color(0.28, 0.78, 0.74, 0.68), 1, 2))
		var target_ch_id := ch_id
		tog_btn.pressed.connect(func() -> void:
			_sp_expanded_ch = "" if (_sp_expanded_ch == target_ch_id) else target_ch_id
			_refresh_survivors_path()
		)
		lower.add_child(tog_btn)
		var th := HBoxContainer.new()
		th.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		th.offset_left = 10.0; th.offset_right = -10.0
		th.alignment = BoxContainer.ALIGNMENT_END
		th.add_theme_constant_override("separation", 6)
		th.mouse_filter = Control.MOUSE_FILTER_IGNORE
		tog_btn.add_child(th)
		var prog_mini := _make_label("%d/%d" % [int(cst["claimed"]), int(cst["total"])], 12, Color(0.46, 0.90, 0.72) if is_comp else Color(0.80, 0.84, 0.82), true)
		prog_mini.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		prog_mini.mouse_filter = Control.MOUSE_FILTER_IGNORE
		th.add_child(prog_mini)
		var tlbl := _make_label("Скрыть" if is_exp else "Задания", 13, Color(0.906, 0.894, 0.851, 0.90), false)
		tlbl.mouse_filter = Control.MOUSE_FILTER_IGNORE
		th.add_child(tlbl)
		var hic := TextureRect.new()
		hic.custom_minimum_size = Vector2(16, 16)
		hic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
		hic.flip_h = not is_exp
		hic.modulate = Color(0.906, 0.894, 0.851, 0.80)
		hic.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(hic, "Icon_Hide")
		th.add_child(hic)

		# --- RIGHT EXPANDED QUEST PANEL (468px wide matching .tr-chapter__quest-panel) ---
		if is_exp:
			var qpanel := VBoxContainer.new()
			qpanel.custom_minimum_size = Vector2(468.0, 502.0)
			qpanel.size_flags_vertical = Control.SIZE_EXPAND_FILL
			qpanel.add_theme_constant_override("separation", 6)
			body_hb.add_child(qpanel)

			if is_lock:
				var lock_bar := PanelContainer.new()
				lock_bar.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.24, 0.14, 0.14, 0.85), Color(1.0, 0.40, 0.40, 0.72), 1, 2))
				qpanel.add_child(lock_bar)
				var lhb := HBoxContainer.new()
				lhb.alignment = BoxContainer.ALIGNMENT_CENTER
				lhb.add_theme_constant_override("separation", 6)
				lock_bar.add_child(lhb)
				var lic := TextureRect.new()
				lic.custom_minimum_size = Vector2(18, 18)
				lic.size_flags_vertical = Control.SIZE_SHRINK_CENTER
				UiSpriteHelper.apply_sprite(lic, "Icon_Lock_New")
				lic.modulate = Color(1.0, 0.40, 0.40, 1.0)
				lhb.add_child(lic)
				lhb.add_child(_make_label("Завершите предыдущую главу, чтобы открыть задания", 13, Color(1.0, 0.52, 0.52), true))

			var qscroll := ScrollContainer.new()
			qscroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
			qscroll.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
			qpanel.add_child(qscroll)

			var qlist := VBoxContainer.new()
			qlist.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			qlist.add_theme_constant_override("separation", 6)
			qscroll.add_child(qlist)

			var qids: Array = ch.get("quest_ids", []) as Array
			if not qids.is_empty():
				for qid_v in qids:
					var qid := str(qid_v)
					var qp := _path_sys.get_quest_progress(qid)
					if not qp.is_empty():
						qlist.add_child(_build_trophy_quest_card(qp, ch.get("premium_bonus", {})))
			else:
				for ms_v in (ch.get("milestones", []) as Array):
					qlist.add_child(_build_settlement_milestone_card(ms_v as Dictionary, is_lock))

		# --- BOTTOM CONTINUOUS CHAPTER PROGRESS TRACK (tr-chapter__progress-bar: 10px green/slate segmented bar) ---
		var pbar_w := (334.0 + 10.0 + 468.0) if is_exp else 334.0
		var pbar := HBoxContainer.new()
		pbar.custom_minimum_size = Vector2(pbar_w, 10.0)
		pbar.add_theme_constant_override("separation", 3)
		ch_col.add_child(pbar)
		var seg_cnt := maxi(1, int(cst["total"]))
		for si in range(seg_cnt):
			var seg := ColorRect.new()
			seg.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			seg.custom_minimum_size = Vector2(0.0, 10.0)
			if si < int(cst["claimed"]):
				seg.color = Color(0.416, 0.627, 0.337, 1.0) # Exact rgba(106,160,86)
			elif si == int(cst["claimed"]) and bool(cst["active"]):
				seg.color = Color(0.20, 0.78, 0.74, 0.92)
			else:
				seg.color = Color(0.137, 0.157, 0.157, 0.72)
			pbar.add_child(seg)

	# 3. Bottom Action Buttons state ("ЗАБРАТЬ ВСЁ" & "УЛЬТРА")
	var total_claimable := _count_claimable_in_section("main") + _count_claimable_in_section("settlement")
	if _sp_claim_all_btn != null:
		_sp_claim_all_btn.disabled = (total_claimable <= 0)
		if total_claimable > 0:
			_sp_claim_all_lbl.text = "ЗАБРАТЬ ВСЁ (%d)" % total_claimable
			_sp_claim_all_lbl.add_theme_color_override("font_color", Color(0.20, 0.949, 0.863, 1.0))
			_sp_claim_all_btn.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(Color(0.06, 0.34, 0.34, 0.96), Color(0.20, 0.949, 0.863, 0.98), 2, 4))
			_sp_claim_all_btn.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(Color(0.08, 0.44, 0.44, 0.98), Color(0.35, 1.0, 0.94, 1.0), 2, 4))
		else:
			_sp_claim_all_lbl.text = "ЗАБРАТЬ ВСЁ"
			_sp_claim_all_lbl.add_theme_color_override("font_color", Color(0.773, 0.796, 0.800, 0.55))
			_sp_claim_all_btn.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(Color(0.18, 0.20, 0.20, 0.72), Color(0.42, 0.44, 0.44, 0.50), 1, 4))
	if _sp_premium_lbl != null:
		_sp_premium_lbl.text = "УЛЬТРА АКТИВНА" if _sp_premium_unlocked else "УЛЬТРА-НАГРАДЫ"


func _build_trophy_quest_card(q: Dictionary, prem_bonus: Variant) -> PanelContainer:
	var qid := str(q["id"])
	var st := int(q["state"])
	var is_done := (st == PathSys.QuestState.COMPLETED or st == PathSys.QuestState.CLAIMED)
	var is_claimed := (st == PathSys.QuestState.CLAIMED)
	var is_active := (st == PathSys.QuestState.ACTIVE)
	var is_locked := (st == PathSys.QuestState.LOCKED)

	var card := PanelContainer.new()
	var cbg := Color(0.361, 0.765, 0.212, 0.12) if is_done else (Color(0.137, 0.157, 0.157, 0.62) if is_active else Color(0.137, 0.157, 0.157, 0.34))
	var cbd := Color(0.20, 0.949, 0.863, 0.88) if st == PathSys.QuestState.COMPLETED else (Color(0.22, 0.68, 0.66, 0.72) if is_active else Color(0.34, 0.38, 0.36, 0.48))
	card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(cbg, cbd, 2 if (is_active or st == PathSys.QuestState.COMPLETED) else 1, 2))

	var cv := VBoxContainer.new()
	cv.add_theme_constant_override("separation", 0)
	card.add_child(cv)

	# Top Quest Row (tr-quest__row: Title on left + TrophyRoadCell rewards on right)
	var rpad := MarginContainer.new()
	rpad.add_theme_constant_override("margin_left", 12); rpad.add_theme_constant_override("margin_right", 10)
	rpad.add_theme_constant_override("margin_top", 8); rpad.add_theme_constant_override("margin_bottom", 8)
	cv.add_child(rpad)

	var row := HBoxContainer.new()
	row.add_theme_constant_override("separation", 8)
	rpad.add_child(row)

	var hdr := VBoxContainer.new()
	hdr.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	hdr.alignment = BoxContainer.ALIGNMENT_CENTER
	hdr.add_theme_constant_override("separation", 3)
	row.add_child(hdr)

	var tcol := Color(0.56, 0.60, 0.58) if is_locked else Color(0.95, 0.96, 0.94)
	var title_l := _make_label(str(q["title"]), 15, tcol, true)
	title_l.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	hdr.add_child(title_l)

	var st_txt := "Заблокировано"
	var st_col := Color(0.54, 0.58, 0.56)
	if st == PathSys.QuestState.COMPLETED:
		st_txt = "Готово — заберите награду!"
		st_col = Color(0.20, 0.95, 0.86)
	elif is_claimed:
		st_txt = "Миссия завершена"
		st_col = Color(0.369, 0.761, 0.306)
	elif is_active:
		st_txt = "В процессе (%d/%d)" % [int(q["current"]), int(q["required"])]
		st_col = Color(0.953, 0.780, 0.165)
	hdr.add_child(_make_label(st_txt, 12, st_col, false))

	# Rewards Panel (horizontal row of 52x52 TrophyRoadCell squares!)
	var rrow := HBoxContainer.new()
	rrow.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	rrow.add_theme_constant_override("separation", 5)
	row.add_child(rrow)

	var claim_cb := func() -> void:
		if _path_sys.claim_reward(qid, _active_inv):
			reward_claimed.emit(qid)
			_sp_selected_act = _path_sys.current_act
			_sp_expanded_ch = _find_active_chapter_id(_sp_section)
			_refresh_survivors_path()

	var rew := q.get("reward", {}) as Dictionary
	var items: Array = rew.get("items", []) as Array
	for i_idx in range(mini(2, items.size())):
		var it := items[i_idx] as Dictionary
		rrow.add_child(_make_trophy_cell(
			str(it["item_id"]), int(it["count"]),
			false, is_locked, is_claimed, (st == PathSys.QuestState.COMPLETED),
			claim_cb if st == PathSys.QuestState.COMPLETED else Callable()
		))
	if prem_bonus is Dictionary and not (prem_bonus as Dictionary).is_empty():
		var pb := prem_bonus as Dictionary
		rrow.add_child(_make_trophy_cell(
			str(pb["item_id"]), int(pb["count"]),
			true, (not _sp_premium_unlocked) or is_locked, is_claimed and _sp_premium_unlocked,
			(st == PathSys.QuestState.COMPLETED and _sp_premium_unlocked),
			claim_cb if (st == PathSys.QuestState.COMPLETED and _sp_premium_unlocked) else Callable()
		))

	# Task Panel (tr-quest__task-panel: shown for active & completed quests with individual task counters!)
	var tlist: Array = q.get("tasks", []) as Array
	if (is_active or st == PathSys.QuestState.COMPLETED) and not tlist.is_empty():
		var tbg := PanelContainer.new()
		tbg.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.09, 0.11, 0.11, 0.72), Color(0.24, 0.28, 0.28, 0.50), 1, 0))
		cv.add_child(tbg)
		var tpad := MarginContainer.new()
		tpad.add_theme_constant_override("margin_left", 14); tpad.add_theme_constant_override("margin_right", 14)
		tpad.add_theme_constant_override("margin_top", 5); tpad.add_theme_constant_override("margin_bottom", 6)
		tbg.add_child(tpad)
		var tvb := VBoxContainer.new()
		tvb.add_theme_constant_override("separation", 4)
		tpad.add_child(tvb)
		for ti in range(tlist.size()):
			var td := tlist[ti] as Dictionary
			var req := maxi(1, int(td.get("required", 1)))
			var cur := mini(req, int(td.get("current", 0)))
			var tdone := bool(td.get("done", false)) or (cur >= req) or is_done
			var thb := HBoxContainer.new()
			thb.add_theme_constant_override("separation", 8)
			tvb.add_child(thb)
			var tname := _make_label("• " + str(td.get("label", q["description"])), 13, Color(0.45, 0.86, 0.44) if tdone else Color(0.86, 0.90, 0.88), false)
			tname.size_flags_horizontal = Control.SIZE_EXPAND_FILL
			thb.add_child(tname)
			var cnt_txt := "✓" if tdone else ("%d/%d" % [cur, req])
			thb.add_child(_make_label(cnt_txt, 13, Color(0.369, 0.761, 0.306) if tdone else Color(0.95, 0.86, 0.40), true))

	return card


func _build_settlement_milestone_card(ms: Dictionary, locked: bool) -> PanelContainer:
	var card := PanelContainer.new()
	card.add_theme_stylebox_override("panel", UiSpriteHelper.make_panel_style(Color(0.137, 0.157, 0.157, 0.38 if locked else 0.56), Color(0.34, 0.38, 0.36, 0.50), 1, 2))
	var pad := MarginContainer.new()
	pad.add_theme_constant_override("margin_left", 12); pad.add_theme_constant_override("margin_right", 10)
	pad.add_theme_constant_override("margin_top", 8); pad.add_theme_constant_override("margin_bottom", 8)
	card.add_child(pad)
	var hb := HBoxContainer.new()
	hb.add_theme_constant_override("separation", 8)
	pad.add_child(hb)
	var vb := VBoxContainer.new()
	vb.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	vb.add_theme_constant_override("separation", 3)
	hb.add_child(vb)
	vb.add_child(_make_label(str(ms.get("title", "")), 15, Color(0.68, 0.72, 0.70) if locked else Color(0.94, 0.96, 0.94), true))
	for ts in (ms.get("tasks", []) as Array):
		vb.add_child(_make_label("• " + str(ts), 12, Color(0.66, 0.70, 0.68), false))
	var rr := HBoxContainer.new()
	rr.size_flags_vertical = Control.SIZE_SHRINK_CENTER
	rr.add_theme_constant_override("separation", 5)
	hb.add_child(rr)
	for it_v in (ms.get("items", []) as Array):
		var it := it_v as Dictionary
		rr.add_child(_make_trophy_cell(str(it["item_id"]), int(it["count"]), false, locked, false, false, Callable()))
	return card


func _make_trophy_cell(item_id: String, count: int, is_premium: bool, is_locked: bool, is_claimed: bool, is_claimable: bool, on_claim: Callable) -> Control:
	var cell := Button.new()
	cell.custom_minimum_size = Vector2(54.0, 54.0)
	cell.focus_mode = Control.FOCUS_NONE
	cell.disabled = not (is_claimable and on_claim.is_valid())
	var bg := Color(0.24, 0.21, 0.12, 0.92) if is_premium else Color(0.14, 0.17, 0.16, 0.94)
	var bd := Color(0.953, 0.780, 0.165, 0.96) if is_premium else (Color(0.20, 0.949, 0.863, 1.0) if is_claimable else Color(0.36, 0.42, 0.40, 0.72))
	var bw := 2 if (is_claimable or is_premium) else 1
	cell.add_theme_stylebox_override("normal", UiSpriteHelper.make_panel_style(bg, bd, bw, 3))
	cell.add_theme_stylebox_override("disabled", UiSpriteHelper.make_panel_style(bg, bd, bw, 3))
	cell.add_theme_stylebox_override("hover", UiSpriteHelper.make_panel_style(bg.lightened(0.12), bd.lightened(0.10), bw, 3))
	if is_claimable and on_claim.is_valid():
		cell.pressed.connect(on_claim)

	var ic := TextureRect.new()
	ic.anchor_left = 0.0; ic.anchor_right = 1.0
	ic.anchor_top = 0.0; ic.anchor_bottom = 1.0
	ic.offset_left = 5.0; ic.offset_right = -5.0
	ic.offset_top = 5.0; ic.offset_bottom = -5.0
	ic.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	ic.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	ic.mouse_filter = Control.MOUSE_FILTER_IGNORE
	var idef := ConfigDB.get_item(item_id)
	var sp_nm := str(idef.get("icon_sprite", idef.get("icon", item_id)))
	if not UiSpriteHelper.apply_sprite(ic, sp_nm):
		UiSpriteHelper.apply_item_icon(ic, item_id)
	if is_claimed:
		ic.modulate = Color(1.0, 1.0, 1.0, 0.50)
	elif is_locked and not is_premium:
		ic.modulate = Color(0.75, 0.78, 0.76, 0.70)
	cell.add_child(ic)

	if count > 1:
		var cnt_l := _make_label(str(count), 13, Color(0.906, 0.894, 0.851, 1.0), true)
		cnt_l.anchor_left = 0.0; cnt_l.anchor_right = 1.0
		cnt_l.anchor_top = 1.0; cnt_l.anchor_bottom = 1.0
		cnt_l.offset_right = -4.0; cnt_l.offset_top = -18.0; cnt_l.offset_bottom = -1.0
		cnt_l.horizontal_alignment = HORIZONTAL_ALIGNMENT_RIGHT
		cnt_l.mouse_filter = Control.MOUSE_FILTER_IGNORE
		cell.add_child(cnt_l)

	if is_claimed:
		var chk := TextureRect.new()
		chk.position = Vector2(3.0, 3.0)
		chk.size = Vector2(14.0, 14.0)
		chk.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(chk, "Icon_Check_New")
		chk.modulate = Color(0.369, 0.761, 0.306, 1.0)
		cell.add_child(chk)
	elif is_premium and is_locked:
		var lck := TextureRect.new()
		lck.position = Vector2(3.0, 3.0)
		lck.size = Vector2(14.0, 14.0)
		lck.mouse_filter = Control.MOUSE_FILTER_IGNORE
		UiSpriteHelper.apply_sprite(lck, "Icon_Lock_New")
		lck.modulate = Color(0.953, 0.780, 0.165, 1.0)
		cell.add_child(lck)

	return cell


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
