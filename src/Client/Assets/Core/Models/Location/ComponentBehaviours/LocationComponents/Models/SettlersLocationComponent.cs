// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.SettlersLocationComponent
using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class SettlersLocationComponent : LocationComponentBase<SettlersLocationComponentDescription>
    {
        private readonly IDictionary<string, SettlersItem> _settlers = new Dictionary<string, SettlersItem>();
        private int _index;

        // PORTED_RVA: 0x5d38bf8
        // PORTED_RVA: 0x5d38ca8
        public event Action<SettlersItem> SettlerAdded;

        // PORTED_RVA: 0x5d38d58
        // PORTED_RVA: 0x5d38e08
        public event Action<SettlersItem> SettlerRemoved;

        // PORTED_RVA: 0x5d38eb8
        public IEnumerable<SettlersItem> SettlersCollection => _settlers.Values;

        // PORTED_RVA: 0x5d38f5c
        public SettlersLocationComponent(SettlersLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _index = initNode.GetInt("index", 0);
            IDictionary<string, object> itemsNode = initNode.TryGetNode("items");
            foreach (string key in itemsNode.Keys)
            {
                _settlers[key] = new SettlersItem(key, itemsNode.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5d39574
        public void AddSettler(SettlerData data)
        {
            _index++;
            string uid = _index.ToString(NumberFormatInfo.InvariantInfo);
            SettlersItem item = new SettlersItem(uid, data);
            _settlers.Add(uid, item);
            SettlerAdded?.Invoke(item);
        }

        // PORTED_RVA: 0x5d39734
        public string AddSettler(SettlersItem newSettler)
        {
            _index++;
            string uid = _index.ToString(NumberFormatInfo.InvariantInfo);
            newSettler.SetUid(uid);
            _settlers.Add(uid, newSettler);
            SettlerAdded?.Invoke(newSettler);
            return uid;
        }

        // PORTED_RVA: 0x5d39858
        public SettlersItem RemoveSettler(string settlerUid)
        {
            SettlersItem item = _settlers[settlerUid];
            _settlers.Remove(settlerUid);
            SettlerRemoved?.Invoke(item);
            return item;
        }

        // PORTED_RVA: 0x5d39998
        public SettlersItem GetSettler(string id)
        {
            return _settlers[id];
        }

        // PORTED_RVA: 0x5d39a40
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("index", _index);
            writer.NextValue();
            writer.WriteKey("items");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, SettlersItem> kvp in _settlers)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
