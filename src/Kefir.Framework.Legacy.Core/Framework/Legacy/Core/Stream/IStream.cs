// PORTED_CLASS: Framework.Legacy.Core.Stream.IStream
namespace Framework.Legacy.Core.Stream
{
    public interface IStream
    {
        void Write(bool value);
        void Write(byte value);
        void Write(short value);
        void Write(int value);
        void Write(long value);
        void Write(float value);
        void Write(double value);
        void Write(string value);
        void Write(byte[] value);
        void WriteKey(string key);
        void BeginDictionary(uint capacity);
        void EndDictionary();
        void BeginList(uint capacity);
        void EndList();
        void BeginTuple(uint capacity);
        void EndTuple();
        void WriteAtom(string atom);
        void WriteNull();
        byte[] ToArray();
    }
}
