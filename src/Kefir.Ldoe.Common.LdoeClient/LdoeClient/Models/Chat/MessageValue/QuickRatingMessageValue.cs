// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.QuickRatingMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class QuickRatingMessageValue : BaseTaggedMessageValue, IMemberMessageValue, IMessageValue
    {
        // PORTED_RVA: 0x89e2028
        public string MessageId { get; }

        // PORTED_RVA: 0x89dcb84
        public QuickRatingMessageValue(TagValue tagValue, string messageId, string message, long ts)
            : base(tagValue, message, ts, "member_quick_ratings", "quick_ratings")
        {
            MessageId = messageId;
        }
    }
}
