// PORTED_CLASS: Framework.Legacy.Core.Value.DictionaryValue
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class DictionaryValue : KeyValueCollectionValue<string>
    {
        public override IValue this[string key]
        {
            // PORTED_RVA: 0x88e05c4
            get => _items[key];
        }

        // PORTED_RVA: 0x88e08cc
        public override IEnumerable<string> Keys => _items.Keys;

        // PORTED_RVA: 0x88e04b0
        public DictionaryValue(IDictionary<string, IValue> items)
            : base(items)
        {
        }

        // PORTED_RVA: 0x88e0508
        public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
        {
            return _items;
        }

        // PORTED_RVA: 0x88e0510
        // PORTED_RVA: 0x88e0590
        // PORTED_RVA: 0x88e13f0
        // PORTED_RVA: 0x88e140c
        // PORTED_RVA: 0x88e1728
        // PORTED_RVA: 0x88e17d8
        // PORTED_RVA: 0x88e17e4
        // PORTED_RVA: 0x88e181c
        // PORTED_RVA: 0x88e1878
        // PORTED_RVA: 0x88e191c
        public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
        {
            foreach (KeyValuePair<string, IValue> item in _items)
            {
                yield return new KeyValuePair<IValue, IValue>(new StringValue(item.Key), item.Value);
            }
        }

        // PORTED_RVA: 0x88e066c
        public override IValue TryGetNode(string key)
        {
            if (_items.TryGetValue(key, out IValue value))
            {
                return value;
            }
            return new NullValue();
        }

        // PORTED_RVA: 0x88e0764
        public override bool TryGetValue(string key, out IValue value)
        {
            return _items.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x88e0820
        public override bool Contains(string key)
        {
            return _items.ContainsKey(key);
        }

        // PORTED_RVA: 0x88e0970
        public override void Write(IStream stream)
        {
            stream.BeginDictionary((uint)_items.Count);
            foreach (KeyValuePair<string, IValue> item in _items)
            {
                stream.WriteKey(item.Key);
                item.Value.Write(stream);
            }
            stream.EndDictionary();
        }

        // PORTED_RVA: 0x88e0e68
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("{");
            int num = 0;
            foreach (KeyValuePair<string, IValue> item in _items)
            {
                if (num != 0)
                {
                    stringBuilder.Append(",");
                }
                stringBuilder.Append("\"");
                stringBuilder.Append(item.Key);
                stringBuilder.Append("\":");
                stringBuilder.Append(item.Value.ToString());
                num++;
            }
            stringBuilder.Append("}");
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88e12f8
        protected override IEnumerable<KeyValuePair<string, IValue>> ToKeyValueCollection(IValue value)
        {
            return value.AsDictionary();
        }

        // PORTED_RVA: 0x88e1398
        protected override IValue FromKeyValueCollection(IDictionary<string, IValue> collection)
        {
            return new DictionaryValue(collection);
        }
    }
}
