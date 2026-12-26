// PORTED_CLASS: Framework.Legacy.Core.Encoder.Encoder
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Encoder
{
    public abstract class Encoder : IEncoder
    {
        public abstract byte[] Encode(IValue value);

        // PORTED_RVA: 0x88edce0
        protected Encoder()
        {
        }
    }
}
