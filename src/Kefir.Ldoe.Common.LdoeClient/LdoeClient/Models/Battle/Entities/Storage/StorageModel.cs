// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Storage.StorageModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using Models.Entities;
using Models.Model.DescribedLong;
using Models.Model.RentalPlanDescription;
using Models.Model.RentedStorage;
using Models.Model.RentedStoragesSettingsDescription;

namespace LdoeClient.Models.Battle.Entities.Storage
{
    public class StorageModel : IStorageModel
    {
        private readonly List<BaseStorageInventoryModel> _storageInventories;
        private IStorageInventoryModel _selected;

        // PORTED_RVA: 0x8a4f670
        // PORTED_RVA: 0x8a4f720
        public event Action<IStorageInventoryModel> PlanActivated;

        // PORTED_RVA: 0x8a4f7d0
        // PORTED_RVA: 0x8a4f880
        public event Action<IStorageInventoryModel> PlanDeactivated;

        // PORTED_RVA: 0x8a4f930
        // PORTED_RVA: 0x8a4f9e0
        public event Action<IStorageInventoryModel> SelectedChanged;

        public IStorageOptionsModel StorageOptions { get; }
        public IEnumerable<IRentalPlanDescription> InactivePlans { get; }
        public IEnumerable<IRentalPlanDescription> ActivePlans { get; }

        // PORTED_RVA: 0x8a4fb24
        public IEnumerable<IStorageInventoryModel> Inventories => _storageInventories;

        // PORTED_RVA: 0x8a4fb2c
        public bool HasFreeInventories => _storageInventories.Any(IsInventoryFreeToSetPlan);

        // PORTED_RVA: 0x8a4fbc8
        // PORTED_RVA: 0x8a4fbd0
        public IStorageInventoryModel SelectedInventory
        {
            get => _selected;
            set
            {
                if (_selected != value)
                {
                    _selected = value;
                    SelectedChanged?.Invoke(_selected);
                }
            }
        }

        // PORTED_RVA: 0x8a4416c
        public StorageModel(
            IUpdater<IBattleCharacterEntity> updater,
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IRentalPlanDescription> rentalPlanDescriptions,
            IModels<IRentedStorage> rentedInventories,
            IInventoriesModel allInventories,
            INow now,
            IModels<IDescribedLong> longs,
            ITimers timers,
            IRentedStoragesSettingsDescription rentedStoragesSettings)
        {
            StorageOptions = new StorageOptionsModel();
            _storageInventories = new List<BaseStorageInventoryModel>
            {
                new PermanentStorageInventoryModel(allInventories.GetInventory("garage_box_0"), 1)
            };

            int index = 1;
            foreach (IRentedStorage rentedInventory in rentedInventories)
            {
                LongField expirationTs = new LongField(updater, longs[rentedInventory.Description.TsField.Id]);
                IInventoryModel inventory = allInventories.GetInventory(rentedInventory.Description.Inventory.Id);
                index++;
                _storageInventories.Add(new RentedStorageInventoryModel(
                    rentedInventory,
                    inventory,
                    now,
                    index,
                    expirationTs,
                    timers,
                    rentedStoragesSettings));
            }

            // PORTED_RVA: 0x8a4fc98
            InactivePlans = rentalPlanDescriptions.Except(rentedInventories.Select(storage => storage.Plan.Value));
            // PORTED_RVA: 0x8a4fdac
            // PORTED_RVA: 0x8a4fecc
            ActivePlans = rentedInventories
                .Where(rentedStorage => rentedStorage.Plan.Value != null)
                .Select(rentedStorage => rentedStorage.Plan.Value);
            _selected = _storageInventories[0];
        }

        // PORTED_RVA: 0x8a4fa98
        private void OnInventorySubscribed(IStorageInventoryModel inventory)
        {
            PlanActivated?.Invoke(inventory);
        }

        // PORTED_RVA: 0x8a4fab4
        private void OnInventoryUnsubscribed(IStorageInventoryModel inventory)
        {
            PlanDeactivated?.Invoke(inventory);
        }

        // PORTED_RVA: 0x8a472dc
        public void AddListeners()
        {
            foreach (BaseStorageInventoryModel storageInventory in _storageInventories)
            {
                storageInventory.AddListeners();
                storageInventory.Subscribed += OnInventorySubscribed;
                storageInventory.Unsubscribed += OnInventoryUnsubscribed;
            }
        }

        // PORTED_RVA: 0x8a482a4
        public void RemoveListeners()
        {
            foreach (BaseStorageInventoryModel storageInventory in _storageInventories)
            {
                storageInventory.RemoveListeners();
                storageInventory.Subscribed -= OnInventorySubscribed;
                storageInventory.Unsubscribed -= OnInventoryUnsubscribed;
            }
        }

        // PORTED_RVA: 0x8a4fad0
        private bool IsInventoryFreeToSetPlan(BaseStorageInventoryModel storageInventory)
        {
            return !storageInventory.HasPlan && !storageInventory.IsPermanent;
        }
    }
}
