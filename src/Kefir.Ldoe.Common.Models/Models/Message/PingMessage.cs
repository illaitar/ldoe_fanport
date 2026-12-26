// PORTED_CLASS: Models.Message.PingMessage

namespace Models.Message
{
    public class PingMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b20108
        public PingMessage()
            : base("ping_message")
        {
        }
    }
}
