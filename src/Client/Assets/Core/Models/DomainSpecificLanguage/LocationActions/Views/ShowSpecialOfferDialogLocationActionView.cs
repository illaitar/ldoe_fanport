// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ShowSpecialOfferDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ShowSpecialOfferDialogLocationActionView : LocationActionView<ShowSpecialOfferDialogLocationAction, ShowSpecialOfferDialogLocationActionViewDescription>
    {
        // PORTED_RVA: 0x464970c
        public ShowSpecialOfferDialogLocationActionView(GameManager manager, BattleController battleController, ShowSpecialOfferDialogLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464977c
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4649780
        protected override void OnDispose()
        {
        }
    }
}
