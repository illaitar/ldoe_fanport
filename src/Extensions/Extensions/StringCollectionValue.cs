// PORTED_CLASS: Extensions.StringCollectionValue
using System.IO;
using System.Text;

namespace Extensions
{
    public class StringCollectionValue : CollectionValue<StringValueCustom, string>
    {
        private static class StringReader
        {
            private static byte[] _charBytes;
            private static char[] _charBuffer;
            private static Decoder _decoder;
            private static StringBuilder _stringBuilder;

            // PORTED_RVA: 0x60b0a18
            public static string Read(BinaryReader stream, int length)
            {
                if (_decoder == null)
                {
                    _decoder = Encoding.UTF8.GetDecoder();
                }
                if (length == 0)
                {
                    return string.Empty;
                }
                if (_charBytes == null)
                {
                    _charBytes = new byte[128];
                }
                if (_charBuffer == null)
                {
                    _charBuffer = new char[Encoding.UTF8.GetMaxCharCount(128)];
                }
                int currPos = 0;
                do
                {
                    int readLen = length - currPos;
                    if (readLen > 128)
                    {
                        readLen = 128;
                    }
                    int n = stream.Read(_charBytes, 0, readLen);
                    if (n == 0)
                    {
                        throw new EndOfStreamException();
                    }
                    int charsRead = _decoder.GetChars(_charBytes, 0, n, _charBuffer, 0);
                    _decoder.Reset();
                    if (currPos == 0 && n == length)
                    {
                        return new string(_charBuffer, 0, charsRead);
                    }
                    if (_stringBuilder == null)
                    {
                        _stringBuilder = new StringBuilder(length);
                    }
                    _stringBuilder.Append(_charBuffer, 0, charsRead);
                    currPos += n;
                }
                while (currPos < length);
                string result = _stringBuilder.ToString();
                _stringBuilder.Clear();
                return result;
            }
        }

        // PORTED_RVA: 0x60b0900
        public override byte Id => 5;

        // PORTED_RVA: 0x60b06f0
        public override ProxyValue Get(object value)
        {
            string s = (string)value;
            if (!_cache.TryGetValue(s, out int index) || index == -1)
            {
                index = _items.Count;
                _items.Add(new StringValueCustom(s));
                _cache[s] = index;
            }
            return new ProxyValue(Id, index);
        }

        // PORTED_RVA: 0x60b0908
        protected override void SerializeItem(StringValueCustom item, BinaryWriter stream)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(item._value);
            stream.Write(bytes.Length);
            stream.Write(bytes);
        }

        // PORTED_RVA: 0x60b0980
        protected override StringValueCustom DeserializeItem(BinaryReader stream)
        {
            int length = stream.ReadInt32();
            return new StringValueCustom(StringReader.Read(stream, length));
        }

        // PORTED_RVA: 0x60b0d54
        protected override StringValueCustom CreateItem(string item)
        {
            return new StringValueCustom(item);
        }

        // PORTED_RVA: 0x60b0dbc
        protected override void CacheItem(StringValueCustom deserializeItem, int index)
        {
            _cache[deserializeItem._value] = index;
        }

        // PORTED_RVA: 0x60b0e28
        public StringCollectionValue()
        {
        }
    }
}
