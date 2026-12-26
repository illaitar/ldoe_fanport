// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.RoomIsSealedNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class RoomIsSealedNodeCondition : BehaviourNodeCondition<RoomIsSealedNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c7b00
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (!behaviourOwner.CheckPointOfInterest(_description.PointId))
            {
                return false;
            }
            if (location.RoomBreachTracker.TryGetRoom(behaviourOwner.GetPointOfInterest(_description.PointId), out int roomIndex))
            {
                return !location.RoomBreachTracker.IsBreached(roomIndex);
            }
            return false;
        }

        // PORTED_RVA: 0x46c7ba8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c7bac
        public RoomIsSealedNodeCondition()
        {
        }
    }
}
