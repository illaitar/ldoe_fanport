class_name RigBuilder
extends RefCounted
## Builds Godot 4.8 Skeleton3D + Skin + modular ASTC meshes + 120Hz AnimationPlayer
## directly from packs/anims.ldoepak (LAN1 + LMS1) and packs/scenes.ldoepak prefabs.

const LOOP_CLIPS := {
	"idle": true, "idle_unarmed": true, "walk": true, "run": true,
	"walk_free": true, "run_free": true, "sneak_idle": true, "sneak_walk": true,
	"loot": true, "chop": true, "mine": true, "gather_hands": true,
	"pistol_idle": true, "rifle_idle": true, "rifle_walk": true,
	"rifle_run": true, "pistol_walk": true, "pistol_run": true,
	"walk_1": true, "charge": true, "stun": true,
	"bike_stand": true, "idle_bike": true, "bike_forward_move": true,
	"bike_reverse_move": true, "bike_in_left_drift": true, "bike_in_right_drift": true,
	"boat_loop": true, "shotgun_idle": true,
	"eat": true, "sit": true, "rest": true,
}

# Weapon local grip offsets relative to R_arm_3_jnt hand socket (tuned 1-to-1 with LDOE survivor rig)
const WEAPON_OFFSETS := {
	"hatchet":      {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-102.0, 8.0, 0.0), "scale": 1.0},
	"pickaxe":      {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-102.0, 8.0, 0.0), "scale": 1.0},
	"spear":        {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-102.0, 10.0, 0.0), "scale": 1.0},
	"crowbar":      {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-102.0, 8.0, 0.0), "scale": 1.0},
	"baseball_bat": {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-102.0, 8.0, 0.0), "scale": 1.0},
	"machete":      {"pos": Vector3(-0.125, 0.012, 0.000), "rot": Vector3(-12.0, 10.0, 0.0), "scale": 1.0},
	"glock":        {"pos": Vector3(-0.173, 0.028, 0.006), "rot": Vector3(-2.1, -68.2, 128.0), "scale": 1.0, "muzzle": Vector3(0.0, 0.08, 0.24)},
	"ak47":         {"pos": Vector3(-0.172, 0.015, -0.010), "rot": Vector3(-16.0, -90.0, 114.0), "scale": 1.0, "muzzle": Vector3(0.0, 0.06, 0.72)},
	"m16":          {"pos": Vector3(-0.172, 0.015, -0.010), "rot": Vector3(-16.0, -90.0, 114.0), "scale": 1.0, "muzzle": Vector3(0.0, 0.06, 0.72)},
	"shotgun":      {"pos": Vector3(-0.172, 0.015, -0.010), "rot": Vector3(-16.0, -90.0, 114.0), "scale": 1.0, "muzzle": Vector3(0.0, 0.05, 0.65)},
}

static var _anim_lib_cache: Dictionary = {}  # rig_id -> AnimationLibrary
static var _part_mat_cache: Dictionary = {}  # key -> Material


