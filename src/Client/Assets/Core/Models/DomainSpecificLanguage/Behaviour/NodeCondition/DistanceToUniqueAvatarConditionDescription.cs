// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DistanceToUniqueAvatarConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DistanceToUniqueAvatarConditionDescription : BehaviourNodeConditionDescription<DistanceToUniqueAvatarCondition>
    {
        // PORTED_RVA: 0x46bf0a0
        public string Avatar { get; }

        // PORTED_RVA: 0x46bf0a8
        public float Distance { get; }

        // PORTED_RVA: 0x46bf0b0
        public bool CheckOnlyAlive { get; }

        // PORTED_RVA: 0x46bf0b8
        public DistanceToUniqueAvatarConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
            Distance = descrNode.GetFloat("distance", 0f);
            CheckOnlyAlive = descrNode.GetBool("check_only_alive", false);
        }
    }
}
