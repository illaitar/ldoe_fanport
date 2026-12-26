// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LastHitAvatarNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LastHitAvatarNodeConditionDescription : BehaviourNodeConditionDescription<LastHitAvatarNodeCondition>
    {
        // PORTED_RVA: 0x46c3098
        public string Avatar { get; }

        // PORTED_RVA: 0x46c30a0
        public LastHitAvatarNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
        }
    }
}
