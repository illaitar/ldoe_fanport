// PORTED_CLASS: Assets.Core.Manager.GameEvents.FilterValue
namespace Assets.Core.Manager.GameEvents
{
    public readonly struct FilterValue : global::System.IEquatable<global::Assets.Core.Manager.GameEvents.FilterValue>
    {
        private readonly string _stringValue;
        private readonly long _numberValue;
        private readonly byte _kind;

        // PORTED_RVA: 0x58a6d18
        public FilterValue(string value)
        {
            _stringValue = value;
            _numberValue = 0L;
            _kind = 1;
        }

        // PORTED_RVA: 0x58a6d3c
        public FilterValue(int value)
        {
            _stringValue = null;
            _numberValue = value;
            _kind = 2;
        }

        // PORTED_RVA: 0x5894fdc
        public static implicit operator global::Assets.Core.Manager.GameEvents.FilterValue(string s)
        {
            return new global::Assets.Core.Manager.GameEvents.FilterValue(s);
        }

        // PORTED_RVA: 0x58a6d74
        public static implicit operator global::Assets.Core.Manager.GameEvents.FilterValue(int i)
        {
            return new global::Assets.Core.Manager.GameEvents.FilterValue(i);
        }

        // PORTED_RVA: 0x66c82d8
        public static global::Assets.Core.Manager.GameEvents.FilterValue FromEnum<TEnum>(TEnum e) where TEnum : struct, global::System.Enum
        {
            return new global::Assets.Core.Manager.GameEvents.FilterValue(global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.EnumToInt(e));
        }

        // PORTED_RVA: 0x58a6db4
        public bool Equals(global::Assets.Core.Manager.GameEvents.FilterValue other)
        {
            if (_kind != other._kind)
            {
                return false;
            }

            if (_kind == 2)
            {
                return _numberValue == other._numberValue;
            }

            if (_kind == 1)
            {
                return string.Equals(_stringValue, other._stringValue, global::System.StringComparison.Ordinal);
            }

            return true;
        }

        // PORTED_RVA: 0x58a6e08
        public override bool Equals(object obj)
        {
            return obj is global::Assets.Core.Manager.GameEvents.FilterValue other && Equals(other);
        }

        // PORTED_RVA: 0x58a6e98
        public override int GetHashCode()
        {
            if (_kind == 2)
            {
                return _numberValue.GetHashCode();
            }

            if (_kind == 1)
            {
                return _stringValue != null ? _stringValue.GetHashCode() : 0;
            }

            return 0;
        }
    }
}
