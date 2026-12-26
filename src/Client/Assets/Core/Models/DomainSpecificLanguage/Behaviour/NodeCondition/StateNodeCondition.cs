// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StateNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StateNodeCondition : BehaviourNodeCondition<StateNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c8c10
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.States[_description.State].Activated;
        }

        // PORTED_RVA: 0x46c8d44
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c8d48
        public StateNodeCondition()
        {
        }
    }
}
