// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.Custom.StrategyExtensions
using System;
using System.Collections.Generic;
using System.Linq;

namespace Framework.Legacy.Ecs.Strategy.Custom
{
    public static class StrategyExtensions
    {
        // PORTED_RVA: 0x88f6834
        public static Dictionary<Definition, IStrategy> FillRemainingDefinitions(this Dictionary<Definition, IStrategy> strategies, IStrategy defaultStrategy = null)
        {
            if (defaultStrategy == null)
            {
                defaultStrategy = AllKeysStrategy.Instance;
            }
            foreach (Definition definition in Enum.GetValues(typeof(Definition)).Cast<Definition>())
            {
                strategies.TryAdd(definition, defaultStrategy);
            }
            return strategies;
        }
    }
}
