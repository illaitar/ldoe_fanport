// PORTED_CLASS: Models.Encoder.BinaryEncoder
using Framework.Legacy.Core.Value;

namespace Models.Encoder
{
    public class BinaryEncoder : global::Framework.Legacy.Core.Encoder.Encoder
    {
        // PORTED_RVA: 0x8c463f4
        public override byte[] Encode(IValue value)
        {
            if (value.IsNull)
            {
                return new byte[0];
            }
            return value.AsByteArray();
        }

        // PORTED_RVA: 0x8c4651c
        public BinaryEncoder()
        {
        }
    }
}
