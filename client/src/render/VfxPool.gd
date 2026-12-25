class_name VfxPool
extends Node3D
## Authentic LDOE 6-layer firearm VFX (MuzzleFlash2, MuzzleParticle1, short 44m/s tracer bolt,
## warm flash light, impact spark, bouncing APK brass shell), melee blood, debris & AoE telegraphs.

var _muzzle_mat: ShaderMaterial = null
var _smoke_shader: Shader = null
var _blood_decal_shader: Shader = null
var _telegraph_shader: Shader = null
var _smoke_tex: Texture2D = null
var _smoke_alpha_tex: Texture2D = null
var _blood_textures: Array[Texture2D] = []
var _tracer_mat: StandardMaterial3D = null
var _blood_mat: StandardMaterial3D = null
var _debris_mat: StandardMaterial3D = null
var _active: Array[Dictionary] = []


func _ready() -> void:
	name = "VfxPool"
	_init_materials()


func clear_all() -> void:
	for e in _active:
		var node: Variant = e.get("node", null)
		if node is Node and is_instance_valid(node):
			(node as Node).queue_free()
	_active.clear()


func _init_materials() -> void:
	_smoke_shader = load("res://shaders/ldoe_vfx_particle.gdshader") as Shader
	_blood_decal_shader = load("res://shaders/ldoe_blood_decal.gdshader") as Shader
	_telegraph_shader = load("res://shaders/ldoe_telegraph.gdshader") as Shader
	_blood_textures.clear()
	for bk in ["BloodTexture_1", "BloodTexture_2", "BloodTexture_3", "BloodTexture_4"]:
		var bt := AssetRegistry.get_texture(bk)
		if bt != null:
			_blood_textures.append(bt)

	# Warm fiery orange-gold muzzle flash (clean radial burst, zero green texture artifact!)
	_muzzle_mat = ShaderMaterial.new()
	_muzzle_mat.shader = _smoke_shader
	_muzzle_mat.set_shader_parameter("procedural_puff", true)
	_muzzle_mat.set_shader_parameter("tint_color", Color(1.0, 0.72, 0.20, 0.94))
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


func _make_smoke_material(tint: Color) -> ShaderMaterial:
	var smat := ShaderMaterial.new()
	smat.shader = _smoke_shader
	if _smoke_tex != null and _smoke_alpha_tex != null:
		smat.set_shader_parameter("procedural_puff", false)
		smat.set_shader_parameter("main_tex", _smoke_tex)
		smat.set_shader_parameter("alpha_tex", _smoke_alpha_tex)
		smat.set_shader_parameter("has_alpha_tex", true)
	else:
		smat.set_shader_parameter("procedural_puff", true)
	smat.set_shader_parameter("tint_color", tint)
	smat.set_shader_parameter("fade", 1.0)
	return smat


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

	# 4. Soft billowing smoke puffs rising from barrel (real APK Smoke + Smoke_Alpha textures)
	for si in range(2):
		var sm := MeshInstance3D.new()
		var sq := QuadMesh.new()
		var base_sz := 0.28 + float(si) * 0.08
		sq.size = Vector2(base_sz, base_sz)
		sm.mesh = sq
		var smat := _make_smoke_material(Color(0.88, 0.86, 0.82, 0.56))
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

	# 5 diverging buckshot pellet tracers across 26-deg cone (sleek staggered streaks!)
	for pi in range(5):
		var spread_deg := lerpf(-13.0, 13.0, float(pi) / 4.0) + randf_range(-1.5, 1.5)
		var pdir := fwd.rotated(Vector3.UP, deg_to_rad(spread_deg))
		var pdist := range_m * randf_range(0.75, 1.0)
		var start_off := 0.25 + float(pi % 3) * 0.28 + randf_range(0.0, 0.14)
		var start_p := muzzle_pos + pdir * start_off
		var end_p := muzzle_pos + pdir * pdist + Vector3(0.0, randf_range(-0.14, 0.08), 0.0)
		var bolt := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(0.015, 0.015, randf_range(0.32, 0.52))
		bolt.mesh = bm
		bolt.material_override = _tracer_mat
		bolt.position = start_p
		add_child(bolt)
		if absf(pdir.dot(Vector3.UP)) < 0.99:
			bolt.look_at(end_p, Vector3.UP)
		_active.append({
			"node": bolt, "t": 0.0, "dur": clampf(pdist / 42.0, 0.05, 0.16), "kind": "tracer",
			"start": start_p, "end": end_p,
		})

	# Crisp compact shotgun powder smoke wisps (zero giant blurry cotton blob)
	for si in range(3):
		var sm := MeshInstance3D.new()
		var sq := QuadMesh.new()
		var base_sz := 0.22 + float(si) * 0.09
		sq.size = Vector2(base_sz, base_sz)
		sm.mesh = sq
		var smat := ShaderMaterial.new()
		smat.shader = _smoke_shader
		smat.set_shader_parameter("procedural_puff", true)
		smat.set_shader_parameter("tint_color", Color(0.84, 0.82, 0.78, 0.44))
		smat.set_shader_parameter("fade", 1.0)
		sm.material_override = smat
		sm.position = muzzle_pos + fwd * (0.20 + float(si) * 0.16) + Vector3(0.0, 0.04 * float(si), 0.0)
		add_child(sm)
		_active.append({
			"node": sm, "mat": smat, "t": 0.0, "dur": 0.34 + float(si) * 0.08, "kind": "smoke",
			"vel": Vector3(randf_range(-0.3, 0.3), 0.55 + float(si) * 0.16, randf_range(-0.3, 0.3)) + fwd * (0.75 - float(si) * 0.18),
		})

	for hp in hit_positions:
		spawn_blood(hp)


