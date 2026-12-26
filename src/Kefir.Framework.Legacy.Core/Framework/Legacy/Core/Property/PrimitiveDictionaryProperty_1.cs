// PORTED_CLASS: Framework.Legacy.Core.Property.PrimitiveDictionaryProperty`1
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class PrimitiveDictionaryProperty<T> : Property, IProperty, IIdentified, IDictionary<string, T>, ICollection<KeyValuePair<string, T>>, IEnumerable<KeyValuePair<string, T>>, IEnumerable
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly IDictionary<string, T> _value = new Dictionary<string, T>();
        private readonly ICollection<string> _added = new HashSet<string>();
        private readonly ICollection<string> _changed = new HashSet<string>();
        private readonly ICollection<string> _removed = new HashSet<string>();

        // PORTED_RVA: 0x77205cc
        // PORTED_RVA: 0x772067c
        public event UpdatedDictionaryHandler<T> Updated;

        // PORTED_RVA: 0x7720fb8
        public int Count => _value.Count;

        // PORTED_RVA: 0x7721044
        public bool IsReadOnly => _value.IsReadOnly;

        public T this[string key]
        {
            // PORTED_RVA: 0x7721398
            get => _value[key];
            // PORTED_RVA: 0x7721434
            set
            {
                bool exists = _value.ContainsKey(key);
                _value[key] = value;
                if (exists)
                {
                    AddToChanged(key);
                }
                else
                {
                    AddToAdded(key);
                }
            }
        }

        // PORTED_RVA: 0x77215a4
        public ICollection<string> Keys => _value.Keys;

        // PORTED_RVA: 0x7721634
        public ICollection<T> Values => _value.Values;

        // PORTED_RVA: 0x772072c
        protected PrimitiveDictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x772088c
        public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
        {
            return _value.GetEnumerator();
        }

        // PORTED_RVA: 0x7720918
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x7720928
        public void Add(KeyValuePair<string, T> item)
        {
            AddToAdded(item.Key);
            _value.Add(item);
        }

        // PORTED_RVA: 0x77209e4
        public void Clear()
        {
            foreach (string key in _value.Keys)
            {
                AddToRemoved(key);
            }
            _value.Clear();
        }

        // PORTED_RVA: 0x7720d98
        public bool Contains(KeyValuePair<string, T> item)
        {
            return _value.Contains(item);
        }

        // PORTED_RVA: 0x7720e40
        public void CopyTo(KeyValuePair<string, T>[] array, int arrayIndex)
        {
            _value.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x7720ee8
        public bool Remove(KeyValuePair<string, T> item)
        {
            bool result = _value.Remove(item);
            if (result)
            {
                AddToRemoved(item.Key);
            }
            return result;
        }

        // PORTED_RVA: 0x77210d4
        public bool ContainsKey(string key)
        {
            return _value.ContainsKey(key);
        }

        // PORTED_RVA: 0x7721174
        public void Add(string key, T value)
        {
            AddToAdded(key);
            _value.Add(key, value);
        }

        // PORTED_RVA: 0x7721230
        public bool Remove(string key)
        {
            bool result = _value.Remove(key);
            if (result)
            {
                AddToRemoved(key);
            }
            return result;
        }

        // PORTED_RVA: 0x77212f0
        public bool TryGetValue(string key, out T value)
        {
            return _value.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x77216c4
        private void AddToAdded(string key)
        {
            _changed.Add(key);
            if (!_removed.Remove(key))
            {
                _added.Add(key);
            }
            MarkChanges();
        }

        // PORTED_RVA: 0x772185c
        private void AddToChanged(string key)
        {
            _changed.Add(key);
            MarkChanges();
        }

        // PORTED_RVA: 0x7721918
        private void AddToRemoved(string key)
        {
            _changed.Remove(key);
            if (!_added.Remove(key))
            {
                _removed.Add(key);
            }
            MarkChanges();
        }

        // PORTED_RVA: 0x7721ab0
        public override IValue To(IReplicationSettings settings)
        {
            if (_value.Count == 0)
            {
                return _nullValue;
            }
            Dictionary<string, IValue> result = new Dictionary<string, IValue>(_value.Count);
            foreach (KeyValuePair<string, T> item in _value)
            {
                result.Add(item.Key, ToValue(item.Value));
            }
            return new DictionaryValue(result);
        }

        // PORTED_RVA: 0x7721fa0
        public override IValue Diff(IReplicationSettings settings)
        {
            Dictionary<string, IValue> result = new Dictionary<string, IValue>(_changed.Count + _removed.Count);
            foreach (string key in _changed)
            {
                result.Add(key, ToValue(_value[key]));
            }
            foreach (string key in _removed)
            {
                result.Add(key, _nullValue);
            }
            return new DictionaryValue(result);
        }

        // PORTED_RVA: 0x7722758
        public override void From(IValue value)
        {
            _value.Clear();
            foreach (KeyValuePair<string, IValue> item in value.TryAsDictionary())
            {
                _value.Add(item.Key, FromValue(item.Value));
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x7722be0
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> item in value.AsDictionary())
            {
                if (item.Value.IsNull)
                {
                    _value.Remove(item.Key);
                }
                else
                {
                    _value[item.Key] = FromValue(item.Value);
                }
            }
            CallUpdated();
        }

        protected abstract IValue ToValue(T item);
        protected abstract T FromValue(IValue value);

        // PORTED_RVA: 0x7723108
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            stream.WriteInt(_value.Count);
            foreach (KeyValuePair<string, T> item in _value)
            {
                stream.WriteString(item.Key);
                ToBinaryItem(settings, stream, item.Value);
            }
        }

        // PORTED_RVA: 0x7723558
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _value.Clear();
            if (stream.TryReadInt(out int count))
            {
                for (int i = 0; i < count; i++)
                {
                    bool keyRead = stream.TryReadString(out string key);
                    bool itemRead = TryFromBinaryItem(settings, stream, out T item);
                    if (keyRead && itemRead)
                    {
                        _value.Add(key, item);
                    }
                }
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x772381c
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            if (stream.TryReadInt(out int updateCount))
            {
                for (int i = 0; i < updateCount; i++)
                {
                    bool keyRead = stream.TryReadString(out string key);
                    bool itemRead = TryFromBinaryItem(settings, stream, out T item);
                    if (keyRead && itemRead)
                    {
                        _value[key] = item;
                    }
                }
            }
            if (stream.TryReadInt(out int removeCount))
            {
                for (int i = 0; i < removeCount; i++)
                {
                    if (stream.TryReadString(out string key))
                    {
                        _value.Remove(key);
                    }
                }
            }
            CallUpdated();
        }

        protected abstract void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, T item);
        protected abstract bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out T item);

        // PORTED_RVA: 0x7723bd0
        public override void CompleteChanges()
        {
            _changed.Clear();
            _added.Clear();
            _removed.Clear();
            base.CompleteChanges();
        }

        // PORTED_RVA: 0x7723d4c
        private void CallUpdated()
        {
            Updated?.Invoke(this);
        }
    }
}
