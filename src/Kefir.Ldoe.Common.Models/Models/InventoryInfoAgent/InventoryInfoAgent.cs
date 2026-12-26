// PORTED_CLASS: Models.InventoryInfoAgent.InventoryInfoAgent
using Framework.Legacy.Core.Identified;
using Models.InventoryInfoController;
using Models.InventoryItemInfo;
using Models.Model.Inventory;
using Models.Model.InventoryItem;

namespace Models.InventoryInfoAgent
{
    public class InventoryInfoAgent : Identified, IInventoryInfoAgent, IIdentified
    {
        private readonly IInventory _inventory;
        private readonly IInventoryInfoController _inventoryInfoController;

        // PORTED_RVA: 0x8c10d7c
        public IInventoryInfoController InventoryInfoController => _inventoryInfoController;

        // PORTED_RVA: 0x8c10d38
        public InventoryInfoAgent(string id, IInventory inventory, IInventoryInfoController inventoryInfoController)
            : base(id)
        {
            _inventory = inventory;
            _inventoryInfoController = inventoryInfoController;
        }

        // PORTED_RVA: 0x8c10d84
        public bool CheckAdd(IInventoryItemDescription item, int amount)
        {
            int freeSlots = _inventoryInfoController.FreeSlotsCount;
            return CheckAddItem(item, amount, ref freeSlots);
        }

        // PORTED_RVA: 0x8c10e5c
        private bool CheckAddItem(IInventoryItemDescription item, int amount, ref int freeSlots)
        {
            IInventoryItemInfo itemInfo = _inventoryInfoController[item];
            int size = item.Size;
            int remaining = itemInfo.Amount - itemInfo.SlotsCount * size + amount;
            if (remaining > 0)
            {
                int neededSlots = remaining / size;
                if (remaining % size != 0)
                {
                    neededSlots++;
                }
                freeSlots -= neededSlots;
                if (freeSlots < 0)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8c110a8
        public bool CheckRemove(IInventoryItemDescription inventoryItemDescription, int amount)
        {
            return _inventoryInfoController[inventoryItemDescription].Amount >= amount;
        }
    }
}
