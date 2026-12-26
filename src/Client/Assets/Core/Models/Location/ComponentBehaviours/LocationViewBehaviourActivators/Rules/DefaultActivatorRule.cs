// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules.DefaultActivatorRule
using Assets.Core.Game.Battle;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules
{
    public class DefaultActivatorRule : LocationBehaviourRule
    {
        // PORTED_RVA: 0x5d2c208
        public DefaultActivatorRule(BattleController battleController)
            : base(battleController)
        {
        }

        // PORTED_RVA: 0x5d2c238
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5d2c23c
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5d2c240
        public override bool Check()
        {
            return true;
        }
    }
}
