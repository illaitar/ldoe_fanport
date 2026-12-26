// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.DurabilityInventoryStackCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class DurabilityInventoryStackCostCalculator : IInventoryStackCostCalculator
    {
        private readonly IDictionary<string, object> _inventoryStacks;
        private readonly IDictionary<string, object> _inventoryStackCosts;

        // PORTED_RVA: 0x4b76d54
        public DurabilityInventoryStackCostCalculator(IDictionary<string, object> inventoryStacks, IDictionary<string, object> inventoryStackCosts)
        {
            _inventoryStacks = inventoryStacks;
            _inventoryStackCosts = inventoryStackCosts;
        }

        // PORTED_RVA: 0x4b76d98
        public float Calculate(IDictionary<string, object> data)
        {
            string stackId = data.GetString("stack_id", "");
            int durability = data.GetNode("stack").GetInt("durability");
            int maxDurability = _inventoryStacks.GetNode(stackId).GetInt("max_durability");
            float cost = _inventoryStackCosts.ContainsKey(stackId) ? _inventoryStackCosts.GetNode(stackId).GetFloat("amount") : 0f;
            return cost * durability / maxDurability;
        }
    }
}
