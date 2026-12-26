// PORTED_CLASS: Assets.Core.Models.Property.UpdateParamProperty`2
using System;
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class UpdateParamProperty<T, TParam> : PrimitiveProperty<T>
    {
        // PORTED_RVA: 0x7cef77c
        // PORTED_RVA: 0x7cef82c
        private event Func<TParam, T> UpdateProperty;

        // PORTED_RVA: 0x7cef8dc
        public UpdateParamProperty(T value) : base(value)
        {
        }

        // PORTED_RVA: 0x7cef8ec
        public T GetValue(TParam param)
        {
            if (UpdateProperty != null)
            {
                _value = UpdateProperty(param);
            }
            return _value;
        }

        // PORTED_RVA: 0x7cef928
        public void AddUpdater(Func<TParam, T> updater)
        {
            if (UpdateProperty == null)
            {
                UpdateProperty += updater;
            }
        }

        // PORTED_RVA: 0x7cef944
        public void RemoveUpdater(Func<TParam, T> updater)
        {
            UpdateProperty -= updater;
        }

        // PORTED_RVA: 0x7cef954
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
