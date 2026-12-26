// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.VirtualRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public sealed class VirtualRewardResultInfo : RewardResultInfo<VirtualRewardResult>
    {
        // PORTED_RVA: 0x48c345c
        public VirtualRewardResultInfo(GameManager manager, VirtualRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c34bc
        protected override void BuildRewardResultInfo()
        {
            VirtualRewardViewDescription view = _manager.References.VirtualRewardViews[_rewardResult.Id];
            _rewardResultInfo.Add(new SingleRewardResultInfo(view.Id, view.Icon, 0.0, view.Name, view.Description));
        }
    }
}
