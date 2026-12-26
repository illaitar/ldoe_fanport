using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class StackToInventoryChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _inventoryIds;

        public StackToInventoryChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _inventoryIds = descrNode.GetHashSet<string>("inventories");
        }

        public bool Check(IInventory inventory)
        {
            return _inventoryIds.Contains(inventory.Id);
        }
    }
}
