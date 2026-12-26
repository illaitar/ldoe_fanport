// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.StaticResourceRewardResultInfo
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class StaticResourceRewardResultInfo : RewardResultInfo<StaticResourceRewardResult>
    {
        // PORTED_RVA: 0x48c1fb8
        public StaticResourceRewardResultInfo(GameManager manager, StaticResourceRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c2018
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
