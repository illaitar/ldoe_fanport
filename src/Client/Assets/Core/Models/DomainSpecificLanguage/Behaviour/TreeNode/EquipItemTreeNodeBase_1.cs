// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EquipItemTreeNodeBase`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class EquipItemTreeNodeBase<TDescription> : BehaviourTreeNode<TDescription> where TDescription : class, IBehaviourTreeNodeDescription
    {
        // PORTED_RVA: 0x6b3d3ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            IInventoryStack item = GetItem(behaviourOwner.Inventories);
            if (item == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            InventoryStackDescription descr = item.GetDescription();
            foreach (IInventory inventoryPart in behaviourOwner.Equip.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (cell is EquipInventoryCell equipCell && descr.Tags.Contains(equipCell.Tag))
                    {
                        behaviourOwner.Inventories.RemoveStack(item);
                        if (!equipCell.IsEmpty())
                        {
                            IInventoryStack currentStack = equipCell.Stack;
                            if (behaviourOwner.Inventories.CheckAddStack(currentStack))
                            {
                                behaviourOwner.Inventories.Add(currentStack);
                            }
                        }

                        equipCell.Add(item);
                        return EBehaviourTreeNodeResult.SUCCESS;
                    }
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        protected abstract IInventoryStack GetItem(IInventories behaviourOwnerInventories);

        // PORTED_RVA: 0x6b3da5c
        protected EquipItemTreeNodeBase()
        {
        }
    }
}
