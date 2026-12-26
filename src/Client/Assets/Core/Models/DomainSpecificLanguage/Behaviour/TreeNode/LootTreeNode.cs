// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LootTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LootTreeNode : BehaviourTreeNode<LootTreeNodeDescription>
    {
        // PORTED_RVA: 0x46965d4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            IRaidTarget target = behaviourOwner.GetTarget<IRaidTarget>(TargetType.Loot);
            target.SetRaided(player, location);

            IInventories ownerInventories = behaviourOwner.Inventories;
            List<IInventoryCell> cells = new List<IInventoryCell>();
            foreach (IInventoryCell cell in GetInventoryCells(target.Inventories))
            {
                if (_description.CheckAllowToLoot(cell.Stack))
                {
                    cells.Add(cell);
                }
            }

            cells.Sort(CostSort);
            for (int i = 0; i < _description.Amount && cells.Count > 0; i++)
            {
                if (ownerInventories.CheckIsInventoryFull())
                {
                    break;
                }

                IInventoryCell cell = cells[0];
                if (!cell.IsEmpty() && ownerInventories.CheckAddStack(cell.Stack))
                {
                    if (ownerInventories.Add(cell.Stack).Result)
                    {
                        cell.Clear();
                    }
                }

                cells.RemoveAt(0);
            }

            location.RaidObjects[TargetType.Loot].Remove(target);
            behaviourOwner.ClearTarget(TargetType.Loot);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4696ee0
        public HashSet<IInventoryCell> GetInventoryCells(IInventories inventories)
        {
            HashSet<IInventoryCell> result = new HashSet<IInventoryCell>();
            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        result.Add(cell);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4697400
        private int CostSort(IInventoryCell x, IInventoryCell y)
        {
            float xCost = x.Stack.GetCost();
            float yCost = y.Stack.GetCost();
            if (xCost > yCost)
            {
                return -1;
            }

            return xCost < yCost ? 1 : 0;
        }

        // PORTED_RVA: 0x4697604
        public LootTreeNode()
        {
        }
    }
}
