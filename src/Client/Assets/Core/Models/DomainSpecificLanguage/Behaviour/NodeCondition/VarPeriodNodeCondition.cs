// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarPeriodNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarPeriodNodeCondition : BehaviourNodeCondition<VarPeriodNodeConditionDescription>
    {
        // PORTED_RVA: 0x46cbbec
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            double varValue = behaviourOwner.GetVar(_description.Key);
            double period = _description.Period.Generate(behaviourOwner);
            return player.TimeNow < varValue + period;
        }

        // PORTED_RVA: 0x46cbcf8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cbcfc
        public VarPeriodNodeCondition()
        {
        }
    }
}
