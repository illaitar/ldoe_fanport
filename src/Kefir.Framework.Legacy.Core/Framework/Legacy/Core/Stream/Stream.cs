// PORTED_CLASS: Framework.Legacy.Core.Stream.Stream
namespace Framework.Legacy.Core.Stream
{
    public abstract class Stream : IStream
    {
        public abstract void Write(bool value);
        public abstract void Write(byte value);
        public abstract void Write(short value);
        public abstract void Write(int value);
        public abstract void Write(long value);
        public abstract void Write(float value);
        public abstract void Write(double value);
        public abstract void Write(string value);
        public abstract void Write(byte[] value);
        public abstract void WriteKey(string key);
        public abstract void BeginDictionary(uint capacity);
        public abstract void EndDictionary();
        public abstract void BeginList(uint capacity);
        public abstract void EndList();
        public abstract void BeginTuple(uint capacity);
        public abstract void EndTuple();
        public abstract void WriteAtom(string atom);
        public abstract void WriteNull();
        public abstract byte[] ToArray();

        // PORTED_RVA: 0x88e4464
        protected Stream()
        {
        }
    }
}
