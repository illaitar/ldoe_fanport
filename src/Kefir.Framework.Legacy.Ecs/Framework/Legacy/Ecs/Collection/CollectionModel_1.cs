// PORTED_CLASS: Framework.Legacy.Ecs.Collection.CollectionModel`1
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Collection
{
    public class CollectionModel<T> : Property, ICollectionModel<T>, IEnumerable<T>, IEnumerable, IDictionaryCollection<T>, IModel, IProperty, IIdentified
        where T : IModel
    {
        protected readonly Func<string, T> _build;
        protected readonly ICollection<string> _added = new HashSet<string>();
        protected readonly ICollection<string> _removed = new HashSet<string>();
        protected readonly ICollection<string> _changed = new HashSet<string>();
        protected IDictionary<string, T> _items = new Dictionary<string, T>();
        private readonly IValue _nullValue = new NullValue();
        private readonly HashSet<string> _itemsFilter = new HashSet<string>();

        // PORTED_RVA: 0x8141d14
        // PORTED_RVA: 0x8141dc4
        public event KeyModelsHandler<T> Added;

        // PORTED_RVA: 0x8141e74
        // PORTED_RVA: 0x8141f24
        public event KeyModelsHandler<T> Removed;

        // PORTED_RVA: 0x81421d4
        public IEnumerable<string> Keys => _items.Keys;

        // PORTED_RVA: 0x8142264
        public int Count => _items.Count;

        // PORTED_RVA: 0x8142390
        public T this[string key] => _items[key];

        // PORTED_RVA: 0x8141fd4
        public CollectionModel(string id, Func<string, T> build, IEnumerable<string> itemsFilter = null)
            : base(id)
        {
            _build = build;
            if (itemsFilter != null)
            {
                _itemsFilter = new HashSet<string>(itemsFilter);
            }
        }

        // PORTED_RVA: 0x81422f0
        public bool Contains(string key)
        {
            return _items.ContainsKey(key);
        }

        // PORTED_RVA: 0x814242c
        public bool TryGetValue(string key, out T value)
        {
            return _items.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x81424d4
        public void Add(T item)
        {
            string id = item.Id;
            _items.Add(id, item);
            if (!_removed.Remove(id))
            {
                _added.Add(id);
            }

            _changed.Add(id);
            Attach(item);
            MarkChanges();
            CallAdded(item);
        }

        // PORTED_RVA: 0x81427c4
        public bool Remove(string key)
        {
            if (!_items.TryGetValue(key, out T item))
            {
                return false;
            }

            _changed.Remove(key);
            _items.Remove(key);
            Detach(item);
            if (!_added.Remove(key))
            {
                _removed.Add(key);
            }

            MarkChanges();
            CallRemoved(item);
            return true;
        }

        // PORTED_RVA: 0x8142ac8
        public IEnumerator<T> GetEnumerator()
        {
            return _items.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8142be4
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8142bf4
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (string key in _changed)
            {
                _items[key].CompleteChanges();
            }

            _removed.Clear();
            _changed.Clear();
            _added.Clear();
        }

        // PORTED_RVA: 0x81430fc
        public override IValue To(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>(_items.Count);
            foreach (T item in _items.Values)
            {
                IValue value = item.To(settings);
                if (value.IsNull)
                {
                    throw new NotSupportedException();
                }

                values.Add(item.Id, value);
            }

            return values.Count == 0 ? _nullValue : new DictionaryValue(values);
        }

        // PORTED_RVA: 0x8143808
        public override IValue Diff(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>(_changed.Count + _removed.Count);
            foreach (string key in _changed)
            {
                IValue value = _items[key].Diff(settings);
                if (value.IsNull)
                {
                    throw new NotSupportedException();
                }

                values.Add(key, value);
            }

            foreach (string key in _removed)
            {
                values.Add(key, _nullValue);
            }

            return new DictionaryValue(values);
        }

        // PORTED_RVA: 0x8144114
        public override void From(IValue value)
        {
            IDictionary<string, T> oldItems = _items;
            _items = new Dictionary<string, T>();
            foreach (KeyValuePair<string, IValue> pair in value.TryAsDictionary())
            {
                if (oldItems.TryGetValue(pair.Key, out T item))
                {
                    item.From(pair.Value);
                    _items.Add(pair.Key, item);
                    oldItems.Remove(pair.Key);
                }
                else if (CheckFilter(pair.Key))
                {
                    item = Build(pair.Key, pair.Value);
                    CallAdded(item);
                }
            }

            foreach (T item in oldItems.Values)
            {
                Detach(item);
                CallRemoved(item);
            }
        }

        // PORTED_RVA: 0x8144a64
        private bool CheckFilter(string key)
        {
            return _itemsFilter.Count == 0 || _itemsFilter.Contains(key);
        }

        // PORTED_RVA: 0x8144ae0
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.AsDictionary())
            {
                if (pair.Value.IsNull)
                {
                    T item = _items[pair.Key];
                    _items.Remove(pair.Key);
                    Detach(item);
                    CallRemoved(item);
                }
                else if (_items.TryGetValue(pair.Key, out T item))
                {
                    item.Update(pair.Value);
                }
                else
                {
                    item = Build(pair.Key, pair.Value);
                    CallAdded(item);
                }
            }
        }

        // PORTED_RVA: 0x8145168
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            stream.WriteInt(_items.Count);
            foreach (T item in _items.Values)
            {
                stream.WriteString(item.Id);
                item.ToBinary(settings, stream);
            }
        }

        // PORTED_RVA: 0x8145714
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            IDictionary<string, T> oldItems = _items;
            _items = new Dictionary<string, T>();
            stream.TryReadInt(out int count);
            for (int i = 0; i < count; i++)
            {
                if (stream.TryReadString(out string key))
                {
                    if (oldItems.TryGetValue(key, out T item))
                    {
                        item.FromBinary(settings, stream);
                        _items.Add(key, item);
                        oldItems.Remove(key);
                    }
                    else
                    {
                        item = _build(key);
                        item.FromBinary(settings, stream);
                        _items.Add(key, item);
                        Attach(item);
                        CallAdded(item);
                    }
                }
            }

            foreach (T item in oldItems.Values)
            {
                Detach(item);
                CallRemoved(item);
            }
        }

        // PORTED_RVA: 0x8145f7c
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            stream.TryReadInt(out int removedCount);
            for (int i = 0; i < removedCount; i++)
            {
                if (stream.TryReadString(out string key))
                {
                    T item = _items[key];
                    Detach(item);
                    _items.Remove(key);
                    CallRemoved(item);
                }
            }

            stream.TryReadInt(out int updatedCount);
            for (int i = 0; i < updatedCount; i++)
            {
                if (stream.TryReadString(out string key))
                {
                    if (_items.TryGetValue(key, out T item))
                    {
                        item.UpdateBinary(settings, stream);
                    }
                    else
                    {
                        item = _build(key);
                        item.UpdateBinary(settings, stream);
                        _items.Add(key, item);
                        Attach(item);
                        CallAdded(item);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8146588
        protected virtual T Build(string key, IValue value)
        {
            T item = _build(key);
            _items.Add(key, item);
            item.From(value);
            Attach(item);
            return item;
        }

        // PORTED_RVA: 0x8146714
        protected void Attach(T item)
        {
            item.Changed += OnChanged;
        }

        // PORTED_RVA: 0x81467fc
        protected void Detach(T item)
        {
            item.Changed -= OnChanged;
        }

        // PORTED_RVA: 0x81468e8
        private void OnChanged(IProperty property)
        {
            _changed.Add(property.Id);
            MarkChanges();
        }

        // PORTED_RVA: 0x8146a18
        protected void CallAdded(T item)
        {
            Added?.Invoke(this, item);
        }

        // PORTED_RVA: 0x8146a40
        private void CallRemoved(T item)
        {
            Removed?.Invoke(this, item);
        }
    }
}
