// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.BaseTaggedMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public abstract class BaseTaggedMessageValue : BaseSimpleMessageValue, ITaggedMessageValue, IMessageValue
    {
        private readonly TagValue _tagValue;

        // PORTED_RVA: 0x89e1fe0
        public TagValue TagValue => _tagValue;

        // PORTED_RVA: 0x89e1ea0
        protected BaseTaggedMessageValue(TagValue tagValue, string message, long ts, string id, string type)
            : base(message, ts, id, type)
        {
            _tagValue = tagValue;
        }
    }
}
