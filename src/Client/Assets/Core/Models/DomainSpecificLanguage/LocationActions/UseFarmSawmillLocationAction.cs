// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseFarmSawmillLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseFarmSawmillLocationAction : UseAcidBathLocationAction
    {
        // PORTED_RVA: 0x45c3884
        public UseFarmSawmillLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c3888
        protected override void OnInit()
        {
            if (Character.States.ContainsKey("player_stealth"))
            {
                Character.States.Deactivate("player_stealth");
            }
        }

        // PORTED_RVA: 0x45c39e0
        protected override string GetDelayActionId()
        {
            return "delay_dragbox_farm_sawmill_drop";
        }
    }
}
