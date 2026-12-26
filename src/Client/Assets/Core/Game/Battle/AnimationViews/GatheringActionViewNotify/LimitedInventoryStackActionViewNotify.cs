// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.LimitedInventoryStackActionViewNotify
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public class LimitedInventoryStackActionViewNotify : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.InventoryStackActionViewNotify<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.LimitedInventoryStackRewardResult>
    {
        // PORTED_RVA: 0x4a4e168
        public LimitedInventoryStackActionViewNotify(string type, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.LimitedInventoryStackRewardResult rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
            : base(type, rewardResult, references, battleUiController)
        {
        }

        // PORTED_RVA: 0x4a4e1e0
        public override void Show()
        {
            ShowNotify(_rewardResult.StackId, _rewardResult.AddAmount, _rewardResult.RestAmount);
        }
    }
}
