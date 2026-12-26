// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatAmountNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatAmountNodeCondition : BehaviourNodeCondition<StatAmountNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c83d8
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.Stats.TryGetValue(_description.Stat, out IResource stat))
            {
                return stat.GetAmount() >= _description.Amount.Generate(behaviourOwner);
            }
            return false;
        }

        // PORTED_RVA: 0x46c85cc
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c85d0
        public StatAmountNodeCondition()
        {
        }
    }
}
