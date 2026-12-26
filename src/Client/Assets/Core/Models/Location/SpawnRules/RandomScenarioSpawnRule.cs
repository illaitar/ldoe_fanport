// PORTED_CLASS: Assets.Core.Models.Location.SpawnRules.RandomScenarioSpawnRule
using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.SpawnRules
{
    public class RandomScenarioSpawnRule : ISpawnScenariosProvider
    {
        private readonly IReadOnlyCollection<string> _scenarios;

        // PORTED_RVA: 0x5d1c430
        public RandomScenarioSpawnRule(IDictionary<string, object> descrNode)
        {
            _scenarios = descrNode.GetHashSetString("scenarios");
        }

        // PORTED_RVA: 0x5d1c4a4
        public IReadOnlyCollection<string> ScenarioIds()
        {
            if (_scenarios.Count == 0)
            {
                return Array.Empty<string>();
            }
            return new string[] { _scenarios.ElementAt(UnityEngine.Random.Range(0, _scenarios.Count)) };
        }

        // PORTED_RVA: 0x5d1c6a0
        public IReadOnlyCollection<string> ScenarioRawIds() => _scenarios;
    }
}
