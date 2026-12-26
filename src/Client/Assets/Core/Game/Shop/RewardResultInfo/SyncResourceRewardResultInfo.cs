// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncResourceRewardResultInfo
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncResourceRewardResultInfo : RewardResultInfo<SyncResourceRewardResult>
    {
        // PORTED_RVA: 0x48c27fc
        public SyncResourceRewardResultInfo(GameManager manager, SyncResourceRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c285c
        protected override void BuildRewardResultInfo()
        {
            if (!_manager.References.ServerResourceViewDescriptions.ContainsKey(_rewardResult.SyncResourceId))
            {
                return;
            }
            ServerResourceViewDescription view = _manager.References.ServerResourceViewDescriptions[_rewardResult.SyncResourceId];
            _rewardResultInfo.Add(new SingleRewardResultInfo(view.Id, view.Icon, _rewardResult.Amount, view.Name, view.Description, view.Material));
        }
    }
}
