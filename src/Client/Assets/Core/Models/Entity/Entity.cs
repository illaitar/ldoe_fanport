// PORTED_CLASS: Assets.Core.Models.Entity.Entity
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Entity
{
    public abstract class Entity : global::Assets.Core.Models.Identified.Identified, IEntity, IModel, ISerializableObject, IIdentified
    {
        protected readonly EntityContext _context;
        protected readonly IDictionary<string, IModel> _properties;
        private bool _isSerializable = true;

        // PORTED_RVA: 0x5ddcb88
        public bool IsSerializable => _isSerializable;

        // PORTED_RVA: 0x5ddcb90
        public EntityContext Context => _context;

        // PORTED_RVA: 0x5ddcb98
        protected Entity(string id, EntityContext context) : base(id)
        {
            _context = context;
            _properties = new Dictionary<string, IModel>();
        }

        // PORTED_RVA: 0x5ddcc4c
        protected Entity()
        {
        }

        // PORTED_RVA: 0x661f2d0
        public T Get<T>(string key) where T : IModel
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x661f790
        public T TryGet<T>(string key) where T : IModel
        {
            if (_properties.TryGetValue(key, out IModel model))
            {
                return (T)model;
            }
            return default;
        }

        // PORTED_RVA: 0x5ddcc5c
        public bool Has(string key)
        {
            return _properties.ContainsKey(key);
        }

        // PORTED_RVA: 0x661f078
        protected T AddProperty<T>(string key, T property) where T : IModel
        {
            _properties.Add(key, property);
            return property;
        }

        // PORTED_RVA: 0x661f538
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            _properties[key] = property;
            return property;
        }

        // PORTED_RVA: 0x5ddcd08
        public void SetSerializable(bool isSerializable)
        {
            _isSerializable = isSerializable;
        }

        public abstract void Serialize(ISerializeWriter writer);
    }
}
