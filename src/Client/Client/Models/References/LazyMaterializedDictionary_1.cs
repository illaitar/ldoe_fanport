// PORTED_CLASS: Client.Models.References.LazyMaterializedDictionary`1
using System;
using System.Collections;
using System.Collections.Generic;
using Extensions;

namespace Client.Models.References
{
    public sealed class LazyMaterializedDictionary<T> : IDictionary<string, T>, ICollection<KeyValuePair<string, T>>, IEnumerable<KeyValuePair<string, T>>, IEnumerable, IReadOnlyDictionary<string, T>, IReadOnlyCollection<KeyValuePair<string, T>>
    {
        private readonly IDictionary<string, T> _cache;
        private readonly IDictionary<string, object> _source;
        private readonly Func<string, IDictionary<string, object>, T> _materializer;
        private readonly Dictionary<string, T> _overrides = new Dictionary<string, T>();
        private int _cachedMergedCount = -1;
        private List<string> _cachedKeysSnapshot;
        private int _cachedKeysSnapshotVersion = -1;
        private int _keysSnapshotVersion;
        private int _cachedKeysSourceCount = -1;

        // PORTED_RVA: 0x6f16a24
        public int Count
        {
            get
            {
                if (_overrides.Count == 0)
                {
                    return _source.Count;
                }

                if (_cachedMergedCount >= 0)
                {
                    return _cachedMergedCount;
                }

                int count = _source.Count;
                foreach (string key in _overrides.Keys)
                {
                    if (!_source.ContainsKey(key))
                    {
                        count++;
                    }
                }

                _cachedMergedCount = count;
                return count;
            }
        }

        // PORTED_RVA: 0x6f16d14
        public bool IsReadOnly => !ReferencesMutationService.Allowed;

        // PORTED_RVA: 0x6f16d30
        public ICollection<string> Keys
        {
            get
            {
                if (_overrides.Count == 0)
                {
                    return _source.Keys;
                }

                List<string> keys = new List<string>(_source.Count + _overrides.Count);
                foreach (string key in _source.Keys)
                {
                    keys.Add(key);
                }

                foreach (string key in _overrides.Keys)
                {
                    if (!_source.ContainsKey(key))
                    {
                        keys.Add(key);
                    }
                }

                return keys;
            }
        }

        // PORTED_RVA: 0x6f17420
        IEnumerable<string> IReadOnlyDictionary<string, T>.Keys => Keys;

        // PORTED_RVA: 0x6f17430
        public ICollection<T> Values
        {
            get
            {
                List<string> keys = BuildEnumerationKeysSnapshot();
                List<T> values = new List<T>(keys.Count);
                foreach (string key in keys)
                {
                    values.Add(this[key]);
                }

                return values;
            }
        }

        // PORTED_RVA: 0x6f1764c
        IEnumerable<T> IReadOnlyDictionary<string, T>.Values
        {
            get
            {
                foreach (string key in BuildEnumerationKeysSnapshot())
                {
                    yield return this[key];
                }
            }
        }

        // PORTED_RVA: 0x6f176c8
        // PORTED_RVA: 0x6f17738
        public T this[string key]
        {
            get
            {
                if (TryGetValue(key, out T value))
                {
                    return value;
                }

                throw new KeyNotFoundException(key);
            }
            set
            {
                EnsureMutable();
                if (value == null)
                {
                    if (_overrides.Remove(key))
                    {
                        InvalidateMergedCount();
                        InvalidateKeysSnapshot();
                    }

                    _cache.Remove(key);
                    return;
                }

                _overrides[key] = value;
                _cache[key] = value;
                InvalidateMergedCount();
                InvalidateKeysSnapshot();
            }
        }

        // PORTED_RVA: 0x6f168c0
        public LazyMaterializedDictionary(IDictionary<string, object> source, Func<string, IDictionary<string, object>, T> materializer)
        {
            _cache = new Dictionary<string, T>();
            _source = source ?? EmptyRaw.Default;
            _materializer = materializer;
        }

        // PORTED_RVA: 0x6f17900
        public bool ContainsKey(string key)
        {
            return _overrides.ContainsKey(key) || _source.ContainsKey(key);
        }

        // PORTED_RVA: 0x6f179ec
        public bool TryGetValue(string key, out T value)
        {
            if (_cache.TryGetValue(key, out value))
            {
                return true;
            }

            if (_overrides.TryGetValue(key, out T overrideValue))
            {
                value = GetOrCreateCached(key, () => overrideValue);
                return true;
            }

            if (_source.TryGetValue(key, out object raw))
            {
                value = GetOrCreateCached(key, () => Materialize(key, raw));
                return true;
            }

            value = default;
            return false;
        }

