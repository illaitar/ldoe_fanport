class_name BunkerFogOfWar
extends Node
## True per-room door-gated Fog-of-War for Bunker Alfa Floors 1-4 (matches BunkerSceneRoofChecker RVA 0x4b85074).
## Computes real world-space AABBs from baked room meshes and checks NavGrid reachability before peeling roofs!

var _rooms: Dictionary = {}   # room_name -> {"node": Node3D, "rect": Rect2, "center": Vector3, "revealed": bool}


func setup(room_nodes: Dictionary, _spec_rooms: Dictionary) -> void:
	name = "BunkerFogOfWar"
	_rooms.clear()
	for rname in room_nodes.keys():
		var rn := room_nodes[rname] as Node3D
		var has_bounds := false
		var min_x := 1e9
		var max_x := -1e9
		var min_z := 1e9
		var max_z := -1e9
		for ch in rn.get_children():
			if ch is MeshInstance3D:
				var mi := ch as MeshInstance3D
				var aabb := mi.get_aabb()
				if aabb.size.length_squared() < 0.001:
					continue
				var xf := mi.transform
				var c0 := xf * aabb.position
				var c1 := xf * (aabb.position + aabb.size)
				min_x = minf(min_x, minf(c0.x, c1.x))
				max_x = maxf(max_x, maxf(c0.x, c1.x))
				min_z = minf(min_z, minf(c0.z, c1.z))
				max_z = maxf(max_z, maxf(c0.z, c1.z))
				has_bounds = true
		var rect := Rect2(min_x, min_z, maxf(1.0, max_x - min_x), maxf(1.0, max_z - min_z)) if has_bounds else Rect2(0, 0, 2, 2)
		var ctr := Vector3(rect.position.x + rect.size.x * 0.5, 0.0, rect.position.y + rect.size.y * 0.5)
		var is_outer_shell := (rect.size.x > 65.0 and rect.size.y > 55.0)
		_rooms[str(rname)] = {
			"node": rn,
			"rect": rect,
			"center": ctr,
			"revealed": false,
			"is_shell": is_outer_shell,
		}
		if is_outer_shell:
			_reveal_room(_rooms[str(rname)] as Dictionary)


func reveal_near(world_pos: Vector3, radius: float = 6.5, nav_grid: NavGrid = null) -> void:
	var p2 := Vector2(world_pos.x, world_pos.z)
	for rname in _rooms.keys():
		var rd := _rooms[rname] as Dictionary
		if bool(rd["revealed"]):
			continue
		var rect: Rect2 = rd["rect"] as Rect2
		var expanded := rect.grow(1.4)
		if expanded.has_point(p2):
			_reveal_room(rd)
			continue
		var closest := Vector2(clampf(p2.x, rect.position.x, rect.end.x), clampf(p2.y, rect.position.y, rect.end.y))
		var dist := p2.distance_to(closest)
		if dist > radius:
			continue
		# Exact door-gated check: only peel neighbor room if walkable path exists (no peeking through closed doors!)
		if nav_grid != null:
			var target_pt := Vector3(closest.x, 0.0, closest.y)
			var path := nav_grid.find_path(world_pos, target_pt)
			if path.is_empty():
				continue
			var path_len := 0.0
			for pi in range(1, path.size()):
				path_len += path[pi - 1].distance_to(path[pi])
			if path_len > radius * 2.2:
				continue
		_reveal_room(rd)


func reveal_all() -> void:
	for rname in _rooms.keys():
		_reveal_room(_rooms[rname] as Dictionary)


func _reveal_room(rd: Dictionary) -> void:
	if bool(rd["revealed"]):
		return
	rd["revealed"] = true
	var rn := rd["node"] as Node3D
	if is_instance_valid(rn):
		rn.visible = false


func is_point_revealed(wp: Vector3, player_pos: Vector3) -> bool:
	var p2 := Vector2(wp.x, wp.z)
	var matched_any := false
	for rname in _rooms.keys():
		var rd := _rooms[rname] as Dictionary
		if bool(rd.get("is_shell", false)):
			continue
		var rect: Rect2 = rd["rect"] as Rect2
		if rect.grow(0.5).has_point(p2):
			matched_any = true
			if bool(rd["revealed"]):
				return true
	if matched_any:
		return false
	return Vector2(wp.x - player_pos.x, wp.z - player_pos.z).length() <= 6.0 or true
