extends Node
## Headless CLI batch exporter for Unity UI Porter.
## Usage: godot --headless --path client res://addons/unity_ui_porter/exporter/UnityUiPorterCli.tscn

const PRESET_LDOE_ALL: Dictionary = {
	# Wave 1: 5 Core Gameplay Views
	"Battle_UI_MainScreen": "Battle/UI_MainScreen",
	"Battle_TaskTips": "Battle/TaskTips",
	"Battle_FollowStats": "Battle/FollowStats",
	"UI_InventoryPanel": "7e45d1290694146086b9f069b00e8f3f/UI_InventoryPanel",
	"LootPanel": "7e45d1290694146086b9f069b00e8f3f/LootPanel",
	"Battle_ContainerDialog": "Battle/ContainerDialog",
	"CraftDialogNew": "d3749948bc8f29f7ceaaf623df4d1b72/CraftDialogNew",
	"RecipeCell": "53d5d2d96d6f69518942d4aef9af23f0/RecipeCell",
	"CraftFilterButton": "08f9787c09a26a1e6a1d9e36bd669e1f/CraftFilterButton",
	"ConversionPanel": "af86d024115d0ab624eaee85c052ccae/ConversionPanel",
	"RecipesDialog": "3d34193ff01a88f164032ceb3e2ebe2c/RecipesDialog",
	"RecipeItem": "a6a1e59b3e0a7c4083e1a65df807c311/RecipeItem",
	"TransportPanel": "0d342532b58be6266924ad11e8d23a99/TransportPanel",
	"Battle_DeathDialog": "Battle/DeathDialog",
	"Battle_UI_BuilderMenu": "Battle/UI_BuilderMenu",
	# Wave 2: 6 Map / Bunker / System Views
	"GlobalMap_UICanvas": "GlobalMap/UICanvas",
	"GoToDialogNew": "d5cabb074c03e75ddcb7f8b2c3e639b6/GoToDialogNew",
	"UI_LiftPanel": "fef644acfddf0325fdc1526a07598562/UI_LiftPanel",
	"SupplyTerminalDialog": "cb9530445911d64011679ff7d4e4267e/SupplyTerminalDialog",
	"TerminalDialog": "d4925a3cb931c4678ee5c304be408cb0/TerminalDialog",
	"HardModeTerminalDialog": "18a1e217e895242d0a4efca518a41329/HardModeTerminalDialog",
	"TerminalBravoDialog": "ca6ffbd24d055e86a442b369d3cf4473/TerminalBravoDialog",
	"PerkItem": "4f9b72240bb2659f835e4b43fb20a6eb/PerkItem",
	"SettingsDialog": "cd18a82685e0a7dcd72c6d599dc8f7cf/SettingsDialog",
	# Wave 3: 5 Progression / Base / Endgame Views (including live UI Toolkit UXML/USS!)
	"NewTrophyRoadDialog": "uxml/NewTrophyRoadDialog",
	"RaidersPanel": "0f3135be67c2bcfa85af7de72eef71c4/RaidersPanel",
	"ExpeditionRewardsInfoDialog": "22f1fec49b6680ab999dd429711f2170/ExpeditionRewardsInfoDialog",
	"RecyclingPanel": "d3aad6e15bb748a2fc1110c34f1d9b1b/RecyclingPanel",
	"WorkbenchUpgradeDialog": "6854739df7da449a789d6ded70819fde/WorkbenchUpgradeDialog",
	"DogPanel": "8758f067a45d0ef78a52c2b776639ed1/DogPanel",
	"TransportPanelATV": "0d92cf55ef847a822de50e2c2e1bc93a/TransportPanelATV",
	"GenesisReputationDialog": "189916819fd92dfaf988ead1226770a9/GenesisReputationDialog",
	"LaboratoryTerminalPerksDialog": "c31b156302d95b61ec36a8ce95248084/LaboratoryTerminalPerksDialog",
}


func _ready() -> void:
	SaveStore.disabled_for_tests = true
	call_deferred("_run")


func _run() -> void:
	var ok_cnt := 0
	var fail_cnt := 0
	for out_name in PRESET_LDOE_ALL.keys():
		var ui_key := str(PRESET_LDOE_ALL[out_name])
		var tscn_p := "res://ui_ported/%s.tscn" % out_name
		var bind_p := "res://ui_ported/%sBindings.gd" % out_name
		var res := UnityTscnExporter.export_screen(ui_key, tscn_p, bind_p)
		if bool(res.get("ok", false)):
			ok_cnt += 1
			print("[EXPORT OK] %s -> %s (nodes=%d ctrls=%d sgs=%d)" % [
				out_name, tscn_p, int(res["nodes"]), int(res["controllers"]), int(res["state_groups"])
			])
		else:
			fail_cnt += 1
			printerr("[EXPORT FAIL] %s (%s): %s" % [out_name, ui_key, str(res.get("error", ""))])
	print("UNITY_UI_PORTER_CLI_DONE ok=%d fail=%d" % [ok_cnt, fail_cnt])
	get_tree().quit(0 if fail_cnt == 0 else 1)
