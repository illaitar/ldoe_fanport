// PORTED_CLASS: Extensions.FloatValueCustom
using System;

namespace Extensions
{
    public class FloatValueCustom : ICustomValue, IConvertible, ISimpleCustomValue
    {
        public float _value;

        // PORTED_RVA: 0x60afe8c
        public FloatValueCustom(float value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x60b46b0
        public object GetInsideData() => _value;

        // PORTED_RVA: 0x60b46d8
        public int GetHash() => _value.GetHashCode();

        // PORTED_RVA: 0x60b46e4
        public TypeCode GetTypeCode() => throw new NotImplementedException();

        // PORTED_RVA: 0x60b471c
        public bool ToBoolean(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4754
        public byte ToByte(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b478c
        public char ToChar(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b47c4
        public DateTime ToDateTime(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b47fc
        public decimal ToDecimal(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4834
        public double ToDouble(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b4840
        public short ToInt16(IFormatProvider provider) => (short)_value;

        // PORTED_RVA: 0x60b485c
        public int ToInt32(IFormatProvider provider) => (int)_value;

        // PORTED_RVA: 0x60b487c
        public long ToInt64(IFormatProvider provider) => (long)_value;

        // PORTED_RVA: 0x60b489c
        public sbyte ToSByte(IFormatProvider provider) => (sbyte)_value;

        // PORTED_RVA: 0x60b48b8
        public float ToSingle(IFormatProvider provider) => _value;

        // PORTED_RVA: 0x60b48c0
        public string ToString(IFormatProvider provider) => _value.ToString(provider);

        // PORTED_RVA: 0x60b48cc
        public object ToType(Type conversionType, IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4904
        public ushort ToUInt16(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b493c
        public uint ToUInt32(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b4974
        public ulong ToUInt64(IFormatProvider provider) => throw new NotImplementedException();

        // PORTED_RVA: 0x60b49ac
        public override string ToString() => _value.ToString();
    }
}
