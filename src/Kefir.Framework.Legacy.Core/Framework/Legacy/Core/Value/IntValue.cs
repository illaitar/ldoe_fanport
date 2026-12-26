// PORTED_CLASS: Framework.Legacy.Core.Value.IntValue
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class IntValue : NumberValue<int>
    {
        // PORTED_RVA: 0x88e1f00
        public IntValue(int value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e1f58
        public override bool AsBool()
        {
            return _value != 0;
        }

        // PORTED_RVA: 0x88e1f68
        public override byte AsByte()
        {
            return (byte)_value;
        }

        // PORTED_RVA: 0x88e1f70
        public override short AsShort()
        {
            return (short)_value;
        }

        // PORTED_RVA: 0x88e1f78
        public override int AsInt()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1f80
        public override long AsLong()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1f88
        public override float AsFloat()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1f94
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1fa0
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e204c
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsInt();
        }
    }
}
