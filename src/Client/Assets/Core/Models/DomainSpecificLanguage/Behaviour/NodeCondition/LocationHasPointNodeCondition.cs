// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationHasPointNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationHasPointNodeCondition : BehaviourNodeCondition<LocationHasPointConditionDescription>
    {
        // PORTED_RVA: 0x46c3210
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return location.CheckPointOfInterest(_description.PointId);
        }

        // PORTED_RVA: 0x46c3238
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c323c
        public LocationHasPointNodeCondition()
        {
        }
    }
}
