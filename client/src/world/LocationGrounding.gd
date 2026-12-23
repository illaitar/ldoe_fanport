class_name LocationGrounding
extends RefCounted
## Exact GDScript port of Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationGrounding.
## Ensures every generated resource, container, decor prop, and character rests cleanly
## on the terrain or floor surface with zero floating meshes.

const PLACEMENT_MAX_RISE: float = 0.3
const FLOOR_SUPPORT_RADIUS: float = 0.1
const RAY_START_Y: float = 30.0
const RAY_END_Y: float = -10.0

const SUPPORT_OFFSETS: Array[Vector2] = [
	Vector2(0.0, 0.0),
	Vector2(FLOOR_SUPPORT_RADIUS, 0.0),
	Vector2(-FLOOR_SUPPORT_RADIUS, 0.0),
	Vector2(0.0, FLOOR_SUPPORT_RADIUS),
	Vector2(0.0, -FLOOR_SUPPORT_RADIUS),
]


static func put_on_highest_ground(space_state: PhysicsDirectSpaceState3D, pos: Vector3, ground_mask: int = 1, max_y: float = RAY_START_Y) -> Vector3:
	if space_state == null:
		return Vector3(pos.x, 0.0, pos.z)
	var q := PhysicsRayQueryParameters3D.create(
		Vector3(pos.x, max_y, pos.z),
		Vector3(pos.x, RAY_END_Y, pos.z),
		ground_mask
	)
	var hit := space_state.intersect_ray(q)
	if not hit.is_empty():
		var hp: Vector3 = hit["position"]
		return Vector3(pos.x, hp.y, pos.z)
	return Vector3(pos.x, 0.0, pos.z)


static func put_on_highest_ground_below(space_state: PhysicsDirectSpaceState3D, pos: Vector3, ceiling: float, ground_mask: int = 1) -> Vector3:
	return put_on_highest_ground(space_state, pos, ground_mask, ceiling)


static func try_put_on_ground_after_step(space_state: PhysicsDirectSpaceState3D, pos: Vector3, current_pos: Vector3, max_rise: float = PLACEMENT_MAX_RISE, ground_mask: int = 1) -> Vector3:
	return put_on_highest_ground_below(space_state, pos, current_pos.y + max_rise, ground_mask)


static func ground_prefab_node(node: Node3D, prefab_id: String, ground_y: float = 0.0) -> void:
	if node == null:
		return
	var meta := AssetRegistry.get_prefab_meta(prefab_id)
	var y_off := 0.0
	if not meta.is_empty():
		var bounds: Dictionary = meta.get("bounds", {}) as Dictionary
		var bmin: Array = bounds.get("min", [0.0, 0.0, 0.0])
		if bmin.size() >= 2:
			var min_y := float(bmin[1])
			# Only seat floating meshes (min_y > 0.05m); authored ground prefabs with min_y <= 0.05m stay exact!
			if min_y > 0.05:
				y_off = -min_y
	node.position.y = ground_y + y_off
