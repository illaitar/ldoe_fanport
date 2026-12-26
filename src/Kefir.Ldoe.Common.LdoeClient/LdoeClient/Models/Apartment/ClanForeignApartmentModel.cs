// PORTED_CLASS: LdoeClient.Models.Apartment.ClanForeignApartmentModel
using System;
using Models.Model.ClanMember;

namespace LdoeClient.Models.Apartment
{
    public class ClanForeignApartmentModel : IForeignApartmentModel
    {
        private readonly IClanMember _member;

        // PORTED_RVA: 0x8a64c84
        // PORTED_RVA: 0x8a64d20
        public event Action PopularityChanged;

        // PORTED_RVA: 0x8a64dbc
        // PORTED_RVA: 0x8a64e58
        public event Action AvailableChanged;

        // PORTED_RVA: 0x8a652ac
        public int Popularity => _member.Popularity;

        // PORTED_RVA: 0x8a65350
        public bool IsVisitAvailable => _member.IsApartmentAvailable;

        // PORTED_RVA: 0x8a64ef4
        public ClanForeignApartmentModel(IClanMember member)
        {
            _member = member;
        }

        // PORTED_RVA: 0x8a64f24
        private void OnPopularityChanged(IClanMember member, int oldValue, int newValue)
        {
            PopularityChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a64f40
        private void OnAvailableChanged(IClanMember member, bool oldValue, bool newValue)
        {
            AvailableChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a64f5c
        public void AddListeners()
        {
            _member.PopularityChanged += OnPopularityChanged;
            _member.IsApartmentAvailableChanged += OnAvailableChanged;
        }

        // PORTED_RVA: 0x8a65104
        public void RemoveListeners()
        {
            _member.PopularityChanged -= OnPopularityChanged;
            _member.IsApartmentAvailableChanged -= OnAvailableChanged;
        }
    }
}
