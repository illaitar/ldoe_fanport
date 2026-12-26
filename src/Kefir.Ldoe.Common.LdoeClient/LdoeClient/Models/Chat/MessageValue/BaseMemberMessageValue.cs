// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.BaseMemberMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public abstract class BaseMemberMessageValue : BaseTaggedMessageValue, IMemberMessageValue, IMessageValue
    {
        private readonly string _messageId;

        // PORTED_RVA: 0x89e1eec
        public string MessageId => _messageId;

        // PORTED_RVA: 0x89e1e60
        protected BaseMemberMessageValue(string messageId, TagValue tagValue, string message, long ts, string id, string type)
            : base(tagValue, message, ts, id, type)
        {
            _messageId = messageId;
        }
    }
}
