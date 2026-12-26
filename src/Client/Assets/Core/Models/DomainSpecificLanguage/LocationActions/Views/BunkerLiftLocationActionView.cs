// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerLiftLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerLiftLocationActionView : LocationActionView<BunkerLiftLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f0910
        public BunkerLiftLocationActionView(GameManager manager, BattleController battleController, BunkerLiftLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnLeaveLevel += OnLeaveLevel;
        }

        // PORTED_RVA: 0x45f09e8
        private void OnLeaveLevel()
        {
            Manager.LoadingScreensManager.SetLocationScreen(true);
        }

        // PORTED_RVA: 0x45f0a10
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f0a14
        protected override void OnDispose()
        {
            Action.OnLeaveLevel -= OnLeaveLevel;
            base.OnDispose();
        }
    }
}
