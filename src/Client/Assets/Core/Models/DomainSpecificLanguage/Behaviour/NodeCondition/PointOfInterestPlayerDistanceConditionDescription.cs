// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PointOfInterestPlayerDistanceConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PointOfInterestPlayerDistanceConditionDescription : BehaviourNodeConditionDescription<PointOfInterestPlayerDistanceCondition>
    {
        // PORTED_RVA: 0x46c7698
        public string Key { get; }

        // PORTED_RVA: 0x46c76a0
        public float Distance { get; }

        // PORTED_RVA: 0x46c76a8
        public PointOfInterestPlayerDistanceConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Distance = descrNode.GetFloat("distance", 0f);
        }
    }
}
