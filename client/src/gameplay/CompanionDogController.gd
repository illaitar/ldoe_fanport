class_name CompanionDogController
extends CharacterBody3D

# Verified IL2CPP RVAs (LDoE 1.55.2 libil2cpp.so):
#   DogsModel::SpawnDog                          RVA 0x5CAD534
#   DogWeaponAttackLocationAction::GetWeaponDamage RVA 0x454B59C
#   DogWeaponAttackLocationAction::HitAttackSelfReward RVA 0x454B5F8
#   DogEnergyCalculator::GetEnergyByEquip        RVA 0x5CAB564
#   DogEnergyCalculator::GetEnergyDecrease       RVA 0x5CAAE70
#   CompanionState::GetStamina                   RVA 0x44EE5B4
#   CompanionState::SpendStamina                 RVA 0x44EE8E8
#   CompanionState::RestoreStamina               RVA 0x44EE848
#   CompanionBody::SyncStealth                   RVA 0x6089338

signal bite_landed(target: Node3D, damage: int, stamina_left: float)
signal stamina_changed(stamina: float, max_stamina: float, exhausted: bool)
signal tf_crate_fetched(crate_id: String, items: Array)
signal state_changed(new_state: int)

enum DogState { FOLLOW, CHASE, ATTACK, REST, FETCH_CRATE }

const FOLLOW_DIST: float = 2.0
const FOLLOW_STOP_DIST: float = 1.65
const TELEPORT_DIST: float = 16.0
const ENGAGE_RADIUS: float = 9.0
const ATTACK_RANGE: float = 1.55
const ATTACK_COOLDOWN: float = 0.95
const RUN_SPEED: float = 5.4
const WALK_SPEED: float = 2.9

const MAX_STAMINA: float = 100.0
const STAMINA_PER_BITE: float = 5.0
const STAMINA_PER_FETCH: float = 10.0
const REST_REGEN_PER_SEC: float = 8.0
const PASSIVE_REGEN_PER_SEC: float = 2.5
const REST_RESUME_THRESHOLD: float = 35.0
const TREAT_STAMINA_RESTORE: float = 60.0
const MEAT_STAMINA_RESTORE: float = 30.0

const _Kennel := preload("res://src/gameplay/DogKennelSystem.gd")

var dog_id: String = ""
var dog_name: String = "Верный друг"
var breed: String = "shepherd"
var dog_rank: int = 4
var dog_state: DogState = DogState.FOLLOW

var stamina: float = MAX_STAMINA
var max_stamina: float = MAX_STAMINA
var is_exhausted: bool = false
var used_apk_mesh: bool = false
var mesh_name_loaded: String = ""

var player_ref: PlayerController = null
var kennel_ref: _Kennel = null
var nav_grid: NavGrid = null
var vfx_pool: VfxPool = null
var current_target: Node3D = null

var _visual_root: Node3D = null
var _dog_anim: AnimationPlayer = null
var _cur_anim: String = ""
var _attack_cd: float = 0.0
var _gait_phase: float = 0.0
var _bark_cd: float = 0.0
var _path: PackedVector3Array = PackedVector3Array()
var _repath_t: float = 0.0
var _pending_fetch: Dictionary = {}
var _opened_tf_crates: Dictionary = {}


func setup(
	dog_data: Dictionary,
	p_player: PlayerController,
	p_kennel: _Kennel = null,
	p_nav: NavGrid = null,
	p_vfx: VfxPool = null
) -> void:
	dog_id = str(dog_data.get("id", "tf_dog"))
	dog_name = str(dog_data.get("name", "Верный друг"))
	var br := str(dog_data.get("breed", "shepherd"))
	breed = br if _Kennel.BREEDS.has(br) else "shepherd"
	dog_rank = clampi(int(dog_data.get("rank", 4)), 1, 4)

	player_ref = p_player
	kennel_ref = p_kennel
	nav_grid = p_nav
	vfx_pool = p_vfx

	name = "CompanionDog_" + dog_id
	physics_interpolation_mode = Node.PHYSICS_INTERPOLATION_MODE_OFF
	collision_layer = 0
	collision_mask = 1 | 2

	var col := CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.28
	cap.height = 0.80
	col.shape = cap
	col.position = Vector3(0.0, 0.40, 0.0)
	add_child(col)

	_build_visual()
	add_to_group("companion_dogs")

	if is_instance_valid(player_ref):
		global_position = player_ref.global_position + Vector3(-FOLLOW_DIST, 0.0, 0.0)

	var bdef := _Kennel.BREEDS[breed] as Dictionary
	AudioHub.play_sfx(str(bdef.get("bark_sfx", "sounds_dog_bark1")), -5.0)


