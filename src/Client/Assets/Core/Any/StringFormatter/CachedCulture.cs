// PORTED_CLASS: Assets.Core.Any.StringFormatter.CachedCulture
using System.Globalization;

namespace Assets.Core.Any.StringFormatter
{
    internal sealed class CachedCulture
    {
        public readonly CultureInfo Culture;
        public readonly NumberFormatData CurrencyData;
        public readonly NumberFormatData FixedData;
        public readonly NumberFormatData NumberData;
        public readonly NumberFormatData ScientificData;
        public readonly NumberFormatData PercentData;
        public readonly string CurrencyNegativePattern;
        public readonly string CurrencyPositivePattern;
        public readonly string CurrencySymbol;
        public readonly string NumberNegativePattern;
        public readonly string NumberPositivePattern;
        public readonly string PercentNegativePattern;
        public readonly string PercentPositivePattern;
        public readonly string PercentSymbol;
        public readonly string NegativeSign;
        public readonly string PositiveSign;
        public readonly string NaN;
        public readonly string PositiveInfinity;
        public readonly string NegativeInfinity;
        public readonly int DecimalBufferSize;
        private static readonly string[] PositiveCurrencyFormats;
        private static readonly string[] NegativeCurrencyFormats;
        private static readonly string[] PositivePercentFormats;
        private static readonly string[] NegativePercentFormats;
        private static readonly string[] NegativeNumberFormats;
        private static readonly string PositiveNumberFormat;

        // PORTED_RVA: 0x5338fc8
        static CachedCulture()
        {
            PositiveCurrencyFormats = new string[]
            {
                "$#",
                "#$",
                "$ #",
                "# $"
            };
            NegativeCurrencyFormats = new string[]
            {
                "($#)",
                "-$#",
                "$-#",
                "$#-",
                "(#$)",
                "-#$",
                "#-$",
                "#$-",
                "-# $",
                "-$ #",
                "# $-",
                "$ #-",
                "$ -#",
                "#- $",
                "($ #)",
                "(# $)"
            };
            PositivePercentFormats = new string[]
            {
                "# %",
                "#%",
                "%#",
                "% #"
            };
            NegativePercentFormats = new string[]
            {
                "-# %",
                "-#%",
                "-%#",
                "%-#",
                "%#-",
                "#-%",
                "#%-",
                "-% #",
                "# %-",
                "% #-",
                "% -#",
                "#- %"
            };
            NegativeNumberFormats = new string[]
            {
                "(#)",
                "-#",
                "- #",
                "#-",
                "# -"
            };
            PositiveNumberFormat = "#";
        }

        // PORTED_RVA: 0x5338ab0
        public CachedCulture(CultureInfo culture)
        {
            Culture = culture;
            NumberFormatInfo numberFormat = culture.NumberFormat;
            CurrencyData = new NumberFormatData(numberFormat.CurrencyDecimalDigits, numberFormat.NegativeSign, numberFormat.CurrencyDecimalSeparator, numberFormat.CurrencyGroupSeparator, numberFormat.CurrencyGroupSizes, numberFormat.CurrencySymbol.Length);
            FixedData = new NumberFormatData(numberFormat.NumberDecimalDigits, numberFormat.NegativeSign, numberFormat.NumberDecimalSeparator, null, null, 0);
            NumberData = new NumberFormatData(numberFormat.NumberDecimalDigits, numberFormat.NegativeSign, numberFormat.NumberDecimalSeparator, numberFormat.NumberGroupSeparator, numberFormat.NumberGroupSizes, 0);
            ScientificData = new NumberFormatData(6, numberFormat.NegativeSign, numberFormat.NumberDecimalSeparator, null, null, numberFormat.NegativeSign.Length + numberFormat.PositiveSign.Length * 2);
            PercentData = new NumberFormatData(numberFormat.PercentDecimalDigits, numberFormat.NegativeSign, numberFormat.PercentDecimalSeparator, numberFormat.PercentGroupSeparator, numberFormat.PercentGroupSizes, numberFormat.PercentSymbol.Length);
            CurrencyNegativePattern = NegativeCurrencyFormats[numberFormat.CurrencyNegativePattern];
            CurrencyPositivePattern = PositiveCurrencyFormats[numberFormat.CurrencyPositivePattern];
            CurrencySymbol = numberFormat.CurrencySymbol;
            NumberNegativePattern = NegativeNumberFormats[numberFormat.NumberNegativePattern];
            NumberPositivePattern = PositiveNumberFormat;
            PercentNegativePattern = NegativePercentFormats[numberFormat.PercentNegativePattern];
            PercentPositivePattern = PositivePercentFormats[numberFormat.PercentPositivePattern];
            PercentSymbol = numberFormat.PercentSymbol;
            NegativeSign = numberFormat.NegativeSign;
            PositiveSign = numberFormat.PositiveSign;
            NaN = numberFormat.NaNSymbol;
            PositiveInfinity = numberFormat.PositiveInfinitySymbol;
            NegativeInfinity = numberFormat.NegativeInfinitySymbol;
            DecimalBufferSize = NumberFormatData.MinBufferSize + numberFormat.NumberDecimalSeparator.Length + (PositiveSign.Length + NegativeSign.Length) * 2;
        }
    }
}
