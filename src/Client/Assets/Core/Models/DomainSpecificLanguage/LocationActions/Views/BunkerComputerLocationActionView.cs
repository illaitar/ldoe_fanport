// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerComputerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerComputerLocationActionView : LocationActionView<BunkerComputerLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f0310
        public BunkerComputerLocationActionView(GameManager manager, BattleController battleController, BunkerComputerLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f0380
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
