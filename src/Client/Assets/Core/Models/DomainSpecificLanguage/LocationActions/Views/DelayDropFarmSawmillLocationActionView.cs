// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayDropFarmSawmillLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayDropFarmSawmillLocationActionView : DelayDropToFurnitureLocationActionView
    {
        // PORTED_RVA: 0x45fe0a4
        public DelayDropFarmSawmillLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("location", battleController.Location);
            manager.References.Rewards["on_farm_sawmill_activate"].Reward.Award(manager.Player, arguments);
        }

        // PORTED_RVA: 0x45fe2b8
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
