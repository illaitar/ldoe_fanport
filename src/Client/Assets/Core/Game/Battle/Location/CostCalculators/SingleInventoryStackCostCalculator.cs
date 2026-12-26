// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.SingleInventoryStackCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class SingleInventoryStackCostCalculator : IInventoryStackCostCalculator
    {
        private readonly IDictionary<string, object> _inventoryStackCosts;

        // PORTED_RVA: 0x4b77a74
        public SingleInventoryStackCostCalculator(IDictionary<string, object> inventoryStackCosts)
        {
            _inventoryStackCosts = inventoryStackCosts;
        }

        // PORTED_RVA: 0x4b79a9c
        public float Calculate(IDictionary<string, object> data)
        {
            string stackId = data.GetString("stack_id", "");
            if (!_inventoryStackCosts.ContainsKey(stackId))
            {
                return 0f;
            }

            return _inventoryStackCosts.GetNode(stackId).GetFloat("amount");
        }
    }
}
