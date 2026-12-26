// PORTED_CLASS: Framework.Legacy.Core.Property.DoubleProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class DoubleProperty : PrimitiveValueProperty<double>
    {
        // PORTED_RVA: 0x88e9fdc
        public DoubleProperty(string id, double defaultValue = 0.0)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88ea044
        protected override double FromValue(IValue value)
        {
            return value.AsDouble(_defaultValue);
        }

        // PORTED_RVA: 0x88ea0f8
        protected override IValue ToValue(double value)
        {
            return new DoubleValue(value);
        }

        // PORTED_RVA: 0x88ea158
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out double item)
        {
            return stream.TryReadDouble(out item);
        }

        // PORTED_RVA: 0x88ea200
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, double item)
        {
            stream.WriteDouble(item);
        }
    }
}
