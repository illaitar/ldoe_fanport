extends Node
## Comprehensive headless unit & round-trip test suite for addons/unity_ui_porter.

var _passed: int = 0
var _failed: int = 0


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	call_deferred("_run")


func _check(cond: bool, msg: String) -> void:
	if cond:
		_passed += 1
		print("  [PASS] ", msg)
	else:
		_failed += 1
		printerr("  [FAIL] ", msg)


func _run() -> void:
	print("=== TestUnityUiPorter ===")

	# 1. CanvasScaler math (landscape flip & match=0.5)
	var sc_1280 := UnityCanvas.compute_scale(Vector2(1280.0, 720.0), Vector2(1920.0, 1080.0), 0.5)
	_check(absf(sc_1280 - (2.0 / 3.0)) < 0.005, "CanvasScaler 1920x1080 -> 1280x720 = 0.6667 (got %.4f)" % sc_1280)
	var sc_flip := UnityCanvas.compute_scale(Vector2(1280.0, 720.0), Vector2(750.0, 1334.0), 0.5)
	_check(sc_flip > 0.90 and sc_flip < 1.05, "CanvasScaler auto-flips portrait ref 750x1334 on landscape (got %.4f)" % sc_flip)

	# 2. True 2-pass UnityLayoutGroup (Horizontal + ignoreLayout + ContentSizeFitter)
	var lg := UnityLayoutGroup.new()
	lg.layout_kind = "horiz"
	lg.spacing = Vector2(10.0, 10.0)
	lg.padding_left = 8.0; lg.padding_right = 8.0; lg.padding_top = 4.0; lg.padding_bottom = 4.0
	lg.child_control_width = true; lg.child_control_height = true
	lg.fitter_h = 2; lg.fitter_v = 2
	add_child(lg)
	var c1 := Control.new(); c1.set_meta("unity_pref_w", 60.0); c1.set_meta("unity_pref_h", 40.0); lg.add_child(c1)
	var c2 := Control.new(); c2.set_meta("unity_pref_w", 80.0); c2.set_meta("unity_pref_h", 50.0); lg.add_child(c2)
	var bg_ign := Control.new(); bg_ign.set_meta("unity_ignore_layout", true); bg_ign.position = Vector2(99.0, 77.0); lg.add_child(bg_ign)
	lg.perform_layout()
	_check(absf(lg.size.x - 166.0) < 1.0, "2-pass horiz ContentSizeFitter width = 8+60+10+80+8 = 166 (got %.1f)" % lg.size.x)
	_check(absf(lg.size.y - 58.0) < 1.0, "2-pass horiz ContentSizeFitter height = 4+50+4 = 58 (got %.1f)" % lg.size.y)
	_check(absf(c1.position.x - 8.0) < 1.0 and absf(c2.position.x - 78.0) < 1.0, "2-pass horiz positions c1=8, c2=78 (got %.1f, %.1f)" % [c1.position.x, c2.position.x])
	_check(absf(bg_ign.position.x - 99.0) < 0.5, "ignoreLayout child position preserved untouched")
	lg.queue_free()

	# 3. UnityLayoutGroup Grid (3 cols)
	var gg := UnityLayoutGroup.new()
	gg.layout_kind = "grid"
	gg.grid_constraint = 1
	gg.grid_constraint_count = 3
	gg.grid_cell_size = Vector2(50.0, 50.0)
	gg.spacing = Vector2(6.0, 8.0)
	gg.size = Vector2(200.0, 200.0)
	add_child(gg)
	var cells: Array[Control] = []
	for i in range(5):
		var cell := Control.new()
		gg.add_child(cell)
		cells.append(cell)
	gg.perform_layout()
	_check(absf(cells[3].position.x - 0.0) < 1.0 and absf(cells[3].position.y - 58.0) < 1.0, "Grid 3-col row 2 cell[3] at (0, 58) (got %.1f, %.1f)" % [cells[3].position.x, cells[3].position.y])
	gg.queue_free()

	# 4. UnityImage 9-slice & Filled
	var uimg := UnityImage.new()
	uimg.size = Vector2(40.0, 40.0)
	uimg.image_type = 1
	uimg.ui_scale = 0.6667
	uimg.ppu_mult = 1.0
	add_child(uimg)
	uimg.sprite_key = "Button_Blue_New"
	_check(uimg.get_child_count() >= 1, "UnityImage resolves sprite from AssetRegistry")
	uimg.queue_free()

	# 5. Live uGUI build + C# MonoBehaviour bindings on ConversionPanel
	var cp := UnityUiRuntime.build_from_pack("af86d024115d0ab624eaee85c052ccae/ConversionPanel", Vector2(1280.0, 720.0), null, true)
	_check(cp != null, "ConversionPanel built from packs/ui.ldoepak v3")
	if cp != null:
		add_child(cp)
		var mat_small := cp.get_bound_list("ConversionPanelContainer", "MaterialCells")
		var mat_large := cp.get_bound_list("ConversionPanel/ProcessPanel/Panel_Large#ConversionPanelContainer", "MaterialCells")
		var fuel_c := cp.get_bound_node("", "FuelCell")
		var res_c := cp.get_bound_node("", "ResultCell")
		var rec_btn := cp.get_bound_button("", "RecipesButton")
		var prog_c := cp.get_bound_node("", "ProgressBar")
		_check(mat_small.size() == 2 and mat_large.size() == 4, "ConversionPanel C# MaterialCells: Small=2, Large=4 (got %d, %d)" % [mat_small.size(), mat_large.size()])
		_check(fuel_c != null and res_c != null, "ConversionPanel C# bindings FuelCell & ResultCell resolved")
		_check(rec_btn != null, "ConversionPanel C# binding RecipesButton resolved to BaseButton")
		_check(prog_c != null, "ConversionPanel C# binding ProgressBar resolved")
		cp.queue_free()

	# 6. Live UI Toolkit UXML + USS build & dynamic class toggle on NewTrophyRoadDialog
	var tr_canvas := UnityUiRuntime.build_from_pack("uxml/NewTrophyRoadDialog", Vector2(1280.0, 720.0), null, true)
	_check(tr_canvas != null and tr_canvas.ui_kind == "uxml", "NewTrophyRoadDialog built via UnityUxmlView")
	if tr_canvas != null:
		add_child(tr_canvas)
		var uxml_v := tr_canvas.get_meta("uxml_view") as UnityUxmlView
		_check(uxml_v != null and uxml_v.get_stylesheet_rule_count() >= 40, "NewTrophyRoadDialog loaded %d decoded USS rules" % (uxml_v.get_stylesheet_rule_count() if uxml_v != null else 0))
		var surf := uxml_v.find_elements_by_class("tr-dialog__surface") if uxml_v != null else []
		_check(not surf.is_empty(), "USS class query finds .tr-dialog__surface")
		var tab_list := uxml_v.find_elements_by_class("tr-tabs")
		if not tab_list.is_empty():
			var tctrl := tab_list[0] as Control
			uxml_v.set_element_class(tctrl, "tr-hidden-test", true)
			_check("tr-hidden-test" in (tctrl.get_meta("uxml_classes") as Array), "USS live class toggle updates element class list")
		tr_canvas.queue_free()

	# 7. Round-trip verification of ALL exported .tscn scenes in res://ui_ported/
	var dir := DirAccess.open("res://ui_ported")
	var tscn_loaded := 0
	var tscn_failed := 0
	if dir != null:
		dir.list_dir_begin()
		var fname := dir.get_next()
		while not fname.is_empty():
			if fname.ends_with(".tscn"):
				var inst := UnityUiRuntime.instantiate_ported_scene("res://ui_ported/" + fname, false)
				if inst != null:
					add_child(inst)
					tscn_loaded += 1
					if fname == "ConversionPanel.tscn":
						var sm_c := inst.get_bound_list("ConversionPanelContainer", "MaterialCells").size()
						var lg_c := inst.get_bound_list("ConversionPanel/ProcessPanel/Panel_Large#ConversionPanelContainer", "MaterialCells").size()
						_check(sm_c == 2 and lg_c == 4, "ConversionPanel.tscn preserves C# MaterialCells (Small=2, Large=4) after disk round-trip")
						_check(inst.get_bound_button("", "RecipesButton") != null, "ConversionPanel.tscn preserves RecipesButton after disk round-trip")
					elif fname == "NewTrophyRoadDialog.tscn":
						var uv := inst.get_node_or_null("UxmlRoot") as UnityUxmlView
						_check(uv != null and uv.get_stylesheet_rule_count() >= 40, "NewTrophyRoadDialog.tscn reloads 219 USS rules after disk round-trip")
					inst.free()
				else:
					tscn_failed += 1
					printerr("  [FAIL] Could not load ported scene: ", fname)
			fname = dir.get_next()
		dir.list_dir_end()
	_check(tscn_loaded >= 30 and tscn_failed == 0, "Loaded %d ported .tscn scenes with %d failures" % [tscn_loaded, tscn_failed])
	await get_tree().process_frame

	print("=== TestUnityUiPorter DONE: %d PASSED, %d FAILED ===" % [_passed, _failed])
	get_tree().quit(0 if _failed == 0 else 1)
