@tool
class_name UnityLayoutGroup
extends Control
## Faithful 2-pass Unity uGUI HorizontalLayoutGroup / VerticalLayoutGroup / GridLayoutGroup
## with LayoutElement (ignoreLayout, min/preferred/flexible) and ContentSizeFitter support.
## Unlike Godot BoxContainer, preserves background visuals and ignoreLayout children natively.

@export_enum("horiz", "vert", "grid") var layout_kind: String = "vert"
@export var spacing: Vector2 = Vector2.ZERO
@export var padding_left: float = 0.0
@export var padding_right: float = 0.0
@export var padding_top: float = 0.0
@export var padding_bottom: float = 0.0
@export var child_alignment: int = 0 # Unity TextAnchor 0..8 (UpperLeft..LowerRight)
@export var child_control_width: bool = false
@export var child_control_height: bool = false
@export var child_force_expand_width: bool = false
@export var child_force_expand_height: bool = false
@export var reverse_arrangement: bool = false
@export var grid_cell_size: Vector2 = Vector2(100.0, 100.0)
@export var grid_constraint: int = 0 # 0=Flexible, 1=FixedColumnCount, 2=FixedRowCount
@export var grid_constraint_count: int = 2
@export var grid_start_axis: int = 0 # 0=Horizontal, 1=Vertical
@export var fitter_h: int = 0 # 0=Unconstrained, 1=MinSize, 2=PreferredSize
@export var fitter_v: int = 0 # 0=Unconstrained, 1=MinSize, 2=PreferredSize

var _preferred_size: Vector2 = Vector2.ZERO
var _min_size: Vector2 = Vector2.ZERO
var _dirty: bool = false


func _ready() -> void:
	resized.connect(queue_layout)
	child_order_changed.connect(queue_layout)
	queue_layout()


func _notification(what: int) -> void:
	if what == NOTIFICATION_RESIZED or what == NOTIFICATION_VISIBILITY_CHANGED:
		queue_layout()


func queue_layout() -> void:
	if _dirty:
		return
	_dirty = true
	call_deferred("perform_layout")


func get_layout_metrics() -> Dictionary:
	_compute_pass1()
	return {
		"min": _min_size,
		"pref": _preferred_size,
	}


func _collect_layout_children() -> Array[Control]:
	var out: Array[Control] = []
	for ch in get_children():
		if not (ch is Control):
			continue
		var c := ch as Control
		if not c.visible:
			continue
		if c.name == "_BtnOverlay" or c.name == "_ImgVisual":
			continue
		if bool(c.get_meta("unity_ignore_layout", false)):
			continue
		out.append(c)
	if reverse_arrangement:
		out.reverse()
	return out


static func _child_metrics(c: Control) -> Dictionary:
	var min_w := maxf(0.0, float(c.get_meta("unity_min_w", -1.0)))
	var min_h := maxf(0.0, float(c.get_meta("unity_min_h", -1.0)))
	var pref_w := float(c.get_meta("unity_pref_w", -1.0))
	var pref_h := float(c.get_meta("unity_pref_h", -1.0))
	var flex_w := maxf(0.0, float(c.get_meta("unity_flex_w", 0.0)))
	var flex_h := maxf(0.0, float(c.get_meta("unity_flex_h", 0.0)))

	if c is UnityLayoutGroup:
		var m := (c as UnityLayoutGroup).get_layout_metrics()
		var sub_min := m["min"] as Vector2
		var sub_pref := m["pref"] as Vector2
		if min_w <= 0.0: min_w = sub_min.x
		if min_h <= 0.0: min_h = sub_min.y
		if pref_w < 0.0: pref_w = sub_pref.x
		if pref_h < 0.0: pref_h = sub_pref.y
	else:
		var cmin := c.get_combined_minimum_size()
		var cur := c.size
		if cur.x <= 0.5 and c.has_meta("unity_scaled_sd"):
			cur = c.get_meta("unity_scaled_sd") as Vector2
		if pref_w < 0.0:
			pref_w = maxf(cmin.x, cur.x)
		if pref_h < 0.0:
			pref_h = maxf(cmin.y, cur.y)
		if min_w <= 0.0:
			min_w = cmin.x
		if min_h <= 0.0:
			min_h = cmin.y

	pref_w = maxf(pref_w, min_w)
	pref_h = maxf(pref_h, min_h)
	return {
		"min_w": min_w, "min_h": min_h,
		"pref_w": pref_w, "pref_h": pref_h,
		"flex_w": flex_w, "flex_h": flex_h,
	}


