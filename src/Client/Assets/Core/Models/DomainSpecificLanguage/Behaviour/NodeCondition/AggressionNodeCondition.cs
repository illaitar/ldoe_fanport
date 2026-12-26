// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AggressionNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AggressionNodeCondition : BehaviourNodeCondition<AggressionNodeConditionDescription>
    {
        // PORTED_RVA: 0x46b841c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _description.Amount <= behaviourOwner.AggressionLevel;
        }

        // PORTED_RVA: 0x46b8448
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46b844c
        public AggressionNodeCondition()
        {
        }
    }
}
