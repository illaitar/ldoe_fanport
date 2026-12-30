// PORTED_CLASS: Assets.Core.Models.Description.DebugDictionary`2
using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets.Core.Models.Description
{
    public class DebugDictionary<TKey, TValue> : IDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IDictionary
    {
        private readonly Dictionary<TKey, TValue> _inner;
        private Func<TKey, (bool found, TValue value)> _lazyLoader;
        private Func<TKey, bool> _lazyContains;
        private Func<ICollection<TKey>> _lazyKeys;
        private Func<int> _lazyCount;
        private HashSet<TKey> _removed;
        private bool _materialized;

        // PORTED_RVA: 0x82bcb38
        public DebugDictionary()
        {
            _inner = new Dictionary<TKey, TValue>();
            _materialized = true;
        }

        // PORTED_RVA: 0x82bcb48
        public DebugDictionary(IDictionary<TKey, TValue> dictionary)
        {
            _inner = dictionary != null ? new Dictionary<TKey, TValue>(dictionary) : new Dictionary<TKey, TValue>();
            _materialized = true;
        }

        // PORTED_RVA: 0x82bcb58
        protected DebugDictionary(int capacity)
        {
            _inner = new Dictionary<TKey, TValue>(capacity);
            _materialized = true;
        }

        protected DebugDictionary(
            Func<TKey, (bool found, TValue value)> lazyLoader,
            Func<TKey, bool> lazyContains,
            Func<ICollection<TKey>> lazyKeys,
            Func<int> lazyCount)
        {
            _inner = new Dictionary<TKey, TValue>();
            _lazyLoader = lazyLoader;
            _lazyContains = lazyContains;
            _lazyKeys = lazyKeys;
            _lazyCount = lazyCount;
            _materialized = lazyLoader == null;
        }

        public static implicit operator Dictionary<TKey, TValue>(DebugDictionary<TKey, TValue> source)
        {
            if (source == null)
            {
                return null;
            }
            source.EnsureMaterialized();
            return source._inner;
        }

        private void EnsureMaterialized()
        {
            if (_materialized)
            {
                return;
            }
            _materialized = true;
            var loader = _lazyLoader;
            var keysFn = _lazyKeys;
            _lazyLoader = null;
            _lazyContains = null;
            _lazyKeys = null;
            _lazyCount = null;
            if (loader == null || keysFn == null)
            {
                return;
            }
            foreach (TKey key in keysFn())
            {
                if (_inner.ContainsKey(key))
                {
                    continue;
                }
                if (_removed != null && _removed.Contains(key))
                {
                    continue;
                }
                var res = loader(key);
                if (res.found)
                {
                    _inner[key] = res.value;
                }
            }
            _removed = null;
        }

        public TValue this[TKey key]
        {
            get
            {
                if (TryGetValue(key, out TValue value))
                {
                    return value;
                }
                throw new KeyNotFoundException("Key not found: " + key);
            }
            set
            {
                _removed?.Remove(key);
                _inner[key] = value;
            }
        }

        public ICollection<TKey> Keys
        {
            get
            {
                if (_materialized || _lazyKeys == null)
                {
                    return _inner.Keys;
                }
                ICollection<TKey> rawKeys = _lazyKeys();
                if (_inner.Count == 0 && _removed == null)
                {
                    return rawKeys;
                }
                List<TKey> merged = new List<TKey>(rawKeys.Count + _inner.Count);
                HashSet<TKey> seen = new HashSet<TKey>();
                foreach (TKey k in rawKeys)
                {
                    if (_removed == null || !_removed.Contains(k))
                    {
                        if (seen.Add(k)) merged.Add(k);
                    }
                }
                foreach (TKey k in _inner.Keys)
                {
                    if (seen.Add(k)) merged.Add(k);
                }
                return merged;
            }
        }

        IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys;

        public ICollection<TValue> Values
        {
            get
            {
                EnsureMaterialized();
                return _inner.Values;
            }
        }

        IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values;

        public int Count
        {
            get
            {
                if (_materialized || _lazyCount == null)
                {
                    return _inner.Count;
                }
                if (_inner.Count == 0 && _removed == null)
                {
                    return _lazyCount();
                }
                int count = _lazyCount();
                if (_removed != null)
                {
                    foreach (TKey r in _removed)
                    {
                        if (_lazyContains(r)) count--;
                    }
                }
                foreach (TKey k in _inner.Keys)
                {
                    if (!_lazyContains(k)) count++;
                }
                return count;
            }
        }

        public bool IsReadOnly => false;

        public bool ContainsKey(TKey key)
        {
            if (_inner.ContainsKey(key))
            {
                return true;
            }
            if (!_materialized && _lazyContains != null && (_removed == null || !_removed.Contains(key)))
            {
                return _lazyContains(key);
            }
            return false;
        }

        public bool ContainsValue(TValue value)
        {
            EnsureMaterialized();
            return _inner.ContainsValue(value);
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_inner.TryGetValue(key, out value))
            {
                return true;
            }
            if (!_materialized && _lazyLoader != null && (_removed == null || !_removed.Contains(key)))
            {
                var res = _lazyLoader(key);
                if (res.found)
                {
                    _inner[key] = res.value;
                    value = res.value;
                    return true;
                }
            }
            value = default;
            return false;
        }

        public void Add(TKey key, TValue value)
        {
            if (ContainsKey(key))
            {
                throw new ArgumentException("An item with the same key has already been added: " + key);
            }
            _removed?.Remove(key);
            _inner.Add(key, value);
        }

        public bool TryAdd(TKey key, TValue value)
        {
            if (ContainsKey(key))
            {
                return false;
            }
            _removed?.Remove(key);
            _inner[key] = value;
            return true;
        }

        public bool Remove(TKey key)
        {
            bool existed = _inner.Remove(key);
            if (!_materialized && _lazyContains != null && _lazyContains(key))
            {
                if (_removed == null) _removed = new HashSet<TKey>();
                if (_removed.Add(key)) existed = true;
            }
            return existed;
        }

        public void Clear()
        {
            _inner.Clear();
            _removed = null;
            _lazyLoader = null;
            _lazyContains = null;
            _lazyKeys = null;
            _lazyCount = null;
            _materialized = true;
        }

        public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
        {
            EnsureMaterialized();
            return _inner.GetEnumerator();
        }

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            EnsureMaterialized();
            return _inner.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            EnsureMaterialized();
            return _inner.GetEnumerator();
        }

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
        {
            return TryGetValue(item.Key, out TValue val) && EqualityComparer<TValue>.Default.Equals(val, item.Value);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            EnsureMaterialized();
            ((ICollection<KeyValuePair<TKey, TValue>>)_inner).CopyTo(array, arrayIndex);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
        {
            if (TryGetValue(item.Key, out TValue val) && EqualityComparer<TValue>.Default.Equals(val, item.Value))
            {
                return Remove(item.Key);
            }
            return false;
        }

        // Explicit non-generic IDictionary implementation
        bool IDictionary.IsFixedSize => false;
        ICollection IDictionary.Keys => (ICollection)Keys;
        ICollection IDictionary.Values => (ICollection)Values;
        bool ICollection.IsSynchronized => false;
        object ICollection.SyncRoot => ((ICollection)_inner).SyncRoot;

        object IDictionary.this[object key]
        {
            get => key is TKey k && TryGetValue(k, out TValue v) ? (object)v : null;
            set => this[(TKey)key] = (TValue)value;
        }

        void IDictionary.Add(object key, object value) => Add((TKey)key, (TValue)value);
        bool IDictionary.Contains(object key) => key is TKey k && ContainsKey(k);
        IDictionaryEnumerator IDictionary.GetEnumerator()
        {
            EnsureMaterialized();
            return ((IDictionary)_inner).GetEnumerator();
        }
        void IDictionary.Remove(object key)
        {
            if (key is TKey k) Remove(k);
        }
        void ICollection.CopyTo(Array array, int index)
        {
            EnsureMaterialized();
            ((ICollection)_inner).CopyTo(array, index);
        }
    }
}
