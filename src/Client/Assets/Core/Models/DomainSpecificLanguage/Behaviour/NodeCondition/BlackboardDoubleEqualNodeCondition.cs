// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardDoubleEqualNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardDoubleEqualNodeCondition : BehaviourNodeCondition<BlackboardDoubleEqualNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ba764
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.Blackboard.GetValue<double>(_description.Key) == _description.Value;
        }

        // PORTED_RVA: 0x46ba7e4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ba7e8
        public BlackboardDoubleEqualNodeCondition()
        {
        }
    }
}
