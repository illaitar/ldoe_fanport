class_name NavGrid
extends RefCounted
## Lightweight 2D A* navigation grid with dynamic door portals for zombies & auto-mode.

const CELL_SIZE: float = 0.50
const AGENT_PAD: float = 0.36

var min_x: float = -40.0
var min_z: float = -40.0
var width: int = 0
var height: int = 0
var _static_solid: PackedByteArray = PackedByteArray()
var _door_cells: Array[PackedInt32Array] = []
var _door_open: PackedByteArray = PackedByteArray()


func build(bounds: Dictionary, static_boxes: Array, door_boxes: Array) -> void:
	min_x = float(bounds.get("min_x", -40.0)) - 2.0
	min_z = float(bounds.get("min_z", -40.0)) - 2.0
	var max_x := float(bounds.get("max_x", 40.0)) + 2.0
	var max_z := float(bounds.get("max_z", 40.0)) + 2.0
	width = maxi(4, int(ceil((max_x - min_x) / CELL_SIZE)))
	height = maxi(4, int(ceil((max_z - min_z) / CELL_SIZE)))

	_static_solid = PackedByteArray()
	_static_solid.resize(width * height)
	_static_solid.fill(0)

	for b_v in static_boxes:
		if b_v is Dictionary:
			_rasterize_box(b_v as Dictionary, _static_solid, 1, AGENT_PAD)

	_door_cells.clear()
	_door_open = PackedByteArray()
	_door_open.resize(door_boxes.size())
	_door_open.fill(0)
	for i in range(door_boxes.size()):
		var cells := PackedInt32Array()
		if door_boxes[i] is Dictionary:
			_collect_box_cells(door_boxes[i] as Dictionary, cells, 0.22)
		_door_cells.append(cells)


func setup(p_min: Vector2, p_max: Vector2, _cell_sz: float = CELL_SIZE) -> void:
	build({"min_x": p_min.x, "min_z": p_min.y, "max_x": p_max.x, "max_z": p_max.y}, [], [])


func stamp_box(pos: Vector3, size: Vector3, quat: Quaternion, blocked: bool) -> void:
	if width <= 0 or height <= 0:
		return
	var box := {
		"pos": [pos.x, pos.y, pos.z],
		"size": [size.x, size.y, size.z],
		"quat": [quat.x, quat.y, quat.z, quat.w],
	}
	_rasterize_box(box, _static_solid, 1 if blocked else 0, 0.22 if blocked else 0.12)


func register_door_box(pos: Vector3, size: Vector3, quat: Quaternion) -> int:
	if width <= 0 or height <= 0:
		return -1
	var box := {
		"pos": [pos.x, pos.y, pos.z],
		"size": [size.x, size.y, size.z],
		"quat": [quat.x, quat.y, quat.z, quat.w],
	}
	var cells := PackedInt32Array()
	_collect_box_cells(box, cells, 0.22)
	var idx := _door_cells.size()
	_door_cells.append(cells)
	_door_open.append(0)
	return idx


func find_path(from_w: Vector3, to_w: Vector3, max_expansions: int = 8000) -> PackedVector3Array:
	var out := PackedVector3Array()
	if width <= 0 or height <= 0:
		out.append(to_w)
		return out
	var res := _run_astar(from_w, to_w, max_expansions)
	if not bool(res.get("reachable", false)):
		return out
	var chain: Array = res.get("chain", []) as Array
	if chain.is_empty():
		out.append(to_w)
		return out
	# Reconstruct full A* path from start -> goal with collinear thinning
	var raw_pts: Array[Vector3] = []
	for i in range(chain.size() - 1, -1, -1):
		var ci := int(chain[i])
		raw_pts.append(cell_to_world(Vector2i(ci % width, ci / width)))
	var prev_dir := Vector2.ZERO
	for i in range(raw_pts.size()):
		if i == 0 or i == raw_pts.size() - 1:
			out.append(raw_pts[i])
			if i == 0 and raw_pts.size() > 1:
				prev_dir = Vector2(raw_pts[1].x - raw_pts[0].x, raw_pts[1].z - raw_pts[0].z).normalized()
			continue
		var nxt := raw_pts[i + 1]
		var cur := raw_pts[i]
		var d := Vector2(nxt.x - cur.x, nxt.z - cur.z).normalized()
		if d.dot(prev_dir) < 0.995:
			out.append(cur)
			prev_dir = d
	if out.is_empty() or out[out.size() - 1].distance_squared_to(to_w) > 0.04:
		out.append(to_w)
	return out


