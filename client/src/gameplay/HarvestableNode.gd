class_name HarvestableNode
extends StaticBody3D
## World resource node powered by full compiled APK prefabs (Resource + Remains + exact Obstacle collider).

var resource_kind: String = "tree"  # tree, oak, rock, iron, copper, berry, fiber, wood, stone, mushroom
var prefab_id: String = "pine_tree"
var required_tool: String = ""      # "", "hatchet", "pickaxe"
var required_tool_tier: int = 1     # 1=Stone/Iron, 2=Iron only (oak, maple, copper)
var yield_item: String = "wood_log"
var yield_per_hit: int = 1
var hits_left: int = 3
var swing_time: float = 0.85
var depleted: bool = false

var _visual_root: Node3D = null
var _resource_meshes: Array[Node3D] = []
var _remains_meshes: Array[Node3D] = []
var _interact: InteractableComp = null
var _vfx: VfxPool = null


static func default_prefab_for_kind(kind: String) -> String:
	match kind:
		"tree": return "pine_tree"
		"oak": return "oak_tree"
		"maple": return "maple_tree"
		"rock": return "limestone_rock"
		"iron": return "iron_ore"
		"copper": return "copper_ore"
		"berry": return "berry_bush"
		"fiber": return "fiber_plant"
		"wood": return "wood_pickup"
		"stone": return "stone_pickup"
		"mushroom": return "mushroom"
	return "pine_tree"


