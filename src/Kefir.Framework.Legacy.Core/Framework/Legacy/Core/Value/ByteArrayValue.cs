// PORTED_CLASS: Framework.Legacy.Core.Value.ByteArrayValue
using System;
using System.Linq;
using System.Text;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class ByteArrayValue : PrimitiveValue<byte[]>
    {
        // PORTED_RVA: 0x88de7b8
        public override int Count => _value.Length;

        // PORTED_RVA: 0x88de7d0
        public ByteArrayValue(byte[] value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88de828
        public override bool AsBool()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de860
        public override bool AsBool(bool defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de868
        public override byte AsByte()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de8a0
        public override byte AsByte(byte defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de8a8
        public override short AsShort()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de8e0
        public override short AsShort(short defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de8e8
        public override int AsInt()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de920
        public override int AsInt(int defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de928
        public override long AsLong()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de960
        public override long AsLong(long defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de968
        public override float AsFloat()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de9a0
        public override float AsFloat(float defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de9a4
        public override double AsDouble()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88de9dc
        public override double AsDouble(double defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88de9e0
        public override string AsString()
        {
            return Encoding.UTF8.GetString(_value);
        }

        // PORTED_RVA: 0x88dea10
        public override byte[] AsByteArray()
        {
            return _value;
        }

        // PORTED_RVA: 0x88dea18
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = _value;
            return true;
        }

        // PORTED_RVA: 0x88dea3c
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88deae8
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("<<");
            for (int i = 0; i < _value.Length; i++)
            {
                byte value = _value[i];
                if (i != 0)
                {
                    stringBuilder.Append(",");
                }
                stringBuilder.Append(value);
            }
            stringBuilder.Append(">>");
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88dec20
        protected override bool IsEqual(IValue value)
        {
            return _value.SequenceEqual(value.AsByteArray());
        }
    }
}
