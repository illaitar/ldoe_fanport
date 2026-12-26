// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.FriendSystemMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class FriendSystemMessageValue : BaseSystemMessageValue
    {
        private readonly string _friendName;

        // PORTED_RVA: 0x89e2010
        public string FriendName => _friendName;

        // PORTED_RVA: 0x89d65a8
        public FriendSystemMessageValue(string friendName, string messageTerm, long ts)
            : base(messageTerm, ts, "friend", "warning")
        {
            _friendName = friendName;
        }
    }
}
