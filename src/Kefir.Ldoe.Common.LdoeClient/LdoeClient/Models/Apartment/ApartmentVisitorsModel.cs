// PORTED_CLASS: LdoeClient.Models.Apartment.ApartmentVisitorsModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;

namespace LdoeClient.Models.Apartment
{
    public class ApartmentVisitorsModel : IApartmentVisitorsModel
    {
        private readonly IField<int> _apartmentVisitors;

        // PORTED_RVA: 0x8a64644
        // PORTED_RVA: 0x8a646e0
        public event Action VisitorsCountChanged;

        // PORTED_RVA: 0x8a64be0
        public int Visitors => _apartmentVisitors.Value;

        // PORTED_RVA: 0x8a6477c
        public ApartmentVisitorsModel(IUpdater<IUserTempEntity> updater)
        {
            _apartmentVisitors = new IntField(updater, updater.Entity.ApartmentVisitors);
        }

        // PORTED_RVA: 0x8a648f4
        private void OnValueChanged(string entityId, int oldValue, int newValue)
        {
            VisitorsCountChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a64910
        public void AddListeners()
        {
            _apartmentVisitors.AddListener();
            _apartmentVisitors.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8a64a74
        public void RemoveListeners()
        {
            _apartmentVisitors.RemoveListener();
            _apartmentVisitors.ValueChanged -= OnValueChanged;
        }
    }
}
