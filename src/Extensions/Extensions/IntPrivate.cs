// PORTED_CLASS: Extensions.IntPrivate
using System;

namespace Extensions
{
    public class IntPrivate : IConvertible
    {
        // PORTED_RVA: 0x609acd8
        public static readonly Random SystemRandom = new Random();
        private readonly int _rnd;
        private int _amountValue;
        private int _amountValue0;

        // PORTED_RVA: 0x609a24c
        public int GetValue()
        {
            int val = (_amountValue0 ^ _rnd) - _rnd;
            if ((_rnd ^ _amountValue) != val)
            {
                LoadSpecialInfo.LoadInfo();
            }
            return val;
        }

        // PORTED_RVA: 0x609a27c
        public void SetValue(int value)
        {
            _amountValue = _rnd ^ value;
            _amountValue0 = (_rnd + value) ^ _rnd;
        }

        // PORTED_RVA: 0x609a294
        public static void Set()
        {
        }

        // PORTED_RVA: 0x609a298
        public IntPrivate(int value)
        {
            _rnd = SystemRandom.Next(0x10ac77f, int.MaxValue);
            SetValue(value);
        }

        // PORTED_RVA: 0x609a340
        public void Inc()
        {
            SetValue(GetValue() + 1);
        }

        // PORTED_RVA: 0x609a390
        public TypeCode GetTypeCode() => GetValue().GetTypeCode();

        // PORTED_RVA: 0x609a40c
        bool IConvertible.ToBoolean(IFormatProvider provider) => ((IConvertible)GetValue()).ToBoolean(provider);

        // PORTED_RVA: 0x609a49c
        char IConvertible.ToChar(IFormatProvider provider) => ((IConvertible)GetValue()).ToChar(provider);

        // PORTED_RVA: 0x609a528
        sbyte IConvertible.ToSByte(IFormatProvider provider) => ((IConvertible)GetValue()).ToSByte(provider);

        // PORTED_RVA: 0x609a5b4
        byte IConvertible.ToByte(IFormatProvider provider) => ((IConvertible)GetValue()).ToByte(provider);

        // PORTED_RVA: 0x609a640
        short IConvertible.ToInt16(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt16(provider);

        // PORTED_RVA: 0x609a6cc
        public object ToType(Type conversionType, IFormatProvider provider) => ((IConvertible)GetValue()).ToType(conversionType, provider);

        // PORTED_RVA: 0x609a760
        ushort IConvertible.ToUInt16(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt16(provider);

        // PORTED_RVA: 0x609a7ec
        int IConvertible.ToInt32(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt32(provider);

        // PORTED_RVA: 0x609a878
        uint IConvertible.ToUInt32(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt32(provider);

        // PORTED_RVA: 0x609a904
        long IConvertible.ToInt64(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt64(provider);

        // PORTED_RVA: 0x609a990
        ulong IConvertible.ToUInt64(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt64(provider);

        // PORTED_RVA: 0x609aa1c
        float IConvertible.ToSingle(IFormatProvider provider) => ((IConvertible)GetValue()).ToSingle(provider);

        // PORTED_RVA: 0x609aaa8
        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        // PORTED_RVA: 0x609ab34
        double IConvertible.ToDouble(IFormatProvider provider) => ((IConvertible)GetValue()).ToDouble(provider);

        // PORTED_RVA: 0x609abc0
        decimal IConvertible.ToDecimal(IFormatProvider provider) => ((IConvertible)GetValue()).ToDecimal(provider);

        // PORTED_RVA: 0x609ac4c
        DateTime IConvertible.ToDateTime(IFormatProvider provider) => ((IConvertible)GetValue()).ToDateTime(provider);
    }
}