static func build_rig(rig_id: String, cast_shadows: bool = true, ui_mode: bool = false, enable_xray: bool = true) -> Dictionary:
	# Riot Zombie's Zombie_Cut mesh bakes a flat horizontal shield; build base body from identical police_zombie mesh + attach single RiotShield3D!
	var spec_rig_id := "police_zombie" if rig_id == "riot_zombie" else rig_id
	var spec := AssetRegistry.get_rig_spec(spec_rig_id)
	if spec.is_empty() and spec_rig_id != rig_id:
		spec = AssetRegistry.get_rig_spec(rig_id)
		spec_rig_id = rig_id
	if spec.is_empty():
		return {}

	var root := Node3D.new()
	root.name = "Rig_" + rig_id

	var skel := Skeleton3D.new()
	skel.name = "Skeleton3D"
	root.add_child(skel)

	var bones: Array = spec.get("bones", [])
	var skin := Skin.new()
	for bi in range(bones.size()):
		var bd: Dictionary = bones[bi] as Dictionary
		skel.add_bone(str(bd.get("name", "b_%d" % bi)))
	for bi in range(bones.size()):
		var bd: Dictionary = bones[bi] as Dictionary
		var p := int(bd.get("parent", -1))
		if p >= 0 and p < bones.size():
			skel.set_bone_parent(bi, p)
		var pa: Array = bd.get("pos", [0.0, 0.0, 0.0])
		var qa: Array = bd.get("quat", [0.0, 0.0, 0.0, 1.0])
		var sa: Array = bd.get("scale", [1.0, 1.0, 1.0])
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		var rest := Transform3D(Basis(q).scaled(Vector3(float(sa[0]), float(sa[1]), float(sa[2]))), Vector3(float(pa[0]), float(pa[1]), float(pa[2])))
		skel.set_bone_rest(bi, rest)
		skel.set_bone_pose_position(bi, rest.origin)
		skel.set_bone_pose_rotation(bi, q)
		skel.set_bone_pose_scale(bi, Vector3(float(sa[0]), float(sa[1]), float(sa[2])))

		var ibm_a: Array = bd.get("ibm", [])
		if ibm_a.size() == 12:
			var ibm := Transform3D(
				Basis(
					Vector3(float(ibm_a[0]), float(ibm_a[1]), float(ibm_a[2])),
					Vector3(float(ibm_a[3]), float(ibm_a[4]), float(ibm_a[5])),
					Vector3(float(ibm_a[6]), float(ibm_a[7]), float(ibm_a[8]))
				),
				Vector3(float(ibm_a[9]), float(ibm_a[10]), float(ibm_a[11]))
			)
			skin.add_bind(bi, ibm)
		else:
			skin.add_bind(bi, Transform3D.IDENTITY)

	var part_nodes: Dictionary = {}
	for pt_v in (spec.get("parts", []) as Array):
		if not (pt_v is Dictionary):
			continue
		var pt := pt_v as Dictionary
		var pname := str(pt.get("name", "part"))
		var mesh := AssetRegistry.get_rig_mesh(str(pt.get("mesh_key", "")))
		if mesh == null:
			continue
		var mi := MeshInstance3D.new()
		mi.name = pname
		mi.mesh = mesh
		mi.skin = skin
		mi.visible = bool(pt.get("default_visible", true))
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		var mat: Material = null
		var mat_key := str(pt.get("mat_key", ""))
		if not mat_key.is_empty():
			mat = MaterialFactory.get_material(mat_key)
		if mat == null:
			var pt_tint: Variant = [1.24, 1.28, 1.34, 1.0] if rig_id == "riot_zombie" else pt.get("tint", null)
			mat = _get_part_material(str(pt.get("tex_key", "")), pt_tint, rig_id, pname, ui_mode, enable_xray)
		if mat != null:
			for s_i in range(mesh.get_surface_count()):
				mi.set_surface_override_material(s_i, mat)
		skel.add_child(mi)
		mi.skeleton = NodePath("..")
		part_nodes[pname] = mi

	# Hand weapon socket
	var hand_mount: Node3D = null
	var hand_bone := str(spec.get("hand_bone", ""))
	if not hand_bone.is_empty() and skel.find_bone(hand_bone) >= 0:
		var ba := BoneAttachment3D.new()
		ba.name = "HandAttach"
		ba.bone_name = hand_bone
		skel.add_child(ba)
		hand_mount = Node3D.new()
		hand_mount.name = "WeaponMount"
		ba.add_child(hand_mount)

	# 3D Backpack sockets on survivor spine (M_spine_3_jnt) — distinct authentic APK meshes/textures for all 3 tiers!
	if rig_id == "survivor" and skel.find_bone("M_spine_3_jnt") >= 0:
		var spine_idx := skel.find_bone("M_spine_3_jnt")
		var bpa := BoneAttachment3D.new()
		bpa.name = "BackAttach"
		bpa.bone_name = "M_spine_3_jnt"
		skel.add_child(bpa)
		var bp_rest_inv := skel.get_bone_global_rest(spine_idx).affine_inverse()
		var surv_parts := AssetRegistry.get_survivor_parts()
		var bp_specs := [
			["BackpackBasic", "5_Backpack_0_Naked_0", "ManNaked_Backpack_1", "naked_backpack"],
			["BackpackMilitary", "5_Backpack_1_Army0_0", "ManArmy0_Backpack", "army0_backpack"],
			["BackpackTactical", "5_Backpack_3_SWAT_0", "ManKevlar0_Backpack_1", "swat_backpack"],
		]
		for bs in bp_specs:
			var bnode_name := str(bs[0])
			var so_key := str(bs[1])
			var fb_mesh := str(bs[2])
			var fb_tex := str(bs[3])
			var so_e: Dictionary = surv_parts.get(so_key, {}) as Dictionary
			var bp_mesh := AssetRegistry.get_mesh(str(so_e.get("mesh", "")))
			if bp_mesh == null:
				bp_mesh = AssetRegistry.get_mesh(fb_mesh)
			if bp_mesh == null:
				bp_mesh = AssetRegistry.get_mesh("ManArmy0_Backpack")
			if bp_mesh == null:
				continue
			var bpmi := MeshInstance3D.new()
			bpmi.name = bnode_name
			bpmi.mesh = bp_mesh
			bpmi.transform = bp_rest_inv
			bpmi.visible = false
			bpmi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
			var bp_tex := str(so_e.get("tex", ""))
			if bp_tex.is_empty():
				bp_tex = fb_tex
			var bmat := MaterialFactory.make_character_material(bp_tex, Color.WHITE, Vector2(2.0, 2.0), Vector2(-1.0, -1.0), ui_mode)
			if not ui_mode and enable_xray and ResourceLoader.exists("res://shaders/ldoe_xray.gdshader"):
				var bxmat := ShaderMaterial.new()
				bxmat.shader = load("res://shaders/ldoe_xray.gdshader") as Shader
				bmat.next_pass = bxmat
			for si in range(bp_mesh.get_surface_count()):
				bpmi.set_surface_override_material(si, bmat)
			bpa.add_child(bpmi)
			part_nodes[bnode_name] = bpmi
		if part_nodes.has("BackpackMilitary"):
			part_nodes["Backpack3D"] = part_nodes["BackpackMilitary"]

	# Riot Zombie authentic hand-held vertical police riot shield (shield_2: 0.50m x 0.87m, convex POLICE front faces -Z)
	# Mounted via M_spine_3_jnt rest_inv so it stays 100% upright vertical in front of the outstretched left arm!
	if rig_id == "riot_zombie" and skel.find_bone("M_spine_3_jnt") >= 0:
		var sh_mesh := AssetRegistry.get_mesh("shield_2")
		if sh_mesh == null:
			sh_mesh = AssetRegistry.get_mesh("Shield")
		if sh_mesh != null:
			var r_spine_idx := skel.find_bone("M_spine_3_jnt")
			var r_spine_inv := skel.get_bone_global_rest(r_spine_idx).affine_inverse()
			var sba := BoneAttachment3D.new()
			sba.name = "ShieldAttach"
			sba.bone_name = "M_spine_3_jnt"
			skel.add_child(sba)
			var smi := MeshInstance3D.new()
			smi.name = "RiotShield3D"
			smi.mesh = sh_mesh
			var upright_front := Transform3D(
				Basis.from_euler(Vector3(deg_to_rad(-10.0), 0.0, 0.0)).scaled(Vector3(1.10, 1.10, 1.10)),
				Vector3(0.18, 0.96, 0.20)
			)
			smi.transform = r_spine_inv * upright_front
			smi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_DOUBLE_SIDED if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
			var smat := MaterialFactory.make_prop_material("Shield_Diffuse", "", Color(1.38, 1.42, 1.48), false)
			if smat == null:
				smat = MaterialFactory.get_material("Shield_Diffuse_Item")
			if smat != null:
				for si in range(sh_mesh.get_surface_count()):
					smi.set_surface_override_material(si, smat)
			sba.add_child(smi)
			part_nodes["RiotShield3D"] = smi

	# 120Hz smooth AnimationPlayer (PROCESS_IDLE prevents 60Hz stepped animation jitter!)
	var anim_player := AnimationPlayer.new()
	anim_player.name = "AnimPlayer"
	anim_player.callback_mode_process = AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_IDLE
	root.add_child(anim_player)
	var lib := _get_or_decode_library(spec_rig_id, spec)
	anim_player.add_animation_library("", lib)
	if anim_player.has_animation("idle"):
		anim_player.play("idle")

	return {
		"root": root,
		"skeleton": skel,
		"parts": part_nodes,
		"hand_mount": hand_mount,
		"anim_player": anim_player,
		"clips": lib.get_animation_list(),
	}


