// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationObjectTargetSbyteComponentEqualBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationObjectTargetSbyteComponentEqualBehaviourNodeCondition : BehaviourNodeCondition<LocationObjectTargetSbyteComponentEqualBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c3f60
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.UseTarget.Item is LocationObjectModel locationObject &&
                locationObject.Description.Components.TryGetValue(_description.ComponentId, out IObjectComponentDescription component))
            {
                return ((LocationSbyteObjectComponentDescription)component).GetAmount(location, locationObject) == _description.ComponentValue;
            }
            return false;
        }

        // PORTED_RVA: 0x46c40d0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c40d4
        public LocationObjectTargetSbyteComponentEqualBehaviourNodeCondition()
        {
        }
    }
}
