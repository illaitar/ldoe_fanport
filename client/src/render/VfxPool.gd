class_name VfxPool
extends Node3D
## Authentic LDOE 6-layer firearm VFX (MuzzleFlash2, MuzzleParticle1, short 44m/s tracer bolt,
## warm flash light, impact spark, bouncing APK brass shell), melee blood, debris & AoE telegraphs.

var _muzzle_mat: ShaderMaterial = null
var _smoke_shader: Shader = null
var _smoke_tex: Texture2D = null
var _smoke_alpha_tex: Texture2D = null
var _tracer_mat: StandardMaterial3D = null
var _blood_mat: StandardMaterial3D = null
var _debris_mat: StandardMaterial3D = null
var _active: Array[Dictionary] = []


func _ready() -> void:
	name = "VfxPool"
	_init_materials()


func _init_materials() -> void:
	_smoke_shader = load("res://shaders/ldoe_vfx_particle.gdshader") as Shader

	# Authentic additive/luma-masked muzzle flash (zero black box!)
	_muzzle_mat = ShaderMaterial.new()
	_muzzle_mat.shader = _smoke_shader
	var mf_tex := AssetRegistry.get_texture("MuzzleFlash2")
	if mf_tex == null:
		mf_tex = AssetRegistry.get_texture("MuzzleFlash1")
	if mf_tex != null:
		_muzzle_mat.set_shader_parameter("main_tex", mf_tex)
	_muzzle_mat.set_shader_parameter("has_alpha_tex", false)
	_muzzle_mat.set_shader_parameter("use_luma_alpha", true)
	_muzzle_mat.set_shader_parameter("tint_color", Color(1.0, 0.88, 0.50, 0.96))
	_muzzle_mat.set_shader_parameter("fade", 1.0)

	# Authentic APK Smoke + Smoke_Alpha (zero black square background!)
	_smoke_tex = AssetRegistry.get_texture("Smoke")
	if _smoke_tex == null:
		_smoke_tex = AssetRegistry.get_texture("MuzzleParticle1")
	_smoke_alpha_tex = AssetRegistry.get_texture("Smoke_Alpha")

	_tracer_mat = StandardMaterial3D.new()
	_tracer_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_tracer_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	_tracer_mat.blend_mode = BaseMaterial3D.BLEND_MODE_ADD
	_tracer_mat.albedo_color = Color(1.0, 0.92, 0.55, 0.95)

	_blood_mat = StandardMaterial3D.new()
	_blood_mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	_blood_mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	_blood_mat.albedo_color = Color(0.68, 0.08, 0.07, 0.9)

	_debris_mat = StandardMaterial3D.new()
	_debris_mat.roughness = 0.9
	_debris_mat.albedo_color = Color(0.64, 0.52, 0.36, 1.0)


func spawn_gunshot(muzzle_pos: Vector3, hit_pos: Vector3, hit_flesh: bool = true) -> void:
	var dir := (hit_pos - muzzle_pos)
	var dist := maxf(0.2, dir.length())
	dir = dir / dist

	# 1. Muzzle flash quad (0.055s)
	var mf := MeshInstance3D.new()
	var qm := QuadMesh.new()
	qm.size = Vector2(0.55, 0.55)
	mf.mesh = qm
	mf.material_override = _muzzle_mat
	mf.position = muzzle_pos + dir * 0.08
	add_child(mf)
	_active.append({"node": mf, "t": 0.0, "dur": 0.055, "kind": "flash"})

	# 2. Warm muzzle flash point light (0.05s)
	var fl := OmniLight3D.new()
	fl.light_color = Color(1.0, 0.78, 0.38)
	fl.light_energy = 2.6
	fl.omni_range = 4.5
	fl.position = muzzle_pos + dir * 0.12
	add_child(fl)
	_active.append({"node": fl, "t": 0.0, "dur": 0.05, "kind": "light"})

	# 3. Short fast moving tracer bolt (44 m/s, 0.75m length — authentic LDOE, NOT a laser beam!)
	var bolt := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = Vector3(0.032, 0.032, minf(0.75, dist * 0.55))
	bolt.mesh = bm
	bolt.material_override = _tracer_mat
	bolt.position = muzzle_pos + dir * 0.25
	add_child(bolt)
	if absf(dir.dot(Vector3.UP)) < 0.99:
		bolt.look_at(hit_pos, Vector3.UP)
	var flight_dur := clampf(dist / 44.0, 0.035, 0.28)
	_active.append({
		"node": bolt, "t": 0.0, "dur": flight_dur, "kind": "tracer",
		"start": muzzle_pos + dir * 0.2, "end": hit_pos,
	})

	# 4. Soft billowing smoke puffs rising from barrel (APK Smoke + Smoke_Alpha, smooth alpha fade, ZERO black box!)
	for si in range(2):
		var sm := MeshInstance3D.new()
		var sq := QuadMesh.new()
		var base_sz := 0.28 + float(si) * 0.08
		sq.size = Vector2(base_sz, base_sz)
		sm.mesh = sq
		var smat := ShaderMaterial.new()
		smat.shader = _smoke_shader
		if _smoke_tex != null:
			smat.set_shader_parameter("main_tex", _smoke_tex)
		if _smoke_alpha_tex != null:
			smat.set_shader_parameter("alpha_tex", _smoke_alpha_tex)
			smat.set_shader_parameter("has_alpha_tex", true)
			smat.set_shader_parameter("use_luma_alpha", false)
		else:
			smat.set_shader_parameter("has_alpha_tex", false)
			smat.set_shader_parameter("use_luma_alpha", true)
		smat.set_shader_parameter("tint_color", Color(0.88, 0.86, 0.82, 0.58))
		smat.set_shader_parameter("fade", 1.0)
		sm.material_override = smat
		sm.position = muzzle_pos + dir * (0.14 + float(si) * 0.10) + Vector3(randf_range(-0.04, 0.04), randf_range(-0.02, 0.04), randf_range(-0.04, 0.04))
		add_child(sm)
		_active.append({
			"node": sm, "mat": smat, "t": 0.0, "dur": 0.36 + float(si) * 0.12, "kind": "smoke",
			"vel": Vector3(randf_range(-0.25, 0.25), 0.75 + float(si) * 0.25, randf_range(-0.25, 0.25)) + dir * (0.55 - float(si) * 0.15),
		})

	# 5. Bouncing 3D APK brass bullet shell
	var sh := RigBuilder.build_prefab("bullet_shell", false)
	sh.scale = Vector3(1.6, 1.6, 1.6)
	sh.position = muzzle_pos - dir * 0.15
	add_child(sh)
	var right_v := dir.cross(Vector3.UP).normalized()
	_active.append({
		"node": sh, "t": 0.0, "dur": 0.85, "kind": "shell",
		"vel": right_v * randf_range(1.4, 2.3) + Vector3(0.0, randf_range(1.6, 2.4), 0.0) - dir * 0.4,
		"spin": Vector3(randf_range(12, 22), randf_range(8, 16), randf_range(10, 20)),
	})

	# 6. Impact hit burst
	if hit_flesh:
		spawn_blood(hit_pos)
	else:
		spawn_debris(hit_pos, Color(0.95, 0.82, 0.45))


