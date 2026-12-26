// PORTED_CLASS: Framework.Legacy.Core.Encoder.EtfEncoder
using Framework.Legacy.Core.Stream;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Encoder
{
    public class EtfEncoder : Encoder
    {
        // PORTED_RVA: 0x88fc6b4
        public EtfEncoder()
        {
        }

        // PORTED_RVA: 0x88fc578
        public override byte[] Encode(IValue value)
        {
            IStream stream = new EtfStream();
            value.Write(stream);
            return stream.ToArray();
        }
    }
}
