// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.RaidStatsSummarySender
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Event.Model;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public sealed class RaidStatsSummarySender : LocationStatsSummarySenderBase
    {
        // PORTED_RVA: 0x5f5ad2c
        private RaidStartAnalyticsDescription StartDescription => Manager.References.Analytics.RaidStart;

        // PORTED_RVA: 0x5f5ad5c
        private RaidStatsAnalyticsDescription StatsDescription => Manager.References.Analytics.RaidStats;

        // PORTED_RVA: 0x5f5ad8c
        public RaidStatsSummarySender(GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x5f5adbc
        public override bool CanHandle(string locationId)
        {
            return !string.IsNullOrEmpty(locationId) && StatsDescription.GlobalMapLocations.Contains(locationId);
        }

        // PORTED_RVA: 0x5f5ae40
        public override void SendLocationSummaries(string locationId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
            if (!CanHandle(locationId))
            {
                return;
            }
            PlayerStorageModel storage = Manager.Player.PlayerStorages.GetModel("halloween_26_raid_stats_analytics");
            string raidId = storage.PropertiesNode.GetString("raid_id_" + locationId, string.Empty);
            string raidLocationId = storage.PropertiesNode.GetString("raid_location_" + locationId, string.Empty);
            if (string.IsNullOrEmpty(raidId) || string.IsNullOrEmpty(raidLocationId))
            {
                return;
            }
            if (!aggregateModel.LocationAggregatedModels.TryGetValue(locationId, out LocationAnalyticsAggregatorModel locationAnalytics))
            {
                return;
            }
            int countEnter = GetCountEnter(locationId, raidId);
            Dictionary<string, object> fields = BuildFields(StartDescription, StatsDescription, locationAnalytics, raidId, raidLocationId, countEnter);
            SendSummary(StatsDescription.Category, string.Empty, fields, StatsDescription.SendToFluent, StatsDescription.SendToDevToDev);
        }

        // PORTED_RVA: 0x5f5b988
        public override void SendPointOfInterestSummary(string locationId, string pointOfInterestId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
        }

        // PORTED_RVA: 0x5f5b088
        private int GetCountEnter(string locationId, string raidId)
        {
            PlayerStorageModel storage = Manager.Player.PlayerStorages.GetModel("halloween_26_raid_stats_analytics");
            string lastRaidIdKey = "last_raid_id_" + locationId;
            string exitCountKey = "exit_count_" + locationId;
            int exitCount = storage.PropertiesNode.GetInt(exitCountKey, 0);
            string lastRaidId = storage.PropertiesNode.GetString(lastRaidIdKey, string.Empty);
            if (lastRaidId != raidId)
            {
                storage.PropertiesNode[lastRaidIdKey] = raidId;
                exitCount = 0;
            }
            exitCount++;
            storage.PropertiesNode[exitCountKey] = exitCount;
            storage.SetChanged();
            return exitCount;
        }

        // PORTED_RVA: 0x5f5b238
        private static Dictionary<string, object> BuildFields(RaidStartAnalyticsDescription startDescription, RaidStatsAnalyticsDescription statsDescription, LocationAnalyticsAggregatorModel locationAnalytics, string raidId, string raidLocationId, int countEnter)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "raid_id", raidId },
                { "location", raidLocationId },
                { CountEnterKey, countEnter },
            };
            int wallsTotal = 0;
            foreach (string wallField in WallFields())
            {
                int val = GetAnalyticsValue(locationAnalytics, wallField);
                fields[wallField] = val;
                wallsTotal += val;
            }
            fields["progress_walls"] = wallsTotal;
            int objectsTotal = 0;
            foreach (string objectField in startDescription.ObjectFields)
            {
                int val = GetAnalyticsValue(locationAnalytics, objectField);
                fields[objectField] = val;
                objectsTotal += val;
            }
            fields["progress_objects"] = objectsTotal;
            foreach (string toolField in statsDescription.ToolUsagesByField.Keys)
            {
                fields[toolField] = GetAnalyticsValue(locationAnalytics, toolField);
            }
            fields["reputation"] = GetAnalyticsValue(locationAnalytics, "reputation_item");
            return fields;
        }

        // PORTED_RVA: 0x5f5b9f8
        private static int GetAnalyticsValue(LocationAnalyticsAggregatorModel locationAnalytics, string field)
        {
            if (locationAnalytics.AnalyticModels.TryGetValue(field, out AnalyticsValueDataModel model))
            {
                return LocationsAnalyticsAggregatorModel.GetAnalyticsValue(field, model.Value);
            }
            return 0;
        }

        // PORTED_RVA: 0x5f5b98c
        private static IEnumerable<string> WallFields()
        {
            yield return "wall_t1";
            yield return "wall_t2";
            yield return "wall_t3";
            yield return "wall_t4";
            yield return "wall_t5";
        }
    }
}
