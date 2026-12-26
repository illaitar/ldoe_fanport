// PORTED_CLASS: Framework.Legacy.Core.Value.FloatValue
using System;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class FloatValue : NumberValue<float>
    {
        // PORTED_RVA: 0x88e1c10
        public FloatValue(float value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e1c68
        public override bool AsBool()
        {
            return Math.Abs(_value) > float.Epsilon;
        }

        // PORTED_RVA: 0x88e1cd8
        public override byte AsByte()
        {
            return (byte)_value;
        }

        // PORTED_RVA: 0x88e1cec
        public override short AsShort()
        {
            return (short)_value;
        }

        // PORTED_RVA: 0x88e1d08
        public override int AsInt()
        {
            return (int)_value;
        }

        // PORTED_RVA: 0x88e1d28
        public override long AsLong()
        {
            return (long)_value;
        }

        // PORTED_RVA: 0x88e1d48
        public override float AsFloat()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1d50
        public override double AsDouble()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e1d5c
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e1e10
        protected override bool IsEqual(IValue value)
        {
            return Math.Abs(_value - value.AsFloat()) < float.Epsilon;
        }
    }
}
