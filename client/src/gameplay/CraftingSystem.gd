class_name CraftingSystem
extends RefCounted
## Recipe validation, crafting execution, and workbench processing rules.


static func is_unlocked(recipe: Dictionary) -> bool:
	var rid := str(recipe.get("id", ""))
	if rid.is_empty():
		return false
	if int(recipe.get("bp_cost", 0)) <= 0 and int(recipe.get("required_level", 1)) <= 1:
		return true
	return WorldState.is_recipe_unlocked(rid)


static func can_unlock(recipe: Dictionary) -> bool:
	if is_unlocked(recipe):
		return false
	return WorldState.player_level >= int(recipe.get("required_level", 1)) and WorldState.blueprint_points >= int(recipe.get("bp_cost", 1))


static func can_craft(recipe: Dictionary, inv: InventoryComp) -> bool:
	if not is_unlocked(recipe):
		return false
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
	if not is_unlocked(recipe):
		EventBus.toast_requested.emit("Сначала изучите чертёж!")
		return 0
	var crafted := 0
	var out_id := str(recipe.get("output_item_id", recipe.get("id", "")))
	var out_cnt := maxi(1, int(recipe.get("output_count", 1)))
	var ings: Array = recipe.get("ingredients", [])
	for _i in range(maxi(1, count)):
		if not can_craft(recipe, inv):
			break
		# Exact RecipeDescription.Make (RVA 0x5C42754): pay ingredients BEFORE adding reward so freed slot works!
		var taken: Array[Dictionary] = []
		for ing_v in ings:
			var ing := ing_v as Dictionary
			var iid := str(ing.get("item_id", ""))
			var need := int(ing.get("count", 1))
			inv.remove_item(iid, need)
			taken.append({"item_id": iid, "count": need})
		if not inv.can_add_item(out_id, out_cnt):
			# Rollback cleanly if inventory still cannot fit reward
			for t in taken:
				inv.add_item(str(t["item_id"]), int(t["count"]))
			EventBus.toast_requested.emit("Инвентарь полон!")
			break
		inv.add_item(out_id, out_cnt)
		crafted += 1
		WorldState.add_xp(int(recipe.get("xp", 25)))
	if crafted > 0:
		AudioHub.play_sfx("sounds_character_craft_success", -3.0)
		WorldState.notify_progression_event("craft", str(recipe.get("id", out_id)), crafted)
		var odef := ConfigDB.get_item(out_id)
		EventBus.floating_delta_requested.emit("+%d %s" % [crafted * out_cnt, str(odef.get("name", out_id))], false)
	return crafted
