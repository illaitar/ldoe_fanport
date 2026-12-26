// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.LimitedInventoryStackCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class LimitedInventoryStackCostCalculator : IInventoryStackCostCalculator
    {
        private readonly IDictionary<string, object> _inventoryStackCosts;

        // PORTED_RVA: 0x4b77aa4
        public LimitedInventoryStackCostCalculator(IDictionary<string, object> inventoryStackCosts)
        {
            _inventoryStackCosts = inventoryStackCosts;
        }

        // PORTED_RVA: 0x4b788e0
        public float Calculate(IDictionary<string, object> data)
        {
            string stackId = data.GetString("stack_id", "");
            int amount = data.GetNode("stack").GetInt("amount");
            float cost = _inventoryStackCosts.ContainsKey(stackId) ? _inventoryStackCosts.GetNode(stackId).GetFloat("amount") : 0f;
            return cost * amount;
        }
    }
}
