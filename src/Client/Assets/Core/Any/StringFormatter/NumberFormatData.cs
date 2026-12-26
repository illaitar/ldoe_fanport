// PORTED_CLASS: Assets.Core.Any.StringFormatter.NumberFormatData
using System;

namespace Assets.Core.Any.StringFormatter
{
    internal sealed class NumberFormatData
    {
        private readonly int bufferLength;
        private readonly int perDigitLength;
        public readonly int DecimalDigits;
        public readonly string NegativeSign;
        public readonly string DecimalSeparator;
        public readonly string GroupSeparator;
        public readonly int[] GroupSizes;
        internal const int MinBufferSize = 105;

        // PORTED_RVA: 0x5338eec
        public NumberFormatData(int decimalDigits, string negativeSign, string decimalSeparator, string groupSeparator, int[] groupSizes, int extra)
        {
            DecimalDigits = decimalDigits;
            NegativeSign = negativeSign;
            DecimalSeparator = decimalSeparator;
            GroupSeparator = groupSeparator;
            GroupSizes = groupSizes;
            bufferLength = MinBufferSize;
            bufferLength += NegativeSign.Length;
            bufferLength += DecimalSeparator.Length + extra;
            if (GroupSeparator != null)
            {
                perDigitLength = GroupSeparator.Length;
            }
        }

        // PORTED_RVA: 0x5339948
        public int GetBufferSize(ref int maxDigits, int scale)
        {
            if (maxDigits < 0)
            {
                maxDigits = DecimalDigits;
            }

            int digitCount = scale >= 0 ? maxDigits + scale : 0;
            long size = (long)bufferLength + digitCount + (long)(perDigitLength * digitCount);
            if (size > int.MaxValue)
            {
                throw new OverflowException();
            }

            return (int)size;
        }
    }
}
