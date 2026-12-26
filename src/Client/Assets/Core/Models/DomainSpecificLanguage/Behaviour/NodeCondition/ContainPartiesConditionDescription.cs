// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ContainPartiesConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ContainPartiesConditionDescription : BehaviourNodeConditionDescription<ContainPartiesCondition>
    {
        // PORTED_RVA: 0x46bb810
        public ICollection<string> Parties { get; }

        // PORTED_RVA: 0x46bb818
        public ContainPartiesConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Parties = descrNode.GetHashSetString("parties");
        }
    }
}
