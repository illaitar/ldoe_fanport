// PORTED_CLASS: Assets.Core.Models.Location.SpawnRules.SingleScenarioSpawnRule
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.SpawnRules
{
    public class SingleScenarioSpawnRule : ISpawnScenariosProvider
    {
        private readonly string _scenario;

        // PORTED_RVA: 0x5d1c8b0
        public SingleScenarioSpawnRule(IDictionary<string, object> descrNode)
        {
            _scenario = descrNode.GetString("scenario", string.Empty);
        }

        // PORTED_RVA: 0x5d1c878
        public SingleScenarioSpawnRule(string scenario)
        {
            _scenario = scenario;
        }

        // PORTED_RVA: 0x5d1c93c
        public IReadOnlyCollection<string> ScenarioIds()
        {
            return new string[] { _scenario };
        }

        // PORTED_RVA: 0x5d1c9b4
        public IReadOnlyCollection<string> ScenarioRawIds()
        {
            return new string[] { _scenario };
        }
    }
}
