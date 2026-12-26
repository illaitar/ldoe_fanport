// PORTED_CLASS: Assets.Core.Game.Battle.Location.CostCalculators.DefenceCostCalculator
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Location.CostCalculators
{
    public class DefenceCostCalculator
    {
        private readonly Dictionary<int, float> _wallCosts = new Dictionary<int, float>
        {
            { 0, 0.25f },
            { 1, 27.75f },
            { 2, 436.5f },
            { 3, 9721.5f },
        };

        // PORTED_RVA: 0x4b7684c
        public float Calculate(IDictionary<string, object> dataNode)
        {
            float total = 0f;
            IDictionary<string, object> items = dataNode.GetNode("raid").GetNode("location").GetNode("builder").GetNode("walls").GetNode("items");
            foreach (KeyValuePair<string, object> item in items)
            {
                int grade = items.GetNode(item.Key).GetNode("building").GetInt("grade");
                total += _wallCosts[grade];
            }

            return total;
        }

        // PORTED_RVA: 0x4b76c54
        public DefenceCostCalculator()
        {
        }
    }
}
