// PORTED_CLASS: Extensions.FloatCollectionValue
using System;
using System.IO;

namespace Extensions
{
    public class FloatCollectionValue : CollectionValue<FloatValueCustom, float>
    {
        // PORTED_RVA: 0x60afeb4
        public override byte Id => 2;

        // PORTED_RVA: 0x60afca4
        public override ProxyValue Get(object value)
        {
            float v = Convert.ToSingle(value);
            if (!_cache.TryGetValue(v, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new FloatValueCustom(v));
                _cache[v] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60afebc
        protected override void SerializeItem(FloatValueCustom item, BinaryWriter stream)
        {
            stream.Write(item._value);
        }

        // PORTED_RVA: 0x60afee8
        protected override FloatValueCustom DeserializeItem(BinaryReader stream)
        {
            return new FloatValueCustom(stream.ReadSingle());
        }

        // PORTED_RVA: 0x60aff6c
        protected override FloatValueCustom CreateItem(float item)
        {
            return new FloatValueCustom(item);
        }

        // PORTED_RVA: 0x60affd0
        public FloatCollectionValue()
        {
        }
    }
}
