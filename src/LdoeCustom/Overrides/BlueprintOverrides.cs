using System;
using System.Collections.Generic;
using static LdoeCustom.Overrides.ReferenceDictHelpers;

namespace LdoeCustom.Overrides
{
    internal static class BlueprintOverrides
    {
        public static Dictionary<string, int> ApplyBlueprints(IDictionary<string, object> repositories)
        {
            Dictionary<string, int> researchLevels =
                new Dictionary<string, int>(StringComparer.Ordinal);

            Dictionary<string, object> researches = MaterializeSection(repositories, "researches");
            Dictionary<string, object> recipes = MaterializeSection(repositories, "recipes");
            Dictionary<string, object> recipesView = MaterializeSection(repositories, "recipes_view");
            if (researches == null || recipes == null || recipesView == null)
            {
                return researchLevels;
            }

            if (!researches.ContainsKey("research_buildingsite_radiotable"))
            {
                researches["research_buildingsite_radiotable"] = MakeDict(
                    "discover", false,
                    "start_requirement", MakeDict("type", "false"),
                    "requirement", MakeDict("type", "level", "level", 6L),
                    "price", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "clear_reward", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "reasons", new List<object>
                    {
                        MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 6L), "priority", 10L, "description", "ui_craft_panel_requirement"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label")
                    });
                Dictionary<string, object> radioPriceStacks = MakeDict(
                    "resource_plank_1", 3L,
                    "resource_bar_1", 5L,
                    "wire", 1L);
                recipes["recipe_buildingsite_radiotable"] = MakeDict(
                    "research", "research_buildingsite_radiotable",
                    "requirement", MakeDict("type", "and", "requirements", new List<object>
                    {
                        MakeDict("type", "research", "research", "research_buildingsite_radiotable"),
                        MakeDict("type", "inventory_empty_slot", "price_stacks", CloneDict(radioPriceStacks), "reward_stack", "buildingsite_radiotable")
                    }),
                    "price", MakeDict("type", "inventory_stacks", "inventories_getter", MakeDict("type", "external", "id", "inventories_for_craft"), "stacks", radioPriceStacks, "modifier", 1.0),
                    "reward", MakeDict("type", "single_inventory_stack", "stack", "buildingsite_radiotable"),
                    "location_reward", MakeDict("type", "resource", "resource", "danger_level", "amount", 5L),
                    "limit_requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L),
                    "limit_label", MakeDict(
                        "type", "format",
                        "label", MakeDict("type", "translate", "term", "craft_list_workbenches_limit_caption"),
                        "params", new List<object>
                        {
                            MakeDict("type", "amount_label", "amount", MakeDict("type", "location_furniture_amount", "furniture_id", "buildingsite_radiotable"), "is_int", true),
                            MakeDict("type", "string_label", "label", "1")
                        }));
                recipesView["recipe_buildingsite_radiotable"] = MakeDict(
                    "item_id", "buildingsite_radiotable",
                    "order_id", 125L,
                    "categories", new List<object> { "special" });
            }

