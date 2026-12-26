// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarNodeCondition : BehaviourNodeCondition<VarNodeConditionDescription>
    {
        // PORTED_RVA: 0x46cbac4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.GetVar(_description.Key) >= _description.Value;
        }

        // PORTED_RVA: 0x46cbb40
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cbb44
        public VarNodeCondition()
        {
        }
    }
}
