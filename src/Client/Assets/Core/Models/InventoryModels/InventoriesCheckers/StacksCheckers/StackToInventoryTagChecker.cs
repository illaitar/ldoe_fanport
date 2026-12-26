using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class StackToInventoryTagChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _inventoryTags;
        private readonly bool _include;

        public StackToInventoryTagChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _inventoryTags = descrNode.GetHashSetString("tags");
            _include = descrNode.GetBool("include", true);
        }

        public bool Check(IInventory inventory)
        {
            return _include == inventory.Description.Tags.ContainsAny(_inventoryTags);
        }
    }
}
