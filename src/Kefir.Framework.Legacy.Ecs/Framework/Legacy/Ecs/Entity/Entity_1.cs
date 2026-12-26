// PORTED_CLASS: Framework.Legacy.Ecs.Entity.Entity`1
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.PropertyMask;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Entity
{
    public abstract class Entity<TDescription> : Property, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
        where TDescription : IEntityDescription
    {
        protected readonly TDescription _description;
        private readonly IValue _nullValue = new NullValue();
        private readonly IDictionary<string, IModel> _properties = new Dictionary<string, IModel>();
        private readonly ICollection<string> _changed = new List<string>();
        private readonly IPropertyMask _mask = new PropertyMask();

        // PORTED_RVA: 0x868290c
        public TDescription Description => _description;

        // PORTED_RVA: 0x8682914
        IEntityDescription IDescribed<IEntityDescription>.Description => _description;

        // PORTED_RVA: 0x868291c
        public IEntityContext Context { get; }

        // PORTED_RVA: 0x867fc40
        protected Entity(string id, TDescription description, IEntityContext context)
            : base(id)
        {
            _description = description;
            Context = context;
        }

        // PORTED_RVA: 0x867fdcc
        public override IValue To(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>();
            foreach (IModel property in _properties.Values)
            {
                string id = property.Id;
                if (_description.Replication.Contains(id, settings))
                {
                    IValue value = property.To(settings);
                    if (!value.IsNull)
                    {
                        values.Add(id, value);
                    }
                }
            }

            return values.Count == 0 ? _nullValue : new DictionaryValue(values);
        }

        // PORTED_RVA: 0x86804f4
        public override IValue Diff(IReplicationSettings settings)
        {
            IDictionary<string, IValue> values = new Dictionary<string, IValue>();
            foreach (string key in _changed)
            {
                if (_description.Replication.Contains(key, settings))
                {
                    IValue value = _properties[key].Diff(settings);
                    if (!value.IsNull)
                    {
                        values.Add(key, value);
                    }
                }
            }

            return values.Count == 0 ? _nullValue : new DictionaryValue(values);
        }

        // PORTED_RVA: 0x8680bb8
        public override void From(IValue value)
        {
            foreach (IModel property in _properties.Values)
            {
                IValue node = value.TryGetNode(property.Id);
                property.From(node);
            }
        }

        // PORTED_RVA: 0x8681058
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.AsDictionary())
            {
                if (_properties.TryGetValue(pair.Key, out IModel property))
                {
                    property.Update(pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x86814b0
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            foreach (IModel property in _properties.Values)
            {
                if (_description.Replication.Contains(property.Id, settings))
                {
                    property.ToBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x86819e8
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            foreach (IModel property in _properties.Values)
            {
                if (_description.Replication.Contains(property.Id, settings))
                {
                    property.FromBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x8681f20
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _mask.Read(stream);
            foreach (IProperty property in _mask)
            {
                if (_description.Replication.Contains(property.Id, settings))
                {
                    property.UpdateBinary(settings, stream);
                }
            }
        }

        // PORTED_RVA: 0x868245c
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (string key in _changed)
            {
                _properties[key].CompleteChanges();
            }

            _changed.Clear();
            _mask.Clear();
        }

        // PORTED_RVA: 0x62b0118
        public TProperty Get<TProperty>(string key) where TProperty : IModel
        {
            return (TProperty)_properties[key];
        }

        // PORTED_RVA: 0x62b0214
        public bool TryGet<TProperty>(string key, out TProperty property) where TProperty : IModel
        {
            if (_properties.TryGetValue(key, out IModel value) && value is TProperty)
            {
                property = (TProperty)value;
                return true;
            }

            property = default;
            return false;
        }

        // PORTED_RVA: 0x62afe44
        protected TProperty AddProperty<TProperty>(TProperty property) where TProperty : IModel
        {
            property.Changed += OnChanged;
            _mask.AddProperty(property, _properties.Count);
            _properties.Add(property.Id, property);
            return property;
        }

        // PORTED_RVA: 0x8682924
        private void OnChanged(IProperty property)
        {
            _changed.Add(property.Id);
            _mask.Set(property);
            MarkChanges();
        }
    }
}
