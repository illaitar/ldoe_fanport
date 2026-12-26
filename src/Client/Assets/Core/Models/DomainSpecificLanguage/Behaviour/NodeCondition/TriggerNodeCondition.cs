// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TriggerNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TriggerNodeCondition : BehaviourNodeCondition<TriggerNodeConditionDescription>
    {
        // PORTED_RVA: 0x46cb7a0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return location.CheckTrigger(behaviourOwner.GetTrigger(_description.Trigger));
        }

        // PORTED_RVA: 0x46cb7e0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cb7e4
        public TriggerNodeCondition()
        {
        }
    }
}
