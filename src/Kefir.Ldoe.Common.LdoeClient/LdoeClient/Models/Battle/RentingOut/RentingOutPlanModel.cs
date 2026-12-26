// PORTED_CLASS: LdoeClient.Models.Battle.RentingOut.RentingOutPlanModel
using System;
using Models.Model.RentalPlanDescription;
using Models.Model.RentedOutStorage;

namespace LdoeClient.Models.Battle.RentingOut
{
    public class RentingOutPlanModel : IRentingOutPlanModel
    {
        private readonly IRentedOutStorage _storage;
        private readonly StorageTenantsModel _tenants;

        // PORTED_RVA: 0x8a2d108
        // PORTED_RVA: 0x8a2d1a4
        public event Action CapacityChanged;

        // PORTED_RVA: 0x8a2db60
        public IRentalPlanDescription Description => _storage.Description;

        // PORTED_RVA: 0x8a2dc00
        public IStorageTenantsModel Tenants => _tenants;

        // PORTED_RVA: 0x8a2dc08
        public int Capacity => _storage.Count;

        // PORTED_RVA: 0x8a2d240
        public RentingOutPlanModel(IRentedOutStorage storage)
        {
            _storage = storage;
            _tenants = new StorageTenantsModel(storage);
        }

        // PORTED_RVA: 0x8a2d45c
        private void OnCountChanged(IRentedOutStorage storage, int oldValue, int newValue)
        {
            CapacityChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a2d478
        public void AddListeners()
        {
            _storage.CountChanged += OnCountChanged;
            _tenants.AddListeners();
        }

        // PORTED_RVA: 0x8a2d7e8
        public void RemoveListeners()
        {
            _storage.CountChanged -= OnCountChanged;
            _tenants.RemoveListeners();
        }
    }
}
