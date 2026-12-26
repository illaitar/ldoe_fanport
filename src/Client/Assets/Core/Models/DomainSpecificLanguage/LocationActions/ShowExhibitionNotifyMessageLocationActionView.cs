// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowExhibitionNotifyMessageLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.PaintPatterns.View;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowExhibitionNotifyMessageLocationActionView : LocationActionView<ShowExhibitionNotifyMessageLocationAction, ShowExhibitionNotifyMessageLocationActionViewDescription>
    {
        // PORTED_RVA: 0x459d128
        public ShowExhibitionNotifyMessageLocationActionView(
            GameManager manager,
            BattleController battleController,
            ShowExhibitionNotifyMessageLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x459d198
        protected override void OnActionComplete(ILocationAction action)
        {
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            PaintPatternView paintPatternView = BattleController.BattleContext.References.TransportViews[Action.Target.TransportDescription.Id].PaintPatternViews[Action.Target.PaintPattern];
            string header = LocalizationManager.GetTermTranslation(paintPatternView.Name);
            string body = LocalizationManager.GetTermTranslation(paintPatternView.PaintDescription);
            dialog.SetText(header, body);
            dialog.Show();
        }
    }
}
