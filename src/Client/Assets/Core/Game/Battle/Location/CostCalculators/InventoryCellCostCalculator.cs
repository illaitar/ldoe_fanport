// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.InventoryCellCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class InventoryCellCostCalculator
    {
        private readonly IDictionary<string, object> _inventoryStacks;
        private readonly IDictionary<string, IInventoryStackCostCalculator> _inventoryStackCostCalculators;

        // PORTED_RVA: 0x4b7764c
        public InventoryCellCostCalculator(IDictionary<string, object> inventoryStacks, IDictionary<string, object> inventoryStackCosts)
        {
            _inventoryStacks = inventoryStacks;
            _inventoryStackCostCalculators = new Dictionary<string, IInventoryStackCostCalculator>();
            _inventoryStackCostCalculators["single"] = new SingleInventoryStackCostCalculator(inventoryStackCosts);
            _inventoryStackCostCalculators["limited"] = new LimitedInventoryStackCostCalculator(inventoryStackCosts);
            _inventoryStackCostCalculators["durability"] = new DurabilityInventoryStackCostCalculator(inventoryStacks, inventoryStackCosts);
            _inventoryStackCostCalculators["use_durability"] = new DurabilityInventoryStackCostCalculator(inventoryStacks, inventoryStackCosts);
            _inventoryStackCostCalculators["overheat_durability"] = new DurabilityInventoryStackCostCalculator(inventoryStacks, inventoryStackCosts);
        }

        // PORTED_RVA: 0x4b77ad4
        public float Calculate(IDictionary<string, object> data)
        {
            if (data.Count <= 0)
            {
                return 0f;
            }

            if (string.IsNullOrEmpty(data.GetString("stack_id", "")))
            {
                return 0f;
            }

            string type = _inventoryStacks.GetNode(data.GetString("stack_id", "")).GetString("type", "");
            return _inventoryStackCostCalculators[type].Calculate(data);
        }
    }
}
