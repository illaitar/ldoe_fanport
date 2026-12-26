// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EnableMercenariesSkipButtonLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EnableMercenariesSkipButtonLocationActionView : LocationActionView<SimpleLocationAction, EnableMercenariesSkipButtonActionDescription>
    {
        // PORTED_RVA: 0x46045dc
        public EnableMercenariesSkipButtonLocationActionView(GameManager manager, BattleController battleController, SimpleLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x460464c
        protected override void OnActionComplete(ILocationAction action)
        {
            IEither<bool, MercenariesSkipButton> skipButton = BattleController.BattleUiController.Container.MainUiController.TryGetUiItem<MercenariesSkipButton>("skip_button");
            if (!skipButton.IsLeft)
            {
                skipButton.AsRight.SetEnable(ViewDescription.State);
            }
        }
    }
}
