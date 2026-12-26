// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.InventoryCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class InventoryCostCalculator
    {
        private readonly InventoryCellCostCalculator _inventoryCellCostCalculator;

        // PORTED_RVA: 0x4b77d20
        public InventoryCostCalculator(IDictionary<string, object> inventoryStacks, IDictionary<string, object> inventoryStackCosts)
        {
            _inventoryCellCostCalculator = new InventoryCellCostCalculator(inventoryStacks, inventoryStackCosts);
        }

        // PORTED_RVA: 0x4b77da0
        public float Calculate(IDictionary<string, object> data)
        {
            float total = 0f;
            foreach (KeyValuePair<string, object> inventoryEntry in data)
            {
                IDictionary<string, object> cells = data.GetNode(inventoryEntry.Key).GetNode("inventory").GetNode("cells");
                foreach (KeyValuePair<string, object> cellEntry in cells)
                {
                    total += _inventoryCellCostCalculator.Calculate(cells.GetNode(cellEntry.Key));
                }
            }

            return total;
        }
    }
}