func set_door_open(door_idx: int, is_open: bool) -> void:
	if door_idx < 0 or door_idx >= _door_open.size():
		return
	_door_open[door_idx] = 1 if is_open else 0


func is_blocked_cell(cx: int, cz: int) -> bool:
	if cx < 0 or cz < 0 or cx >= width or cz >= height:
		return true
	var idx := cz * width + cx
	if _static_solid[idx] != 0:
		return true
	for d in range(_door_open.size()):
		if _door_open[d] == 0:
			var dc := _door_cells[d]
			for ci in dc:
				if ci == idx:
					return true
	return false


func world_to_cell(p: Vector3) -> Vector2i:
	return Vector2i(
		clampi(int(floor((p.x - min_x) / CELL_SIZE)), 0, width - 1),
		clampi(int(floor((p.z - min_z) / CELL_SIZE)), 0, height - 1)
	)


func cell_to_world(c: Vector2i) -> Vector3:
	return Vector3(min_x + (float(c.x) + 0.5) * CELL_SIZE, 0.0, min_z + (float(c.y) + 0.5) * CELL_SIZE)


func find_next_waypoint(from_w: Vector3, to_w: Vector3, max_expansions: int = 1200) -> Dictionary:
	var res := _run_astar(from_w, to_w, max_expansions)
	if not bool(res.get("reachable", false)):
		return {"reachable": false, "pos": to_w}
	var chain: Array = res.get("chain", []) as Array
	if chain.is_empty():
		return {"reachable": true, "pos": to_w}
	var pick_idx := int(chain[maxi(0, chain.size() - 2)])
	return {"reachable": true, "pos": cell_to_world(Vector2i(pick_idx % width, pick_idx / width))}


func _run_astar(from_w: Vector3, to_w: Vector3, max_expansions: int = 1200) -> Dictionary:
	if width <= 0 or height <= 0:
		return {"reachable": true, "chain": []}
	var start := world_to_cell(from_w)
	var goal := world_to_cell(to_w)
	if start == goal:
		return {"reachable": true, "chain": []}

	var total := width * height
	var closed_mask := _build_active_mask()
	var s_idx := start.y * width + start.x
	var g_idx := goal.y * width + goal.x
	closed_mask[s_idx] = 0
	closed_mask[g_idx] = 0

	var g_score := PackedFloat32Array()
	g_score.resize(total)
	g_score.fill(1e20)
	var came_from := PackedInt32Array()
	came_from.resize(total)
	came_from.fill(-1)
	var visited := PackedByteArray()
	visited.resize(total)
	visited.fill(0)

	# Min-heap stored as parallel arrays (f_val, node_idx)
	var heap_f: Array[float] = [0.0]
	var heap_n: Array[int] = [s_idx]
	g_score[s_idx] = 0.0

	var dirs: Array[Vector2i] = [
		Vector2i(1, 0), Vector2i(-1, 0), Vector2i(0, 1), Vector2i(0, -1),
		Vector2i(1, 1), Vector2i(1, -1), Vector2i(-1, 1), Vector2i(-1, -1),
	]
	var costs: Array[float] = [1.0, 1.0, 1.0, 1.0, 1.4142, 1.4142, 1.4142, 1.4142]

	var found := false
	var expansions := 0
	while not heap_n.is_empty() and expansions < max_expansions:
		# Pop smallest f
		var cur := heap_n[0]
		var last_n: int = int(heap_n.pop_back())
		var last_f: float = float(heap_f.pop_back())
		if not heap_n.is_empty():
			heap_n[0] = last_n
			heap_f[0] = last_f
			var p := 0
			var sz := heap_n.size()
			while true:
				var l := p * 2 + 1
				var r := l + 1
				var sm := p
				if l < sz and heap_f[l] < heap_f[sm]:
					sm = l
				if r < sz and heap_f[r] < heap_f[sm]:
					sm = r
				if sm == p:
					break
				var tn := heap_n[p]; heap_n[p] = heap_n[sm]; heap_n[sm] = tn
				var tf := heap_f[p]; heap_f[p] = heap_f[sm]; heap_f[sm] = tf
				p = sm

		if visited[cur] != 0:
			continue
		visited[cur] = 1
		if cur == g_idx:
			found = true
			break
		expansions += 1
		var cx := cur % width
		var cz := cur / width
		var cur_g := g_score[cur]

		for di in range(8):
			var nx := cx + dirs[di].x
			var nz := cz + dirs[di].y
			if nx < 0 or nz < 0 or nx >= width or nz >= height:
				continue
			var n_idx := nz * width + nx
			if visited[n_idx] != 0 or closed_mask[n_idx] != 0:
				continue
			if di >= 4:
				# Prevent diagonal corner-cutting through walls
				if closed_mask[cz * width + nx] != 0 or closed_mask[nz * width + cx] != 0:
					continue
			var ng := cur_g + costs[di]
			if ng < g_score[n_idx]:
				g_score[n_idx] = ng
				came_from[n_idx] = cur
				var h := Vector2(float(goal.x - nx), float(goal.y - nz)).length()
				var nf := ng + h
				heap_n.append(n_idx)
				heap_f.append(nf)
				var ci := heap_n.size() - 1
				while ci > 0:
					var par := (ci - 1) >> 1
					if heap_f[ci] < heap_f[par]:
						var tn := heap_n[ci]; heap_n[ci] = heap_n[par]; heap_n[par] = tn
						var tf := heap_f[ci]; heap_f[ci] = heap_f[par]; heap_f[par] = tf
						ci = par
					else:
						break

	if not found:
		return {"reachable": false, "chain": []}

	var chain: Array[int] = []
	var walk := g_idx
	while walk != -1 and walk != s_idx:
		chain.append(walk)
		walk = came_from[walk]
	return {"reachable": true, "chain": chain}


