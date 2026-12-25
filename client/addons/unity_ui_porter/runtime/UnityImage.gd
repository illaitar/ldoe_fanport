@tool
class_name UnityImage
extends Control
## Faithful Unity uGUI Image renderer (Simple / Sliced with ppu_mult / Tiled / Filled H-V-Radial / Flip).
## Stores compact sprite_key for clean .tscn serialization and resolves textures from AssetRegistry at runtime.

@export var sprite_key: String = "":
	set(v):
		if sprite_key == v:
			return
		sprite_key = v
		_rebuild_visual()

@export_enum("Simple", "Sliced", "Tiled", "Filled") var image_type: int = 0:
	set(v):
		image_type = v
		_rebuild_visual()

@export var tint_color: Color = Color.WHITE:
	set(v):
		tint_color = v
		_apply_tint()

@export var ppu_mult: float = 1.0:
	set(v):
		ppu_mult = maxf(0.05, v)
		_update_slice_margins()

@export var ui_scale: float = 1.0:
	set(v):
		ui_scale = maxf(0.05, v)
		_update_slice_margins()

@export var preserve_aspect: bool = false:
	set(v):
		preserve_aspect = v
		_rebuild_visual()

@export var flip_x: bool = false:
	set(v):
		flip_x = v
		_rebuild_visual()

@export var flip_y: bool = false:
	set(v):
		flip_y = v
		_rebuild_visual()

@export var fill_method: int = 0
@export var fill_origin: int = 0
@export var fill_amount: float = 1.0:
	set(v):
		fill_amount = clampf(v, 0.0, 1.0)
		_apply_fill()
@export var fill_cw: bool = true

var _visual: Control = null
var _cached_border: Vector4 = Vector4.ZERO
var _has_border: bool = false


func _ready() -> void:
	resized.connect(_update_slice_margins)
	_rebuild_visual()


func set_sprite_by_key(key: String) -> void:
	sprite_key = key


func set_fill(amount: float) -> void:
	fill_amount = amount


func _rebuild_visual() -> void:
	if _visual != null and is_instance_valid(_visual):
		_visual.queue_free()
		_visual = null

	var spr: Dictionary = {}
	if not sprite_key.is_empty() and is_inside_tree():
		var ar := get_node_or_null("/root/AssetRegistry")
		if ar != null and ar.has_method("get_sprite"):
			spr = ar.call("get_sprite", sprite_key) as Dictionary

	if spr.is_empty():
		var cr := ColorRect.new()
		cr.name = "_ImgVisual"
		cr.color = tint_color
		cr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		cr.mouse_filter = Control.MOUSE_FILTER_IGNORE
		add_child(cr)
		move_child(cr, 0)
		_visual = cr
		_has_border = false
		return

	var atlas := spr["atlas"] as Texture2D
	var ar_node := get_node_or_null("/root/AssetRegistry")
	var need_unique := (image_type == 3) or flip_x or flip_y
	var mat: ShaderMaterial = null
	if need_unique and ar_node != null and ar_node.has_method("make_unique_ui_material"):
		mat = ar_node.call("make_unique_ui_material", spr) as ShaderMaterial
	else:
		mat = spr.get("material", null) as ShaderMaterial

	if mat != null and need_unique:
		if flip_x:
			mat.set_shader_parameter("flip_x", 1.0)
		if flip_y:
			mat.set_shader_parameter("flip_y_ui", 1.0)
		if image_type == 3:
			mat.set_shader_parameter("fill_method", fill_method)
			mat.set_shader_parameter("fill_origin", fill_origin)
			mat.set_shader_parameter("fill_amount", fill_amount)
			mat.set_shader_parameter("fill_cw", 1.0 if fill_cw else 0.0)

	_cached_border = spr.get("border", Vector4.ZERO) as Vector4
	_has_border = bool(spr.get("has_border", false))

	if image_type == 1 and _has_border:
		var np := NinePatchRect.new()
		np.name = "_ImgVisual"
		np.texture = atlas
		np.self_modulate = tint_color
		np.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
		np.mouse_filter = Control.MOUSE_FILTER_IGNORE
		if mat != null:
			np.material = mat
		add_child(np)
		move_child(np, 0)
		_visual = np
		_update_slice_margins()
		return

	var tr := TextureRect.new()
	tr.name = "_ImgVisual"
	tr.texture = atlas
	tr.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	if image_type == 2:
		tr.stretch_mode = TextureRect.STRETCH_TILE
	elif preserve_aspect:
		tr.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_CENTERED
	else:
		tr.stretch_mode = TextureRect.STRETCH_SCALE
	tr.self_modulate = tint_color
	tr.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	tr.mouse_filter = Control.MOUSE_FILTER_IGNORE
	if mat != null:
		tr.material = mat
	add_child(tr)
	move_child(tr, 0)
	_visual = tr


func _update_slice_margins() -> void:
	if not (_visual is NinePatchRect) or not _has_border:
		return
	var np := _visual as NinePatchRect
	var mult := ui_scale / maxf(0.05, ppu_mult)
	var b := _cached_border
	var bl := int(round((b.z if flip_x else b.x) * mult))
	var br := int(round((b.x if flip_x else b.z) * mult))
	var bb := int(round((b.w if flip_y else b.y) * mult))
	var bt := int(round((b.y if flip_y else b.w) * mult))
	if size.x > 2.0 and (bl + br) > int(size.x * 0.96):
		var sc_x := (size.x * 0.48) / maxf(1.0, float(bl + br) * 0.5)
		bl = int(floor(float(bl) * sc_x))
		br = int(floor(float(br) * sc_x))
	if size.y > 2.0 and (bt + bb) > int(size.y * 0.96):
		var sc_y := (size.y * 0.48) / maxf(1.0, float(bt + bb) * 0.5)
		bt = int(floor(float(bt) * sc_y))
		bb = int(floor(float(bb) * sc_y))
	np.patch_margin_left = maxi(0, bl)
	np.patch_margin_right = maxi(0, br)
	np.patch_margin_top = maxi(0, bt)
	np.patch_margin_bottom = maxi(0, bb)


func _apply_tint() -> void:
	if _visual == null:
		return
	if _visual is ColorRect:
		(_visual as ColorRect).color = tint_color
	else:
		_visual.self_modulate = tint_color


func _apply_fill() -> void:
	if _visual != null and _visual.material is ShaderMaterial:
		(_visual.material as ShaderMaterial).set_shader_parameter("fill_amount", fill_amount)
