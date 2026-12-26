// PORTED_CLASS: Framework.Legacy.Core.RealBits.Float32Bits
using System.IO;
using System.Runtime.InteropServices;

namespace Framework.Legacy.Core.RealBits
{
    [StructLayout(LayoutKind.Explicit)]
    public struct Float32Bits
    {
        [FieldOffset(0)]
        public readonly float Value;
        [FieldOffset(0)]
        public readonly uint UIntValue;
        [FieldOffset(0)]
        public readonly byte Byte0;
        [FieldOffset(1)]
        public readonly byte Byte1;
        [FieldOffset(2)]
        public readonly byte Byte2;
        [FieldOffset(3)]
        public readonly byte Byte3;

        // PORTED_RVA: 0x88e475c
        public Float32Bits(float value)
        {
            this = default;
            Value = value;
        }

        // PORTED_RVA: 0x88e4764
        public Float32Bits(uint bytes)
        {
            this = default;
            UIntValue = bytes;
        }

        // PORTED_RVA: 0x88e476c
        public Float32Bits(MemoryStream stream)
        {
            this = default;
            Byte3 = (byte)stream.ReadByte();
            Byte2 = (byte)stream.ReadByte();
            Byte1 = (byte)stream.ReadByte();
            Byte0 = (byte)stream.ReadByte();
        }
    }
}
