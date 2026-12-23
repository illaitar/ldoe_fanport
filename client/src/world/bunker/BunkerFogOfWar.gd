class_name BunkerFogOfWar
extends Node
## Per-room Fog-of-War roof reveal for Bunker Alfa Floors 1-4 (hides opaque RoomN roof overlays).

var _rooms: Dictionary = {}   # room_name -> {"node": Node3D, "center": Vector3, "radius": float, "revealed": bool}


func setup(room_nodes: Dictionary, spec_rooms: Dictionary) -> void:
	name = "BunkerFogOfWar"
	_rooms.clear()
	for rname in room_nodes.keys():
		var rn := room_nodes[rname] as Node3D
		var items: Array = spec_rooms.get(rname, []) as Array
		var sum := Vector3.ZERO
		var cnt := 0
		for it_v in items:
			if it_v is Dictionary:
				var pa: Array = (it_v as Dictionary).get("pos", [0, 0, 0])
				sum += Vector3(float(pa[0]), 0.0, float(pa[2]))
				cnt += 1
		var ctr := (sum / float(maxi(1, cnt))) if cnt > 0 else Vector3.ZERO
		_rooms[str(rname)] = {
			"node": rn,
			"center": ctr,
			"revealed": false,
		}


func reveal_near(world_pos: Vector3, radius: float = 6.5) -> void:
	for rname in _rooms.keys():
		var rd := _rooms[rname] as Dictionary
		if bool(rd["revealed"]):
			continue
		var ctr := rd["center"] as Vector3
		var d := Vector2(ctr.x - world_pos.x, ctr.z - world_pos.z).length()
		if d <= radius:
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
	if Vector2(wp.x - player_pos.x, wp.z - player_pos.z).length() <= 10.0:
		return true
	var best_d := 9999.0
	var best_rev := true
	for rname in _rooms.keys():
		var rd := _rooms[rname] as Dictionary
		var ctr := rd["center"] as Vector3
		var d := Vector2(ctr.x - wp.x, ctr.z - wp.z).length()
		if d < best_d:
			best_d = d
			best_rev = bool(rd["revealed"])
	return best_rev if best_d < 9.0 else true
