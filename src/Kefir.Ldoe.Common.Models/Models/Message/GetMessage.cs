// PORTED_CLASS: Models.Message.GetMessage

namespace Models.Message
{
    public abstract class GetMessage : AppChecksumMessage
    {
        // PORTED_RVA: 0x8b1b7ec
        protected GetMessage(string type, long checksum)
            : base(type, checksum)
        {
        }
    }
}
