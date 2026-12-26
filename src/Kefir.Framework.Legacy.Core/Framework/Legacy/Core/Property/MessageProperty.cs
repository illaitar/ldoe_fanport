// PORTED_CLASS: Framework.Legacy.Core.Property.MessageProperty
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public class MessageProperty : NullableProperty<IMessage>
    {
        private readonly IFactories _factories;
        private readonly IReplicationSettings _settings;

        // PORTED_RVA: 0x88eb9fc
        public MessageProperty(string id, IFactories factories, IReplicationSettings settings)
            : base(id)
        {
            _factories = factories;
            _settings = settings;
        }

        // PORTED_RVA: 0x88eba84
        protected override IMessage FromValue(IValue value)
        {
            string type = value.TryGetNode(0).AsString(null);
            if (type == null)
            {
                return null;
            }

            if (_factories.Get<IMessage, string>().TryBuild(type, out IMessage message))
            {
                message.From(value);
                return message;
            }

            return null;
        }

        // PORTED_RVA: 0x88ebd44
        protected override IValue ToValue(IMessage value)
        {
            return value == null ? _nullValue : value.To(_settings);
        }

        // PORTED_RVA: 0x88ebdfc
        protected override bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out IMessage item)
        {
            if (stream.TryReadString(out string type) && _factories.Get<IMessage, string>().TryBuild(type, out IMessage message))
            {
                item = message;
                item.FromBinary(settings, stream);
                return true;
            }

            item = null;
            return false;
        }

        // PORTED_RVA: 0x88ec088
        protected override void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, IMessage item)
        {
            stream.WriteString(item.Type);
            item.ToBinary(settings, stream);
        }
    }
}
