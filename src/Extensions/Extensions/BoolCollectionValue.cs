// PORTED_CLASS: Extensions.BoolCollectionValue
using System;
using System.IO;

namespace Extensions
{
    public class BoolCollectionValue : CollectionValue<BoolValueCustom, bool>
    {
        // PORTED_RVA: 0x60af7d4
        public override byte Id => 4;

        // PORTED_RVA: 0x60af590
        public override ProxyValue Get(object value)
        {
            bool b = Convert.ToBoolean(value);
            if (!_cache.TryGetValue(b, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new BoolValueCustom(b));
                _cache[b] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60af7dc
        protected override void SerializeItem(BoolValueCustom item, BinaryWriter stream)
        {
            stream.Write(item._value);
        }

        // PORTED_RVA: 0x60af808
        protected override BoolValueCustom DeserializeItem(BinaryReader stream)
        {
            return new BoolValueCustom(stream.ReadBoolean());
        }

        // PORTED_RVA: 0x60af888
        protected override BoolValueCustom CreateItem(bool item)
        {
            return new BoolValueCustom(item);
        }

        // PORTED_RVA: 0x60af8e8
        public BoolCollectionValue()
        {
        }
    }
}
