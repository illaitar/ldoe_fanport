// PORTED_CLASS: Assets.Core.Models.Location.SpawnRules.ScenarioSpawnRuleFactory
using System.Collections.Generic;
using System.Globalization;
using Extensions;

namespace Assets.Core.Models.Location.SpawnRules
{
    public class ScenarioSpawnRuleFactory : global::Assets.Core.Factory.Factory
    {
        // PORTED_RVA: 0x5d1c6a8
        public override object Build(params object[] arguments)
        {
            if (arguments[0] is string scenario)
            {
                return new SingleScenarioSpawnRule(scenario);
            }
            if (arguments[0] is StringValueCustom customString)
            {
                return new SingleScenarioSpawnRule(customString.ToString(CultureInfo.InvariantCulture));
            }
            IDictionary<string, object> descrNode = (IDictionary<string, object>)arguments[0];
            return Build(descrNode.GetString("type", string.Empty), arguments);
        }

        // PORTED_RVA: 0x5d1c8a8
        public ScenarioSpawnRuleFactory()
        {
        }
    }
}
