// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HaveTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HaveTargetBehaviourNodeCondition : BehaviourNodeCondition<HaveTargetBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c0ebc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (!string.IsNullOrEmpty(behaviourOwner.TargetIndex) && location.Characters.GetItem(behaviourOwner.TargetIndex) != null)
            {
                return true;
            }

            return behaviourOwner.TargetPlayer;
        }

        // PORTED_RVA: 0x46c0f48
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c0f4c
        public HaveTargetBehaviourNodeCondition()
        {
        }
    }
}
