// PORTED_CLASS: Assets.Core.Any.StringFormatter.Numeric
using System;
using System.Globalization;

namespace Assets.Core.Any.StringFormatter
{
    internal unsafe static class Numeric
    {
        private unsafe struct Number
        {
            public int Precision;
            public int Scale;
            public int Sign;
            public char* Digits;

            // PORTED_RVA: 0x533dc40
            public override string ToString()
            {
                return new string(Digits);
            }
        }

        private static readonly CachedCulture Culture;
        private const int MaxNumberDigits = 50;
        private const int MaxFloatingDigits = 352;
        private const int Int32Precision = 10;
        private const int UInt32Precision = 10;
        private const int Int64Precision = 19;
        private const int UInt64Precision = 20;
        private const int FloatPrecision = 7;
        private const int DoublePrecision = 15;
        private const int DecimalPrecision = 29;
        private const int ScaleNaN = int.MinValue;
        private const int ScaleInf = 2147483647;
        private const int OneBillion = 1000000000;

        // PORTED_RVA: 0x533db90
        static Numeric()
        {
            Culture = new CachedCulture(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x533a500
        public static void FormatSByte(CustomStringBuilder formatter, sbyte value, StringView specifier)
        {
            if (value < 0 && !specifier.IsEmpty && (specifier.Data[0] == 'X' || specifier.Data[0] == 'x'))
            {
                FormatUInt32(formatter, (uint)(value & 0xFF), specifier);
                return;
            }

            FormatInt32(formatter, value, specifier);
        }

        // PORTED_RVA: 0x533a7ec
        public static void FormatInt16(CustomStringBuilder formatter, short value, StringView specifier)
        {
            if (value < 0 && !specifier.IsEmpty && (specifier.Data[0] == 'X' || specifier.Data[0] == 'x'))
            {
                FormatUInt32(formatter, (uint)(value & 0xFFFF), specifier);
                return;
            }

            FormatInt32(formatter, value, specifier);
        }

        // PORTED_RVA: 0x533a030
        public static void FormatInt32(CustomStringBuilder formatter, int value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            switch (format & 0xFFDF)
            {
                case 'G':
                    if (digits > 0)
                    {
                        break;
                    }
                    goto case 'D';
                case 'D':
                    Int32ToDecStr(formatter, value, digits, Culture.NegativeSign);
                    return;
                case 'X':
                    Int32ToHexStr(formatter, (uint)value, format - 33, digits);
                    return;
            }

            char* buffer = stackalloc char[MaxNumberDigits + 1];
            Number number = default;
            number.Digits = buffer;
            Int32ToNumber(value, ref number);
            NumberToString(formatter, ref number, format, digits, false);
        }

        // PORTED_RVA: 0x533a600
        public static void FormatUInt32(CustomStringBuilder formatter, uint value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            switch (format & 0xFFDF)
            {
                case 'G':
                    if (digits > 0)
                    {
                        break;
                    }
                    goto case 'D';
                case 'D':
                    UInt32ToDecStr(formatter, value, digits);
                    return;
                case 'X':
                    Int32ToHexStr(formatter, value, format - 33, digits);
                    return;
            }

            char* buffer = stackalloc char[MaxNumberDigits + 1];
            Number number = default;
            number.Digits = buffer;
            UInt32ToNumber(value, ref number);
            NumberToString(formatter, ref number, format, digits, false);
        }

        // PORTED_RVA: 0x533a2e4
        public static void FormatInt64(CustomStringBuilder formatter, long value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            switch (format & 0xFFDF)
            {
                case 'G':
                    if (digits > 0)
                    {
                        break;
                    }
                    goto case 'D';
                case 'D':
                    Int64ToDecStr(formatter, value, digits, Culture.NegativeSign);
                    return;
                case 'X':
                    Int64ToHexStr(formatter, (ulong)value, format - 33, digits);
                    return;
            }

            char* buffer = stackalloc char[MaxNumberDigits + 1];
            Number number = default;
            number.Digits = buffer;
            Int64ToNumber(value, ref number);
            NumberToString(formatter, ref number, format, digits, false);
        }

        // PORTED_RVA: 0x533c074
        public static void FormatUInt64(CustomStringBuilder formatter, ulong value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            switch (format & 0xFFDF)
            {
                case 'G':
                    if (digits > 0)
                    {
                        break;
                    }
                    goto case 'D';
                case 'D':
                    UInt64ToDecStr(formatter, value, digits);
                    return;
                case 'X':
                    Int64ToHexStr(formatter, value, format - 33, digits);
                    return;
            }

            char* buffer = stackalloc char[MaxNumberDigits + 1];
            Number number = default;
            number.Digits = buffer;
            UInt64ToNumber(value, ref number);
            NumberToString(formatter, ref number, format, digits, false);
        }

        // PORTED_RVA: 0x5339a80
        public static void FormatSingle(CustomStringBuilder formatter, float value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            int precision = FloatPrecision;
            switch (format & 0xFFDF)
            {
                case 'E':
                    if (digits >= FloatPrecision)
                    {
                        precision = 9;
                    }
                    break;
                case 'G':
                    if (digits > FloatPrecision)
                    {
                        precision = 9;
                    }
                    break;
            }

            char* buffer = stackalloc char[MaxFloatingDigits + 1];
            Number number = default;
            number.Digits = buffer;
            DoubleToNumber(value, precision, ref number);

            if (number.Scale == ScaleNaN)
            {
                formatter.Append(Culture.NaN);
            }
            else if (number.Scale == ScaleInf)
            {
                formatter.Append(number.Sign > 0 ? Culture.NegativeInfinity : Culture.PositiveInfinity);
            }
            else
            {
                NumberToString(formatter, ref number, format, digits, false);
            }
        }

        // PORTED_RVA: 0x5339d58
        public static void FormatDouble(CustomStringBuilder formatter, double value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            int precision = DoublePrecision;
            switch (format & 0xFFDF)
            {
                case 'E':
                    if (digits >= DoublePrecision)
                    {
                        precision = 17;
                    }
                    break;
                case 'G':
                    if (digits > DoublePrecision)
                    {
                        precision = 17;
                    }
                    break;
            }

            char* buffer = stackalloc char[MaxFloatingDigits + 1];
            Number number = default;
            number.Digits = buffer;
            DoubleToNumber(value, precision, ref number);

            if (number.Scale == ScaleNaN)
            {
                formatter.Append(Culture.NaN);
            }
            else if (number.Scale == ScaleInf)
            {
                formatter.Append(number.Sign > 0 ? Culture.NegativeInfinity : Culture.PositiveInfinity);
            }
            else
            {
                NumberToString(formatter, ref number, format, digits, false);
            }
        }

        // PORTED_RVA: 0x533c978
        public static void FormatDecimal(CustomStringBuilder formatter, uint* value, StringView specifier)
        {
            char format = ParseFormatSpecifier(specifier, out int digits);
            char* buffer = stackalloc char[MaxNumberDigits + 1];
            Number number = default;
            number.Digits = buffer;
            DecimalToNumber(value, ref number);
            NumberToString(formatter, ref number, format, digits, true);
        }

        // PORTED_RVA: 0x533ae60
        private static void NumberToString(CustomStringBuilder formatter, ref Number number, char format, int maxDigits, bool isDecimal = false)
        {
            char* buffer;
            char* dst;
            switch (format & 0xFFDF)
            {
                case 'C':
                {
                    NumberFormatData data = Culture.CurrencyData;
                    int bufferSize = data.GetBufferSize(ref maxDigits, number.Scale);
                    RoundNumber(ref number, number.Scale + maxDigits);
                    char* b = stackalloc char[bufferSize];
                    buffer = b;
                    dst = FormatCurrency(buffer, ref number, maxDigits, data, number.Sign > 0 ? Culture.CurrencyNegativePattern : Culture.CurrencyPositivePattern, Culture.CurrencySymbol);
                    break;
                }
                case 'F':
                {
                    NumberFormatData data = Culture.FixedData;
                    int bufferSize = data.GetBufferSize(ref maxDigits, number.Scale);
                    RoundNumber(ref number, number.Scale + maxDigits);
                    char* b = stackalloc char[bufferSize];
                    buffer = b;
                    dst = buffer;
                    if (number.Sign > 0)
                    {
                        AppendString(&dst, data.NegativeSign);
                    }
                    dst = FormatFixed(dst, ref number, maxDigits, data);
                    break;
                }
                case 'N':
                {
                    NumberFormatData data = Culture.NumberData;
                    int bufferSize = data.GetBufferSize(ref maxDigits, number.Scale);
                    RoundNumber(ref number, number.Scale + maxDigits);
                    char* b = stackalloc char[bufferSize];
                    buffer = b;
                    dst = FormatNumber(buffer, ref number, maxDigits, number.Sign > 0 ? Culture.NumberNegativePattern : Culture.NumberPositivePattern, data);
                    break;
                }
                case 'E':
                {
                    NumberFormatData data = Culture.ScientificData;
                    int bufferSize = data.GetBufferSize(ref maxDigits, number.Scale);
                    maxDigits++;
                    RoundNumber(ref number, maxDigits);
                    char* b = stackalloc char[bufferSize];
                    buffer = b;
                    dst = buffer;
                    if (number.Sign > 0)
                    {
                        AppendString(&dst, data.NegativeSign);
                    }
                    dst = FormatScientific(dst, ref number, maxDigits, format, data.DecimalSeparator, Culture.PositiveSign, Culture.NegativeSign);
                    break;
                }
                case 'G':
                {
                    bool enableRounding = true;
                    if (maxDigits < 1)
                    {
                        if (isDecimal && maxDigits == -1)
                        {
                            maxDigits = DecimalPrecision;
                            enableRounding = false;
                        }
                        else
                        {
                            maxDigits = number.Precision;
                        }
                    }
                    char* b = stackalloc char[Culture.DecimalBufferSize + maxDigits];
                    buffer = b;
                    dst = buffer;
                    if (enableRounding)
                    {
                        RoundNumber(ref number, maxDigits);
                    }
                    else if (isDecimal && number.Digits[0] == '\0')
                    {
                        number.Sign = 0;
                    }
                    if (number.Sign > 0)
                    {
                        AppendString(&dst, Culture.NegativeSign);
                    }
                    dst = FormatGeneral(dst, ref number, maxDigits, (char)(format - 2), Culture.NumberData.DecimalSeparator, Culture.PositiveSign, Culture.NegativeSign, !enableRounding);
                    break;
                }
                case 'P':
                {
                    number.Scale += 2;
                    NumberFormatData data = Culture.PercentData;
                    int bufferSize = data.GetBufferSize(ref maxDigits, number.Scale);
                    RoundNumber(ref number, number.Scale + maxDigits);
                    char* b = stackalloc char[bufferSize];
                    buffer = b;
                    dst = FormatPercent(buffer, ref number, maxDigits, data, number.Sign > 0 ? Culture.PercentNegativePattern : Culture.PercentPositivePattern, Culture.PercentSymbol);
                    break;
                }
                default:
                    throw new FormatException(string.Format("Unknown format specifier '{0}'.", format));
            }

            formatter.Append(buffer, (int)(dst - buffer));
        }

        // PORTED_RVA: 0x533cdf4
        private static char* FormatCurrency(char* buffer, ref Number number, int maxDigits, NumberFormatData data, string currencyFormat, string currencySymbol)
        {
            for (int i = 0; i < currencyFormat.Length; i++)
            {
                char ch = currencyFormat[i];
                switch (ch)
                {
                    case '#':
                        buffer = FormatFixed(buffer, ref number, maxDigits, data);
                        break;
                    case '-':
                        AppendString(&buffer, data.NegativeSign);
                        break;
                    case '$':
                        AppendString(&buffer, currencySymbol);
                        break;
                    default:
                        *buffer++ = ch;
                        break;
                }
            }

            return buffer;
        }

        // PORTED_RVA: 0x533d2f4
        private static char* FormatNumber(char* buffer, ref Number number, int maxDigits, string format, NumberFormatData data)
        {
            for (int i = 0; i < format.Length; i++)
            {
                char ch = format[i];
                switch (ch)
                {
                    case '#':
                        buffer = FormatFixed(buffer, ref number, maxDigits, data);
                        break;
                    case '-':
                        AppendString(&buffer, data.NegativeSign);
                        break;
                    default:
                        *buffer++ = ch;
                        break;
                }
            }

            return buffer;
        }

        // PORTED_RVA: 0x533d550
        private static char* FormatPercent(char* buffer, ref Number number, int maxDigits, NumberFormatData data, string format, string percentSymbol)
        {
            for (int i = 0; i < format.Length; i++)
            {
                char ch = format[i];
                switch (ch)
                {
                    case '#':
                        buffer = FormatFixed(buffer, ref number, maxDigits, data);
                        break;
                    case '-':
                        AppendString(&buffer, data.NegativeSign);
                        break;
                    case '%':
                        AppendString(&buffer, percentSymbol);
                        break;
                    default:
                        *buffer++ = ch;
                        break;
                }
            }

            return buffer;
        }

        // PORTED_RVA: 0x533d694
        private static char* FormatGeneral(char* buffer, ref Number number, int maxDigits, char expChar, string decimalSeparator, string positiveSign, string negativeSign, bool suppressScientific)
        {
            int digPos = number.Scale;
            bool scientific = false;
            if (!suppressScientific && (digPos > maxDigits || digPos < -3))
            {
                digPos = 1;
                scientific = true;
            }

            char* dig = number.Digits;
            if (digPos > 0)
            {
                do
                {
                    *buffer++ = *dig != '\0' ? *dig++ : '0';
                }
                while (--digPos > 0);
            }
            else
            {
                *buffer++ = '0';
            }

            if (*dig != '\0' || digPos < 0)
            {
                AppendString(&buffer, decimalSeparator);
                while (digPos < 0)
                {
                    *buffer++ = '0';
                    digPos++;
                }

                while (*dig != '\0')
                {
                    *buffer++ = *dig++;
                }
            }

            if (scientific)
            {
                buffer = FormatExponent(buffer, number.Scale - 1, expChar, positiveSign, negativeSign, 2);
            }

            return buffer;
        }

        // PORTED_RVA: 0x533d410
        private static char* FormatScientific(char* buffer, ref Number number, int maxDigits, char expChar, string decimalSeparator, string positiveSign, string negativeSign)
        {
            char* dig = number.Digits;
            *buffer++ = *dig != '\0' ? *dig++ : '0';
            if (maxDigits != 1)
            {
                AppendString(&buffer, decimalSeparator);
                while (--maxDigits > 0)
                {
                    *buffer++ = *dig != '\0' ? *dig++ : '0';
                }
            }

            int e = *number.Digits == '\0' ? 0 : number.Scale - 1;
            return FormatExponent(buffer, e, expChar, positiveSign, negativeSign, 3);
        }

        // PORTED_RVA: 0x533d830
        private static char* FormatExponent(char* buffer, int value, char expChar, string positiveSign, string negativeSign, int minDigits)
        {
            *buffer++ = expChar;
            if (value < 0)
            {
                AppendString(&buffer, negativeSign);
                value = -value;
            }
            else if (positiveSign != null)
            {
                AppendString(&buffer, positiveSign);
            }

            char* digits = stackalloc char[11];
            char* end = digits + 10;
            char* p = Int32ToDecChars(end, (uint)value, minDigits);
            int count = (int)(end - p);
            while (--count >= 0)
            {
                *buffer++ = *p++;
            }

            return buffer;
        }

        // PORTED_RVA: 0x533cf90
        private static char* FormatFixed(char* buffer, ref Number number, int maxDigits, NumberFormatData data)
        {
            int scale = number.Scale;
            char* dig = number.Digits;
            if (scale > 0)
            {
                if (data.GroupSizes != null)
                {
                    int groupIndex = 0;
                    int groupSizeCount = data.GroupSizes[0];
                    int groupSizeLen = data.GroupSizes.Length;
                    int bufferSize = scale;
                    int sepLen = data.GroupSeparator.Length;
                    int groupSize = groupSizeCount;
                    while (scale > groupSizeCount && groupSize != 0)
                    {
                        if (groupIndex < groupSizeLen - 1)
                        {
                            groupIndex++;
                        }
                        groupSize = data.GroupSizes[groupIndex];
                        groupSizeCount += groupSize;
                        bufferSize += sepLen;
                        if (bufferSize < 0 || groupSizeCount < 0)
                        {
                            throw new ArgumentOutOfRangeException("Invalid group sizes in NumberFormatInfo.");
                        }
                    }

                    groupSize = groupSizeCount != 0 ? data.GroupSizes[0] : 0;
                    int digLen = StrLen(dig);
                    int digCount = scale < digLen ? scale : digLen;
                    char* p = buffer + bufferSize - 1;
                    int curGroupIndex = 0;
                    int curGroupCount = 0;
                    for (int i = scale - 1; i >= 0; i--)
                    {
                        *p-- = i < digCount ? dig[i] : '0';
                        if (groupSize > 0)
                        {
                            curGroupCount++;
                            if (curGroupCount == groupSize && i != 0)
                            {
                                for (int j = sepLen - 1; j >= 0; j--)
                                {
                                    *p-- = data.GroupSeparator[j];
                                }
                                if (curGroupIndex < groupSizeLen - 1)
                                {
                                    curGroupIndex++;
                                    groupSize = data.GroupSizes[curGroupIndex];
                                }
                                curGroupCount = 0;
                            }
                        }
                    }

                    buffer += bufferSize;
                    dig += digCount;
                }
                else
                {
                    do
                    {
                        *buffer++ = *dig != '\0' ? *dig++ : '0';
                    }
                    while (--scale > 0);
                }
            }
            else
            {
                *buffer++ = '0';
            }

            if (maxDigits > 0)
            {
                AppendString(&buffer, data.DecimalSeparator);
                while (scale < 0 && maxDigits > 0)
                {
                    *buffer++ = '0';
                    scale++;
                    maxDigits--;
                }

                while (maxDigits > 0)
                {
                    *buffer++ = *dig != '\0' ? *dig++ : '0';
                    maxDigits--;
                }
            }

            return buffer;
        }

        // PORTED_RVA: 0x533a9b8
        private static void Int32ToDecStr(CustomStringBuilder formatter, int value, int digits, string negativeSign)
        {
            if (digits < 1)
            {
                digits = 1;
            }

            int maxDigits = digits > 15 ? digits : 15;
            int bufferSize = digits > 100 ? digits : 100;
            if (value < 0 && negativeSign.Length > bufferSize - maxDigits)
            {
                bufferSize = maxDigits + negativeSign.Length;
            }

            char* buffer = stackalloc char[bufferSize];
            char* end = buffer + bufferSize;
            char* p = Int32ToDecChars(end, value >= 0 ? (uint)value : (uint)-value, digits);
            if (value < 0)
            {
                for (int i = negativeSign.Length - 1; i >= 0; i--)
                {
                    *--p = negativeSign[i];
                }
            }

            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533b6c0
        private static void UInt32ToDecStr(CustomStringBuilder formatter, uint value, int digits)
        {
            char* buffer = stackalloc char[100];
            if (digits < 1)
            {
                digits = 1;
            }

            char* end = buffer + 100;
            char* p = Int32ToDecChars(end, value, digits);
            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533abcc
        private static void Int32ToHexStr(CustomStringBuilder formatter, uint value, int hexBase, int digits)
        {
            char* buffer = stackalloc char[100];
            if (digits < 1)
            {
                digits = 1;
            }

            char* end = buffer + 100;
            char* p = Int32ToHexChars(end, value, hexBase, digits);
            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533b960
        private static void Int64ToDecStr(CustomStringBuilder formatter, long value, int digits, string negativeSign)
        {
            if (digits < 1)
            {
                digits = 1;
            }

            int maxDigits = digits > 20 ? digits : 20;
            int bufferSize = digits > 100 ? digits : 100;
            ulong uval = (ulong)value;
            if (value < 0)
            {
                uval = (ulong)-value;
                if (negativeSign.Length > bufferSize - maxDigits)
                {
                    bufferSize = maxDigits + negativeSign.Length;
                }
            }

            char* buffer = stackalloc char[bufferSize];
            char* end = buffer + bufferSize;
            char* p = end;
            while (High32(uval) != 0)
            {
                p = Int32ToDecChars(p, Int64DivMod(ref uval), 9);
                digits -= 9;
            }

            p = Int32ToDecChars(p, Low32(uval), digits);
            if (value < 0)
            {
                for (int i = negativeSign.Length - 1; i >= 0; i--)
                {
                    *--p = negativeSign[i];
                }
            }

            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533c260
        private static void UInt64ToDecStr(CustomStringBuilder formatter, ulong value, int digits)
        {
            if (digits < 1)
            {
                digits = 1;
            }

            char* buffer = stackalloc char[100];
            char* end = buffer + 100;
            char* p = end;
            while (High32(value) != 0)
            {
                p = Int32ToDecChars(p, Int64DivMod(ref value), 9);
                digits -= 9;
            }

            p = Int32ToDecChars(p, Low32(value), digits);
            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533bc54
        private static void Int64ToHexStr(CustomStringBuilder formatter, ulong value, int hexBase, int digits)
        {
            char* buffer = stackalloc char[100];
            char* end = buffer + 100;
            char* p;
            if (High32(value) != 0)
            {
                Int32ToHexChars(end, Low32(value), hexBase, 8);
                p = Int32ToHexChars(end - 8, High32(value), hexBase, digits - 8);
            }
            else
            {
                if (digits < 1)
                {
                    digits = 1;
                }
                p = Int32ToHexChars(end, Low32(value), hexBase, digits);
            }

            formatter.Append(p, (int)(end - p));
        }

        // PORTED_RVA: 0x533d9d8
        private static char* Int32ToDecChars(char* p, uint value, int digits)
        {
            while (value != 0)
            {
                uint next = value / 10;
                *--p = (char)(value - next * 10 + '0');
                value = next;
                digits--;
            }

            while (--digits >= 0)
            {
                *--p = '0';
            }

            return p;
        }

        // PORTED_RVA: 0x533da64
        private static char* Int32ToHexChars(char* p, uint value, int hexBase, int digits)
        {
            while (--digits >= 0 || value != 0)
            {
                byte d = (byte)(value & 0xF);
                *--p = (char)(d + (d < 10 ? '0' : hexBase));
                value >>= 4;
            }

            return p;
        }

        // PORTED_RVA: 0x533a8dc
        private static char ParseFormatSpecifier(StringView specifier, out int digits)
        {
            if (specifier.IsEmpty)
            {
                digits = -1;
                return 'G';
            }

            char* p = specifier.Data;
            char first = *p;
            if ((first >= 'A' && first <= 'Z') || (first >= 'a' && first <= 'z'))
            {
                p++;
                int n = -1;
                if (*p >= '0' && *p <= '9')
                {
                    n = *p++ - '0';
                    while (*p >= '0' && *p <= '9')
                    {
                        n = n * 10 + *p++ - '0';
                        if (n >= 10)
                        {
                            break;
                        }
                    }
                }

                if (*p == '\0')
                {
                    digits = n;
                    return first;
                }
            }

            digits = -1;
            return '\0';
        }

        // PORTED_RVA: 0x533ad04
        private static void Int32ToNumber(int value, ref Number number)
        {
            number.Precision = Int32Precision;
            if (value >= 0)
            {
                number.Sign = 0;
            }
            else
            {
                number.Sign = 1;
                value = -value;
            }

            char* buffer = stackalloc char[Int32Precision + 1];
            char* end = buffer + Int32Precision;
            char* p = Int32ToDecChars(end, (uint)value, 0);
            int count = (int)(end - p);
            number.Scale = count;
            char* dst = number.Digits;
            while (--count >= 0)
            {
                *dst++ = *p++;
            }

            *dst = '\0';
        }

        // PORTED_RVA: 0x533b810
        private static void UInt32ToNumber(uint value, ref Number number)
        {
            number.Precision = UInt32Precision;
            number.Sign = 0;
            char* buffer = stackalloc char[UInt32Precision + 1];
            char* end = buffer + UInt32Precision;
            char* p = Int32ToDecChars(end, value, 0);
            int count = (int)(end - p);
            number.Scale = count;
            char* dst = number.Digits;
            while (--count >= 0)
            {
                *dst++ = *p++;
            }

            *dst = '\0';
        }

        // PORTED_RVA: 0x533be38
        private static void Int64ToNumber(long value, ref Number number)
        {
            number.Precision = Int64Precision;
            if (value >= 0)
            {
                number.Sign = 0;
            }
            else
            {
                number.Sign = 1;
                value = -value;
            }

            char* buffer = stackalloc char[Int64Precision + 1];
            char* end = buffer + Int64Precision;
            char* p = end;
            ulong uval = (ulong)value;
            while (High32(uval) != 0)
            {
                p = Int32ToDecChars(p, Int64DivMod(ref uval), 9);
            }

            p = Int32ToDecChars(p, Low32(uval), 0);
            int count = (int)(end - p);
            number.Scale = count;
            char* dst = number.Digits;
            while (--count >= 0)
            {
                *dst++ = *p++;
            }

            *dst = '\0';
        }

        // PORTED_RVA: 0x533c498
        private static void UInt64ToNumber(ulong value, ref Number number)
        {
            number.Precision = UInt64Precision;
            number.Sign = 0;
            char* buffer = stackalloc char[UInt64Precision + 1];
            char* end = buffer + UInt64Precision;
            char* p = end;
            while (High32(value) != 0)
            {
                p = Int32ToDecChars(p, Int64DivMod(ref value), 9);
            }

            p = Int32ToDecChars(p, Low32(value), 0);
            int count = (int)(end - p);
            number.Scale = count;
            char* dst = number.Digits;
            while (--count >= 0)
            {
                *dst++ = *p++;
            }

            *dst = '\0';
        }

        // PORTED_RVA: 0x533c6c8
        private static void DoubleToNumber(double value, int precision, ref Number number)
        {
            number.Precision = precision;
            ExplodeDouble(value, out uint sign, out uint exp, out uint mantHi, out uint mantLo);
            if (exp == 0x7FFu)
            {
                number.Scale = mantHi != 0 || mantLo != 0 ? ScaleNaN : ScaleInf;
                number.Sign = (int)sign;
                number.Digits[0] = '\0';
                return;
            }

            if (value < 0.0)
            {
                value = -value;
                number.Sign = 1;
            }

            char* p = number.Digits;
            char* end = p + MaxFloatingDigits;
            double frac = ModF(value, out double intPart);
            int scale = 0;
            double temp = 0.0;
            if (intPart != 0.0)
            {
                char* q = end;
                while (intPart != 0.0)
                {
                    temp = ModF(intPart / 10.0, out intPart);
                    *--q = (char)((int)((temp + 0.03) * 10.0) + '0');
                    scale++;
                }

                while (q < end)
                {
                    *p++ = *q++;
                }
            }
            else if (frac > 0.0)
            {
                while ((temp = frac * 10.0) < 1.0)
                {
                    frac = temp;
                    scale--;
                }
            }

            char* last = number.Digits + precision;
            while (p <= last && p < end)
            {
                frac = ModF(frac * 10.0, out temp);
                *p++ = (char)((int)temp + '0');
            }

            *last = (char)(*last + 5);
            if (*last > '9')
            {
                char* q = last;
                while (true)
                {
                    *q = '0';
                    if (q <= number.Digits)
                    {
                        *q = '1';
                        scale++;
                        break;
                    }

                    q--;
                    *q = (char)(*q + 1);
                    if (*q <= '9')
                    {
                        break;
                    }
                }
            }

            number.Scale = scale;
            *last = '\0';
        }

        // PORTED_RVA: 0x533ca88
        private static void DecimalToNumber(uint* value, ref Number number)
        {
            number.Precision = DecimalPrecision;
            number.Sign = (int)(value[0] >> 31);
            number.Scale = (byte)(value[0] >> 16);

            char* buffer = stackalloc char[DecimalPrecision + 1];
            char* end = buffer + DecimalPrecision;
            char* p = end;
            uint hi = value[1];
            uint lo = value[2];
            uint mid = value[3];
            while (hi != 0 || mid != 0)
            {
                uint rem = hi % OneBillion;
                hi /= OneBillion;

                ulong n = ((ulong)rem << 32) | mid;
                mid = (uint)(n / OneBillion);
                rem = (uint)(n % OneBillion);

                n = ((ulong)rem << 32) | lo;
                lo = (uint)(n / OneBillion);
                rem = (uint)(n % OneBillion);

                p = Int32ToDecChars(p, rem, 9);
            }

            p = Int32ToDecChars(p, lo, 0);
            int count = (int)(end - p);
            number.Scale = count - number.Scale;
            char* dst = number.Digits;
            while (--count >= 0)
            {
                *dst++ = *p++;
            }

            *dst = '\0';
        }

        // PORTED_RVA: 0x533cd10
        private static void RoundNumber(ref Number number, int pos)
        {
            int i = 0;
            while (i < pos && number.Digits[i] != '\0')
            {
                i++;
            }

            if (i == pos && number.Digits[i] >= '5')
            {
                while (i > 0 && number.Digits[i - 1] == '9')
                {
                    i--;
                }

                if (i > 0)
                {
                    number.Digits[i - 1]++;
                }
                else
                {
                    number.Scale++;
                    number.Digits[0] = '1';
                    i = 1;
                }
            }
            else
            {
                while (i > 0 && number.Digits[i - 1] == '0')
                {
                    i--;
                }
            }

            if (i == 0)
            {
                number.Scale = 0;
                number.Sign = 0;
            }

            number.Digits[i] = '\0';
        }

        // PORTED_RVA: 0x533cf38
        private static void AppendString(char** buffer, string value)
        {
            fixed (char* ptr = value)
            {
                char* src = ptr;
                char* end = ptr + value.Length;
                while (src < end)
                {
                    *(*buffer)++ = *src++;
                }
            }
        }

        // PORTED_RVA: 0x533da38
        private static int StrLen(char* str)
        {
            int len = 0;
            while (*str != '\0')
            {
                str++;
                len++;
            }

            return len;
        }

        // PORTED_RVA: 0x533dabc
        private static uint Int64DivMod(ref ulong value)
        {
            uint rem = (uint)(value % OneBillion);
            value /= OneBillion;
            return rem;
        }

        // PORTED_RVA: 0x533db1c
        private static double ModF(double value, out double intPart)
        {
            intPart = System.Math.Truncate(value);
            return value - intPart;
        }

        // PORTED_RVA: 0x533daf8
        private static void ExplodeDouble(double value, out uint sign, out uint exp, out uint mantHi, out uint mantLo)
        {
            ulong bits = *(ulong*)&value;
            uint hi = (uint)(bits >> 32);
            mantLo = (uint)bits;
            mantHi = hi & 0xFFFFFu;
            exp = (hi >> 20) & 0x7FFu;
            sign = hi >> 31;
        }

        // PORTED_RVA: 0x533daf4
        private static uint Low32(ulong value)
        {
            return (uint)value;
        }

        // PORTED_RVA: 0x533dab4
        private static uint High32(ulong value)
        {
            return (uint)(value >> 32);
        }
    }
}
