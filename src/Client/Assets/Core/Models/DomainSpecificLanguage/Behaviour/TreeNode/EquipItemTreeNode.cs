// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EquipItemTreeNode
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class EquipItemTreeNode : EquipItemTreeNodeBase<EquipItemTreeNodeDescription>
    {
        // PORTED_RVA: 0x46888e8
        protected override IInventoryStack GetItem(IInventories behaviourOwnerInventories)
        {
            foreach (IInventory inventoryPart in behaviourOwnerInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == _description.Stack && cell.Stack.GetAmount() > 0)
                    {
                        return cell.Stack;
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4688f40
        public EquipItemTreeNode()
        {
        }
    }
}
