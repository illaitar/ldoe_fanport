// PORTED_CLASS: Assets.Core.Models.Property.ActualProperty`1
using System;
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class ActualProperty<T> : PrimitiveProperty<T>
    {
        // PORTED_RVA: 0x86b5234
        // PORTED_RVA: 0x86b52e4
        public event Func<T> UpdateProperty;

        public override T Value
        {
            // PORTED_RVA: 0x86b53b8
            get => UpdatePropertyValue();
            // PORTED_RVA: 0x86b53fc
            set
            {
                _value = value;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x86b5394
        public ActualProperty(T value) : base(value)
        {
            _isSerializable = false;
        }

        // PORTED_RVA: 0x86b540c
        public T UpdatePropertyValue()
        {
            if (UpdateProperty != null)
            {
                _value = UpdateProperty();
            }
            return _value;
        }

        // PORTED_RVA: 0x86b5450
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
