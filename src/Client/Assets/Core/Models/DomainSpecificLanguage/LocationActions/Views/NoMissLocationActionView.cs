// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NoMissLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class NoMissLocationActionView : LocationActionView<NoMissPlayerLocationAction, WeaponPerkLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4635b70
        public NoMissLocationActionView(GameManager manager, BattleController battleController, NoMissPlayerLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4635be0
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
