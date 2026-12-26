// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatNodeCondition : BehaviourNodeCondition<StatNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c895c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.Stats.TryGetValue(_description.Stat, out IResource stat))
            {
                return stat.GetAmount() >= _description.Amount;
            }
            return false;
        }

        // PORTED_RVA: 0x46c8ac8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c8acc
        public StatNodeCondition()
        {
        }
    }
}
