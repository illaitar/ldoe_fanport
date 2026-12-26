// PORTED_CLASS: Framework.Legacy.Core.Value.CollectionValue
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Framework.Legacy.Core.Value
{
    public abstract class CollectionValue : CompositeValue, ICollectionValue, IEnumerable<IValue>, IEnumerable, IValue
    {
        protected readonly IList<IValue> _items;

        public override IValue this[int index]
        {
            // PORTED_RVA: 0x88df0d0
            get => _items[index];
        }

        public override IValue this[string key]
        {
            // PORTED_RVA: 0x88df178
            get => throw new InvalidCastException();
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x88df3dc
            get => throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88df414
        public override int Count => _items.Count;

        // PORTED_RVA: 0x88deeec
        protected CollectionValue(IList<IValue> items)
        {
            _items = items;
        }

        // PORTED_RVA: 0x88def24
        public override IEnumerable<IValue> AsList()
        {
            return _items;
        }

        // PORTED_RVA: 0x88def2c
        public override IEnumerable<IValue> TryAsList()
        {
            return _items;
        }

        // PORTED_RVA: 0x88def34
        public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88def6c
        // PORTED_RVA: 0x88defd8
        // PORTED_RVA: 0x88e0100
        // PORTED_RVA: 0x88e0104
        // PORTED_RVA: 0x88e011c
        // PORTED_RVA: 0x88e0128
        // PORTED_RVA: 0x88e0160
        // PORTED_RVA: 0x88e01bc
        // PORTED_RVA: 0x88e024c
        public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
        {
            yield break;
        }

        // PORTED_RVA: 0x88df00c
        // PORTED_RVA: 0x88df08c
        // PORTED_RVA: 0x88dfde0
        // PORTED_RVA: 0x88dfde4
        // PORTED_RVA: 0x88dffb8
        // PORTED_RVA: 0x88dffc4
        // PORTED_RVA: 0x88dfffc
        // PORTED_RVA: 0x88e0058
        // PORTED_RVA: 0x88e00fc
        public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
        {
            for (int i = 0; i < Count; i += 2)
            {
                yield return new KeyValuePair<IValue, IValue>(_items[i], _items[i + 1]);
            }
        }

        // PORTED_RVA: 0x88df0c0
        public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
        {
            return AsMap();
        }

        // PORTED_RVA: 0x88df1b0
        public override IValue TryGetNode(int index)
        {
            if (index >= 0 && index < _items.Count)
            {
                return _items[index];
            }
            return new NullValue();
        }

        // PORTED_RVA: 0x88df318
        public override IValue TryGetNode(string key)
        {
            return new NullValue();
        }

        // PORTED_RVA: 0x88df36c
        public override bool TryGetValue(string key, out IValue value)
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88df3a4
        public override bool Contains(string key)
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88df4b4
        public IEnumerator<IValue> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // PORTED_RVA: 0x88df554
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            int num = 0;
            foreach (IValue item in this)
            {
                if (num != 0)
                {
                    stringBuilder.Append(",");
                }
                stringBuilder.Append(item.ToString());
                num++;
            }
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88df8b8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x88df8bc
        public override bool Diff(IValue newer, out IValue diff)
        {
            if (!(newer is ICollectionValue) || _items.Count != newer.Count)
            {
                diff = newer;
                return true;
            }
            int num = 0;
            foreach (IValue item in _items)
            {
                if (item.Diff(newer[num], out IValue _))
                {
                    diff = newer;
                    return true;
                }
                num++;
            }
            diff = null;
            return false;
        }
    }
}
