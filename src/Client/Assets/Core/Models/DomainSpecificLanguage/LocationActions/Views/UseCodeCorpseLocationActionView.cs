// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseCodeCorpseLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Radio;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseCodeCorpseLocationActionView : LocationActionView<UseCodeCorpseLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x465d358
        public UseCodeCorpseLocationActionView(GameManager manager, BattleController battleController, UseCodeCorpseLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465d3c8
        protected override void OnActionComplete(ILocationAction action)
        {
            RadioBunkerCodeDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<RadioBunkerCodeDialog>("radio_bunker_code");
            dialog.SetCode("code_corpse_message_title", "code_corpse_message_body", Action.Code);
            dialog.Show();
        }
    }
}