func _build_visual() -> void:
	if _visual_root != null:
		return
	_visual_root = Node3D.new()
	_visual_root.name = "DogVisual"
	add_child(_visual_root)

	var bdef := _Kennel.BREEDS[breed] as Dictionary
	var mname := str(bdef.get("adult_mesh", "shepherd_1"))
	var tex_name := str(bdef.get("adult_tex", "dog_black_brown"))
	var mat_name := str(bdef.get("adult_mat", "dog"))

	# Prefer animated 41-bone APK Dog rig with real Generic clips (idle/walk/run/attack/sit/rest)
	var built_dog := RigBuilder.build_rig("dog", true)
	if not built_dog.is_empty():
		used_apk_mesh = true
		mesh_name_loaded = "shepherd_1"
		var rroot := built_dog["root"] as Node3D
		_visual_root.add_child(rroot)
		_dog_anim = built_dog.get("anim_player", null) as AnimationPlayer
		var override_mat: Material = MaterialFactory.make_character_material(tex_name)
		if override_mat != null:
			var parts_d: Dictionary = built_dog.get("parts", {}) as Dictionary
			for pk in parts_d.keys():
				var pmi := parts_d[pk] as MeshInstance3D
				if pmi != null and pmi.mesh != null:
					for si in range(pmi.mesh.get_surface_count()):
						pmi.set_surface_override_material(si, override_mat)
		_play_dog_anim("idle")
		return

	var apk_mesh := AssetRegistry.get_mesh(mname)
	if apk_mesh == null:
		apk_mesh = AssetRegistry.get_mesh("shepherd_1")
		if apk_mesh != null:
			mname = "shepherd_1"

	if apk_mesh != null:
		used_apk_mesh = true
		mesh_name_loaded = mname
		var mi := MeshInstance3D.new()
		mi.name = "DogApkMesh"
		mi.mesh = apk_mesh
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		var mat: Material = MaterialFactory.make_character_material(tex_name)
		if mat == null:
			mat = MaterialFactory.get_material(mat_name)
		if mat != null:
			for si in range(apk_mesh.get_surface_count()):
				mi.set_surface_override_material(si, mat)
		_visual_root.add_child(mi)
		return

	used_apk_mesh = false
	mesh_name_loaded = ""
	var fallback := MeshInstance3D.new()
	var bm := BoxMesh.new()
	bm.size = Vector3(0.36, 0.46, 0.86)
	fallback.mesh = bm
	fallback.position = Vector3(0.0, 0.36, 0.0)
	var fmat := StandardMaterial3D.new()
	fmat.albedo_color = Color(0.55, 0.42, 0.28)
	fallback.material_override = fmat
	_visual_root.add_child(fallback)


func compute_bite_damage() -> int:
	var bdef := _Kennel.BREEDS.get(breed, _Kennel.BREEDS["shepherd"]) as Dictionary
	var base_dmg := float(bdef.get("base_bite_damage", 5)) + float((dog_rank - 1) * 2)
	var leader_bonus := kennel_ref.get_damage_bonus() if kennel_ref != null else 0.0
	return maxi(1, int(round(base_dmg * (1.0 + leader_bonus))))


func get_stamina_ratio() -> float:
	return clampf(stamina / maxf(1.0, max_stamina), 0.0, 1.0)


func spend_stamina(amount: float) -> void:
	if amount <= 0.0:
		return
	stamina = maxf(0.0, stamina - amount)
	if stamina <= 0.001:
		stamina = 0.0
		is_exhausted = true
		current_target = null
		_set_state(DogState.REST)
	stamina_changed.emit(stamina, max_stamina, is_exhausted)


func restore_stamina(amount: float) -> void:
	if amount <= 0.0:
		return
	stamina = minf(max_stamina, stamina + amount)
	if is_exhausted and stamina >= REST_RESUME_THRESHOLD:
		is_exhausted = false
		if dog_state == DogState.REST:
			_set_state(DogState.FOLLOW)
	stamina_changed.emit(stamina, max_stamina, is_exhausted)


