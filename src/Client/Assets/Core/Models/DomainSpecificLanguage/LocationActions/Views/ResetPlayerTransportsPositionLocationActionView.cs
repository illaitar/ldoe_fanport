// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ResetPlayerTransportsPositionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ResetPlayerTransportsPositionLocationActionView : LocationActionView<SimpleLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4645f4c
        public ResetPlayerTransportsPositionLocationActionView(GameManager manager, BattleController battleController, SimpleLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4645fbc
        protected override void OnActionComplete(ILocationAction action)
        {
            BattleController.BattleTransportsController.ResetPlayerTransportsPosition(BattleController.PositionsCalculator.CalculatePositions());
        }
    }
}
