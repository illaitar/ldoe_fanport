// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenWinFailDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenWinFailDialogLocationActionView : LocationActionView<OpenWinFailDialogLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463cab4
        public OpenWinFailDialogLocationActionView(GameManager manager, BattleController battleController, OpenWinFailDialogLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463cb24
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.DialogId, Action.DialogParams));
        }
    }
}
