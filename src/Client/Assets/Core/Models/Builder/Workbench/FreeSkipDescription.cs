// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.FreeSkipDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class FreeSkipDescription
    {
        public string Id { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5e7d7cc
        public IReadOnlyDictionary<string, int> RecipesToSkip => _skips;

        private Dictionary<string, int> _skips { get; }

        // PORTED_RVA: 0x5e7d7d4
        public FreeSkipDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            IDictionary<string, object> requirementNode = descrNode.GetNode("requirement");
            string requirementType = requirementNode.GetString("type");
            Requirement = FactoryManager.Factory.Build<IRequirement>(requirementType, requirementNode);
            _skips = new Dictionary<string, int>();
            foreach ((string key, object value) in descrNode.GetNode("skips"))
            {
                _skips[key] = Convert.ToInt32(value);
            }
        }
    }
}
