// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Cost.DurabilityInventoryStackCost
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Cost
{
    public class DurabilityInventoryStackCost : SimpleInventoryStackCost
    {
        protected readonly float _minAmount;

        // PORTED_RVA: 0x5daa104
        public DurabilityInventoryStackCost(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _minAmount = descrNode.GetFloat("min_amount", 0f);
        }

        // PORTED_RVA: 0x5daa180
        public override double GetAmount(IInventoryStack stack)
        {
            IDurabilityInventoryStack durabilityStack = (IDurabilityInventoryStack)stack;
            int durability = durabilityStack.Durability;
            int maxDurability = durabilityStack.GetMaximumDurability();
            return Math.Max(_minAmount, Amount * ((float)durability / (float)maxDurability));
        }
    }
}