func give_treat(inv: InventoryComp, item_id: String = "dog_treat") -> bool:
	if inv == null:
		return false
	var chosen := item_id
	if inv.count_item(chosen) <= 0:
		if chosen == "dog_treat" and inv.count_item("raw_meat") > 0:
			chosen = "raw_meat"
		else:
			return false
	inv.remove_item(chosen, 1)
	var gain := TREAT_STAMINA_RESTORE if chosen == "dog_treat" else MEAT_STAMINA_RESTORE
	stamina = minf(max_stamina, stamina + gain)
	is_exhausted = false
	if dog_state == DogState.REST:
		_set_state(DogState.FOLLOW)
	AudioHub.play_sfx("sounds_dog_chewing", -2.5)
	stamina_changed.emit(stamina, max_stamina, is_exhausted)
	EventBus.toast_requested.emit("%s получил угощение (+%d выносливости)!" % [dog_name, int(gain)])
	return true


func fetch_true_friend_crate(
	crate_id: String,
	crate_pos: Vector3,
	loot_items: Array[Dictionary],
	player_inv: InventoryComp,
	instant: bool = false
) -> Dictionary:
	if crate_id.is_empty() or _opened_tf_crates.has(crate_id):
		return {"ok": false, "reason": "Этот тайник уже обыскан.", "items": []}
	if is_exhausted or stamina < STAMINA_PER_FETCH:
		return {"ok": false, "reason": "Собака устала! Дайте лакомство или дождитесь отдыха.", "items": []}
	if instant:
		return _complete_fetch_crate(crate_id, loot_items, player_inv)
	_pending_fetch = {
		"crate_id": crate_id,
		"pos": crate_pos,
		"items": loot_items.duplicate(true),
		"inv": player_inv,
	}
	_set_state(DogState.FETCH_CRATE)
	AudioHub.play_sfx("sounds_dog_bark_once", -3.0)
	return {"ok": true, "queued": true, "items": []}


func is_tf_crate_opened(crate_id: String) -> bool:
	return _opened_tf_crates.has(crate_id)


func _complete_fetch_crate(crate_id: String, loot_items: Array, player_inv: InventoryComp) -> Dictionary:
	var collected: Array[Dictionary] = []
	for it_v in loot_items:
		if not (it_v is Dictionary):
			continue
		var it := (it_v as Dictionary).duplicate(true)
		var iid := str(it.get("item_id", ""))
		var cnt := int(it.get("count", 1))
		var dur := int(it.get("durability", -1))
		if player_inv != null and not iid.is_empty():
			var added := player_inv.add_item(iid, cnt, dur)
			if added > 0:
				it["count"] = added
				collected.append(it)
		else:
			collected.append(it)
	_opened_tf_crates[crate_id] = true
	_pending_fetch.clear()
	spend_stamina(STAMINA_PER_FETCH)
	AudioHub.play_sfx("sounds_dog_dig", -2.5)
	if not is_exhausted:
		_set_state(DogState.FOLLOW)
	tf_crate_fetched.emit(crate_id, collected)
	EventBus.toast_requested.emit("%s принёс добычу из тайника «Верный друг»!" % dog_name)
	return {"ok": true, "crate_id": crate_id, "items": collected}


func _set_state(next_state: DogState) -> void:
	if dog_state == next_state:
		return
	dog_state = next_state
	state_changed.emit(int(dog_state))


