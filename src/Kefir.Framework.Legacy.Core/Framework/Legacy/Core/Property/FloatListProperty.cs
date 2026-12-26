// PORTED_CLASS: Framework.Legacy.Core.Property.FloatListProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class FloatListProperty : ListProperty<float>
    {
        // PORTED_RVA: 0x88ea2b0
        public FloatListProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x88ea308
        protected override IValue ToValue(float item)
        {
            return new FloatValue(item);
        }

        // PORTED_RVA: 0x88ea368
        protected override float FromValue(IValue value)
        {
            return value.AsFloat(0f);
        }

        // PORTED_RVA: 0x88ea40c
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, float item)
        {
            stream.WriteFloat(item);
        }

        // PORTED_RVA: 0x88ea4bc
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out float item)
        {
            return stream.TryReadFloat(out item);
        }
    }
}
