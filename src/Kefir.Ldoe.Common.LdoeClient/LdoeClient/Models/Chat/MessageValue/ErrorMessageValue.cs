// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.ErrorMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class ErrorMessageValue : BaseSystemMessageValue
    {
        // PORTED_RVA: 0x89d8f7c
        public ErrorMessageValue(string messageTerm, long ts)
            : base(messageTerm, ts, "error", "error")
        {
        }
    }
}
