// PORTED_CLASS: Extensions.BoolValueCustom
using System;

namespace Extensions
{
    public class BoolValueCustom : ICustomValue, IConvertible
    {
        public bool _value;

        // PORTED_RVA: 0x60af77c
        public BoolValueCustom(bool value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b3f7c
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b3fa4
        public int GetHash() => _value.GetHashCode();

        // PORTED_RVA: 0x60b3fd8
        public TypeCode GetTypeCode() => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4010
        public bool ToBoolean(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4018
        public byte ToByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4050
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4088
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b40c0
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b40f8
        public double ToDouble(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4130
        public short ToInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4168
        public int ToInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b41a0
        public long ToInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b41d8
        public sbyte ToSByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4210
        public float ToSingle(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4248
        public string ToString(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4280
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b42b8
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b42f0
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4328
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4360
        public override string ToString() => _value.ToString();
    }
}
