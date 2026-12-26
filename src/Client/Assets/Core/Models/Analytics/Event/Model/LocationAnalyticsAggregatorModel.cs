// PORTED_CLASS: Assets.Core.Models.Analytics.Event.Model.LocationAnalyticsAggregatorModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Analytics.Event.Model
{
    public class LocationAnalyticsAggregatorModel : IModel, ISerializableObject
    {
        public const string EmptyBikeEquip = "empty";
        private const string ModelsKey = "analytics_models";
        private const string LocationTimeKey = "location_time";
        private const string StartTsKey = "start_time";

        private readonly double _startTs;
        private double _lastSerializationTs;
        private bool _onLocation;
        private readonly ITsNow _tsNow;

        // PORTED_RVA: 0x5f61468
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f61470
        // PORTED_RVA: 0x5f61478
        public string BikeEquipId { get; set; }

        // PORTED_RVA: 0x5f61480
        // PORTED_RVA: 0x5f61488
        public double LocationTime { get; private set; }

        // PORTED_RVA: 0x5f61490
        public SerializedDictionary<AnalyticsValueDataModel> AnalyticModels { get; } = new SerializedDictionary<AnalyticsValueDataModel>();

        // PORTED_RVA: 0x5f60774
        public LocationAnalyticsAggregatorModel(ITsNow tsNow, IDictionary<string, object> initNode)
        {
            _tsNow = tsNow;
            BikeEquipId = initNode.GetString("bike_equip", string.Empty);
            _startTs = initNode.GetDouble(StartTsKey, _tsNow.Now);
            LocationTime = initNode.GetFloat(LocationTimeKey, 0f);
            if (!initNode.ContainsKey(ModelsKey))
            {
                return;
            }
            _lastSerializationTs = _tsNow.Now;
            IDictionary<string, object> modelsNode = initNode.GetNode(ModelsKey);
            foreach (string key in modelsNode.Keys)
            {
                AnalyticModels[key] = new AnalyticsValueDataModel(modelsNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5f60ee0
        public void CustomTrack(string label, float value = 1f)
        {
            GetDataModel(label).AddValue(value);
        }

        // PORTED_RVA: 0x5f60f84
        public void EnterInLocation()
        {
            _lastSerializationTs = _tsNow.Now;
            _onLocation = true;
        }

        // PORTED_RVA: 0x5f61034
        public void ExitFromLocation()
        {
            UpdateTimeInLocation();
            _onLocation = false;
        }

        // PORTED_RVA: 0x5f61498
        private AnalyticsValueDataModel GetDataModel(string label)
        {
            if (!AnalyticModels.TryGetValue(label, out AnalyticsValueDataModel model))
            {
                model = new AnalyticsValueDataModel(new Dictionary<string, object>());
                AnalyticModels.Add(label, model);
            }
            return model;
        }

        // PORTED_RVA: 0x5f61664
        private double GetTsDiffFromLastSave()
        {
            if (_startTs == 0.0)
            {
                return 0.0;
            }
            return _tsNow.Now - (_lastSerializationTs == 0.0 ? _startTs : _lastSerializationTs);
        }

        // PORTED_RVA: 0x5f615a0
        private void UpdateTimeInLocation()
        {
            if (_onLocation)
            {
                LocationTime += GetTsDiffFromLastSave();
                _lastSerializationTs = _tsNow.Now;
            }
        }

        // PORTED_RVA: 0x5f61790
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("bike_equip", BikeEquipId);
            UpdateTimeInLocation();
            writer.NextValue();
            writer.WriteKeyValue(LocationTimeKey, LocationTime);
            writer.NextValue();
            writer.WriteKeyValue(StartTsKey, _startTs);
            if (AnalyticModels.Count > 0)
            {
                writer.NextValue();
                writer.WriteKey(ModelsKey);
                writer.WriteValue(AnalyticModels);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
