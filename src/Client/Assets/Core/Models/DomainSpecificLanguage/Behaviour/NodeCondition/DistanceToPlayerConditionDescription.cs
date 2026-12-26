// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DistanceToPlayerConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DistanceToPlayerConditionDescription : BehaviourNodeConditionDescription<DistanceToPlayerCondition>
    {
        // PORTED_RVA: 0x46beb20
        public IAmount Distance { get; }

        // PORTED_RVA: 0x46beb28
        public DistanceToPlayerConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Distance = BuildTypedDescription<IAmount>(descrNode.GetValue("distance", (object)0f));
        }
    }
}
