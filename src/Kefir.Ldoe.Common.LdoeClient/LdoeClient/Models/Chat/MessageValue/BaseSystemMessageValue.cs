// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.BaseSystemMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public abstract class BaseSystemMessageValue : BaseMessageValue
    {
        private readonly string _text;

        // PORTED_RVA: 0x89e1fd8
        public string Text => _text;

        // PORTED_RVA: 0x89e1fa0
        protected BaseSystemMessageValue(string text, long ts, string id, string type)
            : base(ts, id, type)
        {
            _text = text;
        }
    }
}