func _compute_pass1() -> Array[Dictionary]:
	var kids := _collect_layout_children()
	var infos: Array[Dictionary] = []
	for c in kids:
		var cm := _child_metrics(c)
		cm["ctrl"] = c
		infos.append(cm)

	var pad_h := padding_left + padding_right
	var pad_v := padding_top + padding_bottom
	var n := infos.size()

	if layout_kind == "grid":
		var cols := maxi(1, grid_constraint_count)
		if grid_constraint == 0:
			var avail_w := maxf(grid_cell_size.x, size.x - pad_h)
			cols = maxi(1, int(floor((avail_w + spacing.x + 0.001) / maxf(1.0, grid_cell_size.x + spacing.x))))
		elif grid_constraint == 2:
			var rows_fixed := maxi(1, grid_constraint_count)
			cols = maxi(1, int(ceil(float(maxi(1, n)) / float(rows_fixed))))
		var rows := maxi(1, int(ceil(float(maxi(1, n)) / float(cols)))) if n > 0 else 0
		var gw := pad_h + float(cols) * grid_cell_size.x + float(maxi(0, cols - 1)) * spacing.x
		var gh := pad_v + float(rows) * grid_cell_size.y + float(maxi(0, rows - 1)) * spacing.y
		_min_size = Vector2(gw, gh)
		_preferred_size = Vector2(gw, gh)
		return infos

	var is_horiz := (layout_kind == "horiz")
	var sp := spacing.x if is_horiz else spacing.y
	var sum_min := 0.0
	var sum_pref := 0.0
	var max_cross_min := 0.0
	var max_cross_pref := 0.0
	for i in range(n):
		var m := infos[i]
		if is_horiz:
			sum_min += float(m["min_w"])
			sum_pref += float(m["pref_w"])
			max_cross_min = maxf(max_cross_min, float(m["min_h"]))
			max_cross_pref = maxf(max_cross_pref, float(m["pref_h"]))
		else:
			sum_min += float(m["min_h"])
			sum_pref += float(m["pref_h"])
			max_cross_min = maxf(max_cross_min, float(m["min_w"]))
			max_cross_pref = maxf(max_cross_pref, float(m["pref_w"]))
	var gap_total := float(maxi(0, n - 1)) * sp
	if is_horiz:
		_min_size = Vector2(pad_h + sum_min + gap_total, pad_v + max_cross_min)
		_preferred_size = Vector2(pad_h + sum_pref + gap_total, pad_v + max_cross_pref)
	else:
		_min_size = Vector2(pad_h + max_cross_min, pad_v + sum_min + gap_total)
		_preferred_size = Vector2(pad_h + max_cross_pref, pad_v + sum_pref + gap_total)
	return infos


func perform_layout() -> void:
	_dirty = false
	var infos := _compute_pass1()

	# ContentSizeFitter adjusts self size before placing children
	if fitter_h == 1 or fitter_h == 2:
		var tw := _min_size.x if fitter_h == 1 else _preferred_size.x
		custom_minimum_size.x = tw
		if is_equal_approx(anchor_left, anchor_right) and absf(size.x - tw) > 0.5:
			size.x = tw
	if fitter_v == 1 or fitter_v == 2:
		var th := _min_size.y if fitter_v == 1 else _preferred_size.y
		custom_minimum_size.y = th
		if is_equal_approx(anchor_top, anchor_bottom) and absf(size.y - th) > 0.5:
			size.y = th

	if infos.is_empty():
		return

	var inner_w := maxf(0.0, size.x - padding_left - padding_right)
	var inner_h := maxf(0.0, size.y - padding_top - padding_bottom)
	var col_align := child_alignment % 3  # 0=Left, 1=Center, 2=Right
	var row_align := child_alignment / 3  # 0=Top, 1=Middle, 2=Bottom

	if layout_kind == "grid":
		_layout_grid(infos, inner_w, inner_h, col_align, row_align)
	else:
		_layout_linear(infos, inner_w, inner_h, col_align, row_align, layout_kind == "horiz")


