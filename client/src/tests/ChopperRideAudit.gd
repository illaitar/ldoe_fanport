extends Node
## Live Metal 4.0 capture of mounting, driving, turning/leaning, and zombie roadkill on ChopperController!

const OUT_DIR := "/Users/nik/.gemini/antigravity/brain/e1655690-7690-4f6a-9a0f-7b7bec23e466/scratch/chopper_shots"


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	DirAccess.make_dir_recursive_absolute(OUT_DIR)
	call_deferred("_run")


func _wait_frames(n: int) -> void:
	for _i in range(n):
		await get_tree().physics_frame


func _snap(fn: String) -> void:
	await RenderingServer.frame_post_draw
	await RenderingServer.frame_post_draw
	var img := get_viewport().get_texture().get_image()
	img.save_png(OUT_DIR.path_join(fn))
	print("[CHOPPER_SHOT] ", fn, " ", img.get_width(), "x", img.get_height())


func _run() -> void:
	var main_scn := load("res://scenes/Main.tscn") as PackedScene
	var main := main_scn.instantiate()
	add_child(main)
	await _wait_frames(10)

	var zm: ZoneManager = main.get("zone_mgr") as ZoneManager
	WorldState.chopper_built = true
	WorldState.chopper_fuel = 140.0
	WorldState.arrived_by_chopper = true

	# 1. Home Base: mount real ChopperController at crisp 3/4 side angle so saddle + handlebar grip IK are unmistakable!
	zm.day_night.set_hour(13.0)
	zm.load_location("home_base", 0)
	await _wait_frames(10)
	var ch: ChopperController = zm.current_home.chopper
	ch.global_position = Vector3(-5.0, 0.0, 12.5)
	ch.rotation_degrees.y = -55.0
	zm.player.global_position = ch.global_position + Vector3(-1.2, 0.0, 0.0)
	var mounted_ok := ch.try_mount(zm.player)
	print("[MOUNT_HOME] ok=", mounted_ok, " pos=", ch.global_position)
	await _wait_frames(12)
	await _snap("chopper_01_mounted_idle.png")

	# 2. Full-throttle acceleration straight across open yard + verify 1-to-1 APK Gradient_TwoWays event banner!
	EventBus.toast_requested.emit("На карте появилось событие: Разбитый конвой")
	ch.global_position = Vector3(-3.0, 0.0, 14.5)
	ch.rotation_degrees.y = -115.0
	InputHub.set_virtual_stick(Vector2(-0.55, -0.84))
	await _wait_frames(52)
	print("[DRIVE_HOME] pos=", ch.global_position, " speed=", ch.forward_speed, " fuel=", WorldState.chopper_fuel)
	await _snap("chopper_02_driving_home.png")

	# 3. High-speed banked sweep across open grass (no pickup collision — clean UpdateBikeRoll + drift anim!)
	InputHub.set_virtual_stick(Vector2(0.88, -0.45))
	await _wait_frames(22)
	print("[TURN_LEAN] pos=", ch.global_position, " speed=", ch.forward_speed, " roll=", ch.visual_root.rotation_degrees.z, " yaw=", rad_to_deg(ch.rotation.y))
	await _snap("chopper_03_turn_lean.png")
	InputHub.set_virtual_stick(Vector2.ZERO)
	ch.dismount()

	# 4. Compiled 3D Motel asphalt: full-speed zombie roadkill!
	zm.load_location("motel", 0)
	await _wait_frames(10)
	var mch: ChopperController = get_tree().get_first_node_in_group("chopper") as ChopperController
	if mch != null:
		# Aim straight down the wide Motel asphalt street (-135 deg = NW = stick (0, -1))
		mch.global_position = Vector3(8.0, 0.0, -11.0)
		mch.rotation_degrees.y = -135.0
		var rz := EnemyController.new()
		rz.setup("roaming_zombie", "demo_roadkill_z", -1, zm.player, zm.nav_grid, zm.vfx_pool, false)
		rz.position = Vector3(2.8, 0.0, -16.2)
		zm.active_zone.add_child(rz)
		var m_ok := mch.try_mount(zm.player)
		InputHub.set_virtual_stick(Vector2(0.0, -1.0))
		await _wait_frames(64)
		print("[MOTEL_RAM] ok=", m_ok, " bike=", mch.global_position, " speed=", mch.forward_speed, " z_hp=", rz.health.hp)
		await _snap("chopper_04_motel_roadkill.png")
		InputHub.set_virtual_stick(Vector2.ZERO)
	else:
		print("[MOTEL_RAM] ERROR: no chopper found in Motel!")

	print("=== CHOPPER RIDE CAPTURE COMPLETE ===")
	get_tree().quit(0)
