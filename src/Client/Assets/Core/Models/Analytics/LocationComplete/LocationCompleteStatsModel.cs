// PORTED_CLASS: Assets.Core.Models.Analytics.LocationComplete.LocationCompleteStatsModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Analytics.LocationComplete
{
    public sealed class LocationCompleteStatsModel : IModel, ISerializableObject
    {
        private const string ActiveKey = "active";
        private const string LocationKey = "location";
        private const string SecondsKey = "seconds";
        private const string TransportKey = "transport";
        private const string CompanionKey = "companion";
        private const string DroneKey = "drone";
        private const string DogKey = "dog";
        private const string CountersKey = "counters";

        private readonly ITsNow _tsNow;
        private readonly Dictionary<string, float> _counters = new Dictionary<string, float>();
        private double _savedSeconds;
        private double _lastTs;

        // PORTED_RVA: 0x5f5eda4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f5edac
        // PORTED_RVA: 0x5f5edb4
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x5f5edbc
        // PORTED_RVA: 0x5f5edc4
        public string LocationId { get; private set; } = string.Empty;

        // PORTED_RVA: 0x5f5e238
        public double Seconds => _savedSeconds + (IsActive ? Math.Max(0.0, _tsNow.Now - _lastTs) : 0.0);

        // PORTED_RVA: 0x5f5edcc
        // PORTED_RVA: 0x5f5edd4
        public string Transport { get; private set; } = string.Empty;

        // PORTED_RVA: 0x5f5eddc
        // PORTED_RVA: 0x5f5ede4
        public string CompanionId { get; private set; } = string.Empty;

        // PORTED_RVA: 0x5f5edec
        // PORTED_RVA: 0x5f5edf4
        public bool HasDrone { get; private set; }

        // PORTED_RVA: 0x5f5edfc
        // PORTED_RVA: 0x5f5ee04
        public bool HasDog { get; private set; }

        // PORTED_RVA: 0x5f5ee0c
        public LocationCompleteStatsModel(ITsNow tsNow, IDictionary<string, object> initNode)
        {
            _tsNow = tsNow;
            _lastTs = _tsNow.Now;
            IsActive = initNode.GetBool(ActiveKey, false);
            if (!IsActive)
            {
                return;
            }
            LocationId = initNode.GetString(LocationKey, string.Empty);
            _savedSeconds = initNode.GetDouble(SecondsKey, 0.0);
            Transport = initNode.GetString(TransportKey, string.Empty);
            CompanionId = initNode.GetString(CompanionKey, string.Empty);
            HasDrone = initNode.GetBool(DroneKey, false);
            HasDog = initNode.GetBool(DogKey, false);
            IDictionary<string, object> countersNode = initNode.TryGetNode(CountersKey);
            if (countersNode == null)
            {
                return;
            }
            foreach (string key in countersNode.Keys)
            {
                _counters[key] = countersNode.GetFloat(key, 0f);
            }
        }

        // PORTED_RVA: 0x5f5da30
        public void Begin(string locationId)
        {
            Reset();
            LocationId = locationId;
            IsActive = true;
        }

        // PORTED_RVA: 0x5f5e054
        public void Reset()
        {
            LocationId = string.Empty;
            IsActive = false;
            _savedSeconds = 0.0;
            _lastTs = _tsNow.Now;
            Transport = string.Empty;
            CompanionId = string.Empty;
            HasDrone = false;
            HasDog = false;
            lock (_counters)
            {
                _counters.Clear();
            }
        }

        // PORTED_RVA: 0x5f5e348
        public float GetCounter(string key)
        {
            return _counters.TryGetValue(key, out float value) ? value : 0f;
        }

        // PORTED_RVA: 0x5f5cc98
        public void Add(string key, float value)
        {
            lock (_counters)
            {
                _counters[key] = GetCounter(key) + value;
            }
        }

        // PORTED_RVA: 0x5f5e3c4
        public void SetTransport(string transport)
        {
            Transport = transport;
        }

        // PORTED_RVA: 0x5f5ce80
        public void SetCompanion(string companionId)
        {
            CompanionId = companionId;
        }

        // PORTED_RVA: 0x5f5e744
        public void MarkDrone()
        {
            HasDrone = true;
        }

        // PORTED_RVA: 0x5f5e750
        public void MarkDog()
        {
            HasDog = true;
        }

        // PORTED_RVA: 0x5f5f458
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(ActiveKey, IsActive);
            if (IsActive)
            {
                writer.NextValue();
                writer.WriteKeyValue(LocationKey, LocationId);
                writer.NextValue();
                writer.WriteKeyValue(SecondsKey, Seconds);
                writer.NextValue();
                writer.WriteKeyValue(TransportKey, Transport);
                writer.NextValue();
                writer.WriteKeyValue(CompanionKey, CompanionId);
                writer.NextValue();
                writer.WriteKeyValue(DroneKey, HasDrone);
                writer.NextValue();
                writer.WriteKeyValue(DogKey, HasDog);
                writer.NextValue();
                WriteCounters(writer);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f5fb9c
        private void WriteCounters(ISerializeWriter writer)
        {
            writer.WriteKey(CountersKey);
            writer.WriteDictionaryStart();
            lock (_counters)
            {
                bool first = true;
                foreach (KeyValuePair<string, float> pair in _counters)
                {
                    if (!first)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(pair.Key, pair.Value);
                    first = false;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
