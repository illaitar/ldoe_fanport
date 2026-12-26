// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.LiveOpsEventRewardResultInfo
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class LiveOpsEventRewardResultInfo : RewardResultInfo<LiveOpsEventRewardResult>
    {
        // PORTED_RVA: 0x48c0068
        public LiveOpsEventRewardResultInfo(GameManager manager, LiveOpsEventRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c00c8
        protected override void BuildRewardResultInfo()
        {
            if (!_manager.References.ResourceViewDescriptions.ContainsKey(_rewardResult.ResourceId))
            {
                return;
            }
            ResourceViewDescription view = _manager.References.ResourceViewDescriptions[_rewardResult.ResourceId];
            _rewardResultInfo.Add(new SingleRewardResultInfo(view.Id, view.Icon, _rewardResult.Amount, view.Name, view.Description, view.Material));
        }
    }
}
