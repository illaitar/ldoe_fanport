// PORTED_CLASS: Models.Property.PrimitiveDualDictionaryProperty`1
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Models.Property
{
    public abstract class PrimitiveDualDictionaryProperty<T> : Framework.Legacy.Core.Property.Property, IProperty, IIdentified, IDictionary<string, T>, ICollection<KeyValuePair<string, T>>, IEnumerable<KeyValuePair<string, T>>, IEnumerable
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly IDictionary<string, T> _value = new Dictionary<string, T>();
        private readonly IDictionary<T, string> _dualValue = new Dictionary<T, string>();
        private readonly ICollection<string> _changed = new HashSet<string>();
        private readonly ICollection<string> _added = new HashSet<string>();
        private readonly ICollection<string> _removed = new HashSet<string>();

        // PORTED_RVA: 0x772f08c
        // PORTED_RVA: 0x772f13c
        public event DualDictionaryPropertyHandler<T> Updated;

        // PORTED_RVA: 0x772fda4
        public int Count => _value.Count;

        // PORTED_RVA: 0x772fe30
        public bool IsReadOnly => _value.IsReadOnly;

        public T this[string key]
        {
            // PORTED_RVA: 0x7730344
            get => _value[key];
            // PORTED_RVA: 0x77303e0
            set
            {
                _value[key] = value;
                _dualValue[value] = key;
                AddToChanged(key);
            }
        }

        // PORTED_RVA: 0x7730530
        public ICollection<string> Keys => _value.Keys;

        // PORTED_RVA: 0x77305c0
        public ICollection<T> Values => _value.Values;

        // PORTED_RVA: 0x772f1ec
        protected PrimitiveDualDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x772f390
        public bool TryGetFirst(T second, out string first)
        {
            return _dualValue.TryGetValue(second, out first);
        }

        // PORTED_RVA: 0x772f438
        public string GetFirst(T second)
        {
            return _dualValue[second];
        }

        // PORTED_RVA: 0x772f4d4
        public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
        {
            return _value.GetEnumerator();
        }

        // PORTED_RVA: 0x772f560
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x772f570
        public void Add(KeyValuePair<string, T> item)
        {
            AddToChanged(item.Key);
            _value.Add(item);
            _dualValue.Add(item.Value, item.Key);
        }

        // PORTED_RVA: 0x772f6b8
        public void Clear()
        {
            foreach (string key in _value.Keys)
            {
                AddToRemoved(key);
            }
            _dualValue.Clear();
            _value.Clear();
        }

        // PORTED_RVA: 0x772faf0
        public bool Contains(KeyValuePair<string, T> item)
        {
            return _value.Contains(item);
        }

        // PORTED_RVA: 0x772fb98
        public void CopyTo(KeyValuePair<string, T>[] array, int arrayIndex)
        {
            _value.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x772fc40
        public bool Remove(KeyValuePair<string, T> item)
        {
            if (_value.Remove(item) && _dualValue.Remove(item.Value))
            {
                AddToRemoved(item.Key);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x772fec0
        public bool ContainsKey(string key)
        {
            return _value.ContainsKey(key);
        }

        // PORTED_RVA: 0x772ff60
        public void Add(string key, T value)
        {
            AddToChanged(key);
            _value.Add(key, value);
            _dualValue.Add(value, key);
        }

        // PORTED_RVA: 0x77300a8
        public bool Remove(string key)
        {
            if (_value.TryGetValue(key, out T value) && _value.Remove(key) && _dualValue.Remove(value))
            {
                AddToRemoved(key);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x773029c
        public bool TryGetValue(string key, out T value)
        {
            return _value.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x7730650
        private void AddToRemoved(string key)
        {
            _changed.Remove(key);
            if (!_added.Remove(key))
            {
                _removed.Add(key);
            }
            MarkChanges();
        }

        // PORTED_RVA: 0x77307e8
        private void AddToChanged(string key)
        {
            _changed.Add(key);
            if (!_removed.Remove(key))
            {
                _added.Add(key);
            }
            MarkChanges();
        }

        // PORTED_RVA: 0x7730980
        public override IValue To(IReplicationSettings settings)
        {
            if (_value.Count == 0)
            {
                return _nullValue;
            }
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>(_value.Count);
            foreach (KeyValuePair<string, T> pair in _value)
            {
                dict.Add(pair.Key, ToValue(pair.Value));
            }
            return new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x7730e70
        public override IValue Diff(IReplicationSettings settings)
        {
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>(_changed.Count + _removed.Count);
            foreach (string key in _changed)
            {
                dict.Add(key, ToValue(_value[key]));
            }
            foreach (string key in _removed)
            {
                dict.Add(key, _nullValue);
            }
            return new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x7731628
        public override void From(IValue value)
        {
            _value.Clear();
            _dualValue.Clear();
            foreach (KeyValuePair<string, IValue> pair in value.TryAsDictionary())
            {
                T item = FromValue(pair.Value);
                _value.Add(pair.Key, item);
                _dualValue.Add(item, pair.Key);
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x7731bd0
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.AsDictionary())
            {
                if (pair.Value.IsNull)
                {
                    if (_value.TryGetValue(pair.Key, out T existing))
                    {
                        _value.Remove(pair.Key);
                        _dualValue.Remove(existing);
                    }
                }
                else
                {
                    T item = FromValue(pair.Value);
                    _value[pair.Key] = item;
                    _dualValue[item] = pair.Key;
                }
            }
            CallUpdated();
        }

        protected abstract IValue ToValue(T item);
        protected abstract T FromValue(IValue value);

        // PORTED_RVA: 0x77322d0
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            stream.WriteInt(_value.Count);
            foreach (KeyValuePair<string, T> pair in _value)
            {
                stream.WriteString(pair.Key);
                ToBinaryValue(settings, stream, pair.Value);
            }
        }

        // PORTED_RVA: 0x7732720
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _value.Clear();
            _dualValue.Clear();
            stream.TryReadInt(out int count);
            for (int i = 0; i < count; i++)
            {
                if (stream.TryReadString(out string key) && FromBinaryValue(settings, stream, out T item))
                {
                    _value.Add(key, item);
                    _dualValue.Add(item, key);
                }
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x7732ae8
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            stream.TryReadInt(out int removedCount);
            for (int i = 0; i < removedCount; i++)
            {
                if (stream.TryReadString(out string key) && _value.TryGetValue(key, out T existing))
                {
                    _value.Remove(key);
                    _dualValue.Remove(existing);
                }
            }
            stream.TryReadInt(out int changedCount);
            for (int j = 0; j < changedCount; j++)
            {
                if (stream.TryReadString(out string key) && FromBinaryValue(settings, stream, out T item))
                {
                    _value[key] = item;
                    _dualValue[item] = key;
                }
            }
            CallUpdated();
        }

        protected abstract void ToBinaryValue(IReplicationSettings settings, IBinaryWriteStream stream, T item);
        protected abstract bool FromBinaryValue(IReplicationSettings settings, IBinaryReadStream stream, out T item);

        // PORTED_RVA: 0x773303c
        public override void CompleteChanges()
        {
            _added.Clear();
            _changed.Clear();
            _removed.Clear();
            base.CompleteChanges();
        }

        // PORTED_RVA: 0x77331b8
        private void CallUpdated()
        {
            Updated?.Invoke(this);
        }
    }
}
