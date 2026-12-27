// PORTED_CLASS: LZ4
using System;
using System.Buffers.Binary;

public static class LZ4
{
    private const int FooterSize = 4;
    private const int MaximumExpansionRatio = 255;
    private const int HashLog = 12;
    private const int HashSize = 1 << HashLog;
    private const int MinMatch = 4;
    private const int LastLiterals = 5;
    private const int MFLimit = 12;
    private const int MaxDistance = 65535;

    // PORTED_RVA: 0x9542ee4
    public static byte[] CompressBuffer(byte[] inBuffer, int level, bool includeSize = true)
    {
        if (inBuffer == null)
        {
            return Array.Empty<byte>();
        }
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
        if (inBuffer == null || length < 0 || length > inBuffer.Length)
        {
            return -1;
        }
        int maxOut = length + (length / 255) + 16;
        int footer = includeSize ? FooterSize : 0;
        if (outBuffer == null || outBuffer.Length < maxOut + footer)
        {
            Array.Resize(ref outBuffer, maxOut + footer);
        }
        byte[] src = ReferenceEquals(outBuffer, inBuffer) ? inBuffer.AsSpan(0, length).ToArray() : inBuffer;

        int written;
        if (length == 0)
        {
            outBuffer[0] = 0;
            written = 1;
        }
        else
        {
            written = EncodeBlock(src, length, outBuffer);
            if (written <= 0)
            {
                return -1;
            }
        }

        if (includeSize)
        {
            BinaryPrimitives.WriteInt32LittleEndian(outBuffer.AsSpan(written, FooterSize), length);
        }
        return written + footer;
    }

    // PORTED_RVA: 0x95433d8
    public static byte[] decompressBuffer(byte[] inBuffer, bool useFooter = true, int customLength = 0)
    {
        if (inBuffer == null)
        {
            return null;
        }
        int srcLen = inBuffer.Length;
        int targetLen;
        if (useFooter)
        {
            srcLen -= FooterSize;
            if (srcLen <= 0)
            {
                return null;
            }
            targetLen = BinaryPrimitives.ReadInt32LittleEndian(inBuffer.AsSpan(srcLen, FooterSize));
        }
        else
        {
            if (srcLen <= 0)
            {
                return null;
            }
            targetLen = customLength;
        }
        if (targetLen == 0)
        {
            return (srcLen == 1 && inBuffer[0] == 0) ? Array.Empty<byte>() : null;
        }
        if (targetLen < 0 || (ulong)srcLen * (ulong)MaximumExpansionRatio < (ulong)targetLen)
        {
            return null;
        }
        byte[] output = new byte[targetLen];
        int decoded = DecodeBlock(inBuffer, srcLen, output, targetLen);
        return decoded == targetLen ? output : null;
    }

    private static int EncodeBlock(byte[] src, int srcLen, byte[] dst)
    {
        int ip = 0;
        int anchor = 0;
        int op = 0;
        int mflimit = srcLen - MFLimit;
        int matchlimit = srcLen - LastLiterals;

        if (srcLen >= MFLimit + 1)
        {
            int[] hashTable = new int[HashSize];
            for (int i = 0; i < HashSize; i++)
            {
                hashTable[i] = -1;
            }

            while (ip < mflimit)
            {
                uint seq = BinaryPrimitives.ReadUInt32LittleEndian(src.AsSpan(ip, 4));
                int h = (int)((seq * 2654435761u) >> (32 - HashLog));
                int refPos = hashTable[h];
                hashTable[h] = ip;

                if (refPos >= 0 && (ip - refPos) <= MaxDistance &&
                    src[refPos] == src[ip] &&
                    src[refPos + 1] == src[ip + 1] &&
                    src[refPos + 2] == src[ip + 2] &&
                    src[refPos + 3] == src[ip + 3])
                {
                    int litLen = ip - anchor;
                    int tokenPos = op++;

                    if (litLen >= 15)
                    {
                        dst[tokenPos] = 0xF0;
                        int rem = litLen - 15;
                        while (rem >= 255)
                        {
                            dst[op++] = 255;
                            rem -= 255;
                        }
                        dst[op++] = (byte)rem;
                    }
                    else
                    {
                        dst[tokenPos] = (byte)(litLen << 4);
                    }

                    Buffer.BlockCopy(src, anchor, dst, op, litLen);
                    op += litLen;

                    int offset = ip - refPos;
                    dst[op++] = (byte)(offset & 0xFF);
                    dst[op++] = (byte)((offset >> 8) & 0xFF);

                    int matchLen = MinMatch;
                    int p1 = ip + MinMatch;
                    int p2 = refPos + MinMatch;
                    while (p1 < matchlimit && src[p1] == src[p2])
                    {
                        p1++;
                        p2++;
                        matchLen++;
                    }

                    int mlCode = matchLen - MinMatch;
                    if (mlCode >= 15)
                    {
                        dst[tokenPos] |= 0x0F;
                        int rem = mlCode - 15;
                        while (rem >= 255)
                        {
                            dst[op++] = 255;
                            rem -= 255;
                        }
                        dst[op++] = (byte)rem;
                    }
                    else
                    {
                        dst[tokenPos] |= (byte)mlCode;
                    }

                    ip += matchLen;
                    anchor = ip;
                }
                else
                {
                    ip++;
                }
            }
        }

        int lastLitLen = srcLen - anchor;
        if (lastLitLen >= 15)
        {
            dst[op++] = 0xF0;
            int rem = lastLitLen - 15;
            while (rem >= 255)
            {
                dst[op++] = 255;
                rem -= 255;
            }
            dst[op++] = (byte)rem;
        }
        else
        {
            dst[op++] = (byte)(lastLitLen << 4);
        }

        Buffer.BlockCopy(src, anchor, dst, op, lastLitLen);
        op += lastLitLen;
        return op;
    }

    private static int DecodeBlock(byte[] src, int srcLen, byte[] dst, int dstLen)
    {
        int ip = 0;
        int op = 0;
        while (ip < srcLen)
        {
            byte token = src[ip++];
            int litLen = token >> 4;
            if (litLen == 15)
            {
                byte s;
                do
                {
                    if (ip >= srcLen) return -1;
                    s = src[ip++];
                    litLen += s;
                } while (s == 255);
            }

            if (ip + litLen > srcLen || op + litLen > dstLen)
            {
                return -1;
            }
            Buffer.BlockCopy(src, ip, dst, op, litLen);
            ip += litLen;
            op += litLen;

            if (ip >= srcLen)
            {
                break;
            }

            if (ip + 2 > srcLen)
            {
                return -1;
            }
            int offset = src[ip] | (src[ip + 1] << 8);
            ip += 2;
            if (offset <= 0 || offset > op)
            {
                return -1;
            }

            int matchLen = (token & 0x0F) + MinMatch;
            if ((token & 0x0F) == 15)
            {
                byte s;
                do
                {
                    if (ip >= srcLen) return -1;
                    s = src[ip++];
                    matchLen += s;
                } while (s == 255);
            }

            if (op + matchLen > dstLen)
            {
                return -1;
            }
            int matchPos = op - offset;
            for (int i = 0; i < matchLen; i++)
            {
                dst[op++] = dst[matchPos + i];
            }
        }
        return op;
    }
}
