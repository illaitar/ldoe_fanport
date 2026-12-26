// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.TermWarningMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class TermWarningMessageValue : BaseSystemMessageValue
    {
        // PORTED_RVA: 0x89d53bc
        public TermWarningMessageValue(string messageTerm, long ts)
            : base(messageTerm, ts, "term_warning", "warning")
        {
        }
    }
}
