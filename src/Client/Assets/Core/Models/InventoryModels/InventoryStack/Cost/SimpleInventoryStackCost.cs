// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Cost.SimpleInventoryStackCost
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Cost
{
    public class SimpleInventoryStackCost : InventoryStackCostBase
    {
        // PORTED_RVA: 0x5daa17c
        public SimpleInventoryStackCost(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5daa768
        public override double GetAmount(IInventoryStack stack)
        {
            return Amount * stack.GetAmount();
        }
    }
}
