// PORTED_CLASS: Framework.Legacy.Core.Value.LongValue
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class LongValue : NumberValue<long>
    {
        // PORTED_RVA: 0x88e2618
        public LongValue(long value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e2670
        public override bool AsBool()
        {
            return _value != 0;
        }

        // PORTED_RVA: 0x88e2680
        public override byte AsByte()
        {
            return (byte)_value;
        }

        // PORTED_RVA: 0x88e2688
        public override short AsShort()
        {
            return (short)_value;
        }

        // PORTED_RVA: 0x88e2690
        public override int AsInt()
        {
            return (int)_value;
        }

        // PORTED_RVA: 0x88e2698
        public override long AsLong()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e26a0
        public override float AsFloat()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e26ac
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e26b8
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e2764
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsLong();
        }
    }
}
