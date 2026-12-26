// PORTED_CLASS: Assets.Core.Models.Property.PrimitiveProperty`1
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Property
{
    public abstract class PrimitiveProperty<T> : Property, IPrimitiveProperty<T>, IProperty, IModel, ISerializableObject
    {
        protected T _value;

        public virtual T Value
        {
            // PORTED_RVA: 0x7738ab8
            get
            {
                OnGetValue();
                return _value;
            }
            // PORTED_RVA: 0x7738adc
            set
            {
                _value = value;
                OnSetValue();
                CallChanged();
            }
        }

        // PORTED_RVA: 0x7738a90
        public PrimitiveProperty(T value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x7738b0c
        protected virtual void OnGetValue()
        {
        }

        // PORTED_RVA: 0x7738b10
        protected virtual void OnSetValue()
        {
        }
    }
}
