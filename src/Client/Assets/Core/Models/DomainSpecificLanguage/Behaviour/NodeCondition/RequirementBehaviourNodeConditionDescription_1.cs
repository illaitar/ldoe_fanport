// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.RequirementBehaviourNodeConditionDescription`1
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class RequirementBehaviourNodeConditionDescription<T> : BehaviourNodeConditionDescription<T>, IRequirementBehaviourNodeConditionDescription
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x7a69388
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x7a692d8
        protected RequirementBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
        }
    }
}
