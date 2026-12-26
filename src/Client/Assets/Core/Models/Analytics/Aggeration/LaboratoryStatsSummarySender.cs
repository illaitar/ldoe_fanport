// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.LaboratoryStatsSummarySender
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Event.Model;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class LaboratoryStatsSummarySender : LocationStatsSummarySenderBase
    {
        private const string LaboratoryCategory = "laboratory_stats";
        private const string StorageId = "laboratory_stats_analytics";
        private const string LastCreationCountKey = "last_creation_count";
        private const string ExitCountKey = "exit_count";

        private static readonly HashSet<string> IgnoredKeys;
        private readonly IDictionary<string, object> _sectorKeysDefaultValues = new Dictionary<string, object>
        {
            { CountEnterKey, 0 },
            { "location_point", string.Empty },
            { "damage_deal", 0 },
            { "damage_get", 0 },
            { "melee_weapon", 0 },
            { "range_weapon", 0 },
            { "throwing_weapon", 0 },
            { "land_mine_weapon", 0 },
            { "armor", 0 },
            { "gasoline", 0 },
            { AtvEquipKey, LocationAnalyticsAggregatorModel.EmptyBikeEquip },
            { LocationsAnalyticsAggregatorModel.MinutesOnLocationKey, 0 },
            { LocationsAnalyticsAggregatorModel.ProgressKey, 0 },
            { "currency", 0 },
        };

        // PORTED_RVA: 0x5f592b8
        private LaboratoryStatsAnalyticsDescription Description => Manager.References.Analytics.LaboratoryStats;

        // PORTED_RVA: 0x5f5aaa8
        static LaboratoryStatsSummarySender()
        {
            IgnoredKeys = new HashSet<string>
            {
                LocationsAnalyticsAggregatorModel.LootObjectUseKey,
                LocationsAnalyticsAggregatorModel.TotalObjectUseKey,
                "lab_rooms_passed",
            };
        }

        // PORTED_RVA: 0x5f592e8
        public LaboratoryStatsSummarySender(GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x5f59708
        public override bool CanHandle(string locationId)
        {
            return !string.IsNullOrEmpty(locationId) && locationId == Description.GlobalMapLocationId;
        }

        // PORTED_RVA: 0x5f59760
        public override void SendLocationSummaries(string locationId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
            LaboratoryStatsAnalyticsDescription description = Description;
            if (aggregateModel.LocationAggregatedModels.TryGetValue(description.LocationId, out LocationAnalyticsAggregatorModel locationModel))
            {
                aggregateModel.ExitFromLocation(description.LocationId);
                if (locationModel.LocationTime > 0.0)
                {
                    int countEnter = GetCountEnter(description);
                    int progress = GetRoomsProgress(description, locationModel);
                    IDictionary<string, object> locationDefaults = GetLocationDefaultValues(description);
                    SendLaboratorySummary(LocationSumAction, description.LocationId, locationModel, countEnter, progress, locationDefaults);
                    foreach (string sectorId in description.SectorIds)
                    {
                        if (aggregateModel.LocationAggregatedModels.TryGetValue(sectorId, out LocationAnalyticsAggregatorModel sectorModel))
                        {
                            aggregateModel.ExitFromLocation(sectorId);
                            SendLaboratorySummary(description.LocationId, sectorId, sectorModel, countEnter, progress, _sectorKeysDefaultValues);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f59a1c
        private int GetCountEnter(LaboratoryStatsAnalyticsDescription description)
        {
            PlayerStorageModel statsModel = Manager.Player.PlayerStorages.GetModel(StorageId);
            PlayerStorageModel creationCountsModel = Manager.Player.PlayerStorages.GetModel("location_creation_counts");
            int creationCount = creationCountsModel.PropertiesNode.GetInt(description.CountEnterLocationId, 0);
            int exitCount = statsModel.PropertiesNode.GetInt(ExitCountKey, 0);
            int lastCreationCount = statsModel.PropertiesNode.GetInt(LastCreationCountKey, 0);
            if (lastCreationCount != creationCount)
            {
                statsModel.PropertiesNode[LastCreationCountKey] = creationCount;
                exitCount = 0;
            }
            exitCount++;
            statsModel.PropertiesNode[ExitCountKey] = exitCount;
            statsModel.SetChanged();
            return exitCount;
        }

        // PORTED_RVA: 0x5f59bf8
        private static int GetRoomsProgress(LaboratoryStatsAnalyticsDescription description, LocationAnalyticsAggregatorModel laboratoryAnalytics)
        {
            int count = description.RoomTriggers.Count;
            if (count < 1)
            {
                return 0;
            }
            float passed = 0f;
            if (laboratoryAnalytics.AnalyticModels.TryGetValue("lab_rooms_passed", out AnalyticsValueDataModel valueModel))
            {
                passed = valueModel.Value * 100f;
            }
            int progress = (int)Math.Round(passed / count);
            return Math.Clamp(progress, 0, 100);
        }

        // PORTED_RVA: 0x5f59da0
        private IDictionary<string, object> GetLocationDefaultValues(LaboratoryStatsAnalyticsDescription description)
        {
            Dictionary<string, object> defaults = new Dictionary<string, object>(_sectorKeysDefaultValues);
            foreach (string sectorKey in description.SectorCompleteTriggers.Values)
            {
                defaults[sectorKey] = 0;
            }
            return defaults;
        }

        // PORTED_RVA: 0x5f59f88
        private void SendLaboratorySummary(string action, string locationPoint, LocationAnalyticsAggregatorModel aggregatedAnalytics, int countEnter, int progress, IDictionary<string, object> defaultValues)
        {
            Dictionary<string, object> rawData = CreateSummaryData(locationPoint, aggregatedAnalytics, countEnter);
            rawData[LocationsAnalyticsAggregatorModel.ProgressKey] = progress;
            FillAnalyticsValues(rawData, aggregatedAnalytics, IgnoredKeys);
            FillDefaultValues(rawData, defaultValues);
            SendSummary(LaboratoryCategory, action, rawData);
        }

        // PORTED_RVA: 0x5f5a0cc
        public override void SendPointOfInterestSummary(string locationId, string pointOfInterestId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
        }
    }
}
