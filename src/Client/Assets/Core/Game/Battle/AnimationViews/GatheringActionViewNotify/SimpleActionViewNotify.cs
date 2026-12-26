// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.SimpleActionViewNotify
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public class SimpleActionViewNotify : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.InventoryStackActionViewNotify<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RewardResult>
    {
        // PORTED_RVA: 0x4a4e520
        public SimpleActionViewNotify(string type, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RewardResult rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
            : base(type, rewardResult, references, battleUiController)
        {
        }

        // PORTED_RVA: 0x4a4e598
        public override void Show()
        {
        }
    }
}
