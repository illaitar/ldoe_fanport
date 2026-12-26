// PORTED_CLASS: Extensions.LongCollectionValue
using System;
using System.IO;

namespace Extensions
{
    public class LongCollectionValue : CollectionValue<LongValueCustom, long>
    {
        // PORTED_RVA: 0x60b0594
        public override byte Id => 1;

        // PORTED_RVA: 0x60b0384
        public override ProxyValue Get(object value)
        {
            long v = Convert.ToInt64(value);
            if (!_cache.TryGetValue(v, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new LongValueCustom(v));
                _cache[v] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60b059c
        protected override void SerializeItem(LongValueCustom item, BinaryWriter stream)
        {
            stream.Write(item._value);
        }

        // PORTED_RVA: 0x60b05cc
        protected override LongValueCustom DeserializeItem(BinaryReader stream)
        {
            return new LongValueCustom(stream.ReadInt64());
        }

        // PORTED_RVA: 0x60b064c
        protected override LongValueCustom CreateItem(long item)
        {
            return new LongValueCustom(item);
        }

        // PORTED_RVA: 0x60b06a8
        public LongCollectionValue()
        {
        }
    }
}
