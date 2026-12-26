// PORTED_CLASS: Models.Message.ClientSyncVersionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ClientSyncVersionMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _syncVersion = new StringProperty("sync_version");

        // PORTED_RVA: 0x8b1a2b4
        public ClientSyncVersionMessage(string syncVersion)
            : base("client_sync_version")
        {
            _syncVersion.Value = syncVersion;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1a39c
        private void AddProperties()
        {
            _data.AddProperty(_syncVersion);
        }
    }
}
