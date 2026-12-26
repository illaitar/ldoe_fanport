// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.RequirementElseBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class RequirementElseBehaviourDescription : BehaviourDescription
    {
        // PORTED_RVA: 0x467ba20
        public ITargetSelectorDescription RequirementTarget { get; }

        // PORTED_RVA: 0x467ba28
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x467ba30
        public IBehaviourDescription Regular { get; }

        // PORTED_RVA: 0x467ba38
        public IBehaviourDescription Critical { get; }

        // PORTED_RVA: 0x467b87c
        public RequirementElseBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> targetNode = descrNode.GetNode("requirement_target");
            RequirementTarget = FactoryManager.Factory.Build<ITargetSelectorDescription>(targetNode.GetString("type", ""), targetNode);
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
            Regular = BuildTypedDescription<IBehaviourDescription>("regular", descrNode.GetNode("regular"));
            Critical = BuildTypedDescription<IBehaviourDescription>("critical", descrNode.GetNode("critical"));
        }

        // PORTED_RVA: 0x467ba40
        public override IBehaviour GetBehaviour()
        {
            return new RequirementElseBehaviour(this);
        }
    }
}
