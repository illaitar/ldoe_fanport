// PORTED_CLASS: Framework.Legacy.Core.BinaryStream.IBinaryReadStream
namespace Framework.Legacy.Core.BinaryStream
{
    public interface IBinaryReadStream
    {
        bool TryReadBits(out ulong value, byte bitCount);
        bool TryReadBool(out bool value);
        bool TryReadByte(out byte value);
        bool TryReadShort(out short value);
        bool TryReadInt(out int value, int minValue, int maxValue);
        bool TryReadInt(out int value);
        bool TryReadLong(out long value);
        bool TryReadFloat(out float value);
        bool TryReadDouble(out double value);
        bool TryReadByteArray(out byte[] value);
        bool TryReadString(out string value);
    }
}
