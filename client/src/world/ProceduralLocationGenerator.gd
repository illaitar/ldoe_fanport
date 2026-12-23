class_name ProceduralLocationGenerator
extends RefCounted
## Port of Kefir LocationControllerGeneratorResources + ProceduralLocationGeneratorUtils.
## Uses LocationSpacePartition (Quadtree) + APK prefab_meta collider bounds + LocationGrounding
## + NavGrid obstacle stamping to place resources, containers, enemies, and decor with zero overlap.


static func get_prefab_placement_size(prefab_id: String, padding: float = 0.4) -> Vector2:
	var meta := AssetRegistry.get_prefab_meta(prefab_id)
	var ps: Array = meta.get("placement_size", [1.0, 1.0])
	var w := maxf(0.8, float(ps[0])) + padding
	var d := maxf(0.8, float(ps[1])) + padding
	return Vector2(w, d)


static func reserve_prefab_footprint(partition: LocationSpacePartition, nav_grid: NavGrid, prefab_id: String, pos: Vector3, rot_y_deg: float = 0.0, stamp_nav: bool = true) -> void:
	var meta := AssetRegistry.get_prefab_meta(prefab_id)
	var ps: Array = meta.get("placement_size", [1.2, 1.2])
	var w := float(ps[0])
	var d := float(ps[1])
	var ang := deg_to_rad(rot_y_deg)
	var c := absf(cos(ang))
	var s := absf(sin(ang))
	var rot_w := w * c + d * s
	var rot_d := w * s + d * c
	if partition != null:
		partition.occupy_area(Vector2(pos.x, pos.z), Vector2(rot_w, rot_d))
	if stamp_nav and nav_grid != null:
		var obs_v: Variant = meta.get("obstacle", null)
		if obs_v is Dictionary:
			var obs := obs_v as Dictionary
			var ot := str(obs.get("type", ""))
			if ot == "box":
				var sz: Array = obs.get("size", [1.0, 2.0, 1.0])
				nav_grid.stamp_box(pos, Vector3(float(sz[0]) + 0.3, float(sz[1]), float(sz[2]) + 0.3), Quaternion(Vector3.UP, ang), true)
			elif ot in ["capsule", "sphere"]:
				var r := float(obs.get("radius", 0.4)) * 2.0 + 0.3
				nav_grid.stamp_box(pos, Vector3(r, 2.0, r), Quaternion.IDENTITY, true)


static func place_in_partition(partition: LocationSpacePartition, object_size: Vector2, rng: RandomNumberGenerator, zone_index: int = 0) -> Dictionary:
	if partition == null:
		return {"found": false, "pos": Vector3.ZERO}
	var res := partition.find_area(zone_index, object_size, rng)
	if not bool(res.get("found", false)):
		return {"found": false, "pos": Vector3.ZERO}
	var rect: Rect2 = res["rect"]
	var p2 := partition.random_position_inside_area(rect, object_size, rng)
	partition.occupy_area(p2, object_size)
	return {"found": true, "pos": Vector3(p2.x, 0.0, p2.y)}


static func spawn_resource_batch(
	parent: Node3D,
	partition: LocationSpacePartition,
	nav_grid: NavGrid,
	kind: String,
	count: int,
	rng: RandomNumberGenerator,
	vfx: VfxPool,
	zone_index: int = 0,
	prefab_variants: Array[String] = [],
	extra_padding: float = 0.6
) -> int:
	var spawned := 0
	for _i in range(count):
		var pref_override := ""
		if not prefab_variants.is_empty():
			pref_override = prefab_variants[rng.randi_range(0, prefab_variants.size() - 1)]
		var pref_id := pref_override if not pref_override.is_empty() else HarvestableNode.default_prefab_for_kind(kind)
		var psize := get_prefab_placement_size(pref_id, extra_padding)
		var slot := place_in_partition(partition, psize, rng, zone_index)
		if not bool(slot.get("found", false)):
			break
		var pos: Vector3 = slot["pos"]
		var hn := HarvestableNode.new()
		hn.setup(kind, vfx, pref_override)
		hn.position = pos
		hn.rotation.y = rng.randf() * TAU
		LocationGrounding.ground_prefab_node(hn, pref_id, 0.0)
		parent.add_child(hn)
		if nav_grid != null:
			var meta := AssetRegistry.get_prefab_meta(pref_id)
			var obs_v: Variant = meta.get("obstacle", null)
			if obs_v is Dictionary:
				var obs := obs_v as Dictionary
				var r := float(obs.get("radius", 0.4)) * 2.0 + 0.25
				nav_grid.stamp_box(pos, Vector3(r, 2.0, r), Quaternion.IDENTITY, true)
		spawned += 1
	return spawned
