// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryRequirementBase
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class InventoryRequirementBase : Requirement
    {
        protected readonly string _rewardStack;
        protected readonly int _rewardStackAmount;
        private readonly Dictionary<string, IntPrivate> _priceStacks;

        // PORTED_RVA: 0x4765764
        protected InventoryRequirementBase(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _rewardStack = descrNode.GetString("reward_stack", "");
            _rewardStackAmount = descrNode.GetInt("reward_stack_amount", 1);
            _priceStacks = BuildPriceStacks(descrNode);
        }

        // PORTED_RVA: 0x4765c60
        protected bool CheckFreeCellsCount(IInventories inventories, IInventoryStack rewardStack)
        {
            return inventories.Cells.Any(cell => cell.IsEmpty() && cell.Check(rewardStack));
        }

        // PORTED_RVA: 0x4765dc0
        protected bool CheckStackMerge(IInventories inventories, IInventoryStack rewardStack)
        {
            return inventories.CanPlaceAll(rewardStack);
        }

        // PORTED_RVA: 0x4765e68
        protected bool CheckPriceFreeCell(IInventories inventories, IInventoryStack rewardStack)
        {
            foreach (KeyValuePair<string, IntPrivate> priceStack in _priceStacks)
            {
                bool foundGreater = false;
                foreach (IInventory part in inventories.InventoryParts)
                {
                    foreach (IInventoryCell cell in part.Cells)
                    {
                        if (!cell.IsEmpty() && cell.Check(rewardStack) && cell.Stack.Id == priceStack.Key)
                        {
                            if (cell.Stack.GetAmount() <= priceStack.Value.GetValue())
                            {
                                return true;
                            }
                            foundGreater = true;
                            break;
                        }
                    }
                    if (foundGreater)
                    {
                        break;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4765858
        private Dictionary<string, IntPrivate> BuildPriceStacks(IDictionary<string, object> descrNode)
        {
            Dictionary<string, IntPrivate> priceStacks = new Dictionary<string, IntPrivate>();
            IDictionary<string, object> priceNode = descrNode.TryGetNode("price_stacks");
            foreach (string key in priceNode.Keys)
            {
                priceStacks.Add(key, new IntPrivate(priceNode.GetInt(key, 0)));
            }
            return priceStacks;
        }
    }
}
