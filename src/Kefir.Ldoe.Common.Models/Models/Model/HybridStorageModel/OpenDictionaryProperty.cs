// PORTED_CLASS: Models.Model.HybridStorageModel.OpenDictionaryProperty
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Strategy;

namespace Models.Model.HybridStorageModel
{
    public class OpenDictionaryProperty : CompositeProperty, IEnumerable<IProperty>, IEnumerable
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly Dictionary<string, IProperty> _properties = new Dictionary<string, IProperty>();
        private readonly HashSet<string> _builtKeys = new HashSet<string>();
        private readonly ICustomPropertyMask _mask = new CustomPropertyMask();
        private readonly Func<string, IValue, IProperty> _buildPropertyFactory;
        private readonly IStrategy _strategy;
        private Action _onFromAction;

        // PORTED_RVA: 0x8baed7c
        // PORTED_RVA: 0x8baee2c
        public event PropertyChangedHandler PropertyAdded;

        // PORTED_RVA: 0x8baeedc
        // PORTED_RVA: 0x8baef8c
        public event PropertyChangedHandler PropertyRemoved;

        // PORTED_RVA: 0x8baf4a4
        public int Count => _properties.Count;

        // PORTED_RVA: 0x8baf610
        public Dictionary<string, IProperty>.KeyCollection Keys => _properties.Keys;

        // PORTED_RVA: 0x8baf0d0
        public OpenDictionaryProperty(string id, Func<string, IValue, IProperty> buildPropertyFactory, IStrategy strategy = null)
            : base(id)
        {
            _buildPropertyFactory = buildPropertyFactory;
            _strategy = strategy ?? AllKeysStrategy.Instance;
        }

        // PORTED_RVA: 0x8baf660
        public void SetOnFromAction(Action action)
        {
            _onFromAction = action;
        }

        // PORTED_RVA: 0x8baf668
        public override IValue To(IReplicationSettings settings)
        {
            Dictionary<string, IValue> result = new Dictionary<string, IValue>();
            foreach ((string key, IProperty property) in _properties)
            {
                if (_strategy.Contains(key, settings))
                {
                    IValue value = property.To(settings);
                    if (!value.IsNull)
                    {
                        result.Add(key, value);
                    }
                }
            }
            return result.Count == 0 ? _nullValue : new DictionaryValue(result);
        }

        // PORTED_RVA: 0x8bafa6c
        public override IValue Diff(IReplicationSettings settings)
        {
            Dictionary<string, IValue> result = new Dictionary<string, IValue>();
            foreach (IProperty property in _mask)
            {
                if (_strategy.Contains(property.Id, settings))
                {
                    result[property.Id] = property.Diff(settings);
                }
            }
            return new DictionaryValue(result);
        }

        // PORTED_RVA: 0x8baffa8
        public override void From(IValue value)
        {
            _onFromAction?.Invoke();
            if (value is ResetValue)
            {
                Reset();
                CallUpdated();
                return;
            }
            foreach (KeyValuePair<string, IValue> kvp in value.TryAsDictionary())
            {
                if (kvp.Value is NullValue)
                {
                    RemoveProperty<IProperty>(kvp.Key);
                    continue;
                }
                if (_properties.TryGetValue(kvp.Key, out IProperty property))
                {
                    property.From(kvp.Value);
                }
                else
                {
                    IProperty built = _buildPropertyFactory?.Invoke(kvp.Key, kvp.Value);
                    if (built != null)
                    {
                        built.From(kvp.Value);
                        AddBuiltProperty(built);
                    }
                }
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x8bb0540
        private void Reset()
        {
            foreach (string key in _builtKeys.ToArray())
            {
                RemoveProperty(key);
            }
            foreach (IProperty property in _properties.Values)
            {
                property.From(ResetValue.Instance);
            }
        }

        // PORTED_RVA: 0x8bb0944
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> kvp in value.AsDictionary())
            {
                if (kvp.Value is NullValue)
                {
                    RemoveProperty<IProperty>(kvp.Key);
                    continue;
                }
                if (_properties.TryGetValue(kvp.Key, out IProperty property))
                {
                    property.Update(kvp.Value);
                }
                else
                {
                    IProperty built = _buildPropertyFactory?.Invoke(kvp.Key, kvp.Value);
                    if (built != null)
                    {
                        built.Update(kvp.Value);
                        AddBuiltProperty(built);
                    }
                }
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x8bb0e78
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            foreach (IProperty property in _properties.Values)
            {
                property.ToBinary(settings, stream);
            }
        }

        // PORTED_RVA: 0x8bb1050
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            foreach (IProperty property in _properties.Values)
            {
                property.FromBinary(settings, stream);
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x8bb1234
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _mask.Read(stream);
            foreach (IProperty property in _mask)
            {
                property.UpdateBinary(settings, stream);
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x8bb15f0
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (IProperty property in _mask)
            {
                property.CompleteChanges();
            }
            _mask.Clear();
        }

        // PORTED_RVA: 0x6757884
        public override T AddProperty<T>(T property)
        {
            property.Changed += OnChanged;
            _mask.AddProperty(property, _mask.Size);
            _properties.Add(property.Id, property);
            OnChanged(property);
            CallPropertyAdded(property);
            return property;
        }

        // PORTED_RVA: 0x6757fac
        public (bool, T) RemoveProperty<T>(string propertyId)
        {
            if (_properties.TryGetValue(propertyId, out IProperty property))
            {
                InnerRemoveProperty(propertyId, property);
                return (true, (T)property);
            }
            return (false, default);
        }

        // PORTED_RVA: 0x8bb08bc
        public bool RemoveProperty(string propertyId)
        {
            if (_properties.TryGetValue(propertyId, out IProperty property))
            {
                InnerRemoveProperty(propertyId, property);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8bb07a8
        private void AddBuiltProperty(IProperty property)
        {
            _builtKeys.Add(property.Id);
            AddProperty(property);
        }

        // PORTED_RVA: 0x8bb198c
        private void InnerRemoveProperty(string propertyId, IProperty property)
        {
            _properties.Remove(propertyId);
            _builtKeys.Remove(propertyId);
            _mask.RemoveProperty(propertyId);
            property.Changed -= OnChanged;
            CallPropertyRemoved(property);
            MarkChanges();
        }

        // PORTED_RVA: 0x8bb1b9c
        private void OnChanged(IProperty property)
        {
            _mask.Set(property);
            MarkChanges();
        }

        // PORTED_RVA: 0x8baf2d4
        public bool ContainsKey(string propertyName)
        {
            return _properties.ContainsKey(propertyName);
        }

        // PORTED_RVA: 0x8bb1c54
        public bool TryGetProperty(string propertyName, out IProperty property)
        {
            return _properties.TryGetValue(propertyName, out property);
        }

        // PORTED_RVA: 0x8bb1cbc
        public IEnumerator<IProperty> GetEnumerator()
        {
            return _properties.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8bb1d6c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8bb1d70
        private void CallPropertyAdded(IProperty property)
        {
            PropertyAdded?.Invoke(property);
        }

        // PORTED_RVA: 0x8bb1b80
        private void CallPropertyRemoved(IProperty property)
        {
            PropertyRemoved?.Invoke(property);
        }
    }
}
