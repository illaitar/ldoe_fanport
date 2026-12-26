// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerLeaveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerLeaveLocationActionView : LocationActionView<PlayerLeaveLocationAction, PlayerLeaveLocationActionViewDescription>
    {
        // PORTED_RVA: 0x464188c
        public PlayerLeaveLocationActionView(GameManager manager, BattleController battleController, PlayerLeaveLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46418fc
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4641900
        protected override void OnDispose()
        {
        }
    }
}
