// PORTED_CLASS: Assets.Client.Models.InventoryModels.InventoriesCheckers.StacksCheckers.ContainsIdInventoryChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Client.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    internal class ContainsIdInventoryChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _items;

        // PORTED_RVA: 0x53cf6f4
        public ContainsIdInventoryChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _items = descrNode.GetHashSet<string>("items");
        }

        // PORTED_RVA: 0x53cf794
        public bool Check(IInventory inventory)
        {
            return _items.Any(inventory.Contains);
        }
    }
}
