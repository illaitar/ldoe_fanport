// PORTED_CLASS: Framework.Legacy.Core.Value.NumberValue`1
using System;
using System.Globalization;

namespace Framework.Legacy.Core.Value
{
    public abstract class NumberValue<T> : SingleValue<T> where T : IFormattable
    {
        // PORTED_RVA: 0x75e1640
        protected NumberValue(T value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x75e1650
        public override string AsString()
        {
            return _value.ToString(null, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x75e16cc
        public override byte[] AsByteArray()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x75e1700
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = null;
            return false;
        }
    }
}
