// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.DefaultEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public class DefaultEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.AbstractEnterAction
    {
        // PORTED_RVA: 0x4850348
        public DefaultEnterAction(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x48505f4
        public override void Do()
        {
            AwardBeforeEnter();
            LoadCurrentMapLocation();
        }

        // PORTED_RVA: 0x485086c
        protected void AwardBeforeEnter()
        {
            global::Assets.Core.Models.Users.Player player = _manager.Player;
            string beforeEnterRewardId = player.GlobalMapMovement.GlobalMapLocationDescription.BeforeEnterRewardId;
            if (!_manager.References.Rewards.TryGetValue(beforeEnterRewardId, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer.IRewardContainer rewardContainer))
            {
                return;
            }
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("global_map", _manager.LocationsManager.GlobalMap);
            arguments.AddEntity("player", player);
            rewardContainer.Reward.Award(player, arguments);
        }

        // PORTED_RVA: 0x4850a98
        public override void Dispose()
        {
        }
    }
}
