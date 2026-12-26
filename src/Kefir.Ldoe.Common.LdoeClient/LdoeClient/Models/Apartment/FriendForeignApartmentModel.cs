// PORTED_CLASS: LdoeClient.Models.Apartment.FriendForeignApartmentModel
using System;
using Models.Model.Friend;
using Models.Model.StringSetModel;

namespace LdoeClient.Models.Apartment
{
    public class FriendForeignApartmentModel : IForeignApartmentModel
    {
        private readonly IFriend _friend;
        private readonly IStringSetModel _availableFriendApartments;
        private bool _isApartmentAvailable;

        // PORTED_RVA: 0x8a65b64
        // PORTED_RVA: 0x8a65c00
        public event Action PopularityChanged;

        // PORTED_RVA: 0x8a65c9c
        // PORTED_RVA: 0x8a65d38
        public event Action AvailableChanged;

        // PORTED_RVA: 0x8a662ec
        public int Popularity => _friend.Popularity;

        // PORTED_RVA: 0x8a66390
        public bool IsVisitAvailable => _isApartmentAvailable;

        // PORTED_RVA: 0x8a65dd4
        public FriendForeignApartmentModel(IFriend friend, IStringSetModel availableFriendApartments)
        {
            _friend = friend;
            _availableFriendApartments = availableFriendApartments;
        }

        // PORTED_RVA: 0x8a65e18
        private void OnPopularityChanged(IFriend friend, int oldValue, int newValue)
        {
            PopularityChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a65e34
        private void OnAvailableFriendApartmentsModelChanged(IStringSetModel model)
        {
            bool isApartmentAvailable = _availableFriendApartments.Contains(_friend.Id);
            if (_isApartmentAvailable != isApartmentAvailable)
            {
                _isApartmentAvailable = isApartmentAvailable;
                AvailableChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a65f8c
        public void AddListeners()
        {
            _friend.PopularityChanged += OnPopularityChanged;
            _availableFriendApartments.ModelChanged += OnAvailableFriendApartmentsModelChanged;
        }

        // PORTED_RVA: 0x8a66138
        public void RemoveListeners()
        {
            _friend.PopularityChanged -= OnPopularityChanged;
            _availableFriendApartments.ModelChanged -= OnAvailableFriendApartmentsModelChanged;
        }
    }
}
