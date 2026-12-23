class_name CraftingSystem
extends RefCounted
## Recipe validation, crafting execution, and workbench processing rules.


static func can_craft(recipe: Dictionary, inv: InventoryComp) -> bool:
	var ings: Array = recipe.get("ingredients", [])
	if ings.is_empty():
		return false
	for ing_v in ings:
		var ing := ing_v as Dictionary
		var iid := str(ing.get("item_id", ""))
		var need := int(ing.get("count", 1))
		if inv.count_item(iid) < need:
			return false
	return true


static func craft_recipe(recipe: Dictionary, inv: InventoryComp, count: int = 1) -> int:
	var crafted := 0
	var out_id := str(recipe.get("output_item_id", recipe.get("id", "")))
	var out_cnt := maxi(1, int(recipe.get("output_count", 1)))
	var ings: Array = recipe.get("ingredients", [])
	for _i in range(maxi(1, count)):
		if not can_craft(recipe, inv):
			break
		var added := inv.add_item(out_id, out_cnt)
		if added <= 0:
			EventBus.toast_requested.emit("Инвентарь полон!")
			break
		for ing_v in ings:
			var ing := ing_v as Dictionary
			inv.remove_item(str(ing.get("item_id", "")), int(ing.get("count", 1)))
		crafted += 1
		WorldState.add_xp(25)
	if crafted > 0:
		AudioHub.play_sfx("sounds_other_hard_craft_complete", -3.0)
		var odef := ConfigDB.get_item(out_id)
		EventBus.floating_delta_requested.emit("+%d %s" % [crafted * out_cnt, str(odef.get("name", out_id))], false)
	return crafted
