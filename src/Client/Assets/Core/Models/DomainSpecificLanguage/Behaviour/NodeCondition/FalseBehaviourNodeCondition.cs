// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.FalseBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class FalseBehaviourNodeCondition : BehaviourNodeCondition<FalseBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c03c0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return false;
        }

        // PORTED_RVA: 0x46c03c8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c03cc
        public FalseBehaviourNodeCondition()
        {
        }
    }
}