func _physics_process(delta: float) -> void:
	_attack_cd = maxf(0.0, _attack_cd - delta)
	_bark_cd = maxf(0.0, _bark_cd - delta)

	if not is_instance_valid(player_ref) or player_ref.state == PlayerController.State.DEAD:
		velocity = Vector3.ZERO
		_update_visual_pose(delta)
		return

	var dist_to_player := Vector2(player_ref.global_position.x - global_position.x, player_ref.global_position.z - global_position.z).length()
	if dist_to_player > TELEPORT_DIST and dog_state != DogState.FETCH_CRATE:
		global_position = player_ref.global_position + Vector3(-FOLLOW_DIST, 0.0, 0.0)
		velocity = Vector3.ZERO
		_path = PackedVector3Array()

	if dog_state == DogState.REST:
		velocity = Vector3.ZERO
		stamina = minf(max_stamina, stamina + REST_REGEN_PER_SEC * delta)
		stamina_changed.emit(stamina, max_stamina, is_exhausted)
		if stamina >= REST_RESUME_THRESHOLD:
			is_exhausted = false
			_set_state(DogState.FOLLOW)
		_update_visual_pose(delta)
		return

	if dog_state == DogState.FETCH_CRATE and not _pending_fetch.is_empty():
		var fpos := _pending_fetch["pos"] as Vector3
		var to_c := fpos - global_position
		to_c.y = 0.0
		if to_c.length() <= 1.45:
			var cid := str(_pending_fetch["crate_id"])
			var floot: Array = _pending_fetch["items"] as Array
			var finv := _pending_fetch["inv"] as InventoryComp
			_complete_fetch_crate(cid, floot, finv)
			velocity = Vector3.ZERO
		else:
			_move_toward_point(fpos, RUN_SPEED, delta)
		_update_visual_pose(delta)
		return

	# SyncStealth (RVA 0x6089338): hold quiet follow while player sneaks without active enemy target
	var tgt := _resolve_combat_target()
	if is_instance_valid(tgt) and not is_exhausted and stamina >= STAMINA_PER_BITE:
		current_target = tgt
		var to_e := tgt.global_position - global_position
		to_e.y = 0.0
		var edist := to_e.length()
		if edist <= ATTACK_RANGE:
			_set_state(DogState.ATTACK)
			velocity = Vector3.ZERO
			if to_e.length_squared() > 0.001:
				rotation.y = lerp_angle(rotation.y, atan2(to_e.x, to_e.z), minf(1.0, 14.0 * delta))
			if _attack_cd <= 0.0:
				_perform_bite(tgt)
		else:
			_set_state(DogState.CHASE)
			_move_toward_point(tgt.global_position, RUN_SPEED, delta)
	else:
		current_target = null
		_set_state(DogState.FOLLOW)
		if stamina < max_stamina:
			stamina = minf(max_stamina, stamina + PASSIVE_REGEN_PER_SEC * delta)
		if dist_to_player > FOLLOW_DIST:
			var spd := RUN_SPEED if dist_to_player > FOLLOW_DIST + 1.8 else WALK_SPEED
			_move_toward_point(player_ref.global_position, spd, delta)
		elif dist_to_player > FOLLOW_STOP_DIST:
			_move_toward_point(player_ref.global_position, WALK_SPEED * 0.7, delta)
		else:
			velocity = Vector3.ZERO

	_update_visual_pose(delta)


func _resolve_combat_target() -> Node3D:
	if is_instance_valid(player_ref.current_enemy_target):
		var pt := player_ref.current_enemy_target
		if pt.has_method("is_alive_enemy") and bool(pt.call("is_alive_enemy")):
			var pd := Vector2(pt.global_position.x - player_ref.global_position.x, pt.global_position.z - player_ref.global_position.z).length()
			if pd <= ENGAGE_RADIUS + 2.5:
				return pt
	if player_ref.is_sneaking:
		return null
	var best: Node3D = null
	var best_d := ENGAGE_RADIUS
	if get_tree() == null:
		return null
	for n in get_tree().get_nodes_in_group("enemies"):
		if not (n is Node3D):
			continue
		var en := n as Node3D
		if not en.has_method("is_alive_enemy") or not bool(en.call("is_alive_enemy")):
			continue
		var d := Vector2(en.global_position.x - player_ref.global_position.x, en.global_position.z - player_ref.global_position.z).length()
		if d < best_d:
			best_d = d
			best = en
	return best


func _perform_bite(target: Node3D) -> void:
	_attack_cd = ATTACK_COOLDOWN
	var dmg := compute_bite_damage()
	var dealt := dmg
	if target.has_method("receive_damage"):
		dealt = int(target.call("receive_damage", dmg, false, self))
	elif target.has_method("take_damage"):
		dealt = int(target.call("take_damage", dmg, false, self))
	EventBus.damage_dealt.emit(target, dealt, false, target.global_position)
	if vfx_pool != null:
		vfx_pool.spawn_blood(target.global_position)
	AudioHub.play_sfx("sounds_dog_attack", -3.0, randf_range(0.94, 1.08))
	if _bark_cd <= 0.0:
		_bark_cd = 4.5
		var bdef := _Kennel.BREEDS[breed] as Dictionary
		AudioHub.play_sfx(str(bdef.get("bark_sfx", "sounds_dog_bark1")), -6.0)
	spend_stamina(STAMINA_PER_BITE)
	bite_landed.emit(target, dealt, stamina)


func _move_toward_point(goal: Vector3, speed: float, delta: float) -> void:
	var wp := goal
	if nav_grid != null:
		_repath_t -= delta
		if _repath_t <= 0.0:
			_repath_t = 0.30
			_path = nav_grid.find_path(global_position, goal)
		if not _path.is_empty():
			while _path.size() > 1 and Vector2(_path[0].x - global_position.x, _path[0].z - global_position.z).length() < 0.45:
				_path.remove_at(0)
			wp = _path[0]

	var dir := wp - global_position
	dir.y = 0.0
	if dir.length_squared() > 0.002:
		dir = dir.normalized()
		velocity = dir * speed
		move_and_slide()
		global_position.y = 0.0
		rotation.y = lerp_angle(rotation.y, atan2(dir.x, dir.z), minf(1.0, 14.0 * delta))
	else:
		velocity = Vector3.ZERO


