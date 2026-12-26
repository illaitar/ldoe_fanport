// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerForceLeaveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerForceLeaveLocationActionView : LocationActionView<PlayerForceLeaveLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46416d8
        public PlayerForceLeaveLocationActionView(GameManager manager, BattleController battleController, PlayerForceLeaveLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnLeaveLocation += OnLeaveLocation;
        }

        // PORTED_RVA: 0x46417b0
        private void OnLeaveLocation()
        {
            Manager.LoadingScreensManager.SetLocationScreen(true);
        }

        // PORTED_RVA: 0x46417d8
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x46417dc
        protected override void OnDispose()
        {
            Action.OnLeaveLocation -= OnLeaveLocation;
            base.OnDispose();
        }
    }
}
