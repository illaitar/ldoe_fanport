// PORTED_CLASS: Models.Message.AppChecksumMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public abstract class AppChecksumMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly LongProperty _appChecksum = new LongProperty("app_checksum", 0);

        // PORTED_RVA: 0x8b17dd8
        protected AppChecksumMessage(string type, long checksum)
            : base(type)
        {
            _appChecksum.Value = checksum;
            AddProperties();
        }

        // PORTED_RVA: 0x8b17eb4
        private void AddProperties()
        {
            _data.AddProperty(_appChecksum);
        }
    }
}
