// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.GatheringActionViewNotify`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public abstract class GatheringActionViewNotify<T> : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify, global::Core.Models.Typed.ITyped where T : global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult
    {
        protected readonly string _type;
        protected readonly T _rewardResult;
        protected readonly global::Client.Models.References.References _references;
        protected readonly global::Assets.Core.Game.Battle.BattleUiController _battleUiController;

        // PORTED_RVA: 0x6bdf32c
        public string Type
        {
            get => _type;
        }

        // PORTED_RVA: 0x6bdf2b8
        protected GatheringActionViewNotify(string type, T rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
        {
            _type = type;
            _rewardResult = rewardResult;
            _references = references;
            _battleUiController = battleUiController;
        }

        public abstract void Show();
    }
}
