// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PutTreeNode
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
    public class PutTreeNode : BehaviourTreeNode<PutTreeNodeDescription>
    {
        // PORTED_RVA: 0x469afac
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            IInventories ownerInventories = behaviourOwner.Inventories;
            List<KeyValuePair<IInventoryCell, int>> cells = GetInventoryCells(ownerInventories);
            LootObjectRaidTarget target = behaviourOwner.GetTarget<LootObjectRaidTarget>(TargetType.Put);
            while (cells.Count > 0)
            {
                if (target.Inventories.CheckIsInventoryFull())
                {
                    break;
                }

                KeyValuePair<IInventoryCell, int> pair = cells[0];
                if (target.Inventories.CheckAddStack(pair.Key.Stack))
                {
                    if (target.Inventories.Add(pair.Key.Stack).Result)
                    {
                        ownerInventories.RemoveStack(pair.Key.InventoryIndex, pair.Value);
                    }
                }

                cells.RemoveAt(0);
            }

            behaviourOwner.ClearTarget(TargetType.Put);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469b53c
        private List<KeyValuePair<IInventoryCell, int>> GetInventoryCells(IInventories inventories)
        {
            List<KeyValuePair<IInventoryCell, int>> result = new List<KeyValuePair<IInventoryCell, int>>();
            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        if (_description.Items.Count != 0 && !_description.Items.Contains(cell.Stack.Id))
                        {
                            continue;
                        }

                        result.Add(new KeyValuePair<IInventoryCell, int>(cell, inventoryPart.Cells.IndexOf(cell)));
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x469bbd0
        public PutTreeNode()
        {
        }
    }
}