func _build_active_mask() -> PackedByteArray:
	var mask := _static_solid.duplicate()
	for d in range(_door_open.size()):
		if _door_open[d] == 0:
			for ci in _door_cells[d]:
				mask[ci] = 1
	return mask


func _rasterize_box(box: Dictionary, grid: PackedByteArray, val: int, pad: float) -> void:
	var cells := PackedInt32Array()
	_collect_box_cells(box, cells, pad)
	for ci in cells:
		grid[ci] = val


func _collect_box_cells(box: Dictionary, out_cells: PackedInt32Array, pad: float) -> void:
	var pa: Array = box.get("pos", [0, 0, 0])
	var sa: Array = box.get("size", [1, 1, 1])
	var qa: Array = box.get("quat", [0, 0, 0, 1])
	var center := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
	var hy := float(sa[1]) * 0.5
	# Ignore ceiling/overhead colliders (>2.2m bottom) and deep sub-floor colliders (<-0.25m top)
	if center.y - hy > 2.2 or center.y + hy < -0.25:
		return
	var hx := float(sa[0]) * 0.5 + pad
	var hz := float(sa[2]) * 0.5 + pad
	var inv_b := Basis(Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3]))).inverse()
	var r := sqrt(hx * hx + hz * hz)
	var x0 := clampi(int(floor((center.x - r - min_x) / CELL_SIZE)), 0, width - 1)
	var x1 := clampi(int(ceil((center.x + r - min_x) / CELL_SIZE)), 0, width - 1)
	var z0 := clampi(int(floor((center.z - r - min_z) / CELL_SIZE)), 0, height - 1)
	var z1 := clampi(int(ceil((center.z + r - min_z) / CELL_SIZE)), 0, height - 1)
	for cz in range(z0, z1 + 1):
		var wz := min_z + (float(cz) + 0.5) * CELL_SIZE
		for cx in range(x0, x1 + 1):
			var wx := min_x + (float(cx) + 0.5) * CELL_SIZE
			var loc := inv_b * Vector3(wx - center.x, 0.0, wz - center.z)
			if absf(loc.x) <= hx and absf(loc.z) <= hz:
				out_cells.append(cz * width + cx)
