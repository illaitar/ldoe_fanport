// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Helpers.ReferencesDiskStore

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Extensions;

namespace Client.Models.References.ReferencesLoaders.Helpers
{
    public sealed class ReferencesDiskStore : IDisposable
    {
        private sealed class RawCollections
        {
            public int[] Ints;
            public object[] IntBoxes;
            public long[] Longs;
            public object[] LongBoxes;
            public float[] Floats;
            public object[] FloatBoxes;
            public double[] Doubles;
            public object[] DoubleBoxes;
            public bool[] Bools;
            public object[] BoolBoxes;
            public string[] Strings;

            // PORTED_RVA: 0x4c60ae8
            public RawCollections()
            {
            }
        }

        private sealed class LazyChildrenDict : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
        {
            private readonly ReferencesDiskStore _store;
            private readonly string _parentKey;
            private readonly Dictionary<string, IDictionary<string, object>> _materializedChildren;
            private static readonly string[] EmptyKeys;

            // PORTED_RVA: 0x4c62100
            static LazyChildrenDict()
            {
                EmptyKeys = Array.Empty<string>();
            }

            // PORTED_RVA: 0x4c5f204
            public LazyChildrenDict(ReferencesDiskStore store, string parentKey)
            {
                _materializedChildren = new Dictionary<string, IDictionary<string, object>>(StringComparer.Ordinal);
                _store = store;
                _parentKey = parentKey;
            }

            // PORTED_RVA: 0x4c612b4
            public int Count => _store.TryGetChildIndex(_parentKey, out Dictionary<string, (long start, long end)> childIndex) ? childIndex.Count : 0;

            // PORTED_RVA: 0x4c6132c
            public bool IsReadOnly => true;

            // PORTED_RVA: 0x4c61334
            public ICollection<string> Keys => _store.TryGetChildIndex(_parentKey, out Dictionary<string, (long start, long end)> childIndex) ? (ICollection<string>)childIndex.Keys : EmptyKeys;

            // PORTED_RVA: 0x4c613d8
            public ICollection<object> Values
            {
                get
                {
                    List<object> list = new List<object>(Count);
                    foreach (string key in Keys)
                    {
                        list.Add(this[key]);
                    }
                    return list;
                }
            }

            public object this[string key]
            {
                // PORTED_RVA: 0x4c61758
                get
                {
                    if (_materializedChildren.TryGetValue(key, out IDictionary<string, object> cached))
                    {
                        return cached;
                    }
                    if (!_store.TryGetChildRange(_parentKey, key, out (long start, long end) range))
                    {
                        return EmptyRaw.Default;
                    }
                    return (Func<IDictionary<string, object>>)(() => GetOrLoadChild(key, range));
                }
                // PORTED_RVA: 0x4c618f0
                set
                {
                    if (value is IDictionary<string, object> dict)
                    {
                        _materializedChildren[key] = dict;
                    }
                }
            }

            // PORTED_RVA: 0x4c6198c
            public bool ContainsKey(string key)
            {
                return _materializedChildren.ContainsKey(key) || _store.TryGetChildRange(_parentKey, key, out _);
            }

            // PORTED_RVA: 0x4c61a1c
            public bool TryGetValue(string key, out object value)
            {
                if (_materializedChildren.TryGetValue(key, out IDictionary<string, object> cached))
                {
                    value = cached;
                    return true;
                }
                if (_store.TryGetChildRange(_parentKey, key, out (long start, long end) range))
                {
                    value = (Func<IDictionary<string, object>>)(() => GetOrLoadChild(key, range));
                    return true;
                }
                value = null;
                return false;
            }

            // PORTED_RVA: 0x4c61b7c
            private IDictionary<string, object> GetOrLoadChild(string key, (long start, long end) range)
            {
                if (_materializedChildren.TryGetValue(key, out IDictionary<string, object> cached))
                {
                    return cached;
                }
                IDictionary<string, object> loaded = _store.LoadRangeAsDict(range, _parentKey, key);
                _materializedChildren[key] = loaded;
                return loaded;
            }

            // PORTED_RVA: 0x4c61c58
            public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
            {
                foreach (string key in Keys)
                {
                    yield return new KeyValuePair<string, object>(key, this[key]);
                }
            }

            // PORTED_RVA: 0x4c61cec
            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            // PORTED_RVA: 0x4c61cf0
            public void Add(string key, object value)
            {
                throw new NotSupportedException();
            }

