// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerHeightDistanceGreaterThanThresholdCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerHeightDistanceGreaterThanThresholdCondition : BehaviourNodeCondition<PlayerHeightDistanceGreaterThanThresholdConditionDescription>
    {
        // PORTED_RVA: 0x46c6e8c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return Mathf.Abs(player.Character.Position.y - behaviourOwner.Position.y) > _description.Threshold;
        }

        // PORTED_RVA: 0x46c6f04
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c6f08
        public PlayerHeightDistanceGreaterThanThresholdCondition()
        {
        }
    }
}
