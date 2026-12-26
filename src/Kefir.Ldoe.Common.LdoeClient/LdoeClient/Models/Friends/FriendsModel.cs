// PORTED_CLASS: LdoeClient.Models.Friends.FriendsModel
using System;
using System.Collections;
using System.Collections.Generic;
using Models.Entities;
using Models.Model.Friend;
using Models.Model.FriendRequests;
using Models.Model.Friends;
using Models.Model.Long;
using Models.Model.StringSetModel;

namespace LdoeClient.Models.Friends
{
    public class FriendsModel : BaseDictionaryModels<IFriend, IFriendModel>, IFriendsModel, IBaseUsersModel<IFriendModel>, IEnumerable<IFriendModel>, IEnumerable
    {
        private readonly IFriendDescription _friendDescription;
        private readonly IUserTempEntity _userTemp;

        // PORTED_RVA: 0x89a62a4
        // PORTED_RVA: 0x89a6340
        public event Action OnlineCountChanged;

        // PORTED_RVA: 0x89a74bc
        public bool FieldOnlineRefreshed => _userTemp.FriendsOnlineRefreshed.Value;

        // PORTED_RVA: 0x89a75d8
        public long FieldRefreshOnlineTs => _userTemp.FriendsRefreshOnlineTs.Value;

        // PORTED_RVA: 0x89a76f4
        public int OnlineCount => FieldOnline.Count;

        // PORTED_RVA: 0x89a6f34
        public IFriendRequests FieldReceiveRequests => _userTemp.FriendsReceivedRequests;

        // PORTED_RVA: 0x89a779c
        public int MaxFriends => _friendDescription.Limit;

        // PORTED_RVA: 0x89a783c
        public long ChatCooldown => FieldChatTs.Value;

        // PORTED_RVA: 0x89a798c
        public bool IsCanAddFriend => FieldSentRequests.Count + FieldReceiveRequests.Count + Count < MaxFriends;

        // PORTED_RVA: 0x89a7b98
        public bool HasMaxFriends => Count >= MaxFriends;

        // PORTED_RVA: 0x89a78e8
        private ILong FieldChatTs => _userTemp.ChatTs;

        // PORTED_RVA: 0x89a7af4
        public IFriendRequests FieldSentRequests => _userTemp.FriendsSentRequests;

        // PORTED_RVA: 0x89a7418
        private IStringSetModel FieldOnline => _userTemp.FriendsOnline;

        // PORTED_RVA: 0x89a63dc
        public FriendsModel(IFriendDescription friendDescription, IFriends friends, IUserTempEntity userTemp) : base(friends)
        {
            _friendDescription = friendDescription;
            _userTemp = userTemp;
        }

        // PORTED_RVA: 0x89a6464
        public void Whole()
        {
            Init();
        }

        // PORTED_RVA: 0x89a64ac
        protected override IFriendModel CreateModel(IFriend item, bool innerInit)
        {
            bool isOnline = !innerInit || IsOnline(item.Id);
            var model = new FriendModel(item, _userTemp.FriendsAvailableApartments, isOnline);
            model.AddListener();
            return model;
        }

        // PORTED_RVA: 0x89a6750
        protected override void RemoveModel(IFriendModel model)
        {
            model.RemoveListener();
        }

        // PORTED_RVA: 0x89a67f0
        protected override void InnerInit()
        {
            base.InnerInit();
            AddListeners();
        }

        // PORTED_RVA: 0x89a693c
        public override void Clear()
        {
            RemoveListeners();
            base.Clear();
        }

        // PORTED_RVA: 0x89a6a8c
        public bool IsSentRequested(string name, long index)
        {
            var requests = FieldReceiveRequests;
            foreach (var key in requests.Keys)
            {
                var request = requests[key];
                if (request.Name == name && request.Index == index)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x89a6fd8
        private void OnOnlineChanged(IStringSetModel model)
        {
            foreach (var friend in _taggedDictionary)
            {
                friend.SetOnline(model.Contains(friend.Id));
            }
            OnlineCountChanged?.Invoke();
        }

        // PORTED_RVA: 0x89a6840
        private void AddListeners()
        {
            FieldOnline.ModelChanged += OnOnlineChanged;
        }

        // PORTED_RVA: 0x89a698c
        private void RemoveListeners()
        {
            FieldOnline.ModelChanged -= OnOnlineChanged;
        }

        // PORTED_RVA: 0x89a669c
        public bool IsOnline(string friendId)
        {
            return FieldOnline.Contains(friendId);
        }
    }
}
