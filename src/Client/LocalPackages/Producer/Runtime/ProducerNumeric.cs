// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerNumeric
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Globalization;

namespace LocalPackages.Producer.Runtime
{
    public static class ProducerNumeric
    {
        // PORTED_RVA: 0x5f07224
        public static bool IsNumeric(Type type)
        {
            return type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double);
        }

        // PORTED_RVA: 0x5f07320
        public static bool TryReadDouble(object value, out double result)
        {
            if (value == null)
            {
                result = 0d;
                return false;
            }

            if (value is int i)
            {
                result = i;
                return true;
            }

            if (value is long l)
            {
                result = l;
                return true;
            }

            if (value is float f)
            {
                result = f;
                return true;
            }

            if (value is double d)
            {
                result = d;
                return true;
            }

            if (value is bool b)
            {
                result = b ? 1d : 0d;
                return true;
            }

            if (value is string s)
                return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);

            result = 0d;
            return false;
        }

        // PORTED_RVA: 0x5f07490
        public static bool TryReadLong(object value, out long result)
        {
            if (value == null)
            {
                result = 0L;
                return false;
            }

            if (value is int i)
            {
                result = i;
                return true;
            }

            if (value is long l)
            {
                result = l;
                return true;
            }

            if (value is float f)
            {
                result = (long)f;
                return true;
            }

            if (value is double d)
            {
                result = (long)d;
                return true;
            }

            if (value is bool b)
            {
                result = b ? 1L : 0L;
                return true;
            }

            if (value is string s)
                return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);

            result = 0L;
            return false;
        }

        // PORTED_RVA: 0x5f07604
        public static bool IsIntegral(object value)
        {
            return value is int || value is long;
        }
    }
}
