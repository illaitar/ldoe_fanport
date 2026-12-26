// PORTED_CLASS: LdoeClient.Models.Chat.PrivateChatModel
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Chat.MessageValue.TagValues;
using LdoeClient.Models.Friends;

namespace LdoeClient.Models.Chat
{
    public class PrivateChatModel : SendChatModel
    {
        private readonly IFriendModel _friend;
        private readonly IFriendsModel _friendsModel;
        private readonly TagValue _playerTagValue;

        // PORTED_RVA: 0x89e0340
        public override bool IsCooldown => _now.Get < _friendsModel.ChatCooldown;

        // PORTED_RVA: 0x89e0620
        public IFriendModel Friend => _friend;

        // PORTED_RVA: 0x89dde50
        public PrivateChatModel(string group, IFriendModel friend, IFriendsModel friendsModel, int maxMessageCount, INow now, bool isCanSend)
            : base(group, friend.TagModel.Name, maxMessageCount, now, isCanSend)
        {
            _friend = friend;
            _friendsModel = friendsModel;
            _playerTagValue = new TagValue("", "", 0L, TagValue.OwnerType.Player);
        }

        // PORTED_RVA: 0x89e0194
        public override bool CheckSendMessage(string message)
        {
            if (!_friendsModel.ContainsKey(_friend.Id))
            {
                return false;
            }
            return base.CheckSendMessage(message);
        }

        // PORTED_RVA: 0x89e046c
        public void AddMessage(string message)
        {
            Add(new PrivateMessageValue(_friend, _playerTagValue, message, (long)_now.Get));
        }
    }
}
