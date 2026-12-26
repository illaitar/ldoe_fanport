// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseTaggedItemTreeNode
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseTaggedItemTreeNode : UseItemTreeNodeBase<UseTaggedItemTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a50b4
        protected override IInventoryStack GetItem(IInventories inventories)
        {
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetAmount() > 0 && cell.Stack.GetDescription().Tags.ContainsAny(_description.Tags))
                    {
                        return cell.Stack;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x46a5724
        public UseTaggedItemTreeNode()
        {
        }
    }
}