func setup(kind: String, vfx: VfxPool, prefab_override: String = "") -> void:
	resource_kind = kind
	_vfx = vfx
	collision_layer = 16 # Layer 5 = Interactable
	collision_mask = 0

	var disp := "Сосна"
	prefab_id = prefab_override if not prefab_override.is_empty() else default_prefab_for_kind(kind)
	match kind:
		"tree":
			required_tool = "hatchet"; required_tool_tier = 1; yield_item = "wood_log"; hits_left = 3; yield_per_hit = 1; swing_time = 0.85; disp = "Сосна"
		"oak", "maple":
			required_tool = "hatchet"; required_tool_tier = 2; yield_item = "oak_log"; hits_left = 4; yield_per_hit = 1; swing_time = 0.95; disp = "Дуб"
		"rock":
			required_tool = "pickaxe"; required_tool_tier = 1; yield_item = "stone"; hits_left = 3; yield_per_hit = 1; swing_time = 0.9; disp = "Известняк"
		"iron":
			required_tool = "pickaxe"; required_tool_tier = 1; yield_item = "iron_ore"; hits_left = 3; yield_per_hit = 1; swing_time = 0.95; disp = "Железная руда"
		"copper":
			required_tool = "pickaxe"; required_tool_tier = 2; yield_item = "copper_ore"; hits_left = 4; yield_per_hit = 1; swing_time = 1.0; disp = "Медная руда"
		"berry":
			required_tool = ""; yield_item = "berries"; hits_left = 1; yield_per_hit = 3; swing_time = 0.75; disp = "Куст ягод"
		"fiber":
			required_tool = ""; yield_item = "plant_fiber"; hits_left = 1; yield_per_hit = 2; swing_time = 0.55; disp = "Трава"
		"wood":
			required_tool = ""; yield_item = "wood_log"; hits_left = 1; yield_per_hit = 1; swing_time = 0.45; disp = "Бревно"
		"stone":
			required_tool = ""; yield_item = "stone"; hits_left = 1; yield_per_hit = 1; swing_time = 0.45; disp = "Известняк"
		"mushroom":
			required_tool = ""; yield_item = "food_mushroom_normal"; hits_left = 1; yield_per_hit = 2; swing_time = 0.55; disp = "Грибы"

	var meta := AssetRegistry.get_prefab_meta(prefab_id)
	var has_obstacle := meta.get("obstacle", null) is Dictionary

	# Full Unity prefab: ALL active children (Resource + Remains + decor) render together when intact.
	# On depletion, Unity ResourceObjectView hides ONLY Resource meshes, leaving Remains (stump/bush) intact!
	_visual_root = RigBuilder.build_prefab(prefab_id, true)
	add_child(_visual_root)
	# Directional soft ground shadow for low pickups (stones, mushrooms, fallen logs) aligned with outdoor sun!
	if kind in ["mushroom", "stone", "wood"]:
		var gsh := MeshInstance3D.new()
		gsh.name = "PickupContactShadow"
		var gq := QuadMesh.new()
		gq.size = Vector2(1.02, 0.72) if kind == "mushroom" else Vector2(0.96, 0.66)
		gsh.mesh = gq
		gsh.rotation_degrees = Vector3(-90.0, 20.0, 0.0)
		gsh.position = Vector3(0.24, 0.02, -0.09)
		gsh.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		var gcode := Shader.new()
		gcode.code = """shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
void fragment() {
	float d = length(UV - vec2(0.5));
	float a = smoothstep(0.49, 0.10, d);
	ALBEDO = vec3(0.05, 0.08, 0.06);
	ALPHA = a * a * 0.56;
}"""
		var gmat := ShaderMaterial.new()
		gmat.shader = gcode
		gsh.material_override = gmat
		_visual_root.add_child(gsh)
		if kind == "mushroom":
			for ch_m in _visual_root.get_children():
				if ch_m is MeshInstance3D and ch_m != gsh:
					var mi_m := ch_m as MeshInstance3D
					var ov := mi_m.get_surface_override_material(0)
					if ov is ShaderMaterial:
						var dup := (ov as ShaderMaterial).duplicate() as ShaderMaterial
						dup.set_shader_parameter("tint_color", Color(0.76, 0.70, 0.64, 1.0))
						mi_m.set_surface_override_material(0, dup)
	_resource_meshes.clear()
	_remains_meshes.clear()
	for ch in _visual_root.get_children():
		if ch is Node3D:
			var role := str(ch.get_meta("prefab_role", "resource"))
			if role == "remains":
				_remains_meshes.append(ch as Node3D)
			elif role == "resource":
				_resource_meshes.append(ch as Node3D)

	var col_r := 0.0
	var obs_cs := RigBuilder.build_prefab_obstacle(prefab_id)
	if obs_cs != null:
		collision_layer = 1 # Solid APK Obstacle collider (exact tree/rock CapsuleCollider)
		add_child(obs_cs)
		var obs_d: Dictionary = meta.get("obstacle", {}) as Dictionary
		col_r = float(obs_d.get("radius", 0.45))

	var irad := float(meta.get("interact_radius", 0.0))
	_interact = InteractableComp.new()
	_interact.interact_kind = "resource"
	_interact.display_name = disp
	_interact.radius = maxf(2.0, irad + 1.45)
	_interact.ring_radius = maxf(0.65, irad if irad > 0.1 else (col_r + 0.35))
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
	if not player.inventory.can_add_item(yield_item, 1):
		EventBus.toast_requested.emit("Инвентарь полон!")
		return false
	if not required_tool.is_empty():
		if not player.equipment.consume_tool_durability(required_tool, player.inventory, 1, required_tool_tier):
			var label := ("железный топор" if required_tool_tier >= 2 else "топор") if required_tool == "hatchet" else ("железная кирка" if required_tool_tier >= 2 else "кирка")
			EventBus.toast_requested.emit("Нужен %s!" % label)
			return false
	hits_left -= 1
	var drop_qty := yield_per_hit
	if WorldState.perks != null:
		if resource_kind in ["tree", "oak", "maple"] and randf() < WorldState.perks.get_wood_bonus_chance():
			drop_qty += 1
		elif resource_kind in ["rock", "iron", "copper"] and randf() < WorldState.perks.get_ore_bonus_chance():
			drop_qty += 1
	var added := player.inventory.add_item(yield_item, drop_qty)
	if added > 0:
		var def := ConfigDB.get_item(yield_item)
		EventBus.floating_delta_requested.emit("+%d %s" % [added, str(def.get("name", yield_item))], false)
		WorldState.add_xp(10)
		WorldState.notify_progression_event("harvest", yield_item, added)
	if _vfx != null:
		var col := Color(0.55, 0.38, 0.22) if resource_kind in ["tree", "oak", "maple", "wood"] else Color(0.65, 0.65, 0.62)
		_vfx.spawn_debris(global_position, col)
	AudioHub.play_sfx("audio_sounds_loot_wood" if resource_kind in ["tree", "oak", "maple", "wood"] else "sounds_loot_stone_wood_open", -4.0, randf_range(0.92, 1.08))

	# Subtle shake feedback on Resource meshes only (stump stays rooted!)
	if hits_left > 0:
		for rm in _resource_meshes:
			if is_instance_valid(rm):
				var tw := create_tween()
				tw.tween_property(rm, "rotation_degrees:z", 4.5, 0.06)
				tw.tween_property(rm, "rotation_degrees:z", 0.0, 0.08)

	if hits_left <= 0:
		depleted = true
		_interact.enabled = false
		for rm in _resource_meshes:
			if is_instance_valid(rm):
				rm.visible = false
		if _remains_meshes.is_empty():
			if _visual_root != null:
				_visual_root.visible = false
			collision_layer = 0
	return true
