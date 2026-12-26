// PORTED_CLASS: Framework.Legacy.Core.RealBits.Double64Bits
using System.Runtime.InteropServices;

namespace Framework.Legacy.Core.RealBits
{
    [StructLayout(LayoutKind.Explicit)]
    public struct Double64Bits
    {
        [FieldOffset(0)]
        public readonly double Value;
        [FieldOffset(0)]
        public readonly ulong ULongValue;
        [FieldOffset(0)]
        public readonly byte Byte0;
        [FieldOffset(1)]
        public readonly byte Byte1;
        [FieldOffset(2)]
        public readonly byte Byte2;
        [FieldOffset(3)]
        public readonly byte Byte3;
        [FieldOffset(4)]
        public readonly byte Byte4;
        [FieldOffset(5)]
        public readonly byte Byte5;
        [FieldOffset(6)]
        public readonly byte Byte6;
        [FieldOffset(7)]
        public readonly byte Byte7;

        // PORTED_RVA: 0x88e474c
        public Double64Bits(double value)
        {
            this = default;
            Value = value;
        }

        // PORTED_RVA: 0x88e4754
        public Double64Bits(ulong bytes)
        {
            this = default;
            ULongValue = bytes;
        }
    }
}
