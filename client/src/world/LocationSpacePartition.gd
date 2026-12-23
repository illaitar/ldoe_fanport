class_name LocationSpacePartition
extends RefCounted
## Exact GDScript port of Kefir Models.LocationGeneratorSpacePartition,
## LocationGeneratorSpacePartitionRules, and LocationGeneratorSpacePartitionZone.
## Quadtree spatial partition that guarantees zero overlapping resources, props,
## containers, enemies, or spawn areas across outdoor locations.

var layers_count: int = 6
var start: Vector2 = Vector2(-22.0, -22.0)
var size: Vector2 = Vector2(44.0, 44.0)

# Per-zone -> per-layer -> packed free cell list + O(1) swap-remove index map
# Matches LocationGeneratorSpacePartitionZone (_cells, _cellsCounts, _cellsCache)
var _zones_cells: Array = []       # [zone_idx][layer_idx] -> PackedInt32Array
var _zones_counts: Array = []      # [zone_idx][layer_idx] -> int (active free count)
var _zones_cache: Array = []       # [zone_idx][layer_idx] -> Dictionary (cell_id -> index)


func setup(p_start: Vector2, p_size: Vector2, p_layers_count: int = 6, zone_rects: Array[Rect2] = []) -> void:
	start = p_start
	size = p_size
	layers_count = clampi(p_layers_count, 2, 8)
	var rects: Array[Rect2] = zone_rects
	if rects.is_empty():
		rects = [Rect2(start, size)]

	_zones_cells.clear()
	_zones_counts.clear()
	_zones_cache.clear()
	for _zi in range(rects.size()):
		var l_cells: Array = []
		var l_counts: Array = []
		var l_cache: Array = []
		for _li in range(layers_count):
			l_cells.append(PackedInt32Array())
			l_counts.append(0)
			l_cache.append({})
		_zones_cells.append(l_cells)
		_zones_counts.append(l_counts)
		_zones_cache.append(l_cache)

	# Populate zone cells via quadtree traversal (ProceduralLocationGeneratorUtils.GenerateZoneCells)
	_iterate_tree(
		func(_cell_id: int, _layer: int, _nstart: Vector2, _nsize: Vector2) -> bool:
			return true,
		func(cell_id: int, layer: int, nstart: Vector2, nsize: Vector2) -> void:
			var cell_end := nstart + nsize
			for zi in range(rects.size()):
				var zr := rects[zi]
				var zr_end := zr.position + zr.size
				if nstart.x >= zr.position.x - 0.001 and nstart.y >= zr.position.y - 0.001 \
					and cell_end.x <= zr_end.x + 0.001 and cell_end.y <= zr_end.y + 0.001:
					var arr: PackedInt32Array = _zones_cells[zi][layer]
					var idx := arr.size()
					arr.append(cell_id)
					_zones_cells[zi][layer] = arr
					_zones_counts[zi][layer] = idx + 1
					(_zones_cache[zi][layer] as Dictionary)[cell_id] = idx
	)


func get_cells_count_in_layer(layer_index: int) -> int:
	return 1 << layer_index


func get_cell_size(layer_index: int) -> Vector2:
	var n := float(1 << layer_index)
	return Vector2(size.x / n, size.y / n)


func get_layer_index(object_size: Vector2) -> int:
	# Deepest (smallest cell) layer whose cell is >= object_size on both axes
	var best := 0
	for li in range(layers_count):
		var cs := get_cell_size(li)
		if cs.x >= object_size.x and cs.y >= object_size.y:
			best = li
		else:
			break
	return best


func get_cell_area(layer_index: int, cell_id: int) -> Rect2:
	var n := 1 << layer_index
	var cx := cell_id % n
	var cy := cell_id / n
	var cs := get_cell_size(layer_index)
	return Rect2(start.x + float(cx) * cs.x, start.y + float(cy) * cs.y, cs.x, cs.y)


