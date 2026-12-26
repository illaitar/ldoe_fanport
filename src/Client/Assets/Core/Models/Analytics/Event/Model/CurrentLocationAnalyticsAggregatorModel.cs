// PORTED_CLASS: Assets.Core.Models.Analytics.Event.Model.CurrentLocationAnalyticsAggregatorModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Analytics.Event.Model
{
    public class CurrentLocationAnalyticsAggregatorModel : IModel, ISerializableObject
    {
        public const string LocationIdKey = "location_point";
        public const string SeedKey = "generation_seed";
        public const string LocationAggregatedModelsKey = "location_aggregated_models";
        public const string LocationCreationCounts = "location_creation_counts";

        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5f6023c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f60244
        // PORTED_RVA: 0x5f6024c
        public int GenerationSeed { get; set; }

        // PORTED_RVA: 0x5f60254
        // PORTED_RVA: 0x5f6025c
        public int LocationEnterCount { get; set; }

        // PORTED_RVA: 0x5f60264
        public SerializedDictionary<LocationAnalyticsAggregatorModel> LocationAggregatedModels { get; } = new SerializedDictionary<LocationAnalyticsAggregatorModel>();

        // PORTED_RVA: 0x5f6026c
        public CurrentLocationAnalyticsAggregatorModel(ITsNow tsNow, IDictionary<string, object> initNode)
        {
            _tsNow = tsNow;
            GenerationSeed = initNode.GetInt(SeedKey, 0);
            LocationEnterCount = initNode.GetInt(LocationCreationCounts, 0);
            if (!initNode.ContainsKey(LocationAggregatedModelsKey))
            {
                return;
            }
            IDictionary<string, object> modelsNode = initNode.GetNode(LocationAggregatedModelsKey);
            foreach (string key in modelsNode.Keys)
            {
                LocationAggregatedModels[key] = new LocationAnalyticsAggregatorModel(_tsNow, modelsNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5f60d94
        public void CustomTrack(string locationId, string label, float value = 1f)
        {
            GetAggregateModel(locationId, LocationAggregatedModels).CustomTrack(label, value);
        }

        // PORTED_RVA: 0x5f60f10
        public void SetBikeEquipId(string locationId, string bikeEquipId)
        {
            LocationAnalyticsAggregatorModel model = GetAggregateModel(locationId, LocationAggregatedModels);
            if (string.IsNullOrEmpty(model.BikeEquipId))
            {
                model.BikeEquipId = bikeEquipId;
            }
        }

        // PORTED_RVA: 0x5f60f64
        public void EnterInLocation(string locationId)
        {
            GetAggregateModel(locationId, LocationAggregatedModels)?.EnterInLocation();
        }

        // PORTED_RVA: 0x5f599f8
        public void ExitFromLocation(string locationId)
        {
            GetAggregateModel(locationId, LocationAggregatedModels)?.ExitFromLocation();
        }

        // PORTED_RVA: 0x5f6104c
        public void Clear()
        {
            LocationAggregatedModels.Clear();
        }

        // PORTED_RVA: 0x5f5c498
        public void RemoveAggregateModel(string locationId)
        {
            if (!string.IsNullOrEmpty(locationId))
            {
                LocationAggregatedModels.Remove(locationId);
            }
        }

        // PORTED_RVA: 0x5f6109c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(SeedKey, GenerationSeed);
            writer.NextValue();
            writer.WriteKeyValue(LocationCreationCounts, LocationEnterCount);
            if (LocationAggregatedModels.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey(LocationAggregatedModelsKey);
                writer.WriteValue(LocationAggregatedModels);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f60dc8
        private LocationAnalyticsAggregatorModel GetAggregateModel(string locationId, SerializedDictionary<LocationAnalyticsAggregatorModel> models)
        {
            if (!models.TryGetValue(locationId, out LocationAnalyticsAggregatorModel model))
            {
                model = new LocationAnalyticsAggregatorModel(_tsNow, new Dictionary<string, object>());
                models.Add(locationId, model);
            }
            return model;
        }
    }
}