static func build_prefab(prefab_id: String, cast_shadows: bool = true) -> Node3D:
	var parts := AssetRegistry.get_prefab_spec(prefab_id)
	var root := Node3D.new()
	root.name = "Prefab_" + prefab_id
	for pt_v in parts:
		if not (pt_v is Dictionary):
			continue
		var pt := pt_v as Dictionary
		var mesh := AssetRegistry.get_mesh(str(pt.get("mesh", "")))
		if mesh == null:
			continue
		var mi := MeshInstance3D.new()
		mi.name = str(pt.get("name", "part"))
		mi.mesh = mesh
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_DOUBLE_SIDED if cast_shadows else GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		var mats: Array = pt.get("mats", [])
		if not mats.is_empty():
			for s_i in range(mesh.get_surface_count()):
				if s_i < mats.size():
					var m := MaterialFactory.get_material(str(mats[s_i]))
					if m != null:
						mi.set_surface_override_material(s_i, m)
		else:
			var tk := str(pt.get("tex", ""))
			var ak := str(pt.get("alpha_tex", ""))
			var mat: Material = null
			if not tk.is_empty():
				mat = _get_textured_prop_material(tk, ak, prefab_id)
			elif pt.has("color"):
				var ca: Array = pt["color"]
				var sm := StandardMaterial3D.new()
				sm.albedo_color = Color(float(ca[0]), float(ca[1]), float(ca[2]), float(ca[3]))
				sm.metallic = float(pt.get("metallic", 0.0))
				sm.roughness = float(pt.get("roughness", 0.7))
				mat = sm
			if mat != null:
				for s_i in range(mesh.get_surface_count()):
					mi.set_surface_override_material(s_i, mat)
		var pa: Array = pt.get("pos", [0.0, 0.0, 0.0])
		var qa: Array = pt.get("quat", [0.0, 0.0, 0.0, 1.0])
		var sa: Array = pt.get("scale", [1.0, 1.0, 1.0])
		var q := Quaternion(float(qa[0]), float(qa[1]), float(qa[2]), float(qa[3])).normalized()
		var pvec := Vector3(float(pa[0]), float(pa[1]), float(pa[2]))
		# Seat APK chest lids onto their exact measured rear hinge (instead of lying on y=0 floor!)
		var lname := mi.name.to_lower()
		if lname == "chest_small_top" and pvec.length_squared() < 0.001:
			mi.name = "Lid"
			pvec = Vector3(0.0, 0.48, -0.31)
		elif lname == "chest_medium_top" and pvec.length_squared() < 0.001:
			mi.name = "Lid"
			pvec = Vector3(0.0, 0.47, -0.30)
		elif lname == "chest_large_top" and pvec.length_squared() < 0.001:
			mi.name = "Lid"
			pvec = Vector3(0.0, 0.49, -0.33)
		mi.transform = Transform3D(Basis(q).scaled(Vector3(float(sa[0]), float(sa[1]), float(sa[2]))), pvec)
		mi.set_meta("prefab_role", str(pt.get("role", "mesh")))
		root.add_child(mi)
	return root


