// PORTED_CLASS: Framework.Legacy.Core.Property.DictionaryProperty
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.PropertyMask;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class DictionaryProperty : CompositeProperty
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly Dictionary<string, IProperty> _properties = new Dictionary<string, IProperty>();
        private readonly IPropertyMask _mask = new PropertyMask.PropertyMask();

        // PORTED_RVA: 0x88e8374
        public DictionaryProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88e8484
        public override IValue To(IReplicationSettings settings)
        {
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>();
            foreach (KeyValuePair<string, IProperty> pair in _properties)
            {
                IValue value = pair.Value.To(settings);
                if (!value.IsNull)
                {
                    dict.Add(pair.Key, value);
                }
            }

            return dict.Count == 0 ? _nullValue : new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x88e886c
        public override IValue Diff(IReplicationSettings settings)
        {
            IDictionary<string, IValue> dict = new Dictionary<string, IValue>();
            foreach (IProperty property in _mask)
            {
                dict.Add(property.Id, property.Diff(settings));
            }

            return new DictionaryValue(dict);
        }

        // PORTED_RVA: 0x88e8d08
        public override void From(IValue value)
        {
            foreach (string key in _properties.Keys)
            {
                _properties[key].From(value.TryGetNode(key));
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e8fc4
        public override void Update(IValue value)
        {
            foreach (KeyValuePair<string, IValue> pair in value.AsDictionary())
            {
                if (_properties.TryGetValue(pair.Key, out IProperty property))
                {
                    property.Update(pair.Value);
                }
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e93d4
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            foreach (IProperty property in _properties.Values)
            {
                property.ToBinary(settings, stream);
            }
        }

        // PORTED_RVA: 0x88e95ac
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            foreach (IProperty property in _properties.Values)
            {
                property.FromBinary(settings, stream);
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e979c
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _mask.Read(stream);
            foreach (IProperty property in _mask)
            {
                property.UpdateBinary(settings, stream);
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e9b64
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (IProperty property in _mask)
            {
                property.CompleteChanges();
            }

            _mask.Clear();
        }

        // PORTED_RVA: 0x66175a0
        public override T AddProperty<T>(T property)
        {
            property.Changed += OnChanged;
            _mask.AddProperty(property, _properties.Count);
            _properties.Add(property.Id, property);
            return property;
        }

        // PORTED_RVA: 0x88e9ef8
        private void OnChanged(IProperty property)
        {
            _mask.Set(property);
            MarkChanges();
        }
    }
}