func spawn_shotgun_blast(muzzle_pos: Vector3, dir: Vector3, range_m: float, hit_positions: Array[Vector3] = []) -> void:
	var fwd := Vector3(dir.x, 0.0, dir.z)
	fwd = fwd.normalized() if fwd.length_squared() > 0.001 else Vector3.FORWARD
	# Wide intense shotgun muzzle flash + heavy smoke plume
	var flash := MeshInstance3D.new()
	var fq := QuadMesh.new()
	fq.size = Vector2(0.75, 0.75)
	flash.mesh = fq
	flash.material_override = _muzzle_mat
	flash.position = muzzle_pos + fwd * 0.16
	add_child(flash)
	_active.append({"node": flash, "t": 0.0, "dur": 0.085, "kind": "flash"})

	var fl := OmniLight3D.new()
	fl.light_color = Color(1.0, 0.78, 0.34)
	fl.light_energy = 4.6
	fl.omni_range = 6.5
	fl.position = muzzle_pos
	add_child(fl)
	_active.append({"node": fl, "t": 0.0, "dur": 0.08, "kind": "light"})

	# 5 diverging buckshot pellet tracers across 36-deg cone!
	for pi in range(5):
		var spread_deg := lerpf(-18.0, 18.0, float(pi) / 4.0) + randf_range(-2.0, 2.0)
		var pdir := fwd.rotated(Vector3.UP, deg_to_rad(spread_deg))
		var pdist := range_m * randf_range(0.78, 1.0)
		var end_p := muzzle_pos + pdir * pdist + Vector3(0.0, randf_range(-0.18, 0.12), 0.0)
		var bolt := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(0.028, 0.028, minf(0.85, pdist * 0.35))
		bolt.mesh = bm
		bolt.material_override = _tracer_mat
		bolt.position = muzzle_pos + pdir * 0.25
		add_child(bolt)
		if absf(pdir.dot(Vector3.UP)) < 0.99:
			bolt.look_at(end_p, Vector3.UP)
		_active.append({
			"node": bolt, "t": 0.0, "dur": clampf(pdist / 42.0, 0.04, 0.16), "kind": "tracer",
			"start": muzzle_pos + pdir * 0.25, "end": end_p,
		})

	# Heavier billowing white-grey powder smoke
	for si in range(3):
		var sm := MeshInstance3D.new()
		var sq := QuadMesh.new()
		var base_sz := 0.38 + float(si) * 0.12
		sq.size = Vector2(base_sz, base_sz)
		sm.mesh = sq
		var smat := ShaderMaterial.new()
		smat.shader = _smoke_shader
		if _smoke_tex != null:
			smat.set_shader_parameter("main_tex", _smoke_tex)
		if _smoke_alpha_tex != null:
			smat.set_shader_parameter("alpha_tex", _smoke_alpha_tex)
			smat.set_shader_parameter("has_alpha_tex", true)
			smat.set_shader_parameter("use_luma_alpha", false)
		else:
			smat.set_shader_parameter("has_alpha_tex", false)
			smat.set_shader_parameter("use_luma_alpha", true)
		smat.set_shader_parameter("tint_color", Color(0.90, 0.88, 0.84, 0.62))
		smat.set_shader_parameter("fade", 1.0)
		sm.material_override = smat
		sm.position = muzzle_pos + fwd * (0.18 + float(si) * 0.14)
		add_child(sm)
		_active.append({
			"node": sm, "mat": smat, "t": 0.0, "dur": 0.44 + float(si) * 0.12, "kind": "smoke",
			"vel": Vector3(randf_range(-0.4, 0.4), 0.72 + float(si) * 0.2, randf_range(-0.4, 0.4)) + fwd * (0.9 - float(si) * 0.2),
		})

	for hp in hit_positions:
		spawn_blood(hp)


