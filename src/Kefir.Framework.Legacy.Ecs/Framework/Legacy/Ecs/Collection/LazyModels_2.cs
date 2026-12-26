// PORTED_CLASS: Framework.Legacy.Ecs.Collection.LazyModels`2
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.PropertyMask;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Strategy;

namespace Framework.Legacy.Ecs.Collection
{
    public class LazyModels<TDescription, TModel> : Property, IModels<TModel>, Core.Collection.IReadOnlyCollection<TModel>, IEnumerable<TModel>, IEnumerable, IDictionaryCollection<TModel>, IListCollection<TModel>, IIndexedCollection, IModel, IProperty, IIdentified
        where TDescription : IIdentified
        where TModel : class, IDescribedModel<TDescription>
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly IDictionary<string, TModel> _items = new Dictionary<string, TModel>();
        private readonly IDictionary<string, IValue> _raw = new Dictionary<string, IValue>();
        private readonly ICollection<string> _changed = new List<string>();
        private readonly IEntity _entity;
        private readonly Core.Collection.IReadOnlyCollection<TDescription> _reference;
        private readonly IPropertyMask _mask;
        private readonly IStrategy _strategy;

        public TModel this[string key]
        {
            // PORTED_RVA: 0x6f1f288
            get
            {
                if (!_items.TryGetValue(key, out TModel value))
                {
                    value = Build(key, _reference[key]);
                }

                return value;
            }
        }

        public TModel this[int index]
        {
            // PORTED_RVA: 0x6f1facc
            get => this[_reference[index].Id];
        }

        // PORTED_RVA: 0x6f1fc1c
        public int Count => _reference.Count;

        // PORTED_RVA: 0x6f1fd44
        public IEnumerable<string> Keys => _reference.Keys;

        // PORTED_RVA: 0x6f1c4a4
        public LazyModels(string id, IEntity entity, Core.Collection.IReadOnlyCollection<TDescription> reference, IStrategy strategy)
            : base(id)
        {
            _entity = entity;
            _reference = reference;
            _strategy = strategy;
            _mask = new PropertyMask(reference.Count);
        }

        // PORTED_RVA: 0x62b2b44
        public TResult Get<TResult>(string key) where TResult : TModel
        {
            return (TResult)this[key];
        }

        // PORTED_RVA: 0x6f1c718
        public override IValue To(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>();
            foreach (string key in Keys)
            {
                if (_strategy.Contains(key, settings))
                {
                    if (_items.TryGetValue(key, out TModel item))
                    {
                        IValue value = item.To(settings);
                        if (!value.IsNull)
                        {
                            values.Add(key, value);
                        }
                    }
                    else if (_raw.TryGetValue(key, out IValue rawValue))
                    {
                        values.Add(key, rawValue);
                    }
                }
            }

            return values.Count == 0 ? _nullValue : new DictionaryValue(values);
        }

        // PORTED_RVA: 0x6f1ce9c
        public override IValue Diff(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>();
            foreach (string key in _changed)
            {
                if (_strategy.Contains(key, settings))
                {
                    IValue value = _items[key].Diff(settings);
                    if (!value.IsNull)
                    {
                        values.Add(key, value);
                    }
                }
            }

            return values.Count == 0 ? _nullValue : new DictionaryValue(values);
        }

        // PORTED_RVA: 0x6f1d4f0
        public override void From(IValue value)
        {
            foreach (string key in Keys)
            {
                IValue node = value.TryGetNode(key);
                if (_items.TryGetValue(key, out TModel item))
                {
                    item.From(node);
                }
                else if (node.IsNull)
                {
                    _raw.Remove(key);
                }
                else
                {
                    _raw[key] = node;
                }
            }
        }

        // PORTED_RVA: 0x6f1dadc
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.TryAsDictionary())
            {
                if (_items.TryGetValue(pair.Key, out TModel item))
                {
                    item.Update(pair.Value);
                }
                else
                {
                    this[pair.Key].Update(pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x6f1dfd8
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            foreach (string key in Keys)
            {
                if (_strategy.Contains(key, settings))
                {
                    this[key].ToBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x6f1e3dc
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            foreach (string key in Keys)
            {
                if (_strategy.Contains(key, settings))
                {
                    this[key].FromBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x6f1e7e0
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _mask.Read(stream);
            foreach (int index in _mask.GetIndexes())
            {
                string id = _reference[index].Id;
                if (_strategy.Contains(id, settings))
                {
                    this[id].UpdateBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x6f1edc8
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (string key in _changed)
            {
                _items[key].CompleteChanges();
            }

            _changed.Clear();
            _mask.Clear();
        }

        // PORTED_RVA: 0x6f1f3f8
        public bool TryGetValue(string key, out TModel value)
        {
            if (_items.TryGetValue(key, out value))
            {
                return true;
            }

            if (!_reference.TryGetValue(key, out TDescription description))
            {
                return false;
            }

            value = Build(key, description);
            return true;
        }

        // PORTED_RVA: 0x6f1f58c
        private TModel Build(string key, TDescription description)
        {
            TModel model = Factory(key, description);
            model.Changed += OnChanged;
            _items.Add(key, model);
            _mask.AddProperty(model, GetIndex(key));
            if (_raw.TryGetValue(key, out IValue rawValue))
            {
                model.From(rawValue);
                _raw.Remove(key);
            }

            return model;
        }

        // PORTED_RVA: 0x6f1f918
        private void OnChanged(IProperty property)
        {
            _changed.Add(property.Id);
            _mask.Set(property);
            MarkChanges();
        }

        // PORTED_RVA: 0x6f1fca8
        public bool Contains(string key)
        {
            return _reference.Contains(key);
        }

        // PORTED_RVA: 0x6f1fdd4
        public bool TryGetValue(int index, out TModel value)
        {
            if (index < 0 || index >= Count)
            {
                value = null;
                return false;
            }

            value = this[index];
            return true;
        }

        // PORTED_RVA: 0x6f1fe54
        private TModel Factory(string key, IIdentified description)
        {
            return _entity.Context.Factories.Get<TModel, Tuple<string, IEntity, IIdentified>>()
                .Build(new Tuple<string, IEntity, IIdentified>(key, _entity, description));
        }

        // PORTED_RVA: 0x6f200e4
        public int GetIndex(string key)
        {
            return _reference.GetIndex(key);
        }

        // PORTED_RVA: 0x6f2018c
        // PORTED_RVA: 0x80cf078
        // PORTED_RVA: 0x80cf0a0
        // PORTED_RVA: 0x80cf0bc
        // PORTED_RVA: 0x80cf3a0
        // PORTED_RVA: 0x80cf450
        // PORTED_RVA: 0x80cf458
        // PORTED_RVA: 0x80cf48c
        public IEnumerator<TModel> GetEnumerator()
        {
            foreach (string key in Keys)
            {
                yield return this[key];
            }
        }

        // PORTED_RVA: 0x6f20208
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
