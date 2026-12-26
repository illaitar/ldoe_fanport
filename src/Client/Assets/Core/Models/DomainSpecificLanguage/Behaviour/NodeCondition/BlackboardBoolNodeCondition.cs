// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardBoolNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardBoolNodeCondition : BehaviourNodeCondition<BlackboardBoolNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ba590
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.Blackboard.GetValue<bool>(_description.Key) == _description.Value;
        }

        // PORTED_RVA: 0x46ba618
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ba61c
        public BlackboardBoolNodeCondition()
        {
        }
    }
}
