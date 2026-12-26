// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardHasKeyNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardHasKeyNodeCondition : BehaviourNodeCondition<BlackboardHasKeyNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ba92c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.Blackboard.Has(_description.Key);
        }

        // PORTED_RVA: 0x46ba958
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ba95c
        public BlackboardHasKeyNodeCondition()
        {
        }
    }
}
