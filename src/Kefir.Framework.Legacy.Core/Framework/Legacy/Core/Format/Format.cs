// PORTED_CLASS: Framework.Legacy.Core.Format.Format
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Format
{
    public class Format : Identified.Identified, IFormat, IIdentified
    {
        private readonly IDecoder _decoder;
        private readonly IEncoder _encoder;

        // PORTED_RVA: 0x88ed9ec
        public Format(string id, IDecoder decoder, IEncoder encoder)
            : base(id)
        {
            _decoder = decoder;
            _encoder = encoder;
        }

        // PORTED_RVA: 0x88eda4c
        public byte[] Encode(IValue value)
        {
            return _encoder.Encode(value);
        }

        // PORTED_RVA: 0x88edaf4
        public IValue Decode(byte[] data)
        {
            return _decoder.Decode(data);
        }

        // PORTED_RVA: 0x88edb9c
        public bool TryDecode(byte[] data, out IValue value)
        {
            return _decoder.TryDecode(data, out value);
        }
    }
}
