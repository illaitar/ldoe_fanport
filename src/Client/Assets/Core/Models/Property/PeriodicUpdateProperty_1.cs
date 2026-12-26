// PORTED_CLASS: Assets.Core.Models.Property.PeriodicUpdateProperty`1
using System;
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class PeriodicUpdateProperty<T> : PrimitiveProperty<T>
    {
        private readonly ITimer _updateTimer;
        private Func<T> _updatePropertyHandler;

        public override T Value
        {
            // PORTED_RVA: 0x76f7d64
            get
            {
                if (CheckForUpdate())
                {
                    UpdatePropertyValue();
                }
                return _value;
            }
            // PORTED_RVA: 0x76f7d88
            set
            {
                _value = value;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x76f7d24
        public PeriodicUpdateProperty(T value, ITimer timer) : base(value)
        {
            _updateTimer = timer;
            _isSerializable = false;
        }

        // PORTED_RVA: 0x76f7d98
        private bool CheckForUpdate()
        {
            return _updateTimer.IsCompleted;
        }

        // PORTED_RVA: 0x76f7e38
        private void UpdatePropertyValue()
        {
            _updateTimer.Restart();
            if (_updatePropertyHandler != null)
            {
                _value = _updatePropertyHandler();
            }
        }

        // PORTED_RVA: 0x76f7f00
        public void SetHandler(Func<T> updater)
        {
            _updatePropertyHandler = updater;
        }

        // PORTED_RVA: 0x76f7f08
        public void ClearHandler()
        {
            _updatePropertyHandler = null;
        }

        // PORTED_RVA: 0x76f7f14
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
