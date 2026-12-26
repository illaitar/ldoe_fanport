// PORTED_CLASS: Assets.Core.Models.Location.Spawners.LocationSpawnerModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.Pools;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class LocationSpawnerModel : IModel, ISerializableObject
    {
        private readonly struct SpawnerRequest
        {
            // PORTED_RVA: 0x5d16e74
            public string Id { get; }
            // PORTED_RVA: 0x5d16e7c
            public bool IsFired { get; }
            // PORTED_RVA: 0x5d16e84
            public bool IsSerialized { get; }

            // PORTED_RVA: 0x5d15eac
            public SpawnerRequest(string id, bool isFired, bool isSerialized)
            {
                Id = id;
                IsFired = isFired;
                IsSerialized = isSerialized;
            }
        }

        private const string _startDoneKey = "start_done";
        private const string _requestsKey = "requests";
        private const string _quotaSpentKey = "quota_spent";
        private const string _requestedState = "requested";
        private const string _firedState = "fired";
        private readonly List<SpawnerRequest> _requests = new List<SpawnerRequest>();
        private readonly Dictionary<string, int> _quotaSpent = new Dictionary<string, int>();

        // PORTED_RVA: 0x5d154fc
        public bool IsSerializable => IsStartDone || HasSerializedRequest() || _quotaSpent.Count > 0;

        // PORTED_RVA: 0x5d1560c
        // PORTED_RVA: 0x5d15614
        public bool IsStartDone { get; private set; }

        // PORTED_RVA: 0x5d1561c
        public int RequestCount => _requests.Count;

        // PORTED_RVA: 0x5d15664
        public LocationSpawnerModel(IDictionary<string, object> initNode, bool isLegacyStartDone)
        {
            IsStartDone = isLegacyStartDone || initNode.GetBool(_startDoneKey, false);
            IDictionary<string, object> requestsNode = initNode.TryGetNode(_requestsKey);
            if (requestsNode != null)
            {
                foreach (string key in requestsNode.Keys)
                {
                    bool isFired = requestsNode.GetString(key, string.Empty) == _firedState;
                    _requests.Add(new SpawnerRequest(key, isFired, true));
                }
            }
            IDictionary<string, object> quotaNode = initNode.TryGetNode(_quotaSpentKey);
            if (quotaNode != null)
            {
                foreach (string key in quotaNode.Keys)
                {
                    _quotaSpent[key] = quotaNode.GetInt(key, 0);
                }
            }
        }

        // PORTED_RVA: 0x5d15edc
        public void MarkStartDone()
        {
            IsStartDone = true;
        }

        // PORTED_RVA: 0x5d15ee8
        public bool TryRequest(string spawnerId, bool isSerialized)
        {
            int index = IndexOf(spawnerId);
            if (index < 0)
            {
                _requests.Add(new SpawnerRequest(spawnerId, false, isSerialized));
                return true;
            }
            if (isSerialized && !_requests[index].IsSerialized)
            {
                SpawnerRequest existing = _requests[index];
                _requests[index] = new SpawnerRequest(existing.Id, existing.IsFired, true);
            }
            return false;
        }

        // PORTED_RVA: 0x5d1611c
        public string RequestIdAt(int index)
        {
            return _requests[index].Id;
        }

        // PORTED_RVA: 0x5d16174
        public bool IsFiredAt(int index)
        {
            return _requests[index].IsFired;
        }

        // PORTED_RVA: 0x5d161d8
        public void MarkFiredAt(int index)
        {
            SpawnerRequest existing = _requests[index];
            _requests[index] = new SpawnerRequest(existing.Id, true, existing.IsSerialized);
        }

        // PORTED_RVA: 0x5d16294
        public void RestoreQuota(PoolQuota quota)
        {
            if (quota == null)
            {
                return;
            }
            foreach (KeyValuePair<string, int> kvp in _quotaSpent)
            {
                quota.Restore(kvp.Key, kvp.Value);
            }
        }

        // PORTED_RVA: 0x5d163ec
        public void StoreQuota(PoolQuota quota, IReadOnlyList<PoolLimitDescription> limits)
        {
            _quotaSpent.Clear();
            if (quota == null || limits == null)
            {
                return;
            }
            for (int i = 0; i < limits.Count; i++)
            {
                string id = limits[i].Id;
                if (!string.IsNullOrEmpty(id))
                {
                    int spent = quota.Spent(id);
                    if (spent > 0)
                    {
                        _quotaSpent[id] = spent;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d165b8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasValue = false;
            if (IsStartDone)
            {
                writer.WriteKeyValue(_startDoneKey, true);
                hasValue = true;
            }
            hasValue = SerializeRequests(writer, hasValue);
            if (_quotaSpent.Count > 0)
            {
                if (hasValue)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(_quotaSpentKey, (IDictionary<string, int>)_quotaSpent);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5d16b10
        private bool SerializeRequests(ISerializeWriter writer, bool hasValue)
        {
            bool wroteHeader = false;
            bool wroteEntry = false;
            for (int i = 0; i < _requests.Count; i++)
            {
                SpawnerRequest request = _requests[i];
                if (!request.IsSerialized)
                {
                    continue;
                }
                if (!wroteHeader)
                {
                    if (hasValue)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKey(_requestsKey);
                    writer.WriteDictionaryStart();
                    wroteHeader = true;
                    hasValue = true;
                }
                if (wroteEntry)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(request.Id, request.IsFired ? _firedState : _requestedState);
                wroteEntry = true;
            }
            if (wroteHeader)
            {
                writer.WriteDictionaryEnd();
            }
            return hasValue;
        }

        // PORTED_RVA: 0x5d15574
        private bool HasSerializedRequest()
        {
            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].IsSerialized)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5d16078
        private int IndexOf(string spawnerId)
        {
            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].Id == spawnerId)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