func spawn_blood(pos: Vector3) -> void:
	for _i in range(5):
		var m := MeshInstance3D.new()
		var sm := SphereMesh.new()
		sm.radius = randf_range(0.04, 0.08)
		sm.height = sm.radius * 2.0
		m.mesh = sm
		m.material_override = _blood_mat
		m.position = pos + Vector3(randf_range(-0.15, 0.15), randf_range(0.4, 1.1), randf_range(-0.15, 0.15))
		add_child(m)
		_active.append({
			"node": m, "t": 0.0, "dur": 0.35, "kind": "particle",
			"vel": Vector3(randf_range(-2.2, 2.2), randf_range(1.0, 2.6), randf_range(-2.2, 2.2)),
		})


func spawn_debris(pos: Vector3, col: Color = Color(0.65, 0.52, 0.34)) -> void:
	var mat := StandardMaterial3D.new()
	mat.albedo_color = col
	mat.roughness = 0.9
	for _i in range(4):
		var m := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3.ONE * randf_range(0.06, 0.12)
		m.mesh = bm
		m.material_override = mat
		m.position = pos + Vector3(randf_range(-0.2, 0.2), randf_range(0.2, 0.8), randf_range(-0.2, 0.2))
		add_child(m)
		_active.append({
			"node": m, "t": 0.0, "dur": 0.42, "kind": "particle",
			"vel": Vector3(randf_range(-2.4, 2.4), randf_range(1.5, 3.0), randf_range(-2.4, 2.4)),
		})


func spawn_aoe_ring(pos: Vector3, radius: float, duration: float, col: Color = Color(0.88, 0.16, 0.12, 0.42)) -> void:
	var m := MeshInstance3D.new()
	var cm := CylinderMesh.new()
	cm.top_radius = radius
	cm.bottom_radius = radius
	cm.height = 0.04
	m.mesh = cm
	var mat := StandardMaterial3D.new()
	mat.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	mat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	mat.albedo_color = col
	m.material_override = mat
	m.position = Vector3(pos.x, 0.05, pos.z)
	add_child(m)
	_active.append({"node": m, "t": 0.0, "dur": duration, "kind": "aoe"})


func _process(delta: float) -> void:
	var i := _active.size() - 1
	while i >= 0:
		var e := _active[i]
		e["t"] = float(e["t"]) + delta
		var t := float(e["t"])
		var dur := float(e["dur"])
		var node := e["node"] as Node3D
		if not is_instance_valid(node) or t >= dur:
			if is_instance_valid(node):
				node.queue_free()
			_active.remove_at(i)
			i -= 1
			continue
		var frac := t / maxf(0.001, dur)
		var kind := str(e["kind"])
		if kind == "tracer":
			node.position = (e["start"] as Vector3).lerp(e["end"] as Vector3, frac)
		elif kind == "smoke":
			node.position += (e["vel"] as Vector3) * delta
			var s := 1.0 + frac * 1.55
			node.scale = Vector3(s, s, s)
			var smat: Variant = e.get("mat", null)
			if smat is ShaderMaterial:
				(smat as ShaderMaterial).set_shader_parameter("fade", maxf(0.0, 1.0 - frac * frac))
		elif kind == "shell":
			var v := e["vel"] as Vector3
			v.y -= 9.8 * delta
			node.position += v * delta
			if node.position.y < 0.03:
				node.position.y = 0.03
				v.y = absf(v.y) * 0.38
				v.x *= 0.6
				v.z *= 0.6
			e["vel"] = v
			node.rotation += (e["spin"] as Vector3) * delta
		elif kind == "particle":
			var v2 := e["vel"] as Vector3
			v2.y -= 9.2 * delta
			node.position += v2 * delta
			e["vel"] = v2
			var sc2 := maxf(0.1, 1.0 - frac)
			node.scale = Vector3(sc2, sc2, sc2)
		elif kind == "aoe":
			var pulse := 0.92 + 0.08 * sin(t * 14.0)
			node.scale = Vector3(pulse, 1.0, pulse)
		i -= 1
