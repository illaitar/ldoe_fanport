// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationHaveAvatarNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationHaveAvatarNodeCondition : BehaviourNodeCondition<LocationHaveAvatarNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c3284
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (CharacterModel character in location.Characters)
            {
                if (character.AvatarDescription.Id == _description.AvatarId)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46c352c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c3530
        public LocationHaveAvatarNodeCondition()
        {
        }
    }
}
