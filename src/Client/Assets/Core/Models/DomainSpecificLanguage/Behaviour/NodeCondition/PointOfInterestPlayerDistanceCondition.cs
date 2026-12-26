// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PointOfInterestPlayerDistanceCondition
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PointOfInterestPlayerDistanceCondition : BehaviourNodeCondition<PointOfInterestPlayerDistanceConditionDescription>
    {
        // PORTED_RVA: 0x46c7528
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (!behaviourOwner.CheckPointOfInterest(_description.Key))
            {
                return false;
            }
            Vector3 delta = player.Character.Position - behaviourOwner.GetPointOfInterest(_description.Key);
            return (float)Math.Sqrt(delta.x * delta.x + delta.y * delta.y + delta.z * delta.z) <= _description.Distance;
        }

        // PORTED_RVA: 0x46c764c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c7650
        public PointOfInterestPlayerDistanceCondition()
        {
        }
    }
}
