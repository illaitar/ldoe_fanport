extends Node
## Autoload: ConfigDB — unified game data registry (items, weapons, armor, recipes, enemies, loot, locations).

var items: Dictionary = {}
var recipes: Array[Dictionary] = []
var enemies: Dictionary = {}
var loot_tables: Dictionary = {}
var locations: Dictionary = {}


func _ready() -> void:
	_load_core_tables()


func _load_core_tables() -> void:
	for pair in [
		["items", "res://data/items.json"],
		["recipes", "res://data/recipes.json"],
		["enemies", "res://data/enemies.json"],
		["loot_tables", "res://data/loot_tables.json"],
		["locations", "res://data/locations.json"],
	]:
		var p: String = pair[1]
		if not FileAccess.file_exists(p):
			continue
		var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(p))
		match pair[0]:
			"items":
				if parsed is Dictionary:
					items = parsed as Dictionary
			"recipes":
				recipes.clear()
				if parsed is Array:
					for r in (parsed as Array):
						if r is Dictionary:
							recipes.append(r as Dictionary)
				elif parsed is Dictionary:
					for rk in (parsed as Dictionary).keys():
						var rv: Variant = (parsed as Dictionary)[rk]
						if rv is Dictionary:
							var rd := (rv as Dictionary).duplicate()
							if not rd.has("id"):
								rd["id"] = str(rk)
							recipes.append(rd)
				recipes.sort_custom(func(a: Dictionary, b: Dictionary) -> bool:
					var oa := int(a.get("order_id", 5000))
					var ob := int(b.get("order_id", 5000))
					if oa != ob:
						return oa < ob
					return str(a.get("id", "")) < str(b.get("id", ""))
				)
			"enemies":
				if parsed is Dictionary:
					enemies = parsed as Dictionary
			"loot_tables":
				if parsed is Dictionary:
					loot_tables = parsed as Dictionary
			"locations":
				if parsed is Dictionary:
					locations = parsed as Dictionary


func get_item(item_id: String) -> Dictionary:
	return (items.get(item_id, {}) as Dictionary)


func get_fists_def() -> Dictionary:
	return {
		"id": "fists",
		"name": "Кулаки",
		"category": "weapon",
		"damage": 6,
		"attack_speed": 1.8,
		"cooldown": 0.556,
		"range": 1.45,
		"is_ranged": false,
		"anim_style": "unarmed",
	}


func get_recipe(recipe_id: String) -> Dictionary:
	for r in recipes:
		if str(r.get("id", "")) == recipe_id:
			return r
	return {}


func get_enemy(enemy_id: String) -> Dictionary:
	return (enemies.get(enemy_id, {}) as Dictionary)


func get_location(loc_id: String) -> Dictionary:
	return (locations.get(loc_id, {}) as Dictionary)


func roll_loot(table_id: String) -> Array[Dictionary]:
	var out: Array[Dictionary] = []
	var tbl: Variant = loot_tables.get(table_id, null)
	if tbl == null:
		return out
	var entries: Array = []
	var min_drops := 1
	if tbl is Dictionary:
		var td := tbl as Dictionary
		entries = td.get("entries", []) as Array
		min_drops = int(td.get("min_drops", td.get("rolls_min", 1)))
	elif tbl is Array:
		entries = tbl as Array
	if entries.is_empty():
		return out
	# Chance-based pass (LDOE authentic loot table format!)
	for e_v in entries:
		if not (e_v is Dictionary):
			continue
		var e := e_v as Dictionary
		var ch := float(e.get("chance", 1.0))
		if ch < 0.50:
			var bh := 0.0
			if WorldState.dog_kennel != null:
				bh += WorldState.dog_kennel.get_bloodhound_bonus()
			if WorldState.perks != null:
				bh += WorldState.perks.get_rare_loot_bonus()
			ch = minf(1.0, ch + bh)
		if randf() <= ch:
			var iid := str(e.get("item_id", e.get("item", "")))
			if not iid.is_empty() and items.has(iid):
				var cmin := int(e.get("min_count", e.get("min", 1)))
				var cmax := int(e.get("max_count", e.get("max", cmin)))
				var cnt := randi_range(cmin, maxi(cmin, cmax))
				var def := get_item(iid)
				out.append({
					"item_id": iid,
					"count": cnt,
					"durability": int(def.get("durability", 0)),
				})
	# Guarantee min_drops if chance rolls came up short
	var tries := 0
	while out.size() < min_drops and tries < 10:
		tries += 1
		var e := entries[randi() % entries.size()] as Dictionary
		var iid := str(e.get("item_id", e.get("item", "")))
		if not iid.is_empty() and items.has(iid):
			var cmin := int(e.get("min_count", e.get("min", 1)))
			var cmax := int(e.get("max_count", e.get("max", cmin)))
			var def := get_item(iid)
			out.append({
				"item_id": iid,
				"count": randi_range(cmin, maxi(cmin, cmax)),
				"durability": int(def.get("durability", 0)),
			})
	return out
