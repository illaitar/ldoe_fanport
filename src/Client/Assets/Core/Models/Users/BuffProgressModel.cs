// PORTED_CLASS: Assets.Core.Models.Users.BuffProgressModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using Assets.Core.Manager;

namespace Assets.Core.Models.Users
{
    public class BuffProgressModel : IModel, ISerializableObject
    {
        private readonly Dictionary<string, double> _startTsByResourceId;

        // PORTED_RVA: 0x5f71244
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f7124c
        public BuffProgressModel(IDictionary<string, object> initNode)
        {
            _startTsByResourceId = new Dictionary<string, double>();
            foreach (string key in initNode.Keys)
            {
                _startTsByResourceId[key] = initNode.GetDouble(key, 0d);
            }
        }

        // PORTED_RVA: 0x5f7160c
        public bool TryGetStartTs(string resourceId, out double startTs)
        {
            return _startTsByResourceId.TryGetValue(resourceId, out startTs);
        }

        // PORTED_RVA: 0x5f71674
        public void SetStartTs(string resourceId, double startTs)
        {
            _startTsByResourceId[resourceId] = startTs;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5f71780
        public void Clear(string resourceId)
        {
            if (_startTsByResourceId.Remove(resourceId))
            {
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5f7188c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, double> kvp in _startTsByResourceId)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needComma = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
