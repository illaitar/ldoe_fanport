extends SceneTree
## Standalone headless verification suite for ChopperController and DragBoxCarrier.

var _passed: int = 0
var _failed: int = 0


func _check(cond: bool, label: String) -> void:
	if cond:
		_passed += 1
		print("  [PASS] ", label)
	else:
		_failed += 1
		printerr("  [FAIL] ", label)


func _initialize() -> void:
	call_deferred("_run_all")


func _step_physics(frames: int) -> void:
	for _i in range(frames):
		await physics_frame


func _run_all() -> void:
	var save_store := root.get_node("/root/SaveStore")
	var world_state := root.get_node("/root/WorldState")
	var asset_registry := root.get_node("/root/AssetRegistry")
	var input_hub := root.get_node("/root/InputHub")
	save_store.disabled_for_tests = true

	var chopper_script: GDScript = load("res://src/gameplay/ChopperController.gd")
	var dragbox_script: GDScript = load("res://src/gameplay/DragBoxCarrier.gd")
	var player_script: GDScript = load("res://src/gameplay/PlayerController.gd")
	var enemy_script: GDScript = load("res://src/gameplay/EnemyController.gd")
	var vfx_script: GDScript = load("res://src/render/VfxPool.gd")
	var nav_script: GDScript = load("res://src/ecs/NavGrid.gd")

	print("=== CHOPPER PHYSICS & DRAGBOX 3D VERIFICATION SUITE ===")

	var world := Node3D.new()
	world.name = "ChopperTestWorld"
	root.add_child(world)

	var floor_body := StaticBody3D.new()
	floor_body.collision_layer = 1
	floor_body.collision_mask = 0
	var floor_col := CollisionShape3D.new()
	var floor_box := BoxShape3D.new()
	floor_box.size = Vector3(120.0, 1.0, 120.0)
	floor_col.shape = floor_box
	floor_col.position = Vector3(0.0, -0.5, 0.0)
	floor_body.add_child(floor_col)
	world.add_child(floor_body)

	var vfx: Node3D = vfx_script.new()
	world.add_child(vfx)

	var nav: Variant = nav_script.new()
	nav.setup(Vector2(-35.0, -35.0), Vector2(35.0, 35.0), 0.5)

	var player: CharacterBody3D = player_script.new()
	world.add_child(player)
	player.vfx_pool = vfx
	player.nav_grid = nav
	player.global_position = Vector3(-2.5, 0.0, 0.0)
	player.inventory.set_capacity(20)
	player.inventory.add_item("wood_log", 15)
	player.inventory.add_item("stone", 10)
	player.inventory.add_item("gasoline", 5)

	var trunk_backing: Dictionary = {}
	var chopper: CharacterBody3D = chopper_script.new()
	world.add_child(chopper)
	chopper.setup(vfx, trunk_backing, 4)
	chopper.global_position = Vector3(0.0, 0.0, 0.0)
	await _step_physics(2)

	# 1. Chopper construction, real APK mesh & verified audio keys
	_check(chopper.mesh_name_loaded in ["Khaki", "Army"], "Chopper loaded real APK mesh (%s)" % chopper.mesh_name_loaded)
	var mesh_verts := 0
	if chopper.chassis_mesh != null and chopper.chassis_mesh.mesh != null and chopper.chassis_mesh.mesh.get_surface_count() > 0:
		var arrays: Array = chopper.chassis_mesh.mesh.surface_get_arrays(0)
		mesh_verts = (arrays[Mesh.ARRAY_VERTEX] as PackedVector3Array).size()
	_check(mesh_verts > 1000, "Chopper APK mesh has >1000 vertices (%d)" % mesh_verts)
	_check(chopper.seat_interact != null and chopper.seat_interact.is_in_group("interactables"), "Driver seat InteractableComp registered")
	_check(chopper.trunk_interact != null and chopper.trunk_interact.is_in_group("interactables"), "Rear trunk InteractableComp registered")

	var aud_ok := true
	for akey in [
		chopper_script.SFX_START_ENGINE,
		chopper_script.SFX_IDLE,
		chopper_script.SFX_START_RIDE,
		chopper_script.SFX_RIDE,
		chopper_script.SFX_STOP,
		chopper_script.SFX_DAMAGE,
		chopper_script.SFX_FUEL_OFF,
		chopper_script.SFX_CARGO_DROP,
		chopper_script.SFX_REFUEL,
	]:
		if asset_registry.get_audio(akey) == null:
			aud_ok = false
			printerr("  Missing audio key: ", akey)
	_check(aud_ok, "All 9 Chopper & cargo APK audio streams resolve via AssetRegistry")

	# 2. Mount gating (unbuilt / 0 fuel) + mount/dismount lifecycle
	world_state.chopper_built = false
	world_state.chopper_fuel = 50.0
	var assembly_fired := [false]
	chopper.assembly_requested.connect(func(_c: Node) -> void: assembly_fired[0] = true)
	_check(not chopper.try_mount(player) and assembly_fired[0], "Unbuilt Chopper refuses mount and emits assembly_requested")

	world_state.chopper_built = true
	world_state.chopper_fuel = 0.0
	_check(not chopper.try_mount(player), "0-fuel Chopper refuses mount cleanly")

	world_state.chopper_fuel = 25.0
	_check(chopper.try_mount(player) and chopper.is_mounted, "Built & fueled Chopper mounts survivor")
	_check(not player.is_physics_processing() and player.collision_layer == 0, "Mounted survivor walking collision & physics disabled")
	_check(not chopper.seat_interact.enabled and not chopper.trunk_interact.enabled, "Chopper interactables disabled while mounted")
	_check(player.global_position.distance_to(chopper.driver_seat_mount.global_position) < 0.05, "Survivor visual positioned on Chopper saddle")

	await _step_physics(15)
	input_hub.emit_action("interact")
	await _step_physics(2)
	_check(not chopper.is_mounted, "Interact action cleanly dismounts Chopper")
	_check(player.is_physics_processing() and player.collision_layer == 4, "Dismounted survivor collision & walking physics restored")
	var dismount_dist := Vector2(player.global_position.x - chopper.global_position.x, player.global_position.z - chopper.global_position.z).length()
	_check(dismount_dist >= 1.1 and absf(player.global_position.y) < 0.01, "Dismounted survivor placed on clear side spot (d=%.2fm)" % dismount_dist)

	# 3. Physics driving: acceleration, steering, roll, reverse, displacement & fuel burn
	chopper.rotation.y = deg_to_rad(-135.0) # Face isometric camera-up (-0.707, 0, -0.707)
	_check(chopper.try_mount(player), "Re-mount Chopper for driving physics test")
	var start_pos: Vector3 = chopper.global_position
	var start_yaw: float = chopper.rotation.y
	var start_fuel: float = world_state.chopper_fuel

	input_hub.set_virtual_stick(Vector2(0.0, -1.0))
	await _step_physics(45)
	var mid_speed: float = absf(chopper.forward_speed)
	var mid_disp := Vector2(chopper.global_position.x - start_pos.x, chopper.global_position.z - start_pos.z).length()
	var mid_fuel: float = world_state.chopper_fuel
	_check(mid_speed >= 4.5, "Chopper accelerates cleanly under virtual stick (v=%.2f m/s)" % mid_speed)
	_check(mid_disp >= 2.5, "Chopper displaces along world ground (d=%.2fm)" % mid_disp)
	_check(mid_fuel < start_fuel, "Chopper consumes fuel proportionally while driving (%.3f -> %.3f)" % [start_fuel, mid_fuel])
	_check(player.global_position.distance_to(chopper.driver_seat_mount.global_position) < 0.08, "Rider stays synced to saddle during driving")

	input_hub.set_virtual_stick(Vector2(1.0, 0.0))
	await _step_physics(25)
	var yaw_change := absf(wrapf(chopper.rotation.y - start_yaw, -PI, PI))
	var lean_deg: float = absf(chopper.visual_root.rotation_degrees.z)
	_check(yaw_change > 0.25, "Chopper steers smoothly into turn (delta_yaw=%.2f rad)" % yaw_change)
	_check(lean_deg > 1.0, "Chopper banks into turn via UpdateBikeRoll (roll=%.2f deg)" % lean_deg)
	input_hub.set_virtual_stick(Vector2.ZERO)

	# Reverse test from standstill
	chopper.forward_speed = 0.0
	chopper.rotation.y = deg_to_rad(-135.0)
	input_hub.set_virtual_stick(Vector2(0.0, 1.0))
	await _step_physics(25)
	_check(chopper.forward_speed < -1.0, "Chopper reverses cleanly under opposite stick (v=%.2f m/s)" % chopper.forward_speed)
	input_hub.set_virtual_stick(Vector2.ZERO)

	# 4. 0-Fuel stall test
	var stall_fired := [false]
	chopper.fuel_stalled.connect(func() -> void: stall_fired[0] = true)
	world_state.chopper_fuel = 0.05
	chopper.set_manual_controls(1.0, 0.0, true)
	await _step_physics(40)
	_check(world_state.chopper_fuel <= 0.0001 and stall_fired[0], "Chopper stalls cleanly and emits fuel_stalled at 0 fuel")
	await _step_physics(90)
	_check(absf(chopper.forward_speed) < 0.35, "Stalled Chopper coasts to a stop even with throttle held (v=%.2f)" % chopper.forward_speed)
	chopper.clear_manual_controls()

	# 5. Zone exit border signal test
	var exit_fired := [false]
	chopper.request_exit_to_map_mounted.connect(func() -> void: exit_fired[0] = true)
	world_state.chopper_fuel = 40.0
	chopper.dismount()
	chopper.global_position = Vector3(23.2, 0.0, 0.0)
	chopper.rotation.y = PI * 0.5
	_check(chopper.try_mount(player), "Mount near zone border")
	chopper.set_manual_controls(1.0, 0.0, true)
	await _step_physics(35)
	_check(exit_fired[0], "Driving past exit_border_m (24.2m) emits request_exit_to_map_mounted")
	chopper.clear_manual_controls()
	chopper.dismount()

	# 6. Zombie ramming damage, roadkill slowdown & per-target 0.45s cooldown
	chopper.global_position = Vector3(0.0, 0.0, 0.0)
	chopper.rotation.y = 0.0
	world_state.chopper_fuel = 60.0
	_check(chopper.try_mount(player), "Mount Chopper for zombie ramming test")

	var bloater: CharacterBody3D = enemy_script.new()
	world.add_child(bloater)
	bloater.setup("floater_bloater", "test_ram_bloater", -1, player, nav, vfx, false)
	bloater.global_position = Vector3(0.0, 0.0, 8.0)
	var bloater_hp0: int = bloater.health.hp

	var ram_events: Array[Dictionary] = []
	chopper.zombie_rammed.connect(func(en: Node3D, dmg: int, spd: float) -> void:
		ram_events.append({"enemy": en, "dmg": dmg, "spd": spd})
	)

	chopper.set_manual_controls(1.0, 0.0, true)
	await _step_physics(75)
	chopper.clear_manual_controls()

	var bloater_hits := 0
	for ev in ram_events:
		if ev["enemy"] == bloater:
			bloater_hits += 1
	_check(bloater_hits == 1, "Zombie ramming hits target exactly once within 0.45s cooldown (hits=%d)" % bloater_hits)
	_check(bloater.health.hp < bloater_hp0, "Zombie ramming dealt velocity-scaled damage (%d -> %d HP)" % [bloater_hp0, bloater.health.hp])

	chopper.dismount()
	chopper.global_position = Vector3(-12.0, 0.0, 0.0)
	chopper.rotation.y = 0.0
	_check(chopper.try_mount(player), "Mount for high-speed roadkill test")
	var walker: CharacterBody3D = enemy_script.new()
	world.add_child(walker)
	walker.setup("roaming_zombie", "test_ram_walker", -1, player, nav, vfx, false)
	walker.global_position = Vector3(-12.0, 0.0, 12.0)
	var killed_walker := false
	var speed_before_kill := 0.0
	var speed_after_kill := 0.0
	chopper.set_manual_controls(1.0, 0.0, true)
	for _f in range(110):
		var pre_v: float = absf(chopper.forward_speed)
		await physics_frame
		if not walker.is_alive_enemy() and not killed_walker:
			killed_walker = true
			speed_before_kill = pre_v
			speed_after_kill = absf(chopper.forward_speed)
			break
	chopper.clear_manual_controls()
	chopper.dismount()
	_check(killed_walker, "High-speed Chopper ramming roadkills roaming zombie")
	_check(speed_after_kill < speed_before_kill, "Roadkill applies IL2CPP ApplyImpactSlowdown (%.2f -> %.2f m/s)" % [speed_before_kill, speed_after_kill])

	bloater.queue_free()
	walker.queue_free()
	await _step_physics(2)

	# 7. Persistent trunk inventory: store/retrieve, capacity 4 -> 8 & backing sync
	_check(chopper.get_trunk_capacity() == 4, "Default Chopper trunk capacity is 4 slots")
	_check(chopper.store_item_in_trunk("wood_log", 5) == 5, "Trunk stores stackable item (wood_log x5)")
	_check(chopper.store_item_in_trunk("stone", 4) == 4, "Trunk stores 2nd slot (stone x4)")
	_check(chopper.store_item_in_trunk("iron_ore", 3) == 3, "Trunk stores 3rd slot (iron_ore x3)")
	_check(chopper.store_item_in_trunk("gasoline", 2) == 2, "Trunk stores 4th slot (gasoline x2)")
	_check(chopper.store_item_in_trunk("cloth", 5) == 0, "Full 4-slot trunk rejects 5th distinct item")
	_check((trunk_backing.get("slots", []) as Array).size() == 4, "External trunk backing dictionary stays synced (4 slots)")

	chopper.set_trunk_capacity(8)
	_check(chopper.get_trunk_capacity() == 8 and chopper.store_item_in_trunk("cloth", 5) == 5, "Upgrading trunk to 8 slots allows storing 5th item")
	_check(chopper.take_item_from_trunk("wood_log", 3) == 3 and chopper.count_trunk_item("wood_log") == 2, "Trunk retrieve decrements stack accurately")

	var p_wood_before: int = player.inventory.count_item("wood_log")
	var xfer_in: int = chopper.transfer_from_player(player, "wood_log", 4)
	_check(xfer_in == 4 and player.inventory.count_item("wood_log") == p_wood_before - 4 and chopper.count_trunk_item("wood_log") == 6, "transfer_from_player moves items cleanly")
	var xfer_out: int = chopper.transfer_to_player(player, "wood_log", 2)
	_check(xfer_out == 2 and player.inventory.count_item("wood_log") == p_wood_before - 2 and chopper.count_trunk_item("wood_log") == 4, "transfer_to_player restores items cleanly")

	# 8. DragBoxCarrier: pickup, real APK 3D mesh, 0.55x move slow, sprint & attack block, drop, Chopper rear rack load/unload
	player.global_position = Vector3(4.0, 0.0, -6.0)
	player.rotation.y = 0.0
	var carrier: Node = dragbox_script.get_or_attach(player)
	await _step_physics(2)

	var base_p0: Vector3 = player.global_position
	input_hub.set_virtual_stick(Vector2(0.0, -1.0))
	await _step_physics(25)
	input_hub.set_virtual_stick(Vector2.ZERO)
	var normal_disp := Vector2(player.global_position.x - base_p0.x, player.global_position.z - base_p0.z).length()

	var gen_pickup: Node3D = dragbox_script.spawn_world_pickup("generator", world, player.global_position + Vector3(0.0, 0.0, 1.2))
	_check(gen_pickup != null and gen_pickup.is_in_group("dragbox_pickups"), "Spawned DragBox world pickup (generator)")
	_check(carrier.pickup_cargo("generator", gen_pickup), "DragBoxCarrier picked up generator")
	_check(carrier.is_carrying() and carrier.carried_cargo_id == "generator", "DragBoxCarrier tracks active cargo_id")
	_check(is_equal_approx(carrier.get_move_speed_multiplier(), 0.55), "DragBox move speed multiplier is exact 0.55x")
	_check(not carrier.can_attack() and not carrier.can_sprint(), "DragBox blocks attacking and sprinting flags")

	var held_vis: Node3D = carrier.get_held_visual()
	var held_mesh := held_vis.get_node_or_null("CargoMesh") as MeshInstance3D if held_vis != null else null
	_check(held_vis != null and held_vis.position.is_equal_approx(Vector3(0.0, 0.95, 0.65)), "Held DragBox visual attached at survivor hands offset (0, 0.95, 0.65)")
	_check(held_mesh != null and held_mesh.mesh is ArrayMesh, "Held DragBox uses real decoded APK ArrayMesh (GeneratorPortable_Ready)")

	await _step_physics(2)
	var carry_p0: Vector3 = player.global_position
	input_hub.set_virtual_stick(Vector2(0.0, -1.0))
	await _step_physics(25)
	input_hub.set_virtual_stick(Vector2.ZERO)
	var carry_disp := Vector2(player.global_position.x - carry_p0.x, player.global_position.z - carry_p0.z).length()
	var spd_ratio := carry_disp / maxf(0.001, normal_disp)
	_check(spd_ratio >= 0.45 and spd_ratio <= 0.65, "DragBox slows real player displacement to ~0.55x (ratio=%.2f, %.2fm vs %.2fm)" % [spd_ratio, carry_disp, normal_disp])
	_check(not player.is_running_gait, "DragBox prevents running gait while moving")

	var dummy_z: CharacterBody3D = enemy_script.new()
	world.add_child(dummy_z)
	dummy_z.setup("roaming_zombie", "test_dragbox_dummy", -1, player, nav, vfx, false)
	dummy_z.global_position = player.global_position + Vector3(0.0, 0.0, 1.1)
	var dummy_hp0: int = dummy_z.health.hp
	player.perform_attack()
	_check(dummy_z.health.hp == dummy_hp0, "Player attack blocked while carrying DragBox (%d == %d HP)" % [dummy_z.health.hp, dummy_hp0])

	_check(not chopper.try_mount(player), "Survivor carrying DragBox cannot mount Chopper")

	var dropped: Node3D = carrier.drop_cargo(world)
	_check(dropped != null and not carrier.is_carrying(), "drop_cargo clears carry state and spawns world pickup")
	var drop_dist := Vector2(dropped.global_position.x - player.global_position.x, dropped.global_position.z - player.global_position.z).length()
	_check(drop_dist >= 0.9 and drop_dist <= 1.4, "Dropped cargo lands directly in front of survivor (d=%.2fm)" % drop_dist)

	await _step_physics(2)
	player.perform_attack()
	await _step_physics(16)
	_check(dummy_z.health.hp < dummy_hp0, "Player attack restored after dropping DragBox (%d -> %d HP)" % [dummy_hp0, dummy_z.health.hp])
	dummy_z.queue_free()

	_check(carrier.pickup_cargo("infected_box", null), "Picked up infected_box (ArmyBoxInfection APK mesh)")
	_check(carrier.load_onto_chopper(chopper), "Loaded infected_box onto Chopper rear rack")
	_check(not carrier.is_carrying() and chopper.has_rear_cargo() and chopper.rear_cargo_id == "infected_box", "Chopper rear rack holds infected_box")
	_check(str(trunk_backing.get("rear_cargo", "")) == "infected_box", "Chopper rear cargo synced to external backing Dictionary")
	_check(chopper.rear_cargo_mount.get_child_count() == 1, "Rear cargo 3D visual attached to Chopper RearCargoMount")
	_check(not chopper.can_load_rear_cargo("rusty_engine"), "Occupied Chopper rear rack rejects 2nd heavy cargo")

	_check(carrier.unload_from_chopper(chopper), "Unloaded infected_box from Chopper back into survivor hands")
	_check(not chopper.has_rear_cargo() and carrier.carried_cargo_id == "infected_box", "Unloaded state consistent across Chopper and DragBoxCarrier")
	carrier.drop_cargo(world)

	var eng_vis: Node3D = dragbox_script.build_cargo_visual("rusty_engine", false)
	var eng_mi := eng_vis.get_node_or_null("CargoMesh") as MeshInstance3D
	_check(eng_mi != null and eng_mi.mesh is ArrayMesh, "rusty_engine resolves real APK ArrayMesh (Engine_Bad)")
	eng_vis.queue_free()

	print("=== CHOPPER & DRAGBOX SUITE RESULT: %d PASSED, %d FAILED ===" % [_passed, _failed])
	quit(0 if _failed == 0 else 1)
