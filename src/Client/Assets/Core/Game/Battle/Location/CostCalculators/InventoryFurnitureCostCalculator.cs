// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.InventoryFurnitureCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class InventoryFurnitureCostCalculator : IFurnitureCostCalculator
    {
        private readonly InventoryCellCostCalculator _inventoryCellCostCalculator;

        // PORTED_RVA: 0x4b772ec
        public InventoryFurnitureCostCalculator(InventoryCellCostCalculator inventoryCellCostCalculator)
        {
            _inventoryCellCostCalculator = inventoryCellCostCalculator;
        }

        // PORTED_RVA: 0x4b7831c
        public float Calculate(IDictionary<string, object> furnitureNode)
        {
            float total = 0f;
            IDictionary<string, object> inventories = furnitureNode.GetNode("building").GetNode("inventories");
            foreach (KeyValuePair<string, object> inventoryEntry in inventories)
            {
                IDictionary<string, object> cells = inventories.GetNode(inventoryEntry.Key).GetNode("inventory").GetNode("cells");
                foreach (KeyValuePair<string, object> cellEntry in cells)
                {
                    total += _inventoryCellCostCalculator.Calculate(cells.GetNode(cellEntry.Key));
                }
            }

            return total;
        }
    }
}
