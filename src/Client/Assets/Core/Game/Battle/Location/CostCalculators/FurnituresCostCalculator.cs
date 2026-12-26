// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.FurnituresCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class FurnituresCostCalculator
    {
        private readonly IDictionary<string, object> _builderFurnitures;
        private readonly IDictionary<string, IFurnitureCostCalculator> _furnitureCostCalculators;

        // PORTED_RVA: 0x4b76f74
        public FurnituresCostCalculator(InventoryCellCostCalculator inventoryCellCostCalculator, IDictionary<string, object> builderFurnitures)
        {
            _builderFurnitures = builderFurnitures;
            _furnitureCostCalculators = new Dictionary<string, IFurnitureCostCalculator>();
            _furnitureCostCalculators["__default"] = new DefaultFurnitureCostCalculator();
            _furnitureCostCalculators["container"] = new InventoryFurnitureCostCalculator(inventoryCellCostCalculator);
            _furnitureCostCalculators["gradable_container"] = new InventoryFurnitureCostCalculator(inventoryCellCostCalculator);
            _furnitureCostCalculators["workbench"] = new InventoryFurnitureCostCalculator(inventoryCellCostCalculator);
        }

        // PORTED_RVA: 0x4b7731c
        public float Calculate(IDictionary<string, object> furnitureNode)
        {
            string descriptionId = furnitureNode.GetString("description_id", "");
            if (!_builderFurnitures.ContainsKey(descriptionId))
            {
                return 0f;
            }

            string type = _builderFurnitures.GetNode(descriptionId).GetString("type", "");
            return GetCalculator(type).Calculate(furnitureNode);
        }

        // PORTED_RVA: 0x4b774e0
        private IFurnitureCostCalculator GetCalculator(string type)
        {
            if (_furnitureCostCalculators.ContainsKey(type))
            {
                return _furnitureCostCalculators[type];
            }

            return _furnitureCostCalculators["__default"];
        }
    }
}
