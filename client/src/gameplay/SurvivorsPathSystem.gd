class_name SurvivorsPathSystem
extends RefCounted
## Authentic 5-Act Survivor's Path (Путь выжившего) sequential quest progression.
## Mirrors APK Assets.Core.Models.QuestsNew:
##   QuestModel::TryCompleteTask (RVA 0x5C52880), QuestModel::FinishQuest (RVA 0x5C51EF8),
##   TaskModel::IncrementTaskCounter (RVA 0x5C5E7A0), TaskModel::Complete (RVA 0x5C5EC14),
##   RewardGameEventHandlerDescription::Execute (RVA 0x5C79D80).

signal quest_progress_changed(quest_id: String, current: int, target: int)
signal quest_completed(quest_id: String)
signal quest_reward_claimed(quest_id: String, reward: Dictionary)
signal act_unlocked(act_idx: int)
signal state_changed()

enum QuestState { LOCKED, ACTIVE, COMPLETED, CLAIMED }

const ACTS := [
	{"act": 1, "title": "Акт 1: Новое начало", "subtitle": "Ресурсы, базовый крафт, укрытие и радиосвязь"},
	{"act": 2, "title": "Акт 2: Бункер «Альфа» и Чоппер", "subtitle": "Зачистка бункера, ящики талонов и сборка мотоцикла"},
	{"act": 3, "title": "Акт 3: Опасные окрестности", "subtitle": "Мотель, Полицейский участок и Слепой охотник"},
	{"act": 4, "title": "Акт 4: Ферма и Вышки", "subtitle": "Амбар на Ферме, генератор, моды и переработка"},
	{"act": 5, "title": "Акт 5: Порт и Бункер «Браво»", "subtitle": "Портовые доставки, Канализация, транспорт и Браво"},
]

