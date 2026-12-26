// PORTED_CLASS: Models.Decoder.BinaryDecoder
using Framework.Legacy.Core.Value;

namespace Models.Decoder
{
    public class BinaryDecoder : global::Framework.Legacy.Core.Decoder.Decoder
    {
        // PORTED_RVA: 0x8c46524
        public override IValue Decode(byte[] data)
        {
            return new ByteArrayValue(data);
        }

        // PORTED_RVA: 0x8c46580
        public BinaryDecoder()
        {
        }
    }
}
