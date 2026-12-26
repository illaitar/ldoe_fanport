// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.LocationStatsSummarySenderBase
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Analytics.Event.Model;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public abstract class LocationStatsSummarySenderBase : ILocationStatsSummarySender
    {
        protected const string LocationSumAction = "location_sum";
        protected const string CountEnterKey = "count_enter";
        protected const string AtvEquipKey = "atv_equip";
        protected readonly GameManager Manager;

        // PORTED_RVA: 0x5f596d8
        protected LocationStatsSummarySenderBase(GameManager manager)
        {
            Manager = manager;
        }

        public abstract bool CanHandle(string locationId);

        public abstract void SendLocationSummaries(string locationId, CurrentLocationAnalyticsAggregatorModel aggregateModel);

        public abstract void SendPointOfInterestSummary(string locationId, string pointOfInterestId, CurrentLocationAnalyticsAggregatorModel aggregateModel);

        // PORTED_RVA: 0x5f5a0d0
        protected static Dictionary<string, object> CreateSummaryData(string locationPoint, LocationAnalyticsAggregatorModel aggregatedAnalytics, int countEnter)
        {
            Dictionary<string, object> rawData = new Dictionary<string, object>();
            rawData[CountEnterKey] = countEnter;
            rawData["location_point"] = locationPoint;
            rawData[LocationsAnalyticsAggregatorModel.MinutesOnLocationKey] = (int)Math.Round((float)aggregatedAnalytics.LocationTime / 60f);
            rawData[AtvEquipKey] = string.IsNullOrEmpty(aggregatedAnalytics.BikeEquipId) ? LocationAnalyticsAggregatorModel.EmptyBikeEquip : aggregatedAnalytics.BikeEquipId;
            return rawData;
        }

        // PORTED_RVA: 0x5f5a344
        protected static void FillAnalyticsValues(IDictionary<string, object> rawData, LocationAnalyticsAggregatorModel aggregatedAnalytics, ICollection<string> ignoredKeys)
        {
            foreach (string key in aggregatedAnalytics.AnalyticModels.Keys)
            {
                if (!ignoredKeys.Contains(key) && aggregatedAnalytics.AnalyticModels.TryGetValue(key, out AnalyticsValueDataModel valueModel))
                {
                    rawData[key] = LocationsAnalyticsAggregatorModel.GetAnalyticsValue(key, valueModel.Value);
                }
            }
        }

        // PORTED_RVA: 0x5f5a648
        protected static void FillDefaultValues(IDictionary<string, object> rawData, IDictionary<string, object> defaultValues)
        {
            foreach (KeyValuePair<string, object> pair in defaultValues)
            {
                if (!rawData.ContainsKey(pair.Key))
                {
                    rawData[pair.Key] = pair.Value;
                }
            }
        }

        // PORTED_RVA: 0x5f5a9f4
        protected void SendSummary(string category, string action, IDictionary<string, object> rawData, bool sendToFluent = true, bool sendToD2D = true)
        {
            Manager.AnalyticsManager.CustomTrack(sendToFluent, sendToD2D, category, action, string.Empty, 1, string.Empty, rawData);
        }
    }
}
