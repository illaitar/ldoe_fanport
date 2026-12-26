// PORTED_CLASS: Extensions.DoubleCollectionValue
using System;
using System.IO;

namespace Extensions
{
    public class DoubleCollectionValue : CollectionValue<DoubleValueCustom, double>
    {
        // PORTED_RVA: 0x60afb40
        public override byte Id => 3;

        // PORTED_RVA: 0x60af930
        public override ProxyValue Get(object value)
        {
            double v = Convert.ToDouble(value);
            if (!_cache.TryGetValue(v, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new DoubleValueCustom(v));
                _cache[v] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60afb48
        protected override void SerializeItem(DoubleValueCustom item, BinaryWriter stream)
        {
            stream.Write(item._value);
        }

        // PORTED_RVA: 0x60afb74
        protected override DoubleValueCustom DeserializeItem(BinaryReader stream)
        {
            return new DoubleValueCustom(stream.ReadDouble());
        }

        // PORTED_RVA: 0x60afbf8
        protected override DoubleValueCustom CreateItem(double item)
        {
            return new DoubleValueCustom(item);
        }

        // PORTED_RVA: 0x60afc5c
        public DoubleCollectionValue()
        {
        }
    }
}
