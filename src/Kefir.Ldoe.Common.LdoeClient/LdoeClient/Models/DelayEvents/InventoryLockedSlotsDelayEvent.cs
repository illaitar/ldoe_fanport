// PORTED_CLASS: LdoeClient.Models.DelayEvents.InventoryLockedSlotsDelayEvent
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using Models.Model.Inventory;

namespace LdoeClient.Models.DelayEvents
{
    public class InventoryLockedSlotsDelayEvent
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IInventory _inventory;
        private bool _isDirty;

        // PORTED_RVA: 0x89bc364
        // PORTED_RVA: 0x89bc400
        public event Action Changed;

        // PORTED_RVA: 0x89bc49c
        public InventoryLockedSlotsDelayEvent(IUpdater<IEntity> updater, IInventory inventory)
        {
            _updater = updater;
            _inventory = inventory;
        }

        // PORTED_RVA: 0x89bc4e0
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _inventory.LockedSlotsChanged += OnLockedSlotsChanged;
        }

        // PORTED_RVA: 0x89bc690
        private void OnLockedSlotsChanged()
        {
            _isDirty = true;
        }

        // PORTED_RVA: 0x89bc69c
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                Changed?.Invoke();
                _isDirty = false;
            }
        }

        // PORTED_RVA: 0x89bc6d0
        public void RemoveListeners()
        {
            _updater.Updated -= OnUpdated;
            _inventory.LockedSlotsChanged -= OnLockedSlotsChanged;
        }
    }
}
