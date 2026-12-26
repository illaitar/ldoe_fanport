// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EquipTagItemTreeNode
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class EquipTagItemTreeNode : EquipItemTreeNodeBase<EquipTagItemTreeNodeDescription>
    {
        // PORTED_RVA: 0x468903c
        protected override IInventoryStack GetItem(IInventories inventories)
        {
            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.ContainsAny(_description.Tags) && cell.Stack.GetAmount() > 0)
                    {
                        return cell.Stack;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x46896ac
        public EquipTagItemTreeNode()
        {
        }
    }
}
