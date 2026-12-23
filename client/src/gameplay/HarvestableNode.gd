class_name HarvestableNode
extends StaticBody3D
## World resource node (pine tree, limestone rock, iron ore, berry bush, fiber, ground wood).

var resource_kind: String = "tree"  # tree, rock, iron, berry, fiber, wood
var required_tool: String = ""      # "", "hatchet", "pickaxe"
var yield_item: String = "wood_log"
var yield_per_hit: int = 1
var hits_left: int = 3
var swing_time: float = 0.85
var depleted: bool = false

var _visual_full: Node3D = null
var _visual_empty: Node3D = null
var _interact: InteractableComp = null
var _vfx: VfxPool = null


func setup(kind: String, vfx: VfxPool) -> void:
	resource_kind = kind
	_vfx = vfx
	collision_layer = 16 # Layer 5 = Interactable
	collision_mask = 0

	var full_pref := "pine_tree"
	var empty_pref := ""
	var disp := "Сосна"
	var col_r := 0.45
	match kind:
		"tree":
			full_pref = "pine_tree"; empty_pref = "pine_stump"
			required_tool = "hatchet"; yield_item = "wood_log"; hits_left = 3; swing_time = 0.85; disp = "Сосна"; col_r = 0.45
		"rock":
			full_pref = "limestone_rock"
			required_tool = "pickaxe"; yield_item = "stone"; hits_left = 3; swing_time = 0.9; disp = "Известняк"; col_r = 0.65
		"iron":
			full_pref = "iron_ore"
			required_tool = "pickaxe"; yield_item = "iron_ore"; hits_left = 3; swing_time = 0.95; disp = "Железная руда"; col_r = 0.65
		"berry":
			full_pref = "berry_bush"; empty_pref = "berry_bush_empty"
			required_tool = ""; yield_item = "berries"; hits_left = 1; yield_per_hit = 3; swing_time = 0.75; disp = "Куст ягод"; col_r = 0.0
		"fiber":
			full_pref = "fiber_plant"
			required_tool = ""; yield_item = "fiber"; hits_left = 1; yield_per_hit = 2; swing_time = 0.55; disp = "Трава"; col_r = 0.0
		"wood":
			full_pref = "wood_pickup"
			required_tool = ""; yield_item = "wood_log"; hits_left = 1; yield_per_hit = 1; swing_time = 0.45; disp = "Бревно"; col_r = 0.0
		"mushroom":
			full_pref = ""
			required_tool = ""; yield_item = "food_mushroom_normal"; hits_left = 1; yield_per_hit = 2; swing_time = 0.55; disp = "Грибы"; col_r = 0.0

	if kind == "mushroom":
		_visual_full = Node3D.new()
		_visual_full.name = "MushroomPatch"
		var m_mesh := AssetRegistry.get_mesh("Mushroom_Body_Decor_01")
		var m_mat := MaterialFactory.make_prop_material("mushroom0")
		for mi_i in range(3):
			var mi := MeshInstance3D.new()
			if m_mesh != null:
				mi.mesh = m_mesh
				for si in range(m_mesh.get_surface_count()):
					mi.set_surface_override_material(si, m_mat)
				mi.scale = Vector3.ONE * (0.42 + float(mi_i) * 0.08)
			else:
				var cap := CylinderMesh.new()
				cap.top_radius = 0.14; cap.bottom_radius = 0.05; cap.height = 0.18
				mi.mesh = cap
				mi.material_override = m_mat
			var ang := float(mi_i) * TAU / 3.0
			mi.position = Vector3(cos(ang) * 0.22, 0.0, sin(ang) * 0.22)
			mi.rotation.y = ang
			_visual_full.add_child(mi)
		add_child(_visual_full)
	else:
		_visual_full = RigBuilder.build_prefab(full_pref, col_r > 0.0)
		add_child(_visual_full)
	if not empty_pref.is_empty():
		_visual_empty = RigBuilder.build_prefab(empty_pref, kind == "tree")
		# In APK tree prefabs (tree0.prefab), Remains (stump, y=0..0.54) stays active underneath Resource (trunk/canopy, y=0.515..7.59)!
		_visual_empty.visible = (kind == "tree")
		add_child(_visual_empty)

	if col_r > 0.0:
		collision_layer = 1 # Solid tree trunk / rock
		var cs := CollisionShape3D.new()
		var cyl := CylinderShape3D.new()
		cyl.radius = col_r
		cyl.height = 2.0
		cs.shape = cyl
		cs.position = Vector3(0.0, 1.0, 0.0)
		add_child(cs)

	_interact = InteractableComp.new()
	_interact.interact_kind = "resource"
	_interact.display_name = disp
	_interact.radius = 2.2
	_interact.ring_radius = maxf(0.75, col_r + 0.35)
	_interact.add_to_group("interactables")
	add_child(_interact)
	_interact.interacted.connect(func(actor: Node3D) -> void:
		if actor is PlayerController:
			(actor as PlayerController).start_harvest(self)
	)


func apply_hit(player: PlayerController) -> bool:
	if depleted:
		return false
	# Exact ResourceObjectModel.CheckUse (RVA 0x5C3E550): check inventory space BEFORE damaging node!
	if not player.inventory.can_add_item(yield_item, yield_per_hit):
		EventBus.toast_requested.emit("Инвентарь полон!")
		return false
	if not required_tool.is_empty():
		if not player.equipment.consume_tool_durability(required_tool, player.inventory, 1):
			var label := "топор" if required_tool == "hatchet" else "кирка"
			EventBus.toast_requested.emit("Нужен %s!" % label)
			return false
	hits_left -= 1
	var added := player.inventory.add_item(yield_item, yield_per_hit)
	if added > 0:
		var def := ConfigDB.get_item(yield_item)
		EventBus.floating_delta_requested.emit("+%d %s" % [added, str(def.get("name", yield_item))], false)
		WorldState.add_xp(10)
		WorldState.notify_progression_event("harvest", yield_item, added)
	if _vfx != null:
		var col := Color(0.55, 0.38, 0.22) if resource_kind == "tree" else Color(0.65, 0.65, 0.62)
		_vfx.spawn_debris(global_position, col)
	AudioHub.play_sfx("audio_sounds_loot_wood" if resource_kind == "tree" else "sounds_loot_stone_wood_open", -4.0, randf_range(0.92, 1.08))

	# Subtle shake feedback
	if _visual_full != null and hits_left > 0:
		var tw := create_tween()
		tw.tween_property(_visual_full, "rotation_degrees:z", 4.5, 0.06)
		tw.tween_property(_visual_full, "rotation_degrees:z", 0.0, 0.08)

	if hits_left <= 0:
		depleted = true
		_interact.enabled = false
		if _visual_empty != null:
			_visual_full.visible = false
			_visual_empty.visible = true
		else:
			_visual_full.visible = false
			collision_layer = 0
	return true
