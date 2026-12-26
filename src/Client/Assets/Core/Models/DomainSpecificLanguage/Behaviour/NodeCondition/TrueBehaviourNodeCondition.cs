// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TrueBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TrueBehaviourNodeCondition : BehaviourNodeCondition<TrueBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46cb8e8
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return true;
        }

        // PORTED_RVA: 0x46cb8f0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cb8f4
        public TrueBehaviourNodeCondition()
        {
        }
    }
}
