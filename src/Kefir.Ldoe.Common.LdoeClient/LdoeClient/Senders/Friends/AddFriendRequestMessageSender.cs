// PORTED_CLASS: LdoeClient.Senders.Friends.AddFriendRequestMessageSender
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Models;
using LdoeClient.Models.Friends;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Friends;
using Models.Model.Tag;

namespace LdoeClient.Senders.Friends
{
    public class AddFriendRequestMessageSender : BaseMessageSender
    {
        private readonly IUserModel _userModel;
        private readonly IFriendsModel _friendsModel;
        private readonly ITagDescription _tagDescription;

        // PORTED_RVA: 0x892d6b8
        public AddFriendRequestMessageSender(IUdpWrapper wrapper, IUserModel userModel, IFriendsModel friendsModel, ITagDescription tagDescription)
            : base(wrapper)
        {
            _userModel = userModel;
            _friendsModel = friendsModel;
            _tagDescription = tagDescription;
        }

        // PORTED_RVA: 0x892d72c
        public void Send(string name, long index, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new AddFriendRequestMessage(name, index), callbacks);
        }

        // PORTED_RVA: 0x892d824
        public override bool Check(IDictionary<string, object> param, out string status)
        {
            string name = (string)param["name"];
            long index = (long)param["index"];
            status = null;
            if (LimitIsExceeded())
            {
                status = "sync_add_friend_self_limit";
                return false;
            }
            if (InvalidName(name))
            {
                status = "sync_add_friend_invalid_name";
                return false;
            }
            if (TryAddSelfAsFriend(name, index))
            {
                status = "sync_add_self_as_friend_error";
                return false;
            }
            if (AlreadyMyFriend(name, index))
            {
                status = "sync_add_friend_already";
                return false;
            }
            if (AlreadyRequestedByMe(name, index))
            {
                status = "sync_add_friend_already_requested";
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x892dab0
        private bool LimitIsExceeded()
        {
            return !_friendsModel.IsCanAddFriend;
        }

        // PORTED_RVA: 0x892db60
        private bool InvalidName(string name)
        {
            return !_userModel.ValidateName(name);
        }

        // PORTED_RVA: 0x892dc18
        private bool TryAddSelfAsFriend(string name, long index)
        {
            return _userModel.IsPlayer(name, index);
        }

        // PORTED_RVA: 0x892dcd4
        private bool AlreadyMyFriend(string name, long index)
        {
            return _friendsModel.ContainsKeyByTag(_tagDescription.Format(name, index));
        }

        // PORTED_RVA: 0x892de10
        private bool AlreadyRequestedByMe(string name, long index)
        {
            return _friendsModel.IsSentRequested(name, index);
        }
    }
}
