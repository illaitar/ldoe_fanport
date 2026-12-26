// PORTED_CLASS: Framework.Legacy.Core.Property.FloatProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class FloatProperty : PrimitiveValueProperty<float>
    {
        // PORTED_RVA: 0x88ea564
        public FloatProperty(string id, float defaultValue = 0f)
            : base(id, defaultValue)
        {
        }

        // PORTED_RVA: 0x88ea5cc
        protected override float FromValue(IValue value)
        {
            return value.AsFloat(_defaultValue);
        }

        // PORTED_RVA: 0x88ea680
        protected override IValue ToValue(float value)
        {
            return new FloatValue(value);
        }

        // PORTED_RVA: 0x88ea6e0
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out float item)
        {
            return stream.TryReadFloat(out item);
        }

        // PORTED_RVA: 0x88ea788
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, float item)
        {
            stream.WriteFloat(item);
        }
    }
}
