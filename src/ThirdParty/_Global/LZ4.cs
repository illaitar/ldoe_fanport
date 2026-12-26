// PORTED_CLASS: LZ4
using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using K4os.Compression.LZ4;

public static class LZ4
{
    private const int FooterSize = 4;
    private const int MaximumExpansionRatio = 255;

    // PORTED_RVA: 0x9542ee4
    public static byte[] CompressBuffer(byte[] inBuffer, int level, bool includeSize = true)
    {
        byte[] outBuffer = Array.Empty<byte>();
        int num = CompressBuffer(inBuffer, inBuffer.Length, ref outBuffer, level, includeSize);
        if (num < 0)
        {
            return Array.Empty<byte>();
        }
        Array.Resize(ref outBuffer, num);
        return outBuffer;
    }

    // PORTED_RVA: 0x9543044
    public static int CompressBuffer(byte[] inBuffer, int length, ref byte[] outBuffer, int level, bool includeSize = true)
    {
        ReadOnlySpan<byte> readOnlySpan = inBuffer.AsSpan(0, length);
        int num = LZ4Codec.MaximumOutputSize(length);
        if (num <= 0)
        {
            return -1;
        }
        int num2 = includeSize ? FooterSize : 0;
        if (outBuffer == null || outBuffer.Length < num + num2)
        {
            Array.Resize(ref outBuffer, num + num2);
        }
        if (outBuffer == inBuffer)
        {
            readOnlySpan = readOnlySpan.ToArray();
        }
        int num3;
        if (readOnlySpan.IsEmpty)
        {
            outBuffer[0] = 0;
            num3 = 1;
        }
        else
        {
            LZ4Level level2 = (LZ4Level)Math.Clamp(level, 3, 9);
            Span<byte> targetSpan = outBuffer.AsSpan(0, num);
            unsafe
            {
                fixed (byte* src = &MemoryMarshal.GetReference(readOnlySpan))
                fixed (byte* dst = &MemoryMarshal.GetReference(targetSpan))
                {
                    num3 = LZ4Codec.Encode(src, readOnlySpan.Length, dst, targetSpan.Length, level2);
                }
            }
            if (num3 <= 0)
            {
                return -1;
            }
        }
        if (includeSize)
        {
            BinaryPrimitives.WriteInt32LittleEndian(outBuffer.AsSpan(num3, FooterSize), length);
        }
        return num3 + num2;
    }

    // PORTED_RVA: 0x95433d8
    public static byte[] decompressBuffer(byte[] inBuffer, bool useFooter = true, int customLength = 0)
    {
        int num = inBuffer.Length;
        int num2;
        if (useFooter)
        {
            num -= FooterSize;
            if (num <= 0)
            {
                return null;
            }
            num2 = BinaryPrimitives.ReadInt32LittleEndian(inBuffer.AsSpan(num, FooterSize));
        }
        else
        {
            if (num <= 0)
            {
                return null;
            }
            num2 = customLength;
        }
        if (num2 == 0)
        {
            if (num == 1 && inBuffer[0] == 0)
            {
                return Array.Empty<byte>();
            }
            return null;
        }
        if (num2 < 0)
        {
            return null;
        }
        if ((ulong)num * (ulong)MaximumExpansionRatio < (ulong)num2)
        {
            return null;
        }
        byte[] array = new byte[num2];
        ReadOnlySpan<byte> srcSpan = inBuffer.AsSpan(0, num);
        Span<byte> dstSpan = array;
        int decoded;
        unsafe
        {
            fixed (byte* src = &MemoryMarshal.GetReference(srcSpan))
            fixed (byte* dst = &MemoryMarshal.GetReference(dstSpan))
            {
                decoded = LZ4Codec.Decode(src, srcSpan.Length, dst, dstSpan.Length);
            }
        }
        if (decoded != num2)
        {
            return null;
        }
        return array;
    }
}