func get_free_cells_count(zone_index: int, layer_index: int) -> int:
	if zone_index < 0 or zone_index >= _zones_counts.size():
		return 0
	if layer_index < 0 or layer_index >= layers_count:
		return 0
	return int(_zones_counts[zone_index][layer_index])


func find_area(zone_index: int, object_size: Vector2, rng: RandomNumberGenerator) -> Dictionary:
	var layer := get_layer_index(object_size)
	var free_cnt := get_free_cells_count(zone_index, layer)
	if free_cnt <= 0:
		return {"found": false, "rect": Rect2()}
	var pick := rng.randi_range(0, free_cnt - 1)
	var arr: PackedInt32Array = _zones_cells[zone_index][layer]
	var cell_id := arr[pick]
	return {"found": true, "rect": get_cell_area(layer, cell_id)}


func occupy_area(object_center: Vector2, object_size: Vector2) -> void:
	var half := object_size * 0.5
	occupy_rect(Rect2(object_center - half, object_size))


func occupy_rect(rect: Rect2) -> void:
	var a_start := rect.position
	var a_end := rect.position + rect.size
	_iterate_tree(
		func(_cell_id: int, _layer: int, nstart: Vector2, nsize: Vector2) -> bool:
			var nend := nstart + nsize
			return nstart.x < a_end.x and nend.x > a_start.x and nstart.y < a_end.y and nend.y > a_start.y,
		func(cell_id: int, layer: int, _nstart: Vector2, _nsize: Vector2) -> void:
			_occupy_cell_all_zones(layer, cell_id)
	)


func random_position_inside_area(area: Rect2, object_size: Vector2, rng: RandomNumberGenerator) -> Vector2:
	# Exact port of ProceduralLocationGeneratorUtils.GetRandomPositionInsideArea
	var avail_x := maxf(0.0, area.size.x - object_size.x)
	var avail_y := maxf(0.0, area.size.y - object_size.y)
	var cx := area.position.x + object_size.x * 0.5 + rng.randf() * avail_x
	var cy := area.position.y + object_size.y * 0.5 + rng.randf() * avail_y
	return Vector2(cx, cy)


func _occupy_cell_all_zones(layer_index: int, cell_id: int) -> void:
	for zi in range(_zones_cache.size()):
		var cache: Dictionary = _zones_cache[zi][layer_index]
		if not cache.has(cell_id):
			continue
		var idx := int(cache[cell_id])
		var cnt := int(_zones_counts[zi][layer_index])
		if idx < 0 or idx >= cnt:
			cache.erase(cell_id)
			continue
		var last_idx := cnt - 1
		var arr: PackedInt32Array = _zones_cells[zi][layer_index]
		if idx != last_idx:
			var swapped_id := arr[last_idx]
			arr[idx] = swapped_id
			cache[swapped_id] = idx
		_zones_cells[zi][layer_index] = arr
		_zones_counts[zi][layer_index] = last_idx
		cache.erase(cell_id)


func _iterate_tree(node_check: Callable, node_action: Callable) -> void:
	_iterate_node(0, 0, start, size, node_check, node_action)


func _iterate_node(cell_id: int, layer: int, nstart: Vector2, nsize: Vector2, node_check: Callable, node_action: Callable) -> void:
	if not bool(node_check.call(cell_id, layer, nstart, nsize)):
		return
	node_action.call(cell_id, layer, nstart, nsize)
	var next_layer := layer + 1
	if next_layer >= layers_count:
		return
	var n := 1 << layer
	var cx := cell_id % n
	var cy := cell_id / n
	var child_n := 1 << next_layer
	var hs := nsize * 0.5
	for dy in range(2):
		for dx in range(2):
			var c_id := (cy * 2 + dy) * child_n + (cx * 2 + dx)
			var c_start := Vector2(nstart.x + float(dx) * hs.x, nstart.y + float(dy) * hs.y)
			_iterate_node(c_id, next_layer, c_start, hs, node_check, node_action)
