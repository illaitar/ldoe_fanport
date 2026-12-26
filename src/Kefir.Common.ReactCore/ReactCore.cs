// PORTED_CLASS: Common.ReactCore.PropertyChangedHandler`1
// PORTED_CLASS: Common.ReactCore.Property`1
// PORTED_CLASS: Common.ReactCore.Trigger
// PORTED_CLASS: Common.ReactCore.Trigger`1
using System;
using System.Collections.Generic;

namespace Common.ReactCore
{
    public interface IController
    {
        void Activate();
        void Deactivate();
    }

    // PORTED_RVA: 0x776d6fc
    // PORTED_RVA: 0x776d704
    public delegate void PropertyChangedHandler<in T>(T oldValue, T newValue);

    public interface IProperty<out T>
    {
        event PropertyChangedHandler<T> Changed;
        T Value { get; }
    }

    public interface ITrigger
    {
        event Action OnCall;
    }

    public interface ITrigger<out T>
    {
        event Action<T> OnCall;
    }

    public class Property<T> : IProperty<T>
    {
        // PORTED_RVA: 0x776d714
        // PORTED_RVA: 0x776d7c4
        public event PropertyChangedHandler<T> Changed;

        private T _value;

        // PORTED_RVA: 0x776d874
        public Property(T value = default)
        {
            _value = value;
        }

        public T Value
        {
            // PORTED_RVA: 0x776d89c
            get => _value;
            // PORTED_RVA: 0x776d8a4
            set
            {
                T oldValue = _value;
                _value = value;
                if (!EqualityComparer<T>.Default.Equals(oldValue, value))
                {
                    Changed?.Invoke(oldValue, value);
                }
            }
        }

        // PORTED_RVA: 0x776d928
        public override string ToString()
        {
            return _value != null ? _value.ToString() : string.Empty;
        }
    }

    public class Trigger : ITrigger
    {
        // PORTED_RVA: 0x88a9cdc
        // PORTED_RVA: 0x88a9d78
        public event Action OnCall;

        // PORTED_RVA: 0x88a9e30
        public Trigger()
        {
        }

        // PORTED_RVA: 0x88a9e14
        public void Call()
        {
            OnCall?.Invoke();
        }
    }

    public class Trigger<T> : ITrigger<T>
    {
        // PORTED_RVA: 0x7c7c444
        // PORTED_RVA: 0x7c7c4f4
        public event Action<T> OnCall;

        // PORTED_RVA: 0x7c7c5c0
        public Trigger()
        {
        }

        // PORTED_RVA: 0x7c7c5a4
        public void Call(T value)
        {
            OnCall?.Invoke(value);
        }
    }
}
