// PORTED_CLASS: Models.Message.GoogleV2SetMessage

namespace Models.Message
{
    public class GoogleV2SetMessage : SetMessage
    {
        // PORTED_RVA: 0x8b1c61c
        public GoogleV2SetMessage(long appChecksum, byte[] data, long checksum)
            : base("google_v2_set", appChecksum, data, checksum)
        {
        }
    }
}
