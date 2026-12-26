using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class NotStackToInventoryChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly IInventoryStacksChecker _stacksChecker;

        public NotStackToInventoryChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _stacksChecker = BuildTypedDescription<IInventoryStacksChecker>(descrNode.GetNode("stacks_checker"));
        }

        public bool Check(IInventory inventory)
        {
            return !_stacksChecker.Check(inventory);
        }
    }
}
