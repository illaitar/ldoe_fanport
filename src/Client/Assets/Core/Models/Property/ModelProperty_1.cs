// PORTED_CLASS: Assets.Core.Models.Property.ModelProperty`1
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Client.Models.Common;

namespace Assets.Core.Models.Property
{
    public class ModelProperty<T> : Property where T : IModel
    {
        private T _value;

        public T Value
        {
            // PORTED_RVA: 0x747141c
            get => _value;
            // PORTED_RVA: 0x7471424
            set
            {
                SetModel(value);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x74712e0
        public ModelProperty(T value)
        {
            SetModel(value);
        }

        // PORTED_RVA: 0x747131c
        private void SetModel(T value)
        {
            Detach(_value);
            Attach(value);
            _value = value;
            _isSerializable = _value.IsSerializable;
        }

        // PORTED_RVA: 0x62b43fc
        private void Attach<T>(T value)
        {
            if (value is IChangable changable)
            {
                changable.Changed += CallChanged;
            }
        }

        // PORTED_RVA: 0x62b4508
        private void Detach<T>(T value)
        {
            if (value is IChangable changable)
            {
                changable.Changed -= CallChanged;
            }
        }

        // PORTED_RVA: 0x7471454
        public override void Serialize(ISerializeWriter writer)
        {
            _value.Serialize(writer);
        }
    }
}
