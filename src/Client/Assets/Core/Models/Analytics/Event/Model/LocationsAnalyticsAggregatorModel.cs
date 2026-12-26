// PORTED_CLASS: Assets.Core.Models.Analytics.Event.Model.LocationsAnalyticsAggregatorModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Analytics.Event.Model
{
    public class LocationsAnalyticsAggregatorModel : IModel, ISerializableObject
    {
        public const string LootObjectUseKey = "use_loot_objects";
        public const string TotalObjectUseKey = "total_loot_objects";
        public const string ProgressKey = "progress";
        public const string MinutesOnLocationKey = "minuts_on_location";
        private const string ExplorationCategory = "exploration_stats";
        private IDictionary<string, object> _keysDefaultValues;
        private readonly SerializedDictionary<CurrentLocationAnalyticsAggregatorModel> _locationsAnalyticModels;
        private readonly HashSet<string> _pointsOfInterests;
        private readonly HashSet<string> _virtualPointsOfInterests;
        private readonly IReadOnlyList<ILocationStatsSummarySender> _summarySenders;
        private readonly GameManager _manager;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x5f6442c
            get => true;
        }

        public bool HasValue
        {
            // PORTED_RVA: 0x5f64434
            get => _locationsAnalyticModels.Any(pack => pack.Value.IsSerializable);
        }

        // PORTED_RVA: 0x5f64530
        public LocationsAnalyticsAggregatorModel(GameManager manager, IDictionary<string, object> initNode, IReadOnlyList<ILocationStatsSummarySender> summarySenders)
        {
            _keysDefaultValues = new Dictionary<string, object>
            {
                { "damage_deal", 0 },
                { "damage_get", 0 },
                { "melee_weapon", 0 },
                { "range_weapon", 0 },
                { "throwing_weapon", 0 },
                { "land_mine_weapon", 0 },
                { "armor", 0 },
                { "gasoline", 0 },
                { "reputation_item", 0 },
                { "bike_equip", "empty" },
                { MinutesOnLocationKey, 0 }
            };
            _locationsAnalyticModels = new SerializedDictionary<CurrentLocationAnalyticsAggregatorModel>();
            _pointsOfInterests = new HashSet<string>();
            _virtualPointsOfInterests = new HashSet<string>();
            _manager = manager;
            _summarySenders = summarySenders;

            foreach (string key in initNode.Keys)
            {
                _locationsAnalyticModels[key] = new CurrentLocationAnalyticsAggregatorModel(_manager.TsNow, initNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5f641c8
        public void SetLocationSeed(string locationId, int seed)
        {
            GetAggregateModel(locationId).GenerationSeed = seed;
        }

        // PORTED_RVA: 0x5f641e8
        public void SetLocationEnterCount(string locationId, int enterCount)
        {
            GetAggregateModel(locationId).LocationEnterCount = enterCount;
        }

        // PORTED_RVA: 0x5f62ad4
        public void SetBikeEquipId(string locationId, string pointOfInterest, string bikeEquipId)
        {
            CurrentLocationAnalyticsAggregatorModel model = GetAggregateModel(locationId);
            string key = string.IsNullOrEmpty(pointOfInterest) ? locationId : pointOfInterest;
            model.SetBikeEquipId(key, bikeEquipId);
        }

        // PORTED_RVA: 0x5f62b2c
        public void TrySentLocationAnalytic()
        {
            if (!_manager.Player.GlobalMapMovement.IsHomeLocation)
            {
                return;
            }

            foreach (KeyValuePair<string, CurrentLocationAnalyticsAggregatorModel> pair in _locationsAnalyticModels)
            {
                FinishAggregateEvents(pair.Key, false);
                pair.Value.Clear();
            }

            _locationsAnalyticModels.Clear();
        }

        // PORTED_RVA: 0x5f51878
        public void CustomTrack(string locationId, string label, float value = 1f, string pointOfInterest = "")
        {
            if (string.IsNullOrEmpty(locationId))
            {
                return;
            }

            float trackedValue = label == "damage_get" ? Math.Abs(value) : value;
            CurrentLocationAnalyticsAggregatorModel model = GetAggregateModel(locationId);
            model?.CustomTrack(locationId, label, trackedValue);
            TrackPointsOfInterests(model, label, trackedValue, pointOfInterest);
        }

        // PORTED_RVA: 0x5f62b28
        public void StartAggregateEvents(string locationId)
        {
            GetAggregateModel(locationId).EnterInLocation(locationId);
        }

        // PORTED_RVA: 0x5f62d0c
        public void FinishAggregateEvents(string locationId, bool removeAfterSend = true)
        {
            ExitFromLocation(locationId);

            if (!_locationsAnalyticModels.TryGetValue(locationId, out CurrentLocationAnalyticsAggregatorModel aggregateModel))
            {
                return;
            }

            ILocationStatsSummarySender summarySender = GetSummarySender(locationId);
            if (summarySender != null)
            {
                summarySender.SendLocationSummaries(locationId, aggregateModel);
                _virtualPointsOfInterests.Clear();
            }
            else
            {
                foreach (string pointKey in aggregateModel.LocationAggregatedModels.Keys)
                {
                    Dictionary<string, object> rawData = new Dictionary<string, object>
                    {
                        { "generation_seed", aggregateModel.GenerationSeed },
                        { "location_creation_counts", aggregateModel.LocationEnterCount },
                        { "location_point", pointKey }
                    };

                    if (aggregateModel.LocationAggregatedModels.TryGetValue(pointKey, out LocationAnalyticsAggregatorModel pointModel))
                    {
                        if (!string.IsNullOrEmpty(pointModel.BikeEquipId))
                        {
                            rawData["bike_equip"] = pointModel.BikeEquipId;
                        }

                        if (pointModel.LocationTime > 0.0)
                        {
                            rawData[MinutesOnLocationKey] = (int)Math.Round((float)pointModel.LocationTime / 60f);
                            foreach (string key in pointModel.AnalyticModels.Keys)
                            {
                                if (pointModel.AnalyticModels.TryGetValue(key, out AnalyticsValueDataModel valueModel) && key != LootObjectUseKey)
                                {
                                    if (key == TotalObjectUseKey)
                                    {
                                        float usedCount = pointModel.AnalyticModels.TryGetValue(LootObjectUseKey, out AnalyticsValueDataModel usedModel) ? usedModel.Value : 0f;
                                        rawData[ProgressKey] = (int)Math.Round(usedCount / valueModel.Value * 100f);
                                    }
                                    else
                                    {
                                        rawData[key] = GetAnalyticsValue(key, valueModel.Value);
                                    }
                                }
                            }

                            foreach (KeyValuePair<string, object> defaultPair in _keysDefaultValues)
                            {
                                if (!rawData.ContainsKey(defaultPair.Key))
                                {
                                    rawData[defaultPair.Key] = defaultPair.Value;
                                }
                            }

                            string action = _manager.References.Analytics.AggregatedAnalyticsLocations.Contains(pointKey) ? "location_all" : pointKey;
                            _manager.AnalyticsManager.CustomTrack(true, true, ExplorationCategory, action, string.Empty, aggregateModel.LocationEnterCount, string.Empty, rawData);
                        }
                    }
                }
            }

            if (removeAfterSend)
            {
                RemoveLocationData(locationId);
            }
        }

        // PORTED_RVA: 0x5f628e4
        public void EnterInPointOfInterest(string locationId, string pointOfInterestId)
        {
            _pointsOfInterests.Add(pointOfInterestId);
            GetAggregateModel(locationId)?.EnterInLocation(pointOfInterestId);
        }

        // PORTED_RVA: 0x5f5171c
        public void EnterInVirtualPointOfInterest(string locationId, string pointOfInterestId)
        {
            _virtualPointsOfInterests.Add(pointOfInterestId);
            GetAggregateModel(locationId)?.EnterInLocation(pointOfInterestId);
        }

        // PORTED_RVA: 0x5f51798
        public void ExitFromVirtualPointOfInterest(string locationId, string pointOfInterestId)
        {
            _virtualPointsOfInterests.Remove(pointOfInterestId);

            if (_locationsAnalyticModels.TryGetValue(locationId, out CurrentLocationAnalyticsAggregatorModel model)
                && model.LocationAggregatedModels.ContainsKey(pointOfInterestId))
            {
                model.ExitFromLocation(pointOfInterestId);
            }
        }

        // PORTED_RVA: 0x5f62960
        public void ExitFromPointOfInterest(string locationId, string pointOfInterestId)
        {
            _pointsOfInterests.Remove(pointOfInterestId);

            if (_locationsAnalyticModels.TryGetValue(locationId, out CurrentLocationAnalyticsAggregatorModel model)
                && model.LocationAggregatedModels.ContainsKey(pointOfInterestId))
            {
                model.ExitFromLocation(pointOfInterestId);
                GetSummarySender(locationId)?.SendPointOfInterestSummary(locationId, pointOfInterestId, model);
            }
        }

        // PORTED_RVA: 0x5f63eac
        public void ResetPointsOfInterests()
        {
            _pointsOfInterests.Clear();
        }

        // PORTED_RVA: 0x5f64df0
        private void TrackPointsOfInterests(CurrentLocationAnalyticsAggregatorModel analyticModel, string label, float value = 1f, string pointOfInterest = "")
        {
            if (string.IsNullOrEmpty(pointOfInterest))
            {
                foreach (string virtualPointOfInterest in _virtualPointsOfInterests)
                {
                    analyticModel?.CustomTrack(virtualPointOfInterest, label, value);
                }

                foreach (string poi in _pointsOfInterests)
                {
                    analyticModel?.CustomTrack(poi, label, value);
                }
            }
            else
            {
                analyticModel?.CustomTrack(pointOfInterest, label, value);
            }
        }

        // PORTED_RVA: 0x5f650a4
        private ILocationStatsSummarySender GetSummarySender(string locationId)
        {
            return _summarySenders.FirstOrDefault(summarySender => summarySender.CanHandle(locationId));
        }

        // PORTED_RVA: 0x5f5abc8
        public static int GetAnalyticsValue(string key, float value)
        {
            int rounded = (int)Math.Round(value);
            return key == "damage_get" ? Math.Abs(rounded) : rounded;
        }

        // PORTED_RVA: 0x5f64cc4
        private CurrentLocationAnalyticsAggregatorModel GetAggregateModel(string locationId)
        {
            if (!_locationsAnalyticModels.TryGetValue(locationId, out CurrentLocationAnalyticsAggregatorModel model))
            {
                model = new CurrentLocationAnalyticsAggregatorModel(_manager.TsNow, new Dictionary<string, object>());
                _locationsAnalyticModels.Add(locationId, model);
            }

            return model;
        }

        // PORTED_RVA: 0x5f65060
        private void EnterInLocation(string locationId)
        {
            GetAggregateModel(locationId)?.EnterInLocation(locationId);
        }

        // PORTED_RVA: 0x5f65080
        private void ExitFromLocation(string locationId)
        {
            GetAggregateModel(locationId)?.ExitFromLocation(locationId);
        }

        // PORTED_RVA: 0x5f6518c
        private void RemoveLocationData(string locationId)
        {
            if (_locationsAnalyticModels.TryGetValue(locationId, out CurrentLocationAnalyticsAggregatorModel model))
            {
                model.Clear();
                _locationsAnalyticModels.Remove(locationId);
            }
        }

        // PORTED_RVA: 0x5f65238
        public void Serialize(ISerializeWriter writer)
        {
            if (HasValue)
            {
                writer.WriteValue(_locationsAnalyticModels);
            }
        }
    }
}
