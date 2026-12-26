// PORTED_CLASS: Extensions.StringValueCustom
using System;

namespace Extensions
{
    public class StringValueCustom : ICustomValue, IConvertible
    {
        public readonly string _value;

        // PORTED_RVA: 0x60b08d0
        public StringValueCustom(string value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b4f68
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b4f70
        public TypeCode GetTypeCode() => _value.GetTypeCode();

        // PORTED_RVA: 0x60b4f88
        public bool ToBoolean(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4fc0
        public byte ToByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4ff8
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b5030
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b5068
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b50a0
        public double ToDouble(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b50d8
        public short ToInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b5110
        public int ToInt32(IFormatProvider provider) => Convert.ToInt32(_value);

        // PORTED_RVA: 0x60b516c
        public long ToInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b51a4
        public sbyte ToSByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b51dc
        public float ToSingle(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b5214
        public string ToString(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b521c
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b5254
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b528c
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b52c4
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b52fc
        public override string ToString() => _value;

        // PORTED_RVA: 0x60b5304
        public int GetHash() => _value.GetHashCode();
    }
}