const QUEST_CATALOG: Array[Dictionary] = [
	# Act 1: Новое начало
	{
		"id": "sp_1_1",
		"act": 1,
		"order": 1,
		"title": "Добыча дерева",
		"description": "Срубите деревья и соберите 10 сосновых брёвен.",
		"tasks": [
			{"event": "harvest", "targets": ["wood_log"], "required": 10, "label": "Сосновое бревно"},
		],
		"reward": {
			"items": [{"item_id": "berries", "count": 10}, {"item_id": "water_bottle", "count": 2}],
			"xp": 120,
			"bp": 1,
		},
	},
	{
		"id": "sp_1_2",
		"act": 1,
		"order": 2,
		"title": "Добыча камня",
		"description": "Добудьте 10 кусков известняка на базе или на Известняковом хребте.",
		"tasks": [
			{"event": "harvest", "targets": ["stone"], "required": 10, "label": "Известняк"},
		],
		"reward": {
			"items": [{"item_id": "rope", "count": 5}, {"item_id": "cloth", "count": 5}],
			"xp": 140,
			"bp": 1,
		},
	},
	{
		"id": "sp_1_3",
		"act": 1,
		"order": 3,
		"title": "Первые инструменты",
		"description": "Создайте Топор и Простой рюкзак для первых вылазок.",
		"tasks": [
			{"event": "craft", "targets": ["hatchet"], "required": 1, "label": "Топор"},
			{"event": "craft", "targets": ["basic_backpack"], "required": 1, "label": "Простой рюкзак"},
		],
		"reward": {
			"items": [{"item_id": "spear", "count": 1}, {"item_id": "bandage", "count": 5}],
			"xp": 180,
			"bp": 2,
		},
	},
	{
		"id": "sp_1_4",
		"act": 1,
		"order": 4,
		"title": "Укрытие выжившего",
		"description": "Постройте 4 клетки пола или стен на домашней базе.",
		"tasks": [
			{"event": "build", "targets": ["floor", "wall", "door", "window", "tile", "any"], "required": 4, "label": "Клетки базы"},
		],
		"reward": {
			"items": [{"item_id": "pine_plank", "count": 10}, {"item_id": "nails", "count": 5}],
			"xp": 200,
			"bp": 2,
		},
	},
	{
		"id": "sp_1_5",
		"act": 1,
		"order": 5,
		"title": "Голос в эфире",
		"description": "Соберите CB-Радио и прослушайте ежедневный код Бункера «Альфа».",
		"tasks": [
			{"event": "craft", "targets": ["radio"], "required": 1, "label": "Создать Радио"},
			{"event": "radio_read_code", "targets": ["bunker_alfa", "any"], "required": 1, "label": "Узнать код Бункера"},
		],
		"reward": {
			"items": [{"item_id": "crowbar", "count": 1}, {"item_id": "canned_beans", "count": 4}, {"item_id": "coupon_green", "count": 5}],
			"xp": 260,
			"bp": 2,
		},
	},

	# Act 2: Бункер «Альфа» и Чоппер
	{
		"id": "sp_2_1",
		"act": 2,
		"order": 6,
		"title": "Вход в Бункер «Альфа»",
		"description": "Введите код дня на терминале поверхности и откройте лифт Бункера «Альфа».",
		"tasks": [
			{"event": "bunker_unlock", "targets": ["bunker_alfa", "any"], "required": 1, "label": "Открыть Бункер «Альфа»"},
		],
		"reward": {
			"items": [{"item_id": "glock", "count": 1}, {"item_id": "bandage", "count": 10}],
			"xp": 320,
			"bp": 2,
		},
	},
	{
		"id": "sp_2_2",
		"act": 2,
		"order": 7,
		"title": "Зелёный ящик снабжения",
		"description": "Обменяйте зелёные талоны в терминале фойе Бункера «Альфа».",
		"tasks": [
			{"event": "open_coupon_crate", "targets": ["green"], "required": 1, "label": "Зелёный ящик талонов"},
		],
		"reward": {
			"items": [{"item_id": "medkit", "count": 3}, {"item_id": "coupon_yellow", "count": 5}],
			"xp": 360,
			"bp": 2,
		},
	},
	{
		"id": "sp_2_3",
		"act": 2,
		"order": 8,
		"title": "Жёлтый и Красный схроны",
		"description": "Откройте Жёлтый и Красный ящики за талоны в фойе Бункера «Альфа».",
		"tasks": [
			{"event": "open_coupon_crate", "targets": ["yellow"], "required": 1, "label": "Жёлтый ящик талонов"},
			{"event": "open_coupon_crate", "targets": ["red"], "required": 1, "label": "Красный ящик талонов"},
		],
		"reward": {
			"items": [{"item_id": "chopper_fork", "count": 1}, {"item_id": "engine_parts", "count": 4}, {"item_id": "m16", "count": 1}],
			"xp": 480,
			"bp": 3,
		},
	},
	{
		"id": "sp_2_4",
		"act": 2,
		"order": 9,
		"title": "Сборка Чоппера",
		"description": "Завершите сборку Чоппера на домашней базе (вилка, колёса, бак, двигатель).",
		"tasks": [
			{"event": "assemble_vehicle", "targets": ["chopper"], "required": 1, "label": "Собрать Чоппер"},
		],
		"reward": {
			"items": [{"item_id": "gasoline", "count": 4}, {"item_id": "tactical_jacket", "count": 1}],
			"xp": 520,
			"bp": 3,
		},
	},
	{
		"id": "sp_2_5",
		"act": 2,
		"order": 10,
		"title": "Первая поездка",
		"description": "Заправьте Чоппер бензином и отправьтесь верхом на любую локацию.",
		"tasks": [
			{"event": "refuel_vehicle", "targets": ["chopper"], "required": 1, "label": "Заправить Чоппер"},
			{"event": "travel_ride", "targets": ["any"], "required": 1, "label": "Поездка на Чоппере"},
		],
		"reward": {
			"items": [{"item_id": "ak47", "count": 1}, {"item_id": "military_backpack", "count": 1}],
			"xp": 560,
			"bp": 3,
		},
	},

	# Act 3: Опасные окрестности
	{
		"id": "sp_3_1",
		"act": 3,
		"order": 11,
		"title": "Разведка в Мотеле",
		"description": "Посетите Мотель и осмотрите территорию.",
		"tasks": [
			{"event": "visit_location", "targets": ["motel"], "required": 1, "label": "Прибыть в Мотель"},
		],
		"reward": {
			"items": [{"item_id": "machete", "count": 1}, {"item_id": "carrot_stew", "count": 5}],
			"xp": 450,
			"bp": 2,
		},
	},
	{
		"id": "sp_3_2",
		"act": 3,
		"order": 12,
		"title": "Комната с гранатой",
		"description": "Зачистите Мотель и вскройте комнату с гранатой.",
		"tasks": [
			{"event": "clear_room", "targets": ["motel_grenade_room", "motel"], "required": 1, "label": "Комната с гранатой в Мотеле"},
		],
		"reward": {
			"items": [{"item_id": "grenade", "count": 3}, {"item_id": "shotgun", "count": 1}],
			"xp": 540,
			"bp": 3,
		},
	},
	{
		"id": "sp_3_3",
		"act": 3,
		"order": 13,
		"title": "Полицейский участок",
		"description": "Обменяйте полицейский жетон в терминале Полицейского участка Блэкпорт.",
		"tasks": [
			{"event": "exchange_badge", "targets": ["police_station", "police_badge_brown", "police_badge_green", "police_badge_blue", "any"], "required": 1, "label": "Обмен карты ПУ"},
		],
		"reward": {
			"items": [{"item_id": "police_badge_green", "count": 2}, {"item_id": "medkit", "count": 4}],
			"xp": 580,
			"bp": 3,
		},
	},
	{
		"id": "sp_3_4",
		"act": 3,
		"order": 14,
		"title": "Арена Блэкпорта",
		"description": "Зачистите 3 волны на арене Полицейского участка Блэкпорт.",
		"tasks": [
			{"event": "arena_wave", "targets": ["police_station", "any"], "required": 3, "label": "Волны арены ПУ"},
		],
		"reward": {
			"items": [{"item_id": "police_badge_blue", "count": 1}, {"item_id": "swat_jacket", "count": 1}, {"item_id": "ak47", "count": 1}],
			"xp": 700,
			"bp": 3,
		},
	},
	{
		"id": "sp_3_5",
		"act": 3,
		"order": 15,
		"title": "Слепой охотник",
		"description": "Активируйте Хард-мод в Бункере «Альфа» и победите Слепого охотника на 3-м этаже.",
		"tasks": [
			{"event": "kill_enemy", "targets": ["blind_one"], "required": 1, "label": "Победить Слепого охотника"},
		],
		"reward": {
			"items": [{"item_id": "floppy_disk", "count": 1}, {"item_id": "coupon_red", "count": 10}, {"item_id": "swat_hat", "count": 1}],
			"xp": 900,
			"bp": 4,
		},
	},

	# Act 4: Ферма и Вышки
	{
		"id": "sp_4_1",
		"act": 4,
		"order": 16,
		"title": "Амбар на Ферме",
		"description": "Зачистите амбар на Ферме у Кривого Ручья и заберите добычу из синего ящика.",
		"tasks": [
			{"event": "clear_room", "targets": ["farm_barn", "farm"], "required": 1, "label": "Амбар на Ферме"},
		],
		"reward": {
			"items": [{"item_id": "oak_plank", "count": 10}, {"item_id": "katana", "count": 1}],
			"xp": 680,
			"bp": 3,
		},
	},
	{
		"id": "sp_4_2",
		"act": 4,
		"order": 17,
		"title": "Электрический генератор",
		"description": "Создайте Электрический генератор для питания северной радиовышки.",
		"tasks": [
			{"event": "craft", "targets": ["generator"], "required": 1, "label": "Создать Генератор"},
		],
		"reward": {
			"items": [{"item_id": "engine_parts", "count": 5}, {"item_id": "bolts", "count": 15}],
			"xp": 740,
			"bp": 3,
		},
	},
	{
		"id": "sp_4_3",
		"act": 4,
		"order": 18,
		"title": "Запуск Вышки",
		"description": "Доставьте генератор к Вышке и восстановите сигнал северных территорий.",
		"tasks": [
			{"event": "deliver_cargo", "targets": ["watchtower_generator", "watchtower", "generator"], "required": 1, "label": "Доставить генератор на Вышку"},
		],
		"reward": {
			"items": [{"item_id": "winter_jacket", "count": 1}, {"item_id": "winter_pants", "count": 1}, {"item_id": "copper_bar", "count": 8}],
			"xp": 820,
			"bp": 3,
		},
	},
	{
		"id": "sp_4_4",
		"act": 4,
		"order": 19,
		"title": "Оружейный мастер",
		"description": "Откройте и соберите модификацию оружия на Оружейном столе.",
		"tasks": [
			{"event": "unlock_weapon_mod", "targets": ["any"], "required": 1, "label": "Открыть модификацию оружия"},
		],
		"reward": {
			"items": [{"item_id": "spring", "count": 10}, {"item_id": "factory_parts", "count": 6}, {"item_id": "carbon_fiber", "count": 4}],
			"xp": 780,
			"bp": 3,
		},
	},
	{
		"id": "sp_4_5",
		"act": 4,
		"order": 20,
		"title": "Вторая жизнь вещей",
		"description": "Переработайте 5 предметов в Переработчике на базе.",
		"tasks": [
			{"event": "recycle_item", "targets": ["any"], "required": 5, "label": "Переработать предметы"},
		],
		"reward": {
			"items": [{"item_id": "steel_bar", "count": 6}, {"item_id": "aluminium_bar", "count": 10}, {"item_id": "transistor", "count": 10}],
			"xp": 760,
			"bp": 3,
		},
	},

	# Act 5: Порт и Бункер «Браво»
	{
		"id": "sp_5_1",
		"act": 5,
		"order": 21,
		"title": "Портовая доставка",
		"description": "Выполните доставку груза через терминал Порта.",
		"tasks": [
			{"event": "port_delivery", "targets": ["any"], "required": 1, "label": "Выполнить доставку в Порту"},
		],
		"reward": {
			"items": [{"item_id": "rubber_parts", "count": 15}, {"item_id": "air_filter", "count": 3}],
			"xp": 850,
			"bp": 3,
		},
	},
	{
		"id": "sp_5_2",
		"act": 5,
		"order": 22,
		"title": "Зачистка Канализации",
		"description": "Спуститесь в канализацию Порта и зачистите её от заражённых.",
		"tasks": [
			{"event": "clear_location", "targets": ["port_sewers", "sewers"], "required": 1, "label": "Зачистить Канализацию"},
		],
		"reward": {
			"items": [{"item_id": "gas_mask", "count": 1}, {"item_id": "sulphuric_acid", "count": 4}, {"item_id": "medkit", "count": 6}],
			"xp": 940,
			"bp": 4,
		},
	},
	{
		"id": "sp_5_3",
		"act": 5,
		"order": 23,
		"title": "Моторная лодка или Вездеход",
		"description": "Завершите сборку Моторной лодки или Вездехода (ATV).",
		"tasks": [
			{"event": "assemble_vehicle", "targets": ["motorboat", "atv", "motorboat_or_atv"], "required": 1, "label": "Собрать Лодку / ATV"},
		],
		"reward": {
			"items": [{"item_id": "steel_plate", "count": 8}, {"item_id": "carbon_fiber", "count": 6}, {"item_id": "gasoline", "count": 6}],
			"xp": 1050,
			"bp": 4,
		},
	},
	{
		"id": "sp_5_4",
		"act": 5,
		"order": 24,
		"title": "Штурм Бункера «Браво»",
		"description": "Прорвитесь на 2-й этаж Бункера «Браво» и победите босса этажа.",
		"tasks": [
			{"event": "kill_enemy", "targets": ["bravo_f2_boss", "liquidator", "bunker_bravo_f2"], "required": 1, "label": "Босс 2-го этажа Бункера «Браво»"},
		],
		"reward": {
			"items": [{"item_id": "c4_explosive", "count": 2}, {"item_id": "tactical_backpack", "count": 1}, {"item_id": "swat_pants", "count": 1}, {"item_id": "swat_boots", "count": 1}],
			"xp": 1250,
			"bp": 5,
		},
	},
	{
		"id": "sp_5_5",
		"act": 5,
		"order": 25,
		"title": "Легенда Пустоши",
		"description": "Проведите победную экспедицию наёмников Поселения.",
		"tasks": [
			{"event": "complete_expedition", "targets": ["any"], "required": 1, "label": "Победа в экспедиции Поселения"},
		],
		"reward": {
			"items": [{"item_id": "ak47", "count": 2}, {"item_id": "factory_parts", "count": 10}, {"item_id": "steel_plate", "count": 10}, {"item_id": "c4_explosive", "count": 2}],
			"xp": 1500,
			"bp": 5,
		},
	},
]

