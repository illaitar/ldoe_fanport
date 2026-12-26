// PORTED_CLASS: Assets.Core.Models.Location.SpawnRules.CompositeScenarioSpawnRule
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.SpawnRules
{
    public class CompositeScenarioSpawnRule : ISpawnScenariosProvider
    {
        private readonly IReadOnlyCollection<string> _scenarios;

        // PORTED_RVA: 0x5d1c3ac
        public CompositeScenarioSpawnRule(IDictionary<string, object> descrNode)
        {
            _scenarios = descrNode.GetHashSetString("scenarios");
        }

        // PORTED_RVA: 0x5d1c420
        public IReadOnlyCollection<string> ScenarioIds() => _scenarios;

        // PORTED_RVA: 0x5d1c428
        public IReadOnlyCollection<string> ScenarioRawIds() => _scenarios;
    }
}
