// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.PrivateMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;
using LdoeClient.Models.Friends;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class PrivateMessageValue : BaseTaggedMessageValue
    {
        private readonly IFriendModel _friendModel;

        // PORTED_RVA: 0x89e2020
        public IFriendModel FriendModel => _friendModel;

        // PORTED_RVA: 0x89e0598
        public PrivateMessageValue(IFriendModel friendModel, TagValue tagValue, string message, long ts)
            : base(tagValue, message, ts, "private", "private")
        {
            _friendModel = friendModel;
        }
    }
}
