// PORTED_CLASS: Models.InventoryInfoController.InventoryInfoController
using System;
using System.Collections.Generic;
using Models.InventoryItemInfo;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using Models.Model.Slot;

namespace Models.InventoryInfoController
{
    public class InventoryInfoController : IInventoryInfoController
    {
        private readonly ISizeInventory _inventory;
        private readonly IDictionary<IInventoryItemDescription, IInventoryItemInfo> _itemInfos = new Dictionary<IInventoryItemDescription, IInventoryItemInfo>();
        private readonly SortedSet<int> _freeSlots = new SortedSet<int>();

        // PORTED_RVA: 0x8c0eb9c
        // PORTED_RVA: 0x8c0ec38
        public event InventoryInfoChangedHandler Changed;

        // PORTED_RVA: 0x8c10ce4
        public int FreeSlotsCount => _freeSlots.Count;

        // PORTED_RVA: 0x8c10d34
        public IInventoryItemInfo this[IInventoryItemDescription inventoryItemDescription] => GetInfo(inventoryItemDescription);

        // PORTED_RVA: 0x8c0ecd4
        public InventoryInfoController(ISizeInventory inventory)
        {
            _inventory = inventory;
        }

        // PORTED_RVA: 0x8c0edc4
        public void Activate()
        {
            foreach (string key in _inventory.Keys)
            {
                if (_inventory.IsEmpty(key))
                {
                    _freeSlots.Add(ToInt(key));
                }
                else
                {
                    IReadOnlyInventoryItem slot = _inventory.GetSlot(key);
                    IInventoryItemInfo info = GetInfo(slot.ItemDescription);
                    info.ChangeAmount(slot.Amount);
                    info.AddSlot(key);
                    AttachSlot(slot);
                }
            }
            _inventory.SlotAdded += OnSlotAdded;
            _inventory.SlotRemoved += OnSlotRemoved;
            _inventory.SizeChanged += OnSizeChanged;
        }

        // PORTED_RVA: 0x8c0f950
        public void Deactivate()
        {
            foreach (string key in _inventory.Keys)
            {
                if (!_inventory.IsEmpty(key))
                {
                    DetachSlot(_inventory.GetSlot(key));
                }
            }
            _inventory.SlotAdded -= OnSlotAdded;
            _inventory.SlotRemoved -= OnSlotRemoved;
            _inventory.SizeChanged -= OnSizeChanged;
            _itemInfos.Clear();
            _freeSlots.Clear();
        }

        // PORTED_RVA: 0x8c100ec
        private void OnSizeChanged(int oldSize, int newSize)
        {
            if (oldSize < newSize)
            {
                for (int i = oldSize; i < newSize; i++)
                {
                    if (_inventory.IsEmpty(ToString(i)))
                    {
                        _freeSlots.Add(i);
                    }
                }
            }
            else if (newSize < oldSize)
            {
                for (int j = newSize; j < oldSize; j++)
                {
                    _freeSlots.Remove(j);
                }
            }
        }

        // PORTED_RVA: 0x8c10290
        private void OnSlotAdded(IInventory inventory, IReadOnlySlot slot)
        {
            _freeSlots.Remove(ToInt(slot.Id));
            IInventoryItemInfo info = GetInfo(slot.ItemDescription);
            info.ChangeAmount(slot.Amount);
            info.AddSlot(slot.Id);
            AttachSlot(slot);
            CallChanged();
        }

        // PORTED_RVA: 0x8c105e4
        private void OnSlotRemoved(IInventory inventory, IReadOnlySlot slot)
        {
            _freeSlots.Add(ToInt(slot.Id));
            IInventoryItemInfo info = GetInfo(slot.ItemDescription);
            info.ChangeAmount(-slot.Amount);
            info.RemoveSlot(slot.Id);
            DetachSlot(slot);
            CallChanged();
        }

        // PORTED_RVA: 0x8c0f85c
        private void AttachSlot(IReadOnlyInventoryItem inventoryItem)
        {
            inventoryItem.ItemChanged += OnItemChanged;
        }

        // PORTED_RVA: 0x8c0fff8
        private void DetachSlot(IReadOnlyInventoryItem inventoryItem)
        {
            inventoryItem.ItemChanged -= OnItemChanged;
        }

        // PORTED_RVA: 0x8c10918
        private void OnItemChanged(IInventoryItem model, IInventoryItemDescription oldItem, int oldAmount, IInventoryItemDescription newItem, int newAmount)
        {
            if (oldItem == newItem && newAmount == oldAmount)
            {
                return;
            }
            if (oldItem != null && oldItem == newItem)
            {
                GetInfo(oldItem).ChangeAmount(newAmount - oldAmount);
            }
            else
            {
                if (oldItem != null)
                {
                    IInventoryItemInfo oldInfo = GetInfo(oldItem);
                    oldInfo.ChangeAmount(-oldAmount);
                    oldInfo.RemoveSlot(model.Id);
                }
                if (newItem != null)
                {
                    IInventoryItemInfo newInfo = GetInfo(newItem);
                    newInfo.ChangeAmount(newAmount);
                    newInfo.AddSlot(model.Id);
                }
            }
            CallChanged();
        }

        // PORTED_RVA: 0x8c0f678
        private IInventoryItemInfo GetInfo(IInventoryItemDescription inventoryItemDescription)
        {
            if (!_itemInfos.TryGetValue(inventoryItemDescription, out IInventoryItemInfo info))
            {
                info = new InventoryItemInfo.InventoryItemInfo(inventoryItemDescription.Id, inventoryItemDescription);
                _itemInfos.Add(inventoryItemDescription, info);
            }
            return info;
        }

        // PORTED_RVA: 0x8c0f620
        private int ToInt(string value)
        {
            return Convert.ToInt32(value);
        }

        // PORTED_RVA: 0x8c10238
        private string ToString(int value)
        {
            return Convert.ToString(value);
        }

        // PORTED_RVA: 0x8c105c4
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
