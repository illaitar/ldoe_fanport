// PORTED_CLASS: Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.CompositeGatheringActionViewNotify
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify
{
    public class CompositeGatheringActionViewNotify : global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.GatheringActionViewNotify<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.CompositeRewardResult>
    {
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify> _notifies =
            new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify>();

        // PORTED_RVA: 0x4a4d7d4
        public CompositeGatheringActionViewNotify(string type, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.CompositeRewardResult rewardResult, global::Client.Models.References.References references, global::Assets.Core.Game.Battle.BattleUiController battleUiController)
            : base(type, rewardResult, references, battleUiController)
        {
            foreach (global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.IRewardResult childResult in rewardResult.RewardResults)
            {
                string childType = childResult.Type;
                if (global::Assets.Core.Factory.FactoryManager.Factory.HasVariant<global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify>(childType))
                {
                    global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify notify =
                        global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify>(
                            childType,
                            new object[] { childType, childResult, _references, _battleUiController });
                    _notifies.Add(notify);
                }
            }
        }

        // PORTED_RVA: 0x4a4de5c
        public override void Show()
        {
            foreach (global::Assets.Core.Game.Battle.AnimationViews.GatheringActionViewNotify.IGatheringActionViewNotify notify in _notifies)
            {
                notify.Show();
            }
        }
    }
}
