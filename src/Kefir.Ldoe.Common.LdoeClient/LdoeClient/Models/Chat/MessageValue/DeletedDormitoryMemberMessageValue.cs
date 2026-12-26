// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.DeletedDormitoryMemberMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class DeletedDormitoryMemberMessageValue : BaseSimpleMessageValue, IMemberMessageValue, IMessageValue
    {
        private readonly string _messageId;

        // PORTED_RVA: 0x89e1ff8
        public string MessageId => _messageId;

        // PORTED_RVA: 0x89dbe84
        public DeletedDormitoryMemberMessageValue(string messageId, string message, long ts)
            : base(message, ts, "deleted_dormitory_member", "deleted_dormitory_member")
        {
            _messageId = messageId;
        }
    }
}
