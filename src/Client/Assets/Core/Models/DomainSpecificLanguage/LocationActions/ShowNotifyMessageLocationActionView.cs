// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowNotifyMessageLocationActionView
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowNotifyMessageLocationActionView : LocationActionView<SimpleLocationAction, ShowNotifyMessageLocationActionViewDescription>
    {
        // PORTED_RVA: 0x459db3c
        public ShowNotifyMessageLocationActionView(GameManager manager, BattleController battleController, SimpleLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x459dbac
        protected override void OnActionComplete(ILocationAction action)
        {
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            string header = LocalizationManager.GetTranslation(ViewDescription.Header);
            string text = LocalizationManager.GetTranslation(ViewDescription.Text);
            dialog.SetText(header, text);
            dialog.Show();
        }
    }
}
