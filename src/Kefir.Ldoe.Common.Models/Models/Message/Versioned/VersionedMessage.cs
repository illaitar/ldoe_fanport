// PORTED_CLASS: Models.Message.Versioned.VersionedMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Versioned
{
    public abstract class VersionedMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _version = new StringProperty("v");

        // PORTED_RVA: 0x8b1b988
        protected VersionedMessage(string id, string version) : base(id)
        {
            _version.Value = version;
            _data.AddProperty(_version);
        }
    }
}
