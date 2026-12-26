// PORTED_CLASS: Assets.Core.Models.Property.UpdateProperty`1
using System;
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class UpdateProperty<T> : PrimitiveProperty<T>
    {
        // PORTED_RVA: 0x7cefdf8
        // PORTED_RVA: 0x7cefea8
        private event Func<T> _updateProperty;

        public override T Value
        {
            // PORTED_RVA: 0x7ceff7c
            get
            {
                if (_updateProperty != null)
                {
                    _value = _updateProperty();
                }
                return _value;
            }
            // PORTED_RVA: 0x7ceffb8
            set
            {
                _value = value;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x7ceff58
        public UpdateProperty(T value) : base(value)
        {
            _isSerializable = false;
        }

        // PORTED_RVA: 0x7ceffd8
        public void AddUpdater(Func<T> updater)
        {
            if (_updateProperty == null)
            {
                _updateProperty += updater;
            }
        }

        // PORTED_RVA: 0x7cefff4
        public void RemoveUpdater(Func<T> updater)
        {
            _updateProperty -= updater;
        }

        // PORTED_RVA: 0x7cf0004
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
