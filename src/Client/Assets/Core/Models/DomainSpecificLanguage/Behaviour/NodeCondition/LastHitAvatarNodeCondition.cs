// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LastHitAvatarNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LastHitAvatarNodeCondition : BehaviourNodeCondition<LastHitAvatarNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c2f9c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel lastHit = _description.Avatar == "player"
                ? CompanionAggression.GetLastHitAggressionCharacter(behaviourOwner)
                : behaviourOwner.LastHitCharacter;

            if (lastHit == null)
            {
                return false;
            }

            return lastHit.AvatarDescription.Id == _description.Avatar;
        }

        // PORTED_RVA: 0x46c304c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c3050
        public LastHitAvatarNodeCondition()
        {
        }
    }
}
