// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EnableMercenariesUILocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EnableMercenariesUILocationActionView : LocationActionView<SimpleLocationAction, EnableMercenariesUIActionDescription>
    {
        // PORTED_RVA: 0x4604818
        public EnableMercenariesUILocationActionView(GameManager manager, BattleController battleController, SimpleLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4604888
        protected override void OnActionComplete(ILocationAction action)
        {
            BattleController.BattleUiController.EnableUiAnimate(ViewDescription.State, ViewDescription.Duration, ViewDescription.Delay);
        }
    }
}