func _play_dog_anim(want: String) -> void:
	if _dog_anim == null:
		return
	var clip := want if _dog_anim.has_animation(want) else ("idle" if _dog_anim.has_animation("idle") else "")
	if clip.is_empty():
		return
	if _cur_anim != clip or not _dog_anim.is_playing():
		_cur_anim = clip
		_dog_anim.play(clip, 0.12)


func _update_visual_pose(delta: float) -> void:
	if _visual_root == null:
		return
	if _dog_anim != null:
		var spd_r := Vector2(velocity.x, velocity.z).length()
		if dog_state == DogState.REST:
			_play_dog_anim("rest")
		elif dog_state == DogState.ATTACK:
			_play_dog_anim("attack")
		elif spd_r >= 3.8:
			_play_dog_anim("run")
		elif spd_r > 0.25:
			_play_dog_anim("walk")
		else:
			_play_dog_anim("idle")
		return
	if dog_state == DogState.REST:
		_visual_root.position.y = lerpf(_visual_root.position.y, -0.14, minf(1.0, 8.0 * delta))
		_visual_root.rotation_degrees.x = lerpf(_visual_root.rotation_degrees.x, 0.0, minf(1.0, 8.0 * delta))
		return
	var spd := Vector2(velocity.x, velocity.z).length()
	if spd > 0.25:
		var freq := 14.0 if spd >= 4.0 else 8.5
		_gait_phase += delta * freq
		_visual_root.position.y = absf(sin(_gait_phase)) * (0.10 if spd >= 4.0 else 0.04)
		_visual_root.rotation_degrees.x = sin(_gait_phase) * (5.0 if spd >= 4.0 else 2.0)
	else:
		_visual_root.position.y = lerpf(_visual_root.position.y, 0.0, minf(1.0, 10.0 * delta))
		_visual_root.rotation_degrees.x = lerpf(_visual_root.rotation_degrees.x, 0.0, minf(1.0, 10.0 * delta))


static func spawn_tf_locked_crate(
	parent: Node3D,
	crate_id: String,
	pos: Vector3,
	loot_items: Array[Dictionary],
	label: String = "Тайник «Верный друг»"
) -> Node3D:
	var root := Node3D.new()
	root.name = "TrueFriendCrate_" + crate_id
	root.position = pos
	root.set_meta("crate_id", crate_id)
	root.set_meta("loot_items", loot_items.duplicate(true))

	var cm := AssetRegistry.get_mesh("swamp_chest_box")
	if cm != null:
		var mi := MeshInstance3D.new()
		mi.mesh = cm
		mi.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_ON
		var mat := MaterialFactory.make_prop_material("swamp_chest_box")
		if mat != null:
			for si in range(cm.get_surface_count()):
				mi.set_surface_override_material(si, mat)
		root.add_child(mi)
	else:
		var box := MeshInstance3D.new()
		var bm := BoxMesh.new()
		bm.size = Vector3(0.95, 0.65, 0.72)
		box.mesh = bm
		box.position = Vector3(0.0, 0.32, 0.0)
		root.add_child(box)

	var ic := InteractableComp.new()
	ic.interact_id = "tf_crate_" + crate_id
	ic.interact_kind = "true_friend_crate"
	ic.display_name = label
	ic.radius = 2.6
	ic.ring_radius = 1.0
	ic.add_to_group("interactables")
	root.add_child(ic)
	ic.interacted.connect(func(actor: Node3D) -> void:
		if not (actor is PlayerController):
			return
		var pc := actor as PlayerController
		var dog_node := root.get_tree().get_first_node_in_group("companion_dogs")
		if dog_node == null or not (dog_node is CompanionDogController):
			EventBus.toast_requested.emit("Для этого тайника нужен активный компаньон с навыком «Верный друг»!")
			return
		var dog := dog_node as CompanionDogController
		if dog.is_tf_crate_opened(crate_id):
			EventBus.toast_requested.emit("Тайник уже пуст.")
			return
		var res := dog.fetch_true_friend_crate(crate_id, root.global_position, loot_items, pc.inventory, false)
		if not bool(res.get("ok", false)):
			EventBus.toast_requested.emit(str(res.get("reason", "Собака не может достать ящик.")))
	)

	if parent != null:
		parent.add_child(root)
	return root
