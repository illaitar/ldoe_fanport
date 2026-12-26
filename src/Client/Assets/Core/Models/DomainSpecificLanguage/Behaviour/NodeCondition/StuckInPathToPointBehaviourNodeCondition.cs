// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StuckInPathToPointBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StuckInPathToPointBehaviourNodeCondition : BehaviourNodeCondition<StuckInPathToPointBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c8e4c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (!behaviourOwner.CheckPointOfInterest(_description.Key))
            {
                return false;
            }
            Vector3[] path = location.FindPath(behaviourOwner.Position, behaviourOwner.GetPointOfInterest(_description.Key), 0.5f, behaviourOwner.AvatarDescription.AreaMask);
            return path == null || path.Length < 2;
        }

        // PORTED_RVA: 0x46c8f24
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c8f28
        public StuckInPathToPointBehaviourNodeCondition()
        {
        }
    }
}