static func build_prefab_obstacle(prefab_id: String) -> CollisionShape3D:
	var meta := AssetRegistry.get_prefab_meta(prefab_id)
	var obs_v: Variant = meta.get("obstacle", null)
	if not (obs_v is Dictionary):
		return null
	var obs := obs_v as Dictionary
	var otype := str(obs.get("type", ""))
	var ca: Array = obs.get("center", [0.0, 0.0, 0.0])
	var cs := CollisionShape3D.new()
	cs.position = Vector3(float(ca[0]), float(ca[1]), float(ca[2]))
	if otype == "box":
		var sa: Array = obs.get("size", [1.0, 2.0, 1.0])
		var bs := BoxShape3D.new()
		bs.size = Vector3(float(sa[0]), float(sa[1]), float(sa[2]))
		cs.shape = bs
	elif otype == "capsule":
		var cyl := CylinderShape3D.new()
		cyl.radius = maxf(0.15, float(obs.get("radius", 0.35)))
		cyl.height = maxf(0.5, float(obs.get("height", 2.5)))
		cs.shape = cyl
	elif otype == "sphere":
		var sp := SphereShape3D.new()
		sp.radius = maxf(0.15, float(obs.get("radius", 0.4)))
		cs.shape = sp
	else:
		return null
	return cs


