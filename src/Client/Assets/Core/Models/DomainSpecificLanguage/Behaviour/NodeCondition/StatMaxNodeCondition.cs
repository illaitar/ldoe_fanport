// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.StatMaxNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class StatMaxNodeCondition : BehaviourNodeCondition<StatMaxNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c8744
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            LimitedResource stat = behaviourOwner.Stats.Get<LimitedResource>(_description.Stat);
            return stat.GetAmount() >= stat.Maximum;
        }

        // PORTED_RVA: 0x46c8854
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c8858
        public StatMaxNodeCondition()
        {
        }
    }
}
