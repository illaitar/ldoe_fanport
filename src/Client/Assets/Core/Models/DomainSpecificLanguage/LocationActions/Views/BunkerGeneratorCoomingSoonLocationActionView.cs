// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerGeneratorCoomingSoonLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerGeneratorCoomingSoonLocationActionView : LocationActionView<BunkerGeneratorCoomingSoonLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f0768
        public BunkerGeneratorCoomingSoonLocationActionView(GameManager manager, BattleController battleController, BunkerGeneratorCoomingSoonLocationAction action)
            : base(manager, battleController, action)
        {
            string header = LocalizationManager.GetTermTranslation("bunker_generator_cooming_soon_header");
            string body = LocalizationManager.GetTermTranslation("bunker_generator_cooming_soon_body");
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            dialog.SetText(header, body);
            dialog.Show();
        }

        // PORTED_RVA: 0x45f090c
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
