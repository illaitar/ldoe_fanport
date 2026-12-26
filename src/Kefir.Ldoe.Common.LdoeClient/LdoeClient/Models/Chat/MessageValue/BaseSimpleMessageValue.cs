// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.BaseSimpleMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public abstract class BaseSimpleMessageValue : BaseMessageValue
    {
        private readonly string _message;

        // PORTED_RVA: 0x89e1f98
        public string Message => _message;

        // PORTED_RVA: 0x89e1f60
        protected BaseSimpleMessageValue(string message, long ts, string id, string type)
            : base(ts, id, type)
        {
            _message = message;
        }
    }
}