            // PORTED_RVA: 0x4c61d28
            public bool Remove(string key)
            {
                throw new NotSupportedException();
            }

            // PORTED_RVA: 0x4c61d60
            public void Add(KeyValuePair<string, object> item)
            {
                throw new NotSupportedException();
            }

            // PORTED_RVA: 0x4c61d98
            public void Clear()
            {
                throw new NotSupportedException();
            }

            // PORTED_RVA: 0x4c61dd0
            public bool Contains(KeyValuePair<string, object> item)
            {
                return TryGetValue(item.Key, out object value) && object.Equals(value, item.Value);
            }

            // PORTED_RVA: 0x4c61e58
            public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
            {
                foreach (KeyValuePair<string, object> kv in this)
                {
                    array[arrayIndex++] = kv;
                }
            }

            // PORTED_RVA: 0x4c620c8
            public bool Remove(KeyValuePair<string, object> item)
            {
                throw new NotSupportedException();
            }
        }

        private sealed class LazyRootNode : ILazyRepositoryNode, ILazyRawNode
        {
            private readonly ReferencesDiskStore _store;
            private readonly string _topLevelKey;

            // PORTED_RVA: 0x4c5f3b8
            public LazyRootNode(ReferencesDiskStore store, string topLevelKey)
            {
                _store = store;
                _topLevelKey = topLevelKey;
            }

            // PORTED_RVA: 0x4c62660
            public IDictionary<string, object> Materialize()
            {
                return _store.CreateChunkedChildrenNode(_topLevelKey);
            }
        }

        private sealed class LazySingleRootNode : ILazySingleRootNode
        {
            private readonly ReferencesDiskStore _store;
            private readonly string _topLevelKey;

            public LazySingleRootNode(ReferencesDiskStore store, string topLevelKey)
            {
                _store = store;
                _topLevelKey = topLevelKey;
            }

            public IDictionary<string, object> Materialize()
            {
                return _store.LoadRoot(_topLevelKey) as IDictionary<string, object> ?? EmptyRaw.Default;
            }

            public ILazyDiskSection CreateDiskLazySection()
            {
                return _store.CreateDiskLazySection(_topLevelKey);
            }
        }

        private sealed class DiskLazySection : ILazyDiskSection
        {
            private readonly ReferencesDiskStore _store;
            private readonly Dictionary<string, long> _offsets;
            private Dictionary<string, object> _overrides;

            public DiskLazySection(ReferencesDiskStore store, Dictionary<string, long> offsets)
            {
                _store = store;
                _offsets = offsets;
            }

            public bool TryMaterializeChild(string key, out IDictionary<string, object> value)
            {
                if (_overrides != null && _overrides.TryGetValue(key, out object ov))
                {
                    value = ov as IDictionary<string, object> ?? EmptyRaw.Default;
                    return true;
                }
                if (_offsets.TryGetValue(key, out long offset))
                {
                    value = _store.ReadValueAt(offset) as IDictionary<string, object> ?? EmptyRaw.Default;
                    return true;
                }
                value = null;
                return false;
            }

            public bool ContainsChildKey(string key)
            {
                return (_overrides != null && _overrides.ContainsKey(key)) || _offsets.ContainsKey(key);
            }

            public ICollection<string> ChildKeys
            {
                get
                {
                    if (_overrides == null || _overrides.Count == 0)
                    {
                        return _offsets.Keys;
                    }
                    List<string> keys = new List<string>(_offsets.Count + _overrides.Count);
                    foreach (string k in _offsets.Keys) keys.Add(k);
                    foreach (string k in _overrides.Keys)
                    {
                        if (!_offsets.ContainsKey(k)) keys.Add(k);
                    }
                    return keys;
                }
            }

            public int ChildCount
            {
                get
                {
                    if (_overrides == null || _overrides.Count == 0)
                    {
                        return _offsets.Count;
                    }
                    int c = _offsets.Count;
                    foreach (string k in _overrides.Keys)
                    {
                        if (!_offsets.ContainsKey(k)) c++;
                    }
                    return c;
                }
            }

            public int Count => ChildCount;
            public bool IsReadOnly => false;
            public ICollection<string> Keys => ChildKeys;

            public ICollection<object> Values
            {
                get
                {
                    List<object> list = new List<object>(Count);
                    foreach (string k in Keys) list.Add(this[k]);
                    return list;
                }
            }

