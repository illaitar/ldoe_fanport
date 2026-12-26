// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ProbabilityNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ProbabilityNodeConditionDescription : BehaviourNodeConditionDescription<ProbabilityNodeCondition>
    {
        // PORTED_RVA: 0x46c7818
        public float Probability { get; }

        // PORTED_RVA: 0x46c7820
        public ProbabilityNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Probability = descrNode.GetFloat("probability", 0f);
        }
    }
}
