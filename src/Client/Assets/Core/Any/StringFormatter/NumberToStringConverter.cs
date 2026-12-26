// PORTED_CLASS: Assets.Core.Any.StringFormatter.NumberToStringConverter

namespace Assets.Core.Any.StringFormatter
{
    public class NumberToStringConverter
    {
        // PORTED_RVA: 0x53399e0
        public static void FormatSingle(CustomStringBuilder formatter, float value)
        {
            Numeric.FormatSingle(formatter, value, StringView.Empty);
        }

        // PORTED_RVA: 0x5339cb8
        public static void FormatDouble(CustomStringBuilder formatter, double value)
        {
            Numeric.FormatDouble(formatter, value, StringView.Empty);
        }

        // PORTED_RVA: 0x5339f90
        public static void FormatInt32(CustomStringBuilder formatter, int value)
        {
            Numeric.FormatInt32(formatter, value, StringView.Empty);
        }

        // PORTED_RVA: 0x533a244
        public static void FormatInt64(CustomStringBuilder formatter, long value)
        {
            Numeric.FormatInt64(formatter, value, StringView.Empty);
        }

        // PORTED_RVA: 0x533a4f8
        public NumberToStringConverter()
        {
        }
    }
}
