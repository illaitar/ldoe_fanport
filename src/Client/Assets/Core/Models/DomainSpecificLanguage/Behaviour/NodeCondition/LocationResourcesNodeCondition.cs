// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationResourcesNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationResourcesNodeCondition : BehaviourNodeCondition<LocationResourcesNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c42ec
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (ResourceObjectModel resource in location.ResourceObjects)
            {
                if (resource.Amount > 0 && _description.Resources.Contains(resource.Id))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46c45c8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c45cc
        public LocationResourcesNodeCondition()
        {
        }
    }
}
