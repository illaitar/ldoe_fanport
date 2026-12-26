// PORTED_CLASS: Extensions.DoubleValueCustom
using System;

namespace Extensions
{
    public class DoubleValueCustom : ICustomValue, IConvertible, ISimpleCustomValue
    {
        public readonly double _value;

        // PORTED_RVA: 0x60afb18
        public DoubleValueCustom(double value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b4394
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b43bc
        public int GetHash() => _value.GetHashCode();

        // PORTED_RVA: 0x60b43dc
        public TypeCode GetTypeCode() => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4414
        public bool ToBoolean(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b444c
        public byte ToByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4484
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b44bc
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b44f4
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b452c
        public double ToDouble(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4534
        public short ToInt16(IFormatProvider provider) => (short)_value;

        // PORTED_RVA: 0x60b4550
        public int ToInt32(IFormatProvider provider) => (int)_value;

        // PORTED_RVA: 0x60b4570
        public long ToInt64(IFormatProvider provider) => (long)_value;

        // PORTED_RVA: 0x60b4590
        public sbyte ToSByte(IFormatProvider provider) => (sbyte)_value;

        // PORTED_RVA: 0x60b45ac
        public float ToSingle(IFormatProvider provider) => (float)_value;

        // PORTED_RVA: 0x60b45b8
        public string ToString(IFormatProvider provider) => _value.ToString(provider);

        // PORTED_RVA: 0x60b45c4
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b45fc
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4634
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b466c
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b46a4
        public override string ToString() => _value.ToString();
    }
}
