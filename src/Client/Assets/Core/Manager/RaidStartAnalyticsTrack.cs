// PORTED_CLASS: Assets.Core.Manager.RaidStartAnalyticsTrack
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager
{
    public static class RaidStartAnalyticsTrack
    {
        // PORTED_RVA: 0x5775194
        public static bool IsSupportedLocation(RaidStartAnalyticsDescription description, string globalMapLocationId)
        {
            if (description == null)
            {
                return false;
            }

            return description.Locations.Contains(globalMapLocationId);
        }

        // PORTED_RVA: 0x5775200
        public static Dictionary<string, object> BuildFields(RaidStartAnalyticsDescription description, LocationModel location)
        {
            if (description == null || location == null)
            {
                return null;
            }

            Dictionary<string, int> counts = CreateEmptyCounts(description);
            int totalWalls = 0;

            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures.Values)
            {
                string id = furniture.Description.Id;
                if (description.FurnitureFieldsById.TryGetValue(id, out string furnitureField))
                {
                    counts[furnitureField]++;
                }

                if (description.WallFurnitureFieldsById.TryGetValue(id, out string wallField) && counts.ContainsKey(wallField))
                {
                    counts[wallField]++;
                    totalWalls++;
                }
            }

            foreach (DragBoxObjectModel dragBox in location.DragBoxObjects)
            {
                if (description.DragBoxFieldsById.TryGetValue(dragBox.DragBoxObjectId, out string dragBoxField))
                {
                    counts[dragBoxField]++;
                }
            }

            foreach (IGradableBuilding wall in location.BuilderModel.Walls.Values)
            {
                int gradeIndex = wall.GradeIndex;
                if (gradeIndex >= 0 && gradeIndex < 5)
                {
                    string wallKey = string.Format("wall_t{0}", gradeIndex + 1);
                    counts[wallKey]++;
                }

                totalWalls++;
            }

            int totalObjects = 0;
            foreach (string field in description.ObjectFields)
            {
                totalObjects += counts[field];
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("raid_id", location.LifecycleId);
            result.Add("location", location.Description.Id);
            result.Add("total_walls", totalWalls);
            result.Add("total_objects", totalObjects);

            foreach (string field in description.ObjectFields)
            {
                result.Add(field, counts[field]);
            }

            result.Add("wall_t1", counts["wall_t1"]);
            result.Add("wall_t2", counts["wall_t2"]);
            result.Add("wall_t3", counts["wall_t3"]);
            result.Add("wall_t4", counts["wall_t4"]);
            result.Add("wall_t5", counts["wall_t5"]);

            return result;
        }

        // PORTED_RVA: 0x5785010
        private static Dictionary<string, int> CreateEmptyCounts(RaidStartAnalyticsDescription description)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string field in description.ObjectFields)
            {
                counts[field] = 0;
            }

            counts["wall_t1"] = 0;
            counts["wall_t2"] = 0;
            counts["wall_t3"] = 0;
            counts["wall_t4"] = 0;
            counts["wall_t5"] = 0;

            return counts;
        }
    }
}
