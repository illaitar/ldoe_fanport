// PORTED_CLASS: Assets.Core.Models.Users.PlayerStorageModels
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using Assets.Core.Manager;

namespace Assets.Core.Models.Users
{
    public class PlayerStorageModels : IModel, ISerializableObject
    {
        private readonly IDictionary<string, PlayerStorageModel> _properties = new Dictionary<string, PlayerStorageModel>();

        // PORTED_RVA: 0x5fa16f4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f978bc
        public PlayerStorageModels(IDictionary<string, object> initNode)
        {
            foreach (string key in initNode.Keys)
            {
                _properties.Add(key, new PlayerStorageModel(initNode.GetNode(key)));
            }
        }

        // PORTED_RVA: 0x5fa16fc
        public PlayerStorageModel GetModel(string key)
        {
            if (!_properties.TryGetValue(key, out PlayerStorageModel model))
            {
                model = new PlayerStorageModel(new Dictionary<string, object>());
                _properties.Add(key, model);
                CryptoManager.SetDirty();
            }
            return model;
        }

        // PORTED_RVA: 0x5fa1944
        public bool HasModel(string key)
        {
            return _properties.ContainsKey(key);
        }

        // PORTED_RVA: 0x5fa19f0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (KeyValuePair<string, PlayerStorageModel> kvp in _properties)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, (ISerializableObject)kvp.Value);
                needComma = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
