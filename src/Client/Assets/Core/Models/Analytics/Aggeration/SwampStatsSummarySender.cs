// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.SwampStatsSummarySender
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Event.Model;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class SwampStatsSummarySender : LocationStatsSummarySenderBase
    {
        private const string SwampAtvCategory = "swamp_atv_stats";
        private const string SwampRegionCategory = "swamp_region_stats";
        private const string SwampAtvLocationKey = "Swamp_Atv";

        private static readonly HashSet<string> IgnoredKeys;
        private readonly IDictionary<string, object> _keysDefaultValues = new Dictionary<string, object>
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
            { "reputation_item", 0 },
            { AtvEquipKey, LocationAnalyticsAggregatorModel.EmptyBikeEquip },
            { LocationsAnalyticsAggregatorModel.MinutesOnLocationKey, 0 },
            { LocationsAnalyticsAggregatorModel.ProgressKey, 0 },
        };

        // PORTED_RVA: 0x5f5c770
        static SwampStatsSummarySender()
        {
            IgnoredKeys = new HashSet<string>
            {
                LocationsAnalyticsAggregatorModel.LootObjectUseKey,
                LocationsAnalyticsAggregatorModel.TotalObjectUseKey,
            };
        }

        // PORTED_RVA: 0x5f5bd24
        public SwampStatsSummarySender(GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x5f5c114
        public override bool CanHandle(string locationId)
        {
            return !string.IsNullOrEmpty(GetCategory(locationId));
        }

        // PORTED_RVA: 0x5f5c134
        private string GetCategory(string locationId)
        {
            if (!string.IsNullOrEmpty(locationId))
            {
                if (locationId.Contains(SwampAtvLocationKey))
                {
                    return SwampAtvCategory;
                }
                if (Manager.References.Analytics.SwampRegionStatsLocations.Contains(locationId))
                {
                    return SwampRegionCategory;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5f5c230
        public override void SendLocationSummaries(string locationId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
            if (aggregateModel.LocationAggregatedModels.TryGetValue(locationId, out LocationAnalyticsAggregatorModel aggregatedAnalytics)
                && aggregatedAnalytics.LocationTime > 0.0)
            {
                string category = GetCategory(locationId);
                Dictionary<string, object> summaryData = CreateSwampSummaryData(locationId, aggregateModel, aggregatedAnalytics);
                SendSummary(category, LocationSumAction, summaryData);
            }
        }

        // PORTED_RVA: 0x5f5c310
        private Dictionary<string, object> CreateSwampSummaryData(string locationPoint, CurrentLocationAnalyticsAggregatorModel aggregateModel, LocationAnalyticsAggregatorModel aggregatedAnalytics)
        {
            Dictionary<string, object> rawData = CreateSummaryData(locationPoint, aggregatedAnalytics, aggregateModel.LocationEnterCount);
            FillLootProgress(rawData, aggregatedAnalytics);
            FillAnalyticsValues(rawData, aggregatedAnalytics, IgnoredKeys);
            FillDefaultValues(rawData, _keysDefaultValues);
            return rawData;
        }

        // PORTED_RVA: 0x5f5c3c8
        public override void SendPointOfInterestSummary(string locationId, string pointOfInterestId, CurrentLocationAnalyticsAggregatorModel aggregateModel)
        {
            if (aggregateModel.LocationAggregatedModels.TryGetValue(pointOfInterestId, out LocationAnalyticsAggregatorModel aggregatedAnalytics))
            {
                string category = GetCategory(locationId);
                Dictionary<string, object> summaryData = CreateSwampSummaryData(pointOfInterestId, aggregateModel, aggregatedAnalytics);
                SendSummary(category, locationId, summaryData);
                aggregateModel.RemoveAggregateModel(pointOfInterestId);
            }
        }

        // PORTED_RVA: 0x5f5c50c
        private static void FillLootProgress(IDictionary<string, object> rawData, LocationAnalyticsAggregatorModel aggregatedAnalytics)
        {
            if (!aggregatedAnalytics.AnalyticModels.TryGetValue(LocationsAnalyticsAggregatorModel.TotalObjectUseKey, out AnalyticsValueDataModel totalModel))
            {
                return;
            }
            float used = 0f;
            if (aggregatedAnalytics.AnalyticModels.TryGetValue(LocationsAnalyticsAggregatorModel.LootObjectUseKey, out AnalyticsValueDataModel usedModel))
            {
                used = usedModel.Value;
            }
            float progress = used / totalModel.Value * 100f;
            if (totalModel.Value <= 0f)
            {
                progress = 0f;
            }
            rawData[LocationsAnalyticsAggregatorModel.ProgressKey] = (int)Math.Round(progress);
        }
    }
}
