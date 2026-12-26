// PORTED_CLASS: Extensions.ArrayValue
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Extensions
{
    public class ArrayValue : IProxyValue
    {
        private List<IProxyValue> _item;

        // PORTED_RVA: 0x60b3048
        public ArrayValue(object value, CollectionsValue collectionsValue)
        {
            _item = new List<IProxyValue>();
            foreach (object item in (IEnumerable)value)
            {
                if (item == null)
                {
                    continue;
                }

                if (item is int)
                {
                    _item.Add(collectionsValue.IntCollectionValue.Get(item));
                }
                else if (item is long)
                {
                    _item.Add(collectionsValue.LongCollectionValue.Get(item));
                }
                else if (item is string)
                {
                    _item.Add(collectionsValue.StringCollectionValue.Get(item));
                }
                else if (item is double)
                {
                    _item.Add(collectionsValue.DoubleCollectionValue.Get(item));
                }
                else if (item is float)
                {
                    _item.Add(collectionsValue.FloatCollectionValue.Get(item));
                }
                else if (item is bool)
                {
                    _item.Add(collectionsValue.BoolCollectionValue.Get(item));
                }
                else if (item is Dictionary<string, object>)
                {
                    _item.Add(new DictValue(item, collectionsValue));
                }
                else if (item is List<object>)
                {
                    _item.Add(new ArrayValue(item, collectionsValue));
                }
            }
        }

        // PORTED_RVA: 0x60b3968
        public void Serialize(BinaryWriter stream)
        {
            stream.Write((byte)1);
            stream.Write(_item.Count);
            foreach (IProxyValue item in _item)
            {
                item.Serialize(stream);
            }
        }
    }
}
