// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.RaidCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class RaidCostCalculator
    {
        private readonly InventoryCellCostCalculator _inventoryCellCostCalculator;
        private readonly FurnituresCostCalculator _furnituresCostCalculator;

        // PORTED_RVA: 0x4b78a5c
        public RaidCostCalculator(IDictionary<string, object> inventoryStacks, IDictionary<string, object> inventoryStackCosts, IDictionary<string, object> builderFurnitures)
        {
            _inventoryCellCostCalculator = new InventoryCellCostCalculator(inventoryStacks, inventoryStackCosts);
            _furnituresCostCalculator = new FurnituresCostCalculator(_inventoryCellCostCalculator, builderFurnitures);
        }

        // PORTED_RVA: 0x4b78b2c
        public float Calculate(IDictionary<string, object> data)
        {
            float total = 0f;
            IDictionary<string, object> location = data.GetNode("raid").GetNode("location");
            IDictionary<string, object> transports = location.TryGetNode("transports");
            if (transports.Count > 0)
            {
                IDictionary<string, object> item = transports.GetNode("items").GetNode("0").GetNode("item");
                IDictionary<string, object> slotCells = item.GetNode("slots").GetNode("0").GetNode("inventory").GetNode("cells");
                foreach (KeyValuePair<string, object> cellEntry in slotCells)
                {
                    total += _inventoryCellCostCalculator.Calculate(slotCells.GetNode(cellEntry.Key));
                }

                IDictionary<string, object> inventoryCells = item.GetNode("inventories").GetNode("0").GetNode("inventory").GetNode("cells");
                foreach (KeyValuePair<string, object> cellEntry in inventoryCells)
                {
                    total += _inventoryCellCostCalculator.Calculate(inventoryCells.GetNode(cellEntry.Key));
                }
            }

            IDictionary<string, object> lootItems = location.GetNode("loot_objects").GetNode("items");
            foreach (KeyValuePair<string, object> lootEntry in lootItems)
            {
                IDictionary<string, object> cells = lootItems.GetNode(lootEntry.Key).GetNode("item").GetNode("inventories").GetNode("0").GetNode("inventory").GetNode("cells");
                foreach (KeyValuePair<string, object> cellEntry in cells)
                {
                    total += _inventoryCellCostCalculator.Calculate(cells.GetNode(cellEntry.Key));
                }
            }

            IDictionary<string, object> furnitures = location.GetNode("builder").GetNode("furnitures").GetNode("items");
            foreach (KeyValuePair<string, object> furnitureEntry in furnitures)
            {
                total += _furnituresCostCalculator.Calculate(furnitures.GetNode(furnitureEntry.Key));
            }

            return total;
        }
    }
}
