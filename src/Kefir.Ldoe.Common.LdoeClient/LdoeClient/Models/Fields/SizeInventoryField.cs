// PORTED_CLASS: LdoeClient.Models.Fields.SizeInventoryField
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Inventory;
using Models.Model.Slot;

namespace LdoeClient.Models.Fields
{
    public class SizeInventoryField : IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly ISizeInventory _inventory;
        private readonly List<IReadOnlySlot> _slotAdded = new List<IReadOnlySlot>();
        private readonly List<IReadOnlySlot> _slotRemoved = new List<IReadOnlySlot>();
        private bool _isSizeChanged;
        private int _oldSize;

        // PORTED_RVA: 0x89aecdc
        // PORTED_RVA: 0x89aed78
        public event SizeChangedHandler SizeChanged;

        // PORTED_RVA: 0x89aee14
        // PORTED_RVA: 0x89aeeb0
        public event SlotAddedHandler SlotAdded;

        // PORTED_RVA: 0x89aef4c
        // PORTED_RVA: 0x89aefe8
        public event SlotRemovedHandler SlotRemoved;

        // PORTED_RVA: 0x89af084
        public SizeInventoryField(IUpdater<IEntity> updater, ISizeInventory inventory)
        {
            _updater = updater;
            _inventory = inventory;
        }

        // PORTED_RVA: 0x89af160
        private void OnUpdated(long ts)
        {
            foreach (var slot in _slotRemoved)
            {
                SlotRemoved?.Invoke(_inventory, slot);
            }
            if (_isSizeChanged && _oldSize != _inventory.Size)
            {
                SizeChanged?.Invoke(_oldSize, _inventory.Size);
            }
            foreach (var slot in _slotAdded)
            {
                SlotAdded?.Invoke(_inventory, slot);
            }
            Clear();
        }

        // PORTED_RVA: 0x89af52c
        private void OnInventorySizeChanged(int oldsize, int newsize)
        {
            if (!_isSizeChanged)
            {
                _oldSize = oldsize;
                _isSizeChanged = true;
            }
        }

        // PORTED_RVA: 0x89af548
        private void OnSlotAdded(IInventory inventory, IReadOnlySlot slot)
        {
            _slotAdded.Add(slot);
        }

        // PORTED_RVA: 0x89af5f4
        private void OnSlotRemoved(IInventory inventory, IReadOnlySlot slot)
        {
            _slotRemoved.Add(slot);
        }

        // PORTED_RVA: 0x89af6a0
        public void AddListener()
        {
            _updater.Updated += OnUpdated;
            _inventory.SizeChanged += OnInventorySizeChanged;
            _inventory.SlotAdded += OnSlotAdded;
            _inventory.SlotRemoved += OnSlotRemoved;
        }

        // PORTED_RVA: 0x89af9a8
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _inventory.SizeChanged -= OnInventorySizeChanged;
            _inventory.SlotAdded -= OnSlotAdded;
            _inventory.SlotRemoved -= OnSlotRemoved;
        }

        // PORTED_RVA: 0x89af494
        public void Clear()
        {
            _slotAdded.Clear();
            _slotRemoved.Clear();
            _isSizeChanged = false;
        }
    }
}
