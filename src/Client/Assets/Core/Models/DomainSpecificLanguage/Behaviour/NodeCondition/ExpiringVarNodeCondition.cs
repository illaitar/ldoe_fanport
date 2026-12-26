// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ExpiringVarNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ExpiringVarNodeCondition : BehaviourNodeCondition<ExpiringVarNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bfb3c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.GetVar(_description.Var) < player.TsNow.Now;
        }

        // PORTED_RVA: 0x46bfc24
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bfc28
        public ExpiringVarNodeCondition()
        {
        }
    }
}
