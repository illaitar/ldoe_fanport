// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarEqualNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarEqualNodeCondition : BehaviourNodeCondition<VarEqualNodeConditionDescription>
    {
        // PORTED_RVA: 0x46cb99c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.GetVar(_description.Key) == _description.Value;
        }

        // PORTED_RVA: 0x46cba18
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cba1c
        public VarEqualNodeCondition()
        {
        }
    }
}
