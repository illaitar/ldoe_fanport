// PORTED_CLASS: Framework.Legacy.Core.Collection.ArrayLazyDescriptions`1
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Collection
{
    public class ArrayLazyDescriptions<T> : ReadOnlyCollection<T> where T : class
    {
        private readonly Func<int, IValue, T> _factory;
        private readonly IDictionary<int, T> _items = new Dictionary<int, T>();
        private readonly IList<IValue> _values = new List<IValue>();

        public override T this[string key]
        {
            // PORTED_RVA: 0x876d990
            get => this[ToIndex(key)];
        }

        public override T this[int index]
        {
            // PORTED_RVA: 0x876da54
            get
            {
                if (!_items.TryGetValue(index, out T item))
                {
                    item = _factory(index, _values[index]);
                    _items.Add(index, item);
                    _values[index] = null;
                }

                return item;
            }
        }

        public override int Count
        {
            // PORTED_RVA: 0x876dcd8
            get => _values.Count;
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x876de0c
            // PORTED_RVA: 0x8488264
            // PORTED_RVA: 0x8488298
            // PORTED_RVA: 0x848829c
            // PORTED_RVA: 0x8488378
            // PORTED_RVA: 0x8488380
            // PORTED_RVA: 0x84883b4
            // PORTED_RVA: 0x84883bc
            // PORTED_RVA: 0x8488454
            get
            {
                for (int i = 0; i < Count; i++)
                {
                    yield return Convert.ToString(i);
                }
            }
        }

        // PORTED_RVA: 0x876d4b8
        public ArrayLazyDescriptions(Func<int, IValue, T> factory, IValue value)
        {
            _factory = factory;
            foreach (IValue item in value.TryAsList())
            {
                _values.Add(item);
            }
        }

        // PORTED_RVA: 0x876d914
        // PORTED_RVA: 0x80cf8d8
        // PORTED_RVA: 0x80cf900
        // PORTED_RVA: 0x80cf904
        // PORTED_RVA: 0x80cf9b4
        // PORTED_RVA: 0x80cf9bc
        // PORTED_RVA: 0x80cf9f0
        public override IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
            {
                yield return this[i];
            }
        }

        // PORTED_RVA: 0x876d9c8
        public override bool TryGetValue(string key, out T value)
        {
            int index = ToIndex(key);
            if (Contains(index))
            {
                value = this[index];
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x876dccc
        public override int GetIndex(string key)
        {
            return ToIndex(key);
        }

        // PORTED_RVA: 0x876dd78
        public override bool Contains(string key)
        {
            return Contains(ToIndex(key));
        }

        // PORTED_RVA: 0x876ddd0
        private bool Contains(int index)
        {
            return index >= 0 && index < Count;
        }

        // PORTED_RVA: 0x876de88
        private int ToIndex(string key)
        {
            return int.Parse(key);
        }
    }
}
