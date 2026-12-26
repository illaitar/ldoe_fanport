// PORTED_CLASS: Framework.Legacy.Core.Value.ShortValue
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class ShortValue : NumberValue<short>
    {
        // PORTED_RVA: 0x88e34f0
        public ShortValue(short value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e3548
        public override bool AsBool()
        {
            return _value != 0;
        }

        // PORTED_RVA: 0x88e3558
        public override byte AsByte()
        {
            return (byte)_value;
        }

        // PORTED_RVA: 0x88e3560
        public override short AsShort()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3568
        public override int AsInt()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3570
        public override long AsLong()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3578
        public override float AsFloat()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3584
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3590
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e363c
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsShort();
        }
    }
}
