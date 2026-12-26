// PORTED_CLASS: LocalPackages.Producer.Runtime.BlackboardConversion
using System;
using System.Globalization;

namespace LocalPackages.Producer.Runtime
{
    public static class BlackboardConversion
    {
        // PORTED_RVA: 0x5c2654c
        public static bool TryConvert(object value, Type targetType, out object converted)
        {
            converted = null;
            if (value == null)
            {
                if (!targetType.IsValueType)
                    return true;
                return Nullable.GetUnderlyingType(targetType) != null;
            }

            if (targetType.IsInstanceOfType(value))
            {
                converted = value;
                return true;
            }

            if (targetType == typeof(float) && value is int intValue)
            {
                converted = (float)intValue;
                return true;
            }

            if (targetType == typeof(string) && value is IConvertible convertible)
            {
                converted = convertible.ToString(CultureInfo.InvariantCulture);
                return true;
            }

            if (value is string text)
            {
                if (targetType == typeof(int) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedInt))
                {
                    converted = parsedInt;
                    return true;
                }

                if (targetType == typeof(float) && float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out float parsedFloat))
                {
                    converted = parsedFloat;
                    return true;
                }

                if (targetType == typeof(long) && long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsedLong))
                {
                    converted = parsedLong;
                    return true;
                }

                if (targetType == typeof(double) && double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double parsedDouble))
                {
                    converted = parsedDouble;
                    return true;
                }

                if (targetType == typeof(bool) && bool.TryParse(text, out bool parsedBool))
                {
                    converted = parsedBool;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x65b6eb8
        public static bool TryConvert<T>(object value, out T converted)
        {
            bool ok = TryConvert(value, typeof(T), out object raw);
            converted = ok && raw != null ? (T)raw : default;
            return ok;
        }

        // PORTED_RVA: 0x65b6bb4
        public static T Convert<T>(string key, object value, T fallback = default)
        {
            return TryConvert(value, out T converted) ? converted : fallback;
        }
    }
}
