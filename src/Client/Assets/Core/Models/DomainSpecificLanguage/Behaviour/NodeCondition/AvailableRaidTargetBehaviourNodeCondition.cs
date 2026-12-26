// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableRaidTargetBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableRaidTargetBehaviourNodeCondition : BehaviourNodeCondition<AvailableRaidTargetBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46ba3bc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return location.RaidObjects[TargetType.Siege].Count > 0;
        }

        // PORTED_RVA: 0x46ba434
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ba438
        public AvailableRaidTargetBehaviourNodeCondition()
        {
        }
    }
}
