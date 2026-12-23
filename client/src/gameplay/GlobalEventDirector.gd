class_name GlobalEventDirector
extends RefCounted

const LOW_ENERGY_THRESHOLD: float = 70.0
const REST_STOP_ENERGY_THRESHOLD: float = 85.0
const AIRDROP_DURATION_SEC: int = 28 * 60
const TRADER_DURATION_SEC: int = 35 * 60
const REST_STOP_DURATION_SEC: int = 30 * 60
const CONVOY_DURATION_SEC: int = 45 * 60

const AIRDROP_COOLDOWN_SEC: int = 4 * 3600
const TRADER_COOLDOWN_SEC: int = 6 * 3600
const REST_STOP_COOLDOWN_SEC: int = 12 * 3600
const CONVOY_INTERVAL_SEC: int = 24 * 3600
const MAX_AIRDROPS_PER_DAY: int = 3

const EVENT_POSITIONS := {
	"airdrop": [Vector3(8.5, 0.0, -7.2), Vector3(-6.2, 0.0, 9.4), Vector3(11.4, 0.0, 4.8)],
	"trader": [Vector3(-9.2, 0.0, -5.8), Vector3(4.2, 0.0, -9.1)],
	"rest_stop": [Vector3(-14.2, 0.0, -9.6), Vector3(12.6, 0.0, 9.8)],
	"destroyed_convoy": [Vector3(-3.8, 0.0, 12.2), Vector3(10.8, 0.0, -1.2)],
}

const TRADER_OFFER_POOL := [
	{
		"give": [{"item_id": "pine_plank", "count": 20}, {"item_id": "iron_bar", "count": 10}],
		"receive": {"item_id": "glock", "count": 1},
		"label": "20 сосновых досок + 10 железных слитков → Глок-17",
	},
	{
		"give": [{"item_id": "leather", "count": 10}, {"item_id": "cloth", "count": 15}],
		"receive": {"item_id": "machete", "count": 1},
		"label": "10 кожи + 15 ткани → Мачете",
	},
	{
		"give": [{"item_id": "stone", "count": 20}, {"item_id": "iron_ore", "count": 15}],
		"receive": {"item_id": "medkit", "count": 3},
		"label": "20 известняка + 15 железной руды → 3 аптечки",
	},
	{
		"give": [{"item_id": "wood_log", "count": 20}, {"item_id": "rope", "count": 10}],
		"receive": {"item_id": "shotgun", "count": 1},
		"label": "20 сосновых брёвен + 10 верёвок → Дробовик",
	},
	{
		"give": [{"item_id": "nails", "count": 15}, {"item_id": "duct_tape", "count": 10}],
		"receive": {"item_id": "ak47", "count": 1},
		"label": "15 гвоздей + 10 изоленты → АК-47",
	},
]

var active_events: Dictionary = {}
var last_spawn_unix: Dictionary = {}
var daily_airdrop_day: int = -1
var daily_airdrop_count: int = 0


func tick(now_unix: int, energy: float, chopper_built: bool, rng: RandomNumberGenerator = null) -> Dictionary:
	var r := rng
	if r == null:
		r = RandomNumberGenerator.new()
		r.randomize()

	var expired: Array[String] = []
	for eid_v in active_events.keys().duplicate():
		var eid := str(eid_v)
		var ev := active_events[eid] as Dictionary
		if now_unix >= int(ev.get("expires_unix", 0)):
			active_events.erase(eid)
			expired.append(eid)

	var day_bucket := int(now_unix / 86400)
	if day_bucket != daily_airdrop_day:
		daily_airdrop_day = day_bucket
		daily_airdrop_count = 0

	var spawned: Array[Dictionary] = []

	# 1. Airdrop: low energy (< 70), up to 3/day, 28 min expiry
	if energy < LOW_ENERGY_THRESHOLD and not active_events.has("airdrop"):
		var last_a := int(last_spawn_unix.get("airdrop", 0))
		if daily_airdrop_count < MAX_AIRDROPS_PER_DAY and (last_a <= 0 or (now_unix - last_a) >= AIRDROP_COOLDOWN_SEC):
			var ev_a := _spawn_event("airdrop", "Гуманитарный груз", now_unix, AIRDROP_DURATION_SEC, 2, r)
			daily_airdrop_count += 1
			spawned.append(ev_a)

	# 2. Trader: low energy (< 70), 35 min expiry + concrete required trade offer
	if energy < LOW_ENERGY_THRESHOLD and not active_events.has("trader"):
		var last_t := int(last_spawn_unix.get("trader", 0))
		if last_t <= 0 or (now_unix - last_t) >= TRADER_COOLDOWN_SEC:
			var ev_t := _spawn_event("trader", "Торговец Джо", now_unix, TRADER_DURATION_SEC, 0, r)
			var offer := (TRADER_OFFER_POOL[r.randi() % TRADER_OFFER_POOL.size()] as Dictionary).duplicate(true)
			ev_t["trade_offer"] = offer
			active_events["trader"] = ev_t
			spawned.append(ev_t.duplicate(true))

	# 3. Biker Rest Stop: requires built Chopper, 30 min expiry
	if chopper_built and energy < REST_STOP_ENERGY_THRESHOLD and not active_events.has("rest_stop"):
		var last_r := int(last_spawn_unix.get("rest_stop", 0))
		if last_r <= 0 or (now_unix - last_r) >= REST_STOP_COOLDOWN_SEC:
			var ev_r := _spawn_event("rest_stop", "Привал у дороги", now_unix, REST_STOP_DURATION_SEC, 3, r)
			ev_r["requires_chopper"] = true
			active_events["rest_stop"] = ev_r
			spawned.append(ev_r.duplicate(true))

	# 4. Destroyed Convoy: daily scheduled event (24h), 45 min expiry
	if not active_events.has("destroyed_convoy"):
		var last_c := int(last_spawn_unix.get("destroyed_convoy", 0))
		if last_c <= 0 or (now_unix - last_c) >= CONVOY_INTERVAL_SEC:
			var ev_c := _spawn_event("destroyed_convoy", "Разбитый конвой", now_unix, CONVOY_DURATION_SEC, 2, r)
			spawned.append(ev_c)

	return {
		"spawned": spawned,
		"expired": expired,
		"active": get_active_events(now_unix),
	}


