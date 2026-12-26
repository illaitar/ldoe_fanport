// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.DeletedMemberMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class DeletedMemberMessageValue : BaseSimpleMessageValue, IMemberMessageValue, IMessageValue
    {
        private readonly string _messageId;

        // PORTED_RVA: 0x89e2000
        public string MessageId => _messageId;

        // PORTED_RVA: 0x89dac20
        public DeletedMemberMessageValue(string messageId, string message, long ts)
            : base(message, ts, "deleted_member", "deleted_member")
        {
            _messageId = messageId;
        }
    }
}
