// PORTED_CLASS: Extensions.DoublePrivate
using System;

namespace Extensions
{
    public class DoublePrivate : IConvertible
    {
        private static byte[] _bytes;
        private readonly long _rnd;
        private long _amountValue;
        private long _amountValue0;

        // PORTED_RVA: 0x6099490
        public static void Set()
        {
            _bytes = new byte[8];
        }

        // PORTED_RVA: 0x6099504
        public void SetValue(double value)
        {
            long bits = DoubleToInt64Bits(value);
            _amountValue = _rnd ^ bits;
            _amountValue0 = (_rnd + bits) ^ _rnd;
        }

        // PORTED_RVA: 0x60995bc
        public double GetValue()
        {
            long bits = (_amountValue0 ^ _rnd) - _rnd;
            if ((_rnd ^ _amountValue) != bits)
            {
                LoadSpecialInfo.LoadInfo();
            }
            return Int64BitsToDouble(bits);
        }

        // PORTED_RVA: 0x60995ec
        public static double Int64BitsToDouble(long value) => BitConverter.Int64BitsToDouble(value);

        // PORTED_RVA: 0x6099520
        public static long DoubleToInt64Bits(double value) => BitConverter.DoubleToInt64Bits(value);

        // PORTED_RVA: 0x60995f4
        public DoublePrivate(double value)
        {
            _rnd = IntPrivate.SystemRandom.Next(0x10ac77f, int.MaxValue);
            SetValue(value);
        }

        // PORTED_RVA: 0x60996a4
        public TypeCode GetTypeCode() => GetValue().GetTypeCode();

        // PORTED_RVA: 0x6099720
        bool IConvertible.ToBoolean(IFormatProvider provider) => ((IConvertible)GetValue()).ToBoolean(provider);

        // PORTED_RVA: 0x60997b0
        char IConvertible.ToChar(IFormatProvider provider) => ((IConvertible)GetValue()).ToChar(provider);

        // PORTED_RVA: 0x609983c
        sbyte IConvertible.ToSByte(IFormatProvider provider) => ((IConvertible)GetValue()).ToSByte(provider);

        // PORTED_RVA: 0x60998c8
        byte IConvertible.ToByte(IFormatProvider provider) => ((IConvertible)GetValue()).ToByte(provider);

        // PORTED_RVA: 0x6099954
        short IConvertible.ToInt16(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt16(provider);

        // PORTED_RVA: 0x60999e0
        public object ToType(Type conversionType, IFormatProvider provider) => ((IConvertible)GetValue()).ToType(conversionType, provider);

        // PORTED_RVA: 0x6099a74
        ushort IConvertible.ToUInt16(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt16(provider);

        // PORTED_RVA: 0x6099b00
        int IConvertible.ToInt32(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt32(provider);

        // PORTED_RVA: 0x6099b8c
        uint IConvertible.ToUInt32(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt32(provider);

        // PORTED_RVA: 0x6099c18
        long IConvertible.ToInt64(IFormatProvider provider) => ((IConvertible)GetValue()).ToInt64(provider);

        // PORTED_RVA: 0x6099ca4
        ulong IConvertible.ToUInt64(IFormatProvider provider) => ((IConvertible)GetValue()).ToUInt64(provider);

        // PORTED_RVA: 0x6099d30
        float IConvertible.ToSingle(IFormatProvider provider) => ((IConvertible)GetValue()).ToSingle(provider);

        // PORTED_RVA: 0x6099dbc
        public string ToString(IFormatProvider provider) => GetValue().ToString(provider);

        // PORTED_RVA: 0x6099e48
        double IConvertible.ToDouble(IFormatProvider provider) => ((IConvertible)GetValue()).ToDouble(provider);

        // PORTED_RVA: 0x6099ed4
        decimal IConvertible.ToDecimal(IFormatProvider provider) => ((IConvertible)GetValue()).ToDecimal(provider);

        // PORTED_RVA: 0x6099f60
        DateTime IConvertible.ToDateTime(IFormatProvider provider) => ((IConvertible)GetValue()).ToDateTime(provider);
    }
}
