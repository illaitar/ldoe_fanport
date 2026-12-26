// PORTED_CLASS: Framework.Legacy.Core.Value.KeyValueCollectionValue`1
using System;
using System.Collections;
using System.Collections.Generic;

namespace Framework.Legacy.Core.Value
{
    public abstract class KeyValueCollectionValue<T> : CompositeValue, IKeyValueCollectionValue<T>, IEnumerable<KeyValuePair<T, IValue>>, IEnumerable, IValue
    {
        protected readonly IDictionary<T, IValue> _items;

        public override IValue this[int index]
        {
            // PORTED_RVA: 0x6ef1338
            get => throw new InvalidCastException();
        }

        // PORTED_RVA: 0x6ef13c0
        public override int Count => _items.Count;

        // PORTED_RVA: 0x6ef1250
        protected KeyValueCollectionValue(IDictionary<T, IValue> items)
        {
            _items = items;
        }

        // PORTED_RVA: 0x6ef1280
        public override IEnumerable<IValue> AsList()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x6ef12b4
        // PORTED_RVA: 0x839a87c
        // PORTED_RVA: 0x839a8b0
        // PORTED_RVA: 0x839a8b4
        // PORTED_RVA: 0x839a8cc
        // PORTED_RVA: 0x839a8d4
        // PORTED_RVA: 0x839a908
        // PORTED_RVA: 0x839a910
        // PORTED_RVA: 0x839a994
        public override IEnumerable<IValue> TryAsList()
        {
            yield break;
        }

        // PORTED_RVA: 0x6ef1300
        public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
        {
            return AsDictionary();
        }

        // PORTED_RVA: 0x6ef131c
        public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
        {
            return AsMap();
        }

        // PORTED_RVA: 0x6ef136c
        public override IValue TryGetNode(int index)
        {
            return new NullValue();
        }

        // PORTED_RVA: 0x6ef144c
        public IEnumerator<KeyValuePair<T, IValue>> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // PORTED_RVA: 0x6ef14d8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x6ef14e8
        public override bool Diff(IValue newer, out IValue diff)
        {
            if (!(newer is IKeyValueCollectionValue<T>))
            {
                diff = newer;
                return true;
            }
            IDictionary<T, IValue> oldItems = new Dictionary<T, IValue>();
            foreach (KeyValuePair<T, IValue> item in _items)
            {
                oldItems.Add(item.Key, item.Value);
            }
            IDictionary<T, IValue> result = new Dictionary<T, IValue>();
            foreach (KeyValuePair<T, IValue> item in ToKeyValueCollection(newer))
            {
                if (oldItems.TryGetValue(item.Key, out IValue oldValue))
                {
                    if (oldValue.Diff(item.Value, out IValue itemDiff))
                    {
                        result.Add(item.Key, itemDiff);
                    }
                    oldItems.Remove(item.Key);
                }
                else
                {
                    result.Add(item.Key, item.Value);
                }
            }
            if (oldItems.Keys.Count > 0)
            {
                NullValue nullValue = new NullValue();
                foreach (T key in oldItems.Keys)
                {
                    result.Add(key, nullValue);
                }
            }
            if (result.Count > 0)
            {
                diff = FromKeyValueCollection(result);
                return true;
            }
            diff = null;
            return false;
        }

        protected abstract IEnumerable<KeyValuePair<T, IValue>> ToKeyValueCollection(IValue value);
        protected abstract IValue FromKeyValueCollection(IDictionary<T, IValue> collection);
    }
}
