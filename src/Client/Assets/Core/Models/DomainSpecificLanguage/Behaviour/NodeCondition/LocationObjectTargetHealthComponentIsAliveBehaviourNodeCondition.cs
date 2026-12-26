// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetHealthComponentIsAliveBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetHealthComponentIsAliveBehaviourNodeCondition : BehaviourNodeCondition<LocationObjectTargetHealthComponentIsAliveBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c3814
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.UseTarget.Item is LocationObjectModel locationObject)
            {
                return !locationObject.IsDead;
            }
            return false;
        }

        // PORTED_RVA: 0x46c38c0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c38c4
        public LocationObjectTargetHealthComponentIsAliveBehaviourNodeCondition()
        {
        }
    }
}
