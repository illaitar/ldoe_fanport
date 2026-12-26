// PORTED_CLASS: Extensions.IntCollectionValue
using System;
using System.IO;

namespace Extensions
{
    public class IntCollectionValue : CollectionValue<IntValueCustom, int>
    {
        // PORTED_RVA: 0x60b0228
        public override byte Id => 0;

        // PORTED_RVA: 0x60b0018
        public override ProxyValue Get(object value)
        {
            int v = Convert.ToInt32(value);
            if (!_cache.TryGetValue(v, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new IntValueCustom(v));
                _cache[v] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60b0230
        protected override void SerializeItem(IntValueCustom item, BinaryWriter stream)
        {
            stream.Write(item._value);
        }

        // PORTED_RVA: 0x60b0260
        protected override IntValueCustom DeserializeItem(BinaryReader stream)
        {
            return new IntValueCustom(stream.ReadInt32());
        }

        // PORTED_RVA: 0x60b02e0
        protected override IntValueCustom CreateItem(int item)
        {
            return new IntValueCustom(item);
        }

        // PORTED_RVA: 0x60b033c
        public IntCollectionValue()
        {
        }
    }
}
