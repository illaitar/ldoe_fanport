// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.NoActionsBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class NoActionsBehaviourNodeCondition : BehaviourNodeCondition<NoActionsBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c4710
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.States["default"].Activated;
        }

        // PORTED_RVA: 0x46c484c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c4850
        public NoActionsBehaviourNodeCondition()
        {
        }
    }
}
