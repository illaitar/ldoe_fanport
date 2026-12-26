// PORTED_CLASS: Extensions.DictValue
using System;
using System.Collections.Generic;
using System.IO;

namespace Extensions
{
    public class DictValue : IProxyValue
    {
        private readonly Dictionary<IProxyValue, IProxyValue> _item;

        // PORTED_RVA: 0x60b24e4
        public DictValue(object value, CollectionsValue collectionsValue)
        {
            IDictionary<string, object> dict = Materialize(value);
            _item = new Dictionary<IProxyValue, IProxyValue>();
            foreach (KeyValuePair<string, object> kvp in dict)
            {
                IProxyValue key = collectionsValue.StringCollectionValue.Get(kvp.Key);
                object val = kvp.Value;
                if (val is int)
                {
                    _item.Add(key, collectionsValue.IntCollectionValue.Get(val));
                }
                else if (val is long)
                {
                    _item.Add(key, collectionsValue.LongCollectionValue.Get(val));
                }
                else if (val is string)
                {
                    _item.Add(key, collectionsValue.StringCollectionValue.Get(val));
                }
                else if (val is double)
                {
                    _item.Add(key, collectionsValue.DoubleCollectionValue.Get(val));
                }
                else if (val is float)
                {
                    _item.Add(key, collectionsValue.FloatCollectionValue.Get(val));
                }
                else if (val is bool)
                {
                    _item.Add(key, collectionsValue.BoolCollectionValue.Get(val));
                }
                else if (val is Func<IDictionary<string, object>> func)
                {
                    _item.Add(key, new DictValue(func(), collectionsValue));
                }
                else if (val is IDictionary<string, object> subDict)
                {
                    _item.Add(key, new DictValue(subDict, collectionsValue));
                }
                else if (val is List<object>)
                {
                    _item.Add(key, new ArrayValue(val, collectionsValue));
                }
            }
        }

        // PORTED_RVA: 0x60b3b50
        private static IDictionary<string, object> Materialize(object value)
        {
            if (value is Func<IDictionary<string, object>> func)
            {
                return func();
            }

            if (value is IDictionary<string, object> dict)
            {
                return dict;
            }

            throw new NotSupportedException(
                "DictValue expects IDictionary<string, object> or Func<IDictionary<string, object>>, got " +
                (value?.GetType().Name ?? "null"));
        }

        // PORTED_RVA: 0x60b3c7c
        public void Serialize(BinaryWriter stream)
        {
            stream.Write((byte)0);
            stream.Write(_item.Count);
            foreach (KeyValuePair<IProxyValue, IProxyValue> kvp in _item)
            {
                kvp.Key.Serialize(stream);
                kvp.Value.Serialize(stream);
            }
        }
    }
}
