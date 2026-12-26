// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseItemTreeNode
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseItemTreeNode : UseItemTreeNodeBase<UseItemTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a4960
        protected override IInventoryStack GetItem(IInventories inventories)
        {
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == _description.Item && cell.Stack.GetAmount() > 0)
                    {
                        return cell.Stack;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x46a4fb8
        public UseItemTreeNode()
        {
        }
    }
}
