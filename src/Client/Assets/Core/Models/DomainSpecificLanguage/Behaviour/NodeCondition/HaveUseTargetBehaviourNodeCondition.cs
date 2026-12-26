// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HaveUseTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HaveUseTargetBehaviourNodeCondition : BehaviourNodeCondition<HaveUseTargetBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c0ff4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.UseTarget.Item != null;
        }

        // PORTED_RVA: 0x46c1048
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c104c
        public HaveUseTargetBehaviourNodeCondition()
        {
        }
    }
}
