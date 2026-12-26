// PORTED_CLASS: Framework.Legacy.Core.Value.ByteValue
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class ByteValue : NumberValue<byte>
    {
        // PORTED_RVA: 0x88decec
        public ByteValue(byte value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88ded44
        public override bool AsBool()
        {
            return _value != 0;
        }

        // PORTED_RVA: 0x88ded54
        public override byte AsByte()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded5c
        public override short AsShort()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded64
        public override int AsInt()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded6c
        public override long AsLong()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded74
        public override float AsFloat()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded80
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88ded8c
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88dee38
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsByte();
        }
    }
}
