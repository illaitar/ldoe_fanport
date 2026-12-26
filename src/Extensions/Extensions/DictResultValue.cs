// PORTED_CLASS: Extensions.DictResultValue
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Extensions
{
    public class DictResultValue : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ICustomValue
    {
        private string[] _keys;
        private object[] _values;
        private Dictionary<string, int> _keyToIndex;

        // PORTED_RVA: 0x60b1170
        public int Count => _keys.Length;

        // PORTED_RVA: 0x60b149c
        public bool IsReadOnly => true;

        // PORTED_RVA: 0x60b1bb0
        // PORTED_RVA: 0x60b1c4c
        public object this[string key]
        {
            get
            {
                if (_keyToIndex != null && _keyToIndex.TryGetValue(key, out int index))
                {
                    return _values[index];
                }
                return null;
            }
            set
            {
                if (_keyToIndex != null && _keyToIndex.TryGetValue(key, out int index))
                {
                    _values[index] = value;
                    return;
                }

                int newIndex = _keys.Length;
                Array.Resize(ref _keys, newIndex + 1);
                Array.Resize(ref _values, newIndex + 1);
                _keys[newIndex] = key;
                _values[newIndex] = value;
                _keyToIndex[_keys[newIndex]] = newIndex;
            }
        }

        // PORTED_RVA: 0x60b1e18
        public ICollection<string> Keys => _keys;

        // PORTED_RVA: 0x60b1e20
        public ICollection<object> Values => _values;

        // PORTED_RVA: 0x60ae87c
        public DictResultValue()
        {
        }

        // PORTED_RVA: 0x60a3020
        public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            for (int i = 0; i < _keys.Length; i++)
            {
                yield return new KeyValuePair<string, object>(_keys[i], _values[i]);
            }
        }

        // PORTED_RVA: 0x60b0e98
        public object GetInsideData()
        {
            Dictionary<string, object> result = new Dictionary<string, object>(_keys.Length);
            foreach (KeyValuePair<string, object> kvp in this)
            {
                result[kvp.Key] = kvp.Value.NormalizeToPrimitiveValue();
            }
            return result;
        }

        // PORTED_RVA: 0x60b1188
        public int GetHash()
        {
            return _values.GetHashCode() ^ _keys.GetHashCode();
        }

        // PORTED_RVA: 0x60b11d0
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _keys.GetEnumerator();
        }

        // PORTED_RVA: 0x60b11e8
        public void Add(KeyValuePair<string, object> item)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60b1220
        public void Clear()
        {
            _keys = Array.Empty<string>();
            _values = Array.Empty<object>();
            _keyToIndex = new Dictionary<string, int>(0, StringComparer.OrdinalIgnoreCase);
        }

        // PORTED_RVA: 0x60b13f4
        public bool Contains(KeyValuePair<string, object> item)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60b142c
        public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60b1464
        public bool Remove(KeyValuePair<string, object> item)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60b14a4
        public void Add(string key, object value)
        {
            int index = _keys.Length;
            Array.Resize(ref _keys, index + 1);
            Array.Resize(ref _values, index + 1);
            _keys[index] = key;
            _values[index] = value;
            if (_keyToIndex == null)
            {
                _keyToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }
            _keyToIndex[key] = index;
        }

        // PORTED_RVA: 0x60b1694
        public bool ContainsKey(string key)
        {
            return _keyToIndex != null && _keyToIndex.ContainsKey(key);
        }

        // PORTED_RVA: 0x60b16f4
        public bool Remove(string key)
        {
            if (_keyToIndex == null || !_keyToIndex.TryGetValue(key, out int index))
            {
                return false;
            }

            string[] newKeys = new string[_keys.Length - 1];
            object[] newValues = new object[_values.Length - 1];
            if (index > 0)
            {
                Array.Copy(_keys, 0, newKeys, 0, index);
                Array.Copy(_values, 0, newValues, 0, index);
            }

            int tailCount = newKeys.Length - index;
            if (tailCount > 0)
            {
                Array.Copy(_keys, index + 1, newKeys, index, tailCount);
                Array.Copy(_values, index + 1, newValues, index, newValues.Length - index);
            }

            _keys = newKeys;
            _values = newValues;
            _keyToIndex = new Dictionary<string, int>(_keys.Length, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _keys.Length; i++)
            {
                _keyToIndex[_keys[i]] = i;
            }
            return true;
        }

        // PORTED_RVA: 0x60b19b0
        private int IndexOf(string key)
        {
            return _keyToIndex.TryGetValue(key, out int index) ? index : -1;
        }

        // PORTED_RVA: 0x60b1af8
        public bool TryGetValue(string key, out object value)
        {
            if (_keyToIndex != null && _keyToIndex.TryGetValue(key, out int index))
            {
                value = _values[index];
                return true;
            }
            value = null;
            return false;
        }

        // PORTED_RVA: 0x60ae884
        public void Deserialize(CollectionsValue collectionsValue, BinaryReader stream)
        {
            int count = stream.ReadInt32();
            _keys = new string[count];
            _values = new object[count];
            _keyToIndex = new Dictionary<string, int>(count, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < count; i++)
            {
                StringValueCustom keyValue = (StringValueCustom)GetValue(collectionsValue, stream);
                ICustomValue val = GetValue(collectionsValue, stream);
                _keys[i] = keyValue._value;
                _values[i] = val;
                _keyToIndex[_keys[i]] = i;
            }
        }

        // PORTED_RVA: 0x60b1e28
        private ICustomValue GetValue(CollectionsValue collectionsValue, BinaryReader stream)
        {
            byte type = stream.ReadByte();
            switch (type)
            {
                case 0:
                    DictResultValue dict = new DictResultValue();
                    dict.Deserialize(collectionsValue, stream);
                    return dict;
                case 1:
                    ArrayResultValue array = new ArrayResultValue();
                    array.Deserialize(collectionsValue, stream);
                    return array;
                case 2:
                    return GetProxyObject(collectionsValue, stream);
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x60b1f24
        private static ICustomValue GetProxyObject(CollectionsValue collectionsValue, BinaryReader stream)
        {
            byte id = stream.ReadByte();
            int index = stream.ReadInt32();
            switch (id)
            {
                case 0:
                    return collectionsValue.IntCollectionValue.GetCustomValue(index);
                case 1:
                    return collectionsValue.LongCollectionValue.GetCustomValue(index);
                case 2:
                    return collectionsValue.FloatCollectionValue.GetCustomValue(index);
                case 3:
                    return collectionsValue.DoubleCollectionValue.GetCustomValue(index);
                case 4:
                    return collectionsValue.BoolCollectionValue.GetCustomValue(index);
                case 5:
                    return collectionsValue.StringCollectionValue.GetCustomValue(index);
                default:
                    return null;
            }
        }
    }
}
