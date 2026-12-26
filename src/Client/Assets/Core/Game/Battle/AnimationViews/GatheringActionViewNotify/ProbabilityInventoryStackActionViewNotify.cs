// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.ProbabilityInventoryStackActionViewNotify
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public class ProbabilityInventoryStackActionViewNotify : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.InventoryStackActionViewNotify<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RewardResult>
    {
        // PORTED_RVA: 0x4a4e23c
        public ProbabilityInventoryStackActionViewNotify(string type, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.RewardResult rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
            : base(type, rewardResult, references, battleUiController)
        {
        }

        // PORTED_RVA: 0x4a4e2b4
        public override void Show()
        {
            if (_rewardResult is global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.EmptyRewardResult)
            {
                return;
            }

            global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify>(
                _rewardResult.Type,
                new object[] { _rewardResult.Type, _rewardResult, _references, _battleUiController }).Show();
        }
    }
}
