// PORTED_CLASS: LdoeClient.Models.Battle.RentingOut.StorageTenantsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using Models.Model.RentedOutStorage;
using Models.Model.StorageTenant;

namespace LdoeClient.Models.Battle.RentingOut
{
    public class StorageTenantsModel : IStorageTenantsModel
    {
        private readonly IRentedOutStorage _storage;
        private readonly IDictionary<IStorageTenant, StorageTenantModel> _tenants;

        // PORTED_RVA: 0x8a2ebd0
        // PORTED_RVA: 0x8a2ec80
        public event Action<IStorageTenantModel> TenantAdded;

        // PORTED_RVA: 0x8a2ed30
        // PORTED_RVA: 0x8a2ede0
        public event Action<IStorageTenantModel> TenantRemoved;

        // PORTED_RVA: 0x8a2f174
        public IEnumerable<IStorageTenantModel> Tenants => _tenants.Values;

        // PORTED_RVA: 0x8a2f218
        public int TenantsCount => _storage.Tenants.Count;

        // PORTED_RVA: 0x8a2d2c8
        public StorageTenantsModel(IRentedOutStorage storage)
        {
            _storage = storage;
            _tenants = new Dictionary<IStorageTenant, StorageTenantModel>(storage.Description.GradesCount);
        }

        // PORTED_RVA: 0x8a2ee90
        private void AddTenant(IStorageTenant item)
        {
            StorageTenantModel model = new StorageTenantModel(item, _storage.Description);
            _tenants.Add(item, model);
            TenantAdded?.Invoke(model);
        }

        // PORTED_RVA: 0x8a2f01c
        private void RemoveTenant(IStorageTenant item)
        {
            StorageTenantModel model = _tenants[item];
            _tenants.Remove(item);
            TenantRemoved?.Invoke(model);
        }

        // PORTED_RVA: 0x8a2f164
        private void OnAdded(ICollectionModel<IStorageTenant> model, IStorageTenant item)
        {
            AddTenant(item);
        }

        // PORTED_RVA: 0x8a2f16c
        private void OnRemoved(ICollectionModel<IStorageTenant> model, IStorageTenant item)
        {
            RemoveTenant(item);
        }

        // PORTED_RVA: 0x8a2d574
        public void AddListeners()
        {
            _storage.Tenants.Added += OnAdded;
            _storage.Tenants.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x8a2d8e8
        public void RemoveListeners()
        {
            _storage.Tenants.Added -= OnAdded;
            _storage.Tenants.Removed -= OnRemoved;
        }
    }
}