func _spawn_event(
	event_id: String,
	title: String,
	now_unix: int,
	duration_sec: int,
	danger: int,
	rng: RandomNumberGenerator
) -> Dictionary:
	var spots: Array = EVENT_POSITIONS.get(event_id, [Vector3(6.0, 0.0, -6.0)]) as Array
	var pos := spots[rng.randi() % spots.size()] as Vector3
	var ev := {
		"id": event_id,
		"name": title,
		"spawn_unix": now_unix,
		"expires_unix": now_unix + duration_sec,
		"duration_sec": duration_sec,
		"danger": danger,
		"pos": [pos.x, pos.y, pos.z],
		"completed": false,
	}
	active_events[event_id] = ev
	last_spawn_unix[event_id] = now_unix
	return ev.duplicate(true)


func get_active_events(now_unix: int = -1) -> Array[Dictionary]:
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	var out: Array[Dictionary] = []
	for eid in active_events.keys():
		var ev := active_events[eid] as Dictionary
		if now_s < int(ev.get("expires_unix", 0)):
			out.append(ev.duplicate(true))
	return out


func get_event(event_id: String) -> Dictionary:
	return (active_events.get(event_id, {}) as Dictionary).duplicate(true)


func is_event_active(event_id: String, now_unix: int = -1) -> bool:
	if not active_events.has(event_id):
		return false
	var now_s := now_unix if now_unix >= 0 else int(Time.get_unix_time_from_system())
	var ev := active_events[event_id] as Dictionary
	return now_s < int(ev.get("expires_unix", 0))


func get_remaining_seconds(event_id: String, now_unix: int) -> int:
	if not active_events.has(event_id):
		return 0
	var ev := active_events[event_id] as Dictionary
	return maxi(0, int(ev.get("expires_unix", 0)) - now_unix)


func get_remaining_string(event_id: String, now_unix: int) -> String:
	var rem := get_remaining_seconds(event_id, now_unix)
	var m := rem / 60
	var s := rem % 60
	return "%02d:%02d" % [m, s]


func mark_event_completed(event_id: String) -> void:
	if active_events.has(event_id):
		active_events.erase(event_id)


func to_save_dict() -> Dictionary:
	return {
		"active_events": active_events.duplicate(true),
		"last_spawn_unix": last_spawn_unix.duplicate(true),
		"daily_airdrop_day": daily_airdrop_day,
		"daily_airdrop_count": daily_airdrop_count,
	}


func from_save_dict(d: Dictionary) -> void:
	active_events.clear()
	var ae: Variant = d.get("active_events", {})
	if ae is Dictionary:
		active_events = (ae as Dictionary).duplicate(true)
	last_spawn_unix.clear()
	var ls: Variant = d.get("last_spawn_unix", {})
	if ls is Dictionary:
		last_spawn_unix = (ls as Dictionary).duplicate(true)
	daily_airdrop_day = int(d.get("daily_airdrop_day", -1))
	daily_airdrop_count = int(d.get("daily_airdrop_count", 0))
