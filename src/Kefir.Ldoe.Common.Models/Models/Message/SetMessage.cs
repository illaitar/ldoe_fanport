// PORTED_CLASS: Models.Message.SetMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public abstract class SetMessage : AppChecksumMessage
    {
        private readonly ByteArrayProperty _setData = new ByteArrayProperty("set_data");
        private readonly LongProperty _checksum = new LongProperty("checksum", 0);

        // PORTED_RVA: 0x8b1c68c
        protected SetMessage(string type, long appChecksum, byte[] data, long checksum)
            : base(type, appChecksum)
        {
            _setData.Value = data;
            _checksum.Value = checksum;
            AddProperties();
        }

        // PORTED_RVA: 0x8b223f8
        private void AddProperties()
        {
            _data.AddProperty(_setData);
            _data.AddProperty(_checksum);
        }
    }
}
