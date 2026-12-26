// PORTED_CLASS: Framework.Legacy.Core.Collection.DictionaryLazyDescriptions`1
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Collection
{
    public class DictionaryLazyDescriptions<T> : ReadOnlyCollection<T> where T : class
    {
        private readonly Func<string, IValue, T> _factory;
        private readonly List<string> _keys = new List<string>();
        private readonly IDictionary<string, T> _items = new Dictionary<string, T>();
        private readonly IDictionary<string, int> _indexes = new Dictionary<string, int>();
        private readonly IDictionary<string, IValue> _values = new Dictionary<string, IValue>();

        public override T this[string key]
        {
            // PORTED_RVA: 0x82d2544
            get
            {
                if (!_items.TryGetValue(key, out T item))
                {
                    item = Build(key, _values[key]);
                }

                return item;
            }
        }

        public override T this[int index]
        {
            // PORTED_RVA: 0x82d29d8
            get => this[_keys[index]];
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x82d2ba0
            get => _keys;
        }

        public override int Count
        {
            // PORTED_RVA: 0x82d2c50
            get => _keys.Count;
        }

        // PORTED_RVA: 0x82d1f08
        public DictionaryLazyDescriptions(Func<string, IValue, T> factory, IValue value)
        {
            _factory = factory;
            int index = 0;
            foreach (KeyValuePair<string, IValue> pair in value.TryAsDictionary())
            {
                _values.Add(pair);
                _keys.Add(pair.Key);
                _indexes.Add(pair.Key, index);
                index++;
            }
        }

        // PORTED_RVA: 0x82d26b8
        public override bool TryGetValue(string key, out T item)
        {
            if (key == null)
            {
                item = null;
                return false;
            }

            if (!_items.TryGetValue(key, out item))
            {
                if (!_values.TryGetValue(key, out IValue value))
                {
                    return false;
                }

                item = Build(key, value);
            }

            return true;
        }

        // PORTED_RVA: 0x82d2864
        private T Build(string key, IValue value)
        {
            T item = _factory(key, value);
            _items.Add(key, item);
            _values.Remove(key);
            return item;
        }

        // PORTED_RVA: 0x82d2a48
        public override bool Contains(string key)
        {
            return _items.ContainsKey(key) || _values.ContainsKey(key);
        }

        // PORTED_RVA: 0x82d2ba8
        public override int GetIndex(string key)
        {
            return _indexes[key];
        }
    }
}
