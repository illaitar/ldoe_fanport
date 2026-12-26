// PORTED_CLASS: Models.Message.SetIsSyncMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class SetIsSyncMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly BoolProperty _isSync = new BoolProperty("is_sync", false);

        // PORTED_RVA: 0x8b22294
        public SetIsSyncMessage(bool isSync)
            : base("set_is_sync")
        {
            AddProperties();
            _isSync.Value = isSync;
        }

        // PORTED_RVA: 0x8b22380
        private void AddProperties()
        {
            _data.AddProperty(_isSync);
        }
    }
}
