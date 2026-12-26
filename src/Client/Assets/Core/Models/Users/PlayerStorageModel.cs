// PORTED_CLASS: Assets.Core.Models.Users.PlayerStorageModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Users
{
    public class PlayerStorageModel : IModel, ISerializableObject
    {
        private readonly Dictionary<string, object> _properties;

        // PORTED_RVA: 0x5fa1048
        // PORTED_RVA: 0x5fa10e4
        public event Action StorageChanged;

        // PORTED_RVA: 0x5fa1180
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa1188
        public Dictionary<string, object> PropertiesNode => _properties;

        // PORTED_RVA: 0x5fa1190
        public PlayerStorageModel(IDictionary<string, object> initNode)
        {
            _properties = new Dictionary<string, object>(initNode);
        }

        // PORTED_RVA: 0x679b300
        public void SetProperty<T>(string key, T property)
        {
            _properties[key] = property;
            CallChanged();
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5fa1220
        public bool RemoveProperty(string key)
        {
            if (_properties.Remove(key))
            {
                StorageChanged?.Invoke();
                CryptoManager.SetDirty();
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5fa1368
        public void SetChanged()
        {
            StorageChanged?.Invoke();
        }

        // PORTED_RVA: 0x5fa134c
        private void CallChanged()
        {
            StorageChanged?.Invoke();
        }

        // PORTED_RVA: 0x5fa1384
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach ((string key, object value) in _properties)
            {
                if (value != null)
                {
                    if (needComma)
                    {
                        writer.NextValue();
                    }
                    needComma = true;
                    SerializationUtils.WriteCustomKeyValue(writer, key, value);
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
