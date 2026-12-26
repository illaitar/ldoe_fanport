// PORTED_CLASS: LdoeClient.Models.Apartment.DormitoryForeignApartmentModel
using System;
using Models.Model.DormitoryMember;

namespace LdoeClient.Models.Apartment
{
    public class DormitoryForeignApartmentModel : IForeignApartmentModel
    {
        private readonly IDormitoryMember _member;

        // PORTED_RVA: 0x8a653f4
        // PORTED_RVA: 0x8a65490
        public event Action PopularityChanged;

        // PORTED_RVA: 0x8a6552c
        // PORTED_RVA: 0x8a655c8
        public event Action AvailableChanged;

        // PORTED_RVA: 0x8a65a1c
        public int Popularity => _member.Popularity;

        // PORTED_RVA: 0x8a65ac0
        public bool IsVisitAvailable => _member.IsApartmentAvailable;

        // PORTED_RVA: 0x8a65664
        public DormitoryForeignApartmentModel(IDormitoryMember member)
        {
            _member = member;
        }

        // PORTED_RVA: 0x8a65694
        private void OnPopularityChanged(IDormitoryMember member, int oldValue, int newValue)
        {
            PopularityChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a656b0
        private void OnAvailableChanged(IDormitoryMember member, bool oldValue, bool newValue)
        {
            AvailableChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a656cc
        public void AddListeners()
        {
            _member.PopularityChanged += OnPopularityChanged;
            _member.IsApartmentAvailableChanged += OnAvailableChanged;
        }

        // PORTED_RVA: 0x8a65874
        public void RemoveListeners()
        {
            _member.PopularityChanged -= OnPopularityChanged;
            _member.IsApartmentAvailableChanged -= OnAvailableChanged;
        }
    }
}
