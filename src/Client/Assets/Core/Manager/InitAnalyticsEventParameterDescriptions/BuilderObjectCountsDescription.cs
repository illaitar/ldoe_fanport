// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.BuilderObjectCountsDescription
using Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class BuilderObjectCountsDescription : global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsMultipleParametersDescription
    {
        private const string Chests = "base_chests_total";
        private const string Traps = "base_traps_total";
        private const string Workbenches = "base_workbench_total";
        private const string Furniture = "base_furniture_total";
        private const string Decor = "base_decor_total";
        private const string Other = "base_other_total";
        private readonly global::System.Collections.Generic.IReadOnlyList<string> _gradeIds;
        private readonly string _locationId;

        // PORTED_RVA: 0x58c22c8
        public BuilderObjectCountsDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            _gradeIds = descrNode.GetStringList("grade_ids");
            _locationId = descrNode.GetString("location_id", "home");
        }

        // PORTED_RVA: 0x58c2390
        public void AppendFields(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.IDictionary<string, object> fields)
        {
            global::System.Collections.Generic.Dictionary<string, int> counts = new global::System.Collections.Generic.Dictionary<string, int>
            {
                [Chests] = 0,
                [Traps] = 0,
                [Workbenches] = 0,
                [Furniture] = 0,
                [Decor] = 0,
                [Other] = 0
            };

            foreach (string gradeId in _gradeIds)
            {
                counts.Add(gradeId, 0);
            }

            int total = 0;
            if (manager.Player.Context.GlobalMap.TryGetLocation(_locationId, out global::Assets.Core.Models.Users.LocationModel location) && location.BuilderModel != null)
            {
                global::Assets.Core.Models.Builder.Building.Views.StructureViews furnitureViews = manager.References.FurnitureViews;
                foreach (global::Assets.Core.Models.Builder.Building.IBuilding building in location.BuilderModel.IterateBuildings())
                {
                    total++;
                    if (building is global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furnitureBuilding)
                    {
                        string group = GetFurnitureGroup(furnitureBuilding.FurnitureDescription, furnitureViews);
                        counts[group] = counts[group] + 1;
                    }
                    else if (building is global::Assets.Core.Models.Builder.Building.IGradableBuilding gradableBuilding)
                    {
                        if (counts.TryGetValue(gradableBuilding.CurrentGradeDescription.Id, out int count))
                        {
                            counts[gradableBuilding.CurrentGradeDescription.Id] = count + 1;
                        }
                    }
                }
            }

            fields.Add("base_objects_total", total);
            foreach (global::System.Collections.Generic.KeyValuePair<string, int> pair in counts)
            {
                fields.Add(pair.Key, pair.Value);
            }
        }

        // PORTED_RVA: 0x58c3020
        private static string GetFurnitureGroup(global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription description, global::Assets.Core.Models.Builder.Building.Views.StructureViews furnitureViews)
        {
            switch (description.Type)
            {
                case "decoration":
                    return furnitureViews.TryGetValue(description.Id, out global::Assets.Core.Models.Builder.Building.Views.StructureView view) && view.Tags.Contains("new_builder_useful")
                        ? Furniture
                        : Decor;
                case "player_inventory_storage":
                case "resource":
                case "improvable_container":
                case "gradable_container":
                case "weapon_stand":
                case "container":
                case "drag_box_container":
                case "safe_container":
                    return Chests;
                case "drag_box_open_workbench":
                case "workbench":
                case "multi_workbench":
                case "shredder":
                    return Workbenches;
                case "trap":
                case "turret":
                    return Traps;
                case "spawn_point":
                case "bush":
                case "collection":
                case "dummy":
                case "plant":
                    return Furniture;
                default:
                    return Other;
            }
        }
    }
}
