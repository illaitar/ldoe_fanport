// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HasPointConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HasPointConditionDescription : BehaviourNodeConditionDescription<HasPointNodeCondition>
    {
        // PORTED_RVA: 0x46c0d84
        public string PointId { get; private set; }

        // PORTED_RVA: 0x46c0d94
        public HasPointConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PointId = descrNode.GetString("point_id", string.Empty);
        }
    }
}