static func apply_survivor_outfit(parts: Dictionary, equip: Dictionary) -> void:
	# Hide all modular outfit meshes first
	for k in parts.keys():
		(parts[k] as Node3D).visible = false

	var head_id := str((equip.get("head", {}) as Dictionary).get("item_id", ""))
	var body_id := str((equip.get("torso", equip.get("body", {})) as Dictionary).get("item_id", ""))
	var legs_id := str((equip.get("legs", {}) as Dictionary).get("item_id", ""))
	var feet_id := str((equip.get("feet", {}) as Dictionary).get("item_id", ""))
	var full_cbrn := (body_id == "cbrn_suit")
	var full_rad := (body_id == "rad_suit")

	# Head
	if (head_id.begins_with("cbrn_") or (head_id.is_empty() and full_cbrn)) and parts.has("ManCbrn_Head"):
		(parts["ManCbrn_Head"] as Node3D).visible = true
	elif (head_id == "gas_mask" or head_id.begins_with("rad_") or (head_id.is_empty() and full_rad)) and parts.has("ManRad_Head"):
		(parts["ManRad_Head"] as Node3D).visible = true
	elif head_id.begins_with("swat_") and parts.has("ManSwat_Head"):
		(parts["ManSwat_Head"] as Node3D).visible = true
	elif head_id.begins_with("tactical_") and parts.has("ManTactical_Head"):
		(parts["ManTactical_Head"] as Node3D).visible = true
	elif head_id.begins_with("winter_") and parts.has("ManWinter_Head"):
		(parts["ManWinter_Head"] as Node3D).visible = true
	elif head_id.begins_with("thick_") and parts.has("ManSurvivor0_Head"):
		(parts["ManSurvivor0_Head"] as Node3D).visible = true
	elif (head_id.begins_with("rag_") or head_id.begins_with("army_") or head_id.begins_with("military_")) and parts.has("ManArmy0_Head"):
		(parts["ManArmy0_Head"] as Node3D).visible = true
	elif not head_id.is_empty() and parts.has("ManSurvivor0_Head"):
		(parts["ManSurvivor0_Head"] as Node3D).visible = true
	elif parts.has("ManNaked_Hair1"):
		(parts["ManNaked_Hair1"] as Node3D).visible = true

	# Torso
	if body_id.begins_with("cbrn_") and parts.has("ManCbrn_Torso"):
		(parts["ManCbrn_Torso"] as Node3D).visible = true
	elif body_id.begins_with("rad_") and parts.has("ManRad_Torso"):
		(parts["ManRad_Torso"] as Node3D).visible = true
	elif body_id.begins_with("swat_") and parts.has("ManSwat_Torso"):
		(parts["ManSwat_Torso"] as Node3D).visible = true
	elif body_id.begins_with("tactical_") and parts.has("ManTactical_Torso"):
		(parts["ManTactical_Torso"] as Node3D).visible = true
	elif body_id.begins_with("winter_") and parts.has("ManWinter_Torso"):
		(parts["ManWinter_Torso"] as Node3D).visible = true
	elif body_id.begins_with("thick_") and parts.has("ManSurvivor0_Torso"):
		(parts["ManSurvivor0_Torso"] as Node3D).visible = true
	elif body_id.begins_with("rag_") and parts.has("ManBasic0_Torso"):
		(parts["ManBasic0_Torso"] as Node3D).visible = true
	elif not body_id.is_empty() and parts.has("ManSurvivor0_Torso"):
		(parts["ManSurvivor0_Torso"] as Node3D).visible = true
	elif parts.has("ManNaked_Torso"):
		(parts["ManNaked_Torso"] as Node3D).visible = true

	# Legs
	if (legs_id.begins_with("cbrn_") or (legs_id.is_empty() and full_cbrn)) and parts.has("ManCbrn_Legs"):
		(parts["ManCbrn_Legs"] as Node3D).visible = true
	elif (legs_id.begins_with("rad_") or (legs_id.is_empty() and full_rad)) and parts.has("ManRad_Legs"):
		(parts["ManRad_Legs"] as Node3D).visible = true
	elif legs_id.begins_with("swat_") and parts.has("ManSwat_Legs"):
		(parts["ManSwat_Legs"] as Node3D).visible = true
	elif legs_id.begins_with("tactical_") and parts.has("ManTactical_Legs"):
		(parts["ManTactical_Legs"] as Node3D).visible = true
	elif legs_id.begins_with("winter_") and parts.has("ManWinter_Legs"):
		(parts["ManWinter_Legs"] as Node3D).visible = true
	elif legs_id.begins_with("thick_") and parts.has("ManSurvivor0_Legs"):
		(parts["ManSurvivor0_Legs"] as Node3D).visible = true
	elif legs_id.begins_with("rag_") and parts.has("ManBasic0_Legs"):
		(parts["ManBasic0_Legs"] as Node3D).visible = true
	elif not legs_id.is_empty() and parts.has("ManSurvivor0_Legs"):
		(parts["ManSurvivor0_Legs"] as Node3D).visible = true
	elif parts.has("ManNaked_Legs"):
		(parts["ManNaked_Legs"] as Node3D).visible = true

	# Feet
	if (feet_id.begins_with("cbrn_") or (feet_id.is_empty() and full_cbrn)) and parts.has("ManCbrn_Feet"):
		(parts["ManCbrn_Feet"] as Node3D).visible = true
	elif (feet_id.begins_with("rad_") or (feet_id.is_empty() and full_rad)) and parts.has("ManRad_Feet"):
		(parts["ManRad_Feet"] as Node3D).visible = true
	elif feet_id.begins_with("swat_") and parts.has("ManSwat_Feet"):
		(parts["ManSwat_Feet"] as Node3D).visible = true
	elif feet_id.begins_with("tactical_") and parts.has("ManTactical_Feet"):
		(parts["ManTactical_Feet"] as Node3D).visible = true
	elif feet_id.begins_with("winter_") and parts.has("ManWinter_Feet"):
		(parts["ManWinter_Feet"] as Node3D).visible = true
	elif feet_id.begins_with("thick_") and parts.has("ManSurvivor0_Feet"):
		(parts["ManSurvivor0_Feet"] as Node3D).visible = true
	elif feet_id.begins_with("rag_") and parts.has("ManBasic0_Feet"):
		(parts["ManBasic0_Feet"] as Node3D).visible = true
	elif not feet_id.is_empty() and parts.has("ManSurvivor0_Feet"):
		(parts["ManSurvivor0_Feet"] as Node3D).visible = true
	elif parts.has("ManNaked_Feet"):
		(parts["ManNaked_Feet"] as Node3D).visible = true

	# Distinct 3D Backpack mesh per tier (basic / military / tactical)
	var bp_id := str((equip.get("backpack", {}) as Dictionary).get("item_id", ""))
	if bp_id == "tactical_backpack" and parts.has("BackpackTactical"):
		(parts["BackpackTactical"] as Node3D).visible = true
	elif bp_id == "military_backpack" and parts.has("BackpackMilitary"):
		(parts["BackpackMilitary"] as Node3D).visible = true
	elif not bp_id.is_empty() and parts.has("BackpackBasic"):
		(parts["BackpackBasic"] as Node3D).visible = true
	elif not bp_id.is_empty() and parts.has("Backpack3D"):
		(parts["Backpack3D"] as Node3D).visible = true