var _states: Dictionary = {}        # quest_id -> int (QuestState)
var _task_counts: Dictionary = {}   # quest_id -> Array[int]
var _def_by_id: Dictionary = {}     # quest_id -> Dictionary
var current_act: int = 1


func _init() -> void:
	for qd in QUEST_CATALOG:
		var qid := str(qd["id"])
		_def_by_id[qid] = qd
	reset()


func reset() -> void:
	_states.clear()
	_task_counts.clear()
	for i in range(QUEST_CATALOG.size()):
		var qd := QUEST_CATALOG[i]
		var qid := str(qd["id"])
		_states[qid] = QuestState.ACTIVE if i == 0 else QuestState.LOCKED
		var counts: Array[int] = []
		var tasks: Array = qd["tasks"] as Array
		for _t in tasks:
			counts.append(0)
		_task_counts[qid] = counts
	current_act = 1
	state_changed.emit()


func get_quest_def(quest_id: String) -> Dictionary:
	return (_def_by_id.get(quest_id, {}) as Dictionary)


func get_quest_state(quest_id: String) -> int:
	return int(_states.get(quest_id, QuestState.LOCKED))


func get_active_quest_id() -> String:
	for qd in QUEST_CATALOG:
		var qid := str(qd["id"])
		var st := get_quest_state(qid)
		if st == QuestState.ACTIVE or st == QuestState.COMPLETED:
			return qid
	return ""


