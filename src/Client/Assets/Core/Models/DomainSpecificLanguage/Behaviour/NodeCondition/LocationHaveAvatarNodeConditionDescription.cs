// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationHaveAvatarNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationHaveAvatarNodeConditionDescription : BehaviourNodeConditionDescription<LocationHaveAvatarNodeCondition>
    {
        private readonly string _avatarId;

        // PORTED_RVA: 0x46c362c
        public string AvatarId => _avatarId;

        // PORTED_RVA: 0x46c3578
        public LocationHaveAvatarNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _avatarId = descrNode.GetString("avatar_id", string.Empty);
        }
    }
}
