// PORTED_CLASS: Assets.Core.Manager.MidSeasonAnalyticsSender
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Manager
{
    public class MidSeasonAnalyticsSender
    {
        private readonly GameManager _manager;
        private bool _inited;
        private bool _inProcess;
        private readonly IDictionary<string, IDictionary<string, int>> _dataToSend = new Dictionary<string, IDictionary<string, int>>();
        private readonly PlayerStorageModel _storage;
        private readonly Queue<(string, string, int)> _queueToSend = new Queue<(string, string, int)>(30);

        // PORTED_RVA: 0x57b65e0
        public MidSeasonAnalyticsSender(GameManager manager)
        {
            _manager = manager;
            _storage = _manager.Player.PlayerStorages.GetModel("midseason_premium_analytics");
        }

        // PORTED_RVA: 0x57b6728
        public void Init()
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            IDictionary<string, object> queueNode = _storage.PropertiesNode.TryGetNode("queue_to_send");
            if (queueNode.Count != 0)
            {
                foreach (string key in queueNode.Keys)
                {
                    _dataToSend[key] = queueNode.TryGetNode(key).ToIntDictionary();
                }
            }

            _storage.SetProperty("queue_to_send", _dataToSend);
            FillTheQueue(_dataToSend);
            ProcessSendAsync();
        }

        // PORTED_RVA: 0x57b7258
        public void ProcessPremium(string premiumType, Dictionary<string, int> data)
        {
            SerializeData(premiumType, data);
            FillTheQueue(_dataToSend);
            ProcessSendAsync();
        }

        // PORTED_RVA: 0x57b7278
        private void SerializeData(string premiumType, Dictionary<string, int> data)
        {
            if (!_dataToSend.TryGetValue(premiumType, out IDictionary<string, int> target))
            {
                target = new Dictionary<string, int>();
                _dataToSend[premiumType] = target;
            }

            foreach (KeyValuePair<string, int> pair in data)
            {
                target[pair.Key] = pair.Value;
            }

            Save();
        }

        // PORTED_RVA: 0x57b758c
        private static void Save()
        {
            CryptoManager.SetForcedSave();
        }

        // PORTED_RVA: 0x57b6bec
        private void FillTheQueue(IDictionary<string, IDictionary<string, int>> dataToSend)
        {
            _queueToSend.Clear();
            foreach (KeyValuePair<string, IDictionary<string, int>> outer in _dataToSend)
            {
                foreach (KeyValuePair<string, int> inner in outer.Value)
                {
                    _queueToSend.Enqueue((outer.Key, inner.Key, inner.Value));
                }
            }
        }

        // PORTED_RVA: 0x57b71b0
        // PORTED_RVA: 0x57b7800
        // PORTED_RVA: 0x57b7aec
        private async void ProcessSendAsync()
        {
            if (_inProcess)
            {
                return;
            }

            _inProcess = true;
            while (_queueToSend.Count >= 1)
            {
                (string premiumType, string premiumItem, int value) = _queueToSend.Dequeue();
                RemoveItemRecordFromDict(premiumType, premiumItem);
                _manager.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    "event_calendar",
                    "contract_premium_buy",
                    premiumType,
                    value,
                    premiumItem);
                await Task.Delay(200);
            }

            _inProcess = false;
        }

        // PORTED_RVA: 0x57b75dc
        private void RemoveItemRecordFromDict(string premiumType, string premiumItem)
        {
            IDictionary<string, int> inner = _dataToSend[premiumType];
            inner.Remove(premiumItem);
            if (inner.Count == 0)
            {
                _dataToSend.Remove(premiumType);
            }

            Save();
        }

        // PORTED_RVA: 0x57b77f0
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
            }
        }
    }
}
