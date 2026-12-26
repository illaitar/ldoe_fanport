// PORTED_CLASS: Framework.Legacy.Core.Decoder.Decoder
using System;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Decoder
{
    public abstract class Decoder : IDecoder
    {
        public abstract IValue Decode(byte[] data);

        // PORTED_RVA: 0x88f18d0
        public bool TryDecode(byte[] data, out IValue value)
        {
            try
            {
                value = Decode(data);
                return true;
            }
            catch (Exception)
            {
                value = null;
                return false;
            }
        }

        // PORTED_RVA: 0x88f198c
        protected Decoder()
        {
        }
    }
}