func spawn_blood(pos: Vector3) -> void:
	# Crimson spray mist puffs + authentic APK BloodTexture_1..4 ground splatter decal (zero dark squares!)
	for i in range(4):
		var m := MeshInstance3D.new()
		var qm := QuadMesh.new()
		var sz := randf_range(0.15, 0.26)
		qm.size = Vector2(sz, sz)
		m.mesh = qm
		var bmat := ShaderMaterial.new()
		bmat.shader = _smoke_shader
		bmat.set_shader_parameter("procedural_puff", true)
		bmat.set_shader_parameter("tint_color", Color(0.68, 0.04, 0.04, 0.86))
		bmat.set_shader_parameter("fade", 1.0)
		m.material_override = bmat
		m.position = pos + Vector3(randf_range(-0.16, 0.16), randf_range(0.55, 1.05), randf_range(-0.16, 0.16))
		add_child(m)
		_active.append({
			"node": m, "mat": bmat, "t": 0.0, "dur": 0.26 + float(i) * 0.04, "kind": "smoke",
			"vel": Vector3(randf_range(-1.5, 1.5), randf_range(0.45, 1.15), randf_range(-1.5, 1.5)),
		})
	var puddle := MeshInstance3D.new()
	var pq := QuadMesh.new()
	var psz := randf_range(0.55, 0.88)
	pq.size = Vector2(psz, psz)
	puddle.mesh = pq
	puddle.rotation_degrees = Vector3(-90.0, randf_range(0.0, 360.0), 0.0)
	puddle.position = Vector3(pos.x + randf_range(-0.18, 0.18), 0.032, pos.z + randf_range(-0.18, 0.18))
	var pmat := ShaderMaterial.new()
	pmat.shader = _blood_decal_shader
	if not _blood_textures.is_empty():
		pmat.set_shader_parameter("blood_tex", _blood_textures[randi() % _blood_textures.size()])
		pmat.set_shader_parameter("has_tex", true)
	else:
		pmat.set_shader_parameter("has_tex", false)
	pmat.set_shader_parameter("tint_color", Color(0.32, 0.022, 0.022, 0.78))
	pmat.set_shader_parameter("fade", 1.0)
	puddle.material_override = pmat
	add_child(puddle)
	_active.append({"node": puddle, "mat": pmat, "t": 0.0, "dur": 4.5, "kind": "decal"})


func spawn_explosion(pos: Vector3, radius: float = 3.0) -> void:
	var fl := OmniLight3D.new()
	fl.light_color = Color(1.0, 0.58, 0.18)
	fl.light_energy = 6.5
	fl.omni_range = maxf(6.0, radius * 2.4)
	fl.position = Vector3(pos.x, 1.2, pos.z)
	add_child(fl)
	_active.append({"node": fl, "t": 0.0, "dur": 0.18, "kind": "light"})

	spawn_aoe_ring(pos, radius, 0.35, Color(1.0, 0.42, 0.10, 0.55))

	for i in range(6):
		var sm := MeshInstance3D.new()
		var sq := QuadMesh.new()
		var base_sz := randf_range(0.65, 1.15)
		sq.size = Vector2(base_sz, base_sz)
		sm.mesh = sq
		var is_fire := i < 3
		var smat := _make_smoke_material(Color(1.0, 0.56, 0.16, 0.88) if is_fire else Color(0.24, 0.22, 0.20, 0.72))
		sm.material_override = smat
		sm.position = Vector3(pos.x + randf_range(-0.5, 0.5), 0.35 + float(i) * 0.12, pos.z + randf_range(-0.5, 0.5))
		add_child(sm)
		_active.append({
			"node": sm, "mat": smat, "t": 0.0, "dur": (0.32 if is_fire else 0.72) + randf_range(0.0, 0.15), "kind": "smoke",
			"vel": Vector3(randf_range(-1.4, 1.4), randf_range(1.4, 2.8), randf_range(-1.4, 1.4)),
		})
	spawn_debris(pos, Color(0.88, 0.48, 0.18))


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


