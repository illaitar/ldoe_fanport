// PORTED_CLASS: LdoeClient.Models.Friends.FriendModel
using System;
using LdoeClient.Models.Apartment;
using LdoeClient.Models.Fields.Base;
using Models.Model.Friend;
using Models.Model.StringSetModel;

namespace LdoeClient.Models.Friends
{
    public class FriendModel : IFriendModel, IApartmentTaggedModel, IOnlineTaggedModel, ITaggedModel, IListener
    {
        private readonly IClientTagModel _tagModel;
        private readonly FriendForeignApartmentModel _foreignApartment;
        private readonly IFriend _friend;
        private bool _isOnline;

        // PORTED_RVA: 0x89a5e3c
        // PORTED_RVA: 0x89a5ed8
        public event Action OnlineChanged;

        // PORTED_RVA: 0x89a6088
        public string Id => _friend.Id;

        // PORTED_RVA: 0x89a6128
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x89a6130
        public IForeignApartmentModel ForeignApartmentModel => _foreignApartment;

        // PORTED_RVA: 0x89a6138
        public bool IsOnline => _isOnline;

        // PORTED_RVA: 0x89a5f74
        public FriendModel(IFriend friend, IStringSetModel availableFriendApartments, bool isOnline)
        {
            _friend = friend;
            _isOnline = isOnline;
            _foreignApartment = new FriendForeignApartmentModel(friend, availableFriendApartments);
            _tagModel = new TagModel(friend);
        }

        // PORTED_RVA: 0x89a6058
        public void SetOnline(bool isOnline)
        {
            if (_isOnline != isOnline)
            {
                _isOnline = isOnline;
                OnlineChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89a6140
        public void AddListener()
        {
            _tagModel.AddListener();
            _foreignApartment.AddListeners();
        }

        // PORTED_RVA: 0x89a61f0
        public void RemoveListener()
        {
            _tagModel.RemoveListener();
            _foreignApartment.RemoveListeners();
        }
    }
}
