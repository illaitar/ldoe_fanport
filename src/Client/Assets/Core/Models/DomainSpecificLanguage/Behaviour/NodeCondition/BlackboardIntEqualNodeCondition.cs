// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardIntEqualNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardIntEqualNodeCondition : BehaviourNodeCondition<BlackboardIntEqualNodeConditionDescription>
    {
        // PORTED_RVA: 0x46baa60
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.Blackboard.GetValue<int>(_description.Key) == (int)_description.Value.Generate(behaviourOwner);
        }

        // PORTED_RVA: 0x46bab74
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bab78
        public BlackboardIntEqualNodeCondition()
        {
        }
    }
}
