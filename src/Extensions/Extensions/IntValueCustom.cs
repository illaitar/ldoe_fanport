// PORTED_CLASS: Extensions.IntValueCustom
using System;

namespace Extensions
{
    public class IntValueCustom : ICustomValue, IConvertible, ISimpleCustomValue
    {
        public int _value;

        // PORTED_RVA: 0x60b0200
        public IntValueCustom(int value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b49b8
        public IntValueCustom(object value)
        {
            _value = Convert.ToInt32(value);
        }

        // PORTED_RVA: 0x60b4a30
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b4a58
        public int GetHash() => _value.GetHashCode();

        // PORTED_RVA: 0x60b4a64
        public TypeCode GetTypeCode() => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4a9c
        public bool ToBoolean(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4ad4
        public byte ToByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4b0c
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4b44
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4b7c
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4bb4
        public double ToDouble(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4bc0
        public short ToInt16(IFormatProvider provider) => (short)_value;

        // PORTED_RVA: 0x60b4bc8
        public int ToInt32(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4bd0
        public long ToInt64(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4bd8
        public sbyte ToSByte(IFormatProvider provider) => (sbyte)_value;

        // PORTED_RVA: 0x60b4be0
        public float ToSingle(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4bec
        public string ToString(IFormatProvider provider) => _value.ToString(provider);

        // PORTED_RVA: 0x60b4bf8
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4c30
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4c68
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4ca0
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4cd8
        public override string ToString() => _value.ToString();
    }
}