func _make_telegraph_mat(shape_mode: int, col: Color) -> ShaderMaterial:
	var smat := ShaderMaterial.new()
	smat.shader = _telegraph_shader
	smat.set_shader_parameter("shape_mode", shape_mode)
	smat.set_shader_parameter("base_color", Color(col.r, col.g, col.b, maxf(0.75, col.a)))
	smat.set_shader_parameter("border_color", Color(minf(1.0, col.r + 0.18), minf(1.0, col.g + 0.18), minf(1.0, col.b + 0.12), 0.96))
	smat.set_shader_parameter("fill_frac", 0.0)
	return smat


func spawn_aoe_ring(pos: Vector3, radius: float, duration: float, col: Color = Color(0.90, 0.16, 0.12, 0.85)) -> void:
	var m := MeshInstance3D.new()
	var qm := QuadMesh.new()
	qm.size = Vector2(radius * 2.0, radius * 2.0)
	m.mesh = qm
	m.rotation_degrees = Vector3(-90.0, 0.0, 0.0)
	var mat := _make_telegraph_mat(0, col)
	m.material_override = mat
	m.position = Vector3(pos.x, 0.05, pos.z)
	add_child(m)
	_active.append({"node": m, "mat": mat, "t": 0.0, "dur": duration, "kind": "aoe"})


func spawn_cone_telegraph(origin: Vector3, dir: Vector3, range_m: float, half_angle_deg: float, duration: float, col: Color = Color(0.92, 0.18, 0.12, 0.85)) -> void:
	var fwd := Vector3(dir.x, 0.0, dir.z)
	fwd = fwd.normalized() if fwd.length_squared() > 0.001 else Vector3.FORWARD
	var segs := 24
	var half_rad := deg_to_rad(clampf(half_angle_deg, 5.0, 85.0))
	var st := SurfaceTool.new()
	st.begin(Mesh.PRIMITIVE_TRIANGLES)
	for i in range(segs):
		var u0 := float(i) / float(segs)
		var u1 := float(i + 1) / float(segs)
		var a0 := lerpf(-half_rad, half_rad, u0)
		var a1 := lerpf(-half_rad, half_rad, u1)
		var p0 := Vector3(sin(a0) * range_m, 0.0, cos(a0) * range_m)
		var p1 := Vector3(sin(a1) * range_m, 0.0, cos(a1) * range_m)
		st.set_uv(Vector2((u0 + u1) * 0.5, 0.0))
		st.add_vertex(Vector3.ZERO)
		st.set_uv(Vector2(u1, 1.0))
		st.add_vertex(p1)
		st.set_uv(Vector2(u0, 1.0))
		st.add_vertex(p0)
	var mesh := st.commit()
	var m := MeshInstance3D.new()
	m.mesh = mesh
	var mat := _make_telegraph_mat(1, col)
	m.material_override = mat
	m.position = Vector3(origin.x, 0.06, origin.z) + fwd * 0.38
	m.rotation.y = atan2(fwd.x, fwd.z)
	add_child(m)
	_active.append({"node": m, "mat": mat, "t": 0.0, "dur": duration, "kind": "aoe"})


func spawn_line_telegraph(origin: Vector3, dir: Vector3, length_m: float, width_m: float, duration: float, col: Color = Color(0.94, 0.16, 0.12, 0.88)) -> void:
	var fwd := Vector3(dir.x, 0.0, dir.z)
	fwd = fwd.normalized() if fwd.length_squared() > 0.001 else Vector3.FORWARD
	var m := MeshInstance3D.new()
	var qm := QuadMesh.new()
	qm.size = Vector2(width_m, length_m)
	m.mesh = qm
	var mat := _make_telegraph_mat(2, col)
	m.material_override = mat
	m.position = Vector3(origin.x, 0.06, origin.z) + fwd * (0.35 + length_m * 0.5)
	m.rotation = Vector3(-PI * 0.5, atan2(fwd.x, fwd.z), 0.0)
	add_child(m)
	_active.append({"node": m, "mat": mat, "t": 0.0, "dur": duration, "kind": "aoe"})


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
			var tmat: Variant = e.get("mat", null)
			if tmat is ShaderMaterial:
				(tmat as ShaderMaterial).set_shader_parameter("fill_frac", clampf(frac, 0.0, 1.0))
		elif kind == "decal":
			var fade_v := clampf(1.0 - maxf(0.0, (frac - 0.65) / 0.35), 0.0, 1.0)
			var sh_mat: Variant = e.get("mat", null)
			if sh_mat is ShaderMaterial:
				(sh_mat as ShaderMaterial).set_shader_parameter("fade", fade_v)
			else:
				var dmat: Variant = e.get("std_mat", null)
				if dmat is StandardMaterial3D:
					var c := (dmat as StandardMaterial3D).albedo_color
					c.a = 0.58 * fade_v
					(dmat as StandardMaterial3D).albedo_color = c
		i -= 1
