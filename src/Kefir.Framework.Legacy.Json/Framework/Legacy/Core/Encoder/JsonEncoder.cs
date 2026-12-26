// PORTED_CLASS: Framework.Legacy.Core.Encoder.JsonEncoder
using Framework.Legacy.Core.Stream;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Encoder
{
    public class JsonEncoder : Encoder
    {
        // PORTED_RVA: 0x88ff708
        public JsonEncoder()
        {
        }

        // PORTED_RVA: 0x88ff5cc
        public override byte[] Encode(IValue value)
        {
            IStream stream = new JsonStream();
            value.Write(stream);
            return stream.ToArray();
        }
    }
}