            public object this[string key]
            {
                get
                {
                    if (TryGetValue(key, out object v)) return v;
                    return null;
                }
                set
                {
                    if (_overrides == null) _overrides = new Dictionary<string, object>(StringComparer.Ordinal);
                    _overrides[key] = value;
                }
            }

            public bool ContainsKey(string key) => ContainsChildKey(key);

            public bool TryGetValue(string key, out object value)
            {
                if (_overrides != null && _overrides.TryGetValue(key, out value))
                {
                    return true;
                }
                if (_offsets.TryGetValue(key, out long offset))
                {
                    value = _store.ReadValueAt(offset);
                    return true;
                }
                value = null;
                return false;
            }

            public void Add(string key, object value) => this[key] = value;

            public bool Remove(string key)
            {
                bool r1 = _overrides != null && _overrides.Remove(key);
                bool r2 = _offsets.Remove(key);
                return r1 || r2;
            }

            public void Clear()
            {
                _overrides?.Clear();
                _offsets.Clear();
            }

            public void Add(KeyValuePair<string, object> item) => this[item.Key] = item.Value;
            public bool Contains(KeyValuePair<string, object> item) => TryGetValue(item.Key, out object v) && Equals(v, item.Value);
            public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
            {
                foreach (var kv in this) array[arrayIndex++] = kv;
            }
            public bool Remove(KeyValuePair<string, object> item) => Remove(item.Key);
            public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
            {
                foreach (string k in Keys) yield return new KeyValuePair<string, object>(k, this[k]);
            }
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        private sealed class CompactDict : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
        {
            private string[] _keys;
            private object[] _values;

            // PORTED_RVA: 0x4c6267c
            public int Count => _keys.Length;

            // PORTED_RVA: 0x4c62694
            public bool IsReadOnly => false;

            // PORTED_RVA: 0x4c6269c
            public ICollection<string> Keys => _keys;

            // PORTED_RVA: 0x4c626a4
            public ICollection<object> Values => _values;

            public object this[string key]
            {
                // PORTED_RVA: 0x4c626ac
                get => TryGetValue(key, out object value) ? value : null;
                // PORTED_RVA: 0x4c6278c
                set
                {
                    for (int i = 0; i < _keys.Length; i++)
                    {
                        if (string.Equals(_keys[i], key, StringComparison.OrdinalIgnoreCase))
                        {
                            _values[i] = value;
                            return;
                        }
                    }
                    int len = _keys.Length;
                    Array.Resize(ref _keys, len + 1);
                    Array.Resize(ref _values, len + 1);
                    _keys[len] = key;
                    _values[len] = value;
                }
            }

            // PORTED_RVA: 0x4c5ffdc
            public CompactDict(int count)
            {
                _keys = new string[count];
                _values = new object[count];
            }

            // PORTED_RVA: 0x4c601c4
            public void SetAt(int index, string key, object value)
            {
                _keys[index] = key;
                _values[index] = value;
            }

            // PORTED_RVA: 0x4c62914
            public bool ContainsKey(string key)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (string.Equals(_keys[i], key, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                return false;
            }

            // PORTED_RVA: 0x4c626cc
            public bool TryGetValue(string key, out object value)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (string.Equals(_keys[i], key, StringComparison.OrdinalIgnoreCase))
                    {
                        value = _values[i];
                        return true;
                    }
                }
                value = null;
                return false;
            }

            // PORTED_RVA: 0x4c62994
            public void Add(string key, object value)
            {
                this[key] = value;
            }

            // PORTED_RVA: 0x4c62998
            public bool Remove(string key)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (string.Equals(_keys[i], key, StringComparison.OrdinalIgnoreCase))
                    {
                        int newLen = _keys.Length - 1;
                        string[] newKeys = new string[newLen];
                        object[] newValues = new object[newLen];
                        if (i > 0)
                        {
                            Array.Copy(_keys, 0, newKeys, 0, i);
                            Array.Copy(_values, 0, newValues, 0, i);
                        }
                        if (i < newLen)
                        {
                            Array.Copy(_keys, i + 1, newKeys, i, newLen - i);
                            Array.Copy(_values, i + 1, newValues, i, newLen - i);
                        }
                        _keys = newKeys;
                        _values = newValues;
                        return true;
                    }
                }
                return false;
            }

            // PORTED_RVA: 0x4c62b3c
            public void Add(KeyValuePair<string, object> item)
            {
                this[item.Key] = item.Value;
            }

            // PORTED_RVA: 0x4c62b9c
            public void Clear()
            {
                _keys = Array.Empty<string>();
                _values = Array.Empty<object>();
            }

