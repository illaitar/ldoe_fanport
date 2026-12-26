// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.DormitoryMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class DormitoryMessageValue : BaseTaggedMessageValue, IMemberMessageValue, IMessageValue
    {
        // PORTED_RVA: 0x89e2008
        public string MessageId { get; }

        // PORTED_RVA: 0x89dbde0
        public DormitoryMessageValue(TagValue tagValue, string messageId, string message, long ts)
            : base(tagValue, message, ts, "member_dormitory", "dormitory")
        {
            MessageId = messageId;
        }
    }
}