func get_quest_progress(quest_id: String) -> Dictionary:
	var qd := get_quest_def(quest_id)
	if qd.is_empty():
		return {}
	var tasks: Array = qd["tasks"] as Array
	var counts: Array = _task_counts.get(quest_id, []) as Array
	var cur_sum := 0
	var req_sum := 0
	var task_rows: Array[Dictionary] = []
	for i in range(tasks.size()):
		var td := tasks[i] as Dictionary
		var req := maxi(1, int(td.get("required", 1)))
		var cur := mini(req, int(counts[i]) if i < counts.size() else 0)
		cur_sum += cur
		req_sum += req
		task_rows.append({
			"label": str(td.get("label", "")),
			"current": cur,
			"required": req,
			"done": cur >= req,
		})
	return {
		"id": quest_id,
		"act": int(qd["act"]),
		"order": int(qd["order"]),
		"title": str(qd["title"]),
		"description": str(qd["description"]),
		"state": get_quest_state(quest_id),
		"current": cur_sum,
		"required": req_sum,
		"tasks": task_rows,
		"reward": (qd["reward"] as Dictionary).duplicate(true),
	}


func get_quests_for_act(act_num: int) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	for qd in QUEST_CATALOG:
		if int(qd["act"]) == act_num:
			out.append(get_quest_progress(str(qd["id"])))
	return out