            // PORTED_RVA: 0x4c62cb4
            public bool Contains(KeyValuePair<string, object> item)
            {
                return TryGetValue(item.Key, out object value) && object.Equals(value, item.Value);
            }

            // PORTED_RVA: 0x4c62d3c
            public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    array[arrayIndex + i] = new KeyValuePair<string, object>(_keys[i], _values[i]);
                }
            }

            // PORTED_RVA: 0x4c62e38
            public bool Remove(KeyValuePair<string, object> item)
            {
                return Remove(item.Key);
            }

            // PORTED_RVA: 0x4c62e7c
            public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    yield return new KeyValuePair<string, object>(_keys[i], _values[i]);
                }
            }

            // PORTED_RVA: 0x4c62f10
            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        private sealed class CompactArray : IList<object>, ICollection<object>, IEnumerable<object>, IEnumerable
        {
            private object[] _data;

            // PORTED_RVA: 0x4c630bc
            public int Count => _data.Length;

            // PORTED_RVA: 0x4c630d4
            public bool IsReadOnly => false;

            public object this[int index]
            {
                // PORTED_RVA: 0x4c630dc
                get => _data[index];
                // PORTED_RVA: 0x4c6310c
                set => _data[index] = value;
            }

            // PORTED_RVA: 0x4c60260
            public CompactArray(int count)
            {
                _data = new object[count];
            }

            // PORTED_RVA: 0x4c602d0
            public void SetAt(int index, object value)
            {
                _data[index] = value;
            }

            // PORTED_RVA: 0x4c63174
            public void Add(object item)
            {
                int len = _data.Length;
                Array.Resize(ref _data, len + 1);
                _data[len] = item;
            }

            // PORTED_RVA: 0x4c63220
            public void Clear()
            {
                _data = Array.Empty<object>();
            }

            // PORTED_RVA: 0x4c632c0
            public bool Contains(object item)
            {
                for (int i = 0; i < _data.Length; i++)
                {
                    if (object.Equals(_data[i], item))
                    {
                        return true;
                    }
                }
                return false;
            }

            // PORTED_RVA: 0x4c6333c
            public void CopyTo(object[] array, int arrayIndex)
            {
                Array.Copy(_data, 0, array, arrayIndex, _data.Length);
            }

            // PORTED_RVA: 0x4c63364
            public IEnumerator<object> GetEnumerator()
            {
                for (int i = 0; i < _data.Length; i++)
                {
                    yield return _data[i];
                }
            }

            // PORTED_RVA: 0x4c633f8
            public int IndexOf(object item)
            {
                for (int i = 0; i < _data.Length; i++)
                {
                    if (object.Equals(_data[i], item))
                    {
                        return i;
                    }
                }
                return -1;
            }

            // PORTED_RVA: 0x4c63468
            public void Insert(int index, object item)
            {
                object[] newData = new object[_data.Length + 1];
                if (index > 0)
                {
                    Array.Copy(_data, 0, newData, 0, index);
                }
                newData[index] = item;
                int tail = _data.Length - index;
                if (tail > 0)
                {
                    Array.Copy(_data, index, newData, index + 1, tail);
                }
                _data = newData;
            }

            // PORTED_RVA: 0x4c63578
            public bool Remove(object item)
            {
                int index = IndexOf(item);
                if (index < 0)
                {
                    return false;
                }
                RemoveAt(index);
                return true;
            }

            // PORTED_RVA: 0x4c635b0
            public void RemoveAt(int index)
            {
                int newLen = _data.Length - 1;
                object[] newData = new object[newLen];
                if (index > 0)
                {
                    Array.Copy(_data, 0, newData, 0, index);
                }
                int tail = newLen - index;
                if (tail > 0)
                {
                    Array.Copy(_data, index + 1, newData, index, tail);
                }
                _data = newData;
            }

            // PORTED_RVA: 0x4c63670
            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        private const int IndexStreamBufferSize = 1024;
        private const int DataStreamBufferSize = 2048;
        private static readonly HashSet<string> LazyRootKeys;
        private readonly Dictionary<string, (long start, long end)> _rootIndex;
        private readonly Dictionary<string, Dictionary<string, (long start, long end)>> _childrenIndexByParent;
        private readonly RawCollections _rawCollections;
        private readonly object _dataStreamLock;
        private FileStream _dataStream;

        // PORTED_RVA: 0x4c61144
        static ReferencesDiskStore()
        {
            LazyRootKeys = new HashSet<string>
            {
                "locations",
                "behaviours",
                "behaviour_tree_nodes",
                "external_behaviour_nodes",
                "behaviour_tree_conditions"
            };
        }

        // PORTED_RVA: 0x4c5dd3c
        public IEnumerable<string> RootKeys => _rootIndex.Keys;

        // PORTED_RVA: 0x4c5dd8c
        public ReferencesDiskStore(string decompressedPath, string indexPath)
        {
            _dataStreamLock = new object();
            _rawCollections = ReadRawCollections(decompressedPath);
            Dictionary<string, string> canonicalStrings = BuildCanonicalStringMap(_rawCollections.Strings);
            long expectedLen = new FileInfo(decompressedPath).Length;
            LoadIndexes(indexPath, expectedLen, canonicalStrings, out _rootIndex, out _childrenIndexByParent);
            _dataStream = new FileStream(decompressedPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, DataStreamBufferSize, FileOptions.RandomAccess);
        }

        // PORTED_RVA: 0x4c5ed54
        private object ReadValueAt(long start)
        {
            lock (_dataStreamLock)
            {
                if (_dataStream == null)
                {
                    throw new ObjectDisposedException("ReferencesDiskStore");
                }
                _dataStream.Seek(start, SeekOrigin.Begin);
                using (BinaryReader br = new BinaryReader(_dataStream, Encoding.UTF8, true))
                {
                    return ReadRawValue(br, _rawCollections);
                }
            }
        }

        // PORTED_RVA: 0x4c5f08c
        public IDictionary<string, object> CreateChunkedChildrenNode(string topLevelKey)
        {
            return HasAnyChild(topLevelKey) ? (IDictionary<string, object>)new LazyChildrenDict(this, topLevelKey) : EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4c5f320
        public bool TryCreateLazyRootNode(string topLevelKey, out ILazyRepositoryNode lazyNode)
        {
            if (HasAnyChild(topLevelKey))
            {
                lazyNode = new LazyRootNode(this, topLevelKey);
                return true;
            }
            lazyNode = null;
            return false;
        }

        public ILazySingleRootNode CreateLazySingleRootNode(string topLevelKey)
        {
            return new LazySingleRootNode(this, topLevelKey);
        }

        public ILazyDiskSection CreateDiskLazySection(string topLevelKey)
        {
            if (!_rootIndex.TryGetValue(topLevelKey, out (long start, long end) range))
            {
                return null;
            }
            long lenLong = range.end - range.start;
            if (lenLong <= 5 || lenLong > int.MaxValue)
            {
                return null;
            }
            int len = (int)lenLong;
            bool rented = len <= 524288;
            byte[] buf = rented ? ArrayPool<byte>.Shared.Rent(len) : new byte[len];
            try
            {
                lock (_dataStreamLock)
                {
                    if (_dataStream == null)
                    {
                        throw new ObjectDisposedException("ReferencesDiskStore");
                    }
                    _dataStream.Seek(range.start, SeekOrigin.Begin);
                    int total = 0;
                    while (total < len)
                    {
                        int read = _dataStream.Read(buf, total, len - total);
                        if (read <= 0)
                        {
                            return null;
                        }
                        total += read;
                    }
                }

                if (buf[0] != 0)
                {
                    return null;
                }
                int count = BitConverter.ToInt32(buf, 1);
                int pos = 5;
                Dictionary<string, long> offsets = new Dictionary<string, long>(count, StringComparer.Ordinal);
                string[] strings = _rawCollections.Strings;
                for (int i = 0; i < count; i++)
                {
                    if (buf[pos] != 2 || buf[pos + 1] != 5)
                    {
                        return null;
                    }
                    int strIdx = BitConverter.ToInt32(buf, pos + 2);
                    pos += 6;
                    string key = strings[strIdx] ?? string.Empty;
                    offsets[key] = range.start + pos;
                    SkipRawValue(buf, ref pos);
                }
                return new DiskLazySection(this, offsets);
            }
            finally
            {
                if (rented)
                {
                    ArrayPool<byte>.Shared.Return(buf, false);
                }
            }
        }

        private static void SkipRawValue(byte[] buf, ref int pos)
        {
            byte typeId = buf[pos++];
            switch (typeId)
            {
                case 0:
                {
                    int count = BitConverter.ToInt32(buf, pos);
                    pos += 4;
                    for (int i = 0; i < count; i++)
                    {
                        pos += 6;
                        SkipRawValue(buf, ref pos);
                    }
                    break;
                }
                case 1:
                {
                    int count = BitConverter.ToInt32(buf, pos);
                    pos += 4;
                    for (int i = 0; i < count; i++)
                    {
                        SkipRawValue(buf, ref pos);
                    }
                    break;
                }
                case 2:
                    pos += 5;
                    break;
                default:
                    throw new InvalidDataException("Unknown typeId " + typeId);
            }
        }

        // PORTED_RVA: 0x4c5f3fc
        public IDictionary<string, object> LoadRootAsDict(string topLevelKey)
        {
            object value = LoadRoot(topLevelKey);
            if (value is IDictionary<string, object> dict)
            {
                return dict;
            }
            throw new InvalidDataException("Top-level '" + topLevelKey + "' is " + value?.GetType().Name + ", expected dict");
        }

        // PORTED_RVA: 0x4c5f584
        public object LoadRoot(string topLevelKey)
        {
            if (_rootIndex.TryGetValue(topLevelKey, out (long start, long end) range))
            {
                return ReadValueAt(range.start);
            }
            return EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4c5f664
        public IDictionary<string, object> LoadChildAsDict(string topLevelKey, string childKey)
        {
            if (TryGetChildRange(topLevelKey, childKey, out (long start, long end) range))
            {
                return LoadRangeAsDict(range, topLevelKey, childKey);
            }
            return EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4c5f7dc
        private IDictionary<string, object> LoadRangeAsDict((long start, long end) range, string topLevelKey, string childKey)
        {
            object value = ReadValueAt(range.start);
            if (value is IDictionary<string, object> dict)
            {
                return dict;
            }
            throw new InvalidDataException("'" + topLevelKey + "/" + childKey + "' is " + value?.GetType().Name + ", expected dict");
        }

        // PORTED_RVA: 0x4c5f00c
        private static object ReadRawValue(BinaryReader br, RawCollections collections)
        {
            byte typeId = br.ReadByte();
            return ReadRawValueAfterType(typeId, br, collections);
        }

        // PORTED_RVA: 0x4c5f9a0
        private static object ReadRawValueAfterType(byte typeId, BinaryReader br, RawCollections collections)
        {
            switch (typeId)
            {
                case 0:
                    return ReadRawDict(br, collections);
                case 1:
                    return ReadRawArray(br, collections);
                case 2:
                    return ReadRawProxy(br, collections);
                default:
                    throw new InvalidDataException(string.Format("Unknown typeId {0}", typeId));
            }
        }

        // PORTED_RVA: 0x4c5faf0
        private static IDictionary<string, object> ReadRawDict(BinaryReader br, RawCollections collections)
        {
            int count = br.ReadInt32();
            CompactDict dict = new CompactDict(count);
            for (int i = 0; i < count; i++)
            {
                string key = ReadRawStringProxy(br, collections);
                object value = ReadRawValue(br, collections);
                dict.SetAt(i, key, value);
            }
            return dict;
        }

        // PORTED_RVA: 0x4c5fbf0
        private static IList<object> ReadRawArray(BinaryReader br, RawCollections collections)
        {
            int count = br.ReadInt32();
            CompactArray array = new CompactArray(count);
            for (int i = 0; i < count; i++)
            {
                array.SetAt(i, ReadRawValue(br, collections));
            }
            return array;
        }

        // PORTED_RVA: 0x4c5fcdc
        private static object ReadRawProxy(BinaryReader br, RawCollections collections)
        {
            byte proxyTypeId = br.ReadByte();
            int index = br.ReadInt32();
            switch (proxyTypeId)
            {
                case 0:
                    return GetOrCreateBox(collections.Ints, collections.IntBoxes, index);
                case 1:
                    return GetOrCreateBox(collections.Longs, collections.LongBoxes, index);
                case 2:
                    return GetOrCreateBox(collections.Floats, collections.FloatBoxes, index);
                case 3:
                    return GetOrCreateBox(collections.Doubles, collections.DoubleBoxes, index);
                case 4:
                    return GetOrCreateBox(collections.Bools, collections.BoolBoxes, index);
                case 5:
                    return collections.Strings[index] ?? string.Empty;
                default:
                    throw new InvalidDataException(string.Format("Unknown proxyTypeId {0}", proxyTypeId));
            }
        }

        // PORTED_RVA: 0x680eb38
        private static object GetOrCreateBox<T>(T[] values, object[] boxes, int index) where T : struct
        {
            if (boxes == null)
            {
                return values[index];
            }
            object boxed = boxes[index];
            if (boxed != null)
            {
                return boxed;
            }
            boxed = values[index];
            boxes[index] = boxed;
            return boxed;
        }

        // PORTED_RVA: 0x4c6007c
        private static string ReadRawStringProxy(BinaryReader br, RawCollections collections)
        {
            byte typeId = br.ReadByte();
            if (typeId != 2)
            {
                throw new InvalidDataException(string.Format("Key must be proxy, got {0}", typeId));
            }
            byte proxyTypeId = br.ReadByte();
            if (proxyTypeId != 5)
            {
                throw new InvalidDataException(string.Format("Key must be string proxy, got {0}", proxyTypeId));
            }
            int index = br.ReadInt32();
            return collections.Strings[index] ?? string.Empty;
        }

        // PORTED_RVA: 0x4c5e5b8
        private static void LoadIndexes(string indexPath, long expectedLen, Dictionary<string, string> canonicalStrings, out Dictionary<string, (long start, long end)> root, out Dictionary<string, Dictionary<string, (long start, long end)>> childrenByParent)
        {
            using (FileStream fs = new FileStream(indexPath, FileMode.Open, FileAccess.Read, FileShare.Read, IndexStreamBufferSize, FileOptions.RandomAccess))
            using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8, false))
            {
                ReadIndexHeader(br, out long len);
                if (len != expectedLen)
                {
                    throw new InvalidOperationException("Different decompressed length.");
                }

                int rootCount = br.ReadInt32();
                root = new Dictionary<string, (long start, long end)>(rootCount);
                for (int i = 0; i < rootCount; i++)
                {
                    string key = CanonicalizeString(br.ReadString(), canonicalStrings);
                    long start = br.ReadInt64();
                    long end = br.ReadInt64();
                    root[key] = (start, end);
                }

                int childCount = br.ReadInt32();
                childrenByParent = new Dictionary<string, Dictionary<string, (long start, long end)>>();
                for (int i = 0; i < childCount; i++)
                {
                    string parent = CanonicalizeString(br.ReadString(), canonicalStrings);
                    string child = CanonicalizeString(br.ReadString(), canonicalStrings);
                    long start = br.ReadInt64();
                    long end = br.ReadInt64();
                    if (LazyRootKeys.Contains(parent))
                    {
                        if (!childrenByParent.TryGetValue(parent, out Dictionary<string, (long start, long end)> childMap))
                        {
                            childMap = new Dictionary<string, (long start, long end)>();
                            childrenByParent[parent] = childMap;
                        }
                        childMap[child] = (start, end);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c5e3ac
        private static Dictionary<string, string> BuildCanonicalStringMap(string[] strings)
        {
            if (strings == null || strings.Length == 0)
            {
                return new Dictionary<string, string>(0, StringComparer.Ordinal);
            }
            Dictionary<string, string> map = new Dictionary<string, string>(strings.Length, StringComparer.Ordinal);
            for (int i = 0; i < strings.Length; i++)
            {
                string s = strings[i] ?? string.Empty;
                if (!map.ContainsKey(s))
                {
                    map[s] = s;
                }
            }
            return map;
        }

        // PORTED_RVA: 0x4c60364
        private static string CanonicalizeString(string value, Dictionary<string, string> canonicalStrings)
        {
            if (value == null)
            {
                return string.Empty;
            }
            return canonicalStrings.TryGetValue(value, out string canonical) ? canonical : value;
        }

        // PORTED_RVA: 0x4c603f8
        public void Dispose()
        {
            lock (_dataStreamLock)
            {
                _dataStream?.Dispose();
                _dataStream = null;
            }
        }

        // PORTED_RVA: 0x4c604cc
        public void OptimizeForLocationsOnly()
        {
            _rootIndex.Clear();
        }

        // PORTED_RVA: 0x4c6051c
        public void ClearProxyBoxCaches()
        {
            _rawCollections.IntBoxes = null;
            _rawCollections.LongBoxes = null;
            _rawCollections.FloatBoxes = null;
            _rawCollections.DoubleBoxes = null;
            _rawCollections.BoolBoxes = null;
        }

        // PORTED_RVA: 0x4c5df10
        private static RawCollections ReadRawCollections(string decompressedPath)
        {
            using (FileStream fs = new FileStream(decompressedPath, FileMode.Open, FileAccess.Read, FileShare.Read, DataStreamBufferSize, FileOptions.SequentialScan))
            using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8, false))
            {
                int[] ints = ReadIntCollection(br);
                long[] longs = ReadLongCollection(br);
                float[] floats = ReadFloatCollection(br);
                double[] doubles = ReadDoubleCollection(br);
                bool[] bools = ReadBoolCollection(br);
                string[] strings = ReadStringCollectionFast(br);
                return new RawCollections
                {
                    Ints = ints,
                    IntBoxes = new object[ints.Length],
                    Longs = longs,
                    LongBoxes = new object[longs.Length],
                    Floats = floats,
                    FloatBoxes = new object[floats.Length],
                    Doubles = doubles,
                    DoubleBoxes = new object[doubles.Length],
                    Bools = bools,
                    BoolBoxes = new object[bools.Length],
                    Strings = strings
                };
            }
        }

        // PORTED_RVA: 0x4c605cc
        private static int[] ReadIntCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            int[] result = new int[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = br.ReadInt32();
            }
            return result;
        }

        // PORTED_RVA: 0x4c60698
        private static long[] ReadLongCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            long[] result = new long[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = br.ReadInt64();
            }
            return result;
        }

        // PORTED_RVA: 0x4c60764
        private static float[] ReadFloatCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            float[] result = new float[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = br.ReadSingle();
            }
            return result;
        }

        // PORTED_RVA: 0x4c60830
        private static double[] ReadDoubleCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            double[] result = new double[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = br.ReadDouble();
            }
            return result;
        }

        // PORTED_RVA: 0x4c608fc
        private static bool[] ReadBoolCollection(BinaryReader br)
        {
            int count = br.ReadInt32();
            bool[] result = new bool[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = br.ReadBoolean();
            }
            return result;
        }

        // PORTED_RVA: 0x4c609c8
        private static string[] ReadStringCollectionFast(BinaryReader br)
        {
            int count = br.ReadInt32();
            string[] result = new string[count];
            for (int i = 0; i < count; i++)
            {
                int byteCount = br.ReadInt32();
                result[i] = ReadUtf8String(br, byteCount);
            }
            return result;
        }

        // PORTED_RVA: 0x4c60af0
        private static string ReadUtf8String(BinaryReader br, int byteCount)
        {
            if (byteCount <= 0)
            {
                return string.Empty;
            }
            ArrayPool<byte> pool = ArrayPool<byte>.Shared;
            byte[] buffer = pool.Rent(byteCount);
            try
            {
                int total = 0;
                while (total < byteCount)
                {
                    int read = br.Read(buffer, total, byteCount - total);
                    if (read <= 0)
                    {
                        throw new EndOfStreamException("Unexpected end of stream while reading string.");
                    }
                    total += read;
                }
                return Encoding.UTF8.GetString(buffer, 0, byteCount);
            }
            finally
            {
                pool.Return(buffer, false);
            }
        }

        // PORTED_RVA: 0x4c5f73c
        private bool TryGetChildRange(string topLevelKey, string childKey, out (long start, long end) range)
        {
            if (TryGetChildIndex(topLevelKey, out Dictionary<string, (long start, long end)> childIndex))
            {
                return childIndex.TryGetValue(childKey, out range);
            }
            range = default;
            return false;
        }

        // PORTED_RVA: 0x4c60d64
        private bool TryGetChildIndex(string topLevelKey, out Dictionary<string, (long start, long end)> childIndex)
        {
            return _childrenIndexByParent.TryGetValue(topLevelKey, out childIndex);
        }

        // PORTED_RVA: 0x4c5f160
        private bool HasAnyChild(string topLevelKey)
        {
            return _childrenIndexByParent.TryGetValue(topLevelKey, out Dictionary<string, (long start, long end)> childIndex) && childIndex.Count > 0;
        }

        // PORTED_RVA: 0x4c60dcc
        public static bool TryReadIndexLength(string indexPath, out long len)
        {
            try
            {
                using (FileStream fs = new FileStream(indexPath, FileMode.Open, FileAccess.Read, FileShare.Read, IndexStreamBufferSize, FileOptions.RandomAccess))
                using (BinaryReader br = new BinaryReader(fs, Encoding.UTF8, false))
                {
                    ReadIndexHeader(br, out len);
                    return true;
                }
            }
            catch (Exception)
            {
                len = 0;
                return false;
            }
        }

        // PORTED_RVA: 0x4c60338
        private static void ReadIndexHeader(BinaryReader br, out long len)
        {
            len = br.ReadInt64();
        }
    }
}
