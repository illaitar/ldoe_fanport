// PORTED_CLASS: Framework.Legacy.Core.Value.DoubleValue
using System;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class DoubleValue : NumberValue<double>
    {
        // PORTED_RVA: 0x88e1920
        public DoubleValue(double value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e1978
        public override bool AsBool()
        {
            return Math.Abs(_value) > double.Epsilon;
        }

        // PORTED_RVA: 0x88e19e8
        public override byte AsByte()
        {
            return (byte)_value;
        }

        // PORTED_RVA: 0x88e19fc
        public override short AsShort()
        {
            return (short)_value;
        }

        // PORTED_RVA: 0x88e1a18
        public override int AsInt()
        {
            return (int)_value;
        }

        // PORTED_RVA: 0x88e1a38
        public override long AsLong()
        {
            return (long)_value;
        }

        // PORTED_RVA: 0x88e1a58
        public override float AsFloat()
        {
            return (float)_value;
        }

        // PORTED_RVA: 0x88e1a64
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1a6c
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e1b20
        protected override bool IsEqual(IValue value)
        {
            return Math.Abs(_value - value.AsDouble()) < double.Epsilon;
        }
    }
}
