// PORTED_CLASS: Framework.Legacy.Core.Value.AtomValue
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class AtomValue : StringValue
    {
        // PORTED_RVA: 0x88de358
        public AtomValue(string value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88de3b4
        public override void Write(IStream stream)
        {
            stream.WriteAtom(_value);
        }

        // PORTED_RVA: 0x88de460
        public override string ToString()
        {
            return "<" + _value + ">";
        }
    }
}