static func attach_weapon(hand_mount: Node3D, prefab_id: String, enable_xray: bool = true) -> Marker3D:
	if hand_mount == null:
		return null
	for ch in hand_mount.get_children():
		ch.queue_free()
	if prefab_id.is_empty():
		return null
	var wnode := build_prefab(prefab_id, true)
	var cfg: Dictionary = WEAPON_OFFSETS.get(prefab_id, {"pos": Vector3.ZERO, "rot": Vector3(-80.0, 90.0, 0.0), "scale": 1.0})
	wnode.position = cfg.get("pos", Vector3.ZERO) as Vector3
	wnode.rotation_degrees = cfg.get("rot", Vector3(-80.0, 90.0, 0.0)) as Vector3
	var sc := float(cfg.get("scale", 1.0))
	wnode.scale = Vector3(sc, sc, sc)
	if enable_xray and ResourceLoader.exists("res://shaders/ldoe_xray.gdshader"):
		var xsh := load("res://shaders/ldoe_xray.gdshader") as Shader
		for ch in wnode.get_children():
			if ch is MeshInstance3D:
				var cmi := ch as MeshInstance3D
				for si in range(cmi.mesh.get_surface_count() if cmi.mesh != null else 0):
					var m := cmi.get_surface_override_material(si)
					if m != null:
						var dup := m.duplicate() as Material
						var xm := ShaderMaterial.new()
						xm.shader = xsh
						dup.next_pass = xm
						cmi.set_surface_override_material(si, dup)
	hand_mount.add_child(wnode)
	var muzzle := Marker3D.new()
	muzzle.name = "MuzzleTip"
	var mpos: Vector3 = cfg.get("muzzle", Vector3(0.0, 0.06, 0.4)) as Vector3
	if not cfg.has("muzzle"):
		var wa := AssetRegistry.get_weapon_assets()
		if wa.has(prefab_id):
			for mod_v in ((wa[prefab_id] as Dictionary).get("modules", []) as Array):
				for sfx_v in ((mod_v as Dictionary).get("sfxs", []) as Array):
					var sd := sfx_v as Dictionary
					if "muzzle" in str(sd.get("id", "")).to_lower() or int(sd.get("type", 0)) == 1:
						var pa: Array = sd.get("pos", [0.0, 0.06, 0.4]) as Array
						mpos = Vector3(-float(pa[0]), float(pa[1]), float(pa[2]))
						break
	muzzle.position = mpos
	wnode.add_child(muzzle)
	return muzzle


