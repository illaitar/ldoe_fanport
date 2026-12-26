// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetHasComponentBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetHasComponentBehaviourNodeCondition : BehaviourNodeCondition<LocationObjectTargetHasComponentBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c3634
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.UseTarget.Item is LocationObjectModel locationObject)
            {
                return locationObject.Description.Components.ContainsKey(_description.ComponentId);
            }

            return false;
        }

        // PORTED_RVA: 0x46c370c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c3710
        public LocationObjectTargetHasComponentBehaviourNodeCondition()
        {
        }
    }
}
