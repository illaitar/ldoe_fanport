// PORTED_CLASS: Assets.Core.Models.Location.LocationSpawnScenarioRule
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Location.SpawnRules;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationSpawnScenarioRule
    {
        public const string StartNode = "start";
        public const string OnRequestStart = "on_request";

        // PORTED_RVA: 0x5d07d5c
        // PORTED_RVA: 0x5d07d64
        public IRequirement Requirement { get; private set; }
        // PORTED_RVA: 0x5d07d6c
        // PORTED_RVA: 0x5d07d74
        public IReadOnlyCollection<string> IncompatibleScenarioIds { get; private set; }
        // PORTED_RVA: 0x5d07d7c
        public bool IsOnRequest { get; }
        // PORTED_RVA: 0x5d07d84
        public string InvalidStart { get; }
        // PORTED_RVA: 0x5d07d8c
        public string OnRequestScenarioId { get; }
        // PORTED_RVA: 0x5d07d94
        // PORTED_RVA: 0x5d07d9c
        public ISpawnScenariosProvider Scenario { get; private set; }
        // PORTED_RVA: 0x5d07da4
        // PORTED_RVA: 0x5d07dac
        public IReadOnlyCollection<ISpawnScenariosProvider> ChildScenarios { get; private set; }

        // PORTED_RVA: 0x5d07db4
        public LocationSpawnScenarioRule(IDictionary<string, object> descrNode)
        {
            string start = descrNode.GetString(StartNode, string.Empty);
            IsOnRequest = start == OnRequestStart;
            if (!IsOnRequest && !string.IsNullOrEmpty(start))
            {
                InvalidStart = start;
            }
            Requirement = !string.IsNullOrEmpty(start) && !descrNode.ContainsKey("requirement")
                ? global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement.ExplicitFalseRequirement
                : global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            IncompatibleScenarioIds = descrNode.GetStringList("incompatible_scenario_ids");
            Scenario = FactoryManager.Factory.Build<ISpawnScenariosProvider>(descrNode.GetValue<object>("id"));
            if (IsOnRequest && Scenario is SingleScenarioSpawnRule)
            {
                foreach (string scenarioRawId in Scenario.ScenarioRawIds())
                {
                    OnRequestScenarioId = scenarioRawId;
                }
            }
            IList<object> childNodes = descrNode.GetObjectList("child_scenario_ids");
            List<ISpawnScenariosProvider> children = new List<ISpawnScenariosProvider>();
            foreach (object node in childNodes)
            {
                children.Add(FactoryManager.Factory.Build<ISpawnScenariosProvider>(node));
            }
            ChildScenarios = children;
        }

        // PORTED_RVA: 0x5d08840
        // PORTED_RVA: 0x5d08a60
        public IEnumerable<string> GetAllScenarioRawIds()
        {
            return Scenario.ScenarioRawIds().Concat(ChildScenarios.SelectMany(childRule => childRule.ScenarioRawIds()));
        }
    }
}