            if (!researches.ContainsKey("research_buildingsite_chopper"))
            {
                researches["research_buildingsite_chopper"] = MakeDict(
                    "discover", false,
                    "start_requirement", MakeDict("type", "false"),
                    "requirement", MakeDict("type", "level", "level", 26L),
                    "price", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "clear_reward", MakeDict("type", "static_resource", "resource", "research_points", "amount", 1L),
                    "reasons", new List<object>
                    {
                        MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 26L), "priority", 10L, "description", "ui_craft_panel_requirement"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label"),
                        MakeDict("type", "simple", "requirement", MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)), "priority", 8L, "description", "act_dialog_ui_completed_text")
                    });
                Dictionary<string, object> chopperPriceStacks = MakeDict(
                    "resource_plank_1", 10L,
                    "resource_bar_1", 5L,
                    "screws", 5L);
                recipes["recipe_buildingsite_chopper"] = MakeDict(
                    "research", "research_buildingsite_chopper",
                    "requirement", MakeDict("type", "and", "requirements", new List<object>
                    {
                        MakeDict("type", "research", "research", "research_buildingsite_chopper"),
                        MakeDict("type", "inventory_empty_slot", "price_stacks", CloneDict(chopperPriceStacks), "reward_stack", "buildingsite_chopper")
                    }),
                    "price", MakeDict("type", "inventory_stacks", "inventories_getter", MakeDict("type", "external", "id", "inventories_for_craft"), "stacks", chopperPriceStacks, "modifier", 1.0),
                    "reward", MakeDict("type", "single_inventory_stack", "stack", "buildingsite_chopper"),
                    "location_reward", MakeDict("type", "resource", "resource", "danger_level", "amount", 5L),
                    "limit_requirement", MakeDict("type", "and", "requirements", new List<object>
                    {
                        MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L),
                        MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L))
                    }),
                    "limit_label", MakeDict(
                        "type", "format",
                        "label", MakeDict("type", "translate", "term", "craft_list_workbenches_limit_caption"),
                        "params", new List<object>
                        {
                            MakeDict("type", "amount_label", "amount", MakeDict("type", "location_furniture_amount", "furniture_id", "buildingsite_chopper"), "is_int", true),
                            MakeDict("type", "string_label", "label", "1")
                        }));
                recipesView["recipe_buildingsite_chopper"] = MakeDict(
                    "item_id", "buildingsite_chopper",
                    "order_id", 605L,
                    "categories", new List<object> { "special" });
            }

            Dictionary<string, int> anchorLevels = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                ["hatchet"] = 1, ["pickaxe"] = 1, ["spear_wooden"] = 1, ["portable_cleaning"] = 1,
                ["backpack_8"] = 2, ["furniture_chest_4"] = 2, ["workbench_bonfire"] = 2, ["workbench_gardenbed"] = 2,
                ["bat"] = 4, ["bandage"] = 4, ["simple_hat"] = 4, ["simple_shirt"] = 4, ["simple_pants"] = 4, ["simple_boots"] = 4,
                ["buildingsite_radiotable"] = 6, ["workbench_sawmill"] = 6, ["workbench_watercatcher"] = 6, ["buildingsite_dog_enclosure"] = 6,
                ["workbench_meatdryer"] = 8, ["bow_simple"] = 8, ["furniture_shower"] = 8, ["fishing_rod_wooden"] = 8,
                ["workbench_smeltery"] = 10, ["workbench_stonecutter"] = 10, ["furniture_spikes"] = 10, ["furniture_wiretrap"] = 10, ["workbench_kitchen_stove"] = 10,
                ["workbench_gunsmith"] = 12, ["cleaver"] = 12, ["workbench_tanningrack"] = 12, ["furniture_rag"] = 12, ["furniture_plant"] = 12, ["bear_trap"] = 12,
                ["simple_shirt_fortified"] = 14, ["simple_pants_fortified"] = 14, ["simple_boots_fortified"] = 14, ["furniture_cat_playground"] = 14, ["furniture_multi_cat_house"] = 14,
                ["workbench_bench"] = 16, ["hatchet_iron"] = 16, ["pickaxe_iron"] = 16, ["workbench_sewingmachine"] = 16, ["crossbow_light"] = 16,
                ["workbench_recycling"] = 18, ["shovel"] = 18, ["thick_hat"] = 18, ["thick_shirt"] = 18, ["thick_pants"] = 18, ["thick_boots"] = 18,
                ["lead_pipe"] = 20, ["furniture_table"] = 20, ["furniture_mirror"] = 20, ["workbench_medictable"] = 20, ["aid_kit"] = 20,
                ["crowbar"] = 22, ["machete"] = 22, ["thick_hat_fortified"] = 22, ["thick_shirt_fortified"] = 22, ["thick_pants_fortified"] = 22, ["thick_boots_fortified"] = 22,
                ["buildingsite_chopper"] = 26,
                ["buildingsite_watch_tower_generator"] = 28, ["workbench_acid_bath"] = 28, ["sledgehammer"] = 28, ["sawblade"] = 28, ["furniture_bike_garage"] = 28,
                ["tactical_hat"] = 30, ["tactical_shirt"] = 30, ["tactical_pants"] = 30, ["tactical_boots"] = 30, ["torch"] = 30,
                ["fur_hat"] = 34, ["fur_shirt"] = 34, ["fur_pants"] = 34, ["fur_boots"] = 34, ["molotov"] = 34, ["pipe_pistol"] = 34, ["furniture_couch"] = 34, ["furniture_barbwire"] = 34,
                ["workbench_alloy_smeltery"] = 38, ["backpack_12"] = 38, ["fur_hat_fortified"] = 38, ["fur_shirt_fortified"] = 38, ["fur_pants_fortified"] = 38, ["fur_boots_fortified"] = 38,
                ["home_workbench_repair"] = 44, ["speedboat_motor"] = 46, ["buildingsite_speedboat"] = 46,
                ["workbench_chemical"] = 50, ["antispore_mask"] = 50, ["antispore_shirt"] = 50, ["antispore_pants"] = 50, ["antispore_boots"] = 50,
                ["sf_hat"] = 58, ["sf_shirt"] = 58, ["sf_pants"] = 58, ["sf_boots"] = 58, ["glock"] = 58, ["workbench_press"] = 58,
                ["rifle_m16"] = 64, ["workbench_tech"] = 64, ["shotgun"] = 64, ["rifle_ak47"] = 64, ["buildingsite_atv"] = 64, ["furniture_atv_garage"] = 64,
                ["land_mine"] = 72, ["kevlar_hat_1"] = 72, ["kevlar_armor_1"] = 72, ["kevlar_pants_1"] = 72, ["kevlar_boots_1"] = 72, ["c4_explosive"] = 72,
                ["vss_vintorez"] = 80, ["deagle"] = 80, ["turret_grade_1"] = 80, ["turret_grade_2"] = 84, ["turret_grade_3"] = 88,
                ["buildingsite_drone_dock_station"] = 88, ["buildingsite_drone_table"] = 88, ["rifle_svd"] = 88,
                ["kevlar_hat_2"] = 94, ["kevlar_armor_2"] = 94, ["kevlar_pants_2"] = 94, ["kevlar_boots_2"] = 94, ["mortar"] = 96, ["backpack_military"] = 96,
                ["buildingsite_helipad"] = 99
            };

            foreach (KeyValuePair<string, object> kvp in recipes)
            {
                if (!(kvp.Value is Dictionary<string, object> recipeDict))
                {
                    continue;
                }
                if (!recipeDict.TryGetValue("research", out object resIdObj) || !(resIdObj is string resId))
                {
                    continue;
                }
                if (!researches.TryGetValue(resId, out object resObj) || !(resObj is Dictionary<string, object> resDict))
                {
                    continue;
                }
                if (resDict.ContainsKey("start_show_ts"))
                {
                    continue;
                }

                string itemId = string.Empty;
                long orderId = 500L;
                if (recipesView.TryGetValue(kvp.Key, out object rvObj) && rvObj is Dictionary<string, object> rvDict)
                {
                    if (rvDict.TryGetValue("item_id", out object idObj) && idObj is string s)
                    {
                        itemId = s;
                    }
                    if (rvDict.TryGetValue("order_id", out object ordObj) && ordObj != null)
                    {
                        orderId = Convert.ToInt64(ordObj);
                    }
                }

                int level;
                if (!anchorLevels.TryGetValue(itemId, out level))
                {
                    level = Math.Max(1, Math.Min(99, (int)Math.Round(1.0 + (orderId / 1780.0) * 98.0)));
                }
                researchLevels[resId] = level;

                resDict["discover"] = false;
                resDict["start_requirement"] = MakeDict("type", level <= 1 ? "true" : "false");

                Dictionary<string, object> levelReq = MakeDict("type", "level", "level", (long)level);
                if (resId == "research_furniture_bike_garage")
                {
                    resDict["requirement"] = MakeDict("type", "and", "requirements", new List<object>
                    {
                        levelReq,
                        MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)
                    });
                }
                else if (resId == "research_furniture_atv_garage")
                {
                    resDict["requirement"] = MakeDict("type", "and", "requirements", new List<object>
                    {
                        levelReq,
                        MakeDict("type", "resource", "resource", "atv", "amount", 1L)
                    });
                }
                else
                {
                    resDict["requirement"] = level <= 1 ? MakeDict("type", "true") : levelReq;
                }

                List<object> newReasons = new List<object>();
                if (level > 1)
                {
                    newReasons.Add(MakeDict(
                        "type", "level",
                        "requirement", MakeDict("type", "level", "level", (long)level),
                        "priority", 10L,
                        "description", "ui_craft_panel_requirement"));
                }

                if (resDict.TryGetValue("reasons", out object oldReasonsObj) && oldReasonsObj is List<object> oldReasons)
                {
                    for (int i = 0; i < oldReasons.Count; i++)
                    {
                        if (!(oldReasons[i] is Dictionary<string, object> r))
                        {
                            continue;
                        }
                        string rType = r.TryGetValue("type", out object rt) ? rt as string : null;
                        string rDesc = r.TryGetValue("description", out object rd) ? rd as string : null;
                        if (rType == "trophy_road_research" || rType == "level"
                            || rDesc == "craft_list_lock_label_general"
                            || rDesc == "sync_battle_pass_task_get_pickaxe")
                        {
                            continue;
                        }
                        newReasons.Add(r);
                    }
                }
                resDict["reasons"] = newReasons;
            }

            return researchLevels;
        }

        public static void ApplyFurnitureViews(
            IDictionary<string, object> repositories,
            Dictionary<string, int> researchLevels)
        {
            Dictionary<string, object> fv = MaterializeSection(repositories, "furniture_views");
            if (fv == null)
            {
                return;
            }

            foreach (KeyValuePair<string, object> kvp in fv)
            {
                if (!(kvp.Value is Dictionary<string, object> view))
                {
                    continue;
                }

                if (view.TryGetValue("builder_requirement", out object reqObj) && reqObj != null)
                {
                    RewriteResearchDiscoveredToResearch(reqObj);
                }

                if (view.TryGetValue("block_reasons", out object brObj) && brObj is List<object> reasons)
                {
                    for (int i = 0; i < reasons.Count; i++)
                    {
                        if (reasons[i] is Dictionary<string, object> br
                            && br.TryGetValue("type", out object bt)
                            && bt as string == "trophy_road_research")
                        {
                            string resId = br.TryGetValue("research", out object ro) ? ro as string : string.Empty;
                            int lvl = researchLevels.TryGetValue(resId ?? string.Empty, out int foundLvl) ? foundLvl : 2;
                            reasons[i] = MakeDict(
                                "type", "level",
                                "requirement", MakeDict("type", "level", "level", (long)lvl),
                                "priority", 10L,
                                "description", "act_1_ui_lvl_requirement_description");
                        }
                    }
                }
            }

            if (fv.TryGetValue("furniture_chest_4", out object chestObj) && chestObj is Dictionary<string, object> chestView)
            {
                chestView["builder_requirement"] = MakeDict("type", "level", "level", 2L);
                chestView["block_reasons"] = new List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 2L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description")
                };
            }

            IDictionary<string, object> builderFurnitures = MaterializeSectionShallow(repositories, "builder_furnitures");
            if (builderFurnitures != null)
            {
                Dictionary<string, object> chestDesc = MaterializeMutableEntry(builderFurnitures, "furniture_chest_4");
                if (chestDesc != null)
                {
                    chestDesc["build_requirement"] = MakeDict("type", "level", "level", 2L);
                }

                string[] starterWorkbenches = new[] { "workbench_bonfire", "workbench_gardenbed", "workbench_watercatcher" };
                for (int i = 0; i < starterWorkbenches.Length; i++)
                {
                    Dictionary<string, object> wbDesc = MaterializeMutableEntry(builderFurnitures, starterWorkbenches[i]);
                    if (wbDesc != null)
                    {
                        wbDesc["build_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            IDictionary<string, object> builderGrades = MaterializeSectionShallow(repositories, "builder_grades");
            if (builderGrades != null)
            {
                string[] freeWoodGrades = new[]
                {
                    "wood_foundation",
                    "wood_simple_wall",
                    "wood_door_wall",
                    "wood_window_wall",
                    "cultist_wood_foundation"
                };
                for (int i = 0; i < freeWoodGrades.Length; i++)
                {
                    Dictionary<string, object> gradeDesc = MaterializeMutableEntry(builderGrades, freeWoodGrades[i]);
                    if (gradeDesc != null)
                    {
                        gradeDesc["build_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            IDictionary<string, object> gradeViews = MaterializeSectionShallow(repositories, "grade_views");
            if (gradeViews != null)
            {
                string[] freeWoodViews = new[]
                {
                    "wood_foundation",
                    "wood_simple_wall",
                    "wood_door_wall",
                    "wood_window_wall"
                };
                for (int i = 0; i < freeWoodViews.Length; i++)
                {
                    Dictionary<string, object> gvDesc = MaterializeMutableEntry(gradeViews, freeWoodViews[i]);
                    if (gvDesc != null)
                    {
                        gvDesc["builder_requirement"] = MakeDict("type", "true");
                    }
                }
            }

            if (fv.TryGetValue("buildingsite_radiotable", out object radioObj) && radioObj is Dictionary<string, object> radioView)
            {
                radioView["builder_requirement"] = MakeDict("type", "and", "requirements", new List<object>
                {
                    MakeDict("type", "level", "level", 6L),
                    MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L)
                });
                radioView["block_reasons"] = new List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 6L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_radiotable", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label")
                };
            }

            if (fv.TryGetValue("buildingsite_chopper", out object chopperObj) && chopperObj is Dictionary<string, object> chopperView)
            {
                chopperView["builder_requirement"] = MakeDict("type", "and", "requirements", new List<object>
                {
                    MakeDict("type", "level", "level", 26L),
                    MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L),
                    MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L))
                });
                chopperView["block_reasons"] = new List<object>
                {
                    MakeDict("type", "level", "requirement", MakeDict("type", "level", "level", 26L), "priority", 10L, "description", "act_1_ui_lvl_requirement_description"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "furniture_count", "furniture_id", "buildingsite_chopper", "amount", 1L), "priority", 9L, "description", "craft_list_workbenches_limit_reach_label"),
                    MakeDict("type", "simple", "requirement", MakeDict("type", "not", "requirement", MakeDict("type", "resource", "resource", "motorcycle", "amount", 1L)), "priority", 8L, "description", "act_dialog_ui_completed_text")
                };
            }
        }

        private static void RewriteResearchDiscoveredToResearch(object node)
        {
            if (node is Dictionary<string, object> dict)
            {
                if (dict.TryGetValue("type", out object t) && t as string == "research_discovered")
                {
                    dict["type"] = "research";
                }
                foreach (object val in dict.Values)
                {
                    RewriteResearchDiscoveredToResearch(val);
                }
            }
            else if (node is List<object> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    RewriteResearchDiscoveredToResearch(list[i]);
                }
            }
        }
    }
}
