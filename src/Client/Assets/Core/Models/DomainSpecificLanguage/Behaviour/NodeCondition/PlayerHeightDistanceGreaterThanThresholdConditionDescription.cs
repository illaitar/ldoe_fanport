// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerHeightDistanceGreaterThanThresholdConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerHeightDistanceGreaterThanThresholdConditionDescription : BehaviourNodeConditionDescription<PlayerHeightDistanceGreaterThanThresholdCondition>
    {
        // PORTED_RVA: 0x46c6f50
        public float Threshold { get; }

        // PORTED_RVA: 0x46c6f58
        public PlayerHeightDistanceGreaterThanThresholdConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Threshold = descrNode.GetFloat("threshold", 0f);
        }
    }
}
