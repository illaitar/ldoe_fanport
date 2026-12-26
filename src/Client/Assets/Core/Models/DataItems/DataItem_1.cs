// PORTED_CLASS: Assets.Core.Models.DataItems.DataItem`1
using System;

namespace Assets.Core.Models.DataItems
{
    public class DataItem<T>
    {
        private T _value;

        // PORTED_RVA: 0x82b7c84
        // PORTED_RVA: 0x82b7d34
        public event Action<T, T> OnChange;

        // PORTED_RVA: 0x82b7de4
        public DataItem(T value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x82b7e0c
        public T GetValue()
        {
            return _value;
        }

        // PORTED_RVA: 0x82b7e14
        public void SetValue(T value)
        {
            T oldValue = _value;
            _value = value;
            CallChange(oldValue, value);
        }

        // PORTED_RVA: 0x82b7e3c
        private void CallChange(T oldValue, T newValue)
        {
            OnChange?.Invoke(oldValue, newValue);
        }
    }
}