func get_act_summary(act_num: int) -> Dictionary:
	var total := 0
	var claimed := 0
	var completed := 0
	var unlocked := false
	for qd in QUEST_CATALOG:
		if int(qd["act"]) != act_num:
			continue
		total += 1
		var st := get_quest_state(str(qd["id"]))
		if st != QuestState.LOCKED:
			unlocked = true
		if st == QuestState.CLAIMED:
			claimed += 1
			completed += 1
		elif st == QuestState.COMPLETED:
			completed += 1
	return {
		"act": act_num,
		"total": total,
		"completed": completed,
		"claimed": claimed,
		"unlocked": unlocked,
	}


func get_total_claimed_count() -> int:
	var c := 0
	for qd in QUEST_CATALOG:
		if get_quest_state(str(qd["id"])) == QuestState.CLAIMED:
			c += 1
	return c


func has_unclaimed_rewards() -> bool:
	for qd in QUEST_CATALOG:
		if get_quest_state(str(qd["id"])) == QuestState.COMPLETED:
			return true
	return false


func on_event(event_kind: String, target_id: String = "", amount: int = 1) -> bool:
	if amount <= 0 or event_kind.is_empty():
		return false
	var qid := get_active_quest_id()
	if qid.is_empty() or get_quest_state(qid) != QuestState.ACTIVE:
		return false
	var qd := get_quest_def(qid)
	var tasks: Array = qd["tasks"] as Array
	var counts: Array = _task_counts.get(qid, []) as Array
	var changed := false
	for i in range(tasks.size()):
		var td := tasks[i] as Dictionary
		if str(td.get("event", "")) != event_kind:
			continue
		var targets: Array = td.get("targets", []) as Array
		var matched := false
		for tv in targets:
			var ts := str(tv)
			if ts == "any" or ts == target_id:
				matched = true
				break
		if not matched:
			continue
		var req := maxi(1, int(td.get("required", 1)))
		var old_v := int(counts[i]) if i < counts.size() else 0
		if old_v >= req:
			continue
		var new_v := mini(req, old_v + amount)
		counts[i] = new_v
		changed = true
	if not changed:
		return false
	_task_counts[qid] = counts
	var prog := get_quest_progress(qid)
	var cur_total := int(prog["current"])
	var req_total := int(prog["required"])
	quest_progress_changed.emit(qid, cur_total, req_total)

	var all_done := true
	for i in range(tasks.size()):
		var req := maxi(1, int((tasks[i] as Dictionary).get("required", 1)))
		if int(counts[i]) < req:
			all_done = false
			break
	if all_done:
		_states[qid] = QuestState.COMPLETED
		quest_completed.emit(qid)
		AudioHub.play_sfx("sounds_other_raiders_quest_complete", -3.0)
		EventBus.toast_requested.emit("Путь выжившего: задание «%s» выполнено! Заберите награду." % str(qd["title"]))
	state_changed.emit()
	return true


