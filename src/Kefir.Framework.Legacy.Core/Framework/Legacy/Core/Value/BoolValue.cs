// PORTED_CLASS: Framework.Legacy.Core.Value.BoolValue
using System;
using System.Globalization;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class BoolValue : SingleValue<bool>
    {
        // PORTED_RVA: 0x88de4cc
        public BoolValue(bool value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88de524
        public override bool AsBool()
        {
            return _value;
        }

        // PORTED_RVA: 0x88de52c
        public override byte AsByte()
        {
            return _value ? (byte)1 : (byte)0;
        }

        // PORTED_RVA: 0x88de534
        public override short AsShort()
        {
            return _value ? (short)1 : (short)0;
        }

        // PORTED_RVA: 0x88de53c
        public override int AsInt()
        {
            return _value ? 1 : 0;
        }

        // PORTED_RVA: 0x88de544
        public override long AsLong()
        {
            return _value ? 1L : 0L;
        }

        // PORTED_RVA: 0x88de54c
        public override float AsFloat()
        {
            return _value ? 1f : 0f;
        }

        // PORTED_RVA: 0x88de564
        public override double AsDouble()
        {
            return _value ? 1d : 0d;
        }

        // PORTED_RVA: 0x88de57c
        public override string AsString()
        {
            return _value.ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88de600
        public override byte[] AsByteArray()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de638
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = null;
            return false;
        }

        // PORTED_RVA: 0x88de658
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88de704
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsBool();
        }
    }
}
