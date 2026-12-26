// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationRequirementBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationRequirementBehaviourNodeCondition : WrappedRequirementBehaviourNodeCondition<LocationRequirementBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c4218
        protected override IEntity GetEntity(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return location;
        }

        // PORTED_RVA: 0x46c4220
        public LocationRequirementBehaviourNodeCondition()
        {
        }
    }
}