        // PORTED_RVA: 0x6f17c84
        public void Add(string key, T value)
        {
            EnsureMutable();
            this[key] = value;
        }

        // PORTED_RVA: 0x6f17cd8
        public bool Remove(string key)
        {
            EnsureMutable();
            _cache.Remove(key);
            bool removed = _overrides.Remove(key);
            if (removed)
            {
                InvalidateMergedCount();
                InvalidateKeysSnapshot();
            }

            return removed;
        }

        // PORTED_RVA: 0x6f17dd4
        public void Add(KeyValuePair<string, T> item)
        {
            EnsureMutable();
            Add(item.Key, item.Value);
        }

        // PORTED_RVA: 0x6f17e44
        public void Clear()
        {
            EnsureMutable();
            if (_overrides.Count == 0)
            {
                return;
            }

            foreach (string key in _overrides.Keys)
            {
                _cache.Remove(key);
            }

            _overrides.Clear();
            InvalidateMergedCount();
            InvalidateKeysSnapshot();
        }

        // PORTED_RVA: 0x6f18048
        public bool Contains(KeyValuePair<string, T> item)
        {
            return ContainsKey(item.Key);
        }

        // PORTED_RVA: 0x6f18058
        public void CopyTo(KeyValuePair<string, T>[] array, int arrayIndex)
        {
            foreach (KeyValuePair<string, T> item in this)
            {
                array[arrayIndex++] = item;
            }
        }

        // PORTED_RVA: 0x6f182e4
        public bool Remove(KeyValuePair<string, T> item)
        {
            EnsureMutable();
            return Remove(item.Key);
        }

        // PORTED_RVA: 0x6f18328
        public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
        {
            foreach (string key in BuildEnumerationKeysSnapshot())
            {
                yield return new KeyValuePair<string, T>(key, this[key]);
            }
        }

        // PORTED_RVA: 0x6f183a4
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x6f183b4
        private T Materialize(string key, object raw)
        {
            if (raw is Func<IDictionary<string, object>> loader)
            {
                IDictionary<string, object> loaded = loader();
                PromoteLoadedRawNode(key, loaded);
                return loaded != null ? _materializer(key, loaded) : default;
            }

            if (raw is IDictionary<string, object> dict)
            {
                return _materializer(key, dict);
            }

            throw new InvalidCastException("descrNode['" + key + "'] is " + (raw?.GetType().FullName ?? "null") + ", expected IDictionary<string, object> or Func<IDictionary<string, object>>");
        }

        // PORTED_RVA: 0x6f185d0
        private void PromoteLoadedRawNode(string key, IDictionary<string, object> rawNode)
        {
            if (rawNode == null)
            {
                return;
            }

            try
            {
                _source[key] = rawNode;
            }
            catch (NotSupportedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        // PORTED_RVA: 0x6f18728
        private T GetOrCreateCached(string key, Func<T> loader)
        {
            if (_cache.TryGetValue(key, out T cached))
            {
                return cached;
            }

            T value = loader();
            _cache[key] = value;
            return value;
        }

        // PORTED_RVA: 0x6f188a4
        private List<string> BuildEnumerationKeysSnapshot()
        {
            int sourceCount = _source.Count;
            if (_cachedKeysSnapshot != null && _cachedKeysSnapshotVersion == _keysSnapshotVersion && _cachedKeysSourceCount == sourceCount)
            {
                return _cachedKeysSnapshot;
            }

            List<string> snapshot;
            if (_overrides.Count == 0)
            {
                snapshot = new List<string>(_source.Keys);
            }
            else
            {
                snapshot = new List<string>(_source.Count + _overrides.Count);
                foreach (string key in _source.Keys)
                {
                    snapshot.Add(key);
                }

                foreach (string key in _overrides.Keys)
                {
                    if (!_source.ContainsKey(key))
                    {
                        snapshot.Add(key);
                    }
                }
            }

            _cachedKeysSnapshot = snapshot;
            _cachedKeysSourceCount = sourceCount;
            _cachedKeysSnapshotVersion = _keysSnapshotVersion;
            return snapshot;
        }

        // PORTED_RVA: 0x6f19058
        private void EnsureMutable()
        {
            if (!ReferencesMutationService.Allowed)
            {
                throw new NotSupportedException("References are read-only outside a ReferencesMutationService scope.");
            }
        }

        // PORTED_RVA: 0x6f190b8
        private void InvalidateMergedCount()
        {
            _cachedMergedCount = -1;
        }

        // PORTED_RVA: 0x6f190c4
        private void InvalidateKeysSnapshot()
        {
            _keysSnapshotVersion++;
        }
    }
}
