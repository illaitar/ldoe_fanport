// PORTED_CLASS: Models.Model.HybridStorageModel.HybridStorageModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;

namespace Models.Model.HybridStorageModel
{
    public class HybridStorageModel : Framework.Legacy.Ecs.Model.Model<OpenDictionaryProperty>, IHybridStorageModel, IProperty, IIdentified
    {
        public event UpdatedHandler Updated
        {
            // PORTED_RVA: 0x8baed38
            add => _data.Updated += value;
            // PORTED_RVA: 0x8baed50
            remove => _data.Updated -= value;
        }

        public event PropertyChangedHandler PropertyAdded
        {
            // PORTED_RVA: 0x8baed68
            add => _data.PropertyAdded += value;
            // PORTED_RVA: 0x8baee18
            remove => _data.PropertyAdded -= value;
        }

        public event PropertyChangedHandler PropertyRemoved
        {
            // PORTED_RVA: 0x8baeec8
            add => _data.PropertyRemoved += value;
            // PORTED_RVA: 0x8baef78
            remove => _data.PropertyRemoved -= value;
        }

        // PORTED_RVA: 0x8baf028
        public HybridStorageModel(string id, IEntity entity, Func<string, IValue, IProperty> buildPropertyFactory = null, IStrategy strategy = null)
            : base(entity, new OpenDictionaryProperty(id, buildPropertyFactory, strategy))
        {
        }

        // PORTED_RVA: 0x66ded28
        public (bool, T) GetProperty<T>(string propertyName) where T : IProperty
        {
            if (_data.TryGetProperty(propertyName, out IProperty property) && property is T typedProperty)
            {
                return (true, typedProperty);
            }
            return (false, default);
        }

        // PORTED_RVA: 0x66df6d4
        public bool TryGetProperty<T>(string propertyName, out T property) where T : IProperty
        {
            if (_data.TryGetProperty(propertyName, out IProperty rawProperty) && rawProperty is T typedProperty)
            {
                property = typedProperty;
                return true;
            }
            property = default;
            return false;
        }

        // PORTED_RVA: 0x66de53c
        public (bool, T) AddProperty<T>(T property) where T : IProperty
        {
            if (_data.TryGetProperty(property.Id, out IProperty existing))
            {
                return existing is T typedExisting ? (false, typedExisting) : (false, default);
            }
            _data.AddProperty(property);
            return (true, property);
        }

        // PORTED_RVA: 0x8baf2c0
        public bool ContainsProperty(string propertyId)
        {
            return _data.ContainsKey(propertyId);
        }

        // PORTED_RVA: 0x66dec28
        public IEnumerable<T> GetProperties<T>()
        {
            foreach (IProperty property in _data)
            {
                if (property is T typedProperty)
                {
                    yield return typedProperty;
                }
            }
        }

        // PORTED_RVA: 0x66deaec
        public IEnumerable<T> GetConditionedProperties<T>(Func<T, bool> condition)
        {
            foreach (IProperty property in _data)
            {
                if (property is T typedProperty && condition(typedProperty))
                {
                    yield return typedProperty;
                }
            }
        }

        // PORTED_RVA: 0x8baf32c
        public List<IProperty> Clear()
        {
            List<IProperty> properties = _data.ToList();
            for (int i = 0; i < properties.Count; i++)
            {
                _data.RemoveProperty<IProperty>(properties[i].Id);
            }
            return properties;
        }

        // PORTED_RVA: 0x66df06c
        public void RemoveProperties<T>()
        {
            foreach (IProperty property in _data.Where(p => p is T).ToList())
            {
                _data.RemoveProperty<IProperty>(property.Id);
            }
        }

        // PORTED_RVA: 0x8baf490
        public int Count()
        {
            return _data.Count;
        }
    }
}
