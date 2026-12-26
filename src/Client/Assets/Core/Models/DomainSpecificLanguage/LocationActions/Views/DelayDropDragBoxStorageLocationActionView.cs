// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayDropDragBoxStorageLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayDropDragBoxStorageLocationActionView : DelayDropToFurnitureLocationActionView
    {
        // PORTED_RVA: 0x45fe09c
        public DelayDropDragBoxStorageLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45fe0a0
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