func claim_reward(quest_id: String, inventory: InventoryComp) -> bool:
	if not _def_by_id.has(quest_id):
		return false
	if get_quest_state(quest_id) != QuestState.COMPLETED:
		return false
	var qd := get_quest_def(quest_id)
	var rew := qd["reward"] as Dictionary
	var items: Array = rew.get("items", []) as Array
	if inventory != null:
		for it_v in items:
			var it := it_v as Dictionary
			var iid := str(it.get("item_id", ""))
			var cnt := int(it.get("count", 1))
			if not iid.is_empty() and cnt > 0:
				inventory.add_item(iid, cnt)

	var xp := int(rew.get("xp", 0))
	var bp := int(rew.get("bp", 0))
	if xp > 0:
		WorldState.add_xp(xp)
	if bp > 0:
		WorldState.blueprint_points += bp
		EventBus.world_state_changed.emit()

	_states[quest_id] = QuestState.CLAIMED
	_unlock_next_after(quest_id)

	AudioHub.play_sfx("audio_sounds_interface_reward", -2.0)
	quest_reward_claimed.emit(quest_id, rew.duplicate(true))
	state_changed.emit()
	return true


func _unlock_next_after(claimed_id: String) -> void:
	for i in range(QUEST_CATALOG.size()):
		if str(QUEST_CATALOG[i]["id"]) == claimed_id:
			if i + 1 < QUEST_CATALOG.size():
				var next_qd := QUEST_CATALOG[i + 1]
				var next_id := str(next_qd["id"])
				if get_quest_state(next_id) == QuestState.LOCKED:
					_states[next_id] = QuestState.ACTIVE
				var next_act := int(next_qd["act"])
				if next_act > current_act:
					current_act = next_act
					act_unlocked.emit(current_act)
					EventBus.toast_requested.emit("Открыт %s!" % str((ACTS[current_act - 1] as Dictionary)["title"]))
			break


func get_active_tracker_text() -> String:
	var qid := get_active_quest_id()
	if qid.is_empty():
		return "Путь выжившего завершён (%d/%d)!" % [get_total_claimed_count(), QUEST_CATALOG.size()]
	var p := get_quest_progress(qid)
	var act_n := int(p["act"])
	var title := str(p["title"])
	if int(p["state"]) == QuestState.COMPLETED:
		return "Акт %d: %s — ГОТОВО! Заберите награду" % [act_n, title]
	return "Акт %d: %s (%d/%d)" % [act_n, title, int(p["current"]), int(p["required"])]


func to_save_dict() -> Dictionary:
	var st_out: Dictionary = {}
	for k in _states.keys():
		st_out[str(k)] = int(_states[k])
	var tc_out: Dictionary = {}
	for k in _task_counts.keys():
		tc_out[str(k)] = (_task_counts[k] as Array).duplicate()
	return {
		"version": 1,
		"current_act": current_act,
		"states": st_out,
		"task_counts": tc_out,
	}


func from_save_dict(d: Dictionary) -> void:
	reset()
	if d.is_empty():
		return
	current_act = clampi(int(d.get("current_act", 1)), 1, ACTS.size())
	var st_in: Variant = d.get("states", null)
	if st_in is Dictionary:
		for qd in QUEST_CATALOG:
			var qid := str(qd["id"])
			if (st_in as Dictionary).has(qid):
				_states[qid] = clampi(int((st_in as Dictionary)[qid]), QuestState.LOCKED, QuestState.CLAIMED)
	var tc_in: Variant = d.get("task_counts", null)
	if tc_in is Dictionary:
		for qd in QUEST_CATALOG:
			var qid := str(qd["id"])
			if (tc_in as Dictionary).has(qid) and (tc_in as Dictionary)[qid] is Array:
				var arr_in := (tc_in as Dictionary)[qid] as Array
				var tasks: Array = qd["tasks"] as Array
				var cleaned: Array[int] = []
				for i in range(tasks.size()):
					var req := maxi(1, int((tasks[i] as Dictionary).get("required", 1)))
					var v := int(arr_in[i]) if i < arr_in.size() else 0
					cleaned.append(clampi(v, 0, req))
				_task_counts[qid] = cleaned
	state_changed.emit()
