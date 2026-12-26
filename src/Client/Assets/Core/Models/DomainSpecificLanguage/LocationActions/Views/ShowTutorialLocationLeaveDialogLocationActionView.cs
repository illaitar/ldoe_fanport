// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ShowTutorialLocationLeaveDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ShowTutorialLocationLeaveDialogLocationActionView : LocationActionView<ShowTutorialLocationLeaveDialogLocationAction, ShowTutorialLocationLeaveDialogLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4649784
        public ShowTutorialLocationLeaveDialogLocationActionView(GameManager manager, BattleController battleController, ShowTutorialLocationLeaveDialogLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46497f4
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x46497f8
        protected override void OnDispose()
        {
        }
    }
}
