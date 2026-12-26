// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayDropAcidBathLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayDropAcidBathLocationActionView : DelayDropToFurnitureLocationActionView
    {
        // PORTED_RVA: 0x45fdd80
        public DelayDropAcidBathLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45fe098
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
