// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DecreaseDurabilityInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DecreaseDurabilityInventoryReward : Reward
    {
        private readonly List<string> _inventories;
        private readonly IAmount _durabilityMultiplier;
        private readonly HashSet<string> _stackFilter;
        private readonly bool _includeInFilter;
        private readonly bool _calculateFromMaximumDurability;
        private readonly bool _onlyFirstStack;

        // PORTED_RVA: 0x46e3c8c
        public DecreaseDurabilityInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventories = descrNode.GetStringList("inventories");
            _durabilityMultiplier = BuildTyped<IAmount>(descrNode.GetValue("durability_multiplier", 0));
            _stackFilter = descrNode.GetHashSetString("filter");
            _includeInFilter = descrNode.GetBool("include_in_filter", true);
            _calculateFromMaximumDurability = descrNode.GetBool("calculate_from_maximum_durability");
            _onlyFirstStack = descrNode.GetBool("only_first");
        }

        // PORTED_RVA: 0x46e3ec8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (IInventories inventories in GetInventories(entity))
            {
                foreach (IInventoryCell cell in inventories.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack && CheckStack(durabilityStack))
                    {
                        int decrease = CalculateDecrease(entity, arguments, durabilityStack);
                        durabilityStack.ChangeDurability(-decrease);
                        if (durabilityStack.Durability == 0 && durabilityStack.DurabilityStackDescription.Brokeable)
                        {
                            inventories.RemoveStack(durabilityStack);
                        }
                        if (_onlyFirstStack)
                        {
                            return new EmptyRewardResult(Type);
                        }
                    }
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46e49a0
        private int CalculateDecrease(IEntity entity, IArguments arguments, IDurabilityInventoryStack durabilityInventoryStack)
        {
            if (_calculateFromMaximumDurability)
            {
                return (int)(_durabilityMultiplier.Generate(entity, arguments) * durabilityInventoryStack.GetMaximumDurability());
            }
            int decreased = (int)(_durabilityMultiplier.Generate(entity, arguments) * durabilityInventoryStack.Durability);
            return durabilityInventoryStack.Durability - decreased;
        }

        // PORTED_RVA: 0x46e489c
        private bool CheckStack(IInventoryStack stack)
        {
            if (_stackFilter.Count == 0)
            {
                return true;
            }
            return _includeInFilter == _stackFilter.Contains(stack.Id);
        }

        // PORTED_RVA: 0x46e4800
        // PORTED_RVA: 0x46e4c58
        // PORTED_RVA: 0x46e4c8c
        // PORTED_RVA: 0x46e4c90
        // PORTED_RVA: 0x46e4df8
        // PORTED_RVA: 0x46e4e00
        // PORTED_RVA: 0x46e4e38
        // PORTED_RVA: 0x46e4e40
        // PORTED_RVA: 0x46e4ef4
        private IEnumerable<IInventories> GetInventories(IEntity entity)
        {
            foreach (string inventoryId in _inventories)
            {
                yield return entity.Get<IInventories>(inventoryId);
            }
        }
    }
}
