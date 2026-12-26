// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.DefaultFurnitureCostCalculator
using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class DefaultFurnitureCostCalculator : IFurnitureCostCalculator
    {
        // PORTED_RVA: 0x4b7683c
        public float Calculate(IDictionary<string, object> furnitureNode)
        {
            return 0f;
        }

        // PORTED_RVA: 0x4b76844
        public DefaultFurnitureCostCalculator()
        {
        }
    }
}
