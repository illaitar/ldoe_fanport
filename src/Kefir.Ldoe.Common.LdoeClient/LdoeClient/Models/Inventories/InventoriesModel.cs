// PORTED_CLASS: LdoeClient.Models.Inventories.InventoriesModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Model.Business;
using Models.Model.Inventory;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.Inventories
{
    public class InventoriesModel : IInventoriesModel
    {
        private readonly IDictionary<string, IInventoryModel> _inventories = new Dictionary<string, IInventoryModel>();
        private readonly IDictionary<string, int> _inventoriesExternalSlotsChanges = new Dictionary<string, int>();

        // PORTED_RVA: 0x8986328
        public InventoriesModel(
            string entityId,
            IUpdater<IEntity> updater,
            IEnumerable<IInventory> inventories,
            LogChannel logChannel,
            IBusinessGradeChecker businessGradeChecker)
        {
            foreach (var inventory in inventories)
            {
                string type = inventory.Description.Type;
                IInventoryModel model;
                if (type == "size")
                {
                    model = new SizeInventoryModel(entityId, updater, (ISizeInventory)inventory, logChannel, businessGradeChecker);
                }
                else if (type == "slots")
                {
                    model = new SlotsInventoryModel(entityId, updater, (ISlotsInventory)inventory, logChannel, businessGradeChecker);
                }
                else
                {
                    model = null;
                }

                _inventories.Add(inventory.Id, model);
            }
        }

        // PORTED_RVA: 0x8986b3c
        public void Init()
        {
            foreach (var inventory in _inventories.Values)
            {
                inventory.Init();
            }
        }

        // PORTED_RVA: 0x8986ec4
        public bool CheckExtendedMove(IInventoryModel fromInventory, ISlotModel fromSlot, IInventoryModel toInventory, ISlotModel toSlot)
        {
            bool fromEmpty = fromSlot.IsEmpty();
            toSlot.IsEmpty();
            bool canTake = fromInventory.CheckTake() && !fromSlot.IsPredicted && !fromEmpty;
            bool canPut = toInventory.CheckPut() && !toSlot.IsPredicted;
            if (!canTake || !canPut)
            {
                return false;
            }

            if (fromSlot.SlotDescription.IsActive == toSlot.SlotDescription.IsActive)
            {
                return true;
            }

            return CheckInventoriesExtendedSlots(fromInventory, fromSlot, toInventory, toSlot);
        }

        // PORTED_RVA: 0x8987398
        private bool CheckInventoriesExtendedSlots(IInventoryModel fromInventory, ISlotModel fromSlot, IInventoryModel toInventory, ISlotModel toSlot)
        {
            foreach (var (inventoryId, delta) in GetInventoriesExtendedSlotsChanges(fromSlot, toSlot))
            {
                IInventoryModel inventory = GetInventory(inventoryId);
                int newSize = inventory.Size + delta;
                if (inventoryId == fromInventory.Id && !CheckMoveToExtendedSlot(newSize, toSlot, fromSlot.Id))
                {
                    return false;
                }

                if (inventoryId == toInventory.Id && !CheckMoveToExtendedSlot(newSize, fromSlot, toSlot.Id))
                {
                    return false;
                }

                if (!IsInventoryExtendedSlotsEmpty(inventory, newSize))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x898794c
        private IEnumerable<(string, int)> GetInventoriesExtendedSlotsChanges(ISlotModel fromSlot, ISlotModel toSlot)
        {
            _inventoriesExternalSlotsChanges.Clear();
            bool isFromActive = fromSlot.SlotDescription.IsActive;
            IInventoryItemDescription fromItem = fromSlot.ItemDescription;
            IInventoryItemDescription toItem = toSlot.IsEmpty() ? null : toSlot.ItemDescription;

            if (fromItem.IsExtendInventory)
            {
                int count = fromItem.AdditionalSlotsCount;
                string invId = fromItem.AdditionalSlotsInventory;
                _inventoriesExternalSlotsChanges.Add(invId, isFromActive ? -count : count);
            }

            if (toItem != null && toItem.IsExtendInventory)
            {
                int count = toItem.AdditionalSlotsCount;
                string invId = toItem.AdditionalSlotsInventory;
                int delta = isFromActive ? count : -count;
                if (_inventoriesExternalSlotsChanges.ContainsKey(invId))
                {
                    _inventoriesExternalSlotsChanges[invId] += delta;
                }
                else
                {
                    _inventoriesExternalSlotsChanges.Add(invId, delta);
                }
            }

            return _inventoriesExternalSlotsChanges
                .Where(pair => pair.Value != 0)
                .Select(pair => (pair.Key, pair.Value));
        }

        // PORTED_RVA: 0x89882cc
        private bool CheckMoveToExtendedSlot(int newInventorySize, ISlotModel fromSlot, string toSlotId)
        {
            if (fromSlot.IsEmpty())
            {
                return true;
            }

            return Convert.ToInt32(toSlotId) < newInventorySize;
        }

        // PORTED_RVA: 0x8988694
        public bool CheckUnsetSlot(IInventoryModel inventory, string slotId)
        {
            ISlotModel slot = inventory.GetSlot(slotId);
            if (!inventory.CheckTake() || slot.IsPredicted || slot.IsEmpty())
            {
                return false;
            }

            return IsExtendedSlotsEmpty(slot);
        }

        // PORTED_RVA: 0x89888a4
        private bool IsExtendedSlotsEmpty(ISlotModel slot)
        {
            if (!slot.SlotDescription.IsActive)
            {
                return true;
            }

            if (!slot.ItemDescription.IsExtendInventory)
            {
                return true;
            }

            IInventoryModel inventory = GetInventory(slot.ItemDescription.AdditionalSlotsInventory);
            return IsInventoryExtendedSlotsEmpty(inventory, inventory.Size - slot.ItemDescription.AdditionalSlotsCount);
        }

        // PORTED_RVA: 0x89883c4
        private bool IsInventoryExtendedSlotsEmpty(IInventoryModel inventory, int newSize)
        {
            var sizeInventory = (ISizeInventoryModel)inventory;
            if (!sizeInventory.IsConsistencySize)
            {
                return false;
            }

            for (int i = newSize; i < sizeInventory.Size; i++)
            {
                ISlotModel slot = sizeInventory.GetSlot(i.ToString());
                if (!slot.IsEmpty() || slot.IsPredicted)
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x8988cc8
        public int GetAmount(IInventoryItemDescription item, List<string> inventories)
        {
            int total = 0;
            foreach (var id in inventories)
            {
                total += GetInventory(id).GetAmount(item);
            }

            return total;
        }

        // PORTED_RVA: 0x8988224
        public IInventoryModel GetInventory(string id)
        {
            return _inventories[id];
        }

        // PORTED_RVA: 0x8988e98
        public void Dispose()
        {
            foreach (var inventory in _inventories.Values)
            {
                inventory.Dispose();
            }
        }
    }
}