static func _get_part_material(tex_key: String, tint: Variant, rig_id: String = "", part_name: String = "", ui_mode: bool = false, enable_xray: bool = true) -> Material:
	var ck := tex_key + "|" + str(tint) + "|" + rig_id + "|" + part_name + "|" + ("ui" if ui_mode else ("wx" if enable_xray else "wnx"))
	if _part_mat_cache.has(ck):
		return _part_mat_cache[ck] as Material
	var uv_sc := Vector2.ONE
	var uv_off := Vector2.ZERO
	# Exact LDOE KMBaker 512x512 Character Atlas sub-rect transform (native Unity bottom-up UV space!)
	if rig_id in ["survivor", "trader_npc"]:
		var pl := part_name.to_lower()
		if "torso" in pl:
			uv_sc = Vector2(2.0, 1.333333)
			uv_off = Vector2(0.0, -0.333333)
		elif "head" in pl or "hair" in pl:
			uv_sc = Vector2(4.0, 4.0)
			uv_off = Vector2(0.0, 0.0)
		elif "feet" in pl:
			uv_sc = Vector2(4.0, 4.0)
			uv_off = Vector2(-1.0, 0.0)
		elif "legs" in pl:
			uv_sc = Vector2(2.0, 2.0)
			uv_off = Vector2(-1.0, 0.0)
		elif "backpack" in pl:
			uv_sc = Vector2(2.0, 2.0)
			uv_off = Vector2(-1.0, -1.0)
	var col := Color.WHITE
	if tint is Array and (tint as Array).size() >= 3 and not ("naked_legs" in part_name.to_lower()):
		var ta := tint as Array
		col = Color(float(ta[0]) / 255.0, float(ta[1]) / 255.0, float(ta[2]) / 255.0, 1.0).lerp(Color.WHITE, 0.45)
	var mat := MaterialFactory.make_character_material(tex_key, col, uv_sc, uv_off, ui_mode)
	if rig_id == "survivor" and not ui_mode and enable_xray and ResourceLoader.exists("res://shaders/ldoe_xray.gdshader"):
		var xmat := ShaderMaterial.new()
		xmat.shader = load("res://shaders/ldoe_xray.gdshader") as Shader
		mat.next_pass = xmat
	_part_mat_cache[ck] = mat
	return mat


