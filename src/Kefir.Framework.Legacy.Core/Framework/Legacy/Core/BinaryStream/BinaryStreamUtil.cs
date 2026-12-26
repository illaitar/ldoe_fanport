// PORTED_CLASS: Framework.Legacy.Core.BinaryStream.BinaryStreamUtil
using System.Text;

namespace Framework.Legacy.Core.BinaryStream
{
    public static class BinaryStreamUtil
    {
        // PORTED_RVA: 0x88f29bc
        public static readonly Encoding StringEncoding = Encoding.UTF8;

        private static readonly sbyte[] _bitPatternToLog2 = new sbyte[128]
        {
              0,  48,  -1,  -1,  31,  -1,  15,  51,  -1,  63,   5,  -1,  -1,  -1,  19,  -1,
             23,  28,  -1,  -1,  -1,  40,  36,  46,  -1,  13,  -1,  -1,  -1,  34,  -1,  58,
             -1,  60,   2,  43,  55,  -1,  -1,  -1,  50,  62,   4,  -1,  18,  27,  -1,  39,
             45,  -1,  -1,  33,  57,  -1,   1,  54,  -1,  49,  -1,  17,  -1,  -1,  32,  -1,
             53,  -1,  16,  -1,  -1,  52,  -1,  -1,  -1,  64,   6,   7,   8,  -1,   9,  -1,
             -1,  -1,  20,  10,  -1,  -1,  24,  -1,  29,  -1,  -1,  21,  -1,  11,  -1,  -1,
             41,  -1,  25,  37,  -1,  47,  -1,  30,  14,  -1,  -1,  -1,  -1,  22,  -1,  -1,
             35,  12,  -1,  -1,  -1,  59,  42,  -1,  -1,  61,   3,  26,  38,  44,  -1,  56
        };

        // PORTED_RVA: 0x88f2994
        public static ulong GetMask(int bitCount)
        {
            ulong value = 1UL << (bitCount - 1);
            value |= value >> 1;
            value |= value >> 2;
            value |= value >> 4;
            value |= value >> 8;
            value |= value >> 16;
            value |= value >> 32;
            return value;
        }

        // PORTED_RVA: 0x88f2348
        public static byte BitSize(uint v)
        {
            v |= v >> 1;
            v |= v >> 2;
            v |= v >> 4;
            v |= v >> 8;
            v |= v >> 16;
            return (byte)_bitPatternToLog2[((ulong)v * 0x6C04F118E9966F6BUL) >> 57];
        }

        // PORTED_RVA: 0x88f2988
        public static int SignFast_0_1(int n)
        {
            return n != 0 ? 1 : 0;
        }
    }
}
