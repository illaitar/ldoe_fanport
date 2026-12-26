// PORTED_CLASS: Framework.Legacy.Core.Value.StringValue
using System.Globalization;
using System.Text;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class StringValue : SingleValue<string>
    {
        // PORTED_RVA: 0x88de35c
        public StringValue(string value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x88e36f0
        public override bool AsBool()
        {
            return bool.Parse(_value);
        }

        // PORTED_RVA: 0x88e3724
        public override bool AsBool(bool defaultValue)
        {
            return bool.TryParse(_value, out bool result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e3790
        public override byte AsByte()
        {
            return byte.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e37f8
        public override byte AsByte(byte defaultValue)
        {
            return byte.TryParse(_value, out byte result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e384c
        public override short AsShort()
        {
            return short.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e38b4
        public override short AsShort(short defaultValue)
        {
            return short.TryParse(_value, out short result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e3908
        public override int AsInt()
        {
            return int.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e3970
        public override int AsInt(int defaultValue)
        {
            return int.TryParse(_value, out int result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e39c4
        public override long AsLong()
        {
            return long.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e3a2c
        public override long AsLong(long defaultValue)
        {
            return long.TryParse(_value, out long result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e3a80
        public override float AsFloat()
        {
            return float.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e3ae8
        public override float AsFloat(float defaultValue)
        {
            return float.TryParse(_value, out float result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e3b3c
        public override double AsDouble()
        {
            return double.Parse(_value, CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x88e3ba4
        public override double AsDouble(double defaultValue)
        {
            return double.TryParse(_value, out double result) ? result : defaultValue;
        }

        // PORTED_RVA: 0x88e3bf8
        public override string AsString()
        {
            return _value;
        }

        // PORTED_RVA: 0x88e3c00
        public override byte[] AsByteArray()
        {
            return Encoding.UTF8.GetBytes(_value);
        }

        // PORTED_RVA: 0x88e3c30
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = AsByteArray();
            return true;
        }

        // PORTED_RVA: 0x88e3c68
        public override void Write(IStream stream)
        {
            stream.Write(_value);
        }

        // PORTED_RVA: 0x88e3d14
        public override string ToString()
        {
            return _value != null ? "\"" + base.ToString() + "\"" : "null";
        }

        // PORTED_RVA: 0x88e3db0
        protected override bool IsEqual(IValue value)
        {
            return _value == value.AsString();
        }
    }
}