static func _get_textured_prop_material(tex_key: String, alpha_key: String, prefab_id: String = "") -> Material:
	var ck := "prop|" + tex_key + "|" + alpha_key + "|" + prefab_id
	if _part_mat_cache.has(ck):
		return _part_mat_cache[ck] as Material
	var is_fol := prefab_id in ["pine_tree", "pine_tree_1", "pine_tree_3a", "maple_tree", "oak_tree", "berry_bush", "berry_bush_empty", "grass_tuft", "fiber_plant"]
	var mat := MaterialFactory.make_prop_material(tex_key, alpha_key, Color.WHITE, is_fol)
	_part_mat_cache[ck] = mat
	return mat


static func _get_or_decode_library(rig_id: String, spec: Dictionary) -> AnimationLibrary:
	if _anim_lib_cache.has(rig_id):
		return _anim_lib_cache[rig_id] as AnimationLibrary
	var lib := AnimationLibrary.new()
	var bones: Array = spec.get("bones", [])
	var clips: Dictionary = spec.get("clips", {})
	for clip_name in clips.keys():
		var blob := AssetRegistry.get_anim_blob(str(clips[clip_name]))
		var anim := _decode_lan1(blob, bones, LOOP_CLIPS.has(str(clip_name)))
		if anim != null:
			lib.add_animation(StringName(str(clip_name)), anim)
	_anim_lib_cache[rig_id] = lib
	return lib


static func _decode_lan1(blob: PackedByteArray, bones: Array, looping: bool) -> Animation:
	if blob.size() < 12:
		return null
	if blob[0] != 0x4C or blob[1] != 0x41 or blob[2] != 0x4E or blob[3] != 0x31: # "LAN1"
		return null
	var dur := blob.decode_float(4)
	var n_frames := blob.decode_u16(8)
	var n_tracks := blob.decode_u16(10)
	var pos := 12

	var times := PackedFloat32Array()
	times.resize(n_frames)
	for f in range(n_frames):
		times[f] = blob.decode_float(pos)
		pos += 4

	var anim := Animation.new()
	anim.length = maxf(dur, 0.05)
	anim.loop_mode = Animation.LOOP_LINEAR if looping else Animation.LOOP_NONE

	for _t in range(n_tracks):
		var bi := blob.decode_u16(pos)
		var flg := blob.decode_u8(pos + 2)
		pos += 3
		var bname := str((bones[bi] as Dictionary).get("name", "")) if bi < bones.size() else ""
		var tpath := NodePath("Skeleton3D:" + bname)
		if (flg & 1) != 0:
			var r_tid := anim.add_track(Animation.TYPE_ROTATION_3D)
			anim.track_set_path(r_tid, tpath)
			anim.track_set_interpolation_type(r_tid, Animation.INTERPOLATION_LINEAR)
			var prev_q := Quaternion.IDENTITY
			var has_prev := false
			for f in range(n_frames):
				var q := Quaternion(
					blob.decode_float(pos),
					blob.decode_float(pos + 4),
					blob.decode_float(pos + 8),
					blob.decode_float(pos + 12)
				).normalized()
				if has_prev and prev_q.dot(q) < 0.0:
					q = -q
				prev_q = q
				has_prev = true
				anim.rotation_track_insert_key(r_tid, times[f], q)
				pos += 16
		if (flg & 2) != 0:
			var p_tid := anim.add_track(Animation.TYPE_POSITION_3D)
			anim.track_set_path(p_tid, tpath)
			anim.track_set_interpolation_type(p_tid, Animation.INTERPOLATION_LINEAR)
			for f in range(n_frames):
				var v := Vector3(
					blob.decode_float(pos),
					blob.decode_float(pos + 4),
					blob.decode_float(pos + 8)
				)
				anim.position_track_insert_key(p_tid, times[f], v)
				pos += 12
	return anim
