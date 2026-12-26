// PORTED_CLASS: Assets.Core.Models.DataItems.DataItemsBase`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.DataItems
{
    public abstract class DataItemsBase<T> : ISerializableObject
    {
        private readonly Dictionary<string, DataItem<T>> _items = new Dictionary<string, DataItem<T>>();

        // PORTED_RVA: 0x82b89b0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x82b89b8
        protected DataItem<T> Add(string id, T value)
        {
            DataItem<T> item = new DataItem<T>(value);
            _items.Add(id, item);
            return item;
        }

        // PORTED_RVA: 0x82b8a48
        public void Remove(string id)
        {
            _items.Remove(id);
        }

        // PORTED_RVA: 0x82b8a68
        public bool Contains(string id)
        {
            return _items.ContainsKey(id);
        }

        // PORTED_RVA: 0x82b8a88
        public DataItem<T> GetItem(string id, T defaultValue)
        {
            if (!_items.TryGetValue(id, out DataItem<T> item))
            {
                item = Add(id, defaultValue);
            }
            return item;
        }

        // PORTED_RVA: 0x82b8b04
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, DataItem<T>> pair in _items)
            {
                if (hasPrevious)
                {
                    writer.NextValue();
                }
                hasPrevious = true;
                SerializeItem(writer, pair.Key, pair.Value);
            }
            writer.WriteDictionaryEnd();
        }

        protected abstract void SerializeItem(ISerializeWriter writer, string key, DataItem<T> value);

        // PORTED_RVA: 0x82b8da0
        protected DataItemsBase()
        {
        }
    }
}
