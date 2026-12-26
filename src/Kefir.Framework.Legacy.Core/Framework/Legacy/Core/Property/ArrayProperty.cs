// PORTED_CLASS: Framework.Legacy.Core.Property.ArrayProperty
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.PropertyMask;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class ArrayProperty : CompositeProperty
    {
        private readonly IValue _nullValue = new NullValue();
        private readonly List<IProperty> _properties = new List<IProperty>();
        private readonly IPropertyMask _mask = new PropertyMask.PropertyMask();

        // PORTED_RVA: 0x88e5cb0
        public ArrayProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88e5df0
        public override IValue To(IReplicationSettings settings)
        {
            if (_properties.Count == 0)
            {
                return _nullValue;
            }

            IList<IValue> list = new List<IValue>(_properties.Count);
            foreach (IProperty property in _properties)
            {
                list.Add(property.To(settings));
            }

            return new ListValue(list);
        }

        // PORTED_RVA: 0x88e60dc
        public override IValue Diff(IReplicationSettings settings)
        {
            IList<IValue> list = new List<IValue>(_properties.Count);
            foreach (IProperty property in _properties)
            {
                list.Add(property.Diff(settings));
            }

            return new ListValue(list);
        }

        // PORTED_RVA: 0x88e63bc
        public override void From(IValue value)
        {
            int index = 0;
            foreach (IProperty property in _properties)
            {
                property.From(value.TryGetNode(index));
                index++;
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e6644
        public override void Update(IValue value)
        {
            int index = 0;
            foreach (IProperty property in _properties)
            {
                property.Update(value[index]);
                index++;
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e68b0
        public override void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            foreach (IProperty property in _properties)
            {
                property.ToBinary(settings, stream);
            }
        }

        // PORTED_RVA: 0x88e6a68
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            foreach (IProperty property in _properties)
            {
                property.FromBinary(settings, stream);
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e6c38
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _mask.Read(stream);
            foreach (IProperty property in _mask)
            {
                property.UpdateBinary(settings, stream);
            }

            CallUpdated();
        }

        // PORTED_RVA: 0x88e7000
        public override void CompleteChanges()
        {
            base.CompleteChanges();
            foreach (IProperty property in _mask)
            {
                property.CompleteChanges();
            }

            _mask.Clear();
        }

        // PORTED_RVA: 0x64f3e3c
        public override T AddProperty<T>(T property)
        {
            property.Changed += OnChanged;
            _mask.AddProperty(property, _properties.Count);
            _properties.Add(property);
            return property;
        }

        // PORTED_RVA: 0x88e739c
        private void OnChanged(IProperty property)
        {
            _mask.Set(property);
            MarkChanges();
        }
    }
}
