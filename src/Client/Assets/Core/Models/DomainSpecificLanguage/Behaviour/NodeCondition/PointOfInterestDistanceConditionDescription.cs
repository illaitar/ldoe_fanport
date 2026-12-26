// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PointOfInterestDistanceConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PointOfInterestDistanceConditionDescription : BehaviourNodeConditionDescription<PointOfInterestDistanceCondition>
    {
        // PORTED_RVA: 0x46c742c
        public string Key { get; }

        // PORTED_RVA: 0x46c7434
        public float Distance { get; }

        // PORTED_RVA: 0x46c743c
        public PointOfInterestDistanceConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Distance = descrNode.GetFloat("distance", 0f);
        }
    }
}
