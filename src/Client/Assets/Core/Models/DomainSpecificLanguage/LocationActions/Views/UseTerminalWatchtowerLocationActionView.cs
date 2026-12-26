// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseTerminalWatchtowerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseTerminalWatchtowerLocationActionView : LocationActionView<UseTerminalWatchtowerLocationAction, SimpleLocationActionViewDescription>
    {
        private string _loadingComplete = "ui_notify_new_location_loaded";
        private string _loadingProcess = "ui_notify_new_location_not_loaded";

        // PORTED_RVA: 0x46628dc
        public UseTerminalWatchtowerLocationActionView(GameManager manager, BattleController battleController, UseTerminalWatchtowerLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnUse += OnUse;
        }

        // PORTED_RVA: 0x4662a04
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4662a08
        private void OnUse()
        {
            string term = Action.Target.GetProperty<IPrimitiveProperty<bool>>("loading_complete").Value ? _loadingComplete : _loadingProcess;
            BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(term), NotifyHudType.Bad, true);
        }

        // PORTED_RVA: 0x4662bf8
        protected override void OnDispose()
        {
            Action.OnUse -= OnUse;
            base.OnDispose();
        }
    }
}
