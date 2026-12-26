// PORTED_CLASS: Framework.Legacy.Core.Encoder.MessagePackEncoder
using Framework.Legacy.Core.Stream;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Encoder
{
    public class MessagePackEncoder : Encoder
    {
        // PORTED_RVA: 0x8901878
        public MessagePackEncoder()
        {
        }

        // PORTED_RVA: 0x890173c
        public override byte[] Encode(IValue value)
        {
            IStream stream = new MessagePackStream();
            value.Write(stream);
            return stream.ToArray();
        }
    }
}
