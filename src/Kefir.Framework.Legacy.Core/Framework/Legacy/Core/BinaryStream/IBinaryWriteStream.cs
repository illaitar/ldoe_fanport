// PORTED_CLASS: Framework.Legacy.Core.BinaryStream.IBinaryWriteStream
namespace Framework.Legacy.Core.BinaryStream
{
    public interface IBinaryWriteStream
    {
        void WriteBool(bool value);
        void WriteByte(byte value);
        void WriteShort(short value);
        void WriteInt(int value, int minValue, int maxValue);
        void WriteInt(int value);
        void WriteLong(long value);
        void WriteFloat(float value);
        void WriteDouble(double value);
        void WriteByteArray(byte[] value);
        void WriteString(string value);
        byte[] ToArray();
    }
}
