// PORTED_CLASS: Framework.Legacy.Core.Value.CompositeValue
using System;

namespace Framework.Legacy.Core.Value
{
    public abstract class CompositeValue : Value
    {
        // PORTED_RVA: 0x88e04a0
        public override bool IsNull => false;

        // PORTED_RVA: 0x88e0250
        public override bool AsBool()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e0288
        public override byte AsByte()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e02c0
        public override short AsShort()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e02f8
        public override int AsInt()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e0330
        public override long AsLong()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e0368
        public override float AsFloat()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e03a0
        public override double AsDouble()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e03d8
        public override string AsString()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e0410
        public override bool AsBool(bool defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0418
        public override byte AsByte(byte defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0420
        public override short AsShort(short defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0428
        public override int AsInt(int defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0430
        public override long AsLong(long defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0438
        public override float AsFloat(float defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e043c
        public override double AsDouble(double defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0440
        public override string AsString(string defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e0448
        public override byte[] AsByteArray()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e0480
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = null;
            return false;
        }

        // PORTED_RVA: 0x88def1c
        protected CompositeValue()
        {
        }
    }
}
