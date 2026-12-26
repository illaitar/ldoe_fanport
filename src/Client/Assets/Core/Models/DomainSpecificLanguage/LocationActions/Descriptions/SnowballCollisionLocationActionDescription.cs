// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SnowballCollisionLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SnowballCollisionLocationActionDescription : SimpleLocationActionDescription
    {
        public readonly string CharacterCollisionRewardId;

        // PORTED_RVA: 0x45e347c
        public SnowballCollisionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CharacterCollisionRewardId = descrNode.GetString("character_collision_reward_id");
        }
    }
}
