// PORTED_CLASS: Extensions.LongValueCustom
using System;

namespace Extensions
{
    public class LongValueCustom : ICustomValue, IConvertible, ISimpleCustomValue
    {
        public readonly long _value;

        // PORTED_RVA: 0x60b056c
        public LongValueCustom(long value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b4ce4
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b4d0c
        public int GetHash() => _value.GetHashCode();

        // PORTED_RVA: 0x60b4d18
        public TypeCode GetTypeCode() => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4d50
        public bool ToBoolean(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4d88
        public byte ToByte(IFormatProvider provider) => (byte)_value;

        // PORTED_RVA: 0x60b4d90
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4dc8
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4e00
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4e38
        public double ToDouble(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4e44
        public short ToInt16(IFormatProvider provider) => (short)_value;

        // PORTED_RVA: 0x60b4e4c
        public int ToInt32(IFormatProvider provider) => (int)_value;

        // PORTED_RVA: 0x60b4e54
        public long ToInt64(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4e5c
        public sbyte ToSByte(IFormatProvider provider) => (sbyte)_value;

        // PORTED_RVA: 0x60b4e64
        public float ToSingle(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4e70
        public string ToString(IFormatProvider provider) => _value.ToString(provider);

        // PORTED_RVA: 0x60b4e7c
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4eb4
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4eec
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4f24
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4f5c
        public override string ToString() => _value.ToString();
    }
}
