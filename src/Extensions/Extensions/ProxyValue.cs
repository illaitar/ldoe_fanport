// PORTED_CLASS: Extensions.ProxyValue
using System.IO;

namespace Extensions
{
    public class ProxyValue : IProxyValue
    {
        private readonly byte _typeId;
        private readonly int _index;

        // PORTED_RVA: 0x60af7a4
        public ProxyValue(byte typeId, int index)
        {
            _typeId = typeId;
            _index = index;
        }

        // PORTED_RVA: 0x60b3f1c
        public void Serialize(BinaryWriter stream)
        {
            stream.Write((byte)2);
            stream.Write(_typeId);
            stream.Write(_index);
        }
    }
}
