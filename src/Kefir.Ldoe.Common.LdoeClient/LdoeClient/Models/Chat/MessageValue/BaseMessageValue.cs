// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.BaseMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public abstract class BaseMessageValue : IMessageValue
    {
        private readonly long _ts;
        private readonly string _id;
        private readonly string _type;

        // PORTED_RVA: 0x89e1f48
        public long Ts => _ts;

        // PORTED_RVA: 0x89e1f50
        public string Id => _id;

        // PORTED_RVA: 0x89e1f58
        public string Type => _type;

        // PORTED_RVA: 0x89e1ef4
        protected BaseMessageValue(long ts, string id, string type)
        {
            _ts = ts;
            _id = id;
            _type = type;
        }
    }
}
