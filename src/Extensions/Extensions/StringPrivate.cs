// PORTED_CLASS: Extensions.StringPrivate
using System;
using System.Collections.Concurrent;

namespace Extensions
{
    public class StringPrivate : IConvertible
    {
        // PORTED_RVA: 0x60b607c
        private static readonly ConcurrentDictionary<string, string> _cachedStrings = new ConcurrentDictionary<string, string>(Environment.ProcessorCount, 22000);
        private string _value = string.Empty;

        // PORTED_RVA: 0x60b5320
        public static void Set()
        {
            Get("amount", true);
        }

        // PORTED_RVA: 0x60b5388
        public static string Get(string value, bool cacheStrings)
        {
            if (!cacheStrings)
            {
                return value;
            }
            return _cachedStrings.GetOrAdd(value, value);
        }

        // PORTED_RVA: 0x60b5424
        public void SetValue(string value)
        {
            _value = Get(value ?? string.Empty, true);
        }

        // PORTED_RVA: 0x60b54b0
        public string GetValue() => _value;

        // PORTED_RVA: 0x60b54b8
        public string SynGetValue() => _value;

        // PORTED_RVA: 0x60b54c0
        public StringPrivate(string value)
        {
            SetValue(value);
        }

        // PORTED_RVA: 0x60b550c
        public TypeCode GetTypeCode() => ((IConvertible)_value).GetTypeCode();

        // PORTED_RVA: 0x60b55ac
        bool IConvertible.ToBoolean(IFormatProvider provider) => ((IConvertible)_value).ToBoolean(provider);

        // PORTED_RVA: 0x60b5658
        char IConvertible.ToChar(IFormatProvider provider) => ((IConvertible)_value).ToChar(provider);

        // PORTED_RVA: 0x60b5704
        sbyte IConvertible.ToSByte(IFormatProvider provider) => ((IConvertible)_value).ToSByte(provider);

        // PORTED_RVA: 0x60b57b0
        byte IConvertible.ToByte(IFormatProvider provider) => ((IConvertible)_value).ToByte(provider);

        // PORTED_RVA: 0x60b585c
        short IConvertible.ToInt16(IFormatProvider provider) => ((IConvertible)_value).ToInt16(provider);

        // PORTED_RVA: 0x60b5908
        public object ToType(Type conversionType, IFormatProvider provider) => ((IConvertible)_value).ToType(conversionType, provider);

        // PORTED_RVA: 0x60b59c4
        ushort IConvertible.ToUInt16(IFormatProvider provider) => ((IConvertible)_value).ToUInt16(provider);

        // PORTED_RVA: 0x60b5a70
        int IConvertible.ToInt32(IFormatProvider provider) => ((IConvertible)_value).ToInt32(provider);

        // PORTED_RVA: 0x60b5b1c
        uint IConvertible.ToUInt32(IFormatProvider provider) => ((IConvertible)_value).ToUInt32(provider);

        // PORTED_RVA: 0x60b5bc8
        long IConvertible.ToInt64(IFormatProvider provider) => ((IConvertible)_value).ToInt64(provider);

        // PORTED_RVA: 0x60b5c74
        ulong IConvertible.ToUInt64(IFormatProvider provider) => ((IConvertible)_value).ToUInt64(provider);

        // PORTED_RVA: 0x60b5d20
        float IConvertible.ToSingle(IFormatProvider provider) => ((IConvertible)_value).ToSingle(provider);

        // PORTED_RVA: 0x60b5dcc
        public string ToString(IFormatProvider provider) => ((IConvertible)_value).ToString(provider);

        // PORTED_RVA: 0x60b5e78
        double IConvertible.ToDouble(IFormatProvider provider) => ((IConvertible)_value).ToDouble(provider);

        // PORTED_RVA: 0x60b5f24
        decimal IConvertible.ToDecimal(IFormatProvider provider) => ((IConvertible)_value).ToDecimal(provider);

        // PORTED_RVA: 0x60b5fd0
        DateTime IConvertible.ToDateTime(IFormatProvider provider) => ((IConvertible)_value).ToDateTime(provider);
    }
}