func _layout_grid(infos: Array[Dictionary], inner_w: float, inner_h: float, col_align: int, row_align: int) -> void:
	var n := infos.size()
	var cols := maxi(1, grid_constraint_count)
	if grid_constraint == 0:
		cols = maxi(1, int(floor((inner_w + spacing.x + 0.001) / maxf(1.0, grid_cell_size.x + spacing.x))))
	elif grid_constraint == 2:
		var rows_f := maxi(1, grid_constraint_count)
		cols = maxi(1, int(ceil(float(n) / float(rows_f))))
	var rows := maxi(1, int(ceil(float(n) / float(cols))))

	var used_w := float(mini(n, cols)) * grid_cell_size.x + float(maxi(0, mini(n, cols) - 1)) * spacing.x
	var used_h := float(rows) * grid_cell_size.y + float(maxi(0, rows - 1)) * spacing.y
	var start_x := padding_left + (inner_w - used_w) * (0.0 if col_align == 0 else (0.5 if col_align == 1 else 1.0))
	var start_y := padding_top + (inner_h - used_h) * (0.0 if row_align == 0 else (0.5 if row_align == 1 else 1.0))

	for i in range(n):
		var c := infos[i]["ctrl"] as Control
		var col := (i % cols) if grid_start_axis == 0 else (i / rows)
		var row := (i / cols) if grid_start_axis == 0 else (i % rows)
		c.anchor_left = 0.0; c.anchor_top = 0.0; c.anchor_right = 0.0; c.anchor_bottom = 0.0
		var x := start_x + float(col) * (grid_cell_size.x + spacing.x)
		var y := start_y + float(row) * (grid_cell_size.y + spacing.y)
		c.position = Vector2(x, y)
		c.size = grid_cell_size


func _layout_linear(infos: Array[Dictionary], inner_w: float, inner_h: float, col_align: int, row_align: int, is_horiz: bool) -> void:
	var n := infos.size()
	var sp := spacing.x if is_horiz else spacing.y
	var avail_main := inner_w if is_horiz else inner_h
	var avail_cross := inner_h if is_horiz else inner_w
	var ctrl_main := child_control_width if is_horiz else child_control_height
	var ctrl_cross := child_control_height if is_horiz else child_control_width
	var exp_main := child_force_expand_width if is_horiz else child_force_expand_height
	var exp_cross := child_force_expand_height if is_horiz else child_force_expand_width

	var total_min := 0.0
	var total_pref := 0.0
	var total_flex := 0.0
	for m in infos:
		var c := m["ctrl"] as Control
		var mn := float(m["min_w" if is_horiz else "min_h"])
		var pr := float(m["pref_w" if is_horiz else "pref_h"]) if ctrl_main else (c.size.x if is_horiz else c.size.y)
		if pr <= 0.5:
			pr = float(m["pref_w" if is_horiz else "pref_h"])
		var fl := float(m["flex_w" if is_horiz else "flex_h"])
		if exp_main and fl <= 0.0:
			fl = 1.0
		m["_mn"] = mn
		m["_pr"] = pr
		m["_fl"] = fl
		total_min += mn
		total_pref += pr
		total_flex += fl

	var gap_total := float(maxi(0, n - 1)) * sp
	var surplus := avail_main - total_pref - gap_total
	var child_mains: Array[float] = []
	var sum_assigned := gap_total
	for m in infos:
		var sz_m := float(m["_pr"])
		if surplus > 0.0 and total_flex > 0.0 and (ctrl_main or exp_main):
			sz_m += surplus * (float(m["_fl"]) / total_flex)
		elif surplus < 0.0 and ctrl_main and total_pref > total_min + 0.01:
			var t := clampf((avail_main - gap_total - total_min) / (total_pref - total_min), 0.0, 1.0)
			sz_m = lerpf(float(m["_mn"]), float(m["_pr"]), t)
		child_mains.append(maxf(0.0, sz_m))
		sum_assigned += maxf(0.0, sz_m)

	var main_align := col_align if is_horiz else row_align
	var cross_align := row_align if is_horiz else col_align
	var cursor := (padding_left if is_horiz else padding_top) + maxf(0.0, avail_main - sum_assigned) * (0.0 if main_align == 0 else (0.5 if main_align == 1 else 1.0))

	for i in range(n):
		var m := infos[i]
		var c := m["ctrl"] as Control
		var sz_m := child_mains[i]
		var sz_c := float(m["pref_h" if is_horiz else "pref_w"]) if ctrl_cross else (c.size.y if is_horiz else c.size.x)
		if sz_c <= 0.5:
			sz_c = float(m["pref_h" if is_horiz else "pref_w"])
		if exp_cross:
			sz_c = maxf(sz_c, avail_cross)
		elif ctrl_cross:
			sz_c = minf(sz_c, avail_cross) if avail_cross > 0.5 else sz_c

		var cross_pos := (padding_top if is_horiz else padding_left) + (avail_cross - sz_c) * (0.0 if cross_align == 0 else (0.5 if cross_align == 1 else 1.0))
		c.anchor_left = 0.0; c.anchor_top = 0.0; c.anchor_right = 0.0; c.anchor_bottom = 0.0
		if is_horiz:
			c.position = Vector2(cursor, cross_pos)
			c.size = Vector2(sz_m, sz_c)
		else:
			c.position = Vector2(cross_pos, cursor)
			c.size = Vector2(sz_c, sz_m)
		cursor += sz_m + sp
